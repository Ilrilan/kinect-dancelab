using System;
using System.Collections.Generic;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Вспомогательные расчёты показателей по кадрам трека: темп по углам костей, доля низких поз,
    /// повороты в минуту, доля кадров с руками вверх. Закрытая часть TrackStats, вынесенная
    /// задачей T111f8sb6; вызывается из TrackStats.Compute (правила в specs/player/trial-pre-game.md, S65).
    /// </summary>
    internal static class TrackStatsCompute
    {
        /// <summary>Считает показатели по кадрам трека (правила в specs/player/trial-pre-game.md, S65).</summary>
        public static TrackStats Compute(IReadOnlyList<CanonicalFrame> frames)
        {
            var n = frames.Count;
            if (n == 0)
            {
                return new TrackStats(0, 0, 0, 0, 0);
            }

            var duration = frames[n - 1].TSec;

            // Средний шаг трека; при одном кадре шага нет — 0.
            var dt = n >= 2 ? (frames[n - 1].TSec - frames[0].TSec) / (n - 1) : 0.0;

            var tempo = Tempo(frames, n, dt);
            var lowFrac = LowPoseFrac(frames, n);
            var turnsPerMin = TurnsPerMin(frames, n, dt, duration);
            var armsFrac = ArmsUpFrac(frames, n);
            return new TrackStats(duration, tempo, lowFrac, turnsPerMin, armsFrac);
        }

        /// <summary>Темп: угловая скорость костей на парах кадров через лаг.</summary>
        private static double Tempo(IReadOnlyList<CanonicalFrame> frames, int n, double dt)
        {
            // Темп: пары кадров через лаг (округлённое TempoLagSec / dt, минимум 1; кадров меньше,
            // чем лаг плюс один, — лаг 1). По соседним кадрам пошаговое дрожание эталона
            // (около градуса на кадр) даёт ложный темп в несколько рад в секунду.
            var lag = 1;
            if (dt > 0)
            {
                var byTime = Math.Max(1, (int)Math.Round(TrackStats.TempoLagSec / dt));
                if (n >= byTime + 1)
                {
                    lag = byTime;
                }
            }

            var tempoSum = 0.0;
            var tempoPairs = 0;
            for (var i = 0; i + lag < n; i++)
            {
                var pairDt = frames[i + lag].TSec - frames[i].TSec;
                if (pairDt <= 0)
                {
                    continue;
                }

                var a = frames[i];
                var b = frames[i + lag];
                var angleSum = 0.0;
                var bones = 0;
                for (var k = 0; k < CanonicalFrame.BoneCount; k++)
                {
                    if (!a.BoneValid[k] || !b.BoneValid[k])
                    {
                        continue;
                    }

                    var va = new Vec3(a.Bones[k * 3], a.Bones[(k * 3) + 1], a.Bones[(k * 3) + 2]);
                    var vb = new Vec3(b.Bones[k * 3], b.Bones[(k * 3) + 1], b.Bones[(k * 3) + 2]);
                    angleSum += Vec3.Angle(va, vb);
                    bones++;
                }

                if (bones == 0)
                {
                    continue; // пара без валидных в обоих кадрах костей не берётся
                }

                tempoSum += angleSum / bones / pairDt;
                tempoPairs++;
            }

            return tempoPairs > 0 ? tempoSum / tempoPairs : 0.0;
        }

        /// <summary>Доля кадров с корнем ниже 0.6 · H90, порог по ближайшему рангу.</summary>
        private static double LowPoseFrac(IReadOnlyList<CanonicalFrame> frames, int n)
        {
            // H90 по ближайшему рангу: сортированный список, элемент с номером ceil(0.9 · n) − 1.
            var heights = new List<double>(n);
            for (var i = 0; i < n; i++)
            {
                heights.Add(frames[i].RootHeight);
            }

            heights.Sort();
            var h90 = heights[(int)Math.Ceiling(0.9 * n) - 1];
            var threshold = 0.6 * h90;
            var low = 0;
            for (var i = 0; i < n; i++)
            {
                if (frames[i].RootHeight < threshold)
                {
                    low++;
                }
            }

            return (double)low / n;
        }

        /// <summary>Обороты в минуту: сумма |Δ сглаженного направления взгляда| / 2π.</summary>
        private static double TurnsPerMin(IReadOnlyList<CanonicalFrame> frames, int n, double dt, double duration)
        {
            // Повороты: сначала heading сглаживается скользящим средним с полуокном
            // round(TurnSmoothSec / dt) кадров (у краёв трека окно короче), затем считается сумма
            // модулей разности соседних сглаженных значений; время между кадрами не учитывается.
            // Без сглаживания дрожание направления даёт ложные 3-6 оборотов в минуту.
            var w = 1;
            if (dt > 0)
            {
                w = Math.Max(1, (int)Math.Round(TrackStats.TurnSmoothSec / dt));
            }

            var smoothed = new double[n];
            for (var i = 0; i < n; i++)
            {
                var from = Math.Max(0, i - w);
                var to = Math.Min(n - 1, i + w);
                var sum = 0.0;
                for (var j = from; j <= to; j++)
                {
                    sum += frames[j].HeadingRad;
                }

                smoothed[i] = sum / (to - from + 1);
            }

            var turnSum = 0.0;
            for (var i = 1; i < n; i++)
            {
                turnSum += Math.Abs(smoothed[i] - smoothed[i - 1]);
            }

            return duration > 0 ? (turnSum / (2.0 * Math.PI)) / (duration / 60.0) : 0.0;
        }

        /// <summary>Доля кадров, где плечо хотя бы одной руки направлено вверх.</summary>
        private static double ArmsUpFrac(IReadOnlyList<CanonicalFrame> frames, int n)
        {
            // Руки вверх: плечо левой или правой руки валидно и его y больше нуля (в системе торса y вверх).
            var armsUp = 0;
            var uArmL = Array.IndexOf(CanonicalFrame.BoneNames, "uArmL");
            var uArmR = Array.IndexOf(CanonicalFrame.BoneNames, "uArmR");
            for (var i = 0; i < n; i++)
            {
                var f = frames[i];
                var up = (f.BoneValid[uArmL] && f.Bones[(uArmL * 3) + 1] > 0)
                         || (f.BoneValid[uArmR] && f.Bones[(uArmR * 3) + 1] > 0);
                if (up)
                {
                    armsUp++;
                }
            }

            return (double)armsUp / n;
        }
    }
}

using System;
using System.Collections.Generic;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Объективные показатели эталонного трека (specs/player/trial-pre-game.md, S65, T64):
    /// длительность, темп по углам костей, доля низких поз, повороты в минуту, доля кадров с руками вверх.
    /// Шкала сложности и звёзды — здесь же (specs/player/trial-pre-game.md, S65, T66).
    /// </summary>
    public sealed class TrackStats
    {
        /// <summary>Расстояние между кадрами пары для темпа, секунды.</summary>
        public const double TempoLagSec = 0.25;

        /// <summary>Полуокно сглаживания направления взгляда, секунды.</summary>
        public const double TurnSmoothSec = 0.5;

        /// <summary>Готовые значения, для шкалы и отображения.</summary>
        public TrackStats(double durationSec, double tempoRadPerSec, double lowPoseFrac, double turnsPerMin, double armsUpFrac)
        {
            DurationSec = durationSec;
            TempoRadPerSec = tempoRadPerSec;
            LowPoseFrac = lowPoseFrac;
            TurnsPerMin = turnsPerMin;
            ArmsUpFrac = armsUpFrac;
        }

        /// <summary>Время последнего кадра эталона; кадров нет — 0.</summary>
        public double DurationSec { get; }

        /// <summary>Темп: угловая скорость костей на парах кадров через TempoLagSec, рад в секунду.</summary>
        public double TempoRadPerSec { get; }

        /// <summary>Доля кадров с корнем ниже 0.6 · H90.</summary>
        public double LowPoseFrac { get; }

        /// <summary>Обороты в минуту: сумма |Δ сглаженного направления взгляда| / 2π.</summary>
        public double TurnsPerMin { get; }

        /// <summary>Доля кадров, где плечо хотя бы одной руки направлено вверх.</summary>
        public double ArmsUpFrac { get; }

        /// <summary>
        /// Звёзды 1..5: 1 + round(4 · score), округление Math.Round к ближайшему чётному
        /// на половине (specs/player/trial-pre-game.md, S65, T66).
        /// </summary>
        public int Difficulty(DifficultyScale scale)
        {
            if (scale == null)
            {
                throw new ArgumentNullException(nameof(scale));
            }

            var stars = 1 + (int)Math.Round(4.0 * scale.Score(this));
            return Math.Max(1, Math.Min(5, stars));
        }

        /// <summary>Считает показатели по кадрам трека (правила в specs/player/trial-pre-game.md, S65).</summary>
        public static TrackStats Compute(CanonicalTrack track)
        {
            if (track == null)
            {
                throw new ArgumentNullException(nameof(track));
            }

            return ComputeCore(track.Frames);
        }

        private static TrackStats ComputeCore(IReadOnlyList<CanonicalFrame> frames)
        {
            var n = frames.Count;
            if (n == 0)
            {
                return new TrackStats(0, 0, 0, 0, 0);
            }

            var duration = frames[n - 1].TSec;

            // Средний шаг трека; при одном кадре шага нет — 0.
            var dt = n >= 2 ? (frames[n - 1].TSec - frames[0].TSec) / (n - 1) : 0.0;

            // Темп: пары кадров через лаг (округлённое TempoLagSec / dt, минимум 1; кадров меньше,
            // чем лаг плюс один, — лаг 1). По соседним кадрам пошаговое дрожание эталона
            // (около градуса на кадр) даёт ложный темп в несколько рад в секунду.
            var lag = 1;
            if (dt > 0)
            {
                var byTime = Math.Max(1, (int)Math.Round(TempoLagSec / dt));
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

            var tempo = tempoPairs > 0 ? tempoSum / tempoPairs : 0.0;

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

            var lowFrac = (double)low / n;

            // Повороты: сначала heading сглаживается скользящим средним с полуокном
            // round(TurnSmoothSec / dt) кадров (у краёв трека окно короче), затем считается сумма
            // модулей разности соседних сглаженных значений; время между кадрами не учитывается.
            // Без сглаживания дрожание направления даёт ложные 3-6 оборотов в минуту.
            var w = 1;
            if (dt > 0)
            {
                w = Math.Max(1, (int)Math.Round(TurnSmoothSec / dt));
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

            var turnsPerMin = duration > 0 ? (turnSum / (2.0 * Math.PI)) / (duration / 60.0) : 0.0;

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

            var armsFrac = (double)armsUp / n;
            return new TrackStats(duration, tempo, lowFrac, turnsPerMin, armsFrac);
        }
    }

    /// <summary>
    /// Шкала сложности: опорные числа (при показателе, равном опорному, столбик полон) и веса
    /// столбиков в порядке темп, низкие позы, повороты, руки вверх (specs/player/trial-pre-game.md, S65, T66).
    /// </summary>
    public sealed class DifficultyScale
    {
        /// <summary>Опорный темп, рад в секунду.</summary>
        public double TempoRef { get; }

        /// <summary>Опорная доля низких поз.</summary>
        public double LowPoseRef { get; }

        /// <summary>Опорные обороты в минуту.</summary>
        public double TurnsRef { get; }

        /// <summary>Опорная доля кадров с руками вверх.</summary>
        public double ArmsUpRef { get; }

        /// <summary>Веса столбиков; ровно четыре; копия массива из конструктора.</summary>
        public double[] Weights { get; }

        /// <summary>Опорные числа и копия массива весов; весов не ровно четыре — ArgumentException.</summary>
        public DifficultyScale(double tempoRef, double lowPoseRef, double turnsRef, double armsUpRef, double[] weights)
        {
            if (weights == null || weights.Length != 4)
            {
                throw new ArgumentException("Ожидается массив весов из четырёх элементов.", nameof(weights));
            }

            TempoRef = tempoRef;
            LowPoseRef = lowPoseRef;
            TurnsRef = turnsRef;
            ArmsUpRef = armsUpRef;
            Weights = (double[])weights.Clone();
        }

        /// <summary>
        /// Оценка 0..1: сумма weights[i] · min(1, показатель[i] / опорное[i]); опорное число
        /// не положительно — доля считается равной 1; результат зажат в 0..1, NaN считается нулём
        /// (specs/player/trial-pre-game.md, S65, T66).
        /// </summary>
        public double Score(TrackStats stats)
        {
            if (stats == null)
            {
                throw new ArgumentNullException(nameof(stats));
            }

            var f0 = TempoRef > 0 ? Math.Min(1.0, stats.TempoRadPerSec / TempoRef) : 1.0;
            var f1 = LowPoseRef > 0 ? Math.Min(1.0, stats.LowPoseFrac / LowPoseRef) : 1.0;
            var f2 = TurnsRef > 0 ? Math.Min(1.0, stats.TurnsPerMin / TurnsRef) : 1.0;
            var f3 = ArmsUpRef > 0 ? Math.Min(1.0, stats.ArmsUpFrac / ArmsUpRef) : 1.0;

            var sum = (Weights[0] * f0) + (Weights[1] * f1) + (Weights[2] * f2) + (Weights[3] * f3);
            if (double.IsNaN(sum))
            {
                return 0.0;
            }

            return Math.Max(0.0, Math.Min(1.0, sum));
        }

        /// <summary>Шкала по умолчанию: опорные числа и веса из спеки (набор из 60 записей, 2026-12-15).</summary>
        public static DifficultyScale Default { get; } =
            new DifficultyScale(2.61, 0.125, 9.6, 0.35, new[] { 0.30, 0.25, 0.15, 0.30 });
    }
}

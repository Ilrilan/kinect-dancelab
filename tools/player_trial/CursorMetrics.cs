using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>Кадр жестов для честных метрик курсора (T110h5, specs/player/trial-replay.md,
    /// раздел «Спокойный курсор по записи владельца „pointing"»): секунда записи, рука наведения,
    /// выданный луч (плечо и запястье выданного луча), сырой луч (RawShoulder → RawWrist),
    /// положение курсора в долях окна и признак направленной руки Directed (T110h6): истина,
    /// только когда трекер выдал новый луч; в кадрах удержания после опускания руки — ложь.
    /// Рука не указывает — лучи нулевые, доли NaN; луч не попал в плоскость экрана — доли NaN.</summary>
    internal readonly struct CursorFrameSample
    {
        public CursorFrameSample(double sec, PointingHand hand, bool directed, Vec3 shoulder, Vec3 wrist,
            Vec3 rawShoulder, Vec3 rawWrist, double u, double v)
        {
            Sec = sec;
            Hand = hand;
            Directed = directed;
            Shoulder = shoulder;
            Wrist = wrist;
            RawShoulder = rawShoulder;
            RawWrist = rawWrist;
            U = u;
            V = v;
        }

        /// <summary>Секунда записи кадра.</summary>
        public double Sec { get; }

        /// <summary>Рука наведения кадра (None — наведения нет).</summary>
        public PointingHand Hand { get; }

        /// <summary>Рука наведения направлена к экрану, и трекер выдал новый луч (PointingState.Directed,
        /// T110h6); ложь в кадрах удержания после опускания руки и при Hand равном None.</summary>
        public bool Directed { get; }

        /// <summary>Плечо выданного луча в системе сенсора, метры; наведения нет — нулевое.</summary>
        public Vec3 Shoulder { get; }

        /// <summary>Запястье выданного луча в системе сенсора, метры; наведения нет — нулевое.</summary>
        public Vec3 Wrist { get; }

        /// <summary>Сырое плечо кадра (PointingState.RawShoulder), метры; наведения нет — нулевое.</summary>
        public Vec3 RawShoulder { get; }

        /// <summary>Сырое запястье кадра (PointingState.RawWrist), метры; наведения нет — нулевое.</summary>
        public Vec3 RawWrist { get; }

        /// <summary>Курсор по выданному лучу, доля ширины окна; попадания в плоскость нет — NaN.</summary>
        public double U { get; }

        /// <summary>Курсор по выданному лучу, доля высоты окна; попадания в плоскость нет — NaN.</summary>
        public double V { get; }

        /// <summary>Рука кадра указывает на экран.</summary>
        public bool Pointing
        {
            get { return Hand != PointingHand.None; }
        }
    }

    /// <summary>Честные метрики курсора в градусах по последовательности кадров жестов (T110h5;
    /// specs/player/trial-replay.md, «Спокойный курсор по записи владельца „pointing"»).
    /// Разметка покоя и движения — прежнее правило: скорость центрированного среднего направления
    /// (азимут выданного луча, окно ±0,5 секунды) меньше 3 град/с — покой, больше 20 град/с —
    /// движение. Честная пара — соседние кадры непрерывного наведения без сброса фильтров между
    /// ними (рука не исчезала, не менялась, ни один не первый кадр наведения; разрыв ≤0,1 секунды),
    /// обе точки курсора внутри экрана (доли 0..1). Шаг за кадр — угол между направлениями
    /// выданного луча двух кадров пары, в градусах; считается по спокойным честным парам.
    /// Размах — максимум минус минимум азимута выданного луча в окне 1 секунда, в спокойных
    /// кадрах. Отставание — угол между выданным лучом и сырым лучом кадра, только по соседним
    /// кадрам направленной руки одной руки (Directed у обоих, рука не менялась и не None,
    /// разрыв не больше 0,1 секунды), где скорость сырого луча от кадра к кадру больше
    /// 20 град/с; кадры удержания после опускания руки не входят (T110h6). Класс чистый,
    /// без элементов интерфейса: окно собирает кадры и печатает LogLine в журнал регрессии
    /// --regress capture.</summary>
    internal sealed class CursorMetrics
    {
        /// <summary>Спокойный кадр: скорость центрированного среднего направления меньше 3 град/с (прежнее правило разметки).</summary>
        public const double CalmSpeedDegPerSec = 3.0;

        /// <summary>Кадр движения: скорость центрированного среднего направления больше 20 град/с (прежнее правило разметки).</summary>
        public const double MoveSpeedDegPerSec = 20.0;

        /// <summary>Полширины окна среднего направления (±0,5 секунды).</summary>
        public const double MeanWindowHalfSec = 0.5;

        /// <summary>Соседние кадры честной пары не дальше этого разрыва по времени (спека trial-replay, «pointing»).</summary>
        public const double PairMaxGapSec = 0.1;

        /// <summary>Шаг больше этого числа градусов — прыжок (0,36° = 10 пикселей на телевизоре владельца).</summary>
        public const double StepOverDeg = 0.36;

        /// <summary>Полширины окна размаха: окно 1 секунда целиком.</summary>
        public const double SpreadWindowHalfSec = 0.5;

        /// <summary>Кадр отставания: скорость сырого луча больше 20 град/с (спека trial-replay, «pointing»).</summary>
        public const double RawLagSpeedDegPerSec = 20.0;

        /// <summary>Считает метрики по кадрам протокола (T110h5). Пустой список — нули.</summary>
        public CursorMetrics(IReadOnlyList<CursorFrameSample> frames)
        {
            var count = frames.Count;
            if (count == 0)
            {
                return;
            }

            // Азимуты выданного луча кадра (градусы; вне наведения или нулевого луча — NaN)
            var issuedAz = new double[count];
            for (var i = 0; i < count; i++)
            {
                issuedAz[i] = AzimuthDeg(frames[i].Shoulder, frames[i].Wrist);
            }

            // (а) прежнее правило разметки: скорость центрированного среднего направления
            var issuedSpeed = MeanSpeedsDegPerSec(issuedAz, frames);
            var calm = new bool[count];
            for (var i = 0; i < count; i++)
            {
                if (!double.IsNaN(issuedSpeed[i]) && issuedSpeed[i] < CalmSpeedDegPerSec)
                {
                    calm[i] = true;
                    CalmCount++;
                }
                else if (!double.IsNaN(issuedSpeed[i]) && issuedSpeed[i] > MoveSpeedDegPerSec)
                {
                    MoveCount++;
                }
            }

            // (б) честные пары: соседние кадры непрерывного наведения без сброса фильтров
            // (рука не исчезала, не сменилась, ни один не первый кадр наведения), разрыв
            // не больше 0,1 секунды, обе точки курсора внутри экрана
            var honest = new bool[count];
            for (var i = 1; i < count; i++)
            {
                var prev = frames[i - 1];
                var cur = frames[i];
                if (!prev.Pointing || !cur.Pointing || prev.Hand != cur.Hand)
                {
                    continue; // рука исчезала или сменилась: сброс фильтров
                }

                var gap = cur.Sec - prev.Sec;
                if (gap <= 0.0 || gap > PairMaxGapSec)
                {
                    continue; // разрыв по времени
                }

                if (i < 2 || !frames[i - 2].Pointing || frames[i - 2].Hand != prev.Hand)
                {
                    continue; // prev — первый кадр наведения (сброс фильтров на нём)
                }

                if (!CursorInside(prev) || !CursorInside(cur))
                {
                    continue; // курсор за краем экрана (или попадания в плоскость нет)
                }

                honest[i] = true;
                HonestPairs++;
            }

            // (в) шаг за кадр в градусах выданного направления по спокойным честным парам
            var steps = new List<double>();
            var stepsOver = 0;
            for (var i = 1; i < count; i++)
            {
                if (!honest[i] || !calm[i - 1] || !calm[i])
                {
                    continue;
                }

                var step = AngleBetweenDeg(
                    frames[i - 1].Shoulder, frames[i - 1].Wrist, frames[i].Shoulder, frames[i].Wrist);
                if (double.IsNaN(step))
                {
                    continue;
                }

                steps.Add(step);
                if (step > StepOverDeg)
                {
                    stepsOver++;
                }
            }

            StepCount = steps.Count;
            ShareStepsOverDeg = steps.Count == 0 ? 0.0 : (double)stepsOver / steps.Count;
            StepP99Deg = Percentile(steps, 0.99);

            // (г) размах выданного направления за 1 секунду (окно 1 с, максимум минус минимум
            // азимута) в спокойных кадрах
            var spreads = new List<double>();
            for (var i = 0; i < count; i++)
            {
                if (!calm[i] || double.IsNaN(issuedAz[i]))
                {
                    continue;
                }

                var min = 0.0;
                var max = 0.0;
                var seen = 0;
                for (var j = 0; j < count; j++)
                {
                    if (double.IsNaN(issuedAz[j]) || frames[j].Sec < frames[i].Sec - SpreadWindowHalfSec
                        || frames[j].Sec > frames[i].Sec + SpreadWindowHalfSec)
                    {
                        continue;
                    }

                    var unwrapped = WrapDegrees(issuedAz[j] - issuedAz[i]);
                    if (seen == 0)
                    {
                        min = max = unwrapped;
                    }
                    else
                    {
                        min = Math.Min(min, unwrapped);
                        max = Math.Max(max, unwrapped);
                    }

                    seen++;
                }

                if (seen >= 2)
                {
                    spreads.Add(max - min);
                }
            }

            SpreadP90Deg = Percentile(spreads, 0.90);

            // (д) отставание выданного направления от сырого луча (T110h6): только соседние
            // кадры направленной руки одной руки — у обоих Directed, рука не менялась и не None,
            // разрыв не больше 0,1 секунды; скорость сырого луча от кадра к кадру (разность
            // сырых азимутов и углов места, делённая на разрыв) больше 20 град/с. Кадры
            // удержания после опускания руки (выданный луч стоит на последних значениях,
            // задержка HoldOffSec) не входят: в первом прогоне T110h5 они дали 53 градуса.
            var lags = new List<double>();
            for (var i = 1; i < count; i++)
            {
                var prev = frames[i - 1];
                var cur = frames[i];
                if (!prev.Directed || !cur.Directed || prev.Hand != cur.Hand
                    || prev.Hand == PointingHand.None)
                {
                    continue; // рука не направлена (в том числе кадры удержания) или сменилась
                }

                var gap = cur.Sec - prev.Sec;
                if (gap <= 0.0 || gap > PairMaxGapSec)
                {
                    continue; // разрыв по времени
                }

                var rawAzPrev = AzimuthDeg(prev.RawShoulder, prev.RawWrist);
                var rawAzCur = AzimuthDeg(cur.RawShoulder, cur.RawWrist);
                var rawElPrev = ElevationDeg(prev.RawShoulder, prev.RawWrist);
                var rawElCur = ElevationDeg(cur.RawShoulder, cur.RawWrist);
                if (double.IsNaN(rawAzPrev) || double.IsNaN(rawAzCur)
                    || double.IsNaN(rawElPrev) || double.IsNaN(rawElCur))
                {
                    continue; // сырой луч нулевой
                }

                var dAz = WrapDegrees(rawAzCur - rawAzPrev);
                var rawSpeed = Math.Sqrt((dAz * dAz) + ((rawElCur - rawElPrev) * (rawElCur - rawElPrev))) / gap;
                if (rawSpeed <= RawLagSpeedDegPerSec)
                {
                    continue;
                }

                var lag = AngleBetweenDeg(
                    cur.Shoulder, cur.Wrist, cur.RawShoulder, cur.RawWrist);
                if (!double.IsNaN(lag))
                {
                    lags.Add(lag);
                }
            }

            RawLagP90Deg = Percentile(lags, 0.90);
        }

        /// <summary>Спокойных кадров (скорость направления меньше 3 град/с).</summary>
        public int CalmCount { get; }

        /// <summary>Кадров движения (скорость направления больше 20 град/с).</summary>
        public int MoveCount { get; }

        /// <summary>Честных пар соседних кадров непрерывного наведения.</summary>
        public int HonestPairs { get; }

        /// <summary>Шагов между кадрами спокойных честных пар.</summary>
        public int StepCount { get; }

        /// <summary>99-й процентиль шага за кадр в градусах выданного направления (спокойные честные пары).</summary>
        public double StepP99Deg { get; }

        /// <summary>Доля шагов больше 0,36 градуса среди шагов спокойных честных пар (0..1).</summary>
        public double ShareStepsOverDeg { get; }

        /// <summary>Размах выданного направления за 1 секунду, 90-й процентиль, градусы (спокойные кадры).</summary>
        public double SpreadP90Deg { get; }

        /// <summary>Отставание выданного направления от сырого луча, 90-й процентиль, градусы
        /// (только соседние кадры направленной руки одной руки, скорость сырого луча от кадра
        /// к кадру больше 20 град/с; кадры удержания после опускания руки не входят, T110h6).</summary>
        public double RawLagP90Deg { get; }

        /// <summary>Строка журнала регрессии «cursor:» (T110h5): спокойные и двигающиеся кадры,
        /// честные пары, 99-й процентиль шага (градусы), доля шагов больше 0,36 градуса (проценты),
        /// размах за 1 секунду (градусы), отставание от сырого луча (градусы).</summary>
        public string LogLine()
        {
            var inv = CultureInfo.InvariantCulture;
            return "cursor: спокойных=" + CalmCount.ToString(inv)
                + " движений=" + MoveCount.ToString(inv)
                + " пар=" + HonestPairs.ToString(inv)
                + " шагов=" + StepCount.ToString(inv)
                + " p99ШагГрад=" + StepP99Deg.ToString("0.000", inv)
                + " доляШагов>0.36Град=" + (ShareStepsOverDeg * 100.0).ToString("0.00", inv) + "%"
                + " p90РазмахГрад=" + SpreadP90Deg.ToString("0.000", inv)
                + " p90ОтставаниеОтСырогоГрад=" + RawLagP90Deg.ToString("0.000", inv);
        }

        /// <summary>Азимут луча плечо → запястье в градусах, как его считает трекер:
        /// Atan2(vX, −vZ); нулевой луч — NaN.</summary>
        private static double AzimuthDeg(Vec3 shoulder, Vec3 wrist)
        {
            var v = wrist - shoulder;
            return v.Length < 1e-9
                ? double.NaN
                : Math.Atan2(v.X, -v.Z) * 180.0 / Math.PI;
        }

        /// <summary>Угол луча плечо → запястье над горизонтом в градусах, как его считает
        /// трекер: Atan2(vY, горизонтальная длина); нулевой луч — NaN (как у азимута).</summary>
        private static double ElevationDeg(Vec3 shoulder, Vec3 wrist)
        {
            var v = wrist - shoulder;
            return v.Length < 1e-9
                ? double.NaN
                : Math.Atan2(v.Y, Math.Sqrt((v.X * v.X) + (v.Z * v.Z))) * 180.0 / Math.PI;
        }

        /// <summary>Угол между направлениями двух лучей в градусах; нулевой луч — NaN.</summary>
        private static double AngleBetweenDeg(Vec3 shoulderA, Vec3 wristA, Vec3 shoulderB, Vec3 wristB)
        {
            var a = (wristA - shoulderA).Normalized();
            var b = (wristB - shoulderB).Normalized();
            if (a.Length < 0.5 || b.Length < 0.5)
            {
                return double.NaN; // Normalized нулевого луча — нулевой вектор
            }

            var dot = Vec3.Dot(a, b);
            return Math.Acos(Math.Max(-1.0, Math.Min(1.0, dot))) * 180.0 / Math.PI;
        }

        /// <summary>Скорость центрированного среднего азимута на каждом кадре, град/с: среднее
        /// азимутов половины окна после кадра против половины до кадра. В одной из половин кадров
        /// с азимутом нет — NaN (прежнее правило разметки, T111c).</summary>
        private static double[] MeanSpeedsDegPerSec(double[] azimuthDeg, IReadOnlyList<CursorFrameSample> frames)
        {
            var result = new double[frames.Count];
            for (var i = 0; i < frames.Count; i++)
            {
                var t = frames[i].Sec;
                var before = CenteredMeanAzimuthDeg(azimuthDeg, frames, t - MeanWindowHalfSec, t, azimuthDeg[i]);
                var after = CenteredMeanAzimuthDeg(azimuthDeg, frames, t, t + MeanWindowHalfSec, azimuthDeg[i]);
                result[i] = double.IsNaN(before) || double.IsNaN(after)
                    ? double.NaN
                    : Math.Abs(after - before) / MeanWindowHalfSec;
            }

            return result;
        }

        /// <summary>Центрированное среднее азимутов кадров окна [fromSec, toSec]: углы разворачиваются
        /// вокруг refAzDeg, чтобы 179 и −179 не дали 0. Кадров с азимутом в окне нет — NaN.</summary>
        private static double CenteredMeanAzimuthDeg(
            double[] azimuthDeg, IReadOnlyList<CursorFrameSample> frames, double fromSec, double toSec, double refAzDeg)
        {
            var sum = 0.0;
            var count = 0;
            for (var i = 0; i < frames.Count; i++)
            {
                if (double.IsNaN(azimuthDeg[i]) || frames[i].Sec < fromSec || frames[i].Sec > toSec)
                {
                    continue;
                }

                sum += WrapDegrees(azimuthDeg[i] - refAzDeg);
                count++;
            }

            return count == 0 ? double.NaN : refAzDeg + (sum / count);
        }

        /// <summary>Обе точки курсора кадра внутри экрана: доли 0..1 по обеим осям
        /// (NaN за сравнениями не проходит — попадания в плоскость нет).</summary>
        private static bool CursorInside(CursorFrameSample frame)
        {
            return frame.U >= 0.0 && frame.U <= 1.0 && frame.V >= 0.0 && frame.V <= 1.0;
        }

        /// <summary>Персентиль values по доле fraction (0..1) с линейной интерполяцией
        /// на отсортированной копии; пустой список — 0.</summary>
        private static double Percentile(List<double> values, double fraction)
        {
            if (values.Count == 0)
            {
                return 0.0;
            }

            var sorted = new List<double>(values);
            sorted.Sort();
            var pos = fraction * (sorted.Count - 1);
            var lo = (int)Math.Floor(pos);
            var hi = (int)Math.Ceiling(pos);
            return sorted[lo] + ((sorted[hi] - sorted[lo]) * (pos - lo));
        }

        /// <summary>Угол, приведённый к интервалу (−180, 180].</summary>
        private static double WrapDegrees(double deg)
        {
            var wrapped = deg - (360.0 * Math.Floor((deg + 180.0) / 360.0));
            return wrapped > 180.0 ? wrapped - 360.0 : wrapped;
        }
    }
}

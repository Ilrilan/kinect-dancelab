// Regression/CaptureMath.cs — чистая математика ожиданий регрессии capture (--regress capture),
// без окна; вынесена из класса окна (T111f8b, specs/player/trial-architecture.md, принцип 10).
using System;
using System.Collections.Generic;
using System.Linq;

namespace PlayerTrial
{
    /// <summary>Кадр протокола курсора (T111c): секунда записи, выданные трекером азимут и угол
    /// над горизонтом в градусах, точка курсора в пикселях окна.</summary>
    internal readonly struct CaptureCursorSample
    {
        public CaptureCursorSample(double sec, double azimuthDeg, double elevationDeg, double xPx, double yPx)
        {
            Sec = sec;
            AzimuthDeg = azimuthDeg;
            ElevationDeg = elevationDeg;
            XPx = xPx;
            YPx = yPx;
        }

        public double Sec { get; }
        public double AzimuthDeg { get; }
        public double ElevationDeg { get; }
        public double XPx { get; }
        public double YPx { get; }
    }

    /// <summary>Расчёт ожиданий регрессии capture (T111c): чистые функции без окна, их проверяет
    /// tests/DanceLab.View.Tests/CaptureRegressTests.cs.</summary>
    internal static class CaptureMath
    {
        /// <summary>Спокойный кадр: скорость центрированного среднего направления меньше 3 градусов в секунду.</summary>
        public const double CalmSpeedDegPerSec = 3.0;

        /// <summary>Кадр движения: скорость больше 20 градусов в секунду (спека trial-replay, «pointing»).</summary>
        public const double MoveSpeedDegPerSec = 20.0;

        /// <summary>Полширины окна среднего направления (±0,5 секунды).</summary>
        public const double MeanWindowHalfSec = 0.5;

        /// <summary>Шаг курсора больше этого числа пикселей считается прыжком (спокойные кадры, порог 1,0%).</summary>
        public const double StepOverPx = 10.0;

        /// <summary>Набор ожиданий регрессии capture для записи (T111c2).</summary>
        internal enum Expectations
        {
            None,
            Movements,
            Pointing
        }

        /// <summary>Выбор ожиданий по файлу записи (T111c2): маркер лежит в имени каталога записи
        /// (файл всегда skeleton.jsonl), поэтому ищем по всему пути, регистронезависимо:
        /// kinect_movements — Movements, kinect_pointing — Pointing, иначе None
        /// (спека trial-replay, «--regress capture»).</summary>
        public static Expectations ExpectationsOf(string? replayPath)
        {
            var path = replayPath ?? string.Empty;
            if (path.IndexOf("kinect_movements", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return Expectations.Movements;
            }

            if (path.IndexOf("kinect_pointing", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return Expectations.Pointing;
            }

            return Expectations.None;
        }

        /// <summary>Число событий в интервале секунд записи (границы входят).</summary>
        public static int CountEvents(IReadOnlyList<double> eventSecs, double fromSec, double toSec)
        {
            var count = 0;
            foreach (var t in eventSecs)
            {
                if (t >= fromSec && t <= toSec)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Центрированное среднее азимутов кадров окна [fromSec, toSec]: углы разворачиваются
        /// вокруг refAzDeg, чтобы 179 и −179 не дали 0. Кадров в окне нет — NaN.</summary>
        public static double CenteredMeanAzimuthDeg(
            IReadOnlyList<CaptureCursorSample> samples, double fromSec, double toSec, double refAzDeg)
        {
            var sum = 0.0;
            var count = 0;
            foreach (var s in samples)
            {
                if (s.Sec < fromSec || s.Sec > toSec)
                {
                    continue;
                }

                sum += WrapDegrees(s.AzimuthDeg - refAzDeg);
                count++;
            }

            return count == 0 ? double.NaN : refAzDeg + (sum / count);
        }

        /// <summary>Скорость центрированного среднего направления на каждом кадре, градусов
        /// в секунду: среднее азимутов половины окна после кадра против половины до кадра
        /// (центры половин разнесены на 0,5 секунды). В одной из половин кадров нет — NaN.</summary>
        public static double[] MeanSpeedsDegPerSec(IReadOnlyList<CaptureCursorSample> samples)
        {
            var result = new double[samples.Count];
            for (var i = 0; i < samples.Count; i++)
            {
                var t = samples[i].Sec;
                var before = CenteredMeanAzimuthDeg(samples, t - MeanWindowHalfSec, t, samples[i].AzimuthDeg);
                var after = CenteredMeanAzimuthDeg(samples, t, t + MeanWindowHalfSec, samples[i].AzimuthDeg);
                result[i] = double.IsNaN(before) || double.IsNaN(after)
                    ? double.NaN
                    : Math.Abs(after - before) / MeanWindowHalfSec;
            }

            return result;
        }

        /// <summary>Персентиль values по доле fraction (0..1) с линейной интерполяцией
        /// на отсортированной копии; пустой список — 0.</summary>
        public static double Percentile(IReadOnlyList<double> values, double fraction)
        {
            if (values.Count == 0)
            {
                return 0.0;
            }

            var sorted = values.OrderBy(v => v).ToList();
            var pos = fraction * (sorted.Count - 1);
            var lo = (int)Math.Floor(pos);
            var hi = (int)Math.Ceiling(pos);
            return sorted[lo] + ((sorted[hi] - sorted[lo]) * (pos - lo));
        }

        /// <summary>Индекс кадра, ближайшего по времени записи к samples[anchor].Sec + offsetSec; кадров нет — −1.</summary>
        private static int SampleNear(IReadOnlyList<CaptureCursorSample> samples, int anchor, double offsetSec)
        {
            var target = samples[anchor].Sec + offsetSec;
            var best = -1;
            var bestDiff = double.MaxValue;
            for (var i = 0; i < samples.Count; i++)
            {
                var diff = Math.Abs(samples[i].Sec - target);
                if (diff < bestDiff)
                {
                    bestDiff = diff;
                    best = i;
                }
            }

            return best;
        }

        /// <summary>Угол, приведённый к интервалу (−180, 180].</summary>
        public static double WrapDegrees(double deg)
        {
            var wrapped = deg - (360.0 * Math.Floor((deg + 180.0) / 360.0));
            return wrapped > 180.0 ? wrapped - 360.0 : wrapped;
        }

        /// <summary>Числа строки «cursor:» (T111c).</summary>
        internal sealed class CursorMetrics
        {
            public int CalmCount;          // спокойных кадров
            public int MoveCount;          // кадров движения
            public int StepCount;          // шагов между спокойными кадрами
            public double ShareStepsOverPx; // доля шагов больше 10 пикселей среди спокойных
            public double StepP99Px;       // 99-й процентиль шага, пиксели
            public double SpreadP90Deg;    // размах выданного направления за 1 секунду, p90, градусы
            public double LagP90Deg;       // отставание выданного направления от среднего, p90, градусы
        }
    }
}

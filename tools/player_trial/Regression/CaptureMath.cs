// Regression/CaptureMath.cs — чистая математика ожиданий регрессии capture (--regress capture),
// без окна; вынесена из класса окна (T111f8b, specs/player/trial-architecture.md, принцип 10).
// Пиксельный подсчёт курсора удалён (T111f8g): честные метрики курсора в tools/player_trial/CursorMetrics.cs.
using System;
using System.Collections.Generic;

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
    }
}

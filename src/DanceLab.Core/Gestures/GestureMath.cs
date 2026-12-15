using System;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Перевод направления курсора (specs/player/trial-gesture-menu.md, T74): углы наведения
    /// (радианы) в координаты окна и обратно. Вбок: YawHalfRad ведёт до края окна; вверх и вниз —
    /// разные масштабы (PitchUpRad, PitchDownRad); за пределами аргументы ограничиваются краями.
    /// </summary>
    public static class GestureMath
    {
        /// <summary>Экранные координаты курсора для углов наведения.</summary>
        public static (double X, double Y) ToScreen(double yawRad, double pitchRad, double width, double height)
        {
            var x = (width / 2.0) * (1.0 + Clamp(yawRad / GestureTracker.YawHalfRad, -1.0, 1.0));
            var pitch = pitchRad >= 0 ? pitchRad / GestureTracker.PitchUpRad : pitchRad / GestureTracker.PitchDownRad;
            var y = (height / 2.0) * (1.0 - Clamp(pitch, -1.0, 1.0));
            return (x, y);
        }

        /// <summary>Углы наведения для точки окна; обратен ToScreen (без ограничений аргументов).</summary>
        public static (double YawRad, double PitchRad) FromScreen(double x, double y, double width, double height)
        {
            var u = (x / (width / 2.0)) - 1.0;
            var v = 1.0 - (y / (height / 2.0));
            return (u * GestureTracker.YawHalfRad, v * (v >= 0 ? GestureTracker.PitchUpRad : GestureTracker.PitchDownRad));
        }

        private static double Clamp(double value, double min, double max)
        {
            return Math.Max(min, Math.Min(max, value));
        }
    }
}

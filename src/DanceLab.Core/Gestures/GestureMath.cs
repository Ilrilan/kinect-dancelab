using System;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Перевод направления курсора (specs/player/trial-gesture-menu.md, T74): углы наведения
    /// (радианы) в координаты окна и обратно. Вбок: YawHalfRad ведёт до края окна; вверх и вниз —
    /// разные масштабы (PitchUpRad, PitchDownRad); за пределами аргументы ограничиваются краями.
    /// Луч руки на плоскость экрана сцены — specs/player/trial-scene.md, «Ядро: луч руки
    /// и курсор по сцене»: ToScreen(AimRay, …) и FromScreen(…, ScreenPlane, …).
    /// </summary>
    public static class GestureMath
    {
        /// <summary>Курсор по каждой оси выходит за край окна не дальше этой доли.</summary>
        private const double CursorMargin = 0.10;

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

        /// <summary>
        /// Курсор по лучу руки на экран сцены (specs/player/trial-scene.md, «Ядро: луч руки и курсор
        /// по сцене»): пересечение луча с плоскостью экрана; координаты окна x = U · width,
        /// y = (1 − V) · height, доли ограничены отрезком от −0,1 до 1,1 по каждой оси.
        /// Пересечения нет (луч от экрана или параллелен ему) — null; какую точку взять вместо
        /// неё, решает вызывающий код окна, не ядро.
        /// </summary>
        public static (double X, double Y)? ToScreen(AimRay ray, ScreenPlane screen, double width, double height)
        {
            var hit = screen.Intersect(ray.Origin, ray.Direction);
            if (hit == null)
            {
                return null;
            }

            var u = Clamp(hit.Value.U, -CursorMargin, 1.0 + CursorMargin);
            var v = Clamp(hit.Value.V, -CursorMargin, 1.0 + CursorMargin);
            return (u * width, (1.0 - v) * height);
        }

        /// <summary>
        /// Луч руки на точку экрана, обратен ToScreen(AimRay, …): из плеча в точку экрана
        /// с долями u = x / width и v = 1 − y / height; x и y — уже доли окна (0..1 внутри окна),
        /// перевод пикселей в доли делает вызывающий код.
        /// </summary>
        public static AimRay FromScreen(double x, double y, ScreenPlane screen, Vec3 shoulder)
        {
            var target = screen.Point(x, y);
            return new AimRay(shoulder, (target - shoulder).Normalized());
        }

        private static double Clamp(double value, double min, double max)
        {
            return Math.Max(min, Math.Min(max, value));
        }
    }
}

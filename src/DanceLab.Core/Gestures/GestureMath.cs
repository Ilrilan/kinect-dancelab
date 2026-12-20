using System;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Курсор по лучу руки на экран сцены (specs/player/trial-scene.md, «Ядро: луч руки
    /// и курсор по сцене»): ToScreen(AimRay, …) и FromScreen(…, ScreenPlane, …).
    /// </summary>
    public static class GestureMath
    {
        /// <summary>Курсор по каждой оси выходит за край окна не дальше этой доли.</summary>
        private const double CursorMargin = 0.10;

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
        /// Луч указания на точку экрана, обратен ToScreen(AimRay, …): из точки origin (точка
        /// глаз, specs/player/trial-scene-change.md, S127) в точку экрана с долями
        /// u = x / width и v = 1 − y / height; x и y — уже доли окна (0..1 внутри окна),
        /// перевод пикселей в доли делает вызывающий код.
        /// </summary>
        public static AimRay FromScreen(double x, double y, ScreenPlane screen, Vec3 origin)
        {
            var target = screen.Point(x, y);
            return new AimRay(origin, (target - origin).Normalized());
        }

        private static double Clamp(double value, double min, double max)
        {
            return Math.Max(min, Math.Min(max, value));
        }
    }
}

using System;
using System.Collections.Generic;

namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Постановка задачи решателя экрана (T111f8sa3, дробление ScreenSolver.cs): точки экрана
    /// из показов, стороны экрана из диагонали, начальное приближение по умолчанию и
    /// расстояние точки до луча показа.
    /// </summary>
    internal static class ScreenTargetProblem
    {
        /// <summary>Точки экрана из показов: направления лучей нормализуются, расстояние точки до луча считается только для единичного направления.</summary>
        internal static List<AimPoint> PointsFromAims(IReadOnlyList<ScreenAim> aims)
        {
            var points = new List<AimPoint>(aims.Count);
            for (var i = 0; i < aims.Count; i++)
            {
                points.Add(new AimPoint(aims[i].U, aims[i].V, new AimRay(aims[i].Ray.Origin, aims[i].Ray.Direction.Normalized())));
            }

            return points;
        }

        /// <summary>Начальное приближение по умолчанию (specs/player/trial-scene.md, Contract): центр (0, 1,2, 0), азимут и наклон нули.</summary>
        internal static double[] DefaultStart() => new double[] { 0.0, 1.2, 0.0, 0.0, 0.0 };

        /// <summary>Стороны экрана из диагонали в дюймах: прямоугольник Aspect.</summary>
        internal static (double WidthM, double HeightM) Dimensions(double diagonalIn)
        {
            var diagonalM = diagonalIn * 0.0254;
            var heightM = diagonalM / Math.Sqrt((ScreenSolver.Aspect * ScreenSolver.Aspect) + 1.0);
            return (ScreenSolver.Aspect * heightM, heightM);
        }

        /// <summary>
        /// Расстояние от точки до луча (луч с единичным направлением): точка за началом луча
        /// меряется от начала луча. Без этого решатель находил зеркальную посадку экрана за плечом
        /// игрока, где перепутанный веер показов сходится так же хорошо, как правильный (T110s4).
        /// </summary>
        internal static double DistanceToRay(Vec3 point, AimRay ray)
        {
            var fromOrigin = point - ray.Origin;
            var t = Vec3.Dot(fromOrigin, ray.Direction);
            if (t <= 0.0)
            {
                return fromOrigin.Length;
            }

            var perpendicularSquared = Vec3.Dot(fromOrigin, fromOrigin) - (t * t);
            return Math.Sqrt(Math.Max(perpendicularSquared, 0.0));
        }
    }
}

using System;
using System.Collections.Generic;

namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Приёмка решения экрана (T111f8sa3, дробление ScreenSolver.cs): определяют ли показы экран
    /// (минимум показов, различных точек, не на одной прямой) и пробивают ли лучи лицевую
    /// сторону экрана под достаточным углом.
    /// </summary>
    internal static class ScreenSolveAcceptance
    {
        /// <summary>Минимальный косинус угла между лучом показа и нормалью экрана: луч, пробивающий лицевую сторону ближе 60 градусов к её плоскости, показом не считается (на глаз).</summary>
        internal const double MinIncidenceCos = 0.5;

        internal const double DegreesToRadians = Math.PI / 180.0;

        /// <summary>Минимум показов для SolveByTargets (specs/player/trial-scene.md, Contract, S112).</summary>
        private const int MinAimCount = 5;

        /// <summary>Минимум различных точек для SolveByTargets (specs/player/trial-scene.md, Contract, S112).</summary>
        private const int MinDistinctPoints = 3;

        /// <summary>Точки считаются различными, если расстояние между ними больше этого (доли экрана).</summary>
        private const double DistinctPointEpsilon = 1e-9;

        /// <summary>Три точки лежат на одной прямой, если площадь треугольника на них не больше этого (доли экрана в квадрате).</summary>
        private const double CollinearEpsilon = 1e-9;

        /// <summary>Определяют ли показы экран: не меньше пяти показов, не меньше трёх различных точек, не на одной прямой.</summary>
        internal static bool TargetsDetermineScreen(List<AimPoint> points)
        {
            if (points.Count < MinAimCount)
            {
                return false;
            }

            var distinct = new List<(double U, double V)>();
            foreach (var point in points)
            {
                var known = false;
                foreach (var other in distinct)
                {
                    var du = point.U - other.U;
                    var dv = point.V - other.V;
                    if (Math.Sqrt((du * du) + (dv * dv)) > DistinctPointEpsilon)
                    {
                        continue;
                    }

                    known = true;
                    break;
                }

                if (!known)
                {
                    distinct.Add((point.U, point.V));
                }
            }

            if (distinct.Count < MinDistinctPoints)
            {
                return false;
            }

            for (var i = 0; i < distinct.Count; i++)
            {
                for (var j = i + 1; j < distinct.Count; j++)
                {
                    for (var k = j + 1; k < distinct.Count; k++)
                    {
                        var ax = distinct[j].U - distinct[i].U;
                        var ay = distinct[j].V - distinct[i].V;
                        var bx = distinct[k].U - distinct[i].U;
                        var by = distinct[k].V - distinct[i].V;
                        if (Math.Abs((ax * by) - (ay * bx)) > CollinearEpsilon)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Остаток подгонки: расстояние точки до луча, когда луч пробивает лицевую сторону экрана
        /// под достаточным углом (косинус к нормали не меньше MinIncidenceCos); иначе — расстояние
        /// от точки до начала луча плюс недостающий до минимума косинус. Луч, идущий от экрана,
        /// вдоль него или скользящий по касательной, показом быть не может (ScreenPlane.Intersect
        /// отвергает лучи, не пробивающие лицевую сторону); без этого перепутанные показы садились
        /// на экран, развёрнутый к игроку ребром (T110s4).
        /// </summary>
        internal static double FitResidual(Vec3 point, AimRay ray, Vec3 normal)
        {
            var facing = -Vec3.Dot(ray.Direction, normal);
            if (facing >= MinIncidenceCos)
            {
                return ScreenTargetProblem.DistanceToRay(point, ray);
            }

            return (point - ray.Origin).Length + (MinIncidenceCos - facing);
        }

        /// <summary>Единичная нормаль лицевой стороны экрана (те же формулы осей, что в ScreenPlane).</summary>
        internal static Vec3 FrontNormal(double yawDeg, double pitchDeg)
        {
            var yaw = yawDeg * DegreesToRadians;
            var pitch = pitchDeg * DegreesToRadians;
            var u = new Vec3(Math.Cos(yaw), 0.0, -Math.Sin(yaw));
            var v = new Vec3(Math.Sin(yaw) * Math.Sin(pitch), Math.Cos(pitch), Math.Cos(yaw) * Math.Sin(pitch));
            return Vec3.Cross(u, v);
        }

        /// <summary>Посадка возможна, только если каждый луч пробивает лицевую сторону под достаточным углом.</summary>
        internal static bool FacingAccepts(ScreenPlane plane, List<AimPoint> points)
        {
            var normal = FrontNormal(plane.YawDeg, plane.PitchDeg);
            foreach (var point in points)
            {
                if (-Vec3.Dot(point.Ray.Direction, normal) < MinIncidenceCos)
                {
                    return false;
                }
            }

            return true;
        }
    }
}

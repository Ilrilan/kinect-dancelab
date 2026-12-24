// T111f8sa3: тесты приёмки решения решателя экрана (дробление ScreenSolver.cs).

using System;
using System.Collections.Generic;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Приёмка решения (T111f8sa3): минимум показов и точек, не на одной прямой; угол луча к нормали.</summary>
    public class ScreenSolveAcceptanceTests
    {
        private static readonly Vec3 Shoulder = new Vec3(0.1, 1.35, 2.7);

        private static readonly (double U, double V)[] Targets =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        /// <summary>(1) Показов меньше MinAimCount: экран не определяют.</summary>
        [Fact]
        public void FourPoints_DoNotDetermineScreen()
        {
            Assert.False(ScreenSolveAcceptance.TargetsDetermineScreen(Points(Targets, 4)));
        }

        /// <summary>(2) Показов достаточно, но различных точек меньше MinDistinctPoints: экран не определяют.</summary>
        [Fact]
        public void TwoDistinctPoints_DoNotDetermineScreen()
        {
            var targets = new List<(double U, double V)> { (0.2, 0.2), (0.8, 0.8) };
            var points = new List<AimPoint>();
            foreach (var i in new[] { 0, 1, 0, 1, 0, 1 })
            {
                points.Add(Point(targets[i]));
            }

            Assert.False(ScreenSolveAcceptance.TargetsDetermineScreen(points));
        }

        /// <summary>(3) Все различные точки на одной прямой: экран не определяют.</summary>
        [Fact]
        public void CollinearPoints_DoNotDetermineScreen()
        {
            var points = new List<AimPoint>();
            foreach (var fraction in new[] { 0.1, 0.2, 0.3, 0.4, 0.5, 0.8 })
            {
                points.Add(Point((fraction, fraction)));
            }

            Assert.False(ScreenSolveAcceptance.TargetsDetermineScreen(points));
        }

        /// <summary>(4) Пять показов на пять различных точек не на одной прямой: экран определяют.</summary>
        [Fact]
        public void FiveDistinctNonCollinearPoints_DetermineScreen()
        {
            Assert.True(ScreenSolveAcceptance.TargetsDetermineScreen(Points(Targets, Targets.Length)));
        }

        /// <summary>(5) FrontNormal при нулевых углах: (0, 0, 1); при ненулевых единичная.</summary>
        [Fact]
        public void FrontNormal_AtZeroAngles_IsUnitZ_AtOtherAngles_IsUnit()
        {
            Assert.Equal(new Vec3(0.0, 0.0, 1.0), ScreenSolveAcceptance.FrontNormal(0.0, 0.0));
            Assert.Equal(1.0, ScreenSolveAcceptance.FrontNormal(25.0, -7.5).Length, 12);
        }

        /// <summary>(6) FacingAccepts: лучи в лицевую сторону пропускает, луч вдоль нормали (от экрана) отвергает.</summary>
        [Fact]
        public void FacingAccepts_RejectsRayFacingAway_AcceptsProperRays()
        {
            var truth = Truth();
            var points = Points(Targets, Targets.Length);
            Assert.True(ScreenSolveAcceptance.FacingAccepts(truth, points));

            var normal = ScreenSolveAcceptance.FrontNormal(truth.YawDeg, truth.PitchDeg);
            var withAwayRay = new List<AimPoint> { points[0] };
            withAwayRay.Add(new AimPoint(points[1].U, points[1].V, new AimRay(points[1].Ray.Origin, normal)));
            Assert.False(ScreenSolveAcceptance.FacingAccepts(truth, withAwayRay));
        }

        /// <summary>(7) FitResidual: под достаточным углом — поперечное расстояние до луча; скользящий луч — расстояние от начала плюс недостающий косинус.</summary>
        [Fact]
        public void FitResidual_DistanceToRay_OrOriginPlusShortfall()
        {
            var normal = new Vec3(0.0, 0.0, 1.0);
            var facing = new AimRay(new Vec3(0.0, 0.0, 3.0), new Vec3(0.0, 0.0, -1.0));
            Assert.Equal(Math.Sqrt(0.05), ScreenSolveAcceptance.FitResidual(new Vec3(0.2, 0.1, 1.0), facing, normal), 12);

            var sliding = new AimRay(new Vec3(0.0, 0.0, 3.0), new Vec3(0.0, 1.0, 0.0));
            var expected = (new Vec3(0.2, 0.1, 1.0) - new Vec3(0.0, 0.0, 3.0)).Length + ScreenSolveAcceptance.MinIncidenceCos;
            Assert.Equal(expected, ScreenSolveAcceptance.FitResidual(new Vec3(0.2, 0.1, 1.0), sliding, normal), 12);
        }

        private static AimPoint Point((double U, double V) target)
        {
            var onScreen = Truth().Point(target.U, target.V);
            return new AimPoint(target.U, target.V, new AimRay(Shoulder, (onScreen - Shoulder).Normalized()));
        }

        private static List<AimPoint> Points((double U, double V)[] targets, int count)
        {
            var points = new List<AimPoint>();
            for (var i = 0; i < count; i++)
            {
                points.Add(Point(targets[i]));
            }

            return points;
        }

        private static ScreenPlane Truth()
        {
            var diagonalM = 65.0 * 0.0254;
            var heightM = diagonalM / Math.Sqrt((ScreenSolver.Aspect * ScreenSolver.Aspect) + 1.0);
            var widthM = ScreenSolver.Aspect * heightM;
            return new ScreenPlane(new Vec3(-0.4, 1.1, 0.2), 10.0, 3.0, widthM, heightM);
        }
    }
}

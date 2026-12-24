// T111f8sa3: тесты аналитических производных решателя экрана (дробление ScreenSolver.cs).

using System;
using System.Collections.Generic;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Производные (T111f8sa3): перпендикулярная составляющая, симметрия гессиана, нулевой градиент на решении.</summary>
    public class ScreenNewtonDerivativesTests
    {
        private static readonly Vec3 Shoulder = new Vec3(0.1, 1.35, 2.7);

        private static readonly (double U, double V)[] Targets =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        /// <summary>(1) Perpendicular убирает составляющую вдоль луча: скалярное произведение с направлением ноль.</summary>
        [Fact]
        public void Perpendicular_RemovesDirectionComponent()
        {
            var direction = new Vec3(0.0, 0.0, -1.0);
            var perpendicular = ScreenNewtonDerivatives.Perpendicular(direction, new Vec3(1.0, 2.0, -3.0));

            Assert.Equal(new Vec3(1.0, 2.0, 0.0), perpendicular);
            Assert.Equal(0.0, Vec3.Dot(perpendicular, direction), 12);
        }

        /// <summary>(2) Гессиан симметричен: H[k, l] равен H[l, k] на показах из реальной сцены.</summary>
        [Fact]
        public void LinearSystem_HessianIsSymmetric()
        {
            var truth = Truth();
            var (hessian, _) = ScreenNewtonDerivatives.LinearSystem(Params(truth), ExactPoints(truth), truth.WidthM, truth.HeightM);

            for (var k = 0; k < 5; k++)
            {
                for (var l = k + 1; l < 5; l++)
                {
                    Assert.True(Math.Abs(hessian[k, l] - hessian[l, k]) <= 1e-12 * Math.Max(1.0, Math.Abs(hessian[k, l])),
                        "hessian[" + k + ", " + l + "]=" + hessian[k, l] + " против hessian[" + l + ", " + k + "]=" + hessian[l, k]);
                }
            }
        }

        /// <summary>(3) На точном решении (точки лежат на своих лучах) градиент нулевой.</summary>
        [Fact]
        public void LinearSystem_AtExactSolution_GradientIsZero()
        {
            var truth = Truth();
            var (_, gradient) = ScreenNewtonDerivatives.LinearSystem(Params(truth), ExactPoints(truth), truth.WidthM, truth.HeightM);

            foreach (var component in gradient)
            {
                Assert.True(Math.Abs(component) < 1e-9, "компонента градиента " + component);
            }
        }

        /// <summary>(4) Диагональ гессиана на решении положительна: кривизна есть по каждому параметру.</summary>
        [Fact]
        public void LinearSystem_AtExactSolution_HessianDiagonalIsPositive()
        {
            var truth = Truth();
            var (hessian, _) = ScreenNewtonDerivatives.LinearSystem(Params(truth), ExactPoints(truth), truth.WidthM, truth.HeightM);

            for (var k = 0; k < 5; k++)
            {
                Assert.True(hessian[k, k] > 0.0, "диагональ [" + k + "]: " + hessian[k, k]);
            }
        }

        private static double[] Params(ScreenPlane plane) =>
            new double[] { plane.Center.X, plane.Center.Y, plane.Center.Z, plane.YawDeg, plane.PitchDeg };

        private static List<AimPoint> ExactPoints(ScreenPlane screen)
        {
            var points = new List<AimPoint>();
            foreach (var target in Targets)
            {
                var onScreen = screen.Point(target.U, target.V);
                points.Add(new AimPoint(target.U, target.V, new AimRay(Shoulder, (onScreen - Shoulder).Normalized())));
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

// T111f8sa3: тесты метода решения решателя экрана (дробление ScreenSolver.cs).

using System;
using System.Collections.Generic;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Метод решения (T111f8sa3): демпфированный Ньютон, остатки, решение системы 5 на 5.</summary>
    public class ScreenNewtonSolverTests
    {
        private static readonly Vec3 Shoulder = new Vec3(0.1, 1.35, 2.7);

        private static readonly (double U, double V)[] Targets =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        /// <summary>(1) Со старта, совпадающего с решением: сошёлся сразу, Ok, параметры не изменились.</summary>
        [Fact]
        public void Minimize_FromExactStart_StaysAtSolution()
        {
            var truth = Truth();
            var result = ScreenNewtonSolver.Minimize(Params(truth), ExactPoints(truth), (truth.WidthM, truth.HeightM));

            Assert.True(result.Ok, "средняя ошибка " + result.MeanResidualM);
            Assert.NotNull(result.Plane);
            Assert.Equal(truth.Center.X, result.Plane!.Center.X, 12);
            Assert.Equal(truth.Center.Y, result.Plane!.Center.Y, 12);
            Assert.Equal(truth.Center.Z, result.Plane!.Center.Z, 12);
            Assert.Equal(truth.YawDeg, result.Plane!.YawDeg, 12);
            Assert.Equal(truth.PitchDeg, result.Plane!.PitchDeg, 12);
        }

        /// <summary>(2) Со старта рядом с решением (в пределах проверенной воронки): доходит до истинной посадки.</summary>
        [Fact]
        public void Minimize_FromNearStart_RecoversTruth()
        {
            var truth = Truth();
            var near = new ScreenPlane(new Vec3(truth.Center.X + 0.1, truth.Center.Y - 0.1, truth.Center.Z + 0.1),
                truth.YawDeg + 5.0, truth.PitchDeg - 2.0, truth.WidthM, truth.HeightM);

            var result = ScreenNewtonSolver.Minimize(Params(near), ExactPoints(truth), (truth.WidthM, truth.HeightM));

            Assert.True(result.Ok, "средняя ошибка " + result.MeanResidualM);
            var centerError = (result.Plane!.Center - truth.Center).Length;
            Assert.True(centerError < 1e-3, "ошибка центра " + centerError);
            Assert.True(Math.Abs(result.Plane!.YawDeg - truth.YawDeg) < 0.01, "ошибка азимута " + result.Plane!.YawDeg);
            Assert.True(Math.Abs(result.Plane!.PitchDeg - truth.PitchDeg) < 0.01, "ошибка наклона " + result.Plane!.PitchDeg);
        }

        /// <summary>(3) Residuals на точном решении нулевые для каждого показа.</summary>
        [Fact]
        public void Residuals_AtExactSolution_AreZero()
        {
            var truth = Truth();
            var residuals = ScreenNewtonSolver.Residuals(Params(truth), ExactPoints(truth), truth.WidthM, truth.HeightM);

            Assert.Equal(5, residuals.Length);
            foreach (var residual in residuals)
            {
                Assert.True(Math.Abs(residual) < 1e-9, "остаток " + residual);
            }
        }

        /// <summary>(4) Sse — сумма квадратов остатков: на решении ноль, на сдвинутых параметрах положительна.</summary>
        [Fact]
        public void Sse_ZeroAtSolution_PositiveOffSolution()
        {
            var truth = Truth();
            var points = ExactPoints(truth);
            var shifted = Params(truth);
            shifted[0] += 0.3;

            Assert.True(ScreenNewtonSolver.Sse(Params(truth), points, truth.WidthM, truth.HeightM) < 1e-18);
            Assert.True(ScreenNewtonSolver.Sse(shifted, points, truth.WidthM, truth.HeightM) > 1e-6);
        }

        /// <summary>(5) MeanResidual на точном решении нулевой.</summary>
        [Fact]
        public void MeanResidual_AtExactSolution_IsZero()
        {
            var truth = Truth();
            var meanResidual = ScreenNewtonSolver.MeanResidual(truth, ExactPoints(truth), truth.WidthM, truth.HeightM);

            Assert.True(meanResidual < 1e-9, "средний остаток " + meanResidual);
        }

        /// <summary>(6) Solve5x5 решает диагональную систему точно.</summary>
        [Fact]
        public void Solve5x5_SolvesDiagonalSystem()
        {
            var matrix = new double[5, 5];
            for (var k = 0; k < 5; k++)
            {
                matrix[k, k] = k + 2.0;
            }

            var rightHand = new[] { 1.0, 1.0, 1.0, 1.0, 1.0 };
            var solution = ScreenNewtonSolver.Solve5x5(matrix, rightHand);

            Assert.NotNull(solution);
            for (var k = 0; k < 5; k++)
            {
                Assert.Equal(1.0 / (k + 2.0), solution![k], 12);
            }
        }

        /// <summary>(7) Solve5x5 на вырожденной системе возвращает null.</summary>
        [Fact]
        public void Solve5x5_SingularSystem_ReturnsNull()
        {
            Assert.Null(ScreenNewtonSolver.Solve5x5(new double[5, 5], new[] { 1.0, 1.0, 1.0, 1.0, 1.0 }));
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

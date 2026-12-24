using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using Xunit;
using static DanceLab.Core.Tests.SceneTestHelpers;

namespace DanceLab.Core.Tests
{
    public partial class SceneTests
    {
        /// <summary>Четыре показа вместо пяти: решение не определено, Ok ложно.</summary>
        [Fact]
        public void ScreenSolverByTargets_FourAims_Fails()
        {
            var truth = Truth();
            var aims = CalibrationAims(truth, AimShoulder);
            aims.RemoveAt(aims.Count - 1);

            var result = ScreenSolver.SolveByTargets(aims, TrueDiagonalIn, null);

            Assert.False(result.Ok);
            Assert.Null(result.Plane);
        }

        /// <summary>Пять показов на две точки: решение не определено, Ok ложно.</summary>
        [Fact]
        public void ScreenSolverByTargets_FiveAimsOnTwoPoints_Fails()
        {
            var truth = Truth();
            var aims = new List<ScreenAim>();
            for (var i = 0; i < 3; i++)
            {
                aims.Add(TargetAim(truth, CalibrationTargets[0], AimShoulder));
            }

            aims.Add(TargetAim(truth, CalibrationTargets[1], AimShoulder));
            aims.Add(TargetAim(truth, CalibrationTargets[1], AimShoulder));

            var result = ScreenSolver.SolveByTargets(aims, TrueDiagonalIn, null);

            Assert.False(result.Ok);
            Assert.Null(result.Plane);
        }

        /// <summary>Точки на одной прямой: решение не определено, Ok ложно.</summary>
        [Fact]
        public void ScreenSolverByTargets_CollinearPoints_Fails()
        {
            var truth = Truth();
            var diagonal = new[] { (0.1, 0.1), (0.3, 0.3), (0.5, 0.5), (0.7, 0.7), (0.9, 0.9) };
            var aims = new List<ScreenAim>();
            foreach (var target in diagonal)
            {
                aims.Add(TargetAim(truth, target, AimShoulder));
            }

            var result = ScreenSolver.SolveByTargets(aims, TrueDiagonalIn, null);

            Assert.False(result.Ok);
            Assert.Null(result.Plane);
        }

        /// <summary>Две точки перепутаны: средняя ошибка больше MaxResidualM, Ok ложно.</summary>
        [Fact]
        public void ScreenSolverByTargets_SwappedTargets_FailsWithBigResidual()
        {
            var truth = Truth();
            var aims = new List<ScreenAim>();
            foreach (var target in CalibrationTargets)
            {
                var shown = target;
                if (target == CalibrationTargets[1])
                {
                    shown = CalibrationTargets[2];
                }
                else if (target == CalibrationTargets[2])
                {
                    shown = CalibrationTargets[1];
                }

                aims.Add(new ScreenAim(target.U, target.V, GestureMath.FromScreen(shown.U, shown.V, truth, AimShoulder)));
            }

            var result = ScreenSolver.SolveByTargets(aims, TrueDiagonalIn, null);

            Assert.False(result.Ok);
            Assert.True(result.MeanResidualM > ScreenSolver.MaxResidualM,
                $"средняя ошибка {result.MeanResidualM} не больше {ScreenSolver.MaxResidualM}");
        }

        /// <summary>ResidualM точного показа равна нулю (допуск 0,000001 метра).</summary>
        [Fact]
        public void ScreenSolver_ResidualM_ExactAim_IsZero()
        {
            var truth = Truth();
            var aim = TargetAim(truth, CalibrationTargets[0], AimShoulder);

            var residual = ScreenSolver.ResidualM(truth, aim);

            AssertNear(0.0, residual, 0.000001, "смещение точного показа");
        }

        /// <summary>ResidualM луча, сдвинутого параллельно на 0,03 метра, равна 0,03 (допуск 0,000001 метра).</summary>
        [Fact]
        public void ScreenSolver_ResidualM_ParallelShiftedRay_IsShiftDistance()
        {
            var truth = Truth();
            var target = CalibrationTargets[0];
            var ray = GestureMath.FromScreen(target.U, target.V, truth, AimShoulder);
            var perpendicular = Vec3.Cross(ray.Direction, new Vec3(0.0, 1.0, 0.0)).Normalized();
            var shifted = new AimRay(ray.Origin + (perpendicular * 0.03), ray.Direction);

            var residual = ScreenSolver.ResidualM(truth, new ScreenAim(target.U, target.V, shifted));

            AssertNear(0.03, residual, 0.000001, "смещение сдвинутого луча");
        }
    }
}

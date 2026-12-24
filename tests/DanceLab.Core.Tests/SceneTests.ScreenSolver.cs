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
        /// <summary>Тесты решателя по углам удалены вместе с ScreenSolver.Solve и ScreenCorner
        /// (T110s2, правка 19.12.2026: показ по углам заменён итеративной калибровкой по точкам).</summary>

        // Решатель по точкам (S112, правка 19.12.2026): игрок стоит на месте и показывает
        // вытянутой рукой на пять точек калибровки (центр и четыре ближе к углам); экран
        // строится по показам и уточняется проходами (specs/player/trial-scene.md, «Тесты»).

        /// <summary>Точные лучи из плеча на пять точек калибровки восстанавливают экран без начального приближения.</summary>
        [Fact]
        public void ScreenSolverByTargets_ExactRays_NoStart_RecoversPlane()
        {
            var truth = Truth();

            var result = ScreenSolver.SolveByTargets(CalibrationAims(truth, AimShoulder), TrueDiagonalIn, null);

            AssertByTargetsRecovered(result, truth);
        }

        /// <summary>То же с начальным приближением, сдвинутым на полметра и повёрнутым на 15 градусов.</summary>
        [Fact]
        public void ScreenSolverByTargets_ExactRays_ShiftedStart_RecoversPlane()
        {
            var truth = Truth();
            var shift = new Vec3(0.3, 0.3, 0.4).Normalized() * 0.5;
            var start = new ScreenPlane(truth.Center + shift, TrueYawDeg + 15.0, TruePitchDeg, truth.WidthM, truth.HeightM);

            var result = ScreenSolver.SolveByTargets(CalibrationAims(truth, AimShoulder), TrueDiagonalIn, start);

            AssertByTargetsRecovered(result, truth);
        }

        /// <summary>Экран подальше от сенсора (центр (0,6; 1,3; −2,6), азимут −12 градусов) без начального приближения.</summary>
        [Fact]
        public void ScreenSolverByTargets_FarScreen_NoStart_RecoversPlane()
        {
            var farCenter = new Vec3(0.6, 1.3, -2.6);
            var truth = Truth(farCenter, -12.0, TruePitchDeg);
            var shoulder = new Vec3(0.2, ShoulderHeightM, 2.4);

            var result = ScreenSolver.SolveByTargets(CalibrationAims(truth, shoulder), TrueDiagonalIn, null);

            AssertByTargetsRecovered(result, truth);
        }

        /// <summary>Постоянная ошибка указания (2 градуса по азимуту, 1,5 вниз) поглощается решателем.</summary>
        [Fact]
        public void ScreenSolverByTargets_ConstantAimError_Absorbed()
        {
            var truth = Truth();
            var aims = new List<ScreenAim>();
            foreach (var aim in CalibrationAims(truth, AimShoulder))
            {
                aims.Add(new ScreenAim(aim.U, aim.V, Retargeted(aim.Ray, 2.0, 1.5)));
            }

            var result = ScreenSolver.SolveByTargets(aims, TrueDiagonalIn, null);

            Assert.True(result.Ok, $"Ok ложно: средняя ошибка {result.MeanResidualM}");
            Assert.NotNull(result.Plane);
            foreach (var aim in aims)
            {
                var residual = ScreenSolver.ResidualM(result.Plane!, aim);
                Assert.True(residual < 0.005, $"смещение показа ({aim.U}; {aim.V}) {residual} не меньше 0,005");
            }
        }

        /// <summary>Шум направления 1 градус, четыре прохода по пять показов: среднее меньше 0,10, центр меньше 0,15, Ok истинно.</summary>
        [Fact]
        public void ScreenSolverByTargets_NoisyAims_FourPasses_WithinTolerance()
        {
            var truth = Truth();
            var all = NoisyAims(truth);

            var result = ScreenSolver.SolveByTargets(all, TrueDiagonalIn, null);

            Assert.True(result.Ok, $"Ok ложно: средняя ошибка {result.MeanResidualM}");
            Assert.NotNull(result.Plane);
            Assert.True(result.MeanResidualM < 0.10, $"среднее расстояние {result.MeanResidualM} не меньше 0,10");
            var centerError = (result.Plane!.Center - truth.Center).Length;
            Assert.True(centerError < 0.15, $"ошибка центра {centerError} не меньше 0,15");
        }

        /// <summary>Решение по всем двадцати показам не зависит от начального приближения (разница меньше 0,001 метра).</summary>
        [Fact]
        public void ScreenSolverByTargets_NoisyAims_IndependentOfStart()
        {
            var truth = Truth();
            var all = NoisyAims(truth);
            var firstPass = ScreenSolver.SolveByTargets(all.GetRange(0, 5), TrueDiagonalIn, null);
            Assert.True(firstPass.Ok, $"первый проход не сошёлся: средняя ошибка {firstPass.MeanResidualM}");

            var withStart = ScreenSolver.SolveByTargets(all, TrueDiagonalIn, firstPass.Plane);
            var noStart = ScreenSolver.SolveByTargets(all, TrueDiagonalIn, null);

            Assert.True(withStart.Ok, $"Ok ложно со стартом: средняя ошибка {withStart.MeanResidualM}");
            Assert.True(noStart.Ok, $"Ok ложно без старта: средняя ошибка {noStart.MeanResidualM}");
            var difference = (withStart.Plane!.Center - noStart.Plane!.Center).Length;
            Assert.True(difference < 0.001, $"разница решений {difference} не меньше 0,001");
        }

        /// <summary>Общая проверка восстановления экрана по точкам: допуски спеки (центр 0,01, углы 0,5, среднее 0,001).</summary>
        private static void AssertByTargetsRecovered(ScreenSolveResult result, ScreenPlane truth)
        {
            Assert.True(result.Ok, $"Ok ложно: средняя ошибка {result.MeanResidualM}");
            Assert.NotNull(result.Plane);
            var centerError = (result.Plane!.Center - truth.Center).Length;
            Assert.True(centerError < 0.01, $"ошибка центра {centerError} не меньше 0,01");
            AssertNear(truth.YawDeg, result.Plane.YawDeg, 0.5, "азимут");
            AssertNear(truth.PitchDeg, result.Plane.PitchDeg, 0.5, "наклон");
            Assert.True(result.MeanResidualM < 0.001, $"средняя ошибка {result.MeanResidualM} не меньше 0,001");
        }

        private const double ShoulderHeightM = 1.4;

        /// <summary>Поворот направления на 1 градус вокруг случайной оси (поворот Родрига).</summary>
        private static AimRay Noised(AimRay ray, Random random)
        {
            Vec3 axis;
            do
            {
                axis = new Vec3((random.NextDouble() * 2.0) - 1.0, (random.NextDouble() * 2.0) - 1.0, (random.NextDouble() * 2.0) - 1.0);
            }
            while (axis.Length < 0.1);

            axis = axis.Normalized();
            var angleRad = Math.PI / 180.0;
            var cos = Math.Cos(angleRad);
            var sin = Math.Sin(angleRad);
            var rotated = (ray.Direction * cos)
                + (Vec3.Cross(axis, ray.Direction) * sin)
                + (axis * (Vec3.Dot(axis, ray.Direction) * (1.0 - cos)));
            return new AimRay(ray.Origin, rotated.Normalized());
        }

        /// <summary>Четыре прохода по пять показов с шумом направления 1 градус (фиксированное зерно), как в спеке.</summary>
        private static List<ScreenAim> NoisyAims(ScreenPlane screen)
        {
            var random = new Random(20261219);
            var aims = new List<ScreenAim>();
            for (var pass = 0; pass < 4; pass++)
            {
                foreach (var target in CalibrationTargets)
                {
                    var ray = GestureMath.FromScreen(target.U, target.V, screen, AimShoulder);
                    aims.Add(new ScreenAim(target.U, target.V, Noised(ray, random)));
                }
            }

            return aims;
        }

        /// <summary>Постоянная ошибка указания: поворот направления на yawDeg по азимуту и downDeg вниз (в вертикальной плоскости луча).</summary>
        private static AimRay Retargeted(AimRay ray, double yawDeg, double downDeg)
        {
            var d = ray.Direction;
            var yaw = yawDeg * Math.PI / 180.0;
            var yawed = new Vec3((d.X * Math.Cos(yaw)) + (d.Z * Math.Sin(yaw)), d.Y, (-d.X * Math.Sin(yaw)) + (d.Z * Math.Cos(yaw)));
            var right = Vec3.Cross(new Vec3(0.0, 1.0, 0.0), yawed).Normalized();
            var down = downDeg * Math.PI / 180.0;
            var cos = Math.Cos(down);
            var sin = Math.Sin(down);
            var tilted = (yawed * cos)
                + (Vec3.Cross(right, yawed) * sin)
                + (right * (Vec3.Dot(right, yawed) * (1.0 - cos)));
            return new AimRay(ray.Origin, tilted.Normalized());
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Ядро геометрии комнаты (specs/player/trial-scene.md, раздел Contract, «Тесты», T109q): пол,
    /// плоскость экрана, решатель ScreenSolver по восьми лучам, хранилище сцены.
    /// </summary>
    public class SceneTests : IDisposable
    {
        private const double TrueDiagonalIn = 65.0;
        private const double TrueYawDeg = 10.0;
        private const double TruePitchDeg = 3.0;
        private const double ShoulderHeightM = 1.4;

        /// <summary>Плечо игрока в тестах решателя по точкам (S112): игрок стоит лицом к экрану на своём месте.</summary>
        private static readonly Vec3 AimShoulder = new Vec3(0.1, 1.35, 2.7);

        /// <summary>Пять точек калибровки (S112): центр и четыре точки ближе к углам, порядок показа.</summary>
        private static readonly (double U, double V)[] CalibrationTargets =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        private static readonly Vec3 TrueCenter = new Vec3(-0.4, 1.1, 0.2);

        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public SceneTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-scene-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(_dir, true);
            }
            catch
            {
                // каталог во временной папке: мгновенная занятость Windows не должна ломать тест
            }
        }

        [Fact]
        public void FloorGeometry_FromPlane_GivesHeightAndZeroTilts()
        {
            var floor = FloorGeometry.FromPlane(0, -1, 0, 1.2);

            AssertNear(1.2, floor.SensorHeightM, 1e-9, "высота");
            AssertNear(0.0, floor.PitchDeg, 1e-9, "тангаж");
            AssertNear(0.0, floor.RollDeg, 1e-9, "крен");
        }

        /// <summary>Нормаль, повёрнутая вокруг X на 5 градусов, даёт тангаж 5 и крен 0; вокруг Z — наоборот.</summary>
        [Fact]
        public void FloorGeometry_FromPlane_FiveDegreeTilts()
        {
            var angle = 5.0 * Math.PI / 180.0;
            var sin = Math.Sin(angle);
            var cos = Math.Cos(angle);

            var pitched = FloorGeometry.FromPlane(0, cos, sin, -1.5);
            AssertNear(5.0, pitched.PitchDeg, 1e-6, "тангаж");
            AssertNear(0.0, pitched.RollDeg, 1e-6, "крен");
            AssertNear(1.5, pitched.SensorHeightM, 1e-9, "высота");

            var rolled = FloorGeometry.FromPlane(-sin, cos, 0, 0.8);
            AssertNear(0.0, rolled.PitchDeg, 1e-6, "тангаж");
            AssertNear(5.0, rolled.RollDeg, 1e-6, "крен");
        }

        [Fact]
        public void ScreenPlane_Point_GivesEdgesFromSpec()
        {
            var screen = new ScreenPlane(new Vec3(0, 1.2, 0), 0, 0, 1.439, 0.809);

            var bottomLeft = screen.Point(0, 0);
            AssertNear(-0.7195, bottomLeft.X, 1e-9, "левый край X");
            AssertNear(0.7955, bottomLeft.Y, 1e-9, "низ Y");
            AssertNear(0.0, bottomLeft.Z, 1e-9, "низ Z");

            var topRight = screen.Point(1, 1);
            AssertNear(0.7195, topRight.X, 1e-9, "правый край X");
            AssertNear(1.6045, topRight.Y, 1e-9, "верх Y");
            AssertNear(0.0, topRight.Z, 1e-9, "верх Z");
        }

        [Fact]
        public void ScreenPlane_Intersect_CrossingGivesPointAwayGivesNull()
        {
            var screen = new ScreenPlane(new Vec3(0, 1.2, 0), 0, 0, 1.439, 0.809);

            var hit = screen.Intersect(new Vec3(0, 1.2, 2.5), new Vec3(0, 0, -1));
            Assert.NotNull(hit);
            AssertNear(0.5, hit!.Value.U, 1e-9, "пересечение U");
            AssertNear(0.5, hit!.Value.V, 1e-9, "пересечение V");

            Assert.Null(screen.Intersect(new Vec3(0, 1.2, 2.5), new Vec3(0, 0, 1)));
        }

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

        [Fact]
        public void WithMethods_ReplaceFieldsAndDates()
        {
            var calibrated = Utc(2026, 12, 18, 9, 0, 0);
            var checkedUtc = Utc(2026, 12, 18, 10, 0, 0);
            var screen = new ScreenPlane(new Vec3(0, 1.2, 0), 0, 0, 1.439, 0.809);

            var updated = SceneSettings.Empty
                .WithDiagonal(70.0)
                .WithScreen(screen, calibrated)
                .WithFloor(new FloorInfo(1.1, 1.0, -1.0))
                .WithFacing(8.0, new Vec3(0, 0, 2.6))
                .WithCheck(0.05, checkedUtc);

            Assert.Equal(70.0, updated.DiagonalIn);
            Assert.Equal(utcSeconds(calibrated), utcSeconds(updated.CalibratedUtc!.Value));
            Assert.Equal(1.439, updated.Screen!.WidthM);
            Assert.Equal(1.1, updated.Floor!.SensorHeightM);
            Assert.Equal(-1.0, updated.Floor.RollDeg);
            Assert.Equal(8.0, updated.FacingDeg);
            Assert.Equal(new Vec3(0, 0, 2.6), updated.PlayerStart);
            Assert.Equal(0.05, updated.CheckErrorM);
            Assert.Equal(utcSeconds(checkedUtc), utcSeconds(updated.CheckedUtc!.Value));
            Assert.Single(updated.Sensors);
            Assert.Equal("kinect", updated.Sensors[0]);
        }

        /// <summary>Полный набор полем пишется и читается обратно (specs/player/trial-scene.md, «Тесты»).</summary>
        [Fact]
        public void Store_FullSettings_RoundTrip()
        {
            var screen = new ScreenPlane(new Vec3(-0.4, 1.1, 0.2), 10.0, 3.0, 1.439, 0.809);
            var floor = new FloorInfo(1.15, 2.5, -1.5);
            var settings = new SceneSettings(
                70.0, screen, floor, 12.5, new Vec3(0.1, 0.0, 2.5), 0.08,
                Utc(2026, 12, 18, 10, 0, 0), Utc(2026, 12, 18, 10, 5, 0),
                new[] { "kinect", "nuitrack" });
            var previous = SceneSettings.Empty.WithDiagonal(65.0);
            var path = Path.Combine(_dir, "scene.json");

            SceneStore.Save(path, new SceneStoreState(settings, new[] { previous }));
            var loaded = SceneStore.Load(path);

            Assert.Equal(70.0, loaded.Current.DiagonalIn);
            Assert.NotNull(loaded.Current.Screen);
            var loadedScreen = loaded.Current.Screen!;
            AssertNear(-0.4, loadedScreen.Center.X, 1e-9, "центр экрана X");
            AssertNear(1.1, loadedScreen.Center.Y, 1e-9, "центр экрана Y");
            AssertNear(0.2, loadedScreen.Center.Z, 1e-9, "центр экрана Z");
            AssertNear(10.0, loadedScreen.YawDeg, 1e-9, "азимут экрана");
            AssertNear(3.0, loadedScreen.PitchDeg, 1e-9, "наклон экрана");
            AssertNear(1.439, loadedScreen.WidthM, 1e-9, "ширина экрана");
            AssertNear(0.809, loadedScreen.HeightM, 1e-9, "высота экрана");
            // Диагональ выводится из сторон: 1.439 и 0.809 из примера спеки дают 64.993 дюйма, не ровно 65.
            var diagonalOfSpec = Math.Sqrt((1.439 * 1.439) + (0.809 * 0.809)) / 0.0254;
            AssertNear(diagonalOfSpec, loadedScreen.DiagonalIn, 1e-6, "диагональ экрана");
            Assert.NotNull(loaded.Current.Floor);
            AssertNear(1.15, loaded.Current.Floor!.SensorHeightM, 1e-9, "высота сенсора");
            AssertNear(2.5, loaded.Current.Floor.PitchDeg, 1e-9, "тангаж пола");
            AssertNear(-1.5, loaded.Current.Floor.RollDeg, 1e-9, "крен пола");
            Assert.Equal(12.5, loaded.Current.FacingDeg);
            Assert.Equal(new Vec3(0.1, 0.0, 2.5), loaded.Current.PlayerStart);
            Assert.Equal(0.08, loaded.Current.CheckErrorM);
            AssertDate(Utc(2026, 12, 18, 10, 0, 0), loaded.Current.CalibratedUtc);
            AssertDate(Utc(2026, 12, 18, 10, 5, 0), loaded.Current.CheckedUtc);
            Assert.Equal(2, loaded.Current.Sensors.Count);
            Assert.Equal("kinect", loaded.Current.Sensors[0]);
            Assert.Equal("nuitrack", loaded.Current.Sensors[1]);
            Assert.Single(loaded.Versions);
            Assert.Equal(65.0, loaded.Versions[0].DiagonalIn);
        }

        /// <summary>Screen null и FacingDeg NaN читаются как null и NaN; NaN пишется как null.</summary>
        [Fact]
        public void Store_ScreenNullAndNan_WrittenAsNull()
        {
            var path = Path.Combine(_dir, "scene.json");

            SceneStore.Save(path, new SceneStoreState(SceneSettings.Empty, new SceneSettings[0]));
            var text = File.ReadAllText(path);
            Assert.Contains("\"facingDeg\": null", text, StringComparison.Ordinal);
            Assert.Contains("\"checkErrorM\": null", text, StringComparison.Ordinal);

            var loaded = SceneStore.Load(path);

            Assert.Null(loaded.Current.Screen);
            Assert.Null(loaded.Current.Floor);
            Assert.Null(loaded.Current.PlayerStart);
            Assert.Null(loaded.Current.CalibratedUtc);
            Assert.Null(loaded.Current.CheckedUtc);
            Assert.True(double.IsNaN(loaded.Current.FacingDeg), "FacingDeg не NaN");
            Assert.True(double.IsNaN(loaded.Current.CheckErrorM), "CheckErrorM не NaN");
            Assert.Equal(SceneSettings.DefaultDiagonalIn, loaded.Current.DiagonalIn);
            Assert.Single(loaded.Current.Sensors);
            Assert.Equal("kinect", loaded.Current.Sensors[0]);
            Assert.Empty(loaded.Versions);
        }

        [Fact]
        public void Store_UnknownField_IsIgnored()
        {
            var path = Path.Combine(_dir, "scene.json");
            File.WriteAllText(path, @"{
  ""formatVersion"": 1,
  ""extra"": true,
  ""current"": {
    ""diagonalIn"": 72,
    ""extraField"": 5
  },
  ""versions"": []
}");

            var loaded = SceneStore.Load(path);

            Assert.Equal(72.0, loaded.Current.DiagonalIn);
            Assert.Null(loaded.Current.Screen);
            Assert.Null(loaded.Current.Floor);
            Assert.True(double.IsNaN(loaded.Current.FacingDeg));
            Assert.Empty(loaded.Versions);
        }

        [Fact]
        public void Store_DamagedFile_GivesEmpty()
        {
            var empty = Path.Combine(_dir, "empty.json");
            var broken = Path.Combine(_dir, "broken.json");
            var otherVersion = Path.Combine(_dir, "version99.json");
            var noVersion = Path.Combine(_dir, "no-version.json");
            var currentNotObject = Path.Combine(_dir, "current-not-object.json");
            File.WriteAllText(empty, "");
            File.WriteAllText(broken, "{ это не json");
            File.WriteAllText(otherVersion, "{\"formatVersion\": 99, \"current\": null, \"versions\": []}");
            File.WriteAllText(noVersion, "{\"current\": {\"diagonalIn\": 70}, \"versions\": []}");
            File.WriteAllText(currentNotObject, "{\"formatVersion\": 1, \"current\": 5, \"versions\": []}");

            foreach (var path in new[] { empty, broken, otherVersion, noVersion, currentNotObject })
            {
                var loaded = SceneStore.Load(path);
                Assert.Null(loaded.Current.Screen);
                Assert.True(double.IsNaN(loaded.Current.FacingDeg));
                Assert.Empty(loaded.Versions);
            }
        }

        [Fact]
        public void Load_MissingFile_ReturnsEmpty()
        {
            var loaded = SceneStore.Load(Path.Combine(_dir, "missing.json"));

            Assert.Null(loaded.Current.Screen);
            Assert.True(double.IsNaN(loaded.Current.FacingDeg));
            Assert.Empty(loaded.Versions);
        }

        /// <summary>Версии копятся: каждая новая калибровка дописывает прежний Current (specs/player/trial-scene.md, S110).</summary>
        [Fact]
        public void Store_Versions_AccumulateOnNewCurrent()
        {
            var path = Path.Combine(_dir, "scene.json");
            var first = SceneSettings.Empty.WithDiagonal(65.0).WithFloor(new FloorInfo(1.0, 0.0, 0.0));
            var second = first.WithDiagonal(70.0);
            var third = second.WithDiagonal(75.0);

            SceneStore.Save(path, new SceneStoreState(first, new SceneSettings[0]));
            var loaded = SceneStore.Load(path);
            Assert.Empty(loaded.Versions);
            Assert.Equal(65.0, loaded.Current.DiagonalIn);

            var withSecond = loaded.WithCurrent(second);
            Assert.Single(withSecond.Versions);
            SceneStore.Save(path, withSecond);
            loaded = SceneStore.Load(path);
            Assert.Single(loaded.Versions);
            Assert.Equal(65.0, loaded.Versions[0].DiagonalIn);
            Assert.NotNull(loaded.Versions[0].Floor);
            Assert.Equal(70.0, loaded.Current.DiagonalIn);

            var withThird = loaded.WithCurrent(third);
            Assert.Equal(2, withThird.Versions.Count);
            SceneStore.Save(path, withThird);
            loaded = SceneStore.Load(path);
            Assert.Equal(2, loaded.Versions.Count);
            Assert.Equal(65.0, loaded.Versions[0].DiagonalIn);
            Assert.Equal(70.0, loaded.Versions[1].DiagonalIn);
            Assert.Equal(75.0, loaded.Current.DiagonalIn);
        }

        // Файл сцены версии 2 (specs/player/trial-scene-change.md, Contract «Ядро: хранилище
        // сцены», S129): версия 1 читается без экрана, ошибки проверки и дат калибровки/проверки,
        // версия 2 целиком, запись после чтения версии 1 пишет версию 2.

        /// <summary>Файл версии 1: Screen null, CheckErrorM NaN, CalibratedUtc и CheckedUtc null
        /// в текущей версии и во всех сохранённых версиях (экрана и проверки нет — дат быть
        /// не должно, замечание первого контура T110af3a); диагональ, пол, направление корпуса
        /// и точка игрока читаются как прежде.</summary>
        [Fact]
        public void Store_FormatVersion1_ScreenCheckErrorAndDatesNotRead()
        {
            var path = Path.Combine(_dir, "scene-v1.json");
            File.WriteAllText(path, @"{
  ""formatVersion"": 1,
  ""current"": {
    ""diagonalIn"": 70,
    ""screen"": { ""centerX"": -0.4, ""centerY"": 1.1, ""centerZ"": 0.2, ""yawDeg"": 10, ""pitchDeg"": 3, ""widthM"": 1.439, ""heightM"": 0.809 },
    ""floor"": { ""sensorHeightM"": 1.15, ""pitchDeg"": 2.5, ""rollDeg"": -1.5 },
    ""facingDeg"": 12.5,
    ""playerStart"": { ""x"": 0.1, ""y"": 0.0, ""z"": 2.5 },
    ""checkErrorM"": 0.08,
    ""calibratedUtc"": ""2026-12-18T10:00:00Z"",
    ""checkedUtc"": ""2026-12-18T10:05:00Z"",
    ""sensors"": [""kinect""]
  },
  ""versions"": [
    { ""diagonalIn"": 65, ""screen"": { ""centerX"": 0, ""centerY"": 1.0, ""centerZ"": 0.3, ""yawDeg"": 0, ""pitchDeg"": 0, ""widthM"": 1.439, ""heightM"": 0.809 }, ""checkErrorM"": 0.11 }
  ]
}");

            var loaded = SceneStore.Load(path);

            Assert.Null(loaded.Current.Screen);
            Assert.True(double.IsNaN(loaded.Current.CheckErrorM), "CheckErrorM текущей версии не NaN");
            Assert.Null(loaded.Current.CalibratedUtc);
            Assert.Null(loaded.Current.CheckedUtc);
            Assert.Equal(70.0, loaded.Current.DiagonalIn);
            Assert.NotNull(loaded.Current.Floor);
            AssertNear(1.15, loaded.Current.Floor!.SensorHeightM, 1e-9, "высота сенсора пола");
            AssertNear(2.5, loaded.Current.Floor.PitchDeg, 1e-9, "тангаж пола");
            AssertNear(-1.5, loaded.Current.Floor.RollDeg, 1e-9, "крен пола");
            Assert.Equal(12.5, loaded.Current.FacingDeg);
            Assert.Equal(new Vec3(0.1, 0.0, 2.5), loaded.Current.PlayerStart);
            Assert.Single(loaded.Versions);
            Assert.Equal(65.0, loaded.Versions[0].DiagonalIn);
            Assert.Null(loaded.Versions[0].Screen);
            Assert.True(double.IsNaN(loaded.Versions[0].CheckErrorM), "CheckErrorM версии списка не NaN");
            Assert.Null(loaded.Versions[0].CalibratedUtc);
            Assert.Null(loaded.Versions[0].CheckedUtc);
        }

        /// <summary>Файл версии 2 читается полностью: экран и ошибка проверки на месте.</summary>
        [Fact]
        public void Store_FormatVersion2_ReadsFully()
        {
            var screen = new ScreenPlane(new Vec3(-0.4, 1.1, 0.2), 10.0, 3.0, 1.439, 0.809);
            var settings = SceneSettings.Empty
                .WithDiagonal(70.0)
                .WithScreen(screen, Utc(2026, 12, 19, 9, 0, 0))
                .WithCheck(0.07, Utc(2026, 12, 19, 9, 5, 0));
            var path = Path.Combine(_dir, "scene-v2.json");

            SceneStore.Save(path, new SceneStoreState(settings, new SceneSettings[0]));
            var text = File.ReadAllText(path);
            Assert.Contains("\"formatVersion\": 2", text, StringComparison.Ordinal);

            var loaded = SceneStore.Load(path);

            Assert.NotNull(loaded.Current.Screen);
            AssertNear(10.0, loaded.Current.Screen!.YawDeg, 1e-9, "азимут экрана");
            AssertNear(1.439, loaded.Current.Screen.WidthM, 1e-9, "ширина экрана");
            Assert.Equal(0.07, loaded.Current.CheckErrorM);
            AssertDate(Utc(2026, 12, 19, 9, 0, 0), loaded.Current.CalibratedUtc);
            AssertDate(Utc(2026, 12, 19, 9, 5, 0), loaded.Current.CheckedUtc);
        }

        /// <summary>Запись после чтения версии 1 даёт файл версии 2; сохранённые старые версии
        /// списка переносятся с уже обнулёнными экраном и ошибкой.</summary>
        [Fact]
        public void Store_SaveAfterLoadVersion1_WritesVersion2()
        {
            var path = Path.Combine(_dir, "scene-v1-upgrade.json");
            File.WriteAllText(path, @"{
  ""formatVersion"": 1,
  ""current"": {
    ""diagonalIn"": 70,
    ""floor"": { ""sensorHeightM"": 1.15, ""pitchDeg"": 2.5, ""rollDeg"": -1.5 },
    ""facingDeg"": 12.5,
    ""playerStart"": { ""x"": 0.1, ""y"": 0.0, ""z"": 2.5 },
    ""screen"": { ""centerX"": -0.4, ""centerY"": 1.1, ""centerZ"": 0.2, ""yawDeg"": 10, ""pitchDeg"": 3, ""widthM"": 1.439, ""heightM"": 0.809 },
    ""checkErrorM"": 0.08
  },
  ""versions"": [
    { ""diagonalIn"": 65, ""screen"": { ""centerX"": 0, ""centerY"": 1.0, ""centerZ"": 0.3, ""yawDeg"": 0, ""pitchDeg"": 0, ""widthM"": 1.439, ""heightM"": 0.809 }, ""checkErrorM"": 0.11 }
  ]
}");

            var loaded = SceneStore.Load(path);
            SceneStore.Save(path, loaded);

            var text = File.ReadAllText(path);
            Assert.Contains("\"formatVersion\": 2", text, StringComparison.Ordinal);
            Assert.DoesNotContain("\"formatVersion\": 1", text, StringComparison.Ordinal);
            Assert.Contains("\"screen\": null", text, StringComparison.Ordinal);
            Assert.Contains("\"checkErrorM\": null", text, StringComparison.Ordinal);

            var reloaded = SceneStore.Load(path);
            Assert.Null(reloaded.Current.Screen);
            Assert.True(double.IsNaN(reloaded.Current.CheckErrorM), "CheckErrorM не NaN после перезаписи");
            Assert.Equal(12.5, reloaded.Current.FacingDeg);
            Assert.NotNull(reloaded.Current.Floor);
            Assert.Single(reloaded.Versions);
            Assert.Equal(65.0, reloaded.Versions[0].DiagonalIn);
            Assert.Null(reloaded.Versions[0].Screen);
            Assert.True(double.IsNaN(reloaded.Versions[0].CheckErrorM), "CheckErrorM версии не NaN после перезаписи");
        }

        // Экран по предположению (S120, T110a): формулы по контракту, допуск 0,001.
        // Сверка чисел спеки с формулой (калькулятор в тесте): 65" даёт 1,43896 и 0,80942 —
        // сходится с 1,439 и 0,809; 43" даёт 0,95193 м — число спеки 0,953 от формулы
        // на 0,0011, больше допуска (вероятно, считано по аспекту 1,78), в тесте число формулы.

        /// <summary>Пустая сцена: экрана по предположению нет.</summary>
        [Fact]
        public void AssumedScreen_EmptyScene_GivesNull()
        {
            Assert.Null(SceneSettings.Empty.AssumedScreen());
        }

        /// <summary>Пол 1,07, направление 180, точка (0; −0,27; 2,35): центр (0; −0,07; −0,15), азимут 0, наклон 0, стороны 65".</summary>
        [Fact]
        public void AssumedScreen_OwnerCase_GivesCenterYawPitchAndSize()
        {
            var scene = SceneSettings.Empty
                .WithFloor(new FloorInfo(1.07, 0.0, 0.0))
                .WithFacing(180.0, new Vec3(0.0, -0.27, 2.35));

            var screen = scene.AssumedScreen();

            Assert.NotNull(screen);
            AssertNear(0.0, screen!.Center.X, 0.001, "центр X");
            AssertNear(-0.07, screen.Center.Y, 0.001, "центр Y");
            AssertNear(-0.15, screen.Center.Z, 0.001, "центр Z");
            AssertNear(0.0, screen.YawDeg, 0.001, "азимут");
            AssertNear(0.0, screen.PitchDeg, 0.001, "наклон");
            AssertNear(1.439, screen.WidthM, 0.001, "ширина");
            AssertNear(0.809, screen.HeightM, 0.001, "высота");
        }

        /// <summary>Направление 90: экран в 2,5 м к +X, центр (2,5; −0,07; 2,35), азимут −90 (нормаль на игрока).</summary>
        [Fact]
        public void AssumedScreen_Facing90_GivesCenterAndYawMinus90()
        {
            var scene = SceneSettings.Empty
                .WithFloor(new FloorInfo(1.07, 0.0, 0.0))
                .WithFacing(90.0, new Vec3(0.0, -0.27, 2.35));

            var screen = scene.AssumedScreen();

            Assert.NotNull(screen);
            AssertNear(2.5, screen!.Center.X, 0.001, "центр X");
            AssertNear(-0.07, screen.Center.Y, 0.001, "центр Y");
            AssertNear(2.35, screen.Center.Z, 0.001, "центр Z");
            AssertNear(-90.0, screen.YawDeg, 0.001, "азимут");
        }

        /// <summary>Экран по предположению сцену не меняет: Screen остаётся null.</summary>
        [Fact]
        public void AssumedScreen_DoesNotTouchScene()
        {
            var scene = SceneSettings.Empty
                .WithFloor(new FloorInfo(1.07, 0.0, 0.0))
                .WithFacing(180.0, new Vec3(0.0, -0.27, 2.35));

            scene.AssumedScreen();

            Assert.Null(scene.Screen);
        }

        /// <summary>Диагональ 43": ширина по формуле 43·0,0254·(16/9)/√((16/9)²+1) ≈ 0,9519 м (число спеки 0,953 не сходится).</summary>
        [Fact]
        public void AssumedScreen_Diagonal43_GivesFormulaWidth()
        {
            var scene = SceneSettings.Empty
                .WithDiagonal(43.0)
                .WithFloor(new FloorInfo(1.07, 0.0, 0.0))
                .WithFacing(180.0, new Vec3(0.0, -0.27, 2.35));

            var screen = scene.AssumedScreen();

            Assert.NotNull(screen);
            var expected = 43.0 * 0.0254 * ScreenSolver.Aspect / Math.Sqrt((ScreenSolver.Aspect * ScreenSolver.Aspect) + 1.0);
            AssertNear(expected, screen!.WidthM, 1e-9, "ширина 43\" по формуле");
            AssertNear(0.9519, screen.WidthM, 0.001, "ширина 43\" число формулы");
        }

        /// <summary>Направление NaN (ритуал не калибровал) при известном поле и точке: null.</summary>
        [Fact]
        public void AssumedScreen_NanFacing_GivesNull()
        {
            var scene = SceneSettings.Empty
                .WithFloor(new FloorInfo(1.07, 0.0, 0.0))
                .WithFacing(double.NaN, new Vec3(0.0, -0.27, 2.35));

            Assert.Null(scene.AssumedScreen());
        }

        /// <summary>Сцена без пола при известном направлении и точке: null.</summary>
        [Fact]
        public void AssumedScreen_NoFloor_GivesNull()
        {
            var scene = SceneSettings.Empty
                .WithFacing(180.0, new Vec3(0.0, -0.27, 2.35));

            Assert.Null(scene.AssumedScreen());
        }

        /// <summary>Эталонный экран из теста решателя: 65 дюймов, центр, азимут и наклон из спеки.</summary>
        private static ScreenPlane Truth()
        {
            return Truth(TrueCenter, TrueYawDeg, TruePitchDeg);
        }

        /// <summary>Эталонный экран 65 дюймов с заданными центром, азимутом и наклоном (T109q2).</summary>
        private static ScreenPlane Truth(Vec3 center, double yawDeg, double pitchDeg)
        {
            var diagonalM = TrueDiagonalIn * 0.0254;
            var heightM = diagonalM / Math.Sqrt((ScreenSolver.Aspect * ScreenSolver.Aspect) + 1.0);
            var widthM = ScreenSolver.Aspect * heightM;
            return new ScreenPlane(center, yawDeg, pitchDeg, widthM, heightM);
        }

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

        /// <summary>Луч руки из плеча в точку экрана (доли u, v) — через GestureMath.FromScreen.</summary>
        private static ScreenAim TargetAim(ScreenPlane screen, (double U, double V) target, Vec3 shoulder)
        {
            return new ScreenAim(target.U, target.V, GestureMath.FromScreen(target.U, target.V, screen, shoulder));
        }

        /// <summary>Точные показы на пять точек калибровки из заданного плеча.</summary>
        private static List<ScreenAim> CalibrationAims(ScreenPlane screen, Vec3 shoulder)
        {
            var aims = new List<ScreenAim>();
            foreach (var target in CalibrationTargets)
            {
                aims.Add(TargetAim(screen, target, shoulder));
            }

            return aims;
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

        private static void AssertNear(double expected, double actual, double tolerance, string name)
        {
            Assert.True(Math.Abs(expected - actual) <= tolerance,
                $"{name}: ожидалось {expected}, получено {actual}, допуск {tolerance}");
        }

        private static DateTime Utc(int year, int month, int day, int hour, int minute, int second)
        {
            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
        }

        /// <summary>Дата с точностью до секунды, как она хранится в scene.json, плюс проверка UTC.</summary>
        private static void AssertDate(DateTime expected, DateTime? actual)
        {
            Assert.NotNull(actual);
            Assert.Equal(utcSeconds(expected), utcSeconds(actual!.Value));
            Assert.Equal(DateTimeKind.Utc, actual.Value.Kind);
        }

        private static DateTime utcSeconds(DateTime utc)
        {
            return new DateTime(utc.Ticks - (utc.Ticks % TimeSpan.TicksPerSecond), DateTimeKind.Utc);
        }
    }
}

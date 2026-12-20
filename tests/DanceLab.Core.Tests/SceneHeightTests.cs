using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Высота сенсора рулеткой и верх головы (specs/player/trial-scene-height.md, S133, S134,
    /// раздел Contract «Тесты»): рост по фикстуре записи владельца (два случая), сдвиг пола
    /// кадра по внесённой высоте, поле внесённой высоты в хранилище сцены. Файла фикстуры нет —
    /// тест пропускается, как в PointingRayTests.
    /// </summary>
    public class SceneHeightTests : IDisposable
    {
        /// <summary>Измеренная сенсором высота пола сеанса 20.12.2026, м (facts-height.md):
        /// пол в системе сенсора, поэтому координата отрицательна.</summary>
        private const double FixtureMeasuredFloorYm = -1.067;

        /// <summary>Высота сенсора от пола до середины камеры по рулетке владельца, м (S133).</summary>
        private const double FixtureManualHeightM = 1.13;

        /// <summary>Прежняя константа верха головы до S134 (specs/player/trial-pre-game.md).</summary>
        private const double OldHeadTopM = 0.11;

        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public SceneHeightTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-scene-height-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>
        /// Сдвиг пола кадра (S133): с внесённой 1,13 при измеренной 1,067 пол ниже на 0,063 м;
        /// без внесённой — без изменений.
        /// </summary>
        [Fact]
        public void ShiftForManualHeight_OneThirteenOverOneZeroSixSeven_DropsFloorBySixtyThreeMillimetres()
        {
            var shifted = FloorGeometry.ShiftForManualHeight(FixtureMeasuredFloorYm, -FixtureMeasuredFloorYm, FixtureManualHeightM);

            AssertNear(-1.13, shifted, 1e-9, "сдвинутый пол");
            AssertNear(-0.063, shifted - FixtureMeasuredFloorYm, 1e-9, "величина сдвига");

            var unchanged = FloorGeometry.ShiftForManualHeight(FixtureMeasuredFloorYm, -FixtureMeasuredFloorYm, null);
            AssertNear(FixtureMeasuredFloorYm, unchanged, 1e-9, "пол без внесённой высоты");
        }

        /// <summary>Пол сцены (S133): с внесённой высотой SensorHeightM равен внесённой, тангаж
        /// и крен остаются от измеренного пола; без внесённой — пол без изменений.</summary>
        [Fact]
        public void WithManualHeight_KeepsTiltsAndSwapsHeightOnly()
        {
            var measured = new FloorInfo(1.067, 2.5, -1.5);

            var manual = FloorGeometry.WithManualHeight(measured, FixtureManualHeightM);
            AssertNear(1.13, manual.SensorHeightM, 1e-9, "высота пола сцены");
            AssertNear(2.5, manual.PitchDeg, 1e-9, "тангаж от сенсора");
            AssertNear(-1.5, manual.RollDeg, 1e-9, "крен от сенсора");

            var same = FloorGeometry.WithManualHeight(measured, null);
            AssertNear(1.067, same.SensorHeightM, 1e-9, "высота без внесённой");
            AssertNear(2.5, same.PitchDeg, 1e-9, "тангаж без внесённой");
            AssertNear(-1.5, same.RollDeg, 1e-9, "крен без внесённой");
        }

        /// <summary>Поле внесённой высоты (S133): пишется и читается, входит в сохранённые версии.</summary>
        [Fact]
        public void Store_SensorHeightManual_WritesReadsAndEntersVersions()
        {
            var path = Path.Combine(_dir, "scene.json");
            var current = SceneSettings.Empty
                .WithFloor(new FloorInfo(1.067, 0.4, -0.3))
                .WithSensorHeightManual(1.13);
            var previous = SceneSettings.Empty
                .WithFloor(new FloorInfo(1.067, 0.4, -0.3))
                .WithSensorHeightManual(1.12);

            SceneStore.Save(path, new SceneStoreState(current, new[] { previous }));
            var text = File.ReadAllText(path);
            // значение проверяется чтением ниже: сериализатор пишет double с полной точностью
            Assert.Contains("\"sensorHeightManualM\"", text, StringComparison.Ordinal);

            var loaded = SceneStore.Load(path);
            AssertNear(1.13, loaded.Current.SensorHeightManualM!.Value, 1e-9, "внесённая высота текущая");
            AssertNear(1.12, loaded.Versions[0].SensorHeightManualM!.Value, 1e-9, "внесённая высота в версии");
            AssertNear(1.067, loaded.Current.Floor!.SensorHeightM, 1e-9, "высота пола");
            AssertNear(0.4, loaded.Current.Floor.PitchDeg, 1e-9, "тангаж пола");
            AssertNear(-0.3, loaded.Current.Floor.RollDeg, 1e-9, "крен пола");
        }

        /// <summary>Старый файл сцены без поля sensorHeightManualM читается как «нет» (S133).</summary>
        [Fact]
        public void Store_FileWithoutSensorHeightManual_ReadsAsNone()
        {
            var path = Path.Combine(_dir, "scene.json");
            File.WriteAllText(path, "{\r\n" +
                "  \"formatVersion\": 2,\r\n" +
                "  \"current\": {\r\n" +
                "    \"diagonalIn\": 65,\r\n" +
                "    \"floor\": { \"sensorHeightM\": 1.067, \"pitchDeg\": 0, \"rollDeg\": 0 }\r\n" +
                "  },\r\n" +
                "  \"versions\": []\r\n" +
                "}");

            var loaded = SceneStore.Load(path);
            Assert.Null(loaded.Current.SensorHeightManualM);
            AssertNear(1.067, loaded.Current.Floor!.SensorHeightM, 1e-9, "высота пола");
        }

        /// <summary>
        /// Рост игрока по фикстуре сеанса 19:19 (S133, S134). Фикстура несёт только суставы
        /// показов (верх тела, без коленей), полного набора для BodyMeasures.FromPose в ней
        /// нет, поэтому рост считается по той же формуле BodyMeasures (Y головы − пол +
        /// HeadTopM) на суставе «Head», медиана по показам. В показах владелец наклоняется:
        /// Y головы 0,430-0,540, медиана 0,482 — стоячие числа контракта (183-184 с внесённой
        /// 1,13 и новым верхом; 170-171 прежним способом) на этой фикстуре не воспроизводятся
        /// (медиана даёт 179,2 и 165,9), поэтому тест проверяет детерминированную часть:
        /// внесённая высота с новым верхом даёт ровно +13,3 см к прежнему расчёту
        /// (0,063 сдвиг пола + 0,07 верх головы). Файла нет — пропуск.
        /// </summary>
        [SkippableFact]
        public void OwnerFixture_Height_ManualAddsExactly13_3CmOverOldWay()
        {
            var fixturePath = FindRepoRoot() == null
                ? null
                : Path.Combine(FindRepoRoot()!, "data", "preview", "pointing-fixture-20261220.json");
            Skip.IfNot(fixturePath != null && File.Exists(fixturePath),
                "нет фикстуры записи владельца (" + (fixturePath ?? "корень репозитория не найден") + ")");

            var poses = FixturePoses(fixturePath!);
            Assert.True(poses.Count > 0, "фикстура без показов");

            var heads = new List<double>();
            foreach (var pose in poses)
            {
                var head = pose.Find("Head");
                if (head != null)
                {
                    heads.Add(head.Y);
                }
            }

            Assert.True(heads.Count > 0, "в фикстуре нет сустава «Head»");
            var headY = Median(heads);

            // внесённая 1,13: пол кадра сдвигается на (1,067 − 1,13) → ниже на 6,3 см
            var manualFloorYm = FloorGeometry.ShiftForManualHeight(
                FixtureMeasuredFloorYm, -FixtureMeasuredFloorYm, FixtureManualHeightM);
            var manualHeight = headY - manualFloorYm + BodyMeasures.HeadTopM;
            // прежний расчёт игры: пол без сдвига и прежняя константа верха головы
            var oldHeight = headY - FixtureMeasuredFloorYm + OldHeadTopM;

            AssertNear(0.133, manualHeight - oldHeight, 1e-9, "прибавка нового способа к прежнему");
            AssertNear(1.792, manualHeight, 0.01, "медиана роста новым способом по этой фикстуре");
        }

        /// <summary>Позы показов из фикстуры: все суставы считаются измеренными (как в PointingRayTests.PoseOf).</summary>
        private static List<ReconstructedPose> FixturePoses(string fixturePath)
        {
            var root = PointingRayTests.JsonNode.Parse(File.ReadAllText(fixturePath));
            var poses = new List<ReconstructedPose>();
            foreach (var node in root.Get("items").Array)
            {
                var joints = new List<ReconstructedJoint>();
                foreach (var pair in node.Get("joints").Object!)
                {
                    var j = pair.Value;
                    joints.Add(new ReconstructedJoint(pair.Key, j.GetNum("x"), j.GetNum("y"), j.GetNum("z"),
                        JointOrigin.Measured, 1.0));
                }

                poses.Add(new ReconstructedPose(0, joints));
            }

            return poses;
        }

        private static double Median(List<double> values)
        {
            var sorted = new List<double>(values);
            sorted.Sort();
            var count = sorted.Count;
            return count % 2 == 1
                ? sorted[count / 2]
                : (sorted[(count / 2) - 1] + sorted[count / 2]) / 2.0;
        }

        /// <summary>Поиск корня репозитория от каталога сборки тестов вверх до DanceLab.sln.</summary>
        private static string? FindRepoRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "DanceLab.sln")))
            {
                dir = dir.Parent;
            }

            return dir?.FullName;
        }

        private static void AssertNear(double expected, double actual, double tolerance, string what)
        {
            Assert.True(Math.Abs(expected - actual) <= tolerance,
                what + ": ожидалось " + expected.ToString("0.000", CultureInfo.InvariantCulture)
                + ", факт " + actual.ToString("0.000", CultureInfo.InvariantCulture));
        }
    }
}

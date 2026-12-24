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

        /// <summary>Дата с точностью до секунды, как она хранится в scene.json, плюс проверка UTC.</summary>
        private static void AssertDate(DateTime expected, DateTime? actual)
        {
            Assert.NotNull(actual);
            Assert.Equal(utcSeconds(expected), utcSeconds(actual!.Value));
            Assert.Equal(DateTimeKind.Utc, actual.Value.Kind);
        }
    }
}

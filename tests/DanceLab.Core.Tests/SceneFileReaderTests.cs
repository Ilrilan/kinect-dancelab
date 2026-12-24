using System;
using System.IO;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Поверхность SceneFileReader (T111f8sa4, выделен из SceneStore): Load при любой
    /// неудаче даёт Empty, файл версии 1 читается без экрана, ошибки проверки и дат.</summary>
    public class SceneFileReaderTests : IDisposable
    {
        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public SceneFileReaderTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-scene-reader-tests-" + Guid.NewGuid().ToString("N"));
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
        public void Load_Version2File_ReadsSettingsAndVersions()
        {
            var path = Path.Combine(_dir, "scene-v2.json");
            File.WriteAllText(path, @"{
  ""formatVersion"": 2,
  ""current"": {
    ""diagonalIn"": 70,
    ""screen"": { ""centerX"": -0.4, ""centerY"": 1.1, ""centerZ"": 0.2, ""yawDeg"": 10, ""pitchDeg"": 3, ""widthM"": 1.439, ""heightM"": 0.809 },
    ""floor"": { ""sensorHeightM"": 1.15, ""pitchDeg"": 2.5, ""rollDeg"": -1.5 },
    ""facingDeg"": 12.5,
    ""playerStart"": { ""x"": 0.1, ""y"": 0.0, ""z"": 2.5 },
    ""checkErrorM"": 0.08,
    ""calibratedUtc"": ""2026-12-18T10:00:00Z"",
    ""checkedUtc"": ""2026-12-18T10:05:00Z"",
    ""sensors"": [""kinect""],
    ""sensorHeightManualM"": 1.3
  },
  ""versions"": [
    { ""diagonalIn"": 65 }
  ]
}");

            var loaded = SceneFileReader.Load(path);

            Assert.Equal(70.0, loaded.Current.DiagonalIn);
            Assert.NotNull(loaded.Current.Screen);
            Assert.Equal(1.439, loaded.Current.Screen!.WidthM);
            Assert.Equal(-0.4, loaded.Current.Screen.Center.X);
            Assert.NotNull(loaded.Current.Floor);
            Assert.Equal(1.15, loaded.Current.Floor!.SensorHeightM);
            Assert.Equal(-1.5, loaded.Current.Floor.RollDeg);
            Assert.Equal(12.5, loaded.Current.FacingDeg);
            Assert.Equal(new Vec3(0.1, 0.0, 2.5), loaded.Current.PlayerStart);
            Assert.Equal(0.08, loaded.Current.CheckErrorM);
            AssertDate(new DateTime(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc), loaded.Current.CalibratedUtc);
            AssertDate(new DateTime(2026, 12, 18, 10, 5, 0, DateTimeKind.Utc), loaded.Current.CheckedUtc);
            Assert.Single(loaded.Current.Sensors);
            Assert.Equal("kinect", loaded.Current.Sensors[0]);
            Assert.Equal(1.3, loaded.Current.SensorHeightManualM);
            Assert.Single(loaded.Versions);
            Assert.Equal(65.0, loaded.Versions[0].DiagonalIn);
        }

        /// <summary>Файл версии 1: экран, ошибка проверки и даты не читаются (текущей версии и
        /// версий списка), остальное как прежде.</summary>
        [Fact]
        public void Load_Version1File_DropsScreenCheckErrorAndDates()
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
    ""checkedUtc"": ""2026-12-18T10:05:00Z""
  },
  ""versions"": [
    { ""diagonalIn"": 65, ""screen"": { ""centerX"": 0, ""centerY"": 1.0, ""centerZ"": 0.3, ""yawDeg"": 0, ""pitchDeg"": 0, ""widthM"": 1.439, ""heightM"": 0.809 }, ""checkErrorM"": 0.11 }
  ]
}");

            var loaded = SceneFileReader.Load(path);

            Assert.Null(loaded.Current.Screen);
            Assert.True(double.IsNaN(loaded.Current.CheckErrorM), "CheckErrorM текущей версии не NaN");
            Assert.Null(loaded.Current.CalibratedUtc);
            Assert.Null(loaded.Current.CheckedUtc);
            Assert.Equal(70.0, loaded.Current.DiagonalIn);
            Assert.Equal(12.5, loaded.Current.FacingDeg);
            Assert.Equal(new Vec3(0.1, 0.0, 2.5), loaded.Current.PlayerStart);
            Assert.Single(loaded.Versions);
            Assert.Equal(65.0, loaded.Versions[0].DiagonalIn);
            Assert.Null(loaded.Versions[0].Screen);
            Assert.True(double.IsNaN(loaded.Versions[0].CheckErrorM), "CheckErrorM версии списка не NaN");
            Assert.Null(loaded.Versions[0].CalibratedUtc);
            Assert.Null(loaded.Versions[0].CheckedUtc);
        }

        /// <summary>Пустой, повреждённый, другая версия, нет версии, неверные типы: всюду Empty.</summary>
        [Fact]
        public void Load_UnreadableFile_GivesEmpty()
        {
            var empty = Path.Combine(_dir, "empty.json");
            var broken = Path.Combine(_dir, "broken.json");
            var otherVersion = Path.Combine(_dir, "version99.json");
            var noVersion = Path.Combine(_dir, "no-version.json");
            var currentNotObject = Path.Combine(_dir, "current-not-object.json");
            var versionsNotArray = Path.Combine(_dir, "versions-not-array.json");
            File.WriteAllText(empty, "");
            File.WriteAllText(broken, "{ это не json");
            File.WriteAllText(otherVersion, "{\"formatVersion\": 99, \"current\": null, \"versions\": []}");
            File.WriteAllText(noVersion, "{\"current\": {\"diagonalIn\": 70}, \"versions\": []}");
            File.WriteAllText(currentNotObject, "{\"formatVersion\": 2, \"current\": 5, \"versions\": []}");
            File.WriteAllText(versionsNotArray, "{\"formatVersion\": 2, \"current\": null, \"versions\": 5}");

            foreach (var path in new[] { empty, broken, otherVersion, noVersion, currentNotObject, versionsNotArray })
            {
                var loaded = SceneFileReader.Load(path);
                Assert.Null(loaded.Current.Screen);
                Assert.True(double.IsNaN(loaded.Current.FacingDeg));
                Assert.Empty(loaded.Versions);
            }
        }

        [Fact]
        public void Load_MissingFile_GivesEmpty()
        {
            var loaded = SceneFileReader.Load(Path.Combine(_dir, "missing.json"));

            Assert.Null(loaded.Current.Screen);
            Assert.True(double.IsNaN(loaded.Current.FacingDeg));
            Assert.Empty(loaded.Versions);
        }

        /// <summary>Неизвестные поля игнорируются; current null даёт пустые настройки, versions null пустой список.</summary>
        [Fact]
        public void Load_UnknownFieldsAndNullCurrent_AreIgnored()
        {
            var path = Path.Combine(_dir, "scene-extra.json");
            File.WriteAllText(path, @"{
  ""formatVersion"": 2,
  ""extra"": true,
  ""current"": null,
  ""versions"": null
}");

            var loaded = SceneFileReader.Load(path);

            Assert.Equal(SceneSettings.DefaultDiagonalIn, loaded.Current.DiagonalIn);
            Assert.Single(loaded.Current.Sensors);
            Assert.Equal("kinect", loaded.Current.Sensors[0]);
            Assert.Empty(loaded.Versions);
        }

        /// <summary>Дата с точностью до секунды, как она хранится в scene.json, плюс проверка UTC.</summary>
        private static void AssertDate(DateTime expected, DateTime? actual)
        {
            Assert.NotNull(actual);
            Assert.Equal(expected, new DateTime(actual!.Value.Ticks - (actual.Value.Ticks % TimeSpan.TicksPerSecond), DateTimeKind.Utc));
            Assert.Equal(DateTimeKind.Utc, actual.Value.Kind);
        }
    }
}

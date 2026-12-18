using System;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Хранилище настройки вида (specs/player/trial-reference-views.md, Contract, S130): круг Save → Load, умолчания, повреждённые и посторонние файлы, нормализация значений вне диапазона.</summary>
    public class AppearanceStoreTests : IDisposable
    {
        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public AppearanceStoreTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-appearance-tests-" + Guid.NewGuid().ToString("N"));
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
        public void SaveThenLoad_RoundTripsSettings()
        {
            var path = Path.Combine(_dir, "settings", "appearance.json");

            AppearanceStore.Save(path, new AppearanceSettings(2, "c05"));
            var loaded = AppearanceStore.Load(path);

            Assert.Equal(2, loaded.ViewCount);
            Assert.Equal("c05", loaded.SecondCamera);

            AppearanceStore.Save(path, new AppearanceSettings(1, "c07"));
            var reloaded = AppearanceStore.Load(path);

            Assert.Equal(1, reloaded.ViewCount);
            Assert.Equal("c07", reloaded.SecondCamera);
        }

        [Fact]
        public void Save_WritesSchemaFieldsAndNoTempFile()
        {
            var path = Path.Combine(_dir, "appearance.json");

            AppearanceStore.Save(path, new AppearanceSettings(2, "c05"));

            var text = File.ReadAllText(path);
            Assert.Contains("\"formatVersion\": 1", text, StringComparison.Ordinal);
            Assert.Contains("\"viewCount\": 2", text, StringComparison.Ordinal);
            Assert.Contains("\"secondCamera\": \"c05\"", text, StringComparison.Ordinal);
            Assert.False(File.Exists(path + ".tmp"), "временный файл должен замениться целевым.");
        }

        [Fact]
        public void Load_MissingFile_GivesDefaults()
        {
            var loaded = AppearanceStore.Load(Path.Combine(_dir, "нет-такого-файла.json"));

            Assert.Equal(1, loaded.ViewCount);
            Assert.Equal("c03", loaded.SecondCamera);
        }

        [Fact]
        public void Load_CorruptedFile_GivesDefaults()
        {
            var path = Path.Combine(_dir, "appearance.json");
            File.WriteAllText(path, "{ не json ]");

            var loaded = AppearanceStore.Load(path);

            Assert.Equal(1, loaded.ViewCount);
            Assert.Equal("c03", loaded.SecondCamera);
        }

        [Fact]
        public void Load_OtherFormatVersion_GivesDefaults()
        {
            var path = Path.Combine(_dir, "appearance.json");
            File.WriteAllText(path, "{ \"formatVersion\": 2, \"viewCount\": 2 }");

            var loaded = AppearanceStore.Load(path);

            Assert.Equal(1, loaded.ViewCount);
            Assert.Equal("c03", loaded.SecondCamera);
        }

        [Fact]
        public void Load_ViewCountOutOfRange_GivesOne()
        {
            var path = Path.Combine(_dir, "appearance.json");
            File.WriteAllText(path, "{ \"formatVersion\": 1, \"viewCount\": 3 }");

            var loaded = AppearanceStore.Load(path);

            Assert.Equal(1, loaded.ViewCount);
        }

        [Fact]
        public void Load_SecondCameraOutOfRange_GivesDefaultCamera()
        {
            var path = Path.Combine(_dir, "appearance.json");
            File.WriteAllText(path, "{ \"formatVersion\": 1, \"secondCamera\": \"c77\" }");

            var loaded = AppearanceStore.Load(path);

            Assert.Equal("c03", loaded.SecondCamera);
        }

        [Fact]
        public void Load_UnknownFieldIgnored()
        {
            var path = Path.Combine(_dir, "appearance.json");
            File.WriteAllText(path, "{ \"formatVersion\": 1, \"viewCount\": 2, \"futureField\": 42 }");

            var loaded = AppearanceStore.Load(path);

            Assert.Equal(2, loaded.ViewCount);
            Assert.Equal("c03", loaded.SecondCamera);
        }

        [Fact]
        public void Constructor_NormalizesOutOfRangeValues()
        {
            var outOfRange = new AppearanceSettings(3, "c77");
            Assert.Equal(1, outOfRange.ViewCount);
            Assert.Equal("c03", outOfRange.SecondCamera);

            var edge = new AppearanceSettings(2, "c09");
            Assert.Equal(2, edge.ViewCount);
            Assert.Equal("c09", edge.SecondCamera);

            var defaults = new AppearanceSettings();
            Assert.Equal(1, defaults.ViewCount);
            Assert.Equal("c03", defaults.SecondCamera);
        }
    }
}

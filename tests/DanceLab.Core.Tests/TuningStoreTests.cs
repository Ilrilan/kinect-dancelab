using System;
using System.Globalization;
using System.IO;
using DanceLab.Core.Settings;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Хранилище настройки игры (specs/player/trial-settings.md, Contract, раздел «Ядро»):
    /// круг Save → Load, схема файла, инвариантная культура, умолчание при отсутствии, порче файла,
    /// другой formatVersion, не-числе, не конечном числе и значениях вне границ.</summary>
    public class TuningStoreTests : IDisposable
    {
        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public TuningStoreTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-tuning-tests-" + Guid.NewGuid().ToString("N"));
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
            var path = Path.Combine(_dir, "settings", "tuning.json"); // недостающий каталог создаётся

            TuningStore.Save(path, new TuningSettings(4.0));
            Assert.Equal(4.0, TuningStore.Load(path).HoldSec, 9);

            TuningStore.Save(path, new TuningSettings(1.5));
            Assert.Equal(1.5, TuningStore.Load(path).HoldSec, 9);
        }

        [Fact]
        public void Save_WritesSchemaFieldsAndNoTempFile()
        {
            var path = Path.Combine(_dir, "tuning.json");

            TuningStore.Save(path, new TuningSettings(3.5));

            var text = File.ReadAllText(path);
            Assert.Contains("\"formatVersion\": 1", text, StringComparison.Ordinal);
            Assert.Contains("\"holdSec\": 3.5", text, StringComparison.Ordinal);
            Assert.False(File.Exists(path + ".tmp"), "временный файл должен замениться целевым.");
        }

        [Fact]
        public void Save_WritesNumbersInInvariantCulture()
        {
            var path = Path.Combine(_dir, "tuning.json");
            var previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ru-RU"); // здесь дробный разделитель — запятая
                TuningStore.Save(path, new TuningSettings(2.5));
                var text = File.ReadAllText(path);
                Assert.Contains("\"holdSec\": 2.5", text, StringComparison.Ordinal); // в файле точка, не запятая
                Assert.Equal(2.5, TuningStore.Load(path).HoldSec, 9);
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }

        [Fact]
        public void Load_MissingFile_GivesDefault()
        {
            var loaded = TuningStore.Load(Path.Combine(_dir, "нет-такого-файла.json"));

            Assert.Equal(TuningSettings.DefaultHoldSec, loaded.HoldSec, 9);
        }

        [Fact]
        public void Load_CorruptedFile_GivesDefault()
        {
            var path = Path.Combine(_dir, "tuning.json");
            File.WriteAllText(path, "{ не json ]");

            Assert.Equal(TuningSettings.DefaultHoldSec, TuningStore.Load(path).HoldSec, 9);
        }

        [Fact]
        public void Load_OtherFormatVersion_GivesDefault()
        {
            var path = Path.Combine(_dir, "tuning.json");
            File.WriteAllText(path, "{ \"formatVersion\": 2, \"holdSec\": 4.0 }");

            Assert.Equal(TuningSettings.DefaultHoldSec, TuningStore.Load(path).HoldSec, 9);
        }

        [Fact]
        public void Load_HoldSecNotNumber_GivesDefault()
        {
            var path = Path.Combine(_dir, "tuning.json");
            File.WriteAllText(path, "{ \"formatVersion\": 1, \"holdSec\": \"2.5\" }");

            Assert.Equal(TuningSettings.DefaultHoldSec, TuningStore.Load(path).HoldSec, 9);
        }

        [Fact]
        public void Load_HoldSecOutOfRange_GivesDefault()
        {
            var path = Path.Combine(_dir, "tuning.json");

            // Вне границ файл даёт умолчание, а не прижимание к границе.
            File.WriteAllText(path, "{ \"formatVersion\": 1, \"holdSec\": 10.0 }");
            Assert.Equal(TuningSettings.DefaultHoldSec, TuningStore.Load(path).HoldSec, 9);

            File.WriteAllText(path, "{ \"formatVersion\": 1, \"holdSec\": 0.5 }");
            Assert.Equal(TuningSettings.DefaultHoldSec, TuningStore.Load(path).HoldSec, 9);
        }

        [Fact]
        public void Load_HoldSecNotFinite_GivesDefault()
        {
            // 1e400 переполняет double: не конечное число — умолчание.
            var path = Path.Combine(_dir, "tuning.json");
            File.WriteAllText(path, "{ \"formatVersion\": 1, \"holdSec\": 1e400 }");

            Assert.Equal(TuningSettings.DefaultHoldSec, TuningStore.Load(path).HoldSec, 9);
        }
    }
}

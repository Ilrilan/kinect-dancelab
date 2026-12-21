using System;
using System.IO;
using DanceLab.Core.Settings;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Включатели способов в настройках игры (specs/player/trial-gesture-menu-confirmation.md,
    /// S156, T156): хранилище читает и пишет шесть полей в том же tuning.json (camelCase), старый
    /// файл без полей — и демонстрационный tuning-demo.json регрессий, где новых полей нет —
    /// читается как все включены; HasConfirmMethod по таблице: один включённый из способов «да»
    /// даёт истину, все пять «да» выключены — ложь (покачивание в правило не входит); копии
    /// WithHoldSec и StepHold переносят шесть полей.</summary>
    public class TuningSwitchesTests : IDisposable
    {
        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public TuningSwitchesTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-tuning-switches-" + Guid.NewGuid().ToString("N"));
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
        public void SaveThenLoad_RoundTripsSixSwitches()
        {
            var path = Path.Combine(_dir, "tuning.json");

            TuningStore.Save(path, new TuningSettings(3.0, nod: false, shake: false, sideArm: true, foot: false, cursorHold: false, voice: false));
            var loaded = TuningStore.Load(path);

            Assert.Equal(3.0, loaded.HoldSec, 9);
            Assert.False(loaded.Nod);
            Assert.False(loaded.Shake);
            Assert.True(loaded.SideArm);
            Assert.False(loaded.Foot);
            Assert.False(loaded.CursorHold);
            Assert.False(loaded.Voice);

            TuningStore.Save(path, new TuningSettings(2.0, nod: true, shake: true, sideArm: false, foot: true, cursorHold: true, voice: true));
            var reloaded = TuningStore.Load(path);

            Assert.Equal(2.0, reloaded.HoldSec, 9);
            Assert.True(reloaded.Nod);
            Assert.True(reloaded.Shake);
            Assert.False(reloaded.SideArm);
            Assert.True(reloaded.Foot);
            Assert.True(reloaded.CursorHold);
            Assert.True(reloaded.Voice);
        }

        [Fact]
        public void Save_WritesCamelCaseFieldNames_AndFormatVersionStays()
        {
            var path = Path.Combine(_dir, "tuning.json");

            TuningStore.Save(path, new TuningSettings(2.5, nod: false, shake: true, sideArm: false, foot: false, cursorHold: false, voice: false));

            var text = File.ReadAllText(path);
            Assert.Contains("\"formatVersion\": 1", text, StringComparison.Ordinal); // formatVersion не меняется (S156)
            Assert.Contains("\"nod\": false", text, StringComparison.Ordinal);
            Assert.Contains("\"shake\": true", text, StringComparison.Ordinal);
            Assert.Contains("\"sideArm\": false", text, StringComparison.Ordinal);
            Assert.Contains("\"foot\": false", text, StringComparison.Ordinal);
            Assert.Contains("\"cursorHold\": false", text, StringComparison.Ordinal);
            Assert.Contains("\"voice\": false", text, StringComparison.Ordinal);
        }

        /// <summary>Старый файл без новых полей (как демонстрационный tuning-demo.json регрессий:
        /// там только formatVersion и holdSec) читается как все способы включены.</summary>
        [Fact]
        public void OldFileWithoutFields_ReadsAllEnabled()
        {
            var path = Path.Combine(_dir, "tuning.json");
            File.WriteAllText(path, "{" + Environment.NewLine
                + "  \"formatVersion\": 1," + Environment.NewLine
                + "  \"holdSec\": 2.0" + Environment.NewLine
                + "}");

            var loaded = TuningStore.Load(path);

            Assert.Equal(2.0, loaded.HoldSec, 9);
            Assert.True(loaded.Nod);
            Assert.True(loaded.Shake);
            Assert.True(loaded.SideArm);
            Assert.True(loaded.Foot);
            Assert.True(loaded.CursorHold);
            Assert.True(loaded.Voice);
            Assert.True(loaded.HasConfirmMethod);
        }

        [Fact]
        public void Defaults_AllSwitchesOn()
        {
            var settings = TuningSettings.Default;

            Assert.True(settings.Nod);
            Assert.True(settings.Shake);
            Assert.True(settings.SideArm);
            Assert.True(settings.Foot);
            Assert.True(settings.CursorHold);
            Assert.True(settings.Voice);
            Assert.True(settings.HasConfirmMethod);
        }

        /// <summary>Таблица HasConfirmMethod (S156): один включённый из каждого способа «да» —
        /// истина; все пять «да» выключены (покачивание остаётся) — ложь.</summary>
        [Theory]
        [InlineData(true, false, false, false, false, true)] // только кивок
        [InlineData(false, true, false, false, false, true)] // только вторая рука
        [InlineData(false, false, true, false, false, true)] // только удержание курсора
        [InlineData(false, false, false, true, false, true)] // только нога
        [InlineData(false, false, false, false, true, true)] // только голос
        [InlineData(false, false, false, false, false, false)] // все «да» выключены — нельзя (S156)
        public void HasConfirmMethod_ByTable(bool nod, bool sideArm, bool cursorHold, bool foot, bool voice, bool expected)
        {
            var settings = new TuningSettings(2.5, nod: nod, shake: true, sideArm: sideArm, foot: foot, cursorHold: cursorHold, voice: voice);

            Assert.Equal(expected, settings.HasConfirmMethod);
        }

        /// <summary>Копии настроек переносят шесть полей (S156, T156): WithHoldSec и StepHold
        /// меняют только удержание.</summary>
        [Fact]
        public void Copies_CarrySixSwitches()
        {
            var settings = new TuningSettings(3.0, nod: false, shake: false, sideArm: false, foot: false, cursorHold: false, voice: false);

            var withHold = settings.WithHoldSec(4.0);
            Assert.Equal(4.0, withHold.HoldSec, 9);
            Assert.False(withHold.Nod);
            Assert.False(withHold.Shake);
            Assert.False(withHold.SideArm);
            Assert.False(withHold.Foot);
            Assert.False(withHold.CursorHold);
            Assert.False(withHold.Voice);

            var stepped = settings.StepHold(-1);
            Assert.Equal(2.5, stepped.HoldSec, 9);
            Assert.False(stepped.Nod);
            Assert.False(stepped.Shake);
            Assert.False(stepped.SideArm);
            Assert.False(stepped.Foot);
            Assert.False(stepped.CursorHold);
            Assert.False(stepped.Voice);
        }

        /// <summary>Поле включателя не логического типа — файл повреждён: Load даёт умолчание
        /// (та же строгость, что у holdSec); значение читается как все включены.</summary>
        [Fact]
        public void WrongTypedSwitchField_FallsBackToDefaults()
        {
            var path = Path.Combine(_dir, "tuning.json");
            File.WriteAllText(path, "{\"formatVersion\":1,\"holdSec\":2.5,\"nod\":\"да\"}");

            var loaded = TuningStore.Load(path);

            Assert.Equal(TuningSettings.DefaultHoldSec, loaded.HoldSec, 9);
            Assert.True(loaded.Nod);
            Assert.True(loaded.Voice);
        }
    }
}

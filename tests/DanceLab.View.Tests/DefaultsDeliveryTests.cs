// DefaultsDeliveryTests.cs — проверки доставки умолчаний при сборке частей (T112s-b6-b):
// часть использует переданные настройки; без передачи работает умолчание ядра.
// Тесты GestureController и SceneSetupState идут без окна и без WPF-статиков; тесты
// RecordCardState (заглушка без элементов WPF, T112s-c6h) и RecordsCardFactory (строит Border)
// идут в StaRunner без окна.

using System.Collections.Generic;
using System.Globalization;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Удержание приходит при сборке параметром конструктора (T112s-b6-b):
    /// GestureController и SceneSetupState.</summary>
    public class GestureHoldTestsDefaults
    {
        /// <summary>(1) Часть использует переданные настройки: HoldSec равен параметру.</summary>
        [Fact]
        public void PassedHoldSec_IsUsed()
        {
            Assert.Equal(3.5, new GestureController(3.5).HoldSec);
            Assert.Equal(2.0, new GestureController(2.0).HoldSec);
        }

        /// <summary>(2) Без передачи работает умолчание ядра.</summary>
        [Fact]
        public void WithoutParameter_DefaultHoldSecWorks()
        {
            Assert.Equal(TuningSettings.DefaultHoldSec, new GestureController().HoldSec);
        }

        /// <summary>(3) SceneSetupState использует переданное удержание приёма показа.</summary>
        [Fact]
        public void SceneSetupState_PassedHoldSec_IsUsed()
        {
            Assert.Equal(3.0, new SceneSetupState(3.0).SceneSetupAccept.NeedHoldSec);
        }

        /// <summary>(4) SceneSetupState без передачи работает на умолчании ядра.</summary>
        [Fact]
        public void SceneSetupState_WithoutParameter_DefaultHoldSecWorks()
        {
            Assert.Equal(TuningSettings.DefaultHoldSec, new SceneSetupState().SceneSetupAccept.NeedHoldSec);
        }
    }

    /// <summary>Шкала сложности приходит при сборке карточек (T112s-b6-b): RecordCardState
    /// и RecordsCardFactory. Тесты строят WPF-элементы в StaRunner (окна нет).</summary>
    public class RecordCardStateTestsDefaults
    {
        /// <summary>Подставная поверхность окна: показанный экран, журнал вызовов перестроек.</summary>
        private sealed class StubHost : IPreGameCardHost
        {
            public PreGameScreen Screen = PreGameScreen.Record;
            public List<string> Calls { get; } = new List<string>();
            public int ShownViewCount { get; set; } = 1;
            public bool SecondRowOpen { get; set; } = true;
            public string CameraPageText { get; set; } = "1 из 2";
            public string CameraHintText { get; set; } = "";
            public PreGameScreen CurrentScreen => Screen;
            public void HighlightRecordSpeed(double shownSpeed)
                => Calls.Add("HighlightRecordSpeed " + shownSpeed.ToString(CultureInfo.InvariantCulture));
            public void MarkCameraButtonSelected(int number) => Calls.Add("MarkCameraButtonSelected " + number);
            public void SetStatusHintText(string text) => Calls.Add("SetStatusHintText " + text);
            public void ClearStatusHintInlines() => Calls.Add("ClearStatusHintInlines");
            public void RebuildRecord() => Calls.Add("RebuildRecord");
            public void RebuildCamera() => Calls.Add("RebuildCamera");
            public void RebuildViews() => Calls.Add("RebuildViews");
            public void BuildCameraPositionRows() => Calls.Add("BuildCameraPositionRows");
            public void BuildRecordCard(RecordEntry entry, string title, string difficulty, string cameraText, string takeText)
                => Calls.Add("BuildRecordCard " + title + " | " + difficulty + " | " + cameraText + " | " + takeText);
            public void SetBreadcrumbs() => Calls.Add("SetBreadcrumbs");
            public void SetStatusLine(string text) => Calls.Add("SetStatusLine " + text);
        }

        /// <summary>Запись с показателями: темп и повороты малы против опорных чисел.</summary>
        private static RecordEntry EntryWithStats()
        {
            var entry = new RecordEntry("gLO_sBM_cAll_d14", "LO", advanced: false, typeNo: "14", source: "smpl");
            entry.Stats = new TrackStats(30.0, 0.5, 0.01, 1.0, 0.05);
            return entry;
        }

        /// <summary>Строка состояния карточки: подача записи и перестройка строки.</summary>
        private static string StatusText(RecordCardState state, RecordEntry entry)
        {
            state.SetRecord(entry);
            state.UpdateRecordStatusLine();
            return state.RecordStatusText;
        }

        /// <summary>Фабрика карточек с делегатами-ловушками длительности и звёзд.</summary>
        private static (RecordsCardFactory Factory, List<int?> Stars) Factory()
        {
            var stars = new List<int?>();
            var factory = new RecordsCardFactory(
                seconds => "42 сек",
                difficulty => { stars.Add(difficulty); return new Border(); });
            return (factory, stars);
        }

        /// <summary>(1) Часть использует переданные настройки: своя шкала даёт максимум,
        /// сегмент сложности составной строки сверяется с формулой источника
        /// (звёзды 1 + round(4 * Score) = 5) — строка целиком составная
        /// («Локинг · Связка 14 · Сложность N/5 · Ракурс…», RecordCardState.cs).</summary>
        [Fact]
        public void PassedScale_IsUsed()
        {
            StaRunner.Run(() =>
            {
                var entry = EntryWithStats();
                var tiny = new DifficultyScale(0.0001, 0.0001, 0.0001, 0.0001, new[] { 0.30, 0.25, 0.15, 0.30 });
                var passed = StatusText(new RecordCardState(new StubHost(), tiny), entry);
                Assert.Contains("Сложность 5/5", passed); // сегмент сложности: все показатели выше крошечных опорных, Score 1
                var fallback = StatusText(new RecordCardState(new StubHost()), entry);
                Assert.NotEqual(passed, fallback);
            });
        }

        /// <summary>(2) Без передачи работает умолчание ядра: составная строка содержит
        /// сегмент сложности со значением из источника
        /// entry.Stats.Difficulty(DifficultyScale.Default) в том же оформлении.</summary>
        [Fact]
        public void WithoutParameter_DefaultScaleWorks()
        {
            StaRunner.Run(() =>
            {
                var entry = EntryWithStats();
                var stats = entry.Stats!;
                var without = StatusText(new RecordCardState(new StubHost()), entry);
                Assert.Contains("Сложность " + stats.Difficulty(DifficultyScale.Default).ToString(CultureInfo.InvariantCulture) + "/5", without);
            });
        }

        /// <summary>(3) RecordsCardFactory.Create использует переданную шкалу метода.</summary>
        [Fact]
        public void Create_PassedScale_IsUsed()
        {
            StaRunner.Run(() =>
            {
                var entry = EntryWithStats();
                var stats = entry.Stats!;
                var tiny = new DifficultyScale(0.0001, 0.0001, 0.0001, 0.0001, new[] { 0.30, 0.25, 0.15, 0.30 });
                var parts = Factory();
                parts.Factory.Create(entry, "Связка 14", tiny);
                Assert.Equal(new List<int?> { stats.Difficulty(tiny) }, parts.Stars);
                Assert.Equal(new List<int?> { 5 }, parts.Stars);
            });
        }

        /// <summary>(4) RecordsCardFactory.Create без передачи работает на умолчании ядра.</summary>
        [Fact]
        public void Create_WithoutParameter_DefaultScaleWorks()
        {
            StaRunner.Run(() =>
            {
                var entry = EntryWithStats();
                var stats = entry.Stats!;
                var parts = Factory();
                parts.Factory.Create(entry, "Связка 14");
                Assert.Equal(new List<int?> { stats.Difficulty(DifficultyScale.Default) }, parts.Stars);
            });
        }
    }
}

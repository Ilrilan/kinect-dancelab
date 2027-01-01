// DefaultsDeliveryTests.cs — безоконные проверки доставки умолчаний при сборке частей
// (T112s-b6-b): часть использует переданные настройки; без передачи работает умолчание
// ядра. WPF-элементы (TextBlock) живут в STA-потоке (StaRunner), окно не создаётся.

using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Удержание приходит параметром конструктора GestureController (T112s-b6-b).</summary>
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
    }

    /// <summary>Шкала сложности приходит при сборке RecordCardState (T112s-b6-b).</summary>
    public class RecordCardStateTestsDefaults
    {
        /// <summary>Подставная поверхность окна: показанный экран, журнал вызовов перестроек.</summary>
        private sealed class StubHost : IPreGameCardHost
        {
            public PreGameScreen Screen = PreGameScreen.Record;
            public List<string> Calls { get; } = new List<string>();
            public int ShownViewCount { get; set; } = 1;
            public bool SecondRowOpen { get; set; } = true;
            public Dictionary<int, Button> CameraButtons { get; } = new Dictionary<int, Button>();
            public List<(Button Button, double Step)> RecordSpeedButtons { get; } = new List<(Button, double)>();
            public TextBlock StatusHint { get; } = new TextBlock();
            public string CameraPageText { get; set; } = "1 из 2";
            public string CameraHintText { get; set; } = "";
            public PreGameScreen CurrentScreen => Screen;
            public void RebuildRecord() => Calls.Add("RebuildRecord");
            public void RebuildCamera() => Calls.Add("RebuildCamera");
            public void RebuildViews() => Calls.Add("RebuildViews");
            public void BuildCameraPositionRows() => Calls.Add("BuildCameraPositionRows");
            public void BuildRecordCard(RecordEntry entry, string title, string difficulty, string cameraText, string takeText)
                => Calls.Add("BuildRecordCard");
            public void SetBreadcrumbs() => Calls.Add("SetBreadcrumbs");
            public void SetStatusLine(string text) => Calls.Add("SetStatusLine");
        }

        /// <summary>Запись с показателями: темп и повороты малы против опорных чисел.</summary>
        private static RecordEntry EntryWithStats()
        {
            var entry = new RecordEntry("gLO_sBM_cAll_d14", "LO", advanced: false, typeNo: "14", source: "smpl");
            entry.Stats = new TrackStats(2.0, 0.5, 0.01, 1.0, 0.05);
            return entry;
        }

        /// <summary>Строка состояния карточки: подача записи и перестройка строки.</summary>
        private static string StatusText(RecordCardState state, RecordEntry entry)
        {
            state.SetRecord(entry);
            state.UpdateRecordStatusLine();
            return state.RecordStatusText;
        }

        /// <summary>(1) Часть использует переданные настройки: своя шкала даёт другую сложность.</summary>
        [Fact]
        public void PassedScale_IsUsed()
        {
            StaRunner.Run(() =>
            {
                var entry = EntryWithStats();
                var tiny = new DifficultyScale(0.0001, 0.0001, 0.0001, 0.0001, new[] { 0.30, 0.25, 0.15, 0.30 });
                var passed = StatusText(new RecordCardState(new StubHost(), tiny), entry);
                var fallback = StatusText(new RecordCardState(new StubHost()), entry);
                Assert.NotEqual(passed, fallback); // все показатели выше крошечных опорных: сложность максимальная
                Assert.Contains("Сложность ", passed);
                Assert.Contains("/5", passed);
            });
        }

        /// <summary>(2) Без передачи работает умолчание ядра DifficultyScale.Default.</summary>
        [Fact]
        public void WithoutParameter_DefaultScaleWorks()
        {
            StaRunner.Run(() =>
            {
                var entry = EntryWithStats();
                var without = StatusText(new RecordCardState(new StubHost()), entry);
                var explicitDefault = StatusText(new RecordCardState(new StubHost(), DifficultyScale.Default), entry);
                Assert.Equal(explicitDefault, without);
                Assert.Contains("Сложность ", without);
            });
        }
    }
}

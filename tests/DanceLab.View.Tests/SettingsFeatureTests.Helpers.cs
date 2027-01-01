using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка вида: ровно вызовы, которые фича делает сегодня.</summary>
    internal sealed class StubSettingsView : ISettingsView
    {
        public List<TuningSettings> SetTuningCalls { get; } = new List<TuningSettings>();
        public List<ConfirmMethods> SetConfirmMethodsCalls { get; } = new List<ConfirmMethods>();
        public List<string> SetTutorialHoldTextCalls { get; } = new List<string>();
        public List<string> ShowSettingsErrorCalls { get; } = new List<string>();

        public void SetTuning(TuningSettings tuning) => SetTuningCalls.Add(tuning);

        public void SetConfirmMethods(ConfirmMethods methods) => SetConfirmMethodsCalls.Add(methods);

        public void SetTutorialHoldText(string text) => SetTutorialHoldTextCalls.Add(text);

        public void ShowSettingsError(string message) => ShowSettingsErrorCalls.Add(message);
    }

    /// <summary>Записывающая заглушка окна: члены ISettingsHost; состояние (настройка, ритуалы,
    /// включатели, оформление) хранят простые поля — как поля окна, которые фича читает и пишет.</summary>
    internal sealed class StubSettingsHost : ISettingsHost
    {
        public TuningSettings TuningValue = TuningSettings.Default;
        public string TuningPathValue = string.Empty;
        public UiMode UiModeValue = UiMode.Game;
        public RitualTracker RitualValue = new RitualTracker();
        public RitualTracker[] DuoRitualValue = new RitualTracker[2];
        public RitualLeader RitualLeaderValue = new RitualLeader(TuningSettings.DefaultHoldSec);
        public Grid PlayAreaHostValue = null!;
        public Grid PlayAreaValue = null!;
        public double NormalMaxWidthValue = 1320;
        public double NormalMaxHeightValue = 780;
        public double MaxWidthValue;
        public double MaxHeightValue;
        public System.Windows.WindowStyle WindowStyleValue = System.Windows.WindowStyle.SingleBorderWindow;
        public System.Windows.ResizeMode ResizeModeValue = System.Windows.ResizeMode.CanResize;
        public System.Windows.WindowState WindowStateValue = System.Windows.WindowState.Normal;
        public Brush RingIdleValue = null!;
        public Brush TextValue = null!;
        public ISettingsGestures GesturesValue = null!;
        public VoiceController VoiceValue = null!;
        public InputOptions InputOptionsValue = null!;
        public SceneSetupShowAccept SceneSetupAcceptValue = null!;
        public SceneSetupShowAccept SceneCheckAcceptValue = null!;
        public StopPoseParams StopPoseParamsValue = null!;
        public EdgePager EdgePagerValue = null!;
        public TuningSettings Tuning { get => TuningValue; set => TuningValue = value; }

        public string TuningPath => TuningPathValue;

        public UiMode UiMode => UiModeValue;

        public RitualTracker Ritual { get => RitualValue; set => RitualValue = value; }

        public RitualTracker[] DuoRitual => DuoRitualValue;

        public RitualLeader RitualLeader { get => RitualLeaderValue; set => RitualLeaderValue = value; }

        public double NormalMaxWidth => NormalMaxWidthValue;

        public double NormalMaxHeight => NormalMaxHeightValue;

        public double MaxWidth { set => MaxWidthValue = value; }

        public double MaxHeight { set => MaxHeightValue = value; }

        public System.Windows.WindowStyle WindowStyle { set => WindowStyleValue = value; }

        public System.Windows.ResizeMode ResizeMode { set => ResizeModeValue = value; }

        public System.Windows.WindowState WindowState { set => WindowStateValue = value; }

        public Brush RingIdle => RingIdleValue;

        public Brush Text => TextValue;

        public SessionJournal? Journal => null; // журнал не проверяется без окна: строка журнала не пишется

        public ISettingsGestures Gestures => GesturesValue;

        public VoiceController Voice => VoiceValue;

        public InputOptions InputOptions => InputOptionsValue;

        public SceneSetupShowAccept SceneSetupAccept => SceneSetupAcceptValue;

        public SceneSetupShowAccept SceneCheckAccept => SceneCheckAcceptValue;

        public StopPoseParams StopPoseParams => StopPoseParamsValue;

        public EdgePager EdgePager => EdgePagerValue;
    }

    /// <summary>Записывающая заглушка вида площадки (T112s-c8a): размеры обёртки — простые
    /// поля, операция SetPlayAreaSize записывает вызовы; элементы WPF не создаются.</summary>
    internal sealed class StubPlayAreaView : IPlayAreaView
    {
        public double PlayAreaHostWidthValue;
        public double PlayAreaHostHeightValue;
        public List<(double Width, double Height, double Left, double Top, double Right, double Bottom)> SetPlayAreaSizeCalls { get; } = new List<(double, double, double, double, double, double)>();

        public double PlayAreaHostWidth => PlayAreaHostWidthValue;

        public double PlayAreaHostHeight => PlayAreaHostHeightValue;

        public void SetPlayAreaSize(double width, double height, double left, double top, double right, double bottom)
        {
            SetPlayAreaSizeCalls.Add((width, height, left, top, right, bottom));
        }
    }

    /// <summary>Заглушка фичи карточки записи (правило 9, T111f5b3-2): настройка зовёт строку
    /// состояния карточки на прежнем месте.</summary>
    internal sealed class StubSettingsCard : IRecordCardActions
    {
        public List<string> StatusCalls { get; } = new List<string>();

        public void SetStatus(string text) => StatusCalls.Add(text);

        public void BackToLibrary() { }

        public RecordEntry? TitleEntry(string seq) => null;
    }

}

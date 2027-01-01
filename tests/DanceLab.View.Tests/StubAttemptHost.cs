// T111f8s (T111f8, specs/player/architecture.md): заглушки тестов фичи попытки — вынесены из AttemptFeatureTests.cs слово в слово.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Settings;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка окна: члены IAttemptHost; состояние (поля области живут
    /// в окне) хранят простые поля, устройства и элементы — реальные, создаются в STA.</summary>
    internal sealed class StubAttemptHost : IAttemptHost, IAttemptDemoInput
    {
        public List<string> Calls { get; } = new List<string>();
        public double ClockSecondsValue = 12.0;
        public bool DuoAttemptOnValue = false;
        public string MenuHintTextValue = "подсказка паузы";

        // общее состояние приложения (флаги хода танца с T111f3-lite живут в AttemptFeature)
        public Options OptsValue = new Options();
        public UiMode UiModeValue = UiMode.Debug;
        public PlayerSession? SessionValue = null;
        public TuningSettings TuningValue = TuningSettings.Default;
        public CanonicalTrack? TrackValue = null;
        public CarrierState CarrierStateValue = new CarrierState(); // состояние носителей фича читает из держателя, T111f8y
        public bool StartGateSessionDemoValue = false;
        public CanonicalFrame? StopPoseDemoFrameValue = null, StartGateDemoFrameValue = null;

        // устройства: носители — заглушки вида без WPF (T112s-c6d); контролы вида фиче не передаются (T111f5e)
        public StubCarrierView MediaValue = null!;
        public StubCarrierView Media2Value = null!;
        public StubCarrierView SpeedMediaValue = null!;
        public FrameFollower FollowerValue = null!;
        public PlayerPicker PlayerPickerValue = null!;
        public StubAttemptBody SoloBodyValue = null!;
        public StubAttemptDuoRun[] DuoPlayersValue = null!;
        public StopPoseTracker[] StopPoseTrackersValue = null!;
        public StopPoseParams StopPoseParamsValue = new StopPoseParams();
        public DispatcherTimer CountdownTimerValue = null!;
        public StubAttemptClock MusicTailClockValue = null!;
        public StubAttemptClock FallbackClockValue = null!;

        // вход длительности отсчёта (T111f5e): в окне читается из «Отсчёта» (countdownBox.SelectedIndex)
        public int CountdownIndexValue = 2;

        // шаг автомата в момент, когда тело действия читает у окна длительность отсчёта или часы (C1c-2):
        // так факты проверяют «шаг до тела» у программного входа в попытку
        public Func<string>? ReadStep;
        public List<string> BodySteps { get; } = new List<string>();

        public void SetupWpf()
        {
            MediaValue = new StubCarrierView(); // носители — заглушки вида (T112s-c6d)
            Media2Value = new StubCarrierView();
            SpeedMediaValue = new StubCarrierView();
            FollowerValue = new FrameFollower(new Dictionary<string, CamTrack>());
            PlayerPickerValue = new PlayerPicker();
            SoloBodyValue = new StubAttemptBody();
            DuoPlayersValue = new[] { new StubAttemptDuoRun(), new StubAttemptDuoRun() };
            StopPoseTrackersValue = new[] { new StopPoseTracker(StopPoseParamsValue), new StopPoseTracker(StopPoseParamsValue) };
            CountdownTimerValue = new DispatcherTimer();
            MusicTailClockValue = new StubAttemptClock();
            FallbackClockValue = new StubAttemptClock();
        }

        // поведение окна вне области
        // Поверхности чужих фич — заглушки ниже (StubAttemptCard, StubAttemptMedia и другие).
        public bool DuoAttemptOn() => DuoAttemptOnValue;
        public void UpdateLiveDuo(double t) => Calls.Add("UpdateLiveDuo");
        public bool CoverageOk(AttemptComparison comparison) => true;
        public double PoseScore01(double meanDevRad) => 0.5;
        public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);
        public double ClockSeconds() { BodySteps.Add(ReadStep?.Invoke() ?? string.Empty); return ClockSecondsValue; }
        public string AttemptPlayersText() => "1";
        public void StartDuoAttempt() => Calls.Add("StartDuoAttempt");

        // состояние
        public Options Opts => OptsValue;
        public UiMode UiMode => UiModeValue;
        public Stage Stage => Stage.Play;
        public PlayerSession? Session => SessionValue;
        public TuningSettings Tuning => TuningValue;
        public CanonicalTrack? Track => TrackValue;
        public IAttemptClock MusicTailClock => MusicTailClockValue;
        public IAttemptClock FallbackClock => FallbackClockValue;
        public int CountdownIndex { get { BodySteps.Add(ReadStep?.Invoke() ?? string.Empty); return CountdownIndexValue; } }
        public ScoringParams AttemptParams => new ScoringParams();
        public CanonicalFrame? StopPoseDemoFrame { get => StopPoseDemoFrameValue; set => StopPoseDemoFrameValue = value; }
        public CanonicalFrame? StartGateDemoFrame { get => StartGateDemoFrameValue; set => StartGateDemoFrameValue = value; }
        public bool StartGateSessionDemo { get => StartGateSessionDemoValue; set => StartGateSessionDemoValue = value; }
        public IAttemptDemoInput DemoInput => this; // контракт суррогатов реализуют те же свойства, что пишут регрессии (T111f8sl37)
        public string MenuHintText => MenuHintTextValue;
    }
}

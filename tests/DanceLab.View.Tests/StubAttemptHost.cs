// T111f8s (T111f8, specs/player/trial-architecture.md): заглушки тестов фичи попытки — вынесены из AttemptFeatureTests.cs слово в слово.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Settings;
using PlayerTrial;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка окна: члены IAttemptHost; состояние (поля области живут
    /// в окне) хранят простые поля, устройства и элементы — реальные, создаются в STA.</summary>
    internal sealed class StubAttemptHost : IAttemptHost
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
        public bool MediaOkValue = false, VideoOkValue = false, Media2OkValue = false, MusicEndedValue = false;
        public double SpeedFactorValue = 1.0;
        public int MediaGenerationValue;
        public string? CurrentMusicFileValue = null;
        public string? SpeedSoundFileValue = null;
        public bool SpeedSoundOpenedValue = false;
        public double SpeedSoundStepValue = 1.0;
        public DateTime RestartClockGuardUtcValue = DateTime.MinValue, RestartClockStartUtcValue = DateTime.MinValue;
        public int RestartClockFixesValue, RestartDiagRunValue;
        public List<string> RestartDiagLinesValue = new List<string>();
        public bool AnkleReadyValue = false, StartGateSessionDemoValue = false;
        public double AnkleFloorYmValue, FloorYmValue = 0.9;
        public double? RawFloorYValue = null;
        public long LastFloorSampleUsValue = -1;
        public FloorSource FloorSourceValue = FloorSource.Estimating;
        public CanonicalFrame? StopPoseDemoFrameValue = null, StartGateDemoFrameValue = null;
        public double StopPoseStartClockValue;

        // устройства: создаются в STA-потоке (SetupWpf); контролы вида фиче не передаются (T111f5e)
        public MediaElement MediaValue = null!;
        public MediaElement Media2Value = null!;
        public MediaElement SpeedMediaValue = null!;
        public FrameFollower FollowerValue = null!;
        public PlayerPicker PlayerPickerValue = null!;
        public StubAttemptBody SoloBodyValue = null!;
        public StubAttemptDuoRun[] DuoPlayersValue = null!;
        public StopPoseTracker[] StopPoseTrackersValue = null!;
        public StopPoseParams StopPoseParamsValue = new StopPoseParams();
        public DispatcherTimer CountdownTimerValue = null!;
        public StubAttemptClock MusicTailClockValue = null!;
        public StubAttemptClock FallbackClockValue = null!;
        public System.Diagnostics.Stopwatch RestartDiagClockValue = System.Diagnostics.Stopwatch.StartNew();

        // вход длительности отсчёта (T111f5e): в окне читается из «Отсчёта» (countdownBox.SelectedIndex)
        public int CountdownIndexValue = 2;

        public void SetupWpf()
        {
            MediaValue = new MediaElement();
            Media2Value = new MediaElement();
            SpeedMediaValue = new MediaElement();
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
        public bool CoverageOk(TrialComparison comparison) => true;
        public double PoseScore01(double meanDevRad) => 0.5;
        public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);
        public double ClockSeconds() => ClockSecondsValue;
        public string AttemptPlayersText() => "1";
        public void StartDuoAttempt() => Calls.Add("StartDuoAttempt");

        // состояние
        public Options Opts => OptsValue;
        public UiMode UiMode => UiModeValue;
        public Stage Stage => Stage.Play;
        public PlayerSession? Session => SessionValue;
        public TuningSettings Tuning => TuningValue;
        public CanonicalTrack? Track => TrackValue;
        public bool MediaOk => MediaOkValue;
        public bool Media2Ok => Media2OkValue;
        public bool VideoOk => VideoOkValue;
        public bool MusicEnded { get => MusicEndedValue; set => MusicEndedValue = value; }
        public double SpeedFactor => SpeedFactorValue;
        public int MediaGeneration { get => MediaGenerationValue; set => MediaGenerationValue = value; }
        public string? CurrentMusicFile => CurrentMusicFileValue;
        public string? SpeedSoundFile => SpeedSoundFileValue;
        public bool SpeedSoundOpened { get => SpeedSoundOpenedValue; set => SpeedSoundOpenedValue = value; }
        public double SpeedSoundStep => SpeedSoundStepValue;
        public DateTime SpeedSoundAppliedUtc { set { } }
        public string? SpeedSoundPendingSource { set { } }
        public DateTime RestartClockGuardUtc { get => RestartClockGuardUtcValue; set => RestartClockGuardUtcValue = value; }
        public DateTime RestartClockStartUtc { get => RestartClockStartUtcValue; set => RestartClockStartUtcValue = value; }
        public int RestartClockFixes { get => RestartClockFixesValue; set => RestartClockFixesValue = value; }
        public System.Diagnostics.Stopwatch RestartDiagClock => RestartDiagClockValue;
        public int RestartDiagRun { get => RestartDiagRunValue; set => RestartDiagRunValue = value; }
        public List<string> RestartDiagLines => RestartDiagLinesValue;
        public IAttemptClock MusicTailClock => MusicTailClockValue;
        public IAttemptClock FallbackClock => FallbackClockValue;
        public int CountdownIndex => CountdownIndexValue;
        public string? CurrentCamera => "c01";
        public int ViewCount => 1;
        public string SecondViewCamera => "c03";
        public double FloorYm { get => FloorYmValue; set => FloorYmValue = value; }
        public object FloorYSync => new object();
        public double? RawFloorY { get => RawFloorYValue; set => RawFloorYValue = value; }
        public List<double> FloorAnkleHeights => new List<double>();
        public bool AnkleReady { get => AnkleReadyValue; set => AnkleReadyValue = value; }
        public double AnkleFloorYm { get => AnkleFloorYmValue; set => AnkleFloorYmValue = value; }
        public long LastFloorSampleUs { get => LastFloorSampleUsValue; set => LastFloorSampleUsValue = value; }
        public FloorSource FloorSource { get => FloorSourceValue; set => FloorSourceValue = value; }
        public TrialParams TrialParams => new TrialParams();
        public CanonicalFrame? StopPoseDemoFrame { get => StopPoseDemoFrameValue; set => StopPoseDemoFrameValue = value; }
        public double StopPoseStartClock { get => StopPoseStartClockValue; set => StopPoseStartClockValue = value; }
        public CanonicalFrame? StartGateDemoFrame { get => StartGateDemoFrameValue; set => StartGateDemoFrameValue = value; }
        public bool StartGateSessionDemo { get => StartGateSessionDemoValue; set => StartGateSessionDemoValue = value; }
        public string MenuHintText => MenuHintTextValue;
    }
}

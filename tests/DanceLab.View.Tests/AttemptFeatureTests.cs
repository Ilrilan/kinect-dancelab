// T111f5b: безоконная проверка фичи «ход танца» (specs/player/trial-architecture.md, раздел
// «Фичи», «Шаблон выноса фичи», шаг 6): фича с подставными поверхностями — записывающие
// заглушки IAttemptView и IAttemptHost; после вызова метода фичи заглушки записали ожидаемые
// вызовы вида и окна, состояние окна (поля области живут в окне) изменилось как в сегодняшнем
// коде. Фича создаётся и вызывается в одном STA-потоке StaRunner (владение WPF), окно не создаётся.
//
// Методы, работающие с медиа, устройствами и таймерами, без окна не проверяются: StepVideoFrame,
// UpdateVideoFrame, UpdateLive (ход живого игрока и Duo-ветка), UpdateLiveDuo (через host),
// StepUserBody, CollectCalibration, Median, ResetBodyCalibration (сброс калибровки сенсора),
// UpdateHud и LegHudLine (текст HUD), UpdateGameChrome, OpenPauseCameraScreens и
// RefreshPauseCameraScreens (открытие экранов ракурсов на паузе), ResumeFromPause и TogglePlay
// и PlayOrResume (носитель: media.Play/Pause/Position), FinishPlayback (конец носителя),
// RestartAttemptCountdown и StartAttempt (пуск носителя и отсчёт по таймеру окна),
// ShowFinalOverlay и ShowFinalOverlayDuo (итоговый экран с WPF-карточкой и последним счётом),
// FinalRetry и FinalToTracks (переходы из итога), HideFinalOverlay (вызывается в проверенных
// путях как побочный эффект), RestartFromZero (носитель: Stop/Play/Close и переоткрытие;
// его конец без носителя покрыт фактом CountdownTick), UpdateStopPoseTick и FireStopPose
// (тик и срабатывание позы остановки на кадрах трекера), UpdateStartGateTick полный путь
// (сравнение кадров сенсора по тикам).

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка вида: ровно вызовы, которые фича делает сегодня.</summary>
    internal sealed class StubAttemptView : IAttemptView
    {
        public List<string> Calls { get; } = new List<string>();
        public void SetPauseMenuHint(string text) => Calls.Add("SetPauseMenuHint " + text);
        public void SetPauseMenu(bool open) => Calls.Add("SetPauseMenu " + open);
        public void SetPauseCameraScreens(IReadOnlyList<int> positions, int currentCamera, int viewCount, int secondCamera)
            => Calls.Add("SetPauseCameraScreens " + string.Join(",", positions) + " cur=" + currentCamera + " views=" + viewCount + " second=" + secondCamera);
        public void OpenPauseCamera() => Calls.Add("OpenPauseCamera");
        public void ClosePauseCameraScreens() => Calls.Add("ClosePauseCameraScreens");
        public bool PauseCameraOpen => false;
        public bool PauseViewsOpen => false;
        public void SetTime(double tSec, double durationSec) => Calls.Add("SetTime " + tSec.ToString("0.0", CultureInfo.InvariantCulture));
        public void SetScore(bool hasScore, double running01, double total01, int errors) => Calls.Add("SetScore " + hasScore);
        public void SetPlaying(bool playing) => Calls.Add("SetPlaying " + playing);
        public void SetPaused(bool paused) => Calls.Add("SetPaused " + paused);
        public void SetSpeed(double speed) => Calls.Add("SetSpeed " + speed.ToString("0.0", CultureInfo.InvariantCulture));
        public void SetZoom(double zoom) => Calls.Add("SetZoom " + zoom.ToString("0.0", CultureInfo.InvariantCulture));
        public void ShowCountdown(int? seconds) => Calls.Add("ShowCountdown " + (seconds?.ToString() ?? "null"));
        public void ShowPrepare(string? text) => Calls.Add("ShowPrepare " + (text ?? "null"));
        public void ShowFinal(string? title, string? bigText, string? stats, double bigFontSize = 88)
            => Calls.Add("ShowFinal " + (title ?? "null") + " " + (bigText ?? "null") + " " + (stats ?? "null"));
        public void ShowFinalDuo(IReadOnlyList<GameChrome.DuoFinalColumn> columns, string duration)
            => Calls.Add("ShowFinalDuo " + columns.Count);
        public void SetStopPoseHold(bool visible, int secondsLeft) => Calls.Add("SetStopPoseHold " + visible + " " + secondsLeft);
        public void SetStartGateHint(string hint) => Calls.Add("SetStartGateHint " + hint);
        public void ShowStartGate(bool open) => Calls.Add("ShowStartGate " + open);
        public void SetStartGateProgress(double fraction01) => Calls.Add("SetStartGateProgress " + fraction01.ToString("0.0", CultureInfo.InvariantCulture));
    }

    /// <summary>Записывающая заглушка окна: члены IAttemptHost; состояние (поля области живут
    /// в окне) хранят простые поля, устройства и элементы — реальные, создаются в STA.</summary>
    internal sealed class StubAttemptHost : IAttemptHost
    {
        public List<string> Calls { get; } = new List<string>();
        public double ClockSecondsValue = 12.0;
        public bool DuoAttemptOnValue = false;
        public string MenuHintTextValue = "подсказка паузы";

        // общее состояние приложения и флаги хода танца (живут в окне)
        public Options OptsValue = new Options();
        public UiMode UiModeValue = UiMode.Debug;
        public PlayerSession? SessionValue = null;
        public TuningSettings TuningValue = TuningSettings.Default;
        public CanonicalTrack? TrackValue = null;
        public bool PausedValue = false, PreviewModeValue = false, ResumeCountdownValue = false, StopPoseRollbackValue = false, StartGateValue = false, FinalShownValue = false;
        public int CountdownRemainingValue;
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
        public bool AnkleReadyValue = false, StartGateSessionDemoValue = false, PauseMenuOpenValue = false;
        public double AnkleFloorYmValue, FloorYmValue = 0.9;
        public double? RawFloorYValue = null;
        public long LastFloorSampleUsValue = -1;
        public FloorSource FloorSourceValue = FloorSource.Estimating;
        public CanonicalFrame? StopPoseDemoFrameValue = null, StartGateDemoFrameValue = null;
        public double StopPoseStartClockValue;
        public IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervalsValue = Array.Empty<(double FromSec, double ToSec)>();

        // устройства и элементы окна: создаются в STA-потоке (SetupWpf)
        public MediaElement MediaValue = null!;
        public MediaElement Media2Value = null!;
        public MediaElement SpeedMediaValue = null!;
        public GhostCanvas GhostValue = null!;
        public FrameFollower FollowerValue = null!;
        public PlayerPicker PlayerPickerValue = null!;
        public StubAttemptBody SoloBodyValue = null!;
        public StubAttemptDuoRun[] DuoPlayersValue = null!;
        public StopPoseTracker[] StopPoseTrackersValue = null!;
        public StopPoseParams StopPoseParamsValue = new StopPoseParams();
        public TextBlock CountdownTextValue = null!;
        public ComboBox CountdownBoxValue = null!;
        public DispatcherTimer CountdownTimerValue = null!;
        public Button PlayButtonValue = null!;
        public TextBlock HudValue = null!;
        public Border FinalCardValue = null!;
        public TextBlock FinalTitleValue = null!;
        public TextBlock FinalTotalValue = null!;
        public TextBlock FinalStatsValue = null!;
        public StackPanel FinalSoloStackValue = null!;
        public Grid FinalDuoGridValue = null!;
        public TextBlock[] FinalDuoNamesValue = null!;
        public TextBlock[] FinalDuoTitlesValue = null!;
        public TextBlock[] FinalDuoBigsValue = null!;
        public TextBlock[] FinalDuoStatsValue = null!;
        public TextBlock FinalDuoDurationValue = null!;
        public StubAttemptClock MusicTailClockValue = null!;
        public StubAttemptClock FallbackClockValue = null!;
        public System.Diagnostics.Stopwatch RestartDiagClockValue = System.Diagnostics.Stopwatch.StartNew();

        public void SetupWpf()
        {
            MediaValue = new MediaElement();
            Media2Value = new MediaElement();
            SpeedMediaValue = new MediaElement();
            GhostValue = new GhostCanvas();
            FollowerValue = new FrameFollower(new Dictionary<string, CamTrack>());
            PlayerPickerValue = new PlayerPicker();
            SoloBodyValue = new StubAttemptBody();
            DuoPlayersValue = new[] { new StubAttemptDuoRun(), new StubAttemptDuoRun() };
            StopPoseTrackersValue = new[] { new StopPoseTracker(StopPoseParamsValue), new StopPoseTracker(StopPoseParamsValue) };
            CountdownTextValue = new TextBlock();
            CountdownBoxValue = new ComboBox();
            CountdownTimerValue = new DispatcherTimer();
            PlayButtonValue = new Button { Content = "⏸ Пауза" };
            HudValue = new TextBlock();
            FinalCardValue = new Border();
            FinalTitleValue = new TextBlock();
            FinalTotalValue = new TextBlock();
            FinalStatsValue = new TextBlock();
            FinalSoloStackValue = new StackPanel();
            FinalDuoGridValue = new Grid();
            FinalDuoNamesValue = new[] { new TextBlock(), new TextBlock() };
            FinalDuoTitlesValue = new[] { new TextBlock(), new TextBlock() };
            FinalDuoBigsValue = new[] { new TextBlock(), new TextBlock() };
            FinalDuoStatsValue = new[] { new TextBlock(), new TextBlock() };
            FinalDuoDurationValue = new TextBlock();
            MusicTailClockValue = new StubAttemptClock();
            FallbackClockValue = new StubAttemptClock();
        }

        // поведение окна вне области
        public bool DuoAttemptOn() => DuoAttemptOnValue;
        public void UpdateLiveDuo(double t) => Calls.Add("UpdateLiveDuo");
        public void CollectFloorSample(ReconstructedPose pose, long deviceTimeUs) => Calls.Add("CollectFloorSample");
        public string FloorHudLine(CultureInfo inv) => "пол: оцениваю";
        public bool CoverageOk(TrialComparison comparison) => true;
        public double PoseScore01(double meanDevRad) => 0.5;
        public double ProfileLegM() => 0.9;
        public List<int> CardViewCameras() => new List<int> { 1, 2, 3 };
        public int CameraNumber(string? camera) => 1;
        public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);
        public string Pos() => "0.000";
        public double ClockSeconds() => ClockSecondsValue;
        public void EndPreview(bool done, double sec) => Calls.Add("EndPreview " + done + " " + sec.ToString("0.0", CultureInfo.InvariantCulture));
        public void AppendAttemptsForAll(bool done, double sec) => Calls.Add("AppendAttemptsForAll " + done);
        public string AttemptPlayersText() => "1";
        public void BackToLibrary() => Calls.Add("BackToLibrary");
        public void SetStatus(string text) => Calls.Add("SetStatus " + text);
        public void StartDuoAttempt() => Calls.Add("StartDuoAttempt");

        // состояние
        public Options Opts => OptsValue;
        public UiMode UiMode => UiModeValue;
        public Stage Stage => Stage.Play;
        public PlayerSession? Session => SessionValue;
        public TuningSettings Tuning => TuningValue;
        public CanonicalTrack? Track => TrackValue;
        public bool Paused { get => PausedValue; set => PausedValue = value; }
        public bool PreviewMode { get => PreviewModeValue; set => PreviewModeValue = value; }
        public bool ResumeCountdown { get => ResumeCountdownValue; set => ResumeCountdownValue = value; }
        public bool StopPoseRollback { get => StopPoseRollbackValue; set => StopPoseRollbackValue = value; }
        public bool StartGate { get => StartGateValue; set => StartGateValue = value; }
        public int CountdownRemaining { get => CountdownRemainingValue; set => CountdownRemainingValue = value; }
        public bool FinalShown { get => FinalShownValue; set => FinalShownValue = value; }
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
        public DispatcherTimer CountdownTimer => CountdownTimerValue;
        public Slider ZoomSlider => null!;
        public Grid VideoPanel => null!;
        public ScaleTransform VideoZoom => null!;
        public TranslateTransform VideoPan => null!;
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
        public IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals { get => StopPoseIntervalsValue; set => StopPoseIntervalsValue = value; }
        public CanonicalFrame? StartGateDemoFrame { get => StartGateDemoFrameValue; set => StartGateDemoFrameValue = value; }
        public bool StartGateSessionDemo { get => StartGateSessionDemoValue; set => StartGateSessionDemoValue = value; }
        public bool PauseMenuOpen { get => PauseMenuOpenValue; set => PauseMenuOpenValue = value; }
        public string MenuHintText => MenuHintTextValue;
    }

    /// <summary>Заглушка личного состояния человека (T111f5b2): узкая поверхность IAttemptBody
    /// вместо вложенного типа окна MainWindow.UserBody.</summary>
    internal sealed class StubAttemptBody : IAttemptBody
    {
        public HeadingUnwrapper Heading { get; } = new HeadingUnwrapper();
        public bool Calibrated { get; set; }
        public DateTime? CalibStart { get; set; }
        public long LastCalibUs { get; set; } = -1;
        public IReadOnlyDictionary<string, LimbLengths>? Bones { get; set; }
        public double CalibLegM { get; set; }
        public List<double> ArmLU { get; } = new List<double>();
        public List<double> ArmLL { get; } = new List<double>();
        public List<double> ArmRU { get; } = new List<double>();
        public List<double> ArmRL { get; } = new List<double>();
        public List<double> LegLU { get; } = new List<double>();
        public List<double> LegLL { get; } = new List<double>();
        public List<double> LegRU { get; } = new List<double>();
        public List<double> LegRL { get; } = new List<double>();
        public TrialScorer? Scorer { get; set; }
        public TrialScore? LastScore { get; set; }
        public double LastScoredT { get; set; } = double.NaN;
        public bool AttemptOpen { set { } }
        public double CoverageSum { get; set; }
        public int CoverageCount { get; set; }
        public CanonicalFrame? LastFrame { get; set; }
    }

    /// <summary>Заглушка игрока пары (T111f5b2): узкая поверхность IAttemptDuoRun вместо
    /// вложенного типа окна MainWindow.PlayerRun.</summary>
    internal sealed class StubAttemptDuoRun : IAttemptDuoRun
    {
        public string Name { get; set; } = string.Empty;
        public TrialScore? LastScore { get; set; }
        public double CoverageSum { get; set; }
        public int CoverageCount { get; set; }
        public CanonicalFrame? LastFrame { get; set; }
    }

    /// <summary>Заглушка часов (T111f5b2): узкая поверхность IAttemptClock вместо вложенного
    /// типа окна MainWindow.StopwatchLike.</summary>
    internal sealed class StubAttemptClock : IAttemptClock
    {
        public void SetRate(double rate) { }

        public void Restart() { }
    }

    /// <summary>Фича «ход танца» без окна (T111f5b): меню паузы, отсчёт, ожидание позы, поза
    /// остановки; состояние — в заглушке окна.</summary>
    public class AttemptFeatureTests
    {
        /// <summary>Пустой канонический кадр для подставных проверок ожидания позы (24 числа —
        /// по три на восемь костей, восемь пометок валидности).</summary>
        private static CanonicalFrame EmptyFrame() => new CanonicalFrame(0.0, new double[24], new bool[8], 0, 0, 0, 0, 0, 0, 0);

        /// <summary>Фича с заглушками создаётся и вызывается в одном STA-потоке (владение WPF).</summary>
        private void Run(Action<AttemptFeature, StubAttemptView, StubAttemptHost> body)
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var host = new StubAttemptHost();
                host.SetupWpf();
                var feature = new AttemptFeature(host, view, null, host.MediaValue, host.Media2Value,
                    host.SpeedMediaValue, host.GhostValue, host.FollowerValue, host.PlayerPickerValue,
                    host.SoloBodyValue, host.DuoPlayersValue, host.StopPoseTrackersValue, host.StopPoseParamsValue,
                    host.CountdownTextValue, host.CountdownBoxValue, host.CountdownTimerValue, host.PlayButtonValue,
                    host.HudValue, host.FinalCardValue, host.FinalTitleValue, host.FinalTotalValue, host.FinalStatsValue,
                    host.FinalSoloStackValue, host.FinalDuoGridValue, host.FinalDuoNamesValue, host.FinalDuoTitlesValue,
                    host.FinalDuoBigsValue, host.FinalDuoStatsValue, host.FinalDuoDurationValue);
                body(feature, view, host);
            });
        }

        /// <summary>Факт 1: меню паузы (S103) — состояние окна меняется, вид получил свой текст
        /// паузы (S148, T110y1b) и команду открытия; закрытие текст не меняет.</summary>
        [Fact]
        public void SetPauseMenu_Open_SetsStateHintAndView()
        {
            Run((feature, view, host) =>
            {
                feature.SetPauseMenu(true);
                Assert.True(host.PauseMenuOpen);
                Assert.Equal(new[] { "SetPauseMenuHint подсказка паузы", "SetPauseMenu True" }, view.Calls);

                view.Calls.Clear();
                feature.SetPauseMenu(false);
                Assert.False(host.PauseMenuOpen);
                Assert.Equal(new[] { "SetPauseMenu False" }, view.Calls);
            });
        }

        /// <summary>Факт 2: закрытие экранов ракурсов паузы (S148, T109le) — прямой вызов вида.</summary>
        [Fact]
        public void ClosePauseCameraScreens_ForwardsToView()
        {
            Run((feature, view, _) =>
            {
                feature.ClosePauseCameraScreens();
                Assert.Equal(new[] { "ClosePauseCameraScreens" }, view.Calls);
            });
        }

        /// <summary>Факт 3: ожидание начальной позы включается при суррогате сессии (S104, T109zg)
        /// и не включается без сессии и суррогатов.</summary>
        [Fact]
        public void StartGateWanted_SessionSurrogate()
        {
            Run((feature, _, host) =>
            {
                Assert.False(feature.StartGateWanted());
                host.StartGateSessionDemo = true;
                Assert.True(feature.StartGateWanted());
                host.StartGateSessionDemo = false;
                host.StartGateDemoFrame = EmptyFrame();
                Assert.True(feature.StartGateWanted());
            });
        }

        /// <summary>Факт 4: интервалы позы остановки без записи пусты (контракт «Замер по
        /// каталогу»); часы внутри заданного интервала распознаются как эталонные (S101).</summary>
        [Fact]
        public void StopPoseIntervals_EmptyWithoutTrack_InReferenceByWindow()
        {
            Run((feature, _, host) =>
            {
                feature.RecomputeStopPoseIntervals();
                Assert.Empty(host.StopPoseIntervals);
                Assert.False(feature.InReferenceStopPose(1.0));

                host.StopPoseIntervals = new List<(double FromSec, double ToSec)> { (0.5, 2.0) };
                Assert.True(feature.InReferenceStopPose(0.5));
                Assert.True(feature.InReferenceStopPose(2.0));
                Assert.False(feature.InReferenceStopPose(2.1));
                Assert.False(feature.InReferenceStopPose(0.4));
            });
        }

        /// <summary>Факт 5: игрока нет в кадре в ожидании начальной позы (S105) — место сброшено,
        /// подсказка «Войдите в кадр целиком» (словарь trial-labels.md).</summary>
        [Fact]
        public void StartGatePlayerReady_NoFrame_ResetsAndHints()
        {
            Run((feature, _, host) =>
            {
                var hints = new List<string>();
                var ready = feature.StartGatePlayerReady(null, EmptyFrame(), DateTime.UtcNow, 0, null, hints);
                Assert.False(ready);
                Assert.Equal(new[] { "Войдите в кадр целиком" }, hints);
            });
        }

        /// <summary>Факт 6: конец отсчёта «Приготовиться» (S102): отметка снимается, отчёт и
        /// плашка уходят, «Продолжить» с места — пуск носителя (здесь нет носителя: попытка
        /// остаётся на паузе, счётчики и кнопка обновлены).</summary>
        [Fact]
        public void CountdownTick_AfterPrepareCountdown_ClearsState()
        {
            Run((feature, view, host) =>
            {
                host.ResumeCountdown = true;
                host.Paused = true;
                host.CountdownRemaining = 1;
                feature.CountdownTick();
                Assert.False(host.ResumeCountdown);
                Assert.Equal(0, host.CountdownRemaining);
                Assert.True(host.Paused); // носителя нет: TogglePlay выходит, пауза остаётся
                Assert.Contains("ShowCountdown null", view.Calls);
                Assert.Contains("ShowPrepare null", view.Calls);
            });
        }

        /// <summary>Факт 7: конец отсчёта попытки (S14): рестарт с нуля без носителя — финал
        /// спрятан, счёт и отметка отката сброшены, пауза снята, кнопка «Плей».</summary>
        [Fact]
        public void CountdownTick_AttemptRestart_ResetsAndPlays()
        {
            Run((feature, view, host) =>
            {
                host.ResumeCountdown = false;
                host.Paused = false;
                host.FinalShown = true;
                host.StopPoseRollback = true;
                host.CountdownRemaining = 1;
                feature.CountdownTick();
                Assert.False(host.FinalShown);
                Assert.False(host.StopPoseRollback);
                Assert.False(host.Paused);
                Assert.True(double.IsNaN(host.SoloBodyValue.LastScoredT));
                Assert.Equal(0, host.SoloBodyValue.CoverageCount);
                Assert.Equal(Visibility.Collapsed, host.FinalCardValue.Visibility);
                Assert.Contains("ShowFinal null null null", view.Calls);
                Assert.Contains("AppendAttemptsForAll False", host.Calls); // прерванная попытка в историю (trial-history)
                Assert.Contains("SetPlaying True", view.Calls);
                Assert.Contains("SetPaused False", view.Calls);
                Assert.Equal("⏸ Пауза", host.PlayButtonValue.Content); // трек идёт: кнопка предлагает паузу
                Assert.Contains("SetStopPoseHold False 0", view.Calls); // ResetStopPoseTrackers на рестарте
            });
        }

        /// <summary>Факт 8: сброс трекеров позы остановки (S107, T110p) — удержание начинается
        /// заново, индикатор скрыт.</summary>
        [Fact]
        public void ResetStopPoseTrackers_ResetsAndHidesIndicator()
        {
            Run((feature, view, host) =>
            {
                feature.ResetStopPoseTrackers();
                Assert.Equal(StopPoseState.None, host.StopPoseTrackersValue[0].State);
                Assert.Equal(StopPoseState.None, host.StopPoseTrackersValue[1].State);
                Assert.Contains("SetStopPoseHold False 0", view.Calls);
            });
        }
    }
}

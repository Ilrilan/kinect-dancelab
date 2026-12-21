// T111f5b (+ T111f3-lite): безоконная проверка фичи «ход танца» (specs/player/trial-architecture.md,
// раздел «Фичи», «Шаблон выноса фичи», шаг 6): фича с подставными поверхностями — записывающие
// заглушки IAttemptView и IAttemptHost; после вызова метода фичи заглушки записали ожидаемые
// вызовы вида и окна, флаги хода танца живут в самой фиче (T111f3-lite) и меняются как в
// сегодняшнем коде. Фича создаётся и вызывается в одном STA-потоке StaRunner (владение WPF),
// окно не создаётся; команды IAttemptActions — факты 13-18.
//
// Методы, работающие с медиа, устройствами и таймерами, без окна не проверяются: StepVideoFrame,
// UpdateVideoFrame, UpdateLive (ход живого игрока и Duo-ветка), UpdateLiveDuo (через host),
// StepUserBody, CollectCalibration, Median, ResetBodyCalibration (сброс калибровки сенсора),
// LegHudLine (текст статуса калибровки), UpdateGameChrome, OpenPauseCameraScreens и
// RefreshPauseCameraScreens (открытие экранов ракурсов на паузе), ResumeFromPause и TogglePlay
// и PlayOrResume (носитель: media.Play/Pause/Position), FinishPlayback (конец носителя),
// StartAttempt (пуск носителя и отсчёт по таймеру окна), ShowFinalOverlayDuo (итоговый экран
// вдвоём), FinalRetry и FinalToTracks (переходы из итога), HideFinalOverlay (вызывается в проверенных
// путях как побочный эффект), RestartFromZero (носитель: Stop/Play/Close и переоткрытие;
// его конец без носителя покрыт фактом CountdownTick), UpdateStopPoseTick и FireStopPose
// (тик и срабатывание позы остановки на кадрах трекера), UpdateStartGateTick полный путь
// (сравнение кадров сенсора по тикам). Показ отладочного слоя (T111f5e) проверяется записями
// заглушки вида: SetHud, SetCountdown, SetCountdownOverlay, SetPlayButton, SetFinalCard,
// SetFinalCardVisible.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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
        public void SetPreview(bool on) => Calls.Add("SetPreview " + on);
        public void ShowFinal(string? title, string? bigText, string? stats, double bigFontSize = 88)
            => Calls.Add("ShowFinal " + (title ?? "null") + " " + (bigText ?? "null") + " "
                + (stats == null ? "null" : stats.Replace(Environment.NewLine, " | ")));
        public void ShowFinalDuo(IReadOnlyList<GameChrome.DuoFinalColumn> columns, string duration)
            => Calls.Add("ShowFinalDuo " + columns.Count);
        public void SetStopPoseHold(bool visible, int secondsLeft) => Calls.Add("SetStopPoseHold " + visible + " " + secondsLeft);
        public void SetStartGateHint(string hint) => Calls.Add("SetStartGateHint " + hint);
        public void ShowStartGate(bool open) => Calls.Add("ShowStartGate " + open);
        public void SetStartGateProgress(double fraction01) => Calls.Add("SetStartGateProgress " + fraction01.ToString("0.0", CultureInfo.InvariantCulture));
        public void SetHud(string text) => Calls.Add("SetHud " + text.Replace(Environment.NewLine, " | "));
        public void SetPauseHud(string poseLine, string totalLine, string errorsLine, string timeLine, string floorLine, string? legLine)
            => Calls.Add("SetPauseHud " + poseLine + "| " + totalLine + "| " + errorsLine + "| " + timeLine + "| " + floorLine + "| " + (legLine ?? "null"));
        public void SetCountdown(int seconds) => Calls.Add("SetCountdown " + seconds);
        public void SetCountdownOverlay(bool visible) => Calls.Add("SetCountdownOverlay " + visible);
        public void SetPlayButton(bool paused) => Calls.Add("SetPlayButton " + paused);
        public void SetFinalCard(string title, string total, string stats, double totalFontSize)
            => Calls.Add("SetFinalCard " + title + " " + total + " "
                + stats.Replace(Environment.NewLine, " | ") + " " + totalFontSize);
        public void SetFinalDuoCard(IReadOnlyList<GameChrome.DuoFinalColumn> columns, string duration)
            => Calls.Add("SetFinalDuoCard " + columns.Count + " " + duration);
        public void SetFinalLayout(bool duo) => Calls.Add("SetFinalLayout " + duo);
        public void SetFinalCardVisible(bool visible) => Calls.Add("SetFinalCardVisible " + visible);
        public void SetVideoZoom(double zoom) => Calls.Add("SetVideoZoom " + zoom.ToString("0.0", CultureInfo.InvariantCulture));
        public void SetVideoPan(double x, double y) => Calls.Add("SetVideoPan " + x.ToString("0.0", CultureInfo.InvariantCulture) + " " + y.ToString("0.0", CultureInfo.InvariantCulture));
        public void SetGhostFrame(bool hasBox, double topPx, double bottomPx, double leftPx, double rightPx,
            double feetYPx, double rootXpx, double curTopPx, double curBottomPx, double curFeetYPx,
            double curLeftPx, double curRightPx, double sliderZoom)
            => Calls.Add("SetGhostFrame " + hasBox);
        public void SetGhostUser(CanonicalFrame? frame, double[]? deviationRad) => Calls.Add("SetGhostUser " + (frame != null));
        public void SetGhostLengths(GhostLengths lengths) => Calls.Add("SetGhostLengths");
        public double ZoomValue => 1.0;
        public double VideoPanelHeight => 500.0;
        public double GhostWidth => 300.0;
        public double GhostHeight => 400.0;
    }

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
        public IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervalsValue = Array.Empty<(double FromSec, double ToSec)>();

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
        public IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals { get => StopPoseIntervalsValue; set => StopPoseIntervalsValue = value; }
        public CanonicalFrame? StartGateDemoFrame { get => StartGateDemoFrameValue; set => StartGateDemoFrameValue = value; }
        public bool StartGateSessionDemo { get => StartGateSessionDemoValue; set => StartGateSessionDemoValue = value; }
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
                    host.SpeedMediaValue, host.FollowerValue, host.PlayerPickerValue,
                    host.SoloBodyValue, host.DuoPlayersValue, host.StopPoseTrackersValue, host.StopPoseParamsValue,
                    host.CountdownTimerValue);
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
                Assert.True(feature.PauseMenuOpen); // владелец флага — фича (T111f3-lite)
                Assert.Equal(new[] { "SetPauseMenuHint подсказка паузы", "SetPauseMenu True" }, view.Calls);

                view.Calls.Clear();
                feature.SetPauseMenu(false);
                Assert.False(feature.PauseMenuOpen);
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
                feature.ResumeCountdown = true;
                feature.Paused = true;
                feature.CountdownRemaining = 1;
                feature.CountdownTick();
                Assert.False(feature.ResumeCountdown);
                Assert.Equal(0, feature.CountdownRemaining);
                Assert.True(feature.Paused); // носителя нет: TogglePlay выходит, пауза остаётся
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
                feature.ResumeCountdown = false;
                feature.Paused = false;
                feature.ShowFinalOverlay(); // финал показан: рестарт его прячет (T20)
                feature.StopPoseRollback = true;
                feature.CountdownRemaining = 1;
                view.Calls.Clear();
                feature.CountdownTick();
                Assert.False(feature.FinalShown);
                Assert.False(feature.StopPoseRollback);
                Assert.False(feature.Paused);
                Assert.True(double.IsNaN(host.SoloBodyValue.LastScoredT));
                Assert.Equal(0, host.SoloBodyValue.CoverageCount);
                Assert.Contains("SetFinalCardVisible False", view.Calls); // HideFinalOverlay: карточка скрыта
                Assert.Contains("ShowFinal null null null", view.Calls);
                Assert.Contains("AppendAttemptsForAll False", host.Calls); // прерванная попытка в историю (trial-history)
                Assert.Contains("SetPlaying True", view.Calls);
                Assert.Contains("SetPaused False", view.Calls);
                Assert.Contains("SetPlayButton False", view.Calls); // трек идёт: кнопка «⏸ Пауза»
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

        /// <summary>Факт 9: строка состояния HUD без сессии (S30) — вид получил «без сенсора»
        /// и время; в отладке HUD и есть строка состояния (T111f5e: показ через IAttemptView).</summary>
        [Fact]
        public void UpdateHud_NoSession_RecordsHudText()
        {
            Run((feature, view, _) =>
            {
                feature.UpdateHud(75.0);
                Assert.Equal(new[] { "SetHud без сенсора | Время: 01:15" }, view.Calls);
            });
        }

        /// <summary>Факт 10: полный отсчёт заново (S14, T109m5) — длительность берётся из «Отсчёта»
        /// окна (индекс 1 — 4 с), вид получил число секунд, оверлей отладки виден вне игры.</summary>
        [Fact]
        public void RestartAttemptCountdown_RecordsCountdownAndOverlay()
        {
            Run((feature, view, host) =>
            {
                host.CountdownIndexValue = 1;
                feature.RestartAttemptCountdown();
                Assert.Equal(4, feature.CountdownRemaining);
                Assert.Contains("SetCountdown 4", view.Calls);
                Assert.Contains("SetCountdownOverlay True", view.Calls); // отладка: оверлей виден
                Assert.Contains("ShowCountdown 4", view.Calls); // игровой слой
            });
        }

        /// <summary>Факт 11: кнопка «Плей/Пауза» синхронна состоянию (S102) — на паузе вид получил
        /// подпись «▶ Плей» (SetPlayButton True) и признаки остановленного трека.</summary>
        [Fact]
        public void UpdatePlayButton_RecordsButtonAndChrome()
        {
            Run((feature, view, host) =>
            {
                feature.Paused = true;
                feature.UpdatePlayButton();
                Assert.Equal(new[] { "SetPlayButton True", "SetPlaying False", "SetPaused True" }, view.Calls);
            });
        }

        /// <summary>Факт 12: итог без оценки в отладке (S28) — отладочная карточка получила титул
        /// «Трек закончен», «без оценки» (размер 40) и видима; игровой слой получил ShowFinal.</summary>
        [Fact]
        public void ShowFinalOverlay_NoScore_DebugRecordsCard()
        {
            Run((feature, view, host) =>
            {
                feature.ShowFinalOverlay();
                Assert.True(feature.FinalShown);
                Assert.Contains("SetFinalLayout False", view.Calls); // вариант вдвоём не показывать (T107d)
                Assert.Contains("SetFinalCard Трек закончен без оценки Сенсор не видел танцора, итог не накоплен. | «Старт» или Space: попытка заново. 40", view.Calls);
                Assert.Contains("SetFinalCardVisible True", view.Calls); // отладка: карточка видна
                Assert.Contains("ShowFinal Трек закончен без оценки Сенсор не видел танцора, итог не накоплен. | «Старт» или Space: попытка заново.", view.Calls);
            });
        }

        // --- Команды хода танца IAttemptActions (T111f3-lite): фича реализует интерфейс явно,
        // чужие фичи и окно зовут команды вместо записей флагов — факт на каждую команду. ---

        /// <summary>Факт 13: чтение Paused и Hold — пауза ставится командой, читается тем же интерфейсом.</summary>
        [Fact]
        public void AttemptActions_PausedRead_AndHold()
        {
            Run((feature, _, _) =>
            {
                IAttemptActions actions = feature;
                Assert.False(actions.Paused);
                actions.Hold();
                Assert.True(actions.Paused);
                Assert.True(feature.Paused); // то же поле, что читает фича
            });
        }

        /// <summary>Факт 14: ResetForNewRecord (T111f3-lite) — пауза снята, меню паузы закрыто,
        /// отметка отката и отсчёт «Приготовиться» сброшены, таймер остановлен, трекеры позы
        /// остановки сброшены.</summary>
        [Fact]
        public void AttemptActions_ResetForNewRecord()
        {
            Run((feature, view, host) =>
            {
                IAttemptActions actions = feature;
                feature.SetPauseMenu(true); // меню открыто: загрузка записи его закрывает (S103)
                feature.Paused = true;
                feature.StopPoseRollback = true;
                feature.ResumeCountdown = true;
                host.CountdownTimerValue.Start(); // загрузка во время отсчёта: его конец не должен запустить трек (S102)
                view.Calls.Clear();
                actions.ResetForNewRecord();
                Assert.False(feature.Paused);
                Assert.False(feature.StopPoseRollback);
                Assert.False(feature.ResumeCountdown);
                Assert.False(host.CountdownTimerValue.IsEnabled);
                Assert.Equal(new[] { "SetPauseMenu False", "SetStopPoseHold False 0" }, view.Calls);
            });
        }

        /// <summary>Факт 15: LeaveToPreGame (T111f3-lite) — ожидание начальной позы и режим показа
        /// закрыты, меню паузы и экраны ракурсов закрыты.</summary>
        [Fact]
        public void AttemptActions_LeaveToPreGame()
        {
            Run((feature, view, host) =>
            {
                IAttemptActions actions = feature;
                host.StartGateSessionDemoValue = true; // суррогат сессии: ожидание включается (T109zg)
                feature.RestartFromZero(viaStartGate: true); // «Старт» через ожидание начальной позы (S104)
                Assert.True(feature.StartGate);
                feature.PreviewMode = true;
                view.Calls.Clear();
                actions.LeaveToPreGame();
                Assert.False(feature.StartGate);
                Assert.False(feature.PreviewMode);
                Assert.Contains("SetPreview False", view.Calls);
                Assert.Contains("SetPauseMenu False", view.Calls);
                Assert.Contains("ClosePauseCameraScreens", view.Calls);
            });
        }

        /// <summary>Факт 16: BeginPreview и PreviewEnded (T111f3-lite) — финал, меню, отсчёт
        /// «Приготовиться» и трекеры сброшены, подпись отсчёта скрыта, носитель с нуля, режим
        /// показа включён и затем выключен тем же интерфейсом.</summary>
        [Fact]
        public void AttemptActions_BeginPreview_AndPreviewEnded()
        {
            Run((feature, view, host) =>
            {
                IAttemptActions actions = feature;
                feature.SetPauseMenu(true); // меню паузы открыто: показ его закрывает
                feature.ResumeCountdown = true; // показ перебивает отсчёт «Приготовиться», если шёл
                feature.CountdownRemaining = 4;
                view.Calls.Clear();
                actions.BeginPreview();
                Assert.True(feature.PreviewMode);
                Assert.False(feature.ResumeCountdown);
                Assert.Equal(0, feature.CountdownRemaining);
                Assert.False(feature.Paused); // носителя нет: рестарт снял паузу, часы резерва с нуля
                Assert.Contains("SetCountdownOverlay False", view.Calls); // скрытие подписи отсчёта
                Assert.Contains("ShowCountdown null", view.Calls);
                Assert.Contains("ShowPrepare null", view.Calls);
                Assert.Contains("SetPreview True", view.Calls);
                Assert.Contains("SetStopPoseHold False 0", view.Calls); // ResetStopPoseTrackers
                view.Calls.Clear();
                actions.PreviewEnded();
                Assert.False(feature.PreviewMode);
                Assert.Equal(new[] { "SetPreview False" }, view.Calls);
            });
        }

        /// <summary>Факт 17: ResumeOrHold (T111f3-lite) — носитель открылся после смены ракурса:
        /// resume true снимает паузу, false ставит.</summary>
        [Fact]
        public void AttemptActions_ResumeOrHold()
        {
            Run((feature, _, _) =>
            {
                IAttemptActions actions = feature;
                feature.Paused = true;
                actions.ResumeOrHold(resume: true);
                Assert.False(feature.Paused);
                actions.ResumeOrHold(resume: false);
                Assert.True(feature.Paused);
            });
        }

        /// <summary>Факт 18: HoldAtZero (T111f3-lite) — истина на экране показа и в ожидании
        /// начальной позы, ложь вне их; носитель держится на нуле.</summary>
        [Fact]
        public void AttemptActions_HoldAtZero()
        {
            Run((feature, _, host) =>
            {
                IAttemptActions actions = feature;
                Assert.False(actions.HoldAtZero(previewScreenOpen: false));
                Assert.False(feature.Paused);
                Assert.True(actions.HoldAtZero(previewScreenOpen: true)); // экран предложения/«Показ закончен»
                Assert.True(feature.Paused);

                host.StartGateSessionDemoValue = true;
                feature.RestartFromZero(viaStartGate: true); // ожидание начальной позы (S104)
                Assert.True(feature.StartGate);
                Assert.True(actions.HoldAtZero(previewScreenOpen: false)); // ожидание держит носитель на нуле
                Assert.True(feature.Paused);
            });
        }
    }
}

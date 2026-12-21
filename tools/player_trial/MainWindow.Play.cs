// MainWindow.Play.cs — ход танца: пересылки области в AttemptFeature.
// Фича вынесена в Features/AttemptFeature.cs (T111f5b, specs/player/trial-architecture.md,
// «Шаблон выноса фичи»): методы области переехали туда слово в слово (принцип 11); здесь
// остались пересылки для чужих вызовов (шаг 5 шаблона), свойство фичи и явные реализации
// IAttemptHost — члены окна вне области, которые перенесённый код зовёт; их видимость не меняется.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;


namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window, IAttemptHost, IGameChecks
    {
        private AttemptFeature? _attemptFeature;

        /// <summary>Фича «ход танца» (запуск, пауза, отсчёт, ожидание позы, поза остановки, итоги,
        /// экрани паузы) (T111f5b): создаётся лениво, при первом обращении из пересылок. Личное
        /// состояние человека и игроки пары идут адаптерами над вложенными классами окна
        /// (T111f5b2): типы soloBody/duoPlayers фиче не видны. Контролы вида фиче не передаются
        /// (T111f5e, правило 9 шаблона): элементы отладочного слоя, призрак и видео-трансформы
        /// окно соединяет с видом (UseAttemptElements), показ идёт через IAttemptView.</summary>
        private AttemptFeature attemptFeature => _attemptFeature ??= CreateAttemptFeature();

        // --- флаги хода танца переехали в AttemptFeature (T111f3-lite): окно только читает
        // (читатели — Input, Journal, Views, Duo, Startup и MediaOpened); записи остаются в
        // реализации IGameChecks ниже и в командах попытки/обработчике MediaOpened ---
        private bool paused => attemptFeature.Paused;
        private bool previewMode => attemptFeature.PreviewMode;
        private int countdownRemaining => attemptFeature.CountdownRemaining;
        private bool finalShown => attemptFeature.FinalShown;
        private bool pauseMenuOpen => attemptFeature.PauseMenuOpen;
        private bool startGate => attemptFeature.StartGate;
        private bool resumeCountdown => attemptFeature.ResumeCountdown;   // читают водители проверок (UiRegression, DuoRegression)
        private bool stopPoseRollback => attemptFeature.StopPoseRollback; // читают водители проверок (UiRegression, DuoRegression)

        /// <summary>Команды хода танца (T111f3-lite): обработчик MediaOpened и чужие фичи зовут их
        /// вместо записей флагов; реализация фичей явная, поэтому присваивание интерфейсу.</summary>
        private IAttemptActions attempt => attemptFeature;

        /// <summary>Создание фичи хода танца (T111f5e): вид получает элементы отладочного слоя,
        /// призрак и видео-трансформы до первого показа; фича — устройства и поверхности.</summary>
        private AttemptFeature CreateAttemptFeature()
        {
            game.UseAttemptElements(hud, countdownText, playButton, finalCard, finalTitle, finalTotal,
                finalStats, finalSoloStack, finalDuoGrid, finalDuoNames, finalDuoTitles, finalDuoBigs,
                finalDuoStats, finalDuoDuration, ghost, zoomSlider, videoPanel, videoZoom, videoPan);
            return new AttemptFeature(this, game, journal, media, media2, speedMedia, follower,
                playerPicker, attemptSoloBody, attemptDuoPlayers, stopPoseTrackers, stopPoseParams,
                countdownTimer);
        }

        // --- Адаптеры над вложенными классами окна (образец — ClockForward/DuoRunForward в
        // MainWindow.Card.cs): фича видит узкие поверхности IAttemptBody/IAttemptDuoRun/
        // IAttemptClock, не типы окна (T111f5b2). Имена попытки, чтобы не путать с
        // пересылками карточки (fallbackClockForward, musicTailClockForward в Card). ---

        /// <summary>Личное состояние одиночной игры: один адаптер на soloBody (поле только для чтения).</summary>
        private IAttemptBody? _attemptSoloBody;
        private IAttemptBody attemptSoloBody => _attemptSoloBody ??= new AttemptBodyForward(soloBody);

        /// <summary>Игроки пары: один набор адаптеров на состав пары (duoPlayers только для чтения,
        /// элементы не переназначаются — состав за сеанс не меняется).</summary>
        private IAttemptDuoRun[]? _attemptDuoPlayers;
        private IAttemptDuoRun[] attemptDuoPlayers => _attemptDuoPlayers ??= new IAttemptDuoRun[]
        {
            new AttemptDuoRunForward(duoPlayers[0]),
            new AttemptDuoRunForward(duoPlayers[1]),
        };

        /// <summary>Часы от конца файла музыки: один адаптер на поле окна.</summary>
        private IAttemptClock? _attemptMusicTailClock;
        private IAttemptClock attemptMusicTailClock => _attemptMusicTailClock ??= new AttemptClockForward(musicTailClock);

        /// <summary>Часы резерва без видео: один адаптер на поле окна.</summary>
        private IAttemptClock? _attemptFallbackClock;
        private IAttemptClock attemptFallbackClock => _attemptFallbackClock ??= new AttemptClockForward(fallbackClock);

        /// <summary>Пересылка к личному состоянию человека (UserBody): ровно члены, которые
        /// перенесённый код читает и пишет (замер T111f5b2).</summary>
        private sealed class AttemptBodyForward : IAttemptBody
        {
            private readonly UserBody body;

            public AttemptBodyForward(UserBody body) { this.body = body; }

            public HeadingUnwrapper Heading => body.Heading;
            public bool Calibrated { get => body.Calibrated; set => body.Calibrated = value; }
            public DateTime? CalibStart { get => body.CalibStart; set => body.CalibStart = value; }
            public long LastCalibUs { get => body.LastCalibUs; set => body.LastCalibUs = value; }
            public IReadOnlyDictionary<string, LimbLengths>? Bones { get => body.Bones; set => body.Bones = value; }
            public double CalibLegM { get => body.CalibLegM; set => body.CalibLegM = value; }
            public List<double> ArmLU => body.ArmLU;
            public List<double> ArmLL => body.ArmLL;
            public List<double> ArmRU => body.ArmRU;
            public List<double> ArmRL => body.ArmRL;
            public List<double> LegLU => body.LegLU;
            public List<double> LegLL => body.LegLL;
            public List<double> LegRU => body.LegRU;
            public List<double> LegRL => body.LegRL;
            public TrialScorer? Scorer { get => body.Scorer; set => body.Scorer = value; }
            public TrialScore? LastScore { get => body.LastScore; set => body.LastScore = value; }
            public double LastScoredT { get => body.LastScoredT; set => body.LastScoredT = value; }
            public bool AttemptOpen { set => body.AttemptOpen = value; }
            public double CoverageSum { get => body.CoverageSum; set => body.CoverageSum = value; }
            public int CoverageCount { get => body.CoverageCount; set => body.CoverageCount = value; }
            public CanonicalFrame? LastFrame { get => body.LastFrame; set => body.LastFrame = value; }
        }

        /// <summary>Пересылка к игроку пары (PlayerRun): ровно члены, которые перенесённый код читает.</summary>
        private sealed class AttemptDuoRunForward : IAttemptDuoRun
        {
            private readonly PlayerRun run;

            public AttemptDuoRunForward(PlayerRun run) { this.run = run; }

            public string Name => run.Name;
            public TrialScore? LastScore => run.LastScore;
            public double CoverageSum => run.CoverageSum;
            public int CoverageCount => run.CoverageCount;
            public CanonicalFrame? LastFrame => run.LastFrame;
        }

        /// <summary>Пересылка к часам окна (StopwatchLike): ровно члены, которые перенесённый код зовёт.</summary>
        private sealed class AttemptClockForward : IAttemptClock
        {
            private readonly StopwatchLike clock;

            public AttemptClockForward(StopwatchLike clock) { this.clock = clock; }

            public void Restart() => clock.Restart();

            public void SetRate(double rate) => clock.SetRate(rate);
        }

        // --- Пересылки: методы зовутся из других областей окна и из проверок (шаблон, шаг 5) ---

        private (double Zoom, double PanX, double PanY, ScreenBox Box) StepVideoFrame(double t) => attemptFeature.StepVideoFrame(t);

        private void UpdateVideoFrame(double t) => attemptFeature.UpdateVideoFrame(t);

        private void UpdateLive(double t) => attemptFeature.UpdateLive(t);

        private TrialComparison? StepUserBody(UserBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, out CanonicalFrame? userFrame, bool score = true)
            => attemptFeature.StepUserBody(new AttemptBodyForward(body), t, pose, lengths, readyFrame, deviceTimeUs, profileLegM, out userFrame, score);

        private void ResetUserDisplay() => attemptFeature.ResetUserDisplay();

        private void ResetBodyCalibration() => attemptFeature.ResetBodyCalibration();

        private void UpdateHud(double t) => attemptFeature.UpdateHud(t);

        private void UpdateGameChrome(double t) => attemptFeature.UpdateGameChrome(t);

        private void OpenPauseCameraScreens() => attemptFeature.OpenPauseCameraScreens();

        private void RefreshPauseCameraScreens() => attemptFeature.RefreshPauseCameraScreens();

        private void ClosePauseCameraScreens() => attemptFeature.ClosePauseCameraScreens();

        private void PlayOrResume() => attemptFeature.PlayOrResume();

        private void SetPauseMenu(bool open) => attemptFeature.SetPauseMenu(open);

        private void ResumeFromPause() => attemptFeature.ResumeFromPause();

        private void TogglePlay(bool fromStopPose = false) => attemptFeature.TogglePlay(fromStopPose);

        private void UpdatePlayButton() => attemptFeature.UpdatePlayButton();

        private void FinishPlayback() => attemptFeature.FinishPlayback();

        private void StartAttempt() => attemptFeature.StartAttempt();

        private void CountdownTick() => attemptFeature.CountdownTick();

        private void ShowFinalOverlay() => attemptFeature.ShowFinalOverlay();

        private void FinalRetry() => attemptFeature.FinalRetry();

        private void FinalToTracks() => attemptFeature.FinalToTracks();

        private void HideFinalOverlay() => attemptFeature.HideFinalOverlay();

        private void RestartFromZero(bool viaStartGate = false) => attemptFeature.RestartFromZero(viaStartGate);

        // --- Поведение окна вне области, которое зовёт переносимый код фичи. Явные
        // реализации: одноимённые члены окна private в файлах других областей — задача
        // их видимость не меняет. ---
        bool IAttemptHost.DuoAttemptOn() => DuoAttemptOn();
        void IAttemptHost.UpdateLiveDuo(double t) => UpdateLiveDuo(t);
        void IAttemptHost.CollectFloorSample(ReconstructedPose pose, long deviceTimeUs) => CollectFloorSample(pose, deviceTimeUs);
        string IAttemptHost.FloorHudLine(CultureInfo inv) => FloorHudLine(inv);
        bool IAttemptHost.CoverageOk(TrialComparison comparison) => CoverageOk(comparison);
        double IAttemptHost.PoseScore01(double meanDevRad) => PoseScore01(meanDevRad);
        double IAttemptHost.ProfileLegM() => ProfileLegM();
        List<int> IAttemptHost.CardViewCameras() => CardViewCameras();
        int IAttemptHost.CameraNumber(string? camera) => CameraNumber(camera);
        void IAttemptHost.RestartDiag(string who, string extra) => RestartDiag(who, extra);
        string IAttemptHost.Pos() => Pos();
        double IAttemptHost.ClockSeconds() => ClockSeconds();
        void IAttemptHost.EndPreview(bool done, double sec) => EndPreview(done, sec);
        void IAttemptHost.AppendAttemptsForAll(bool done, double sec) => AppendAttemptsForAll(done, sec);
        string IAttemptHost.AttemptPlayersText() => AttemptPlayersText();
        void IAttemptHost.BackToLibrary() => BackToLibrary();
        void IAttemptHost.SetStatus(string text) => SetStatus(text);
        void IAttemptHost.StartDuoAttempt() => StartDuoAttempt();
        Options IAttemptHost.Opts => opts;
        UiMode IAttemptHost.UiMode => uiMode;
        Stage IAttemptHost.Stage => stage;
        PlayerSession? IAttemptHost.Session => session;
        TuningSettings IAttemptHost.Tuning => tuning;
        CanonicalTrack? IAttemptHost.Track => track;
        bool IAttemptHost.MediaOk => mediaOk;
        bool IAttemptHost.Media2Ok => media2Ok;
        bool IAttemptHost.VideoOk => videoOk;
        bool IAttemptHost.MusicEnded { get => musicEnded; set => musicEnded = value; }
        double IAttemptHost.SpeedFactor => speedFactor;
        int IAttemptHost.MediaGeneration { get => mediaGeneration; set => mediaGeneration = value; }
        string? IAttemptHost.CurrentMusicFile => currentMusicFile;
        string? IAttemptHost.SpeedSoundFile => speedSoundFile;
        bool IAttemptHost.SpeedSoundOpened { get => speedSoundOpened; set => speedSoundOpened = value; }
        double IAttemptHost.SpeedSoundStep => speedSoundStep;
        DateTime IAttemptHost.SpeedSoundAppliedUtc { set => speedSoundAppliedUtc = value; }
        string? IAttemptHost.SpeedSoundPendingSource { set => speedSoundPendingSource = value; }
        DateTime IAttemptHost.RestartClockGuardUtc { get => restartClockGuardUtc; set => restartClockGuardUtc = value; }
        DateTime IAttemptHost.RestartClockStartUtc { get => restartClockStartUtc; set => restartClockStartUtc = value; }
        int IAttemptHost.RestartClockFixes { get => restartClockFixes; set => restartClockFixes = value; }
        System.Diagnostics.Stopwatch IAttemptHost.RestartDiagClock => restartDiagClock;
        int IAttemptHost.RestartDiagRun { get => restartDiagRun; set => restartDiagRun = value; }
        List<string> IAttemptHost.RestartDiagLines => restartDiagLines;
        IAttemptClock IAttemptHost.MusicTailClock => attemptMusicTailClock;
        IAttemptClock IAttemptHost.FallbackClock => attemptFallbackClock;
        int IAttemptHost.CountdownIndex => countdownBox.SelectedIndex;
        string? IAttemptHost.CurrentCamera => currentCamera;
        int IAttemptHost.ViewCount => viewCount;
        string IAttemptHost.SecondViewCamera => secondViewCamera;
        double IAttemptHost.FloorYm { get => floorYm; set => floorYm = value; }
        object IAttemptHost.FloorYSync => floorYSync;
        double? IAttemptHost.RawFloorY { get => rawFloorY; set => rawFloorY = value; }
        List<double> IAttemptHost.FloorAnkleHeights => floorAnkleHeights;
        bool IAttemptHost.AnkleReady { get => ankleReady; set => ankleReady = value; }
        double IAttemptHost.AnkleFloorYm { get => ankleFloorYm; set => ankleFloorYm = value; }
        long IAttemptHost.LastFloorSampleUs { get => lastFloorSampleUs; set => lastFloorSampleUs = value; }
        FloorSource IAttemptHost.FloorSource { get => floorSource; set => floorSource = value; }
        TrialParams IAttemptHost.TrialParams => trialParams;
        CanonicalFrame? IAttemptHost.StopPoseDemoFrame { get => stopPoseDemoFrame; set => stopPoseDemoFrame = value; }
        double IAttemptHost.StopPoseStartClock { get => stopPoseStartClock; set => stopPoseStartClock = value; }
        IReadOnlyList<(double FromSec, double ToSec)> IAttemptHost.StopPoseIntervals { get => stopPoseIntervals; set => stopPoseIntervals = value; }
        CanonicalFrame? IAttemptHost.StartGateDemoFrame { get => startGateDemoFrame; set => startGateDemoFrame = value; }
        bool IAttemptHost.StartGateSessionDemo { get => startGateSessionDemo; set => startGateSessionDemo = value; }
        string IAttemptHost.MenuHintText => preGame.MenuHintText;

        // --- Поверхность проверок IGameChecks (T111f5a2): записи флагов хода танца от водителей
        // проверок и снимков. Флаги живут у владельца (AttemptFeature, T111f3-lite) — записи идут
        // в его внутренние свойства с записью ровно трёх флагов; водители зовут IGameChecks. ---
        void IGameChecks.SetPaused(bool value) => attemptFeature.Paused = value;
        void IGameChecks.SetPreviewMode(bool value) => attemptFeature.PreviewMode = value;
        void IGameChecks.SetCountdownRemaining(int value) => attemptFeature.CountdownRemaining = value;
    }
}

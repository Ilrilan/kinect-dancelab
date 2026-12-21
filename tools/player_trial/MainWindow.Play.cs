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
    internal sealed partial class MainWindow : Window, IAttemptHost
    {
        private AttemptFeature? _attemptFeature;

        /// <summary>Фича «ход танца» (запуск, пауза, отсчёт, ожидание позы, поза остановки, итоги,
        /// экрани паузы) (T111f5b): создаётся лениво, при первом обращении из пересылок.</summary>
        private AttemptFeature attemptFeature => _attemptFeature ??= new AttemptFeature(this, game, journal,
            media, media2, speedMedia, ghost, follower, playerPicker, soloBody, duoPlayers, stopPoseTrackers,
            stopPoseParams, countdownText, countdownBox, countdownTimer, playButton, hud, finalCard, finalTitle,
            finalTotal, finalStats, finalSoloStack, finalDuoGrid, finalDuoNames, finalDuoTitles, finalDuoBigs,
            finalDuoStats, finalDuoDuration);

        // --- Пересылки: методы зовутся из других областей окна и из проверок (шаблон, шаг 5) ---

        private (double Zoom, double PanX, double PanY, ScreenBox Box) StepVideoFrame(double t) => attemptFeature.StepVideoFrame(t);

        private void UpdateVideoFrame(double t) => attemptFeature.UpdateVideoFrame(t);

        private void UpdateLive(double t) => attemptFeature.UpdateLive(t);

        private TrialComparison? StepUserBody(UserBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, out CanonicalFrame? userFrame, bool score = true)
            => attemptFeature.StepUserBody(body, t, pose, lengths, readyFrame, deviceTimeUs, profileLegM, out userFrame, score);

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
        bool IAttemptHost.Paused { get => paused; set => paused = value; }
        bool IAttemptHost.PreviewMode { get => previewMode; set => previewMode = value; }
        bool IAttemptHost.ResumeCountdown { get => resumeCountdown; set => resumeCountdown = value; }
        bool IAttemptHost.StopPoseRollback { get => stopPoseRollback; set => stopPoseRollback = value; }
        bool IAttemptHost.StartGate { get => startGate; set => startGate = value; }
        int IAttemptHost.CountdownRemaining { get => countdownRemaining; set => countdownRemaining = value; }
        bool IAttemptHost.FinalShown { get => finalShown; set => finalShown = value; }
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
        StopwatchLike IAttemptHost.MusicTailClock => musicTailClock;
        StopwatchLike IAttemptHost.FallbackClock => fallbackClock;
        DispatcherTimer IAttemptHost.CountdownTimer => countdownTimer;
        Slider IAttemptHost.ZoomSlider => zoomSlider;
        Grid IAttemptHost.VideoPanel => videoPanel;
        ScaleTransform IAttemptHost.VideoZoom => videoZoom;
        TranslateTransform IAttemptHost.VideoPan => videoPan;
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
        bool IAttemptHost.PauseMenuOpen { get => pauseMenuOpen; set => pauseMenuOpen = value; }
        string IAttemptHost.MenuHintText => preGame.MenuHintText;
    }
}

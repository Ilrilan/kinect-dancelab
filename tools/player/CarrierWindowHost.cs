// Явная поверхность ICarrierEventsHost окна — переходник MainWindow -> CarrierEvents (T111f8mw4,
// перенесено из MainWindow.cs слово в слово). Обработчики событий носителей уехали в
// Features/CarrierEvents.cs (T111f8ce1): CarrierEvents читает у окна только эту поверхность,
// члены окна остаются на месте с прежними именами.
using System;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Переходник поверхности окна для обработчиков событий носителей (T111f8ce1,
    /// выделен из MainWindow в T111f8mw4): хранит окно и отдаёт его члены интерфейсу
    /// ICarrierEventsHost; имена — прежние члены окна.</summary>
    internal sealed class CarrierWindowHost : ICarrierEventsHost
    {
        private readonly MainWindow window;

        public CarrierWindowHost(MainWindow window)
        {
            this.window = window;
        }

        // --- ICarrierEventsHost: явная реализация переходника (T111f8ce1): обработчики событий
        // носителей уехали в Features/CarrierEvents.cs, одноимённые члены окна остаются на месте ---

        MediaElement ICarrierEventsHost.media => window.media;
        MediaElement ICarrierEventsHost.media2 => window.media2;
        MediaElement ICarrierEventsHost.speedMedia => window.speedMedia;
        GhostCanvas ICarrierEventsHost.secondGhost => window.secondGhost;
        GhostCanvas ICarrierEventsHost.secondUserLeft => window.secondUserLeft; // слои игроков второй сцены (S6, T109ze-b2)
        GhostCanvas ICarrierEventsHost.secondUserRight => window.secondUserRight;
        void ICarrierEventsHost.ShowSecondSceneLayers() => window.ShowSecondSceneLayers(); // правило слоёв одно, на окне (S6, S7, T109ze-a5)
        bool ICarrierEventsHost.mediaOk { set => window.carrierState.MediaOk = value; }
        bool ICarrierEventsHost.media2Ok { get => window.carrierState.Media2Ok; set => window.carrierState.Media2Ok = value; }
        bool ICarrierEventsHost.videoOk => window.carrierState.VideoOk;
        double ICarrierEventsHost.speedFactor => window.speedFactor;
        UiMode ICarrierEventsHost.uiMode => window.settingsState.UiMode;
        string? ICarrierEventsHost.currentVideoFile => window.carrierState.CurrentVideoFile;
        string? ICarrierEventsHost.currentVideoFile2 => window.carrierState.CurrentVideoFile2;
        TimeSpan? ICarrierEventsHost.pendingRestore { get => window.carrierState.PendingRestore; set => window.carrierState.PendingRestore = value; }
        bool ICarrierEventsHost.pendingResume { get => window.carrierState.PendingResume; set => window.carrierState.PendingResume = value; }
        bool ICarrierEventsHost.switchingCamera { set => window.carrierState.SwitchingCamera = value; }
        Stage ICarrierEventsHost.stage => window.stage;
        PreGameScreen ICarrierEventsHost.CurrentScreen => window.preGame.CurrentScreen;
        bool ICarrierEventsHost.paused => window.paused;
        int ICarrierEventsHost.viewCount => window.viewsFeature.ViewCount;
        SessionJournal? ICarrierEventsHost.journal => window.journal;
        bool ICarrierEventsHost.PauseCameraOpen => window.game.PauseCameraOpen;
        bool ICarrierEventsHost.PauseViewsOpen => window.game.PauseViewsOpen;
        int ICarrierEventsHost.mediaEndedCount { get => window.carrierState.MediaEndedCount; set => window.carrierState.MediaEndedCount = value; }
        double ICarrierEventsHost.musicEndSeconds { set => window.carrierState.MusicEndSeconds = value; }
        StopwatchLike ICarrierEventsHost.musicTailClock => window.carrierState.MusicTailClock;
        bool ICarrierEventsHost.musicEnded { set => window.carrierState.MusicEnded = value; }
        bool ICarrierEventsHost.speedSoundOpened { set => window.carrierState.SpeedSoundOpened = value; }
        int ICarrierEventsHost.speedSoundRetries { set => window.carrierState.SpeedSoundRetries = value; }
        int ICarrierEventsHost.speedMediaOpenedCount { get => window.carrierState.SpeedMediaOpenedCount; set => window.carrierState.SpeedMediaOpenedCount = value; }
        int ICarrierEventsHost.speedMediaFailedCount { get => window.carrierState.SpeedMediaFailedCount; set => window.carrierState.SpeedMediaFailedCount = value; }
        string? ICarrierEventsHost.speedSoundFailMessage { set => window.carrierState.SpeedSoundFailMessage = value; }
        string? ICarrierEventsHost.speedSoundFailedFile { get => window.carrierState.SpeedSoundFailedFile; set => window.carrierState.SpeedSoundFailedFile = value; }
        double ICarrierEventsHost.speedSoundFailedStep { set => window.carrierState.SpeedSoundFailedStep = value; }
        string? ICarrierEventsHost.speedSoundFile => window.carrierState.SpeedSoundFile;
        double ICarrierEventsHost.speedSoundStep => window.carrierState.SpeedSoundStep;
        void ICarrierEventsHost.SetStatus(string text) => window.SetStatus(text);
        void ICarrierEventsHost.RestartDiag(string who, string extra) => window.RestartDiag(who, extra);
        void ICarrierEventsHost.UpdatePlayButton() => window.UpdatePlayButton();
        double ICarrierEventsHost.ClockSeconds() => window.ClockSeconds();
        void ICarrierEventsHost.ClosePauseCameraScreens() => window.ClosePauseCameraScreens();
        void ICarrierEventsHost.PauseScreensClosedByWindow() => window.PauseScreensClosedByWindow();
        void ICarrierEventsHost.FinishPlayback() => window.FinishPlayback();
        void ICarrierEventsHost.ApplySpeedSound() => window.ApplySpeedSound();
        bool ICarrierEventsHost.ApplyStepToCarrier() => window.attempt.ApplyStepToCarrier();
        void ICarrierEventsHost.ResumeOrHold(bool resume) => window.attempt.ResumeOrHold(resume);
        bool ICarrierEventsHost.HoldAtZero(bool previewScreenOpen) => window.attempt.HoldAtZero(previewScreenOpen);
    }
}

// Явная поверхность ICarrierEventsHost окна — переходник MainWindow -> CarrierEvents (T111f8mw4,
// перенесено из MainWindow.cs слово в слово). Обработчики событий носителей уехали в
// Features/CarrierEvents.cs (T111f8ce1): CarrierEvents читает у окна только эту поверхность,
// члены окна остаются на месте с прежними именами.
using System;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace PlayerTrial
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
        bool ICarrierEventsHost.mediaOk { set => window.mediaOk = value; }
        bool ICarrierEventsHost.media2Ok { get => window.media2Ok; set => window.media2Ok = value; }
        bool ICarrierEventsHost.videoOk => window.videoOk;
        double ICarrierEventsHost.speedFactor => window.speedFactor;
        UiMode ICarrierEventsHost.uiMode => window.uiMode;
        string? ICarrierEventsHost.currentVideoFile => window.currentVideoFile;
        string? ICarrierEventsHost.currentVideoFile2 => window.currentVideoFile2;
        TimeSpan? ICarrierEventsHost.pendingRestore { get => window.pendingRestore; set => window.pendingRestore = value; }
        bool ICarrierEventsHost.pendingResume { get => window.pendingResume; set => window.pendingResume = value; }
        bool ICarrierEventsHost.switchingCamera { set => window.switchingCamera = value; }
        Stage ICarrierEventsHost.stage => window.stage;
        PreGameScreen ICarrierEventsHost.CurrentScreen => window.preGame.CurrentScreen;
        bool ICarrierEventsHost.paused => window.paused;
        int ICarrierEventsHost.viewCount => window.viewCount;
        SessionJournal? ICarrierEventsHost.journal => window.journal;
        bool ICarrierEventsHost.PauseCameraOpen => window.game.PauseCameraOpen;
        bool ICarrierEventsHost.PauseViewsOpen => window.game.PauseViewsOpen;
        int ICarrierEventsHost.mediaEndedCount { get => window.mediaEndedCount; set => window.mediaEndedCount = value; }
        double ICarrierEventsHost.musicEndSeconds { set => window.musicEndSeconds = value; }
        StopwatchLike ICarrierEventsHost.musicTailClock => window.musicTailClock;
        bool ICarrierEventsHost.musicEnded { set => window.musicEnded = value; }
        bool ICarrierEventsHost.speedSoundOpened { set => window.speedSoundOpened = value; }
        int ICarrierEventsHost.speedSoundRetries { set => window.speedSoundRetries = value; }
        int ICarrierEventsHost.speedMediaOpenedCount { get => window.speedMediaOpenedCount; set => window.speedMediaOpenedCount = value; }
        int ICarrierEventsHost.speedMediaFailedCount { get => window.speedMediaFailedCount; set => window.speedMediaFailedCount = value; }
        string? ICarrierEventsHost.speedSoundFailMessage { set => window.speedSoundFailMessage = value; }
        string? ICarrierEventsHost.speedSoundFailedFile { get => window.speedSoundFailedFile; set => window.speedSoundFailedFile = value; }
        double ICarrierEventsHost.speedSoundFailedStep { set => window.speedSoundFailedStep = value; }
        string? ICarrierEventsHost.speedSoundFile => window.speedSoundFile;
        double ICarrierEventsHost.speedSoundStep => window.speedSoundStep;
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

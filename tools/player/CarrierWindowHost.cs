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
    /// ICarrierEventsHost; имена — PascalCase варианты прежних членов окна (T112a5-a).</summary>
    internal sealed class CarrierWindowHost : ICarrierEventsHost
    {
        private readonly MainWindow window;

        public CarrierWindowHost(MainWindow window)
        {
            this.window = window;
        }

        // --- ICarrierEventsHost: явная реализация переходника (T111f8ce1): обработчики событий
        // носителей уехали в Features/CarrierEvents.cs, члены окна остаются на месте,
        // имена интерфейса в PascalCase (T112a5-a) ---

        ICarrierView ICarrierEventsHost.Media => window.carrierView; // обёртки носителей: одна на элемент (T112s-c6d)
        ICarrierView ICarrierEventsHost.Media2 => window.carrierView2;
        ICarrierView ICarrierEventsHost.SpeedMedia => window.speedCarrierView;
        GhostCanvas ICarrierEventsHost.SecondGhost => window.secondGhost;
        void ICarrierEventsHost.ShowSecondSceneLayers() => window.ShowSecondSceneLayers(); // правило слоёв одно, на окне (S6, S7, T109ze-a5)
        bool ICarrierEventsHost.MediaOk { get => window.carrierState.MediaOk; set => window.carrierState.MediaOk = value; }
        DateTime ICarrierEventsHost.RestartClockGuardUtc => window.restartState.ClockGuardUtc; // T112y-b2: отличает повтор открытия цепочки смены ракурса от переоткрытия «Сначала»
        bool ICarrierEventsHost.Media2Ok { get => window.carrierState.Media2Ok; set => window.carrierState.Media2Ok = value; }
        bool ICarrierEventsHost.VideoOk => window.carrierState.VideoOk;
        double ICarrierEventsHost.SpeedFactor => window.speedFactor;
        UiMode ICarrierEventsHost.UiMode => window.settingsState.UiMode;
        string? ICarrierEventsHost.CurrentVideoFile => window.carrierState.CurrentVideoFile;
        string? ICarrierEventsHost.CurrentVideoFile2 => window.carrierState.CurrentVideoFile2;
        TimeSpan? ICarrierEventsHost.PendingRestore { get => window.carrierState.PendingRestore; set => window.carrierState.PendingRestore = value; }
        bool ICarrierEventsHost.PendingResume { get => window.carrierState.PendingResume; set => window.carrierState.PendingResume = value; }
        bool ICarrierEventsHost.SwitchingCamera { set => window.carrierState.SwitchingCamera = value; }
        Stage ICarrierEventsHost.Stage => window.stage;
        PreGameScreen ICarrierEventsHost.CurrentScreen => window.preGame.CurrentScreen;
        bool ICarrierEventsHost.Paused => window.paused;
        int ICarrierEventsHost.ViewCount => window.viewsFeature.ViewCount;
        SessionJournal? ICarrierEventsHost.Journal => window.journal;
        bool ICarrierEventsHost.PauseCameraOpen => window.game.PauseCameraOpen;
        bool ICarrierEventsHost.PauseViewsOpen => window.game.PauseViewsOpen;
        int ICarrierEventsHost.MediaEndedCount { get => window.carrierState.MediaEndedCount; set => window.carrierState.MediaEndedCount = value; }
        double ICarrierEventsHost.MusicEndSeconds { set => window.carrierState.MusicEndSeconds = value; }
        IMusicClock ICarrierEventsHost.MusicTailClock => window.carrierState.MusicTailClock;
        bool ICarrierEventsHost.MusicEnded { set => window.carrierState.MusicEnded = value; }
        bool ICarrierEventsHost.SpeedSoundOpened { set => window.carrierState.SpeedSoundOpened = value; }
        int ICarrierEventsHost.SpeedSoundRetries { set => window.carrierState.SpeedSoundRetries = value; }
        int ICarrierEventsHost.SpeedMediaOpenedCount { get => window.carrierState.SpeedMediaOpenedCount; set => window.carrierState.SpeedMediaOpenedCount = value; }
        int ICarrierEventsHost.SpeedMediaFailedCount { get => window.carrierState.SpeedMediaFailedCount; set => window.carrierState.SpeedMediaFailedCount = value; }
        string? ICarrierEventsHost.SpeedSoundFailMessage { set => window.carrierState.SpeedSoundFailMessage = value; }
        string? ICarrierEventsHost.SpeedSoundFailedFile { get => window.carrierState.SpeedSoundFailedFile; set => window.carrierState.SpeedSoundFailedFile = value; }
        double ICarrierEventsHost.SpeedSoundFailedStep { set => window.carrierState.SpeedSoundFailedStep = value; }
        string? ICarrierEventsHost.SpeedSoundFile => window.carrierState.SpeedSoundFile;
        double ICarrierEventsHost.SpeedSoundStep => window.carrierState.SpeedSoundStep;
        void ICarrierEventsHost.SetStatus(string text) => window.SetStatus(text);
        void ICarrierEventsHost.RestartDiag(string who, string extra) => window.RestartDiag(who, extra);
        void ICarrierEventsHost.UpdatePlayButton() => window.UpdatePlayButton();
        double ICarrierEventsHost.ClockSeconds() => window.ClockSeconds();
        void ICarrierEventsHost.ClosePauseCameraScreens() => window.ClosePauseCameraScreens();
        void ICarrierEventsHost.PauseScreensClosedByWindow() => window.PauseScreensClosedByWindow();
        void ICarrierEventsHost.FinishPlayback() => window.FinishPlayback();
        void ICarrierEventsHost.ApplySpeedSound() => window.ApplySpeedSound();
    }
}

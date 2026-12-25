// Тип-переходник шести поверхностей ввода (T111f8in4, дробление по правилу размеров владельца):
// явные реализации IEdgePagerHost, IGestureScanHost, IGesturePlaneHost, IGesturePoseHost,
// IVoiceGateHost и IUiModeSwitchHost переехали из MainWindow.Input.cs слово в слово, по одной
// строке на член; вместо членов окна переходник читает члены хранимого окна (window.*).
// Помощники ввода (EdgePagerDriver, GestureTargetScanner, GesturePlaneResolver, GesturePosePicker,
// VoiceGate, UiModeSwitcher) получают переходник вместо самого окна.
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

namespace PlayerTrial
{
    /// <summary>Переходник шести поверхностей ввода (T111f8in4): читает окно и подаётся
    /// помощникам ввода вместо самого окна; реализации явные, по одной строке на член.</summary>
    internal sealed class InputWindowHost : IEdgePagerHost, IGestureScanHost, IGesturePlaneHost, IGesturePoseHost, IVoiceGateHost, IUiModeSwitchHost
    {
        private readonly MainWindow window;

        internal InputWindowHost(MainWindow window) { this.window = window; }

        // --- Явная реализация IEdgePagerHost (T111f8in1): поверхность EdgePagerDriver, по одной строке на член ---
        Stage IEdgePagerHost.Stage => window.stage;
        bool IEdgePagerHost.CursorVisible => window.gestures.CursorVisible;
        PointingState? IEdgePagerHost.LastPointing => window.gestures.LastPointing;
        int IEdgePagerHost.StepCount => window.gestures.StepCount;
        double IEdgePagerHost.CursorX => window.gestures.CursorX;
        double IEdgePagerHost.ShellWidth => window.shell.ActualWidth;
        bool IEdgePagerHost.CanTurnForward => window.preGame.CanTurnForward;
        bool IEdgePagerHost.CanTurnBackward => window.preGame.CanTurnBackward;
        void IEdgePagerHost.TurnPage(int delta) => window.preGame.TurnPage(delta);
        void IEdgePagerHost.SetPageIndicator(bool showForward, bool showBackward, double forwardProgress, double backwardProgress)
            => window.preGame.SetPageIndicator(showForward, showBackward, forwardProgress, backwardProgress);
        bool IEdgePagerHost.PauseCameraOpen => window.game.PauseCameraOpen;
        bool IEdgePagerHost.PauseViewsOpen => window.game.PauseViewsOpen;
        int IEdgePagerHost.PauseCameraPage => window.game.PauseCameraPage;
        int IEdgePagerHost.PauseCameraPagesCount() => window.game.PauseCameraPagesCount();
        void IEdgePagerHost.SetPausePageIndicator(bool showForward, bool showBackward, double forwardProgress, double backwardProgress)
            => window.game.SetPausePageIndicator(showForward, showBackward, forwardProgress, backwardProgress);
        void IEdgePagerHost.TurnPausePage(int delta) => window.gestureInput.TurnPage(delta);

        // --- Явная реализация IGestureScanHost (T111f8in1): поверхность GestureTargetScanner ---
        bool IGestureScanHost.FinalShown => window.game.FinalShown;
        Panel IGestureScanHost.FinalBandRoot => window.game.FinalBandRoot;
        bool IGestureScanHost.PauseViewsOpen => window.game.PauseViewsOpen;
        Panel IGestureScanHost.PauseViewsRoot => window.game.PauseViewsRoot;
        bool IGestureScanHost.PauseCameraOpen => window.game.PauseCameraOpen;
        Panel IGestureScanHost.PauseCameraRoot => window.game.PauseCameraRoot;
        Panel IGestureScanHost.PauseMenuRoot => window.game.PauseMenuRoot;
        Button IGestureScanHost.NoButton => window.game.NoButton;
        bool IGestureScanHost.PauseMenuOpen => window.pauseMenuOpen;
        Grid IGestureScanHost.Shell => window.shell;

        // --- Явная реализация IGesturePlaneHost (T111f8in1): поверхность GesturePlaneResolver ---
        bool IGesturePlaneHost.GestureSceneSuppressed => window.gestureSceneSuppressed;
        bool IGesturePlaneHost.GesturePlaneFromScene => window.gesturePlaneFromScene;
        bool IGesturePlaneHost.NoSensor => window.opts.NoSensor;
        string? IGesturePlaneHost.Regress => window.opts.Regress;
        string? IGesturePlaneHost.GameState => window.opts.GameState;
        ScreenPlane? IGesturePlaneHost.SceneScreen => window.scene.Screen;
        ScreenPlane? IGesturePlaneHost.AssumedScreen() => window.scene.AssumedScreen();

        // --- Явная реализация IGesturePoseHost (T111f8in2): поверхность GesturePosePicker, по одной строке на член ---
        PlayerSession? IGesturePoseHost.Session => window.session;
        PreGameScreen IGesturePoseHost.CurrentScreen => window.preGame.CurrentScreen;
        bool IGesturePoseHost.LoginDuoConfirmOffer => window.preGame.LoginDuoConfirmOffer;
        bool IGesturePoseHost.LoginDuoMode => window.preGame.LoginDuoMode;
        int? IGesturePoseHost.DuoSlotChoosing => window.duoSlotChoosing;
        int? IGesturePoseHost.DuoSlotCreating => window.duoSlotCreating;
        PlayerSlots IGesturePoseHost.LoginSlots => window.loginSlots;
        PlayerSlots IGesturePoseHost.AttemptSlots => window.attemptSlots;
        PlayerSlots IGesturePoseHost.GestureMenuSlots => window.gestureMenuSlots;
        bool IGesturePoseHost.Duo => window.duo;
        int? IGesturePoseHost.GesturePersonId => window.gesturePersonId;
        Stage IGesturePoseHost.Stage => window.stage;
        int IGesturePoseHost.NearestUserId(SkeletonFrame frame, string trackerId) => MainWindow.NearestUserId(frame, trackerId);
        List<BodySpot> IGesturePoseHost.CollectBodySpots(SkeletonFrame frame, string trackerId) => MainWindow.CollectBodySpots(frame, trackerId);

        // --- Явная реализация IVoiceGateHost (T111f8in2): поверхность VoiceGate ---
        bool IVoiceGateHost.VoiceFrozen => window.voiceFrozen;
        UiMode IVoiceGateHost.UiMode => window.uiMode;
        Stage IVoiceGateHost.Stage => window.stage;
        PreGameScreen IVoiceGateHost.CurrentScreen => window.preGame.CurrentScreen;
        bool IVoiceGateHost.VoiceQuestionStep(PreGameScreen screen) => MainWindow.VoiceQuestionStep(screen, window.stepReaders.Read(screen));
        bool IVoiceGateHost.IsPaused => window.paused;
        int IVoiceGateHost.CountdownRemaining => window.countdownRemaining;
        SessionJournal? IVoiceGateHost.Journal => window.journal;
        bool IVoiceGateHost.Microphone { get => window.inputOptions.Microphone; set => window.inputOptions.Microphone = value; }
        void IVoiceGateHost.SetVoice(VoiceStatus status, double level01, string lastPhrase) => window.preGame.SetVoice(status, level01, lastPhrase);
        void IVoiceGateHost.ShowVoicePhrase(string? phrase) => window.game.ShowVoicePhrase(phrase);
        VoiceController IVoiceGateHost.Voice => window.voice;
        VoiceInput IVoiceGateHost.VoiceInput => window.voiceInput;

        // --- Явная реализация IUiModeSwitchHost (T111f8in2): поверхность UiModeSwitcher ---
        UiMode IUiModeSwitchHost.UiMode { get => window.uiMode; set => window.uiMode = value; }
        InputOptions IUiModeSwitchHost.InputOptions => window.inputOptions;
        Options IUiModeSwitchHost.Opts => window.opts;
        string? IUiModeSwitchHost.CurrentCamera => window.currentCamera;
        double IUiModeSwitchHost.SpeedFactor => window.speedFactor;
        double IUiModeSwitchHost.ZoomValue => window.zoomSlider.Value;
        bool IUiModeSwitchHost.ModeScene => window.mode == MainWindow.AppMode.Scene;
        ComboBox IUiModeSwitchHost.ModeBox => window.modeBox;
        StackPanel IUiModeSwitchHost.Bars => window.bars;
        Border IUiModeSwitchHost.HudPlate => window.hudPlate;
        FrameworkElement IUiModeSwitchHost.PreGameRoot => window.preGame.Root;
        DockPanel IUiModeSwitchHost.PlayRoot => window.playRoot;
        GameChrome IUiModeSwitchHost.Chrome => window.game;
        Grid IUiModeSwitchHost.Views => window.views;
        Grid IUiModeSwitchHost.DuoViews => window.duoViews;
        Grid IUiModeSwitchHost.VideoPanel => window.videoPanel;
        Grid IUiModeSwitchHost.GhostPanel => window.ghostPanel;
        GhostCanvas IUiModeSwitchHost.Ghost => window.ghost;
        IReadOnlyList<Button> IUiModeSwitchHost.RingButtons => window.ringButtons;
        void IUiModeSwitchHost.ApplyStage() => window.ApplyStage();
        void IUiModeSwitchHost.ClosePauseCameraScreens() => window.ClosePauseCameraScreens();
        void IUiModeSwitchHost.PauseScreensClosedByWindow() => window.PauseScreensClosedByWindow();
        void IUiModeSwitchHost.UpdatePlayButton() => window.UpdatePlayButton();
        void IUiModeSwitchHost.UpdateCardViewCamera() => window.UpdateCardViewCamera();
        string IUiModeSwitchHost.GameTrackTitle(string seq, bool gameForm, RecordEntry? entry) => MainWindow.GameTrackTitle(seq, gameForm, entry);
        RecordEntry? IUiModeSwitchHost.TitleEntry(string seq) => window.TitleEntry(seq);
        string IUiModeSwitchHost.AngleButtonLabel(string cam) => window.AngleButtonLabel(cam);
        void IUiModeSwitchHost.FollowerReset(double zoom) => window.follower?.Reset(zoom);
        void IUiModeSwitchHost.SetStatus(string text) => window.SetStatus(text);
    }
}

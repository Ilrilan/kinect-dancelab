// MainWindow.Input.cs — ввод: детекция и обработчики жестов, голос, RegisterFlowActions, SetUiMode.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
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
    internal sealed partial class MainWindow : Window, IGameChecks, IEdgePagerHost, IGestureScanHost, IGesturePlaneHost, IGesturePoseHost, IVoiceGateHost, IUiModeSwitchHost // T111f8in1 + T111f8in2: поверхности EdgePagerDriver, GestureTargetScanner, GesturePlaneResolver, GesturePosePicker, VoiceGate и UiModeSwitcher; реализации явные ниже
    {

        /// <summary>
        /// Тик жестов (S72-S77): в игровом оформлении на экранах до трека, где разрешены жесты, и на паузе
        /// без отсчёта попытки и без итоговой карточки; иначе слой пуст. Тело в WindowGestureTick (T111f8in3).
        /// </summary>
        internal void UpdateGestures() // internal: Regression/PreGameSceneDemos (К16-c); тело в WindowGestureTick (T111f8in3)
            => WindowGestureTick.Update(this);


        /// <summary>Листание у края листаемых экранов (S149, T110y2): переходник к EdgePagerDriver (T111f8in1).</summary>
        internal void UpdateEdgePager(PreGameScreen? screen) => edgePagerDriver.UpdateEdgePager(screen); // internal: WindowGestureTick (T111f8in3)


        /// <summary>Цели жестов на паузе и итогах (S103, S148, S151): переходник к GestureTargetScanner (T111f8in1).</summary>
        internal List<GestureTarget> CollectPauseGestureTargets() // internal: Regression/UiStartRegression, UiGameScreensRegression (T111f8sr)
            => gestureTargetScanner.CollectPauseGestureTargets();


        /// <summary>Поза для жестов (trial-duel, S10, T107f): переходник к GesturePosePicker (T111f8in2).</summary>
        internal ReconstructedPose? NearestPoseForGestures(bool hold = true) // internal: WindowGestureTick (T111f8in3)
            => gesturePosePicker.NearestPoseForGestures(hold);


        /// <summary>Места для выбора позы жестов при duo (S10, T107f): переходник к GesturePosePicker (T111f8in2).</summary>
        private IReadOnlyList<SlotView> GestureDuoSlotViews()
            => gesturePosePicker.GestureDuoSlotViews();


        /// <summary>Цели жестов видимого экрана: кнопки и элементы с прикреплённым действием, в границах окна (S74):
        /// переходник к GestureTargetScanner (T111f8in1); закрытый обход дерева уехал со сканером без переходника.</summary>
        internal List<GestureTarget> CollectGestureTargets(DependencyObject root) // internal: Regression/PreGameUiChecks (К16-b)
            => gestureTargetScanner.CollectGestureTargets(root);


        /// <summary>Проверки зовут тот же путь, что событие жеста (T111f2b2): строку ввода
        /// пишет источник (GestureInput), команду «нет, назад» ведёт общий вход по таблице.</summary>
        internal void OnGestureShake() // internal: Regression/CatalogBrowseRegression (К16-cat1)
        {
            gestureInput.Shake();
        }


        /// <summary>Временная линза состояния окна для координатора (T111f2b2, правило
        /// «Временная линза»): экран пока пишет окно, поэтому координатор берёт состояние
        /// здесь; снимается в T111f5d вместе с последним писателем экрана. На ступени Play —
        /// шаг автомата (C1c-2): признаки хода выводятся из шага, сверка «шаг = линза(поля)» снята
        /// с задачей C2. Окно на игровой ступени без попытки (снимки и регрессии
        /// открывают игру без входа в попытку) — шаг по данным носителя: Paused, если носитель стоит,
        /// иначе Playing: так автомат входит на ступень по первому событию. Шаг экрана до игры
        /// читает реестр читателей (T111f4b): читатели регистрируют семейства экранов в своих
        /// файлах MainWindow.Flow.<семейство>.cs; чтение экрана и шага остаётся временной линзой
        /// (снимается в T111f5d). На границе ступени и
        /// вне её координатор по ней ведёт автомат за окном (правило границы в Handle).</summary>
        internal FlowState ReadFlowState() // internal: WindowCommandInput (T111f8mw2)
        {
            if (stage != Stage.Play)
            {
                return FlowState.PreGame(preGame.CurrentScreen, stepReaders.Read(preGame.CurrentScreen));
            }

            var step = attemptFlow.Step; // шаг ступени Play у автомата; вне её — пустая строка
            return step.Length > 0
                ? FlowState.Play(step)
                : FlowState.Play(carrierState.Halted ? PlaySteps.Paused : PlaySteps.Playing); // игра без попытки: вход на ступень по данным носителя
        }


        /// <summary>Регистрация действий по именам из таблицы переходов (T111f2b2, принцип 9):
        /// мосты зовут прежний код окна (время действия не менялось, К2); строки «нет» ступени
        /// Play зовут код веток снятого моста LegacyShake (T111f3b0), остальные действия
        /// ступени Play — существующие методы окна. Строки Back и прочие источники приходят
        /// в T111f2c — здесь не регистрируются. Тело в WindowFlowActions (T111f8in3).</summary>
        internal void RegisterFlowActions() // internal: WindowCommandInput (T111f8mw2); тело в WindowFlowActions (T111f8in3)
            => WindowFlowActions.RegisterActions(this);


        /// <summary>Регистрация условий строк по именам из таблицы (specs/player/trial-architecture-change.md,
        /// этап B: рестарт и старт — B2, плей/пауза и поза остановки — B1 и B3): условие только
        /// читает данные и прежний шаг. Тело в WindowFlowActions (T111f8in3).</summary>
        internal void RegisterFlowGuards() // internal: WindowCommandInput (T111f8mw2); тело в WindowFlowActions (T111f8in3)
            => WindowFlowActions.RegisterGuards(this);


        /// <summary>Нажатие жестом (S82, редакция 2): кивок на учебной кнопке в шаге кивка засчитывает шаг.
        /// Строка activate того же текста, в конце — суффикс источника нажатия по
        /// LastConfirmSource (S154, T110ah2b): «side-arm» — вторая рука, «foot» — нога,
        /// «hold» — удержание; «nod» и пусто — без суффикса.</summary>
        internal void OnGestureActivated(FrameworkElement element) // internal: WindowCommandInput (T111f8mw2)
        {
            journal?.Input("activate", "нажатие цели жестом: " + ElementLabels.Label(element)
                + "; " + gestures.JournalCursor() + "; " + gestures.JournalHead()
                + ConfirmSources.Suffix(gestures.LastConfirmSource)); // ввод (T110ad2; курсор и голова — T110ai1; суффикс — S154, T110ah2b)
            if (!tutorialOn || !ReferenceEquals(element, preGame.TutorialPracticeButton))
            {
                return;
            }

            if (tutorialStep == TutorialStep.Nod)
            {
                NextTutorialStep();
            }
        }


        /// <summary>Голос слушает в меню и на паузе (S84): переходник к VoiceGate (T111f8in2).</summary>
        private void UpdateVoice()
            => voiceGate.UpdateVoice();


        /// <summary>Индикатор голоса в шапке (S86): переходник к VoiceGate (T111f8in2).</summary>
        internal void OnVoiceStatusChanged(VoiceStatus status) // internal: WindowCommandInput (T111f8mw2); VoiceGate (T111f8in2)
            => voiceGate.OnVoiceStatusChanged(status);


        /// <summary>Клавиша V и кнопка микрофона (S90): переходник к VoiceGate (T111f8in2).</summary>
        internal void ToggleVoice() // internal: WindowKeys (T111f8mw1)
            => voiceGate.ToggleVoice();


        /// <summary>Голосовая команда вызывает то же действие, что и кнопка текущего экрана (S87): переходник к VoiceGate (T111f8in2); тело в WindowVoiceRoute (T111f8in3).</summary>
        internal void OnVoiceCommand(VoiceCommand command) // internal: Regression/PreGameSceneCheckRegression (К16-e); тело в WindowVoiceRoute (T111f8in3)
            => WindowVoiceRoute.OnVoiceCommand(this, command);


        /// <summary>Временный маршрут голосовых действий, ещё не перенесённых в таблицу
        /// (T111f3, T111f5c): голосовое «назад» остаётся здесь до решения владельца (заметка
        /// в спеке под T111f2b2), команды экранов до игры — до T111f4; команды ступени Play
        /// («продолжить», «сначала», «старт», «к трекам», «ракурс N», «два/один ракурс»,
        /// «дальше» и «назад» на экране положений) переводит VoiceInput по таблице
        /// PlayCommandOf (T111f3b2). «Нет» ушёл в таблицу как Cancel(Voice) (S155, T155).
        /// «Старт» на карточке записи ушёл в таблицу как Press цели Record:Start — решает
        /// VoiceInput (T111f4k3b). Строку ввода «voice» и проверку режима оформления
        /// делает источник (VoiceInput).
        /// Дальше — прежний OnVoiceCommand без первой строки, без проверки оформления и без
        /// случаев Yes, No и команд ступени Play: всё в том же порядке. Тело в WindowVoiceRoute (T111f8in3).</summary>
        internal void LegacyVoiceCommand(VoiceCommand command) // internal: WindowCommandInput (T111f8mw2); тело в WindowVoiceRoute (T111f8in3)
            => WindowVoiceRoute.LegacyVoiceCommand(this, command);


        /// <summary>Скорость голосом на карточке записи (S92, T93): одна ступень среди ступеней
        /// GameChrome.SpeedSteps — direction −1 «медленнее» (ближайшая меньшая, не выше 0.5 — на месте),
        /// +1 «быстрее» (ближайшая большая, не меньше 2 — на месте). Значение идёт через speedSlider,
        /// как от кнопок игрового экрана. Тело в WindowVoiceRoute (T111f8in3).</summary>
        private void StepSpeedVoice(int direction)
            => WindowVoiceRoute.StepSpeedVoice(this, direction);


        /// <summary>Экран сцены для курсора жеста (S115, S120): переходник к GesturePlaneResolver (T111f8in1).</summary>
        internal ScreenPlane? GestureScreenPlane() // internal: Regression/PreGameSceneCheckRegression (К16-e)
            => gesturePlaneResolver.GestureScreenPlane();


        /// <summary>Переключение оформления (S50, S51): переходник к UiModeSwitcher (T111f8in2);
        /// фон окна пишет окно одной строкой прежнего тела после вызова типа.</summary>
        internal void SetUiMode(UiMode ui) // internal: Regression/PreGamePlaybackRegression (T111f8sr)
        {
            if (ui == uiMode)
            {
                return;
            }

            uiModeSwitcher.SetUiMode(ui);
            Background = ui == UiMode.Game ? GameStyle.StageBrush() : new SolidColorBrush(Color.FromRgb(0x10, 0x11, 0x14));
        }

        // --- Поверхность проверок IGameChecks (T111f5a2): запись заморозки часов жестов от водителей
        // снимков. Когда поле переедет к владельцу, поменяется только эта строка — водители зовут
        // IGameChecks. ---
        void IGameChecks.SetGesturesFrozen(bool value) => gesturesFrozen = value;

        // --- T111f8in1: тела ушли в Features/EdgePagerDriver.cs, Features/GestureTargetScanner.cs и
        // Features/GesturePlaneResolver.cs слово в слово; состояние окна сущности читают через узкие
        // поверхности (явные реализации ниже), прежние имена — переходники к ним ---
        private EdgePagerDriver? _edgePagerDriverField;
        private EdgePagerDriver edgePagerDriver => _edgePagerDriverField ??= new EdgePagerDriver(this, edgePager);
        private GestureTargetScanner? _gestureTargetScannerField;
        private GestureTargetScanner gestureTargetScanner => _gestureTargetScannerField ??= new GestureTargetScanner(this);
        private GesturePlaneResolver? _gesturePlaneResolverField;
        private GesturePlaneResolver gesturePlaneResolver => _gesturePlaneResolverField ??= new GesturePlaneResolver(this);

        // --- Явная реализация IEdgePagerHost (T111f8in1): поверхность EdgePagerDriver, по одной строке на член ---
        Stage IEdgePagerHost.Stage => stage;
        bool IEdgePagerHost.CursorVisible => gestures.CursorVisible;
        PointingState? IEdgePagerHost.LastPointing => gestures.LastPointing;
        int IEdgePagerHost.StepCount => gestures.StepCount;
        double IEdgePagerHost.CursorX => gestures.CursorX;
        double IEdgePagerHost.ShellWidth => shell.ActualWidth;
        bool IEdgePagerHost.CanTurnForward => preGame.CanTurnForward;
        bool IEdgePagerHost.CanTurnBackward => preGame.CanTurnBackward;
        void IEdgePagerHost.TurnPage(int delta) => preGame.TurnPage(delta);
        void IEdgePagerHost.SetPageIndicator(bool showForward, bool showBackward, double forwardProgress, double backwardProgress)
            => preGame.SetPageIndicator(showForward, showBackward, forwardProgress, backwardProgress);
        bool IEdgePagerHost.PauseCameraOpen => game.PauseCameraOpen;
        bool IEdgePagerHost.PauseViewsOpen => game.PauseViewsOpen;
        int IEdgePagerHost.PauseCameraPage => game.PauseCameraPage;
        int IEdgePagerHost.PauseCameraPagesCount() => game.PauseCameraPagesCount();
        void IEdgePagerHost.SetPausePageIndicator(bool showForward, bool showBackward, double forwardProgress, double backwardProgress)
            => game.SetPausePageIndicator(showForward, showBackward, forwardProgress, backwardProgress);
        void IEdgePagerHost.TurnPausePage(int delta) => gestureInput.TurnPage(delta);

        // --- Явная реализация IGestureScanHost (T111f8in1): поверхность GestureTargetScanner ---
        bool IGestureScanHost.FinalShown => game.FinalShown;
        Panel IGestureScanHost.FinalBandRoot => game.FinalBandRoot;
        bool IGestureScanHost.PauseViewsOpen => game.PauseViewsOpen;
        Panel IGestureScanHost.PauseViewsRoot => game.PauseViewsRoot;
        bool IGestureScanHost.PauseCameraOpen => game.PauseCameraOpen;
        Panel IGestureScanHost.PauseCameraRoot => game.PauseCameraRoot;
        Panel IGestureScanHost.PauseMenuRoot => game.PauseMenuRoot;
        Button IGestureScanHost.NoButton => game.NoButton;
        bool IGestureScanHost.PauseMenuOpen => pauseMenuOpen;
        Grid IGestureScanHost.Shell => shell;

        // --- Явная реализация IGesturePlaneHost (T111f8in1): поверхность GesturePlaneResolver ---
        bool IGesturePlaneHost.GestureSceneSuppressed => gestureSceneSuppressed;
        bool IGesturePlaneHost.GesturePlaneFromScene => gesturePlaneFromScene;
        bool IGesturePlaneHost.NoSensor => opts.NoSensor;
        string? IGesturePlaneHost.Regress => opts.Regress;
        string? IGesturePlaneHost.GameState => opts.GameState;
        ScreenPlane? IGesturePlaneHost.SceneScreen => scene.Screen;
        ScreenPlane? IGesturePlaneHost.AssumedScreen() => scene.AssumedScreen();

        // --- T111f8in2: тела ушли в Features/GesturePosePicker.cs, Features/VoiceGate.cs и
        // Features/UiModeSwitcher.cs слово в слово; состояние окна сущности читают через узкие
        // поверхности (явные реализации ниже), прежние имена — переходники к ним ---
        private GesturePosePicker? _gesturePosePickerField;
        private GesturePosePicker gesturePosePicker => _gesturePosePickerField ??= new GesturePosePicker(this);
        private VoiceGate? _voiceGateField;
        internal VoiceGate voiceGate => _voiceGateField ??= new VoiceGate(this); // internal: WindowVoiceRoute (T111f8in3)
        private UiModeSwitcher? _uiModeSwitcherField;
        private UiModeSwitcher uiModeSwitcher => _uiModeSwitcherField ??= new UiModeSwitcher(this);

        // --- Явная реализация IGesturePoseHost (T111f8in2): поверхность GesturePosePicker, по одной строке на член ---
        PlayerSession? IGesturePoseHost.Session => session;
        PreGameScreen IGesturePoseHost.CurrentScreen => preGame.CurrentScreen;
        bool IGesturePoseHost.LoginDuoConfirmOffer => preGame.LoginDuoConfirmOffer;
        bool IGesturePoseHost.LoginDuoMode => preGame.LoginDuoMode;
        int? IGesturePoseHost.DuoSlotChoosing => duoSlotChoosing;
        int? IGesturePoseHost.DuoSlotCreating => duoSlotCreating;
        PlayerSlots IGesturePoseHost.LoginSlots => loginSlots;
        PlayerSlots IGesturePoseHost.AttemptSlots => attemptSlots;
        PlayerSlots IGesturePoseHost.GestureMenuSlots => gestureMenuSlots;
        bool IGesturePoseHost.Duo => duo;
        int? IGesturePoseHost.GesturePersonId => gesturePersonId;
        Stage IGesturePoseHost.Stage => stage;
        int IGesturePoseHost.NearestUserId(SkeletonFrame frame, string trackerId) => NearestUserId(frame, trackerId);
        List<BodySpot> IGesturePoseHost.CollectBodySpots(SkeletonFrame frame, string trackerId) => CollectBodySpots(frame, trackerId);

        // --- Явная реализация IVoiceGateHost (T111f8in2): поверхность VoiceGate ---
        bool IVoiceGateHost.VoiceFrozen => voiceFrozen;
        UiMode IVoiceGateHost.UiMode => uiMode;
        Stage IVoiceGateHost.Stage => stage;
        PreGameScreen IVoiceGateHost.CurrentScreen => preGame.CurrentScreen;
        bool IVoiceGateHost.VoiceQuestionStep(PreGameScreen screen) => VoiceQuestionStep(screen, stepReaders.Read(screen));
        bool IVoiceGateHost.IsPaused => paused;
        int IVoiceGateHost.CountdownRemaining => countdownRemaining;
        SessionJournal? IVoiceGateHost.Journal => journal;
        bool IVoiceGateHost.Microphone { get => inputOptions.Microphone; set => inputOptions.Microphone = value; }
        void IVoiceGateHost.SetVoice(VoiceStatus status, double level01, string lastPhrase) => preGame.SetVoice(status, level01, lastPhrase);
        void IVoiceGateHost.ShowVoicePhrase(string? phrase) => game.ShowVoicePhrase(phrase);
        VoiceController IVoiceGateHost.Voice => voice;
        VoiceInput IVoiceGateHost.VoiceInput => voiceInput;

        // --- Явная реализация IUiModeSwitchHost (T111f8in2): поверхность UiModeSwitcher ---
        UiMode IUiModeSwitchHost.UiMode { get => uiMode; set => uiMode = value; }
        InputOptions IUiModeSwitchHost.InputOptions => inputOptions;
        Options IUiModeSwitchHost.Opts => opts;
        string? IUiModeSwitchHost.CurrentCamera => currentCamera;
        double IUiModeSwitchHost.SpeedFactor => speedFactor;
        double IUiModeSwitchHost.ZoomValue => zoomSlider.Value;
        bool IUiModeSwitchHost.ModeScene => mode == AppMode.Scene;
        ComboBox IUiModeSwitchHost.ModeBox => modeBox;
        StackPanel IUiModeSwitchHost.Bars => bars;
        Border IUiModeSwitchHost.HudPlate => hudPlate;
        FrameworkElement IUiModeSwitchHost.PreGameRoot => preGame.Root;
        DockPanel IUiModeSwitchHost.PlayRoot => playRoot;
        GameChrome IUiModeSwitchHost.Chrome => game;
        Grid IUiModeSwitchHost.Views => views;
        Grid IUiModeSwitchHost.DuoViews => duoViews;
        Grid IUiModeSwitchHost.VideoPanel => videoPanel;
        Grid IUiModeSwitchHost.GhostPanel => ghostPanel;
        GhostCanvas IUiModeSwitchHost.Ghost => ghost;
        IReadOnlyList<Button> IUiModeSwitchHost.RingButtons => ringButtons;
        void IUiModeSwitchHost.ApplyStage() => ApplyStage();
        void IUiModeSwitchHost.ClosePauseCameraScreens() => ClosePauseCameraScreens();
        void IUiModeSwitchHost.PauseScreensClosedByWindow() => PauseScreensClosedByWindow();
        void IUiModeSwitchHost.UpdatePlayButton() => UpdatePlayButton();
        void IUiModeSwitchHost.UpdateCardViewCamera() => UpdateCardViewCamera();
        string IUiModeSwitchHost.GameTrackTitle(string seq, bool gameForm, RecordEntry? entry) => GameTrackTitle(seq, gameForm, entry);
        RecordEntry? IUiModeSwitchHost.TitleEntry(string seq) => TitleEntry(seq);
        string IUiModeSwitchHost.AngleButtonLabel(string cam) => AngleButtonLabel(cam);
        void IUiModeSwitchHost.FollowerReset(double zoom) => follower?.Reset(zoom);
        void IUiModeSwitchHost.SetStatus(string text) => SetStatus(text);

        // --- T111f8mw: члены перенесены сюда из MainWindow.cs по основному месту использования, текст без изменений ---
        internal readonly TextBlock status = new TextBlock { Foreground = Text, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 12, 0), MaxWidth = 640, TextTrimming = TextTrimming.CharacterEllipsis }; // internal: Regression/PreGameStyleGesturesRegression (К16-j)
        /// <summary>Игровое оформление (S50-S56): полосы HUD и слой над сценой; в отладке скрыты.</summary>
        internal readonly GameChrome game = new GameChrome(); // internal: Regression/CatalogBrowseRegression (К16-cat1)
        /// <summary>Место, ждущее выбор профиля на экране профилей (T107c2): 0 — левое, 1 — правое.</summary>
        internal int? duoSlotChoosing { get => Profiles.duoSlotChoosing; set => Profiles.duoSlotChoosing = value; } // internal: Regression/DuoLoginHeadAnswersRegression (T111f8sr)
        /// <summary>Место, ждущее новый профиль на карточке создания (T107c2): 0 — левое, 1 — правое.</summary>
        internal int? duoSlotCreating { get => Profiles.duoSlotCreating; set => Profiles.duoSlotCreating = value; } // internal: Regression/DuoLoginHeadAnswersRegression (T111f8sr)
        /// <summary>Жесты (specs/player/trial-gesture-menu.md, редакция 2, S72-S77): курсор строго за рукой,
        /// выбор по ореолу, нажатие кивком, покачивание.</summary>
        internal readonly GestureController gestures = new GestureController(); // internal: Regression/PreGameUiChecks (К16-b)
        /// <summary>Листание у края листаемых экранов (T110y2, S149): на экране один листаемый
        /// список — один EdgePager; Reset при входе на экран. Покой руки — LastPointing
        /// основного контроллера жестов (второго трекера нет, пункт 10 брифа).</summary>
        internal readonly EdgePager edgePager; // создаётся в конструкторе с удержанием из настройки (T110ae2); internal: Regression/PreGameUiChecks (К16-b)
        /// <summary>Слой жестов поверх обеих ступеней окна (S74, S75).</summary>
        internal readonly GestureOverlay gestureOverlay = new GestureOverlay(); // internal: Regression/PreGameStyleGesturesRegression (К16-j)
        /// <summary>Отладочная строка, когда сцены нет и курсор жеста не показывается (S115).</summary>
        internal const string GestureSceneMissingText = "жесты: сцена не настроена"; // internal: Regression/PreGameStyleGesturesRegression (К16-j)
        /// <summary>Внутренний выключатель регрессии (S120, T110d): плоскость курсора берётся
        /// только из сцены — сохранённый экран, иначе экран по предположению, иначе null;
        /// демо-подмены нет даже без сенсора.</summary>
        private bool gesturePlaneFromScene;
        internal ReconstructedPose? gestureDemoPose = null;       // синтетический человек вместо сенсора (снимки, регрессия); internal: Regression/PreGameStyleGesturesRegression (К16-j)
        internal PreGameScreen? gestureScreen;                    // экран прошлого тика: при смене жесты сбрасываются; internal: WindowGestureTick (T111f8in3)
        internal string gestureFitsNote = string.Empty;           // последняя заметка о непомещающихся зонах (регрессия, S99); internal: WindowGestureTick (T111f8in3)
        /// <summary>Обучение жестам (specs/player/trial-gesture-menu.md, S80-S82, T78; редакция 3, S137: шаг «Остановка танца»): шаг, часы наставника, голос.</summary>
        private bool tutorialOn { get => tutorial.tutorialOn; } // пересылка: поле переехало в TutorialFeature (T111f5b); зовёт вход
        private TutorialStep tutorialStep { get => tutorial.tutorialStep; } // пересылка: поле переехало в TutorialFeature (T111f5b); зовёт вход
        /// <summary>Голосовые команды (specs/player/trial-voice-menu.md, S84-S90, T82).</summary>
        internal readonly VoiceController voice; // internal: Regression/CatalogRingCardsRegression, CatalogRunsRegression, CatalogUi (К16-cat2), поле только для чтения
        /// <summary>Текущая ступень окна (S66, T70): PreGame до «Старта», Play с загруженной записью.</summary>
        internal Stage stage = Stage.Play; // internal: Regression/CaptureRunRegression (T111f8sr)
        /// <summary>Корень игровой площади (S69, T68): игровой экран или экраны до трека;
        /// размеры задаёт обёртка (ApplyPlayArea), все расчёты размеров меряют shell, то есть
        /// площадь, а не окно (T109lf).</summary>
        internal readonly Grid shell = new Grid(); // internal: Regression/PreGameUiChecks (К16-b)
        internal double speedFactor { get => carrierState.SpeedFactor; set => carrierState.SpeedFactor = value; } // internal: Regression/PreGameVoiceSpeedAngleRegression (К16-j)
        internal readonly GestureInput gestureInput;
    }
}

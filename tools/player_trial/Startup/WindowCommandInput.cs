using System.IO;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Voice;

namespace PlayerTrial
{
    /// <summary>
    /// Общий вход команд главного окна (T111f8mw2): кусок конструктора MainWindow «общий
    /// вход команд» (T111f2b2, specs/player/trial-architecture.md, «Переходники: один вход
    /// команд») вынесен слово в слово; обращения к членам окна идут через window.
    /// Readonly-поля окна строит Make*, подписки и регистрации делают Wire*.
    /// </summary>
    internal static class WindowCommandInput
    {
        // окно только собирает части — включатели, вход, автомат, реестр действий,
        // координатор — и источник жестов; куда ведут «да» и «нет», решает таблица переходов
        internal static InputOptions MakeInputOptions(MainWindow window)
        {
            return new InputOptions { Mode = window.settingsState.UiMode, Gestures = window.gestures.Enabled, Microphone = window.settingsState.Tuning.Voice }; // голос включён по умолчанию, но выключен в настройках — источник молчит (S156, T156): сам голос создаётся ниже, включение переносит ToggleVoice
        }

        internal static FlowMachine MakeMachine(MainWindow window)
        {
            return new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login));
        }

        internal static FlowActions MakeActions(MainWindow window)
        {
            return new FlowActions();
        }

        internal static FlowGuards MakeGuards(MainWindow window)
        {
            return new FlowGuards(); // условия строк регистрирует RegisterFlowGuards (этап B: по семействам действий)
        }

        internal static PreGameStepReaders MakeStepReaders(MainWindow window)
        {
            return new PreGameStepReaders(); // до координатора: линза ReadFlowState читает шаг у реестра (T111f4b)
        }

        internal static FlowCoordinator MakeCoordinator(MainWindow window)
        {
            return new FlowCoordinator(window.machine, window.actions, window.guards, window.journal, window.ReadFlowState);
        }

        internal static UserInput MakeUserInput(MainWindow window)
        {
            return new UserInput(
                window.coordinator.Handle,
                toRun =>
                {
                    if (window.Dispatcher.CheckAccess())
                    {
                        toRun(); // уже в потоке интерфейса: исполняется сразу
                    }
                    else
                    {
                        window.Dispatcher.BeginInvoke(toRun); // событие сенсора — в поток интерфейса (К9)
                    }
                },
                window.inputOptions);
        }

        internal static AttemptFlow MakeAttemptFlow(MainWindow window)
        {
            return new AttemptFlow(window.userInput, window.machine, window.coordinator); // события попытки (T111f3b4+T111f3c1a): автомат и координатор созданы выше; до RegisterFlowActions и до первого обращения фичи
        }

        internal static PreGameFlow MakePreGameFlow(MainWindow window)
        {
            return new PreGameFlow(window.userInput); // события до игры (T111f4): вход команд создан выше; фичам поверхность передадут задачи семейств (T111f4c-j)
        }

        internal static void WireFlows(MainWindow window)
        {
            window.RegisterFlowActions();
            window.RegisterFlowGuards();
            MainWindow.RegisterMiscFlowGuards(window.guards, window); // условия строк семейств до игры (T111f4c-j) регистрируются здесь; пока реестры пусты — поведение игры не меняется
            MainWindow.RegisterSceneFlowGuards(window.guards, window);
            MainWindow.RegisterRecordFlowGuards(window.guards, window);
            MainWindow.RegisterProfilesFlowGuards(window.guards, window);
            MainWindow.RegisterLoginFlowGuards(window.guards, window);
        }

        internal static GestureInput MakeGestureInput(MainWindow window)
        {
            return new GestureInput(window.gestures, window.userInput, window.journal); // кивок и покачивание идут через общий вход: подписки окна на Shake и FreeNod сняты (T111f2b2)
        }

        internal static PointerInput MakePointerInput(MainWindow window)
        {
            return new PointerInput(window, window.userInput); // мышь по кнопкам с объявленной командой: «назад» шапки — через таблицу (T111f2c2); освобождается вместе с окном — как gestureInput, у окна нет Dispose-сайта
        }

        internal static KeyboardInput MakeKeyboardInput(MainWindow window)
        {
            return new KeyboardInput(window.userInput, window.journal); // Space и R через общий вход на ступени Play (T111f3b1); освобождения подписок нет — подписок на события у переходника нет
        }

        internal static void WireActions(MainWindow window)
        {
            MainWindow.RegisterMiscFlowActions(window.actions, window); // действия строк Press целей до игры семейства Misc (T111f5d2a3)
            MainWindow.RegisterSceneFlowActions(window.actions, window); // действия строк Press целей до игры семейства Scene (T111f5d2a3)
            window.SubscribeMiscTutorialFlow();
            window.SubscribeSceneCheckFlow();
            window.gestures.Activated += window.OnGestureActivated; // нажатия жестом: зачёт шагов обучения (S82, T78)
        }

        internal static VoiceController MakeVoice(MainWindow window)
        {
            return new VoiceController(MainWindow.RepoRoot()); // голосовые команды: модель, устройство, состояние (S86, T82)
        }

        internal static VoiceInput MakeVoiceInput(MainWindow window)
        {
            return new VoiceInput(window.voice, window.userInput, window.journal, window.LegacyVoiceCommand, () => window.stage == Stage.Play, () => window.stage == Stage.PreGame && window.preGame.CurrentScreen == PreGameScreen.Record); // голос через общий вход: «да» — Confirm(Voice), команды ступени Play — по таблице PlayCommandOf (T111f3b2), «старт» на карточке записи — строкой Press цели Record:Start (T111f4k3b), «назад» и остальные экраны до игры — прежний маршрут окна (T111f2b3)
        }

        internal static void WireVoiceHandlers(MainWindow window)
        {
            window.voice.StatusChanged += window.OnVoiceStatusChanged; // индикатор шапки (S86)
            window.voice.VoiceAllowed = window.settingsState.Tuning.Voice; // выключатель голоса из настройки при старте (S156, T156); подписка выше — статус дойдёт до шапки
            MainWindow.RegisterRecordFlowActions(window.actions, window); // действия строк Press целей до игры семейства Record (T111f5d2a3)
            window.SubscribeRecordFlow();

            window.SubscribeRecordPreviewFlow();
        }

        internal static void WireProfiles(MainWindow window)
        {
            // экран профиля и вход (S67, T71, T72); хранилище --profiles (S68)
            window.Profiles.profilesPath = window.opts.Profiles == null
                ? ProfileStore.DefaultPath
                : Path.IsPathRooted(window.opts.Profiles) ? window.opts.Profiles : Path.Combine(MainWindow.RepoRoot(), window.opts.Profiles);
            MainWindow.RegisterProfilesFlowActions(window.actions, window); // действия строк Press целей до игры семейства Profiles (T111f5d2a3)
            MainWindow.RegisterLoginFlowActions(window.actions, window); // действия строк Press целей до игры семейства Login (T111f5d2a3)
            window.SubscribeProfilesFlow();
            window.SubscribeLoginFlow();
            window.SubscribeLoginDuoFlow();
            window.SubscribeSceneParamsFlow();
            window.SubscribeMiscSettingsFlow();
            window.SubscribeSceneSetupFlow();
            window.SubscribeProfilesEditFlow();

            // локальная модель советов и раздел «Что потренировать дальше» (trial-history,
            // разделы 5-6, T103d2b); отладка клиента идёт и из фоновых потоков — в поток интерфейса
            window.advisor = new AdvisorClient(MainWindow.RepoRoot(), window.AdvisorDebug);
            window.SubscribeProfilesHistoryFlow();
        }
    }
}

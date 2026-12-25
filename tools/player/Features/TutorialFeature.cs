// Features/TutorialFeature.cs — обучение жестам как фича (T111f5b, specs/player/architecture.md,
// раздел «Фичи», шаблон выноса фичи): состояние и методы области переехали из MainWindow.Tutorial.cs
// слово в слово (принцип 11). Окно и вид общаются с фичей через две узкие поверхности:
// ITutorialView — показ (реализует PreGameChrome), ITutorialHost — члены окна вне области.
// Дробление на сущности (T111f8sl19): план шагов — TutorialStepPlan, кадр человека —
// TutorialUserFrameSource, ход шага по тикам — TutorialStepTicker, зачёт нажатия учебной
// кнопки — TutorialActivationRule.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    /// <summary>Поверхность показа обучения (принцип 5): ровно те члены вида, которые перенесённый код зовёт сегодня.</summary>
    internal interface ITutorialView
    {
        /// <summary>Показ экрана до игры: фича открывает обучение и главное меню после завершения.
        /// Сигнатура повторяет метод вида Show; второй параметр фичей не подаётся.</summary>
        void Show(PreGameScreen screen, string? remeasureProfileId = null);

        /// <summary>Экран, показанный видом сейчас: уход из обучения, если вид покинул экран обучения.</summary>
        PreGameScreen CurrentScreen { get; }

        /// <summary>Показ шага обучения: шаг, наставник, силуэт человека, сдвиг головы наставника и часы шага.</summary>
        void ShowTutorial(TutorialStep step, CanonicalFrame leader, CanonicalFrame? user, double headShiftXM, double headShiftYM, double tSec);

        /// <summary>Кнопка звука обучения: голос включён или выключен.</summary>
        void SetTutorialSpeaker(bool on);

        /// <summary>Хранилище профилей обновилось после зачёта обучения.</summary>
        void SetProfiles(ProfileStoreState state);

        /// <summary>Учебная кнопка «Нажмите жестом» (S82): фича сверяет с ней нажатия шагов
        /// «да» новых способов (S157). Вид отдаёт уже показанную кнопку; вне экрана обучения — null.</summary>
        Button? TutorialPracticeButton { get; }

        /// <summary>План шагов обучения (S157, T157): фича передаёт построенный по включателям
        /// план ядра; вид по нему строит точки и подпись оставшихся шагов и сам план не считает.</summary>
        void ShowTutorialPlan(IReadOnlyList<TutorialStep> plan);

        /// <summary>Маска способов для подсказок экранов (правка первого контура T157b): фича
        /// передаёт маску шага тем же путём, каким окно передаёт включатели (SetConfirmMethods,
        /// S156, T156); реализация у вида общая с окном, тел файл окна не добавляет.</summary>
        void SetConfirmMethods(ConfirmMethods methods);
    }

    /// <summary>Поверхность окна на время переноса (шаблон выноса, п. 3): члены окна вне области обучения,
    /// которые перенесённый код зовёт сегодня; сужается с каждым шагом, к T111f7 — пустая.</summary>
    internal interface ITutorialHost
    {
        /// <summary>Режим окна: обучение существует только в UiMode.Game.</summary>
        UiMode UiMode { get; }

        /// <summary>Ступень игры: обучение живёт на ступени PreGame.</summary>
        Stage Stage { get; }

        /// <summary>Сенсорная сессия: обучение открывается только при запущенной (S80).</summary>
        PlayerSession? Session { get; }

        /// <summary>Хранилище профилей: чтение для проверки S80 и запись зачёта обучения.</summary>
        ProfileStoreState Profiles { get; set; }

        /// <summary>Пол сцены: канонизация силуэта человека (S81).</summary>
        double FloorYm { get; }

        /// <summary>Опции запуска: в регрессиях и на снимках наставник молчит (S6).</summary>
        Options Opts { get; }

        /// <summary>Настройка игры: удержание шага наведения (S80, T110ae2).</summary>
        TuningSettings Tuning { get; }

        /// <summary>Ближайший человек по жестовым целям: силуэт обучения (S81).</summary>
        ReconstructedPose? NearestPoseForGestures();
    }

    /// <summary>Что нужно фичам обучения от контроллера жестов (T111f7g, узкая поверхность
    /// по образцу GesturePressSink): сброс на шаге, маска способов на шаг и её возврат,
    /// источник последнего нажатия, видимость курсора, событие нажатия цели.</summary>
    internal interface ITutorialGestures
    {
        /// <summary>Нажата цель жестом: шаг «да» нового способа засчитывает фича обучения (S157).</summary>
        event Action<FrameworkElement>? Activated;

        /// <summary>Сброс контроллера: курсор и выбор начинаются заново на шаге обучения.</summary>
        void Reset();

        /// <summary>Маска включённых способов подтверждения (S156): фича сужает её на шаг
        /// обучения и возвращает прежнюю после шага.</summary>
        ConfirmMethods Methods { get; set; }

        /// <summary>Источник последнего нажатия цели: «nod», «side-arm», «foot» (T110ah2).</summary>
        string LastConfirmSource { get; }

        /// <summary>Виден ли жестовый курсор: шаг наведения требует его непрерывного показа.</summary>
        bool CursorVisible { get; }
    }

    /// <summary>Узкая поверхность фичи обучения для чужих фич (правило 9 шаблона выноса):
    /// пора ли обучение и его открытие. Реализует TutorialFeature; профили зовут
    /// ProfilesFeature (T111f5b3).</summary>
    internal interface ITutorialActions
    {
        /// <summary>Обучение ещё не пройдено и пора его показать (S80).</summary>
        bool TutorialDue();

        /// <summary>Открывает обучение (S80).</summary>
        void OpenTutorial();
    }

    /// <summary>Обучение жестам (specs/player/gesture-menu.md, S80-S82, T78; редакция 3, S137:
    /// шаг «Остановка танца»): фича области «tutorial» окна (T111f5b). Устройства (журнал, курсор,
    /// трекер позы) и вид фича получает напрямую; остальные члены окна — через ITutorialHost,
    /// чужие фичи — через узкие поверхности из конструктора: ISettingsActions, ISceneCheckActions
    /// и ленивую IProfilesActions — окно передаёт Func, потому что фича профилей зовёт обучение
    /// в ответ (правило 9, T111f5b3).</summary>
    internal sealed class TutorialFeature : ITutorialActions
    {
        private readonly ITutorialHost host;
        private readonly ITutorialView preGame; // поверхность показа; имя прежнее — тела методов не менялись
        private readonly SessionJournal? journal; // устройство: назначается в конструкторе окна до создания фичи
        private readonly ITutorialGestures gestures; // устройство: владелец курсора, ссылка постоянная
        private readonly StopPoseTracker tutorialStopTracker; // передан из окна: создаётся в его конструкторе с общими параметрами (T110ae2)
        private readonly Func<IProfilesActions> profilesFactory; // лениво: профили зовут обучение в ответ (T111f5b3)
        private readonly ISettingsActions settings;              // маска способов — владелец SettingsFeature
        private readonly ISceneCheckActions sceneCheck;          // открытие проверки — владелец SceneCheckFeature
        private readonly IPreGameFlow flow;                      // раковина событий до игры: шаги ведут событиями (T111f4f, часть b)
        private readonly TutorialUserFrameSource tutorialUserFrames; // кадр человека обучения (S81): вынесен, T111f8sl19
        private readonly TutorialStepTicker tutorialTicker;          // ход шага обучения по тикам: вынесен, T111f8sl19

        /// <summary>Фича профилей: resolving в момент вызова, не в конструкторе (T111f5b3).</summary>
        private IProfilesActions Profiles => profilesFactory();

        // члены окна вне области, которые перенесённые тела зовут по именам: чтение через поверхность,
        // имена сохранены — перенесённые тела не менялись
        private UiMode uiMode => host.UiMode;
        private Stage stage => host.Stage;
        private PlayerSession? session => host.Session;
        private ProfileStoreState profiles { get => host.Profiles; set => host.Profiles = value; }
        private double floorYm => host.FloorYm;
        private Options opts => host.Opts;
        private TuningSettings tuning => host.Tuning;
        private ConfirmMethods MethodsMask() => settings.MethodsMask();
        private ReconstructedPose? NearestPoseForGestures() => host.NearestPoseForGestures();
        private void SaveProfiles() => Profiles.SaveProfiles();
        private void OpenSceneCheckAfterLogin() => sceneCheck.OpenSceneCheckAfterLogin();

        // состояние области (перенесено из MainWindow.cs; tutorialStopTracker передан через конструктор;
        // часы шага — в TutorialStepTicker, T111f8sl19)
        internal bool tutorialOn;                               // обучение идёт (открыто потоком, а не снимком)
        internal TutorialStep tutorialStep = TutorialStep.Point;
        internal IReadOnlyList<TutorialStep> tutorialPlan = GestureLeader.TutorialPlan(ConfirmMethods.All); // план шагов по включателям (S157), строится в OpenTutorial
        internal bool tutorialFrozen;                           // часы наставника стоят (снимки состояний)
        private readonly TutorialSpeaker tutorialSpeaker = new TutorialSpeaker();
        internal CanonicalFrame? tutorialDemoFrame;            // кадр вместо сенсора на шаге остановки (регрессия подаёт его)

        /// <summary>Конструктор фичи только запоминает переданное (шаблон выноса, п. 2) и
        /// подписывается на нажатия целей: шаги «да» новых способов засчитывает фича (S157).
        /// Раковина событий до игры обязательна (T111f4f, часть b): переходы между шагами
        /// идут событиями, фича шаг сама не меняет.</summary>
        public TutorialFeature(ITutorialHost host, ITutorialView preGame, SessionJournal? journal,
            ITutorialGestures gestures, StopPoseTracker tutorialStopTracker,
            Func<IProfilesActions> profiles, ISettingsActions settings, ISceneCheckActions sceneCheck,
            IPreGameFlow flow)
        {
            this.host = host;
            this.preGame = preGame;
            this.journal = journal;
            this.gestures = gestures;
            this.tutorialStopTracker = tutorialStopTracker;
            this.profilesFactory = profiles;
            this.settings = settings;
            this.sceneCheck = sceneCheck;
            this.flow = flow ?? throw new ArgumentNullException(nameof(flow));
            gestures.Activated += OnTutorialMethodActivated;
            tutorialUserFrames = new TutorialUserFrameSource(host);
            tutorialTicker = new TutorialStepTicker(host, preGame, gestures, journal, tutorialStopTracker,
                tutorialSpeaker, flow, TutorialUserFrame, ShowTutorialStep, RestoreMethodsMask);
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3): методы
        // остаются internal, члены поверхности ведут к ним. ---
        bool ITutorialActions.TutorialDue() => TutorialDue();

        void ITutorialActions.OpenTutorial() => OpenTutorial();

        /// <summary>Обучение открывается после входа: у текущего профиля оно не пройдено и сенсорная сессия запущена (S80).</summary>
        internal bool TutorialDue()
        {
            return uiMode == UiMode.Game && stage == Stage.PreGame && session != null
                && profiles.Current is { TutorialDoneUtc: null };
        }


        /// <summary>Реальное время между тиками обучения, не больше 0.1 секунды (S80).</summary>
        internal double TutorialDt() => tutorialTicker.Dt();


        /// <summary>Обучение жестам с первого шага (S80, T78): кнопка шапки открывает его с любого экрана до трека.
        /// План шагов — из ядра по текущим включателям (S157, T157).</summary>
        internal void OpenTutorial()
        {
            if (uiMode != UiMode.Game || stage != Stage.PreGame)
            {
                return;
            }

            tutorialOn = true;
            tutorialPlan = GestureLeader.TutorialPlan(MethodsMask());
            StartTutorialStep(TutorialStep.Point);
        }


        internal void OpenTutorialFromHeader()
        {
            OpenTutorial();
        }


        /// <summary>Начало шага обучения (S80, S81): часы с нуля, жесты сброшены, показ наставника, пояснение голосом.
        /// На время шага маска способов сужается до показываемого (S157, T157), наведение руки — не способ и остаётся.</summary>
        internal void StartTutorialStep(TutorialStep step)
        {
            tutorialStep = step;
            tutorialTicker.ResetStep(); // часы шага с нуля: наставник, счёт наведения и остановки (S80, S81)
            tutorialStopTracker.Reset(); // счёт позы остановки начинается заново (S137, T109ze)
            gestures.Reset(); // на каждом шаге курсор и выбор начинаются заново (S80)
            var stepMask = StepMethodsMask(step); // работает только показываемый способ (S157, T157)
            gestures.Methods = stepMask;
            preGame.SetConfirmMethods(stepMask); // подсказка экрана обучения — по маске шага (T157b), тем же путём, каким окно передаёт включатели (T156)
            preGame.ShowTutorialPlan(tutorialPlan); // план вида — до показа экрана: точки строит его перестройка (S157, T157)
            preGame.Show(PreGameScreen.Tutorial);
            preGame.SetTutorialSpeaker(tutorialSpeaker.Enabled);
            ShowTutorialStep();
            if (opts.Regress == null && opts.ShotPath == null)
            {
                tutorialSpeaker.Speak(GestureLeader.Caption(step)); // в регрессиях и на снимках наставник молчит
            }
        }


        /// <summary>Маска на время шага (S157, T157): шаги наведения и остановки показ способа
        /// не сужают — наведение засчитывается любым включённым нажатием (удержание в том
        /// числе), остановка ведётся позой, маске не подвластной. Шаг показываемого способа
        /// оставляет включённым только его: нажатие другим способом не возникает.</summary>
        internal ConfirmMethods StepMethodsMask(TutorialStep step) => TutorialStepPlan.MaskForStep(MethodsMask(), step);


        /// <summary>Маска способов — обратно к настройкам (S157, T157): тем же методом, которым
        /// окно раздаёт включатели (T156). Зовётся после обучения и при любом обрыве.</summary>
        private void RestoreMethodsMask()
        {
            var mask = MethodsMask();
            gestures.Methods = mask;
            preGame.SetConfirmMethods(mask); // подсказка — обратно к настройкам (T157b)
        }


        /// <summary>Показ текущего шага: наставник в момент часов шага (на шаге остановки — в позе
        /// остановки, S137, T109ze), силуэт человека и сдвиг головы наставника (S81).</summary>
        private void ShowTutorialStep()
        {
            var shift = GestureLeader.HeadShift(tutorialStep, tutorialTicker.T);
            var leader = tutorialStep == TutorialStep.Stop
                ? StopPoseDemo.Pose() // наставник стоит в позе остановки (S137, T109ze)
                : GestureLeader.PoseAt(tutorialStep, tutorialTicker.T);
            preGame.ShowTutorial(tutorialStep, leader, TutorialUserFrame(), shift.XM, shift.YM, tutorialTicker.T);
        }


        /// <summary>Силуэт человека в сцене обучения (S81): кадр ближайшего человека сессии; нет человека или сессии: null.</summary>
        private CanonicalFrame? TutorialUserFrame() => tutorialUserFrames.Get(tutorialDemoFrame);


        /// <summary>Один шаг обучения: часы наставника, показ, зачёт шага наведения (S80, S81).
        /// Ход шага — TutorialStepTicker; выход из обучения вне его экрана снимает флаг (S80).</summary>
        internal void StepTutorial(double dt)
        {
            if (tutorialTicker.Step(dt, tutorialOn, tutorialFrozen, tutorialStep))
            {
                tutorialOn = false; // уход из обучения иначе, чем по шагам или «Пропустить»: обучение не отмечается (S80)
            }
        }


        /// <summary>Следующий включённый шаг плана после текущего (T111f4f, часть b): условие
        /// строки шага выбирает цель события шага; текущего нет в плане или после него
        /// включённых шагов нет — покачивание (Shake), как у безусловного варианта строки.</summary>
        internal TutorialStep NextPlannedTutorialStep() => TutorialStepPlan.NextAfter(tutorialPlan, tutorialStep);


        /// <summary>Шаг засчитан вводом (S80, S157): фича подаёт событие, шаг ведёт строка
        /// таблицы (T111f4f, часть b). Кивок считает окно (S82), нажатия учебной кнопки
        /// шагов «да» — фича (OnTutorialMethodActivated); наведение и поза остановки подают
        /// свои события сами (StepTutorial).</summary>
        internal void StepDone()
        {
            flow.Emit(CommandKind.TutorialStepDone, null);
        }


        /// <summary>Нажатия учебной кнопки (S157, T157): сверку источника нажатия с шагом
        /// ведёт TutorialActivationRule, зачёт — StepDone.</summary>
        private void OnTutorialMethodActivated(FrameworkElement element)
        {
            if (TutorialActivationRule.Counts(element, tutorialStep, tutorialOn, gestures.LastConfirmSource,
                preGame.TutorialPracticeButton))
            {
                StepDone();
            }
        }


        /// <summary>Обучение пройдено или пропущено (S80): профиль запоминает, хранилище пишется,
        /// открывается главное меню (S138), за ним быстрая проверка сцены (S114, T110d).</summary>
        internal void FinishTutorial()
        {
            if (!tutorialOn)
            {
                return;
            }

            tutorialOn = false;
            tutorialSpeaker.Stop();
            RestoreMethodsMask(); // после обучения маска способов — к настройкам (S157, T157)
            var current = profiles.Current;
            if (current != null && current.TutorialDoneUtc == null)
            {
                var done = current.WithTutorialDone(DateTime.UtcNow);
                profiles = new ProfileStoreState(
                    profiles.Profiles.Select(p => p.Id == done.Id ? done : p).ToList(), profiles.CurrentId);
                SaveProfiles();
                preGame.SetProfiles(profiles);
            }

            preGame.Show(PreGameScreen.Menu); // после обучения открывается главное меню (S140)
            OpenSceneCheckAfterLogin(); // быстрая проверка сцены доходит и до прошедших обучение (S114, T110d)
        }


        /// <summary>Кнопка звука обучения (S81): голос включается и выключается.</summary>
        internal void ToggleTutorialSpeaker()
        {
            tutorialSpeaker.Enabled = !tutorialSpeaker.Enabled;
            if (!tutorialSpeaker.Enabled)
            {
                tutorialSpeaker.Stop();
            }

            preGame.SetTutorialSpeaker(tutorialSpeaker.Enabled);
        }
    }
}

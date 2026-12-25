// Features/TutorialFeature.cs — обучение жестам как фича (T111f5b, specs/player/trial-architecture.md,
// раздел «Фичи», шаблон выноса фичи): состояние и методы области переехали из MainWindow.Tutorial.cs
// слово в слово (принцип 11). Окно и вид общаются с фичей через две узкие поверхности:
// ITutorialView — показ (реализует PreGameChrome), ITutorialHost — члены окна вне области.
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

namespace PlayerTrial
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

    /// <summary>Обучение жестам (specs/player/trial-gesture-menu.md, S80-S82, T78; редакция 3, S137:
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
        private readonly GestureController gestures; // устройство: владелец курсора, ссылка постоянная
        private readonly StopPoseTracker tutorialStopTracker; // передан из окна: создаётся в его конструкторе с общими параметрами (T110ae2)
        private readonly Func<IProfilesActions> profilesFactory; // лениво: профили зовут обучение в ответ (T111f5b3)
        private readonly ISettingsActions settings;              // маска способов — владелец SettingsFeature
        private readonly ISceneCheckActions sceneCheck;          // открытие проверки — владелец SceneCheckFeature
        private readonly IPreGameFlow flow;                      // раковина событий до игры: шаги ведут событиями (T111f4f, часть b)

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

        // состояние области (перенесено из MainWindow.cs; tutorialStopTracker передан через конструктор)
        internal bool tutorialOn;                               // обучение идёт (открыто потоком, а не снимком)
        internal TutorialStep tutorialStep = TutorialStep.Point;
        internal IReadOnlyList<TutorialStep> tutorialPlan = GestureLeader.TutorialPlan(ConfirmMethods.All); // план шагов по включателям (S157), строится в OpenTutorial
        private double tutorialT;                              // часы наставника внутри шага, секунды
        private double tutorialPointSec;                       // шаг наведения: курсор показан непрерывно столько
        internal bool tutorialFrozen;                           // часы наставника стоят (снимки состояний)
        private DateTime tutorialLastTickUtc = DateTime.MinValue;
        private readonly TutorialSpeaker tutorialSpeaker = new TutorialSpeaker();
        private double tutorialStopWallSec;                    // реальное время шага остановки, секунды
        internal CanonicalFrame? tutorialDemoFrame;            // кадр вместо сенсора на шаге остановки (регрессия подаёт его)

        /// <summary>Конструктор фичи только запоминает переданное (шаблон выноса, п. 2) и
        /// подписывается на нажатия целей: шаги «да» новых способов засчитывает фича (S157).
        /// Раковина событий до игры обязательна (T111f4f, часть b): переходы между шагами
        /// идут событиями, фича шаг сама не меняет.</summary>
        public TutorialFeature(ITutorialHost host, ITutorialView preGame, SessionJournal? journal,
            GestureController gestures, StopPoseTracker tutorialStopTracker,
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
        internal double TutorialDt()
        {
            var now = DateTime.UtcNow;
            var dt = tutorialLastTickUtc == DateTime.MinValue ? 0.0 : (now - tutorialLastTickUtc).TotalSeconds;
            tutorialLastTickUtc = now;
            return Math.Max(0.0, Math.Min(0.1, dt));
        }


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
            tutorialT = 0.0;
            tutorialPointSec = 0.0;
            tutorialStopTracker.Reset(); // счёт позы остановки начинается заново (S137, T109ze)
            tutorialStopWallSec = 0.0;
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
        internal ConfirmMethods StepMethodsMask(TutorialStep step)
        {
            var mask = MethodsMask(); // включатели из настройки (S156), как окно раздаёт их при старте
            if (step == TutorialStep.Point || step == TutorialStep.Stop)
            {
                return mask;
            }

            mask.Nod = step == TutorialStep.Nod;
            mask.Shake = step == TutorialStep.Shake;
            mask.SideArm = step == TutorialStep.SideArm;
            mask.Foot = step == TutorialStep.Foot;
            mask.CursorHold = step == TutorialStep.Hold;
            return mask;
        }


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
            var shift = GestureLeader.HeadShift(tutorialStep, tutorialT);
            var leader = tutorialStep == TutorialStep.Stop
                ? StopPoseDemo.Pose() // наставник стоит в позе остановки (S137, T109ze)
                : GestureLeader.PoseAt(tutorialStep, tutorialT);
            preGame.ShowTutorial(tutorialStep, leader, TutorialUserFrame(), shift.XM, shift.YM, tutorialT);
        }


        /// <summary>Силуэт человека в сцене обучения (S81): кадр ближайшего человека сессии; нет человека или сессии: null.</summary>
        private CanonicalFrame? TutorialUserFrame()
        {
            if (tutorialDemoFrame != null)
            {
                return tutorialDemoFrame; // регрессия шага остановки подаёт StopPoseDemo.Pose() (T109ze)
            }

            var pose = NearestPoseForGestures();
            if (pose == null)
            {
                return null;
            }

            try
            {
                return Canonicalizer.ToCanonical(pose, null, 0.85, floorYm);
            }
            catch (Exception)
            {
                return null;
            }
        }


        /// <summary>Один шаг обучения: часы наставника, показ, зачёт шага наведения (S80, S81).</summary>
        internal void StepTutorial(double dt)
        {
            if (!tutorialOn)
            {
                return;
            }

            // уход из обучения иначе, чем по шагам или «Пропустить»: обучение не отмечается (S80)
            if (uiMode != UiMode.Game || stage != Stage.PreGame || preGame.CurrentScreen != PreGameScreen.Tutorial)
            {
                tutorialOn = false;
                tutorialSpeaker.Stop();
                RestoreMethodsMask(); // обрыв, в том числе «назад»: маска — к настройкам (S157, T157)
                return;
            }

            if (tutorialFrozen)
            {
                return;
            }

            tutorialT += dt;
            ShowTutorialStep();
            if (tutorialStep == TutorialStep.Point)
            {
                // наведение засчитывается, когда курсор показан непрерывно время удержания
                // из настроек (S80, specs/player/trial-settings.md, T110ae2)
                tutorialPointSec = gestures.CursorVisible ? tutorialPointSec + dt : 0.0;
                if (tutorialPointSec >= tuning.HoldSec)
                {
                    flow.Emit(CommandKind.Elapsed, null); // выдержка наведения истекла: шаг ведёт строка таблицы (T111f4f, часть b)
                }
            }
            else if (tutorialStep == TutorialStep.Stop)
            {
                // «Остановка танца» (S137, T109ze): трекер позы с HoldSec из настройки
                // ведёт счёт по реальному времени на кадре игрока; сработал — шаг засчитан
                tutorialStopWallSec += dt;
                if (tutorialStopTracker.Update(tutorialStopWallSec, tutorialT, TutorialUserFrame())
                    == StopPoseState.Fired)
                {
                    journal?.Reason("обучение пройдено"); // последний шаг засчитан, завершение не от ввода (T110ad4)
                    flow.Emit(CommandKind.StopPoseFired, null); // поза остановки сработала: шаг ведёт строка таблицы (T111f4f, часть b)
                }
            }
        }


        /// <summary>Следующий включённый шаг плана после текущего (T111f4f, часть b): условие
        /// строки шага выбирает цель события шага; текущего нет в плане или после него
        /// включённых шагов нет — покачивание (Shake), как у безусловного варианта строки.</summary>
        internal TutorialStep NextPlannedTutorialStep()
        {
            var index = -1;
            for (var i = 0; i < tutorialPlan.Count; i++)
            {
                if (tutorialPlan[i] == tutorialStep)
                {
                    index = i;
                    break;
                }
            }

            return index < 0 || index + 1 >= tutorialPlan.Count
                ? TutorialStep.Shake
                : tutorialPlan[index + 1];
        }


        /// <summary>Шаг засчитан вводом (S80, S157): фича подаёт событие, шаг ведёт строка
        /// таблицы (T111f4f, часть b). Кивок считает окно (S82), нажатия учебной кнопки
        /// шагов «да» — фича (OnTutorialMethodActivated); наведение и поза остановки подают
        /// свои события сами (StepTutorial).</summary>
        internal void StepDone()
        {
            flow.Emit(CommandKind.TutorialStepDone, null);
        }


        /// <summary>Засчёт шагов «да» новых способов (S157, T157): рука наведена на учебную
        /// кнопку, показываемый способ нажал её. Шаг кивка считает окно (S82, OnGestureActivated),
        /// шаг наведения — счёт курсора (StepTutorial); шаги второй руки, ноги и удержания —
        /// фича: маска шага оставляет один способ, и нажать кнопку может только он. Источник
        /// нажатия сверяется с шагом: обработчик окна на том же событии уже перевёл шаг кивка —
        /// без сверки его нажатие засчиталось бы фичей второй раз (уже на новом шаге).</summary>
        private void OnTutorialMethodActivated(FrameworkElement element)
        {
            var source = tutorialStep switch
            {
                TutorialStep.SideArm => "side-arm",
                TutorialStep.Foot => "foot",
                TutorialStep.Hold => "hold",
                _ => string.Empty, // шаги кивка и наведения считает не фича (S82, StepTutorial)
            };

            if (!tutorialOn || source == string.Empty || gestures.LastConfirmSource != source)
            {
                return;
            }

            if (!ReferenceEquals(element, preGame.TutorialPracticeButton))
            {
                return;
            }

            StepDone();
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

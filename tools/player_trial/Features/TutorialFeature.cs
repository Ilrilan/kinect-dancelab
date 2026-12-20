// Features/TutorialFeature.cs — обучение жестам как фича (T111f5b, specs/player/trial-architecture.md,
// раздел «Фичи», шаблон выноса фичи): состояние и методы области переехали из MainWindow.Tutorial.cs
// слово в слово (принцип 11). Окно и вид общаются с фичей через две узкие поверхности:
// ITutorialView — показ (реализует PreGameChrome), ITutorialHost — члены окна вне области.
using System;
using System.Collections.Generic;
using System.Linq;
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

        /// <summary>Запись хранилища профилей после зачёта обучения (S80).</summary>
        void SaveProfiles();

        /// <summary>Быстрая проверка сцены после главного меню (S114, T110d).</summary>
        void OpenSceneCheckAfterLogin();
    }

    /// <summary>Обучение жестам (specs/player/trial-gesture-menu.md, S80-S82, T78; редакция 3, S137:
    /// шаг «Остановка танца»): фича области «tutorial» окна (T111f5b). Устройства (журнал, курсор,
    /// трекер позы) и вид фича получает напрямую; остальные члены окна — через ITutorialHost.</summary>
    internal sealed class TutorialFeature
    {
        private readonly ITutorialHost host;
        private readonly ITutorialView preGame; // поверхность показа; имя прежнее — тела методов не менялись
        private readonly SessionJournal? journal; // устройство: назначается в конструкторе окна до создания фичи
        private readonly GestureController gestures; // устройство: владелец курсора, ссылка постоянная
        private readonly StopPoseTracker tutorialStopTracker; // передан из окна: создаётся в его конструкторе с общими параметрами (T110ae2)

        // члены окна вне области, которые перенесённые тела зовут по именам: чтение через поверхность,
        // имена сохранены — перенесённые тела не менялись
        private UiMode uiMode => host.UiMode;
        private Stage stage => host.Stage;
        private PlayerSession? session => host.Session;
        private ProfileStoreState profiles { get => host.Profiles; set => host.Profiles = value; }
        private double floorYm => host.FloorYm;
        private Options opts => host.Opts;
        private TuningSettings tuning => host.Tuning;
        private ReconstructedPose? NearestPoseForGestures() => host.NearestPoseForGestures();
        private void SaveProfiles() => host.SaveProfiles();
        private void OpenSceneCheckAfterLogin() => host.OpenSceneCheckAfterLogin();

        // состояние области (перенесено из MainWindow.cs; tutorialStopTracker передан через конструктор)
        internal bool tutorialOn;                               // обучение идёт (открыто потоком, а не снимком)
        internal TutorialStep tutorialStep = TutorialStep.Point;
        private double tutorialT;                              // часы наставника внутри шага, секунды
        private double tutorialPointSec;                       // шаг наведения: курсор показан непрерывно столько
        internal bool tutorialFrozen;                           // часы наставника стоят (снимки состояний)
        private DateTime tutorialLastTickUtc = DateTime.MinValue;
        private readonly TutorialSpeaker tutorialSpeaker = new TutorialSpeaker();
        private double tutorialStopWallSec;                    // реальное время шага остановки, секунды
        internal CanonicalFrame? tutorialDemoFrame;            // кадр вместо сенсора на шаге остановки (регрессия подаёт его)

        /// <summary>Конструктор фичи только запоминает переданное (шаблон выноса, п. 2).</summary>
        public TutorialFeature(ITutorialHost host, ITutorialView preGame, SessionJournal? journal,
            GestureController gestures, StopPoseTracker tutorialStopTracker)
        {
            this.host = host;
            this.preGame = preGame;
            this.journal = journal;
            this.gestures = gestures;
            this.tutorialStopTracker = tutorialStopTracker;
        }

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


        /// <summary>Обучение жестам с первого шага (S80, T78): кнопка шапки открывает его с любого экрана до трека.</summary>
        internal void OpenTutorial()
        {
            if (uiMode != UiMode.Game || stage != Stage.PreGame)
            {
                return;
            }

            tutorialOn = true;
            StartTutorialStep(TutorialStep.Point);
        }


        internal void OpenTutorialFromHeader()
        {
            OpenTutorial();
        }


        /// <summary>Начало шага обучения (S80, S81): часы с нуля, жесты сброшены, показ наставника, пояснение голосом.</summary>
        private void StartTutorialStep(TutorialStep step)
        {
            tutorialStep = step;
            tutorialT = 0.0;
            tutorialPointSec = 0.0;
            tutorialStopTracker.Reset(); // счёт позы остановки начинается заново (S137, T109ze)
            tutorialStopWallSec = 0.0;
            gestures.Reset(); // на каждом шаге курсор и выбор начинаются заново (S80)
            preGame.Show(PreGameScreen.Tutorial);
            preGame.SetTutorialSpeaker(tutorialSpeaker.Enabled);
            ShowTutorialStep();
            if (opts.Regress == null && opts.ShotPath == null)
            {
                tutorialSpeaker.Speak(GestureLeader.Caption(step)); // в регрессиях и на снимках наставник молчит
            }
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
                    NextTutorialStep();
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
                    NextTutorialStep();
                }
            }
        }


        /// <summary>Шаг засчитан (S80): следующий; после четвёртого обучение закончено (редакция 3,
        /// S137-S138: шаги Point, Nod, Shake, Stop).</summary>
        internal void NextTutorialStep()
        {
            if (tutorialStep == TutorialStep.Stop)
            {
                journal?.Reason("обучение пройдено"); // последний шаг засчитан, завершение не от ввода (T110ad4)
                FinishTutorial();
                return;
            }

            // редакция 3 (S137, T109ze): четыре шага; покачивание на шаге «Отмена» открывает
            // шаг остановки танца. Прежний тернарник Point ? Nod : Shake возвращал шаг «Отмена»
            // на себя самого: четвёртый шаг был недостижим жестом, обучение не завершалось
            // (находка T109lk: покачивание засчитано, step остаётся Shake)
            StartTutorialStep(tutorialStep == TutorialStep.Point ? TutorialStep.Nod
                : tutorialStep == TutorialStep.Nod ? TutorialStep.Shake
                : TutorialStep.Stop);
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

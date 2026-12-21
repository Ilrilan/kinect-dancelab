// T111f5b: безоконная проверка фичи обучения (specs/player/trial-architecture.md, шаблон
// выноса фичи, п. 6): TutorialFeature с записывающими заглушками ITutorialView и ITutorialHost —
// после метода фичи заглушки содержат ожидаемые вызовы вида и окна с ожидаемыми аргументами,
// состояние фичи меняется как в прежнем коде окна. Окно не создаётся; без окна не проверяются
// ветки с медиа, устройствами и часами (перечислены в отчёте задачи): реальный тик TutorialDt
// сверх первого шага, TutorialUserFrame (кадр сенсора), счёт удержания в StepTutorial
// (тик, трекер позы, видимость курсора), ветка Speak (голос; в заглушке режим регрессии —
// наставник молчит, как в прогонах S6).

using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Capture;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Заглушка вида: записывает показы экранов, шагов обучения, состояний звука и профилей.</summary>
    internal sealed class TutorialViewStub : ITutorialView
    {
        internal readonly List<PreGameScreen> Shown = new List<PreGameScreen>();
        internal readonly List<(TutorialStep Step, CanonicalFrame Leader, CanonicalFrame? User)> Tutorials
            = new List<(TutorialStep, CanonicalFrame, CanonicalFrame?)>();
        internal readonly List<bool> SpeakerStates = new List<bool>();
        internal readonly List<ProfileStoreState> ProfilesShown = new List<ProfileStoreState>();

        /// <summary>Учебная кнопка для проверок нажатий шагов «да» (S157); по умолчанию — null.</summary>
        internal Button? PracticeButton;

        /// <summary>Планы, переданные видом фичи (S157, T157): последний — текущий план вида.</summary>
        internal List<IReadOnlyList<TutorialStep>> Plans = new List<IReadOnlyList<TutorialStep>>();

        /// <summary>Маски, переданные виду (SetConfirmMethods, правка первого контура T157b):
        /// подсказки экранов собираются по последней.</summary>
        internal List<ConfirmMethods> ConfirmMethodsCalls = new List<ConfirmMethods>();

        public PreGameScreen CurrentScreen { get; set; } = PreGameScreen.Tutorial;

        public Button? TutorialPracticeButton => PracticeButton;

        public void ShowTutorialPlan(IReadOnlyList<TutorialStep> plan)
        {
            Plans.Add(plan);
        }

        public void SetConfirmMethods(ConfirmMethods methods)
        {
            ConfirmMethodsCalls.Add(methods);
        }

        public void Show(PreGameScreen screen, string? remeasureProfileId = null)
        {
            Shown.Add(screen);
        }

        public void ShowTutorial(
            TutorialStep step, CanonicalFrame leader, CanonicalFrame? user, double headShiftXM, double headShiftYM, double tSec)
        {
            Tutorials.Add((step, leader, user));
        }

        public void SetTutorialSpeaker(bool on)
        {
            SpeakerStates.Add(on);
        }

        public void SetProfiles(ProfileStoreState state)
        {
            ProfilesShown.Add(state);
        }
    }

    /// <summary>Заглушка окна: члены ITutorialHost с записью вызовов процедур окна; чужие фичи —
    /// заглушки узких поверхностей (правило 9, T111f5b3).</summary>
    internal sealed class TutorialHostStub : ITutorialHost
    {
        internal readonly TutorialProfilesStub ProfilesActions = new TutorialProfilesStub();
        internal readonly TutorialSceneCheckStub SceneCheckActions = new TutorialSceneCheckStub();

        /// <summary>Заглушка настроек собирает маску из текущих включателей хоста (S156, T156).</summary>
        internal TutorialSettingsStub SettingsActions => new TutorialSettingsStub(Tuning);

        public UiMode UiMode { get; set; } = UiMode.Game;
        public Stage Stage { get; set; } = Stage.PreGame;
        public PlayerSession? Session { get; set; }
        public ProfileStoreState Profiles { get; set; } = ProfileStoreState.Empty;
        public double FloorYm { get; set; }
        public Options Opts { get; set; } = Options.Parse(new[] { "--regress", "pregame" }); // наставник молчит (S6)
        public TuningSettings Tuning { get; set; } = TuningSettings.Default;

        public ReconstructedPose? NearestPoseForGestures()
        {
            return null;
        }
    }

    /// <summary>Заглушка фичи профилей: считает записи хранилища после зачёта обучения (S80).</summary>
    internal sealed class TutorialProfilesStub : IProfilesActions
    {
        internal int SaveProfilesCalls;

        public void SaveProfiles() => SaveProfilesCalls++;

        public void OpenProfiles()
        {
        }

        public void ApplyProfiles(bool openLibrary)
        {
        }
    }

    /// <summary>Заглушка фичи настроек: маска способов из включателей, как у окна (S156, T156).</summary>
    internal sealed class TutorialSettingsStub : ISettingsActions
    {
        private readonly TuningSettings tuning;

        public TutorialSettingsStub(TuningSettings tuning) => this.tuning = tuning;

        public ConfirmMethods MethodsMask()
        {
            return new ConfirmMethods
            {
                Nod = tuning.Nod,
                Shake = tuning.Shake,
                SideArm = tuning.SideArm,
                Foot = tuning.Foot,
                CursorHold = tuning.CursorHold
            };
        }
    }

    /// <summary>Заглушка фичи быстрой проверки: считает открытия проверки после обучения (S114, T110d).</summary>
    internal sealed class TutorialSceneCheckStub : ISceneCheckActions
    {
        internal int SceneCheckCalls;

        public bool SceneCheckActive { get; set; }

        public double SceneCheckDoneUntil { get; set; }

        public void SaveScene()
        {
        }

        public void OpenSceneCheckAfterLogin() => SceneCheckCalls++;

        public void CalibrateSceneFromRitual(SceneInfo? frameScene)
        {
        }
    }

    /// <summary>Фича обучения без окна: шаги области и завершение (T111f5b); план по включателям,
    /// маска шага и засчёт шагов «да» новых способов — S157, T157.</summary>
    public class TutorialFeatureTests
    {
        /// <summary>Размер окна тестов: как в раскладке (окно по умолчанию 1320 на 780).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Тик жестов окна: 1/30 секунды.</summary>
        private const double Step = 1.0 / 30.0;

        /// <summary>Время удержания из настроек игры для тестов (TuningSettings.DefaultHoldSec).</summary>
        private const double HoldSec = 2.5;

        /// <summary>Кадров удержания до нажатия: 2,5 с по 1/30 (как в GestureHoldTests).</summary>
        private const int HoldFrames = 80;

        private static TutorialFeature MakeFeature(TutorialHostStub host, TutorialViewStub view)
        {
            return MakeFeature(host, view, new GestureController());
        }

        private static TutorialFeature MakeFeature(TutorialHostStub host, TutorialViewStub view, GestureController controller)
        {
            controller.HoldSec = HoldSec;
            return new TutorialFeature(host, view, null, controller, new StopPoseTracker(new StopPoseParams()),
                () => host.ProfilesActions, host.SettingsActions, host.SceneCheckActions); // правило 9, T111f5b3
        }

        /// <summary>Включатели настройки (полный конструктор TuningSettings, S156).</summary>
        private static TuningSettings Tuning(bool nod, bool shake, bool sideArm, bool foot, bool cursorHold)
        {
            return new TuningSettings(HoldSec, nod, shake, sideArm, foot, cursorHold, voice: true);
        }

        private static TutorialHostStub HostWithOpenProfile()
        {
            var host = new TutorialHostStub();
            var profile = UserProfile.Create("Тест", "#112233", new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc));
            host.Profiles = new ProfileStoreState(new[] { profile }, profile.Id);
            return host;
        }

        /// <summary>S80: обучение открывается с первого шага — состояние фичи, показ экрана и шага наставника, состояние звука.</summary>
        [Fact]
        public void OpenTutorial_AtPreGameGame_OpensAtPointAndShows()
        {
            var host = HostWithOpenProfile();
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);

            feature.OpenTutorial();

            Assert.True(feature.tutorialOn);
            Assert.Equal(TutorialStep.Point, feature.tutorialStep);
            Assert.Equal(new[] { PreGameScreen.Tutorial }, view.Shown);
            Assert.Single(view.Tutorials);
            Assert.Equal(TutorialStep.Point, view.Tutorials[0].Step);
            Assert.NotNull(view.Tutorials[0].Leader); // наставник шага наведения показан (S80)
            Assert.Equal(new[] { true }, view.SpeakerStates); // состояние звука передано виду
        }

        /// <summary>Вне UiMode.Game или ступени PreGame обучение не открывается и ничего не показывает.</summary>
        [Fact]
        public void OpenTutorial_OutsideGameOrPregame_DoesNothing()
        {
            var host = new TutorialHostStub { UiMode = UiMode.Debug };
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);

            feature.OpenTutorial();

            Assert.False(feature.tutorialOn);
            Assert.Empty(view.Shown);
            Assert.Empty(view.Tutorials);
            Assert.Empty(view.SpeakerStates);
        }

        /// <summary>Шаг засчитан (S80): Point → Nod; вид снова показал шаг обучения.</summary>
        [Fact]
        public void NextTutorialStep_FromPoint_AdvancesToNodAndShows()
        {
            var host = HostWithOpenProfile();
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);
            feature.OpenTutorial();

            feature.NextTutorialStep();

            Assert.Equal(TutorialStep.Nod, feature.tutorialStep);
            Assert.Equal(new[] { PreGameScreen.Tutorial, PreGameScreen.Tutorial }, view.Shown);
            Assert.Equal(2, view.Tutorials.Count);
            Assert.Equal(TutorialStep.Nod, view.Tutorials[1].Step);
        }

        /// <summary>Последний шаг засчитан (редакция 3, S137-S138, T110ad4): обучение завершается
        /// без ввода — профиль получает TutorialDoneUtc, хранилище пишется, вид показывает главное
        /// меню (S140), за ним окно открывает быструю проверку сцены (S114, T110d).</summary>
        [Fact]
        public void NextTutorialStep_FromStop_FinishesAndMarksProfile()
        {
            var host = HostWithOpenProfile();
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);
            feature.OpenTutorial();
            feature.tutorialStep = TutorialStep.Stop;

            feature.NextTutorialStep();

            Assert.False(feature.tutorialOn);
            var updated = host.Profiles.Current;
            Assert.NotNull(updated);
            Assert.NotNull(updated!.TutorialDoneUtc); // зачёт обучения записан в профиль (S80, T75)
            Assert.Equal(1, host.ProfilesActions.SaveProfilesCalls);
            Assert.Single(view.ProfilesShown); // вид получил обновлённое хранилище
            Assert.Same(host.Profiles, view.ProfilesShown[0]);
            Assert.Equal(new[] { PreGameScreen.Tutorial, PreGameScreen.Menu }, view.Shown);
            Assert.Equal(1, host.SceneCheckActions.SceneCheckCalls);
        }

        /// <summary>Обучение уже завершено: повторное завершение ничего не делает (S80).</summary>
        [Fact]
        public void FinishTutorial_WhenAlreadyFinished_DoesNothing()
        {
            var host = HostWithOpenProfile();
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);
            feature.OpenTutorial();
            var shownAfterOpen = view.Shown.Count;
            var profilesWrites = host.Profiles != ProfileStoreState.Empty ? host.Profiles.Profiles.Count : 0;
            feature.tutorialOn = false;

            feature.FinishTutorial();

            Assert.Equal(shownAfterOpen, view.Shown.Count);
            Assert.Empty(view.ProfilesShown);
            Assert.Equal(0, host.ProfilesActions.SaveProfilesCalls);
            Assert.Equal(0, host.SceneCheckActions.SceneCheckCalls);
            Assert.Equal(profilesWrites, host.Profiles.Profiles.Count);
        }

        /// <summary>Уход из обучения иначе, чем по шагам или «Пропустить» (S80): вид ушёл с экрана
        /// обучения — обучение снято, наставник замолчал, шагов больше не показано.</summary>
        [Fact]
        public void StepTutorial_WhenViewLeftTutorialScreen_ClosesWithoutShows()
        {
            var host = HostWithOpenProfile();
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);
            feature.OpenTutorial();
            view.CurrentScreen = PreGameScreen.Menu;
            var tutorialsAfterOpen = view.Tutorials.Count;

            feature.StepTutorial(0.1);

            Assert.False(feature.tutorialOn);
            Assert.Equal(tutorialsAfterOpen, view.Tutorials.Count);
            Assert.Equal(new[] { PreGameScreen.Tutorial }, view.Shown); // новых показов экрана нет
        }

        /// <summary>Кнопка звука обучения (S81): переключение передаёт виду новое состояние.</summary>
        [Fact]
        public void ToggleTutorialSpeaker_FlipsAndNotifiesView()
        {
            var host = HostWithOpenProfile();
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);
            feature.OpenTutorial(); // старт шага передаёт виду включённый звук

            feature.ToggleTutorialSpeaker();
            feature.ToggleTutorialSpeaker();

            Assert.Equal(new[] { true, false, true }, view.SpeakerStates);
        }

        /// <summary>TutorialDue (S80): без сенсорной сессии обучение не назначено.</summary>
        [Fact]
        public void TutorialDue_WithoutSession_IsFalse()
        {
            var host = HostWithOpenProfile(); // Session null — сессии нет
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);

            Assert.False(feature.TutorialDue());
        }

        /// <summary>TutorialDue (S80): вне UiMode.Game обучение не назначено.</summary>
        [Fact]
        public void TutorialDue_OutsideGameMode_IsFalse()
        {
            var host = new TutorialHostStub { UiMode = UiMode.Debug };
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);

            Assert.False(feature.TutorialDue());
        }

        /// <summary>TutorialDue (S80): на ступени Play обучение не назначено.</summary>
        [Fact]
        public void TutorialDue_AtPlayStage_IsFalse()
        {
            var host = new TutorialHostStub { Stage = Stage.Play };
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);

            Assert.False(feature.TutorialDue());
        }

        /// <summary>Первый тик часов обучения — ноль (часы ещё не тикали); второй — не больше 0,1 с.</summary>
        [Fact]
        public void TutorialDt_FirstTickIsZero_SecondWithinLimit()
        {
            var host = HostWithOpenProfile();
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);

            Assert.Equal(0.0, feature.TutorialDt());
            Assert.InRange(feature.TutorialDt(), 0.0, 0.1);
        }

        /// <summary>S157: план шагов — из ядра по включателям настройки; все включены — семь шагов
        /// в порядке контракта, шаги идут по плану без пропусков.</summary>
        [Fact]
        public void OpenTutorial_AllMethodsOn_PlanInContractOrder()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: true, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);

            feature.OpenTutorial();

            Assert.Equal(
                new[]
                {
                    TutorialStep.Point,
                    TutorialStep.Nod,
                    TutorialStep.SideArm,
                    TutorialStep.Foot,
                    TutorialStep.Hold,
                    TutorialStep.Shake,
                    TutorialStep.Stop,
                },
                feature.tutorialPlan);
            Assert.Equal(TutorialStep.Point, feature.tutorialStep);
            Assert.Single(view.Plans); // план передан виду при открытии (S157, T157)
            Assert.Equal(feature.tutorialPlan, view.Plans[0]);

            feature.NextTutorialStep();
            Assert.Equal(TutorialStep.Nod, feature.tutorialStep);
            feature.NextTutorialStep();
            Assert.Equal(TutorialStep.SideArm, feature.tutorialStep);
            feature.NextTutorialStep();
            Assert.Equal(TutorialStep.Foot, feature.tutorialStep);
            feature.NextTutorialStep();
            Assert.Equal(TutorialStep.Hold, feature.tutorialStep);
            feature.NextTutorialStep();
            Assert.Equal(TutorialStep.Shake, feature.tutorialStep);
        }

        /// <summary>S157: кивок и нога выключены — их шагов в плане нет; порядок остальных сохранён.</summary>
        [Fact]
        public void OpenTutorial_NodAndFootOff_PlanSkipsThem()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: false, shake: true, sideArm: true, foot: false, cursorHold: true);
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);

            feature.OpenTutorial();

            Assert.Equal(
                new[]
                {
                    TutorialStep.Point,
                    TutorialStep.SideArm,
                    TutorialStep.Hold,
                    TutorialStep.Shake,
                    TutorialStep.Stop,
                },
                feature.tutorialPlan);
        }

        /// <summary>S157: выключено всё, что могло бы дать шаг, кроме наведения, — обучение из
        /// Point и Stop: после шага наведения обучение завершается.</summary>
        [Fact]
        public void OpenTutorial_AllOff_PlanIsPointAndStop_AndFinishesAfterPoint()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: false, shake: false, sideArm: false, foot: false, cursorHold: false);
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);

            feature.OpenTutorial();
            Assert.Equal(new[] { TutorialStep.Point, TutorialStep.Stop }, feature.tutorialPlan);

            feature.NextTutorialStep();

            Assert.Equal(TutorialStep.Stop, feature.tutorialStep); // из шагов остался только шаг остановки танца
            Assert.True(feature.tutorialOn);

            feature.NextTutorialStep();

            Assert.False(feature.tutorialOn); // последний шаг плана засчитан — обучение завершено
            Assert.NotNull(host.Profiles.Current!.TutorialDoneUtc);
        }

        /// <summary>S157, T157: на время шага маска способов контроллеру сужается до
        /// показываемого (наведение остаётся); шаг наведения не сужает; при выходе из
        /// обучения («назад» — вид ушёл с экрана) маска возвращается к настройкам тем же
        /// методом окна, которым раздаются включатели (T156).</summary>
        [Fact]
        public void StepMethods_NarrowsPerStep_RestoresSettingsOnExit()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: false, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var controller = new GestureController();
            var feature = MakeFeature(host, view, controller);

            feature.OpenTutorial();

            // шаг наведения: маска — из настроек, любое включённое нажатие (удержание в том числе)
            AssertMask(controller.Methods, host.SettingsActions.MethodsMask(), "шаг наведения");

            feature.NextTutorialStep(); // шаг кивка

            // шаг кивка: только кивок, хотя покачивание и удержание включены в настройках
            Assert.True(controller.Methods.Nod, "шаг кивка: кивок включён");
            Assert.False(controller.Methods.Shake, "шаг кивка: покачивание выключено");
            Assert.False(controller.Methods.SideArm, "шаг кивка: вторая рука выключена");
            Assert.False(controller.Methods.Foot, "шаг кивка: нога выключена");
            Assert.False(controller.Methods.CursorHold, "шаг кивка: удержание выключено");

            view.CurrentScreen = PreGameScreen.Menu; // «назад»: вид покинул экран обучения
            feature.StepTutorial(0.1);

            Assert.False(feature.tutorialOn);
            AssertMask(controller.Methods, host.SettingsActions.MethodsMask(), "после выхода");
        }

        /// <summary>Правка первого контура T157b: подсказка экрана обучения собирается по маске
        /// шага — фича передаёт виду маску шага тем же путём, каким окно передаёт включатели
        /// (SetConfirmMethods, T156): шаг наведения — маска настроек, шаг кивка — только кивок,
        /// шаг второй руки — только вторая рука; при обрыве обучения виду возвращается маска
        /// настроек.</summary>
        [Fact]
        public void StepHint_FeaturePassesStepMaskToView_RestoresSettingsOnAbort()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: true, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);
            var settingsMask = host.SettingsActions.MethodsMask();

            feature.OpenTutorial(); // шаг наведения: маска не сужена, подсказка как раньше
            feature.NextTutorialStep(); // шаг кивка
            feature.NextTutorialStep(); // шаг второй руки

            Assert.Equal(3, view.ConfirmMethodsCalls.Count);
            AssertMask(view.ConfirmMethodsCalls[0], settingsMask, "шаг наведения: вид");
            AssertMask(view.ConfirmMethodsCalls[1], new ConfirmMethods { Nod = true }, "шаг кивка: вид");
            AssertMask(view.ConfirmMethodsCalls[2], new ConfirmMethods { SideArm = true }, "шаг второй руки: вид");

            view.CurrentScreen = PreGameScreen.Menu; // «назад»: вид покинул экран обучения
            feature.StepTutorial(0.1);

            Assert.Equal(4, view.ConfirmMethodsCalls.Count);
            AssertMask(view.ConfirmMethodsCalls[3], settingsMask, "после обрыва: вид");
        }

        /// <summary>Правка первого контура T157b: завершение обучения возвращает виду маску
        /// настроек (SetConfirmMethods) — подсказки после обучения собраны по включателям.</summary>
        [Fact]
        public void FinishTutorial_ViewGetsSettingsMaskBack()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: true, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);
            feature.OpenTutorial();
            feature.tutorialStep = TutorialStep.Stop;

            feature.NextTutorialStep(); // последний шаг плана — обучение завершено

            Assert.False(feature.tutorialOn);
            Assert.Equal(2, view.ConfirmMethodsCalls.Count);
            AssertMask(view.ConfirmMethodsCalls[1], host.SettingsActions.MethodsMask(), "после обучения: вид");
        }

        /// <summary>S157, T157: на шаге кивка удержание кнопку не нажимает — реальный контроллер
        /// с кнопкой-целью, время удержания из настроек тактами по 1/30 с (окно не создаётся,
        /// StaRunner). Маска шага кивка оставляет один кивок, накопление не идёт.</summary>
        [Fact]
        public void NodStep_HoldDoesNotPressButton()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: true, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var controller = new GestureController();
            var feature = MakeFeature(host, view, controller);
            feature.OpenTutorial();
            feature.NextTutorialStep(); // шаг кивка
            Assert.Equal(TutorialStep.Nod, feature.tutorialStep);

            StaRunner.Run(() =>
            {
                var (targets, button, clicks) = BuildTarget();
                view.PracticeButton = button;

                var aim = AimPose(targets[0]);
                StepFrames(controller, aim, targets, 10); // курсор на кнопке
                Assert.True(controller.HasTarget, "наведению нужна цель");

                StepFrames(controller, aim, targets, HoldFrames); // дольше времени удержания

                Assert.Empty(clicks); // на шаге кивка удержание кнопку не нажимает
                Assert.Equal(0.0, controller.HoldElapsedSec); // накопление не велось
                Assert.Equal(TutorialStep.Nod, feature.tutorialStep); // шаг не засчитан
            });
        }

        /// <summary>S157, T157: на шаге удержания кивок кнопку не нажимает (маска шага оставляет
        /// только удержание), а само удержание на кнопке шаг засчитывает — после нажатия
        /// открыт следующий шаг плана, покачивание.</summary>
        [Fact]
        public void HoldStep_NodDoesNotPress_HoldDoes()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: true, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var controller = new GestureController();
            var feature = MakeFeature(host, view, controller);
            feature.OpenTutorial();
            feature.NextTutorialStep(); // Nod
            feature.NextTutorialStep(); // SideArm
            feature.NextTutorialStep(); // Foot
            feature.NextTutorialStep(); // Hold
            Assert.Equal(TutorialStep.Hold, feature.tutorialStep);

            StaRunner.Run(() =>
            {
                var (targets, button, clicks) = BuildTarget();
                view.PracticeButton = button;

                var aim = AimPose(targets[0]);
                StepFrames(controller, aim, targets, 10); // курсор на кнопке
                StepFrames(controller, AimingWithNod(targets[0]), targets, 3); // кивок, не отпуская наведения

                Assert.Empty(clicks); // на шаге удержания кивок кнопку не нажимает
                Assert.Equal(TutorialStep.Hold, feature.tutorialStep);

                StepFrames(controller, aim, targets, HoldFrames + 40); // удержание из настроек; после кивка сглаженному курсору нужно время вернуться в ореол

                Assert.Single(clicks); // удержание нажало кнопку — шаг засчитан
                Assert.Equal("hold", controller.LastConfirmSource);
                Assert.Equal(TutorialStep.Shake, feature.tutorialStep); // следующий шаг плана
            });
        }

        /// <summary>S157, T157: шаг второй руки засчитывается, когда рука наведена на учебную
        /// кнопку и вторая рука нажимает её — как шаг кивка.</summary>
        [Fact]
        public void SideArmStep_SideArmPressOnButton_CountsStep()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: true, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var controller = new GestureController();
            var feature = MakeFeature(host, view, controller);
            feature.OpenTutorial();
            feature.NextTutorialStep(); // шаг кивка
            feature.NextTutorialStep(); // шаг второй руки
            Assert.Equal(TutorialStep.SideArm, feature.tutorialStep);

            StaRunner.Run(() =>
            {
                var (targets, button, clicks) = BuildTarget();
                view.PracticeButton = button;

                var aim = AimPose(targets[0]);
                StepFrames(controller, aim, targets, 10); // курсор на кнопке
                StepFrames(controller, GestureDemo.WithSideArm(aim, 90.0), targets, 20); // вторая рука в стороне

                Assert.Single(clicks); // вторая рука нажала учебную кнопку
                Assert.Equal("side-arm", controller.LastConfirmSource);
                Assert.Equal(TutorialStep.Foot, feature.tutorialStep); // следующий шаг плана
            });
        }

        /// <summary>Сверка всех включателей маски контроллера с ожидаемой (S157, T157).</summary>
        private static void AssertMask(ConfirmMethods actual, ConfirmMethods expected, string at)
        {
            Assert.True(actual.Nod == expected.Nod, at + ": кивок");
            Assert.True(actual.Shake == expected.Shake, at + ": покачивание");
            Assert.True(actual.SideArm == expected.SideArm, at + ": вторая рука");
            Assert.True(actual.Foot == expected.Foot, at + ": нога");
            Assert.True(actual.CursorHold == expected.CursorHold, at + ": удержание");
        }

        /// <summary>Цель с кнопкой 220 на 64 в левом верхнем квадранте и счётчиком Click (как в GestureSideArmFootInputTests).</summary>
        private static (GestureTarget[] Targets, Button Button, List<int> Clicks) BuildTarget()
        {
            var rootGrid = new Grid { Width = RootWidth, Height = RootHeight };
            var button = new Button { Width = 220, Height = 64, Content = "Цель" };
            rootGrid.Children.Add(button);
            rootGrid.Measure(new Size(RootWidth, RootHeight));
            rootGrid.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            rootGrid.UpdateLayout();
            var bounds = button.TransformToAncestor(rootGrid).TransformBounds(new Rect(button.RenderSize));
            var clicks = new List<int>();
            button.Click += (_, _) => clicks.Add(1);
            return (new GestureTarget[] { new(button, bounds) }, button, clicks);
        }

        /// <summary>Поза указывания в центр цели (по лучу руки на плоскость демо-сцены, S115).</summary>
        private static ReconstructedPose AimPose(GestureTarget target)
        {
            var bounds = target.Bounds;
            return GestureDemo.PointAt(bounds.Left + (bounds.Width / 2.0), bounds.Top + (bounds.Height / 2.0), RootWidth, RootHeight);
        }

        /// <summary>Поза наведения с головой, опущенной на dyM: кивок, не отпуская наведения (T76).</summary>
        private static ReconstructedPose AimingWithNod(GestureTarget target)
        {
            var aim = AimPose(target);
            var joints = new List<ReconstructedJoint>(aim.Joints.Count);
            foreach (var joint in aim.Joints)
            {
                joints.Add(joint.Name == "Head"
                    ? new ReconstructedJoint(joint.Name, joint.X, joint.Y - 0.10, joint.Z, joint.Origin, joint.Confidence)
                    : joint);
            }

            return new ReconstructedPose(0, joints);
        }

        private static void StepFrames(GestureController controller, ReconstructedPose pose, GestureTarget[] targets, int frames)
        {
            for (var i = 0; i < frames; i++)
            {
                controller.Step(Step, pose, targets, RootWidth, RootHeight, GestureDemo.Scene);
            }
        }
    }
}

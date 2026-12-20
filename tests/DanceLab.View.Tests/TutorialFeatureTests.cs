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

        public PreGameScreen CurrentScreen { get; set; } = PreGameScreen.Tutorial;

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

    /// <summary>Заглушка окна: члены ITutorialHost с записью вызовов процедур окна.</summary>
    internal sealed class TutorialHostStub : ITutorialHost
    {
        internal int SaveProfilesCalls;
        internal int SceneCheckCalls;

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

        public void SaveProfiles()
        {
            SaveProfilesCalls++;
        }

        public void OpenSceneCheckAfterLogin()
        {
            SceneCheckCalls++;
        }
    }

    /// <summary>Фича обучения без окна: шаги области и завершение (T111f5b).</summary>
    public class TutorialFeatureTests
    {
        private static TutorialFeature MakeFeature(TutorialHostStub host, TutorialViewStub view)
        {
            return new TutorialFeature(host, view, null, new GestureController(), new StopPoseTracker(new StopPoseParams()));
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
            Assert.Equal(1, host.SaveProfilesCalls);
            Assert.Single(view.ProfilesShown); // вид получил обновлённое хранилище
            Assert.Same(host.Profiles, view.ProfilesShown[0]);
            Assert.Equal(new[] { PreGameScreen.Tutorial, PreGameScreen.Menu }, view.Shown);
            Assert.Equal(1, host.SceneCheckCalls);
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
            Assert.Equal(0, host.SaveProfilesCalls);
            Assert.Equal(0, host.SceneCheckCalls);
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
    }
}

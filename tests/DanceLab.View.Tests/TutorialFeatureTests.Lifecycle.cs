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

    /// <summary>Фича обучения без окна: шаги области и завершение (T111f5b); план по включателям,
    /// маска шага и засчёт шагов «да» новых способов — S157, T157.</summary>
    public partial class TutorialFeatureTests
    {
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

        /// <summary>Шаг наведения засчитан таймером (S80): фича подаёт Elapsed и сама шаг
        /// не меняет; действие строки таблицы ведёт на следующий включённый шаг — кивок,
        /// вид снова показал шаг обучения.</summary>
        [Fact]
        public void StepEvent_AtPoint_AdvancesToNodAndShows()
        {
            var host = HostWithOpenProfile();
            var view = new TutorialViewStub();
            var controller = new GestureController();
            var feature = MakeFeature(host, view, controller, out var flow);
            feature.OpenTutorial();
            CursorAlwaysVisible(controller); // наведение на кнопке: счётчик точки копит время (S80)

            TickUntilEmit(feature, flow); // выдержка из настроек истекла

            Assert.Equal(new[] { (CommandKind.Elapsed, (string?)null) }, flow.Events);
            Assert.Equal(TutorialStep.Point, feature.tutorialStep); // фича шаг не меняет

            feature.StartTutorialStep(feature.NextPlannedTutorialStep()); // действие строки таблицы

            Assert.Equal(TutorialStep.Nod, feature.tutorialStep);
            Assert.Equal(new[] { PreGameScreen.Tutorial, PreGameScreen.Tutorial }, view.Shown);
            Assert.Equal(TutorialStep.Nod, view.Tutorials[view.Tutorials.Count - 1].Step); // вид снова показал шаг обучения
        }

        /// <summary>Последний шаг засчитан позой остановки (редакция 3, S137-S138, T110ad4):
        /// фича подаёт StopPoseFired и сама шаг не меняет; действие строки — Tutorial.Finish:
        /// профиль получает TutorialDoneUtc, хранилище пишется, вид показывает главное
        /// меню (S140), за ним окно открывает быструю проверку сцены (S114, T110d).</summary>
        [Fact]
        public void StepEvent_AtStop_FinishesAndMarksProfile()
        {
            var host = HostWithOpenProfile();
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view, out var flow);
            feature.OpenTutorial();
            feature.tutorialStep = TutorialStep.Stop;
            feature.tutorialDemoFrame = StopPoseDemo.Pose(); // кадр вместо сенсора (T109ze)

            TickUntilEmit(feature, flow); // трекер позы досчитал HoldSec из настройки

            Assert.Equal(new[] { (CommandKind.StopPoseFired, (string?)null) }, flow.Events);
            Assert.Equal(TutorialStep.Stop, feature.tutorialStep); // фича шаг не меняет

            feature.FinishTutorial(); // действие строки шага Stop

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

    }
}

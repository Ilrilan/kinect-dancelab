// T111f4f (часть a), шаг 2b: тесты окна — обучение идёт строками состояния шага
// (specs/player/trial-pregame-states.md, «Обучение»): читатель шага зарегистрирован
// и даёт имя шага фичи; на каждом из семи шагов PreGameStepRowsCoverage.Check
// проходит (вид для проверки: Cancel только на шаге Shake); условия TutorialDue,
// SceneCheckNoScreen и SceneCheckWanted дают истину и ложь по данным: обучение
// назначено или нет, у сцены есть экран или нет; действие Tutorial.Step с целью Stop
// переводит фичу на шаг Stop. Окно без Show, по образцу FlowSceneSetupStepsTests:
// SetUiMode и ShowPreGame частными методами, поля и фича — отражением.

using System;
using System.Collections.Generic;
using System.Reflection;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Строки шагов обучения в окне (T111f4f, часть a). Коллекция без
    /// параллельности: создание MainWindow держит статические кисти окна, как в
    /// MainWindowFlowWiringTests.</summary>
    [Collection("MainWindowSerial")]
    public class FlowTutorialStepsTests
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private static readonly string[] Steps =
            { "Point", "Nod", "SideArm", "Foot", "Hold", "Shake", "Stop" };

        /// <summary>Окно в тестовом хосте, в игровом оформлении и на ступени PreGame,
        /// без Show; вид — поле preGame отражением.</summary>
        private static MainWindow WindowInGame(out PreGameChrome preGame)
        {
            var window = new MainWindow(new Options());
            typeof(MainWindow).GetMethod("SetUiMode", Private)!.Invoke(window, new object[] { UiMode.Game });
            typeof(MainWindow).GetMethod("ShowPreGame", Private)!.Invoke(window, new object[] { true });
            preGame = (PreGameChrome)typeof(MainWindow).GetField("preGame", Private)!.GetValue(window)!;
            return window;
        }

        /// <summary>Шаг обучения выставляется полю фичи отражением (без побочных
        /// эффектов StartTutorialStep), шаг рисует вид.</summary>
        private static void SetupAt(MainWindow window, PreGameChrome preGame, string step)
        {
            var value = (TutorialStep)Enum.Parse(typeof(TutorialStep), step);
            var tutorial = typeof(MainWindow).GetProperty("tutorial", Private)!.GetValue(window)!;
            typeof(TutorialFeature).GetField("tutorialStep", Private)!.SetValue(tutorial, value);
            preGame.Show(PreGameScreen.Tutorial);
            preGame.ShowTutorial(value, GestureLeader.PoseAt(value, 0.0), null, 0.0, 0.0, 0.0);
        }

        /// <summary>Текущий шаг фичи обучения.</summary>
        private static TutorialStep FeatureStep(MainWindow window)
        {
            var tutorial = typeof(MainWindow).GetProperty("tutorial", Private)!.GetValue(window)!;
            return (TutorialStep)typeof(TutorialFeature).GetField("tutorialStep", Private)!.GetValue(tutorial)!;
        }

        /// <summary>Сенсорная сессия в окне отражением, источник — заглушка.</summary>
        private static void SessionInto(MainWindow window)
        {
            typeof(MainWindow).GetField("session", Private)!.SetValue(
                window, new PlayerSession("kinect", new FakeSource(), () => null, () => "test"));
        }

        /// <summary>Профиль в окне: done — обучение пройдено, иначе не пройдено.</summary>
        private static void ProfileInto(MainWindow window, bool done)
        {
            var profile = UserProfile.Create(
                "Аня", "#FFC24A", new DateTime(2026, 12, 15, 10, 40, 0, DateTimeKind.Utc));
            if (done)
            {
                profile = profile.WithTutorialDone(new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc));
            }

            window.profiles = new ProfileStoreState(new List<UserProfile> { profile }, profile.Id);
        }

        /// <summary>Сцена окна: hasScreen — с экраном, иначе без.</summary>
        private static void SceneInto(MainWindow window, bool hasScreen)
        {
            var scene = new SceneSettings(SceneSettings.DefaultDiagonalIn, null,
                new FloorInfo(1.2, 0.0, 0.0), 0.0, new Vec3(0.0, 0.95, 0.0), double.NaN, null, null);
            if (hasScreen)
            {
                scene = scene.WithScreen(
                    new ScreenPlane(new Vec3(0.0, 1.1, -2.0), 180.0, 0.0, 1.8, 1.0),
                    new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc));
            }

            window.SceneForChecks = scene;
        }

        /// <summary>Заглушка источника позы, как в SceneCheckFeatureTests.</summary>
        private sealed class FakeSource : IPoseSource
        {
            public string TrackerId => "kinect-sdk-2";
            public SensorInfo Sensor { get; } = new SensorInfo("fake", null, null, null);
            public bool IsAvailable => true;
#pragma warning disable CS0067
            public event Action<SkeletonFrame>? FrameReceived;
#pragma warning restore CS0067
            public void Start()
            {
            }

            public void Stop()
            {
            }

            public void Dispose()
            {
            }
        }

        /// <summary>(1) Читатель шага зарегистрирован и даёт имя шага фичи.</summary>
        [Fact]
        public void StepReader_Registered_ReturnsTutorialStepName()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                SetupAt(window, preGame, "Point");
                Assert.Equal("Point", window.stepReaders.Read(PreGameScreen.Tutorial));
                SetupAt(window, preGame, "Shake");
                Assert.Equal("Shake", window.stepReaders.Read(PreGameScreen.Tutorial));
            });
        }

        /// <summary>(2) На каждом из семи шагов общая проверка шага проходит; Cancel
        /// в виде проверки — только на шаге Shake.</summary>
        [Fact]
        public void Coverage_Check_PassesOnEveryStep()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                foreach (var step in Steps)
                {
                    SetupAt(window, preGame, step);
                    if (step == "Shake")
                    {
                        PreGameStepRowsCoverage.Check(window, PreGameScreen.Tutorial, step, CommandKind.Cancel);
                    }
                    else
                    {
                        PreGameStepRowsCoverage.Check(window, PreGameScreen.Tutorial, step);
                    }
                }
            });
        }

        /// <summary>(3) Три условия по данным: обучение не пройдено — TutorialDue
        /// истина, пройдено — ложь; без экрана сцены NoScreen истина и Wanted ложь,
        /// с экраном наоборот.</summary>
        [Fact]
        public void Guards_TrueAndFalse_ByData()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                var guards = (FlowGuards)typeof(MainWindow).GetField("guards", Private)!.GetValue(window)!;
                Assert.True(guards.IsRegistered(PreGameGuards.TutorialDue));
                Assert.True(guards.IsRegistered(PreGameGuards.SceneCheckNoScreen));
                Assert.True(guards.IsRegistered(PreGameGuards.SceneCheckWanted));
                SessionInto(window);
                var from = PreGameSteps.State(PreGameScreen.Tutorial, "Point");
                var due = new FlowStep(from,
                    new FlowCommand(CommandKind.Press, Targets.TutorialSkip, FlowSource.Gesture),
                    PreGameSteps.State(PreGameScreen.Tutorial, "Point"),
                    Targets.TutorialFinish, PreGameGuards.TutorialDue);
                ProfileInto(window, done: false);
                Assert.True(guards.Pass(due), "обучение не пройдено: назначено");
                ProfileInto(window, done: true);
                Assert.False(guards.Pass(due), "обучение пройдено: не назначено");

                preGame.Show(PreGameScreen.Menu);
                var noScreen = new FlowStep(from,
                    new FlowCommand(CommandKind.Press, Targets.TutorialSkip, FlowSource.Gesture),
                    PreGameSteps.State(PreGameScreen.SceneCheck, "NoScreen"),
                    Targets.TutorialFinish, PreGameGuards.SceneCheckNoScreen);
                var wanted = new FlowStep(from,
                    new FlowCommand(CommandKind.Press, Targets.TutorialSkip, FlowSource.Gesture),
                    PreGameSteps.State(PreGameScreen.SceneCheck, "Point1"),
                    Targets.TutorialFinish, PreGameGuards.SceneCheckWanted);
                SceneInto(window, hasScreen: false);
                Assert.True(guards.Pass(noScreen), "сцена без экрана: предложить настройку");
                Assert.False(guards.Pass(wanted), "сцена без экрана: быстрая проверка не нужна");
                SceneInto(window, hasScreen: true);
                Assert.False(guards.Pass(noScreen), "сцена с экраном: настройка не нужна");
                Assert.True(guards.Pass(wanted), "сцена с экраном: быстрая проверка нужна");
            });
        }

        /// <summary>(4) Действие Tutorial.Step: Cancel на шаге Shake переводит фичу
        /// на шаг Stop.</summary>
        [Fact]
        public void StepAction_OnShakeCancel_PutsFeatureAtStop()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                SetupAt(window, preGame, "Shake");
                window.coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));
                Assert.Equal(TutorialStep.Stop, FeatureStep(window));
                Assert.Equal("Stop", window.stepReaders.Read(PreGameScreen.Tutorial));
            });
        }
    }
}

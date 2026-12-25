// T111f4f (часть a), шаг 2b: тесты окна — обучение идёт строками состояния шага
// (specs/player/trial-pregame-states.md, «Обучение»): читатель шага зарегистрирован
// и даёт имя шага фичи; на каждом из семи шагов PreGameStepRowsCoverage.Check
// проходит (вид для проверки: Cancel только на шаге Shake); условия сцены
// SceneCheckNoScreen и SceneCheckWanted дают истину и ложь по данным, у «Пропустить»
// нет варианта с TutorialDue (поправка T111f4f); действие Tutorial.Step с целью Stop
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
            MuteSpeaker(window); // наставник молчит (S6): речевой поток не держит testhost
            return window;
        }

        /// <summary>Голос обучения выключен: Speak с выключенным звуком синтезатор
        /// не создаёт, testhost выгружается без речевого потока (T111f4f, часть b).</summary>
        private static void MuteSpeaker(MainWindow window)
        {
            var tutorial = typeof(MainWindow).GetProperty("tutorial", Private)!.GetValue(window)!;
            var speaker = typeof(TutorialFeature).GetField("tutorialSpeaker", Private)!.GetValue(tutorial)!;
            speaker.GetType().GetProperty("Enabled")!.SetValue(speaker, false);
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

        /// <summary>(3) Два условия сцены по данным и поправка контракта (T111f4f):
        /// у «Пропустить» нет варианта с TutorialDue, варианты идут только по сцене и
        /// меню, в Tutorial.Point не ведут; условия сцены читают данные, экран меню не
        /// требуют: без экрана сцены NoScreen истина и Wanted ложь, с экраном наоборот.</summary>
        [Fact]
        public void Guards_TrueAndFalse_ByData()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                var guards = (FlowGuards)typeof(MainWindow).GetField("guards", Private)!.GetValue(window)!;
                Assert.True(guards.IsRegistered(PreGameGuards.SceneCheckNoScreen));
                Assert.True(guards.IsRegistered(PreGameGuards.SceneCheckWanted));
                SessionInto(window);

                // поправка T111f4f: у клеток «Пропустить» варианты только по сцене и меню,
                // варианта TutorialDue -> Tutorial.Point нет
                var skip = new FlowKey(CommandKind.Press, Targets.TutorialSkip);
                foreach (var step in Steps)
                {
                    foreach (var edge in PlayerFlow.Table[PreGameSteps.State(PreGameScreen.Tutorial, step)][skip])
                    {
                        Assert.True(
                            edge.Guard == null || edge.Guard == PreGameGuards.SceneCheckNoScreen
                            || edge.Guard == PreGameGuards.SceneCheckWanted,
                            step + ": " + edge.Guard);
                    }
                }

                var from = PreGameSteps.State(PreGameScreen.Tutorial, "Point");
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

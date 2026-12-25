// T111f4d (часть a): тесты окна — настройка сцена идёт строками состояния шага
// (specs/player/trial-pregame-states.md, «Настройка сцены»): читатель шага зарегистрирован
// и даёт имя стадии; на каждом из семи шагов PreGameStepRowsCoverage.Check проходит
// (Respond: Confirm на Diagonal, Ready, Retry, AccuracyLow, Done; Cancel на AccuracyLow);
// условие AccuracyLowNodAllowed истинно для голоса и после задержки, ложно для жеста
// в первые полторы секунды шага; каждое действие строки оставляет окно на шаге-цели.
// Окно без Show, по образцу MainWindowFlowWiringTests.cs: SetUiMode и ShowPreGame
// частными методами, поля и вид — отражением.

using System;
using System.Reflection;
using DanceLab.Core.Flow;
using DanceLab.Core.Scene;
using PlayerTrial;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsProfilesData;

namespace DanceLab.View.Tests
{
    /// <summary>Строки шагов настройки сцены в окне (T111f4d, часть a). Коллекция без
    /// параллельности: создание MainWindow держит статические кисти окна, как в
    /// MainWindowFlowWiringTests.</summary>
    [Collection("MainWindowSerial")]
    public class FlowSceneSetupStepsTests
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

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

        /// <summary>Шаг настройки выставляется окном и видом вместе, как ставит фича:
        /// поля stage, active и часы шага, виду — SetSceneSetupStep.</summary>
        private static void SetupAt(MainWindow window, PreGameChrome preGame, string step, string? stageField = null)
        {
            DemoProfilesInto(preGame);
            preGame.Show(PreGameScreen.SceneSetup);
            preGame.SetSceneSetupStep((PreGameChrome.SceneSetupStep)Enum.Parse(typeof(PreGameChrome.SceneSetupStep), step));
            typeof(MainWindow).GetField(stageField ?? "sceneSetupStage", Private)!
                .SetValue(window, Enum.Parse(TypeOfStage(window), stageField == null ? step : stageField));
            typeof(MainWindow).GetField("sceneSetupActive", Private)!.SetValue(window, true);
        }

        private static Type TypeOfStage(MainWindow window)
        {
            return typeof(MainWindow).GetField("sceneSetupStage", Private)!.FieldType;
        }

        private static string StageOf(MainWindow window)
        {
            return typeof(MainWindow).GetField("sceneSetupStage", Private)!.GetValue(window)!.ToString()!;
        }

        /// <summary>Шаг AccuracyLow открыт полторы секунды назад (для условия кивка).</summary>
        private static void AccuracyLowJustOpened(MainWindow window)
        {
            typeof(MainWindow).GetField("sceneSetupClock", Private)!.SetValue(window, 0.0);
            typeof(MainWindow).GetField("sceneSetupAccuracyLowOpenedAt", Private)!.SetValue(window, 0.0);
        }

        /// <summary>Задержка кивка на шаге AccuracyLow истекла: часы шага идут дальше.</summary>
        private static void AccuracyLowDelayPassed(MainWindow window)
        {
            AccuracyLowJustOpened(window);
            typeof(MainWindow).GetField("sceneSetupClock", Private)!.SetValue(window, 2.0);
        }

        /// <summary>(1) Читатель шага зарегистрирован в SubscribeSceneSetupFlow и даёт
        /// имя стадии окна.</summary>
        [Fact]
        public void StepReader_Registered_ReturnsStageName()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                SetupAt(window, preGame, "Diagonal");
                Assert.Equal("Diagonal", window.stepReaders.Read(PreGameScreen.SceneSetup));
                SetupAt(window, preGame, "AccuracyLow");
                Assert.Equal("AccuracyLow", window.stepReaders.Read(PreGameScreen.SceneSetup));
            });
        }

        /// <summary>(2) На каждом из семи шагов общая проверка шага проходит.</summary>
        [Fact]
        public void Coverage_Check_PassesOnEveryStep()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                SetupAt(window, preGame, "Diagonal");
                PreGameStepRowsCoverage.Check(window, PreGameScreen.SceneSetup, "Diagonal", CommandKind.Confirm);
                SetupAt(window, preGame, "Ready");
                PreGameStepRowsCoverage.Check(window, PreGameScreen.SceneSetup, "Ready", CommandKind.Confirm);
                SetupAt(window, preGame, "Place");
                PreGameStepRowsCoverage.Check(window, PreGameScreen.SceneSetup, "Place");
                SetupAt(window, preGame, "Points");
                PreGameStepRowsCoverage.Check(window, PreGameScreen.SceneSetup, "Points");
                SetupAt(window, preGame, "Retry");
                PreGameStepRowsCoverage.Check(window, PreGameScreen.SceneSetup, "Retry", CommandKind.Confirm);
                SetupAt(window, preGame, "AccuracyLow");
                PreGameStepRowsCoverage.Check(window, PreGameScreen.SceneSetup, "AccuracyLow", CommandKind.Confirm, CommandKind.Cancel);
                SetupAt(window, preGame, "Done");
                PreGameStepRowsCoverage.Check(window, PreGameScreen.SceneSetup, "Done", CommandKind.Confirm);
            });
        }

        /// <summary>(3) Условие AccuracyLowNodAllowed: голос и источник не жест — истина;
        /// жест в первые полторы секунды шага — ложь, после задержки — истина.</summary>
        [Fact]
        public void NodAllowedGuard_VoiceAndAfterDelay_True_GestureWithinDelay_False()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                var guards = (FlowGuards)typeof(MainWindow).GetField("guards", Private)!.GetValue(window)!;
                Assert.True(guards.IsRegistered(PreGameGuards.AccuracyLowNodAllowed));
                SetupAt(window, preGame, "AccuracyLow");
                AccuracyLowJustOpened(window);
                var step = new FlowStep(
                    PreGameSteps.State(PreGameScreen.SceneSetup, "AccuracyLow"),
                    new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture),
                    PreGameSteps.State(PreGameScreen.SceneSetup, "Ready"),
                    Targets.SceneSetupRestart,
                    PreGameGuards.AccuracyLowNodAllowed);

                Assert.False(guards.Pass(step), "жест в первые полторы секунды шага не разрешён");
                typeof(MainWindow).GetField("sceneSetupClock", Private)!.SetValue(window, 1.5);
                Assert.True(guards.Pass(step), "после задержки кивок разрешён");

                var voice = new FlowStep(
                    step.From,
                    new FlowCommand(CommandKind.Confirm, null, FlowSource.Voice),
                    step.To, step.Action, step.Guard);
                AccuracyLowJustOpened(window);
                Assert.True(guards.Pass(voice), "голосовое «да» задержки не имеет");
            });
        }

        /// <summary>(4) Каждое действие строки оставляет окно на шаге-цели: команды идут
        /// через координатор, линза читает экран и шаг у окна.</summary>
        [Fact]
        public void RowActions_LeaveWindowAtTargetStep()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                var coordinator = window.coordinator;

                SetupAt(window, preGame, "Diagonal");
                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));
                Assert.Equal("Ready", StageOf(window));
                SetupAt(window, preGame, "Diagonal");
                coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.SceneSetupNext, FlowSource.Pointer));
                Assert.Equal("Ready", StageOf(window));
                SetupAt(window, preGame, "Diagonal");
                coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.SceneSetupDiagonalStep("50"), FlowSource.Pointer));
                Assert.Equal("Diagonal", StageOf(window));

                SetupAt(window, preGame, "Ready");
                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));
                Assert.Equal("Points", StageOf(window));
                SetupAt(window, preGame, "Ready");
                coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.SceneSetupReady, FlowSource.Pointer));
                Assert.Equal("Points", StageOf(window));

                SetupAt(window, preGame, "Retry");
                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));
                Assert.Equal("Points", StageOf(window));
                SetupAt(window, preGame, "Retry");
                coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.SceneSetupRetry, FlowSource.Pointer));
                Assert.Equal("Points", StageOf(window));

                SetupAt(window, preGame, "AccuracyLow");
                AccuracyLowDelayPassed(window);
                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));
                Assert.Equal("Ready", StageOf(window));
                SetupAt(window, preGame, "AccuracyLow");
                coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.SceneSetupRestart, FlowSource.Pointer));
                Assert.Equal("Ready", StageOf(window));
                SetupAt(window, preGame, "AccuracyLow");
                SolvedScreenInto(window);
                coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));
                Assert.Equal("Done", StageOf(window));
                SetupAt(window, preGame, "AccuracyLow");
                SolvedScreenInto(window);
                coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.SceneSetupKeep, FlowSource.Pointer));
                Assert.Equal("Done", StageOf(window));

                SetupAt(window, preGame, "Done");
                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));
                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);
                SetupAt(window, preGame, "Done");
                coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.SceneSetupFinish, FlowSource.Pointer));
                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);
            });
        }

        /// <summary>Решённый экран шага AccuracyLow: без него «Сохранить как есть» ничего
        /// не делает (S113). Путь записи сцены в тестовом хосте пуст — файл не пишется.</summary>
        private static void SolvedScreenInto(MainWindow window)
        {
            typeof(MainWindow).GetField("sceneSetupSolved", Private)!.SetValue(
                window, new ScreenPlane(new Vec3(0.0, 1.1, -2.0), 180.0, 0.0, 1.8, 1.0));
            typeof(MainWindow).GetField("sceneSetupLastMeanM", Private)!.SetValue(window, 0.03);
        }
    }
}

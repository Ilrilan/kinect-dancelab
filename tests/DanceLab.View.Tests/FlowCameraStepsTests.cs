// T111f4c: проверка окна — шаги экрана Camera в таблице переходов (specs/player/
// trial-pregame-states.md, «Настройки, ряд ракурса»): читатель шага зарегистрирован и даёт
// Main и Second; на обоих шагах проверка «на шаге есть строки для видимых команд» проходит
// (PreGameStepRowsCoverage, виды Cancel и Back); действие Camera.RowBack оставляет окно на
// шаге-цели для обеих целей; Camera.SecondRow открывает ряд второго ракурса. Окно без Show,
// по образцу MainWindowFlowWiringTests: SetUiMode и ShowPreGame частными методами, вид и
// координатор полями; экран кормится тем же путём, каким его кормит каталог состояний
// (GestureTargetsTree, «Ракурс»).

using System;
using System.Reflection;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsCatalogData;

namespace DanceLab.View.Tests
{
    /// <summary>Шаги экрана Camera (T111f4c). Коллекция без параллельности: создание
    /// MainWindow держит статические незамороженные кисти окна (thread affinity),
    /// как в MainWindowFlowWiringTests.</summary>
    [Collection("MainWindowSerial")]
    public class FlowCameraStepsTests
    {
        /// <summary>Окно в тестовом хосте, в игровом оформлении и на ступени PreGame, без Show;
        /// вид — поле preGame отражением, координатор и автомат — поля окна.</summary>
        private static MainWindow CreateWindowInGame(out PreGameChrome preGame, out FlowCoordinator coordinator)
        {
            var window = new MainWindow(new Options());
            typeof(MainWindow).GetMethod("SetUiMode", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(window, new object[] { UiMode.Game });
            typeof(MainWindow).GetMethod("ShowPreGame", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(window, new object[] { true });
            preGame = (PreGameChrome)typeof(MainWindow).GetField(
                "preGame", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!;
            coordinator = window.coordinator;
            return window;
        }

        /// <summary>«Ракурс» с девятью положениями, как в каталоге состояний (GestureTargetsTree).</summary>
        private static void ShowCamera(PreGameChrome preGame)
        {
            CameraScreenInto(preGame, AllNinePositions());
        }

        /// <summary>(1) Читатель шага зарегистрирован: основной ряд даёт Main, ряд второго
        /// ракурса — Second.</summary>
        [Fact]
        public void StepReader_GivesMainAndSecond()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out _);
                ShowCamera(preGame);
                Assert.Equal("Main", window.stepReaders.Read(PreGameScreen.Camera));

                preGame.SetViewsState(2, "c03");
                preGame.OpenSecondRow();
                Assert.Equal("Second", window.stepReaders.Read(PreGameScreen.Camera));
            });
        }

        /// <summary>(2) На обоих шагах проверка «на шаге есть строки для видимых команд»
        /// проходит; виды для проверки — Cancel и Back.</summary>
        [Fact]
        public void Coverage_Check_Passes_OnBothSteps()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out _);
                ShowCamera(preGame);
                PreGameStepRowsCoverage.Check(
                    window, PreGameScreen.Camera, "Main", CommandKind.Cancel, CommandKind.Back);

                preGame.SetViewsState(2, "c03");
                preGame.OpenSecondRow();
                PreGameStepRowsCoverage.Check(
                    window, PreGameScreen.Camera, "Second", CommandKind.Cancel, CommandKind.Back);
            });
        }

        /// <summary>(3) Действие Camera.RowBack оставляет окно на шаге-цели: Cancel на
        /// Camera.Main ведёт на карточку записи, Cancel на Camera.Second закрывает ряд
        /// второго ракурса на том же экране.</summary>
        [Fact]
        public void RowBack_Action_LeavesWindowOnTargetStep()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator);
                ShowCamera(preGame);

                coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

                Assert.Equal(PreGameScreen.Record, preGame.CurrentScreen);
                Assert.Equal(FlowState.PreGame(PreGameScreen.Record), window.machine.State);

                ShowCamera(preGame);
                preGame.SetViewsState(2, "c03");
                preGame.OpenSecondRow();

                coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

                Assert.Equal(PreGameScreen.Camera, preGame.CurrentScreen);
                Assert.Equal("Main", window.stepReaders.Read(PreGameScreen.Camera));
                Assert.Equal(PreGameSteps.State(PreGameScreen.Camera, "Main"), window.machine.State);
            });
        }

        /// <summary>(4) Camera.SecondRow с «Ракурсов эталона» открывает ряд второго ракурса:
        /// окно на «Ракурсе», шаг Second.</summary>
        [Fact]
        public void SecondRow_Command_OpensSecondRow()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator);
                CameraScreenInto(preGame, AllNinePositions());
                preGame.SetViewsState(2, "c03");
                preGame.Show(PreGameScreen.Views);

                coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.CameraSecondRow, FlowSource.Pointer));

                Assert.Equal(PreGameScreen.Camera, preGame.CurrentScreen);
                Assert.True(preGame.SecondRowOpen, "ряд второго ракурса открыт");
                Assert.Equal("Second", window.stepReaders.Read(PreGameScreen.Camera));
                Assert.Equal(PreGameSteps.State(PreGameScreen.Camera, "Second"), window.machine.State);
            });
        }
    }
}

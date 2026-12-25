// T111f4c: окно без Show (по образцу MainWindowFlowWiringTests, строки 88-135): читатель
// шага Settings зарегистрирован семейством Misc и даёт Hold и Methods по странице; на
// обоих шагах общая проверка строки шага PreGameStepRowsCoverage.Check проходит
// (виды для проверки: Cancel); действия Settings.MethodsPage и Settings.HoldPage
// оставляют окно на шаге-цели строки. Поверхность проверок окна ещё не собрана
// (T111f5a), поэтому поле preGame тест достаёт отражением.

using System.Reflection;
using DanceLab.Core.Flow;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Шаги экрана настроек в окне (T111f4c). Коллекция без параллельности:
    /// создание MainWindow держит статические кисти окна (thread affinity), как в
    /// MainWindowFlowWiringTests.</summary>
    [Collection("MainWindowSerial")]
    public class FlowSettingsStepsTests
    {
        /// <summary>Окно в тестовом хосте, в игровом оформлении и на ступени PreGame, без Show;
        /// вид — поле preGame отражением.</summary>
        private static MainWindow WindowInGame(out PreGameChrome preGame)
        {
            var window = new MainWindow(new Options());
            typeof(MainWindow).GetMethod("SetUiMode", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(window, new object[] { UiMode.Game });
            typeof(MainWindow).GetMethod("ShowPreGame", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(window, new object[] { true });
            preGame = (PreGameChrome)typeof(MainWindow).GetField(
                "preGame", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!;
            return window;
        }

        /// <summary>(1) Читатель шага зарегистрирован: страница удержания (SettingsPage 1)
        /// даёт Hold, страница способов (SettingsPage 2) даёт Methods.</summary>
        [Fact]
        public void SettingsStepReader_GivesHoldAndMethodsByPage()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                preGame.Show(PreGameScreen.Settings);
                Assert.Equal("Hold", window.stepReaders.Read(PreGameScreen.Settings));

                preGame.ShowMethodsPage(); // как ведёт действие Settings.MethodsPage
                Assert.Equal("Methods", window.stepReaders.Read(PreGameScreen.Settings));
            });
        }

        /// <summary>(2) На обоих шагах общая проверка строки шага проходит: у каждой цели
        /// Press видимого дерева есть строка на состоянии (экран, шаг); вид для проверки —
        /// Cancel (строка экрана ShowMenu действует на обоих шагах).</summary>
        [Fact]
        public void BothSteps_PassRowsCoverage()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                preGame.SetTuning(new TuningSettings(2.5)); // кормление каталога состояний
                preGame.Show(PreGameScreen.Settings);

                PreGameStepRowsCoverage.Check(window, PreGameScreen.Settings, "Hold", CommandKind.Cancel);

                preGame.ShowMethodsPage(); // как ведёт действие Settings.MethodsPage
                PreGameStepRowsCoverage.Check(window, PreGameScreen.Settings, "Methods", CommandKind.Cancel);
            });
        }

        /// <summary>(3) Действия страниц оставляют окно на шаге-цели строки: Press
        /// Settings.MethodsPage с шага Hold переводит вид на страницу способов, линза
        /// читает Methods; Press Settings.HoldPage с шага Methods возвращает Hold.</summary>
        [Fact]
        public void PageActions_LeaveWindowOnTargetStep()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                preGame.Show(PreGameScreen.Settings); // страница удержания: шаг Hold

                window.coordinator.Handle(new FlowCommand(
                    CommandKind.Press, Targets.SettingsMethodsPage, FlowSource.Pointer));
                Assert.Equal(2, preGame.SettingsPage);
                Assert.Equal("Methods", window.stepReaders.Read(PreGameScreen.Settings));

                window.coordinator.Handle(new FlowCommand(
                    CommandKind.Press, Targets.SettingsHoldPage, FlowSource.Pointer));
                Assert.Equal(1, preGame.SettingsPage);
                Assert.Equal("Hold", window.stepReaders.Read(PreGameScreen.Settings));
            });
        }
    }
}

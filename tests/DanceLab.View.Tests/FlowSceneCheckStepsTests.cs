// T111f4 (часть e): тесты окна — быстрая проверка идёт строками состояния шага
// (specs/player/trial-pregame-states.md, «Быстрая проверка (экран SceneCheck)»):
// читатель шага зарегистрирован и даёт NoScreen без экрана сцены и Point1 после запуска
// проверки; условие SceneCheckPassed зарегистрировано; общая проверка шага
// PreGameStepRowsCoverage.Check проходит на NoScreen и Point1 (виды Back; цели жеста
// берутся из корня). Окно без Show, по образцу FlowSceneSetupStepsTests.cs.

using System.Reflection;
using DanceLab.Core.Flow;
using DanceLab.Core.Scene;
using PlayerTrial;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsProfilesData;

namespace DanceLab.View.Tests
{
    /// <summary>Строки шагов быстрой проверки в окне (T111f4, часть e). Коллекция без
    /// параллельности: создание MainWindow держит статические кисти окна.</summary>
    [Collection("MainWindowSerial")]
    public class FlowSceneCheckStepsTests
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

        /// <summary>(1) Читатель шага зарегистрирован: сцены нет — NoScreen; после запуска
        /// проверки — Point1.</summary>
        [Fact]
        public void StepReader_Registered_NoScreenThenPoint1()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                DemoProfilesInto(preGame);
                typeof(MainWindow).GetField("scene", Private)!.SetValue(window, SceneSettings.Empty);
                Assert.Equal("NoScreen", window.stepReaders.Read(PreGameScreen.SceneCheck));

                window.StartSceneCheck(); // проверка запущена: первая точка
                Assert.Equal("Point1", window.stepReaders.Read(PreGameScreen.SceneCheck));
            });
        }

        /// <summary>(2) Условие SceneCheckPassed зарегистрировано в реестре условий окна.</summary>
        [Fact]
        public void SceneCheckPassedGuard_Registered()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                var guards = (FlowGuards)typeof(MainWindow).GetField("guards", Private)!.GetValue(window)!;
                Assert.True(guards.IsRegistered(PreGameGuards.SceneCheckPassed));
            });
        }

        /// <summary>(3) Общая проверка шага проходит на NoScreen (Confirm, Cancel, Back)
        /// и Point1 (событие точки, Back).</summary>
        [Fact]
        public void Coverage_Check_PassesOnNoScreenAndPoint1()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                DemoProfilesInto(preGame);
                typeof(MainWindow).GetField("scene", Private)!.SetValue(window, SceneSettings.Empty);
                PreGameStepRowsCoverage.Check(window, PreGameScreen.SceneCheck, "NoScreen",
                    CommandKind.Confirm, CommandKind.Cancel, CommandKind.Back);

                window.StartSceneCheck();
                PreGameStepRowsCoverage.Check(window, PreGameScreen.SceneCheck, "Point1",
                    CommandKind.SceneCheckPoint, CommandKind.Back);
            });
        }
    }
}

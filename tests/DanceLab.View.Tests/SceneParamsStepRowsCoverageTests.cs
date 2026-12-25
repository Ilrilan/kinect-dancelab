// T111f4c: проверка окна — шаги экрана SceneParams в таблице переходов
// (specs/player/trial-pregame-states.md, «Параметры сцены»): читатель шага окна даёт
// NoScene (сцены нет), Diagonal (сцена есть), Height (открыта полоса высоты) по данным
// вида; условие входа SceneParamsNoScene зарегистрировано в реестре условий окна
// (полоса высоты условия не имеет, его читает шаг); на всех трёх шагах проверка «на шаге
// есть строки для видимых команд» проходит (PreGameStepRowsCoverage, виды Cancel и Back).
// Окно без Show, по образцу FlowCameraStepsTests: SetUiMode и ShowPreGame частными
// методами, вид полем preGame напрямую.

using System.Reflection;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsCatalogData;
using static DanceLab.View.Tests.LayoutFitsProfilesData;

namespace DanceLab.View.Tests
{
    /// <summary>Шаги экрана SceneParams (T111f4c). Коллекция без параллельности:
    /// создание MainWindow держит статические кисти окна (thread affinity),
    /// как в MainWindowFlowWiringTests.</summary>
    [Collection("MainWindowSerial")]
    public class SceneParamsStepRowsCoverageTests
    {
        /// <summary>Окно в тестовом хосте, в игровом оформлении и на ступени PreGame,
        /// без Show; вид — поле preGame напрямую.</summary>
        private static MainWindow WindowInGame(out PreGameChrome preGame)
        {
            var window = new MainWindow(new Options());
            typeof(MainWindow).GetMethod("SetUiMode", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(window, new object[] { UiMode.Game });
            typeof(MainWindow).GetMethod("ShowPreGame", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(window, new object[] { true });
            preGame = window.preGame;
            return window;
        }

        /// <summary>Кормление «Параметров сцены» тем же путём, каким его кормит каталог
        /// состояний: профили, сцена, показ экрана (читатель даёт «Diagonal»).</summary>
        private static void ShowSceneParams(PreGameChrome preGame)
        {
            DemoProfilesInto(preGame);
            preGame.SetScene(DemoScene());
            preGame.Show(PreGameScreen.SceneParams);
        }

        /// <summary>(1) Читатель шага окна даёт шаг по данным вида: без сцены — NoScene,
        /// со сценой — Diagonal, открытая полоса высоты — Height.</summary>
        [Fact]
        public void StepReader_GivesNoSceneDiagonalHeight()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                DemoProfilesInto(preGame);
                preGame.Show(PreGameScreen.SceneParams);
                Assert.Equal("NoScene", window.stepReaders.Read(PreGameScreen.SceneParams));

                preGame.SetScene(DemoScene());
                Assert.Equal("Diagonal", window.stepReaders.Read(PreGameScreen.SceneParams));

                preGame.OpenHeightBand();
                Assert.Equal("Height", window.stepReaders.Read(PreGameScreen.SceneParams));
            });
        }

        /// <summary>(2) Условие входа SceneParamsNoScene зарегистрировано в реестре
        /// условий окна.</summary>
        [Fact]
        public void SceneParamsNoScene_RegisteredInWindowGuards()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out _);
                var guards = (FlowGuards)typeof(MainWindow).GetField(
                    "guards", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!;
                Assert.True(guards.IsRegistered(PreGameGuards.SceneParamsNoScene),
                    "условие входа «Параметров сцены» не зарегистрировано");
            });
        }

        /// <summary>(3) На всех трёх шагах проверка «на шаге есть строки для видимых команд»
        /// проходит; виды для проверки — Cancel и Back.</summary>
        [Fact]
        public void Coverage_Check_Passes_OnAllThreeSteps()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                DemoProfilesInto(preGame);
                preGame.Show(PreGameScreen.SceneParams);
                PreGameStepRowsCoverage.Check(
                    window, PreGameScreen.SceneParams, "NoScene", CommandKind.Cancel, CommandKind.Back);

                ShowSceneParams(preGame);
                PreGameStepRowsCoverage.Check(
                    window, PreGameScreen.SceneParams, "Diagonal", CommandKind.Cancel, CommandKind.Back);

                preGame.OpenHeightBand();
                PreGameStepRowsCoverage.Check(
                    window, PreGameScreen.SceneParams, "Height", CommandKind.Cancel, CommandKind.Back);
            });
        }
    }
}

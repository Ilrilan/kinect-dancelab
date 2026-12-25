// T111f4b2: факты общей проверки шага (PreGameStepRowsCoverage.Check) на экране
// SceneParams: шаг задаётся данными окна (сцена есть — читатель окна даёт «Diagonal»,
// T111f4c), на показанном экране проверка проходит; повторная регистрация читателя шага
// бросает InvalidOperationException (свой читатель у теста больше не живёт: окно
// регистрирует настоящий, T111f4c); вид без строки на состоянии («Старт») — отказ xUnit.
// Окно без Show, по образцу MainWindowFlowWiringTests: SetUiMode и ShowPreGame частными
// методами, вид полем preGame напрямую; экран кормится тем же путём, каким его кормит
// каталог состояний (GestureTargetsTree, «Параметры сцены»).

using System;
using System.Reflection;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsCatalogData;
using static DanceLab.View.Tests.LayoutFitsProfilesData;

namespace DanceLab.View.Tests
{
    /// <summary>Общая проверка шага: три факта на «Параметрах сцены» (T111f4b2).
    /// Коллекция без параллельности: создание MainWindow держит статические кисти окна
    /// (thread affinity), как в MainWindowFlowWiringTests.</summary>
    [Collection("MainWindowSerial")]
    public class PreGameStepRowsCoverageTests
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
        /// состояний: профили, сцена, показ экрана (сцена есть — читатель даёт «Diagonal»).</summary>
        private static void ShowSceneParams(PreGameChrome preGame)
        {
            DemoProfilesInto(preGame);
            preGame.SetScene(DemoScene());
            preGame.Show(PreGameScreen.SceneParams);
        }

        /// <summary>(1) Экран SceneParams со сценой (читатель окна даёт «Diagonal»),
        /// показан: проверка проходит.</summary>
        [Fact]
        public void Check_SceneParamsDiagonal_Passes()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                ShowSceneParams(preGame);

                PreGameStepRowsCoverage.Check(window, PreGameScreen.SceneParams, "Diagonal");
            });
        }

        /// <summary>(2) Своего читателя шага у теста больше нет (T111f4c): окно регистрирует
        /// настоящий читатель «Параметров сцены», повторная регистрация —
        /// InvalidOperationException от реестра.</summary>
        [Fact]
        public void ReRegister_SceneParamsReader_Throws()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out _);

                Assert.Throws<InvalidOperationException>(
                    () => window.stepReaders.Register(PreGameScreen.SceneParams, () => "Diagonal"));
            });
        }

        /// <summary>(3) Вид без строки на состоянии: у «Параметров сцены» на шаге «Diagonal»
        /// строк вида «Старт» нет, проверка падает исключением xUnit.</summary>
        [Fact]
        public void Check_KindWithoutRow_ThrowsXunit()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                ShowSceneParams(preGame);

                Assert.ThrowsAny<Xunit.Sdk.XunitException>(
                    () => PreGameStepRowsCoverage.Check(window, PreGameScreen.SceneParams, "Diagonal", CommandKind.Start));
            });
        }
    }
}

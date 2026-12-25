// T111f4h: тесты окна — старт попытки строками с условиями
// (specs/player/trial-pregame-states.md, «Записи и показ (старт попытки)»): условие
// предложения показа PreviewOfferWanted зарегистрировано в реестре условий окна
// (RegisterRecordFlowGuards); на экранах Record, PreviewOffer и PreviewDone общая
// проверка шага PreGameStepRowsCoverage.Check проходит (у экранов нет читателей шага,
// шаг пустой). Окно без Show, по образцу FlowSceneSetupStepsTests.cs.

using System.Reflection;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Строки старта попытки в окне (T111f4h). Коллекция без параллельности:
    /// создание MainWindow держит статические кисти окна, как в
    /// MainWindowFlowWiringTests.</summary>
    [Collection("MainWindowSerial")]
    public class FlowRecordStartStepsTests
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

        /// <summary>(1) Условие предложения показа зарегистрировано в реестре условий
        /// окна.</summary>
        [Fact]
        public void PreviewOfferWanted_RegisteredInWindowGuards()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out _);
                var guards = (FlowGuards)typeof(MainWindow).GetField("guards", Private)!.GetValue(window)!;
                Assert.True(guards.IsRegistered(PreGameGuards.PreviewOfferWanted),
                    "условие предложения показа не зарегистрировано");
            });
        }

        /// <summary>(1b) Условие ряда второго ракурса (T111f4) зарегистрировано в реестре
        /// условий окна, как соседние условия семейства Record.</summary>
        [Fact]
        public void CameraSecondRowOpen_RegisteredInWindowGuards()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out _);
                var guards = (FlowGuards)typeof(MainWindow).GetField("guards", Private)!.GetValue(window)!;
                Assert.True(guards.IsRegistered(PreGameGuards.CameraSecondRowOpen),
                    "условие ряда второго ракурса не зарегистрировано");
            });
        }

        /// <summary>(2) На экранах карточки записи и показа общая проверка шага проходит:
        /// строки есть у каждой видимой цели жеста и каждого вида (экраны без шагов).</summary>
        [Fact]
        public void Coverage_Check_PassesOnRecordPreviewOfferPreviewDone()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                preGame.Show(PreGameScreen.Record);
                PreGameStepRowsCoverage.Check(window, PreGameScreen.Record, string.Empty);
                preGame.Show(PreGameScreen.PreviewOffer);
                PreGameStepRowsCoverage.Check(window, PreGameScreen.PreviewOffer, string.Empty);
                preGame.Show(PreGameScreen.PreviewDone);
                PreGameStepRowsCoverage.Check(window, PreGameScreen.PreviewDone, string.Empty);
            });
        }
    }
}

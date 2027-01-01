// T112z-r1: голосовое «к трекам» на «Показа закончен» ведёт в меню тем же действием,
// что кнопка «К трекам» карточки (specs/player/pregame-states.md, таблица «Записи и
// показ»): команда ToTracks без цели на PreviewDone переводит окно на Menu; на
// PreviewOffer строки ToTracks у экрана нет, команда окно не меняет. Окно без Show,
// по образцу FlowCameraStepsTests: SetUiMode и ShowPreGame частными методами, вид и
// координатор полями.

using System.Reflection;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Голосовое «к трекам» на экранах показа (T112z-r1). Коллекция без
    /// параллельности: создание MainWindow держит статические незамороженные кисти
    /// окна (thread affinity), как в MainWindowFlowWiringTests.</summary>
    [Collection("MainWindowSerial")]
    public class FlowPreviewDoneVoiceTests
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

        /// <summary>(1) ToTracks на PreviewDone: то же действие, что кнопка «К трекам»,
        /// окно в главном меню (строка таблицы, поправка 01.01.2027).</summary>
        [Fact]
        public void ToTracks_OnPreviewDone_GoesToMenu()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator);
                preGame.Show(PreGameScreen.PreviewDone);

                coordinator.Handle(new FlowCommand(CommandKind.ToTracks, null, FlowSource.Voice));

                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);
                Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), window.machine.State);
            });
        }

        /// <summary>(2) ToTracks на PreviewOffer: строки у экрана нет, команда окно
        /// не меняет (шаг e2e «Menu голос» на PreviewOffer не входит).</summary>
        [Fact]
        public void ToTracks_OnPreviewOffer_DoesNothing()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator);
                preGame.Show(PreGameScreen.PreviewOffer);

                coordinator.Handle(new FlowCommand(CommandKind.ToTracks, null, FlowSource.Voice));

                Assert.Equal(PreGameScreen.PreviewOffer, preGame.CurrentScreen);
                Assert.Equal(FlowState.PreGame(PreGameScreen.PreviewOffer), window.machine.State);
            });
        }
    }
}

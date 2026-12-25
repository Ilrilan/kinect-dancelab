
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Voice;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class MainWindowFlowWiringTests
    {
        /// <summary>Кнопка «‹ Назад» шапки — поле backButton вида (единственная кнопка с
        /// объявленной командой; командой объявляет вид, нажатие ведёт PointerInput окна).</summary>
        private static Button BackButtonOf(PreGameChrome preGame)
        {
            return (Button)typeof(PreGameChrome).GetProperty("backButton", BindingFlags.Instance | BindingFlags.NonPublic)!
                .GetValue(preGame)!;
        }

        /// <summary>(д) T111f2c2: на «Стилях» нажатие мышью (RaiseEvent Click, путь мыши через
        /// PointerInput окна) кнопки «назад» шапки ведёт в меню, в журнале строка flow с Back
        /// и источником Pointer.</summary>
        [Fact]
        public void HeaderBackButton_OnStyles_Click_LeadsToMenu_FlowLineWithPointer()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Styles);
                var journal = AttachJournal(coordinator);
                var backButton = BackButtonOf(preGame);

                backButton.RaiseEvent(new System.Windows.RoutedEventArgs(Button.ClickEvent));

                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);
                var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
                Assert.Equal("PreGame.Styles → PreGame.Menu; Back; Pointer", flow.Details);
                journal.Dispose();
            });
        }

        /// <summary>(е) T111f2c2: на «Записях» нажатие кнопки «назад» шапки ведёт на «Стили».</summary>
        [Fact]
        public void HeaderBackButton_OnRecords_Click_LeadsToStyles()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out _, out _);
                preGame.Show(PreGameScreen.Records);
                var backButton = BackButtonOf(preGame);

                backButton.RaiseEvent(new System.Windows.RoutedEventArgs(Button.ClickEvent));

                Assert.Equal(PreGameScreen.Styles, preGame.CurrentScreen);
            });
        }

        /// <summary>(ё) T111f2c2: жестовый путь — прямой вызов обработчика источника
        /// GestureInput для Activated с элементом кнопки (журнал «activate» пишет окно, команду
        /// подаёт источник): на «Настройках» кивок на кнопке шапки ведёт в меню.</summary>
        [Fact]
        public void GestureInputActivated_OnSettings_LeadsToMenu()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out _, out _);
                preGame.Show(PreGameScreen.Settings);
                var backButton = BackButtonOf(preGame);

                window.gestureInput.Activated(backButton);

                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);
            });
        }

        /// <summary>(ж) T111f2c2: на «Ракурсе» кнопка ведёт туда же, куда ведёт
        /// preGame.GoBack() — сверка с прямым вызовом на таком же состоянии (T111f4c: строка
        /// Back шага Camera.Main ведёт на карточку записи действием Camera.RowBack, вид
        /// зовёт тот же CameraRowBack).</summary>
        [Fact]
        public void HeaderBackButton_OnCamera_LeadsWhereGoBackLeads()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out _, out _);
                var backButton = BackButtonOf(preGame);

                preGame.Show(PreGameScreen.Camera);
                backButton.RaiseEvent(new System.Windows.RoutedEventArgs(Button.ClickEvent));
                var afterClick = preGame.CurrentScreen;

                preGame.Show(PreGameScreen.Camera);
                preGame.GoBack();

                Assert.Equal(preGame.CurrentScreen, afterClick);
            });
        }
    }
}

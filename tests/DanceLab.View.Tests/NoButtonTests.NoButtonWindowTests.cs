
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{

    /// <summary>Кнопка «Нет» в шапке с окном: видимость по экрану и нажатие ведёт в меню.</summary>
    [Collection("MainWindowSerial")]
    public partial class NoButtonWindowTests
    {
        /// <summary>Окно в тестовом хосте в игровом оформлении (как в MainWindowFlowWiringTests).</summary>
        private static MainWindow CreateWindowInGame(out PreGameChrome preGame)
        {
            var window = new MainWindow(new Options());
            typeof(MainWindow).GetMethod("SetUiMode", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                .Invoke(window, new object[] { UiMode.Game });
            typeof(MainWindow).GetMethod("ShowPreGame", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                .Invoke(window, new object[] { true });
            preGame = (PreGameChrome)typeof(MainWindow).GetField("preGame", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                .GetValue(window)!;
            return window;
        }

        /// <summary>(г) На «Стилях» кнопка «Нет» видна, стоит первой слева левее «‹ Назад»
        /// и её нажатие ведёт в меню: команда Cancel с источником Pointer через таблицу —
        /// тот же путь, что у покачивания (S155, T155).</summary>
        [Fact]
        public void Styles_NoButtonVisible_FirstAtLeft_ClickLeadsToMenu()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame);
                preGame.Show(PreGameScreen.Styles);
                var shell = (UIElement)typeof(MainWindow).GetField("shell", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                    .GetValue(window)!;
                shell.UpdateLayout();

                var noButton = preGame.NoButton;
                Assert.Equal(Visibility.Visible, noButton.Visibility);
                Assert.Equal(CommandKind.Cancel, FlowDecl.GetKind(noButton)); // команда Cancel, своей подписки Click нет
                Assert.True(noButton.HorizontalAlignment == HorizontalAlignment.Left, "«Нет» — первое место слева");

                var back = FindBackButton(preGame.Root);
                Assert.True(back != null, "«‹ Назад» на «Стилях» есть");

                noButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // путь мыши: Click корня с handledEventsToo

                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);

            });
        }

        /// <summary>(д) В главном меню кнопки «Нет» нет: у состояния Menu строк Cancel нет.</summary>
        [Fact]
        public void Menu_NoButtonHidden()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame);
                preGame.Show(PreGameScreen.Menu);
                var shell = (UIElement)typeof(MainWindow).GetField("shell", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                    .GetValue(window)!;
                shell.UpdateLayout();

                Assert.Equal(Visibility.Collapsed, preGame.NoButton.Visibility);

            });
        }

        /// <summary>Кнопка «‹ Назад» шапки: первая кнопка-плашка с командой Back (поиск по дереву).</summary>
        private static Button? FindBackButton(DependencyObject root)
        {
            var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
                if (child is Button button && FlowDecl.GetKind(button) == CommandKind.Back)
                {
                    return button;
                }

                var nested = FindBackButton(child);
                if (nested != null)
                {
                    return nested;
                }
            }

            return null;
        }
    }
}

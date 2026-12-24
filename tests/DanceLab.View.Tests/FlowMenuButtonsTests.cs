// T111f5d2m: безоконная проверка кнопок главного меню с объявленными командами
// (specs/player/trial-architecture.md, T111f5d2d пункт m): «Танцевать», «Обучение»,
// «Настройка сцены», «Параметры сцены», «3D сцена», «Настройки» несут Press тех же целей
// из Targets.PreGame, что стояли в подписках окна и лямбдах вида, а обработчика Click и
// действия жеста нет (Band.SetBand ставит их только кнопкам с действием). Мышь и жест
// ведёт таблица: подъём Click на кнопке с командой даёт ровно одну команду через
// PointerInput; без окна и таблицы вид сам экран не показывает. Событие
// SceneSetupRequested остаётся: кивки проверки и параметров поднимают его вне меню.
// Окно не создаётся, поток STA (как FlowSceneButtonsTests и FlowMiscButtonsTests).
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public class FlowMenuButtonsTests
    {
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Хром на сетке корневого размера: Show и перестройки работают без окна.</summary>
        private static PreGameChrome BuildChrome()
        {
            var chrome = new PreGameChrome();
            var area = new Grid { Width = RootWidth, Height = RootHeight };
            area.Children.Add(chrome.Root);
            area.Measure(new Size(RootWidth, RootHeight));
            area.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            area.UpdateLayout();
            return chrome;
        }

        /// <summary>Кнопки-потомки элемента в порядке дерева.</summary>
        private static List<Button> DescendantButtons(DependencyObject root)
        {
            var buttons = new List<Button>();
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var child = (DependencyObject)VisualTreeHelper.GetChild(root, i);
                if (child is Button button)
                {
                    buttons.Add(button);
                }

                buttons.AddRange(DescendantButtons(child));
            }

            return buttons;
        }

        /// <summary>Текст кнопки (одна надпись TextBlock).</summary>
        private static string? TextOf(Button button) => (button.Content as TextBlock)?.Text;

        /// <summary>Кнопка полосы по надписи; нет — null.</summary>
        private static Button? ButtonOf(PreGameChrome chrome, string title)
        {
            foreach (var button in DescendantButtons(chrome.Root))
            {
                if (TextOf(button) == title)
                {
                    return button;
                }
            }

            return null;
        }

        /// <summary>У переведённой кнопки объявлена команда с целью, действия жеста нет.</summary>
        private static void AssertCommand(Button button, string target)
        {
            Assert.Equal(CommandKind.Press, FlowDecl.GetKind(button));
            Assert.Equal(target, FlowDecl.GetTarget(button));
            Assert.Null(Gesture.GetAction(button)); // без действия жеста: нет и обработчика Click
            Assert.Equal("band-target", button.Tag);
        }

        /// <summary>Раковина команд и мышиный вход над корнем вида: маршалер «исполнить
        /// сразу», режим игры (как в FlowSceneButtonsTests).</summary>
        private static (List<FlowCommand> Commands, PointerInput Pointer) SetupInput(PreGameChrome chrome)
        {
            var commands = new List<FlowCommand>();
            var input = new UserInput(commands.Add, action => action(),
                new InputOptions { Mode = UiMode.Game, Gestures = true });
            var root = new Grid { Width = RootWidth, Height = RootHeight };
            root.Children.Add(chrome.Root);
            root.Measure(new Size(RootWidth, RootHeight));
            root.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            return (commands, new PointerInput(root, input));
        }

        /// <summary>(а) Все шесть кнопок главного меню объявляют Press тех же целей, что
        /// стояли в подписках окна и лямбдах вида; действий жеста нет.</summary>
        [Fact]
        public void MenuButtons_DeclarePressCommands_NoClickNoGesture()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.Show(PreGameScreen.Menu);
                AssertCommand(ButtonOf(chrome, "Танцевать")!, Targets.RecordDance);
                AssertCommand(ButtonOf(chrome, "Обучение")!, Targets.TutorialOpen);
                AssertCommand(ButtonOf(chrome, "Настройка сцены")!, Targets.SceneSetupRequested);
                AssertCommand(ButtonOf(chrome, "Параметры сцены")!, Targets.SceneParamsOpen);
                AssertCommand(ButtonOf(chrome, "3D сцена")!, Targets.Scene3dOpen);
                AssertCommand(ButtonOf(chrome, "Настройки")!, Targets.SettingsOpen);
            });
        }

        /// <summary>(б) «Танцевать» ведёт одну команду Record.Dance: мышь через PointerInput
        /// (свой обработчик Click у кнопки отсутствует, иначе команда пришла бы дважды).</summary>
        [Fact]
        public void DanceButton_FeedsSinglePressCommand()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome(); // без BuildChrome: корень прикрепляет SetupInput
                chrome.Show(PreGameScreen.Menu);
                var (commands, pointer) = SetupInput(chrome);
                ButtonOf(chrome, "Танцевать")!.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                var command = Assert.Single(commands);
                Assert.Equal(CommandKind.Press, command.Kind);
                Assert.Equal(Targets.RecordDance, command.TargetId);
                Assert.Equal(FlowSource.Pointer, command.Source);
                pointer.Dispose();
            });
        }

        /// <summary>(в) «Настройки» ведут одну команду Settings.Open; экран вид сам не
        /// меняет: без окна и таблицы подъём Click ничего не делает.</summary>
        [Fact]
        public void SettingsButton_FeedsSinglePressCommand_ScreenUnchanged()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome(); // без BuildChrome: корень прикрепляет SetupInput
                chrome.Show(PreGameScreen.Menu);
                var (commands, pointer) = SetupInput(chrome);
                ButtonOf(chrome, "Настройки")!.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                var command = Assert.Single(commands);
                Assert.Equal(CommandKind.Press, command.Kind);
                Assert.Equal(Targets.SettingsOpen, command.TargetId);
                Assert.Equal(PreGameScreen.Menu, chrome.CurrentScreen);
                pointer.Dispose();
            });
        }

        /// <summary>(г) Кнопки сцены ведут по одной команде тех же целей: «Параметры
        /// сцены», «Настройка сцены», «3D сцена».</summary>
        [Fact]
        public void SceneMenuButtons_FeedSinglePressCommands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome(); // без BuildChrome: корень прикрепляет SetupInput
                chrome.Show(PreGameScreen.Menu);
                var (commands, pointer) = SetupInput(chrome);
                var cases = new (string Title, string Target)[]
                {
                    ("Параметры сцены", Targets.SceneParamsOpen),
                    ("Настройка сцены", Targets.SceneSetupRequested),
                    ("3D сцена", Targets.Scene3dOpen),
                };
                foreach (var (title, target) in cases)
                {
                    commands.Clear();
                    ButtonOf(chrome, title)!.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                    var command = Assert.Single(commands);
                    Assert.Equal(CommandKind.Press, command.Kind);
                    Assert.Equal(target, command.TargetId);
                }

                pointer.Dispose();
            });
        }

        /// <summary>(д) «Обучение» ведёт одну команду Tutorial.Open.</summary>
        [Fact]
        public void TutorialButton_FeedsSinglePressCommand()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome(); // без BuildChrome: корень прикрепляет SetupInput
                chrome.Show(PreGameScreen.Menu);
                var (commands, pointer) = SetupInput(chrome);
                ButtonOf(chrome, "Обучение")!.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                var command = Assert.Single(commands);
                Assert.Equal(CommandKind.Press, command.Kind);
                Assert.Equal(Targets.TutorialOpen, command.TargetId);
                pointer.Dispose();
            });
        }

        /// <summary>(е) Без входа и таблицы нажатия меню экран не меняют: вид сам экраны
        /// не показывает, «Танцевать» ведёт действие окна (T111f5d2m).</summary>
        [Fact]
        public void MenuClicks_WithoutInput_DoNotSwitchScreens()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.Show(PreGameScreen.Menu);
                foreach (var title in new[] { "Танцевать", "Обучение", "Настройка сцены", "Параметры сцены", "3D сцена", "Настройки" })
                {
                    ButtonOf(chrome, title)!.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                }

                Assert.Equal(PreGameScreen.Menu, chrome.CurrentScreen);
            });
        }
    }
}

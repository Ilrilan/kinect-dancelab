// T111f5d2p: безоконная проверка кнопок игрового экрана с объявленными командами
// (specs/player/architecture.md, T111f5d2d пункт p): у каждого переведённого
// элемента объявлена та же команда, что стояла в подписке окна, читается так же, как
// в PointerInput (FlowDecl.GetKind/GetTarget); у элементов, оставшихся событиями
// (отладка, скорость, кадр, затемнения), команды нет; переведённые кнопки без своего
// обработчика Click — мышь и жест ведёт таблица через PointerInput и GestureInput.
// Окно игры не создаётся, поток STA (StaRunner); раковина — список команд, маршалер
// «исполнить сразу» (как в GestureInputPagingTests).

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Кнопки игрового экрана с командами (T111f5d2p): объявления и вводы.
    /// Размеры площади тестов — 1320 на 780 («Считалка», как в LayoutBandTests).</summary>
    public class GameChromeCommandsTests
    {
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

        /// <summary>Chrome с размерами и открытым экраном положений паузы: девять положений,
        /// второй ракурс 3, число ракурсов 2 (задано состояние, как в LayoutBandTests).</summary>
        private static GameChrome BuildChrome()
        {
            var chrome = new GameChrome();
            chrome.SetWindowSize(1320.0, 780.0);
            chrome.SetPauseCameraScreens(new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, 1, 2, 3);
            chrome.OpenPauseCamera();
            return chrome;
        }

        /// <summary>Раковина команд и входы мыши и жеста над корнем с нижней полосой chrome:
        /// маршалер «исполнить сразу», режим игры, журнал жеста не нужен.</summary>
        private static (List<FlowCommand> Commands, PointerInput Pointer, GestureInput Gesture, GameChrome Chrome) SetupInput(GameChrome chrome)
        {
            var commands = new List<FlowCommand>();
            var input = new UserInput(commands.Add, action => action(),
                new InputOptions { Mode = UiMode.Game, Gestures = true });
            var root = new Grid { Children = { chrome.Bottom } };
            return (commands, new PointerInput(root, input), new GestureInput(new GestureController(), input, null), chrome);
        }

        /// <summary>(а) Кнопки нижней полосы и «К трекам» шапки объявляют те же команды,
        /// что стояли в подписках окна: Press с целью или Submit без цели.</summary>
        [Fact]
        public void HudButtons_DeclareTableCommands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new GameChrome();
                var playStack = (StackPanel)((Grid)chrome.Bottom).Children[0];
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind((Button)playStack.Children[0]));
                Assert.Equal(Targets.PlayPause, FlowDecl.GetTarget((Button)playStack.Children[0]));
                Assert.Equal(CommandKind.Restart, FlowDecl.GetKind((Button)playStack.Children[1]));
                Assert.Null(FlowDecl.GetTarget((Button)playStack.Children[1])); // Submit без цели
                Assert.Equal(CommandKind.Start, FlowDecl.GetKind((Button)playStack.Children[2]));
                Assert.Null(FlowDecl.GetTarget((Button)playStack.Children[2])); // Submit без цели
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind((Button)playStack.Children[3]));
                Assert.Equal(Targets.StopPreview, FlowDecl.GetTarget((Button)playStack.Children[3]));
                var rightStack = (StackPanel)((Grid)chrome.Bottom).Children[2];
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind((Button)rightStack.Children[2]));
                Assert.Equal(Targets.PauseCameraScreen, FlowDecl.GetTarget((Button)rightStack.Children[2]));
                Assert.Equal("no-gesture", ((Button)rightStack.Children[2]).Tag); // Tag «◉» сохранён
                var back = (Button)((StackPanel)((Grid)chrome.Top).Children[1]).Children[1];
                Assert.Equal(CommandKind.ToTracks, FlowDecl.GetKind(back));
                Assert.Null(FlowDecl.GetTarget(back)); // Submit без цели
            });
        }

        /// <summary>(б) Элементы, оставшиеся событиями (T111f5d2p пункт 2), команды не
        /// объявляют: отладка «⚙», ползунок «Кадр», затемнение. Сегменты скорости несут
        /// команду Press с целью Speed:<ступень> (T111f11c, S5).</summary>
        [Fact]
        public void EventElements_DeclareNoCommand()
        {
            StaRunner.Run(() =>
            {
                var chrome = new GameChrome();
                Assert.Null(FlowDecl.GetKind((Button)((StackPanel)((Grid)chrome.Top).Children[1]).Children[2])); // «⚙»
                var rightStack = (StackPanel)((Grid)chrome.Bottom).Children[2];
                var segmentStack = (StackPanel)((Border)rightStack.Children[0]).Child!;
                var segments = segmentStack.Children.OfType<Button>().ToList();
                for (var i = 0; i < GameChrome.SpeedSteps.Length; i++)
                {
                    Assert.Equal((CommandKind.Press, (string?)Targets.Speed(GameChrome.SpeedSteps[i].Speed)), (FlowDecl.GetKind(segments[i]), FlowDecl.GetTarget(segments[i])));
                }

                Assert.Null(FlowDecl.GetKind(rightStack.Children[1])); // «Кадр» (ZoomControl)
                Assert.Null(FlowDecl.GetKind(new Border())); // затемнение — не кнопка
            });
        }

        /// <summary>(в) Кнопки полосы итогов объявляют Retry и ToTracks без цели; кнопки
        /// меню паузы — Resume, Restart, Press PauseCameraScreen, ToTracks.</summary>
        [Fact]
        public void FinalBand_AndPauseMenu_DeclareTableCommands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new GameChrome();
                var pauseMenu = DescendantButtons(chrome.PauseMenuRoot);
                var outside = DescendantButtons(chrome.Overlay).Except(pauseMenu).ToList();
                var finalRetry = Assert.Single(outside, button => TextOf(button) == "Старт");
                Assert.Equal(CommandKind.Retry, FlowDecl.GetKind(finalRetry));
                Assert.Null(FlowDecl.GetTarget(finalRetry));
                var finalClose = Assert.Single(outside, button => TextOf(button) == "К трекам");
                Assert.Equal(CommandKind.ToTracks, FlowDecl.GetKind(finalClose));
                Assert.Null(FlowDecl.GetTarget(finalClose));

                Assert.Equal(4, pauseMenu.Count);
                Assert.Equal(CommandKind.Resume, FlowDecl.GetKind(pauseMenu[0]));
                Assert.Null(FlowDecl.GetTarget(pauseMenu[0]));
                Assert.Equal(CommandKind.Restart, FlowDecl.GetKind(pauseMenu[1]));
                Assert.Null(FlowDecl.GetTarget(pauseMenu[1]));
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(pauseMenu[2]));
                Assert.Equal(Targets.PauseCameraScreen, FlowDecl.GetTarget(pauseMenu[2]));
                Assert.Equal(CommandKind.ToTracks, FlowDecl.GetKind(pauseMenu[3]));
                Assert.Null(FlowDecl.GetTarget(pauseMenu[3]));
            });
        }

        /// <summary>(г) Ряд положений экрана паузы (страница 1) объявляет Press
        /// PauseCamera:cNN по номеру "00" — те же цели, что стояли в подписке окна.</summary>
        [Fact]
        public void CameraRows_DeclarePauseCameraTargets()
        {
            StaRunner.Run(() =>
            {
                var buttons = DescendantButtons(BuildChrome().PauseCameraRoot)
                    .Where(button => button.Visibility == Visibility.Visible).ToList();
                Assert.Equal(5, buttons.Count); // пять положений первой страницы, без угла
                for (var i = 0; i < 5; i++)
                {
                    Assert.Equal(CommandKind.Press, FlowDecl.GetKind(buttons[i]));
                    Assert.Equal(Targets.PauseCamera("c" + (i + 1).ToString("00", CultureInfo.InvariantCulture)), FlowDecl.GetTarget(buttons[i]));
                    Assert.Equal("band-target", buttons[i].Tag);
                }
            });
        }

        /// <summary>(д) Угловая кнопка «Ракурсы ›» последней страницы (S146) объявляет
        /// Press PauseViewsScreen.</summary>
        [Fact]
        public void CornerButton_DeclaresViewsScreen()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.TurnPauseCameraPage(1); // страница 2: четыре положения и «Ракурсы ›»
                var corner = DescendantButtons(chrome.PauseCameraRoot).Single(button => TextOf(button) == "Ракурсы ›");
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(corner));
                Assert.Equal(Targets.PauseViewsScreen, FlowDecl.GetTarget(corner));
            });
        }

        /// <summary>(е) Ряд «Ракурсов эталона» при двух ракурсах: «Один ракурс» и «Два
        /// ракурса» — Press PauseViewsCount:1/2, «Второй ›» — Press PauseSecondRow.</summary>
        [Fact]
        public void ViewsRow_DeclaresCountAndSecondRowTargets()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.OpenPauseViews();
                var buttons = DescendantButtons(chrome.PauseViewsRoot)
                    .Where(button => button.Visibility == Visibility.Visible).ToList();
                Assert.Equal(3, buttons.Count);
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(buttons[0]));
                Assert.Equal(Targets.PauseViewsCount(1), FlowDecl.GetTarget(buttons[0]));
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(buttons[1]));
                Assert.Equal(Targets.PauseViewsCount(2), FlowDecl.GetTarget(buttons[1]));
                Assert.Equal("Второй ›", TextOf(buttons[2]));
                Assert.Equal(Targets.PauseSecondRow, FlowDecl.GetTarget(buttons[2]));
            });
        }

        /// <summary>(ж) Ряд второго ракурса объявляет Press PauseSecond:n, угловая кнопка
        /// «Основной ›» — Press PauseMainRow.</summary>
        [Fact]
        public void SecondRow_DeclaresSecondAndMainRowTargets()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.OpenPauseSecondRow(); // ряд второго ракурса, страница 1
                var buttons = DescendantButtons(chrome.PauseCameraRoot)
                    .Where(button => button.Visibility == Visibility.Visible).ToList();
                Assert.Equal(5, buttons.Count); // пять положений первой страницы, без угла
                for (var i = 0; i < 5; i++)
                {
                    Assert.Equal(CommandKind.Press, FlowDecl.GetKind(buttons[i]));
                    Assert.Equal(Targets.PauseSecond(i + 1), FlowDecl.GetTarget(buttons[i]));
                }

                chrome.TurnPauseCameraPage(1); // страница 2: четыре положения и «Основной ›»
                var corner = DescendantButtons(chrome.PauseCameraRoot).Single(button => TextOf(button) == "Основной ›");
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(corner));
                Assert.Equal(Targets.PauseMainRow, FlowDecl.GetTarget(corner));
            });
        }

        /// <summary>(з) Общий путь мыши и жеста: PointerInput по клику подаёт ровно одну
        /// команду с источником Pointer (у кнопки нет своего обработчика — иначе команда
        /// пришла бы дважды), GestureInput.Activated — ту же команду с источником Gesture;
        /// клик по не-кнопке (затемнению) команды не даёт.</summary>
        [Fact]
        public void Inputs_FeedSameCommand_Once()
        {
            StaRunner.Run(() =>
            {
                var (commands, pointer, gesture, chrome) = SetupInput(new GameChrome());
                var play = (Button)((StackPanel)((Grid)chrome.Bottom).Children[0]).Children[0];

                play.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // путь мыши
                var command = Assert.Single(commands);
                Assert.Equal(CommandKind.Press, command.Kind);
                Assert.Equal(Targets.PlayPause, command.TargetId);
                Assert.Equal(FlowSource.Pointer, command.Source);

                gesture.Activated(play); // путь жеста: та же команда, источник Gesture
                Assert.Equal(2, commands.Count);
                Assert.Equal((CommandKind.Press, (string?)Targets.PlayPause, FlowSource.Gesture),
                    (commands[1].Kind, commands[1].TargetId, commands[1].Source));
                pointer.Dispose();
                gesture.Dispose();
            });
        }
    }
}

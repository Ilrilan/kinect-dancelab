// T111f5d2i: безоконная проверка источника мыши на некнопочных элементах (specs/player/
// trial-architecture.md, T111f5d2i): нажатие (MouseLeftButtonDown) некнопочного элемента
// с объявленной командой подаёт Press с той же целью и источником Pointer; нажатие ребёнка
// поднимается вверх по родителям до элемента с командой; кнопка с командой по
// MouseLeftButtonDown ничего не подаёт (её подаёт только Click), элемент внутри кнопки
// тоже; элемент без команды ничего не подаёт. Маршрут MouseLeftButtonDown прямой (от
// потомка к корню не идёт), поэтому событие подаётся на корне с Source нажатого элемента:
// как при реальном клике, где корень получает своё поднятие с OriginalSource = лист.
// Окно не создаётся (StaRunner), корень источника — Grid, как в PointerInputTests.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Источник мыши на некнопочных элементах (T111f5d2i): команды в раковину
    /// по MouseLeftButtonDown корня.</summary>
    public class PointerInputElementTests
    {
        /// <summary>Раковина-сборщик и маршалер «исполнить сразу»; корень источника — Grid.</summary>
        private static (PointerInput Source, Grid Root, List<FlowCommand> Commands) Setup()
        {
            var commands = new List<FlowCommand>();
            var input = new UserInput(
                commands.Add,
                action => action(), // маршалер «исполнить сразу»: источник и раковина в одном потоке
                new InputOptions { Mode = UiMode.Game });
            var grid = new Grid();
            var source = new PointerInput(grid, input);
            return (source, grid, commands);
        }

        /// <summary>Нажатие MouseLeftButtonDown: событие подаётся на корне (маршрут прямой),
        /// Source — нажатый элемент (не обязательно UIElement, например Run).</summary>
        private static void Press(Grid root, object pressed)
        {
            root.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
            {
                RoutedEvent = UIElement.MouseLeftButtonDownEvent,
                Source = pressed,
            });
        }

        /// <summary>(а) Некнопочный элемент с командой Press: нажатие подаёт Press с той же
        /// целью и источником Pointer.</summary>
        [Fact]
        public void NonButton_WithPressCommand_MouseDown_GivesPressWithTargetAndPointerSource()
        {
            StaRunner.Run(() =>
            {
                var (source, root, commands) = Setup();
                var border = new Border { Width = 200, Height = 120 };
                FlowDecl.SetKind(border, CommandKind.Press);
                FlowDecl.SetTarget(border, "Record.Open:gLO_sBM_cAll_d14");
                root.Children.Add(border);

                Press(root, border);

                var command = Assert.Single(commands);
                Assert.Equal(CommandKind.Press, command.Kind);
                Assert.Equal("Record.Open:gLO_sBM_cAll_d14", command.TargetId);
                Assert.Equal(FlowSource.Pointer, command.Source);
            });
        }

        /// <summary>(б) Нажатие ребёнка поднимается вверх до элемента с командой.</summary>
        [Fact]
        public void ChildInside_NonButtonWithCommand_MouseDown_GivesCommandOfElement()
        {
            StaRunner.Run(() =>
            {
                var (source, root, commands) = Setup();
                var border = new Border { Width = 200, Height = 120 };
                FlowDecl.SetKind(border, CommandKind.Press);
                FlowDecl.SetTarget(border, "Record.Open:gLO_sBM_cAll_d14");
                var label = new TextBlock();
                border.Child = label;
                root.Children.Add(border);

                Press(root, label);

                var command = Assert.Single(commands);
                Assert.Equal(CommandKind.Press, command.Kind);
                Assert.Equal("Record.Open:gLO_sBM_cAll_d14", command.TargetId);
            });
        }

        /// <summary>(в) Кнопка с командой по MouseLeftButtonDown ничего не подаёт (её подаёт
        /// только Click), элемент внутри кнопки тоже; собственный обработчик кнопки действует.</summary>
        [Fact]
        public void Button_WithCommand_MouseDown_SubmitsNothing_ClickSubmits()
        {
            StaRunner.Run(() =>
            {
                var (source, root, commands) = Setup();
                var button = new Button { Width = 120, Height = 40 };
                FlowDecl.SetKind(button, CommandKind.Press);
                FlowDecl.SetTarget(button, "Start");
                var inner = new TextBlock();
                button.Content = inner;
                var ownClicks = 0;
                button.Click += (s, e) => ownClicks++;
                root.Children.Add(button);

                Press(root, button);
                Press(root, inner);
                Assert.Empty(commands);
                Assert.Equal(0, ownClicks); // нажатия команд не подали и Click не поднимали

                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var command = Assert.Single(commands);
                Assert.Equal("Start", command.TargetId); // команду подаёт только Click
                Assert.Equal(1, ownClicks);
            });
        }

        /// <summary>(г) Элемент без команды ничего не подаёт.</summary>
        [Fact]
        public void Element_WithoutCommand_MouseDown_SinkEmpty()
        {
            StaRunner.Run(() =>
            {
                var (source, root, commands) = Setup();
                var border = new Border { Width = 200, Height = 120 };
                root.Children.Add(border);

                Press(root, border);

                Assert.Empty(commands);
            });
        }

        /// <summary>(д) Источник — текстовый элемент Run внутри TextBlock, лежащей в элементе
        /// с командой Press: Run не визуален, обход родителей идёт по логическим родителям,
        /// без исключения; команда подаётся с той же целью и источником Pointer.</summary>
        [Fact]
        public void RunInside_TextBlockInElementWithPress_MouseDown_GivesCommandNoException()
        {
            StaRunner.Run(() =>
            {
                var (source, root, commands) = Setup();
                var border = new Border { Width = 200, Height = 120 };
                FlowDecl.SetKind(border, CommandKind.Press);
                FlowDecl.SetTarget(border, "Record.Open:gLO_sBM_cAll_d14");
                var label = new TextBlock();
                var run = new Run("диагональ");
                label.Inlines.Add(run);
                border.Child = label;
                root.Children.Add(border);

                Press(root, run);

                var command = Assert.Single(commands);
                Assert.Equal(CommandKind.Press, command.Kind);
                Assert.Equal("Record.Open:gLO_sBM_cAll_d14", command.TargetId);
                Assert.Equal(FlowSource.Pointer, command.Source);
            });
        }
    }
}

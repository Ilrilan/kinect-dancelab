// T111f2c2: безоконная проверка источника мыши (specs/player/trial-architecture.md,
// Contract «Переходники: один вход команд», правило «PointerInput»): нажатие кнопки с
// объявленной командой (FlowDecl.Kind) подаёт команду с источником Pointer в UserInput —
// вид Back даёт команду Back, вид Press с целью — Press с этой целью; кнопка без
// объявленной команды ничего в раковину не подаёт, её собственный обработчик Click зовётся;
// Dispose снимает подписку. Событие подаётся RaiseEvent(Button.ClickEvent) — тот же путь,
// что у мыши и регрессий; корень — Grid, как в окне. Окно не создаётся (StaRunner).

using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Источник мыши, без окна: команды в раковину от кнопок с объявленной командой.</summary>
    public class PointerInputTests : IDisposable
    {
        private readonly string root;

        public PointerInputTests()
        {
            root = Path.Combine(Path.GetTempPath(), "pointer-input-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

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

        /// <summary>(а) Кнопка с командой Back: нажатие даёт в раковину Back с источником Pointer.</summary>
        [Fact]
        public void Button_WithBackCommand_Click_GivesBackWithPointerSource()
        {
            StaRunner.Run(() =>
            {
                var (source, root, commands) = Setup();
                var button = new Button { Width = 120, Height = 40 };
                FlowDecl.SetKind(button, CommandKind.Back);
                root.Children.Add(button);

                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

                var command = Assert.Single(commands);
                Assert.Equal(CommandKind.Back, command.Kind);
                Assert.Null(command.TargetId);
                Assert.Equal(FlowSource.Pointer, command.Source);
            });
        }

        /// <summary>(б) Кнопка с командой Press и целью: нажатие даёт Press с целью и источником Pointer.</summary>
        [Fact]
        public void Button_WithPressCommandAndTarget_Click_GivesPressWithTarget()
        {
            StaRunner.Run(() =>
            {
                var (source, root, commands) = Setup();
                var button = new Button { Width = 120, Height = 40 };
                FlowDecl.SetKind(button, CommandKind.Press);
                FlowDecl.SetTarget(button, "Start");
                root.Children.Add(button);

                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

                var command = Assert.Single(commands);
                Assert.Equal(CommandKind.Press, command.Kind);
                Assert.Equal("Start", command.TargetId);
                Assert.Equal(FlowSource.Pointer, command.Source);
            });
        }

        /// <summary>(в) Кнопка без команды: раковина пуста, её собственный обработчик Click зовётся.</summary>
        [Fact]
        public void Button_WithoutCommand_Click_SinkEmpty_OwnHandlerCalled()
        {
            StaRunner.Run(() =>
            {
                var (source, root, commands) = Setup();
                var button = new Button { Width = 120, Height = 40 };
                var ownClicks = 0;
                button.Click += (s, e) => ownClicks++;
                root.Children.Add(button);

                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

                Assert.Empty(commands);
                Assert.Equal(1, ownClicks);
            });
        }

        /// <summary>(г) После Dispose нажатия ничего в раковину не подают.</summary>
        [Fact]
        public void Dispose_Click_SinkEmpty()
        {
            StaRunner.Run(() =>
            {
                var (source, root, commands) = Setup();
                var button = new Button { Width = 120, Height = 40 };
                FlowDecl.SetKind(button, CommandKind.Back);
                root.Children.Add(button);

                source.Dispose();
                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

                Assert.Empty(commands);
            });
        }
    }
}

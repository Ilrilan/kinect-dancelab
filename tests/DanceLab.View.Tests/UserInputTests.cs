// T111f2b1: безоконная проверка единственного входа команд (specs/player/trial-architecture.md,
// Contract «Переходники: один вход команд»): Confirm, Cancel, Back, Press доходят до раковины
// по одному разу с верными Kind, TargetId и Source; пустая цель Press — ArgumentException и
// раковина не звана; маршалер зван ровно один раз на команду, раковина не звана, пока
// маршалер не исполнил переданное; Options — тот же экземпляр. Окно не создаётся.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Вход, без окна: UserInput (раковина, маршалинг, пустая цель, Options).</summary>
    public class UserInputTests
    {
        /// <summary>Confirm, Cancel и Back: раковине по одной команде с верными Kind, TargetId и Source.</summary>
        [Fact]
        public void ConfirmCancelBack_ReachSinkOnce_WithKindAndSource()
        {
            var commands = new List<FlowCommand>();
            var input = new UserInput(commands.Add, action => action(), new InputOptions());

            input.Confirm(FlowSource.Gesture);
            input.Cancel(FlowSource.Voice);
            input.Back(FlowSource.Keyboard);

            Assert.Equal(3, commands.Count);
            Assert.Equal(CommandKind.Confirm, commands[0].Kind);
            Assert.Null(commands[0].TargetId);
            Assert.Equal(FlowSource.Gesture, commands[0].Source);
            Assert.Equal(CommandKind.Cancel, commands[1].Kind);
            Assert.Null(commands[1].TargetId);
            Assert.Equal(FlowSource.Voice, commands[1].Source);
            Assert.Equal(CommandKind.Back, commands[2].Kind);
            Assert.Null(commands[2].TargetId);
            Assert.Equal(FlowSource.Keyboard, commands[2].Source);
        }

        /// <summary>Press: раковине одна команда с Kind Press, целью и источником.</summary>
        [Fact]
        public void Press_ReachSink_WithTargetIdAndSource()
        {
            var commands = new List<FlowCommand>();
            var input = new UserInput(commands.Add, action => action(), new InputOptions());

            input.Press("Start", FlowSource.Pointer);

            var command = Assert.Single(commands);
            Assert.Equal(CommandKind.Press, command.Kind);
            Assert.Equal("Start", command.TargetId);
            Assert.Equal(FlowSource.Pointer, command.Source);
        }

        /// <summary>Press с пустой целью (пустая строка и null) — ArgumentException, в раковину ничего не уходит.</summary>
        [Fact]
        public void Press_EmptyTarget_ThrowsAndSinkNotCalled()
        {
            var commands = new List<FlowCommand>();
            var input = new UserInput(commands.Add, action => action(), new InputOptions());

            Assert.Throws<ArgumentException>(() => input.Press(string.Empty, FlowSource.Gesture));
            Assert.Throws<ArgumentException>(() => input.Press(null!, FlowSource.Gesture));
            Assert.Empty(commands);
        }

        /// <summary>На каждую команду маршалер зван ровно один раз; раковина не звана, пока
        /// маршалер не исполнил переданное действие.</summary>
        [Fact]
        public void Submit_MarshalerCalledOnce_SinkWaitsForMarshaler()
        {
            var commands = new List<FlowCommand>();
            var marshaled = new List<Action>();
            var input = new UserInput(commands.Add, marshaled.Add, new InputOptions());

            input.Confirm(FlowSource.Gesture);
            Assert.Empty(commands); // раковина не звана до исполнения маршалером
            input.Cancel(FlowSource.Pointer);
            input.Press("Start", FlowSource.Pointer);
            input.Back(FlowSource.Keyboard);

            Assert.Equal(4, marshaled.Count); // ровно один вызов маршалера на команду
            Assert.Empty(commands);

            foreach (var action in marshaled)
            {
                action();
            }

            Assert.Equal(4, commands.Count);
            Assert.Equal(
                new[] { CommandKind.Confirm, CommandKind.Cancel, CommandKind.Press, CommandKind.Back },
                new[]
                {
                    commands[0].Kind,
                    commands[1].Kind,
                    commands[2].Kind,
                    commands[3].Kind,
                });
        }

        /// <summary>Options — тот же экземпляр, что передан при создании: источники зависят только от UserInput.</summary>
        [Fact]
        public void Options_SameInstanceAsPassed()
        {
            var options = new InputOptions
            {
                Mode = UiMode.Game,
                Gestures = true,
                Microphone = false,
            };
            var input = new UserInput(_ => { }, action => action(), options);

            Assert.Same(options, input.Options);
            Assert.Equal(UiMode.Game, input.Options.Mode);
            Assert.True(input.Options.Gestures);
            Assert.False(input.Options.Microphone);
        }
    }
}

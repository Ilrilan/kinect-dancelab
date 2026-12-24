// T111f2b1+T111f3b0: безоконная проверка единственного входа команд (specs/player/trial-architecture.md,
// Contract «Переходники: один вход команд»): Confirm, Cancel, Back, Press доходят до раковины
// по одному разу с верными Kind, TargetId и Source; пустая цель Press — ArgumentException и
// раковина не звана; виды-события попытки принимаются только с источником Program (T111f3b0);
// маршалер зван ровно один раз на команду, раковина не звана, пока маршалер не исполнил
// переданное; Options — тот же экземпляр. Окно не создаётся.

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

        /// <summary>(T111f3b0) Виды-события попытки с источником Program доходят до раковины:
        /// CountdownTick, StartPoseHeld, PlaybackEnded, StopPoseFired — с номером игрока в цели
        /// у последнего.</summary>
        [Fact]
        public void Submit_AttemptEventsFromProgram_ReachSink()
        {
            var commands = new List<FlowCommand>();
            var input = new UserInput(commands.Add, action => action(), new InputOptions());

            input.Submit(new FlowCommand(CommandKind.CountdownTick, null, FlowSource.Program));
            input.Submit(new FlowCommand(CommandKind.StartPoseHeld, null, FlowSource.Program));
            input.Submit(new FlowCommand(CommandKind.PlaybackEnded, null, FlowSource.Program));
            input.Submit(new FlowCommand(CommandKind.StopPoseFired, "1", FlowSource.Program));
            input.Submit(new FlowCommand(CommandKind.PauseScreensClosed, null, FlowSource.Program)); // B7c: окно закрыло экраны паузы

            Assert.Equal(5, commands.Count);
            Assert.Equal(
                new[]
                {
                    CommandKind.CountdownTick,
                    CommandKind.StartPoseHeld,
                    CommandKind.PlaybackEnded,
                    CommandKind.StopPoseFired,
                    CommandKind.PauseScreensClosed,
                },
                new[] { commands[0].Kind, commands[1].Kind, commands[2].Kind, commands[3].Kind, commands[4].Kind });
            Assert.Null(commands[2].TargetId);
            Assert.Equal("1", commands[3].TargetId);
        }

        /// <summary>(T111f3b0) Виды-события попытки с источниками ввода (Gesture, Voice,
        /// Pointer, Keyboard) — ArgumentException, в раковину и маршалер ничего не уходит:
        /// источники ввода подать их не могут.</summary>
        [Fact]
        public void Submit_AttemptEventsFromInputSources_ThrowAndSinkNotCalled()
        {
            var commands = new List<FlowCommand>();
            var marshaled = new List<Action>();
            var input = new UserInput(commands.Add, marshaled.Add, new InputOptions());

            foreach (var kind in new[]
                     {
                         CommandKind.CountdownTick,
                         CommandKind.StartPoseHeld,
                         CommandKind.PlaybackEnded,
                         CommandKind.StopPoseFired,
                         CommandKind.PauseScreensClosed,
                     })
            {
                foreach (var source in new[]
                         {
                             FlowSource.Gesture,
                             FlowSource.Voice,
                             FlowSource.Pointer,
                             FlowSource.Keyboard,
                         })
                {
                    Assert.Throws<ArgumentException>(
                        () => input.Submit(new FlowCommand(kind, null, source)));
                    Assert.Throws<ArgumentException>(
                        () => input.Submit(new FlowCommand(kind, "1", source)));
                }
            }

            Assert.Empty(commands);
            Assert.Empty(marshaled);
        }

        /// <summary>(T111f4) Пять видов-событий до игры: от Program доходят до раковины,
        /// от Gesture, Voice, Pointer, Keyboard — ArgumentException, в раковину и маршалер
        /// ничего не уходит.</summary>
        [Fact]
        public void Submit_PreGameEvents_ProgramReachesSink_InputSourcesThrow()
        {
            var kinds = new[]
            {
                CommandKind.Elapsed,
                CommandKind.SceneSolved,
                CommandKind.SceneCheckPoint,
                CommandKind.TutorialStepDone,
                CommandKind.LoginOutcome,
            };
            var commands = new List<FlowCommand>();
            var input = new UserInput(commands.Add, action => action(), new InputOptions());

            foreach (var kind in kinds)
            {
                input.Submit(new FlowCommand(kind, null, FlowSource.Program));
            }

            Assert.Equal(5, commands.Count);
            Assert.Equal(
                kinds,
                new[] { commands[0].Kind, commands[1].Kind, commands[2].Kind, commands[3].Kind, commands[4].Kind });

            var marshaled = new List<Action>();
            var rejected = new UserInput(commands.Add, marshaled.Add, new InputOptions());
            foreach (var kind in kinds)
            {
                foreach (var source in new[]
                         {
                             FlowSource.Gesture,
                             FlowSource.Voice,
                             FlowSource.Pointer,
                             FlowSource.Keyboard,
                         })
                {
                    Assert.Throws<ArgumentException>(() => rejected.Submit(new FlowCommand(kind, null, source)));
                }
            }

            Assert.Equal(5, commands.Count); // от источников ввода новых команд не добавилось
            Assert.Empty(marshaled);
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

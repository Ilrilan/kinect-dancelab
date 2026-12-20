// T111f1: тесты ядра — автомат состояний (specs/player/trial-architecture.md, «Проверки»,
// FlowTests): каждая строка таблицы как фикстура, отсутствие строки, Jump, полнота имён
// действий и состояний; ожидания буквальные по таблице уровня экранов до игры.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f1): таблица переходов уровня экранов до игры и машина.</summary>
    public class FlowTests
    {
        /// <summary>Столбцы таблицы по брифу T111f1: разрешённые команды на каждом экране (буквально).</summary>
        private static readonly IReadOnlyDictionary<PreGameScreen, CommandKind[]> AllowedColumns =
            new Dictionary<PreGameScreen, CommandKind[]>
        {
            [PreGameScreen.Login] = new CommandKind[0],
            [PreGameScreen.Menu] = new CommandKind[0],
            [PreGameScreen.Styles] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Records] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Record] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Camera] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Views] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Profiles] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Profile] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.ProfileEdit] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.ProfileColours] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.ProfileDelete] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.History] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.NextUp] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Measures] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.PreviewOffer] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.PreviewDone] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Tutorial] = new[] { CommandKind.Back },
            [PreGameScreen.SceneCheck] = new[] { CommandKind.Confirm, CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.SceneParams] = new[] { CommandKind.Confirm, CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.SceneSetup] = new[] { CommandKind.Back },
            [PreGameScreen.Scene3d] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Settings] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Stub] = new[] { CommandKind.Cancel, CommandKind.Back },
        };

        /// <summary>(1) Каждая строка таблицы: Send возвращает шаг с указанными To и Action, машина перешла в To.</summary>
        [Fact]
        public void Send_EveryTableRow_ReturnsStepAndMoves()
        {
            foreach (var stateRow in PlayerFlow.Table)
            {
                foreach (var cell in stateRow.Value)
                {
                    var machine = new FlowMachine(PlayerFlow.Table, stateRow.Key);
                    var command = new FlowCommand(cell.Key, null, FlowSource.Gesture);

                    var step = machine.Send(command);

                    Assert.NotNull(step);
                    Assert.Equal(stateRow.Key, step.From);
                    Assert.Equal(command, step.Command);
                    Assert.Equal(cell.Value.To, step.To);
                    Assert.Equal(cell.Value.Action, step.Action);
                    Assert.Equal(cell.Value.To, machine.State);
                }
            }
        }

        /// <summary>(2) Для каждого состояния таблицы команда без строки даёт null, состояние прежнее.</summary>
        [Fact]
        public void Send_MissingRow_ReturnsNullAndKeepsState()
        {
            foreach (var stateRow in PlayerFlow.Table)
            {
                var present = new HashSet<CommandKind>(stateRow.Value.Keys);
                foreach (CommandKind kind in Enum.GetValues(typeof(CommandKind)))
                {
                    if (present.Contains(kind))
                    {
                        continue;
                    }

                    var machine = new FlowMachine(PlayerFlow.Table, stateRow.Key);
                    var step = machine.Send(new FlowCommand(kind, null, FlowSource.Program));

                    Assert.Null(step);
                    Assert.Equal(stateRow.Key, machine.State);
                }
            }
        }

        /// <summary>(3) Каждое Action таблицы есть в PlayerFlow.Actions, и каждое имя из Actions названо хотя бы одной строкой.</summary>
        [Fact]
        public void Actions_ClosedOverTable()
        {
            var named = new HashSet<string>();
            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var edge in row.Values)
                {
                    Assert.Contains(edge.Action, PlayerFlow.Actions);
                    named.Add(edge.Action);
                }
            }

            Assert.Equal(named, new HashSet<string>(PlayerFlow.Actions));
        }

        /// <summary>(4) Каждое состояние-цель и каждый ключ таблицы входят в PlayerFlow.States.</summary>
        [Fact]
        public void TargetsAndKeys_AreInStates()
        {
            foreach (var stateRow in PlayerFlow.Table)
            {
                Assert.Contains(stateRow.Key, PlayerFlow.States);
                foreach (var edge in stateRow.Value.Values)
                {
                    Assert.Contains(edge.To, PlayerFlow.States);
                }
            }
        }

        /// <summary>(5) Jump меняет состояние; действия не возвращает.</summary>
        [Fact]
        public void Jump_ChangesState()
        {
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login));
            machine.Jump(FlowState.Play("countdown"));
            Assert.Equal(FlowState.Play("countdown"), machine.State);
            machine.Jump(FlowState.PreGame(PreGameScreen.Menu));
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), machine.State);
        }

        /// <summary>(6) FlowState равен по значениям, фабрики ставят ступень и экран.</summary>
        [Fact]
        public void FlowState_EqualByValues_FactoriesSetStageAndScreen()
        {
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            Assert.Equal(menu, FlowState.PreGame(PreGameScreen.Menu, ""));
            Assert.True(menu == FlowState.PreGame(PreGameScreen.Menu, ""));
            Assert.Equal(Stage.PreGame, menu.Stage);
            Assert.Equal(PreGameScreen.Menu, menu.Screen);
            Assert.Equal("", menu.Step);

            var step = FlowState.PreGame(PreGameScreen.Record, "duo");
            Assert.Equal(Stage.PreGame, step.Stage);
            Assert.Equal(PreGameScreen.Record, step.Screen);
            Assert.Equal("duo", step.Step);

            var play = FlowState.Play("final");
            Assert.Equal(Stage.Play, play.Stage);
            Assert.Equal(default(PreGameScreen), play.Screen);
            Assert.Equal("final", play.Step);

            Assert.NotEqual(menu, play);
            Assert.False(menu == play);
        }

        /// <summary>(7) Машина с пустой таблицей на любую команду даёт null.</summary>
        [Fact]
        public void EmptyTable_AnyCommand_GivesNull()
        {
            var machine = new FlowMachine(
                new Dictionary<FlowState, IReadOnlyDictionary<CommandKind, FlowEdge>>(),
                FlowState.PreGame(PreGameScreen.Login));

            foreach (CommandKind kind in Enum.GetValues(typeof(CommandKind)))
            {
                Assert.Null(machine.Send(new FlowCommand(kind, null, FlowSource.Program)));
            }

            Assert.Equal(FlowState.PreGame(PreGameScreen.Login), machine.State);
        }

        /// <summary>(8) Ровно 24 состояния и 22 ключа; ни одно состояние не имеет строк вне своего столбца таблицы.</summary>
        [Fact]
        public void Counts_And_ColumnsMatchSpec()
        {
            Assert.Equal(24, PlayerFlow.States.Count);
            Assert.Equal(22, PlayerFlow.Table.Count);

            foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
            {
                var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(screen));
                var allowed = AllowedColumns[screen];
                foreach (CommandKind kind in Enum.GetValues(typeof(CommandKind)))
                {
                    if (Array.IndexOf(allowed, kind) >= 0)
                    {
                        continue;
                    }

                    Assert.Null(machine.Send(new FlowCommand(kind, null, FlowSource.Gesture)));
                }
            }
        }
    }
}

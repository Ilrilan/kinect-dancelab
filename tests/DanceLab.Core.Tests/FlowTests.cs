// T111f1+T111f2b1: тесты ядра — автомат состояний (specs/player/trial-architecture.md,
// «Проверки», FlowTests): каждая строка таблицы как фикстура, отсутствие строки, Jump,
// полнота имён действий и состояний, мосты Legacy, имя состояния; ожидания буквальные
// по таблице уровня экранов до игры и корня ступени Play.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f1, T111f2b1): таблица переходов уровня экранов до игры и машина.</summary>
    public class FlowTests
    {
        /// <summary>Столбцы таблицы по брифу T111f2b1: разрешённые команды на каждом экране (буквально).</summary>
        private static readonly IReadOnlyDictionary<PreGameScreen, CommandKind[]> AllowedColumns =
            new Dictionary<PreGameScreen, CommandKind[]>
        {
            [PreGameScreen.Login] = new[] { CommandKind.Confirm, CommandKind.Cancel },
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
            [PreGameScreen.Tutorial] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.SceneCheck] = new[] { CommandKind.Confirm, CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.SceneParams] = new[] { CommandKind.Confirm, CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.SceneSetup] = new[] { CommandKind.Confirm, CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Scene3d] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Settings] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Stub] = new[] { CommandKind.Cancel, CommandKind.Back },
        };

        /// <summary>Мосты по брифу T111f2b1 и дополнению ведущего (T111f2b2): имя действия
        /// начинается с Legacy, цель — то же состояние. LegacyCloseProfiles и LegacyCancelEditor —
        /// Cancel списков профилей и редактора: путь ведёт по внутреннему состоянию экрана
        /// (ProfileReturnScreen, editBack), куда решает прежний код окна.</summary>
        private static readonly (FlowState From, CommandKind Kind, string Action)[] Bridges =
        {
            (FlowState.PreGame(PreGameScreen.Login), CommandKind.Confirm, "LegacyHeadYes"),
            (FlowState.PreGame(PreGameScreen.Login), CommandKind.Cancel, "LegacyHeadNo"),
            (FlowState.PreGame(PreGameScreen.Tutorial), CommandKind.Cancel, "LegacyTutorialShake"),
            (FlowState.PreGame(PreGameScreen.SceneCheck), CommandKind.Confirm, "LegacyHeadYes"),
            (FlowState.PreGame(PreGameScreen.SceneCheck), CommandKind.Cancel, "LegacyHeadNo"),
            (FlowState.PreGame(PreGameScreen.SceneParams), CommandKind.Confirm, "LegacyHeadYes"),
            (FlowState.PreGame(PreGameScreen.SceneSetup), CommandKind.Confirm, "LegacyHeadYes"),
            (FlowState.PreGame(PreGameScreen.SceneSetup), CommandKind.Cancel, "LegacyHeadNo"),
            (FlowState.PreGame(PreGameScreen.Camera), CommandKind.Cancel, "LegacyCameraRowBack"),
            (FlowState.PreGame(PreGameScreen.Profiles), CommandKind.Cancel, "LegacyCloseProfiles"),
            (FlowState.PreGame(PreGameScreen.ProfileEdit), CommandKind.Cancel, "LegacyCancelEditor"),
            (FlowState.Play(""), CommandKind.Cancel, "LegacyShake"),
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

        /// <summary>(8) Ровно 25 состояний и 24 ключа; у PreGame-экранов строки только из своего
        /// столбца таблицы.</summary>
        [Fact]
        public void Counts_And_ColumnsMatchSpec()
        {
            Assert.Equal(25, PlayerFlow.States.Count);
            Assert.Equal(24, PlayerFlow.Table.Count);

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

        /// <summary>(9, T111f2b1) Мосты: каждая строка брифа есть в таблице, имя с Legacy,
        /// цель — то же состояние; других строк с Legacy в таблице нет.</summary>
        [Fact]
        public void Bridges_NamedLegacy_LeadToSameState()
        {
            foreach (var (from, kind, action) in Bridges)
            {
                Assert.Contains(from, (IEnumerable<FlowState>)PlayerFlow.States);
                var row = PlayerFlow.Table[from];
                Assert.True(row.ContainsKey(kind), "моста нет: " + from.Name + ", " + kind);
                var edge = row[kind];
                Assert.Equal(action, edge.Action);
                Assert.StartsWith("Legacy", edge.Action, StringComparison.Ordinal);
                Assert.Equal(from, edge.To);
            }

            var legacyCount = 0;
            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var edge in row.Values)
                {
                    if (edge.Action.StartsWith("Legacy", StringComparison.Ordinal))
                    {
                        legacyCount++;
                    }
                }
            }

            Assert.Equal(Bridges.Length, legacyCount);

            // возврат ряда камеры по Back остался прежней строкой (не мост)
            var cameraRow = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Camera)];
            Assert.Equal("CameraRowBack", cameraRow[CommandKind.Back].Action);
        }

        /// <summary>(10, T111f2b1) У корня ступени Play единственная строка: Cancel с LegacyShake
        /// в тот же корень.</summary>
        [Fact]
        public void PlayRoot_SingleRow_CancelWithLegacyShake()
        {
            var play = FlowState.Play("");
            Assert.Contains(play, (IEnumerable<FlowState>)PlayerFlow.States);
            Assert.Contains(play, PlayerFlow.Table.Keys);

            var row = PlayerFlow.Table[play];
            var cell = Assert.Single(row);
            Assert.Equal(CommandKind.Cancel, cell.Key);
            Assert.Equal("LegacyShake", cell.Value.Action);
            Assert.Equal(play, cell.Value.To);
        }

        /// <summary>(11, T111f2b1) FlowState.Name: части через точку, пустые пропускаются —
        /// четыре примера из задачи: PreGame.Styles, PreGame.Login.duo, Play, Play.pause.</summary>
        [Fact]
        public void FlowState_Name_JoinsNonEmptyPartsWithDots()
        {
            Assert.Equal("PreGame.Styles", FlowState.PreGame(PreGameScreen.Styles).Name);
            Assert.Equal("PreGame.Login.duo", FlowState.PreGame(PreGameScreen.Login, "duo").Name);
            Assert.Equal("Play", FlowState.Play("").Name);
            Assert.Equal("Play.pause", FlowState.Play("pause").Name);
        }
    }
}

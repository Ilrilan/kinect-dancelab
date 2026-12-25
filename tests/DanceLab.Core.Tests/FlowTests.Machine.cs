// T111f1+T111f2b1+T111f2c1: тесты ядра — автомат состояний (specs/player/trial-architecture.md,
// «Проверки», FlowTests): каждая строка таблицы как фикстура, отсутствие строки, Jump,
// полнота имён действий и состояний, мосты Legacy (перечень — файл-снимок
// PlayerFlowTableSnapshot, T111f4b4), ключ Press по цели и не-Press без цели, строки Back
// по переключателю GoBack() шапки, клеточные пины строк Cancel, имя состояния.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f1, T111f2b1, T111f2c1): таблица переходов уровня экранов до игры и машина.</summary>
    public partial class FlowTests
    {
        /// <summary>(1) Каждая строка таблицы: Send возвращает шаг с указанными To и Action, машина перешла в To.
        /// Перебор по спискам вариантов (с этапа B, задачи B2 в списках бывают варианты: каждый проверяется своим фильтром).</summary>
        [Fact]
        public void Send_EveryTableRow_ReturnsStepAndMoves()
        {
            foreach (var stateRow in PlayerFlow.Table)
            {
                foreach (var cell in stateRow.Value)
                {
                    foreach (var edge in cell.Value)
                    {
                        var machine = new FlowMachine(PlayerFlow.Table, stateRow.Key);
                        var command = new FlowCommand(cell.Key.Kind, cell.Key.TargetId, FlowSource.Gesture);

                        var step = Send(machine, command, candidate => candidate == edge); // свой фильтр на каждый вариант (B2)

                        Assert.NotNull(step);
                        Assert.Equal(stateRow.Key, step.From);
                        Assert.Equal(command, step.Command);
                        Assert.Equal(edge.To, step.To);
                        Assert.Equal(edge.Action, step.Action);
                        Assert.Equal(edge.To, machine.State);
                    }
                }
            }
        }

        /// <summary>(2) Для каждого состояния таблицы команда без строки даёт null, состояние прежнее.</summary>
        [Fact]
        public void Send_MissingRow_ReturnsNullAndKeepsState()
        {
            foreach (var stateRow in PlayerFlow.Table)
            {
                var present = new HashSet<CommandKind>();
                foreach (var key in stateRow.Value.Keys)
                {
                    present.Add(key.Kind);
                }

                foreach (CommandKind kind in Enum.GetValues(typeof(CommandKind)))
                {
                    if (present.Contains(kind))
                    {
                        continue;
                    }

                    var machine = new FlowMachine(PlayerFlow.Table, stateRow.Key);
                    var step = Send(machine, new FlowCommand(kind, null, FlowSource.Program));

                    Assert.Null(step);
                    Assert.Equal(stateRow.Key, machine.State);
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

        /// <summary>(7) Машина с пустой таблицей на любую команду даёт null.</summary>
        [Fact]
        public void EmptyTable_AnyCommand_GivesNull()
        {
            var machine = new FlowMachine(
                new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>(),
                FlowState.PreGame(PreGameScreen.Login));

            foreach (CommandKind kind in Enum.GetValues(typeof(CommandKind)))
            {
                    Assert.Null(Send(machine, new FlowCommand(kind, null, FlowSource.Program)));
            }

            Assert.Equal(FlowState.PreGame(PreGameScreen.Login), machine.State);
        }
    }
}

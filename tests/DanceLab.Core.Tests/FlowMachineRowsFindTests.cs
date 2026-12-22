// Изменение specs/player/trial-architecture-change.md, этап A (задача A1): FlowMachine.Rows
// и FlowMachine.Find — упорядоченные варианты строки на ключе таблицы и подбор первого
// варианта с истинным условием; состояние меняет только Jump. Инварианты этапа A по
// настоящей таблице: на каждый ключ ровно один вариант, Guard всех строк пуст,
// PlayerFlow.Guards пуст (переписываются на этапе B).

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (изменение trial-architecture-change.md, этап A): Rows, Find, Jump, Send.</summary>
    public class FlowMachineRowsFindTests
    {
        /// <summary>Таблица из одной клетки: state | Press target → to, действие.</summary>
        private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> OneRow(
            FlowState state, string target, FlowState to, string action)
        {
            return new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [state] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Press, target)] = new[] { new FlowEdge(to, action) },
                },
            };
        }

        /// <summary>Таблица с двумя вариантами на одном ключе: первый с условием «menu-open»,
        /// второй без условия.</summary>
        private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> TwoVariants(
            FlowState state, FlowState toA, FlowState toB)
        {
            return new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [state] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Cancel, null)] = new[]
                    {
                        new FlowEdge(toA, "StayMenu", null, "menu-open"),
                        new FlowEdge(toB, "EnterPause"),
                    },
                },
            };
        }

        /// <summary>(1) Rows отдаёт список точного ключа: Press PlayPause на Playing.</summary>
        [Fact]
        public void Rows_ExactKey_ReturnsItsList()
        {
            var state = FlowState.Play(PlaySteps.Playing);
            var to = FlowState.Play(PlaySteps.PauseMenu);
            var machine = new FlowMachine(OneRow(state, Targets.PlayPause, to, "AttemptPlayPause"), state);

            var rows = machine.Rows(new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Keyboard));

            var edge = Assert.Single(rows);
            Assert.Equal(to, edge.To);
            Assert.Equal("AttemptPlayPause", edge.Action);
            Assert.Null(edge.Guard);
        }

        /// <summary>(2) Составная цель (PauseCamera:c03): Rows отдаёт список ключа-префикса
        /// PauseCamera: (правило прежнего FindByPrefix).</summary>
        [Fact]
        public void Rows_CompositeTarget_ReturnsPrefixKeyList()
        {
            var state = FlowState.Play(PlaySteps.PauseCamera);
            var to = FlowState.Play(PlaySteps.PauseMenu);
            var machine = new FlowMachine(OneRow(state, Targets.PauseCameraPrefix, to, "SwitchAngle"), state);

            var rows = machine.Rows(new FlowCommand(CommandKind.Press, Targets.PauseCamera("c03"), FlowSource.Voice));

            var edge = Assert.Single(rows);
            Assert.Equal(to, edge.To);
            Assert.Equal("SwitchAngle", edge.Action);
        }

        /// <summary>(3) Команда без строки: Rows — пустой список, состояние прежнее.</summary>
        [Fact]
        public void Rows_MissingRow_EmptyList()
        {
            var state = FlowState.Play(PlaySteps.PauseCamera);
            var to = FlowState.Play(PlaySteps.PauseMenu);
            var machine = new FlowMachine(OneRow(state, Targets.PauseCameraPrefix, to, "SwitchAngle"), state);

            Assert.Empty(machine.Rows(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture)));
            Assert.Empty(machine.Rows(new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Pointer)));
            Assert.Empty(machine.Rows(new FlowCommand(CommandKind.Press, Targets.PauseSecond(2), FlowSource.Pointer)));
            Assert.Equal(state, machine.State);
        }

        /// <summary>(4) Find возвращает первый вариант с истинным условием, предыдущие пропускает;
        /// состояние не меняет.</summary>
        [Fact]
        public void Find_FirstPassingVariant_PreviousSkipped_StateKept()
        {
            var state = FlowState.Play(PlaySteps.Playing);
            var toA = FlowState.Play(PlaySteps.PauseMenu);
            var toB = FlowState.Play(PlaySteps.PauseCamera);
            var machine = new FlowMachine(TwoVariants(state, toA, toB), state);
            var command = new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture);

            var withoutMenu = machine.Find(command, edge => edge.Guard == null);
            Assert.NotNull(withoutMenu);
            Assert.Equal(toB, withoutMenu.To);
            Assert.Equal("EnterPause", withoutMenu.Action);

            var withMenu = machine.Find(command, edge => edge.Guard == "menu-open");
            Assert.NotNull(withMenu);
            Assert.Equal(toA, withMenu.To);
            Assert.Equal("StayMenu", withMenu.Action);

            Assert.Equal(state, machine.State);
        }

        /// <summary>(5) Ни один вариант не прошёл — null, состояние прежнее.</summary>
        [Fact]
        public void Find_NoVariantPasses_NullAndStateKept()
        {
            var state = FlowState.Play(PlaySteps.Playing);
            var machine = new FlowMachine(TwoVariants(state, FlowState.Play(PlaySteps.PauseMenu), FlowState.Play(PlaySteps.PauseCamera)), state);

            Assert.Null(machine.Find(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture), _ => false));
            Assert.Equal(state, machine.State);
        }

        /// <summary>(6) Смена состояния только через Jump: шаг, собранный из найденного варианта
        /// после Jump(edge.To), равен шагу, который строил Send той же команды (с задачи A2
        /// Send снят — прежний шаг строит помощница на Find и Jump).</summary>
        [Fact]
        public void Send_Step_EqualsFindAndJump()
        {
            var state = FlowState.Play(PlaySteps.Playing);
            var to = FlowState.Play(PlaySteps.PauseMenu);
            var command = new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Keyboard);
            var byFind = new FlowMachine(OneRow(state, Targets.PlayPause, to, "AttemptPlayPause"), state);

            var edge = byFind.Find(command, _ => true);
            Assert.NotNull(edge);
            byFind.Jump(edge.To);
            var rebuilt = new FlowStep(state, command, edge.To, edge.Action, edge.AlsoTo, edge.Guard);

            var bySend = new FlowMachine(OneRow(state, Targets.PlayPause, to, "AttemptPlayPause"), state);
            var sent = Send(bySend, command);

            Assert.NotNull(sent);
            Assert.Equal(rebuilt, sent);
            Assert.Equal(bySend.State, byFind.State);
        }

        /// <summary>Прежний Send (снят в задаче A2, specs/player/trial-architecture-change.md):
        /// подбор строки через Find по условию «истина» и Jump — проверяемые факты те же.</summary>
        private static FlowStep? Send(FlowMachine machine, FlowCommand command)
        {
            var from = machine.State;
            var edge = machine.Find(command, _ => true);
            if (edge == null)
            {
                return null;
            }

            machine.Jump(edge.To);
            return new FlowStep(from, command, edge.To, edge.Action, edge.AlsoTo, edge.Guard);
        }

        /// <summary>(7) Инварианты этапа A по настоящей таблице: у каждого ключа ровно один
        /// вариант, у каждой строки Guard равен null, PlayerFlow.Guards пуст.</summary>
        [Fact]
        public void StageA_RealTable_OneVariantPerKey_AllGuardsEmpty()
        {
            Assert.Empty(PlayerFlow.Guards);

            var variants = 0;
            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var edges in row.Values)
                {
                    Assert.NotEmpty(edges);
                    foreach (var edge in edges)
                    {
                        Assert.Null(edge.Guard);
                        variants++;
                    }
                }
            }

            Assert.Equal(170, variants); // 49 строк экранов до игры + 121 строка ступени Play
        }

        /// <summary>(8) Rows на состоянии без строк таблицы — пустой список.</summary>
        [Fact]
        public void Rows_StateWithoutRows_EmptyList()
        {
            var machine = new FlowMachine(
                OneRow(FlowState.Play(PlaySteps.Playing), Targets.PlayPause, FlowState.Play(PlaySteps.PauseMenu), "AttemptPlayPause"),
                FlowState.PreGame(PreGameScreen.Menu));

            Assert.Empty(machine.Rows(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture)));
        }
    }
}

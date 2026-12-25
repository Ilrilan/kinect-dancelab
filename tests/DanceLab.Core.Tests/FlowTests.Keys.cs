using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class FlowTests
    {
        /// <summary>(12, а T111f2c1) Ключ Press с разными целями — разные строки: на учебной
        /// таблице две клетки (Press, "A") и (Press, "B") одного состояния ведут в разные
        /// состояния; Press с третьей целью строки не находит.</summary>
        [Fact]
        public void Send_PressKeysByTarget_DistinctRows()
        {
            var state = FlowState.PreGame(PreGameScreen.Menu);
            var toA = FlowState.PreGame(PreGameScreen.Styles);
            var toB = FlowState.PreGame(PreGameScreen.Records);
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [state] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Press, "A")] = new[] { new FlowEdge(null, toA, "PressA") },
                    [new FlowKey(CommandKind.Press, "B")] = new[] { new FlowEdge(null, toB, "PressB") },
                },
            };

            var machineA = new FlowMachine(table, state);
            var stepA = Send(machineA, new FlowCommand(CommandKind.Press, "A", FlowSource.Gesture));
            Assert.NotNull(stepA);
            Assert.Equal(toA, stepA.To);
            Assert.Equal(toA, machineA.State);

            var machineB = new FlowMachine(table, state);
            var stepB = Send(machineB, new FlowCommand(CommandKind.Press, "B", FlowSource.Gesture));
            Assert.NotNull(stepB);
            Assert.Equal(toB, stepB.To);
            Assert.Equal(toB, machineB.State);

            var machineC = new FlowMachine(table, state);
            Assert.Null(Send(machineC, new FlowCommand(CommandKind.Press, "C", FlowSource.Gesture)));
            Assert.Equal(state, machineC.State);
        }

        /// <summary>(13, б T111f2c1) Вид, не равный Press, с непустой целью в команде находит
        /// ту же строку, что и с пустой целью: ключ не-Press — (вид, null), цель отбрасывается.</summary>
        [Fact]
        public void Send_NonPressKind_TargetInCommandIgnored()
        {
            foreach (var stateRow in PlayerFlow.Table)
            {
                foreach (var key in stateRow.Value.Keys)
                {
                    if (key.Kind == CommandKind.Press)
                    {
                        continue;
                    }

                    var withNull = Send(
                        new FlowMachine(PlayerFlow.Table, stateRow.Key),
                        new FlowCommand(key.Kind, null, FlowSource.Gesture));
                    var withTarget = Send(
                        new FlowMachine(PlayerFlow.Table, stateRow.Key),
                        new FlowCommand(key.Kind, "чужая-цель", FlowSource.Gesture));

                    Assert.NotNull(withNull);
                    Assert.NotNull(withTarget);
                    Assert.Equal(withNull.To, withTarget.To);
                    Assert.Equal(withNull.Action, withTarget.Action);
                }
            }
        }
    }
}

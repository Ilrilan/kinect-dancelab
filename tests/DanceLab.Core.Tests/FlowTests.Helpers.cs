using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class FlowTests
    {
        /// <summary>Прежний Send (снят в задаче A2, specs/player/trial-architecture-change.md):
        /// подбор строки через Find по условию «истина» и Jump — проверяемые факты те же.</summary>
        private static FlowStep? Send(FlowMachine machine, FlowCommand command, Func<FlowEdge, bool>? pass = null)
        {
            var from = machine.State;
            var edge = machine.Find(command, pass ?? (_ => true));
            if (edge == null)
            {
                return null;
            }

            machine.Jump(edge.To);
            return new FlowStep(from, command, edge.To, edge.Action, edge.Guard);
        }
    }
}

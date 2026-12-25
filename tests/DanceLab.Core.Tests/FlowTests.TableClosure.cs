using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class FlowTests
    {
        /// <summary>(3) Каждое Action таблицы есть в PlayerFlow.Actions, и каждое имя из Actions названо хотя бы одной строкой.</summary>
        [Fact]
        public void Actions_ClosedOverTable()
        {
            var named = new HashSet<string>();
            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var edges in row.Values)
                {
                    foreach (var edge in edges)
                    {
                        Assert.Contains(edge.Action, PlayerFlow.Actions);
                        named.Add(edge.Action);
                    }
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
                foreach (var edges in stateRow.Value.Values)
                {
                    foreach (var edge in edges)
                    {
                        Assert.Contains(edge.To, PlayerFlow.States);
                    }
                }
            }
        }
    }
}

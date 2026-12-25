using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class FlowTests
    {
        /// <summary>(9, T111f4k2) Старых мостов в таблице нет: ни одно действие ни одной
        /// клетки (строки экранов, строки шагов, ступень Play) не начинается с приставки
        /// Legacy — кивок и покачивание на входе ведут строки шагов с условием
        /// DuoConfirmOffer (PlayerFlow.PreGame.Login.cs), пометка Bridge и строки-мосты
        /// сняты. Бывший факт мостов из файла-снимка (T111f4b4) удалён вместе со списком
        /// LegacyBridges.</summary>
        [Fact]
        public void LegacyActions_GoneFromTable()
        {
            var legacyRows = new List<string>();
            foreach (var stateRow in PlayerFlow.Table)
            {
                foreach (var edges in stateRow.Value.Values)
                {
                    foreach (var edge in edges)
                    {
                        if (edge.Action.StartsWith("Legacy", StringComparison.Ordinal))
                        {
                            legacyRows.Add(stateRow.Key.Name + ": " + edge.Action);
                        }
                    }
                }
            }

            Assert.True(
                legacyRows.Count == 0,
                "в таблице остались строки Legacy: " + string.Join("; ", legacyRows));
        }
    }
}

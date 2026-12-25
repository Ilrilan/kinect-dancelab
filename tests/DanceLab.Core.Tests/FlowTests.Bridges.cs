using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class FlowTests
    {
        /// <summary>Старые мосты — из файла-снимка (T111f4b4, часть 1): перечень
        /// «команда:действие» по экранам; имя действия начинается с Legacy, цель — то же
        /// состояние. Confirm/Cancel экранов-вопросов — прежние ветки «да»/«нет»; условные
        /// выходы шапки: Cancel и Back списков профилей — закрытие туда, откуда открыт
        /// (ProfileReturnScreen); Cancel и Back редактора профиля — путь решают editBack и
        /// editBackCloses.</summary>
        private static readonly IReadOnlyList<(FlowState From, CommandKind Kind, string Action)> Bridges =
            BuildBridges();

        private static IReadOnlyList<(FlowState, CommandKind, string)> BuildBridges()
        {
            var bridges = new List<(FlowState, CommandKind, string)>();
            foreach (var row in PlayerFlowTableSnapshot.LegacyRows())
            {
                bridges.Add((FlowState.PreGame(row.Screen), row.Kind, row.Action));
            }

            return bridges;
        }

        /// <summary>(9, T111f2b1+T111f2c1) Мосты: каждая строка файла-снимка старых мостов
        /// (T111f4b4) есть в таблице, имя с Legacy, цель — то же состояние; других строк с
        /// Legacy в таблице нет.</summary>
        [Fact]
        public void Bridges_NamedLegacy_LeadToSameState()
        {
            foreach (var (from, kind, action) in Bridges)
            {
                Assert.Contains(from, (IEnumerable<FlowState>)PlayerFlow.States);
                var row = PlayerFlow.Table[from];
                Assert.True(row.ContainsKey(new FlowKey(kind, null)), "моста нет: " + from.Name + ", " + kind);
                var edge = row[new FlowKey(kind, null)][0];
                Assert.Equal(action, edge.Action);
                Assert.StartsWith("Legacy", edge.Action, StringComparison.Ordinal);
                Assert.Equal(from, edge.To);
            }

            var legacyCount = 0;
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (!string.IsNullOrEmpty(stateRow.Key.Step))
                {
                    continue; // на шагах копии строк экрана (T111f4a): те же мосты, считает список Bridges выше
                }

                foreach (var edges in stateRow.Value.Values)
                {
                    foreach (var edge in edges)
                    {
                        if (edge.Action.StartsWith("Legacy", StringComparison.Ordinal))
                        {
                            legacyCount++;
                        }
                    }
                }
            }

            Assert.Equal(Bridges.Count, legacyCount);
        }
    }
}

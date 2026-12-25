// T111f4b4 (часть 1): сверка файла-снимка с настоящей таблицей. Ошибки, которые ловит:
// чужая семья добавила или убрала строку таблицы, не поправив свою строку снимка;
// сборщик копий потерял клетки шагов (сумма вариантов группы экрана просела).
// Перечень старых мостов снят (T111f4k2): строк Legacy… в таблице нет, это держит
// FlowTests.Bridges.

namespace DanceLab.Core.Tests
{
    using System;
    using System.Collections.Generic;
    using DanceLab.Core.Flow;
    using Xunit;

    /// <summary>Числа и перечни таблицы против снимка (T111f4b4, часть 1).</summary>
    public class PlayerFlowTableSnapshotTests
    {
        /// <summary>Группы вариантов настоящей таблицы: экран до игры (строка экрана и его
        /// шаги одной группой) или состояние ступени Play.</summary>
        private static Dictionary<string, (int Variants, int MultiVariantKeys)> ActualGroups()
        {
            var groups = new Dictionary<string, (int Variants, int MultiVariantKeys)>();
            foreach (var stateRow in PlayerFlow.Table)
            {
                var group = stateRow.Key.Stage == Stage.Play
                    ? stateRow.Key.Step
                    : stateRow.Key.Screen.ToString();
                groups.TryGetValue(group, out var known);
                var variants = known.Variants;
                var multi = known.MultiVariantKeys;
                foreach (var edges in stateRow.Value.Values)
                {
                    if (edges.Count > 1)
                    {
                        multi++;
                    }

                    variants += edges.Count;
                }

                groups[group] = (variants, multi);
            }

            return groups;
        }

        /// <summary>(1) Каждая строка снимка равна подсчёту по таблице, у таблицы нет групп
        /// вне снимка; сумма вариантов снимка равна сумме по таблице.</summary>
        [Fact]
        public void Variants_MatchTable_ByGroupsAndSum()
        {
            var actual = ActualGroups();
            var snapshot = PlayerFlowTableSnapshot.Variants;
            var diff = new List<string>();
            var snapshotSum = 0;
            var actualSum = 0;
            foreach (var line in snapshot)
            {
                snapshotSum += line.Variants;
                actual.TryGetValue(line.Group, out var a);
                actualSum += a.Variants;
                if (a.Variants != line.Variants || a.MultiVariantKeys != line.MultiVariantKeys)
                {
                    diff.Add(line.Group + " в снимке " + line.Variants + "/" + line.MultiVariantKeys
                        + ", в таблице " + a.Variants + "/" + a.MultiVariantKeys);
                }
            }

            foreach (var pair in actual)
            {
                if (Array.FindIndex(snapshot, l => l.Group == pair.Key) < 0)
                {
                    diff.Add("группа вне снимка: " + pair.Key);
                }
            }

            Assert.True(
                diff.Count == 0 && snapshot.Length == actual.Count,
                "снимок разошёлся с таблицей (варианты/многовариантные ключи): "
                + string.Join("; ", diff) + "; сумма вариантов: снимок " + snapshotSum + ", таблица " + actualSum);
        }

        // (2) Факт старых мостов снят (T111f4k2): строк Legacy… в таблице нет,
        // это держит FlowTests.Bridges; снимок перечня LegacyBridges удалён вместе с ним.
    }
}

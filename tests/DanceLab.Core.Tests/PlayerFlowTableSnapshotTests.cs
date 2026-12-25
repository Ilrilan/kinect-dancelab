// T111f4b4 (часть 1): сверка файла-снимка с настоящей таблицей. Ошибки, которые ловит:
// чужая семья добавила или убрала строку таблицы, не поправив свою строку снимка;
// сборщик копий потерял клетки шагов (сумма вариантов группы экрана просела);
// старый мост объявлен в таблице без строки снимка или наоборот. Список мостов пути
// снят (T111f4k1): клетки пути входа вдвоём ведут строками с условиями.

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

        /// <summary>(2) Строки Legacy… строк экранов совпадают со списком старых мостов
        /// снимка в обе стороны (T111f4k1: помеченных Bridge клеток пути больше нет).</summary>
        [Fact]
        public void LegacyRows_MatchSnapshotList_BothWays()
        {
            var listedLegacy = new HashSet<string>(StringComparer.Ordinal);
            foreach (var row in PlayerFlowTableSnapshot.LegacyRows())
            {
                listedLegacy.Add(row.Screen + ":" + row.Kind + ":" + row.Action);
            }

            var seenLegacy = new HashSet<string>(StringComparer.Ordinal);
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (stateRow.Key.Stage != Stage.PreGame || !string.IsNullOrEmpty(stateRow.Key.Step))
                {
                    continue; // сверка по строкам экранов; на шагах копии и строки шагов семей
                }

                foreach (var cell in stateRow.Value)
                {
                    foreach (var edge in cell.Value)
                    {
                        if (!edge.Bridge || !edge.Action.StartsWith("Legacy", StringComparison.Ordinal))
                        {
                            continue;
                        }

                        seenLegacy.Add(stateRow.Key.Screen + ":" + cell.Key.Kind + ":" + edge.Action);
                    }
                }
            }

            Assert.True(
                listedLegacy.SetEquals(seenLegacy),
                "старые мосты разошлись с таблицей: в таблице нет в снимке "
                + Join(seenLegacy, listedLegacy) + ", в снимке нет в таблице " + Join(listedLegacy, seenLegacy));
        }

        private static string Join(HashSet<string> left, HashSet<string> right)
        {
            var names = new List<string>();
            foreach (var pair in left)
            {
                if (!right.Contains(pair))
                {
                    names.Add(pair);
                }
            }

            return "[" + string.Join("; ", names) + "]";
        }
    }
}

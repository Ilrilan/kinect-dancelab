// T111f3a2: тесты ядра — полнота строк ступени Play в PlayerFlow.Table
// (specs/player/trial-play-states.md, «Таблица переходов ступени Play»): у каждого из
// 14 шагов ровно строки контракта — канонический вид строки «шаг | вид[:цель] | действие
// -> исход (+ исход, исход)», сравнение как отсортированные наборы (порядок строк
// словаря не значим); числа состояний и ключей таблицы; все исходы — существующие
// состояния; AlsoTo не содержит ожидаемый исход. Ожидаемые строки — PlayTableContract.cs
// (буквальный список контракта, 121 строка).

using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f3a2): строки ступени Play в таблице переходов.</summary>
    public class PlayTableTests
    {
        /// <summary>(а) У каждого из 14 шагов (PlaySteps.All) строки таблицы в
        /// каноническом виде совпадают со списком контракта как отсортированные наборы;
        /// в сообщении — строки, которых не хватает или которые лишние (шаг виден в
        /// начале строки).</summary>
        [Fact]
        public void PlayStepRows_MatchContract()
        {
            var actual = new List<string>();
            foreach (var step in PlaySteps.All)
            {
                var state = PlaySteps.State(step);
                Assert.True(PlayerFlow.Table.ContainsKey(state), "шага нет в таблице: " + step);
                foreach (var pair in PlayerFlow.Table[state])
                {
                    foreach (var edge in pair.Value)
                    {
                        actual.Add(RowLine(state, pair.Key, edge));
                    }
                }
            }

            var expectedSorted = PlayTableContract.Expected.OrderBy(l => l, StringComparer.Ordinal).ToList();
            var actualSorted = actual.OrderBy(l => l, StringComparer.Ordinal).ToList();
            Assert.True(
                expectedSorted.SequenceEqual(actualSorted, StringComparer.Ordinal),
                "строки ступени Play разошлись с контрактом; не хватает: "
                + string.Join("; ", expectedSorted.Except(actualSorted))
                + "; лишние: " + string.Join("; ", actualSorted.Except(expectedSorted)));
        }

        /// <summary>(б) Числа: 38 состояний — 24 экрана до игры и 14 шагов (корень ступени
        /// Play снят T111f3b0); 37 ключей таблицы; каждый из 14 шагов — ключ таблицы и входит
        /// в States.</summary>
        [Fact]
        public void Counts_38States_37TableKeys_14StepsPresent()
        {
            Assert.Equal(38, PlayerFlow.States.Count);
            Assert.Equal(37, PlayerFlow.Table.Count);
            foreach (var step in PlaySteps.All)
            {
                var state = PlaySteps.State(step);
                Assert.Contains(state, PlayerFlow.Table.Keys);
                Assert.Contains(state, (IEnumerable<FlowState>)PlayerFlow.States);
            }
        }

        /// <summary>(в) Все исходы — существующие состояния: каждый FlowEdge.To и каждое
        /// состояние AlsoTo входят в PlayerFlow.States.</summary>
        [Fact]
        public void AllOutcomes_AreKnownStates()
        {
            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var edges in row.Values)
                {
                    foreach (var edge in edges)
                    {
                        Assert.Contains(edge.To, (IEnumerable<FlowState>)PlayerFlow.States);
                        if (edge.AlsoTo == null)
                        {
                            continue;
                        }

                        foreach (var also in edge.AlsoTo)
                        {
                            Assert.Contains(also, (IEnumerable<FlowState>)PlayerFlow.States);
                        }
                    }
                }
            }
        }

        /// <summary>(г) AlsoTo не содержит ожидаемый исход строки.</summary>
        [Fact]
        public void AlsoTo_NeverRepeatsExpectedOutcome()
        {
            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var edges in row.Values)
                {
                    foreach (var edge in edges)
                    {
                        if (edge.AlsoTo != null)
                        {
                            Assert.DoesNotContain(edge.To, edge.AlsoTo);
                        }
                    }
                }
            }
        }

        /// <summary>(д, T111f3b0) Мост снят: ни одна строка таблицы на ступени Play не имеет
        /// действия с именем на Legacy, и корневой ключ FlowState.Play("") не является ключом
        /// таблицы (строки ступени Play есть только у 14 именованных шагов).</summary>
        [Fact]
        public void PlayStage_NoLegacyActions_RootKeyAbsent()
        {
            Assert.DoesNotContain(FlowState.Play(string.Empty), PlayerFlow.Table.Keys);
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (stateRow.Key.Stage != Stage.Play)
                {
                    continue;
                }

                foreach (var edges in stateRow.Value.Values)
                {
                    foreach (var edge in edges)
                    {
                        Assert.False(
                            edge.Action.StartsWith("Legacy", StringComparison.Ordinal),
                            "мост остался на ступени Play: " + stateRow.Key.Name + ", " + edge.Action);
                    }
                }
            }
        }

        /// <summary>Каноническая строка строки таблицы: шаг (на ступени Play — Step, для
        /// экранов до игры — Name), вид команды с целью (у ключей-префиксов — заполнитель),
        /// действие, исход и допустимые другие исходы в порядке хранения.</summary>
        private static string RowLine(FlowState from, FlowKey key, FlowEdge edge)
        {
            var kind = key.Kind.ToString();
            if (key.Kind == CommandKind.Press && key.TargetId != null)
            {
                kind += ":" + TargetView(key.TargetId);
            }

            var line = Outcome(from) + " | " + kind + " | " + edge.Action + " -> " + Outcome(edge.To);
            if (edge.AlsoTo != null && edge.AlsoTo.Count > 0)
            {
                line += " (+ " + string.Join(", ", edge.AlsoTo.Select(Outcome)) + ")";
            }

            return line;
        }

        /// <summary>Имя исхода в канонической строке: шаг ступени Play или имя состояния
        /// экрана до игры (PreGame.Menu).</summary>
        private static string Outcome(FlowState state)
        {
            return state.Stage == Stage.Play ? state.Step : state.Name;
        }

        /// <summary>Цель ключа: у префиксов составных целей — заполнитель вида контракта.</summary>
        private static string TargetView(string target)
        {
            foreach (var pair in PlayTableContract.TargetViews)
            {
                if (target == pair.Prefix)
                {
                    return pair.View;
                }
            }

            return target;
        }
    }
}

// T111f3a2+этап B (B2, B1, B3): тесты ядра — полнота строк ступени Play в PlayerFlow.Table
// (specs/player/trial-play-states.md, «Таблица переходов ступени Play»; изменение
// specs/player/trial-architecture-change.md): у каждого из 14 шагов ровно строки
// контракта — канонический вид строки «шаг | вид[:цель] | [условие] действие -> исход»
// (у безусловного варианта скобок нет), сравнение как отсортированные
// наборы (порядок строк словаря не значим); числа состояний и ключей таблицы; все
// исходы — существующие состояния; клетки-выбор
// семейства рестарта и старта (B2), плей/паузы и позы остановки (B1, B3) держат свои
// варианты по порядку; безусловный вариант, если он есть, последний и единственный,
// клетка может состоять и только из условных вариантов. Ожидаемые строки —
// PlayTableContract.cs (буквальный список контракта, 234 строки; с B5 экраны ракурсов
// паузы и выбор ракурса — варианты с условиями).

using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f3a2): строки ступени Play в таблице переходов.</summary>
public partial class PlayTableTests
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

        /// <summary>(б) Правила раскладки без итоговых чисел (T111f4b4): состояния — ключи
        /// таблицы (States.Count равен Table.Count, лишних состояний нет); каждый шаг
        /// PlaySteps — ключ таблицы и входит в States; итоговые числа вариантов по группам
        /// несёт файл-снимок PlayerFlowTableSnapshot.</summary>
        [Fact]
        public void Counts_StatesMatchTableKeys_PlayStepsPresent()
        {
            Assert.Equal(PlayerFlow.Table.Count, PlayerFlow.States.Count);
            foreach (var step in PlaySteps.All)
            {
                var state = PlaySteps.State(step);
                Assert.Contains(state, PlayerFlow.Table.Keys);
                Assert.Contains(state, (IEnumerable<FlowState>)PlayerFlow.States);
            }
        }

        /// <summary>(в) Все исходы — существующие состояния: каждый FlowEdge.To входит в
        /// PlayerFlow.States.</summary>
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

        /// <summary>(к, B2) Во всей таблице безусловный вариант, если он есть, один и идёт
        /// после условных: безусловный не последний быть не может; клетка может состоять
        /// и только из условных вариантов (тогда при ложных всех условиях автомат пишет
        /// строку отказа, S5).</summary>
        [Fact]
        public void EveryCell_UnguardedVariantIsLast()
        {
            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var edges in row.Values)
                {
                    var unguarded = edges.Count(e => e.Guard == null);
                    Assert.True(unguarded <= 1, "безусловных вариантов больше одного");
                    Assert.True(
                        unguarded == 0 || edges[edges.Count - 1].Guard == null,
                        "безусловный вариант не последний");
                }
            }
        }

        /// <summary>Каноническая строка строки таблицы: шаг (на ступени Play — Step, для
        /// экранов до игры — Name), вид команды с целью (у ключей-префиксов — заполнитель),
        /// условие в квадратных скобках перед действием (у безусловного варианта скобок
        /// нет), исход.</summary>
        private static string RowLine(FlowState from, FlowKey key, FlowEdge edge)
        {
            var kind = key.Kind.ToString();
            if (key.Kind == CommandKind.Press && key.TargetId != null)
            {
                kind += ":" + TargetView(key.TargetId);
            }

            var action = edge.Guard == null ? edge.Action : "[" + edge.Guard + "] " + edge.Action;
            var line = Outcome(from) + " | " + kind + " | " + action + " -> " + Outcome(edge.To);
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

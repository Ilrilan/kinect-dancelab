// T111f4a: тесты ядра — копирование клеток экрана в шаги (specs/player/trial-pregame-states.md,
// «Механизм», пункт 2): на каждом шаге все ключи строки экрана; строка шага, объявленная
// семейством, заменяет клетку с тем же ключом только на этом шаге; ошибки сборки —
// неизвестный шаг, шаг у экрана без шагов, экран с шагами без строки; у экранов без шагов
// новых состояний нет; ступень Play — по-прежнему 14 состояний.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4a): разлив строк экранов в шаги (ExpandStepRows).</summary>
    public class PreGameStepRowsTests
    {
        /// <summary>Синтетическая таблица из клеток «состояние → ключ → строка».</summary>
        private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> Table(
            params (FlowState State, FlowKey Key, FlowEdge Edge)[] cells)
        {
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>();
            foreach (var cell in cells)
            {
                if (!table.TryGetValue(cell.State, out var row))
                {
                    row = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>();
                    table.Add(cell.State, row);
                }

                ((Dictionary<FlowKey, IReadOnlyList<FlowEdge>>)row).Add(cell.Key, new[] { cell.Edge });
            }

            return table;
        }

        /// <summary>(1) На настоящей таблице каждый шаг каждого экрана: все ключи строки
        /// экрана есть в строке шага; на экране без объявленных строк шагов семейством
        /// (PreGameSteps.HasDeclaredStepRows, T111f4b4: признак ставит AddStepRow) строка
        /// шага — точная копия (те же число и действия клеток); на экране с объявленными
        /// строками шагов клетки экрана заменены или дополнены клетками шагов, их сверяют
        /// тесты семейств.</summary>
        [Fact]
        public void RealTable_EveryStepRow_ContainsScreenRowKeys()
        {
            foreach (var pair in PreGameSteps.All)
            {
                var screen = FlowState.PreGame(pair.Key);
                var screenRow = PlayerFlow.Table[screen];
                var familySteps = PreGameSteps.HasDeclaredStepRows(pair.Key);
                foreach (var step in pair.Value)
                {
                    var stepRow = PlayerFlow.Table[PreGameSteps.State(pair.Key, step)];
                    if (!familySteps)
                    {
                        Assert.Equal(screenRow.Count, stepRow.Count);
                    }

                    foreach (var key in screenRow.Keys)
                    {
                        Assert.True(stepRow.ContainsKey(key), screen.Name + "." + step + ": нет ключа " + key);
                        if (!familySteps)
                        {
                            Assert.Equal(screenRow[key], stepRow[key]);
                        }
                    }
                }
            }
        }

        /// <summary>(2) Синтетическая таблица: клетка шага, объявленная семейством, заменяет
        /// клетку экрана с тем же ключом только на этом шаге; соседний шаг и строка экрана
        /// не тронуты; новый ключ шага добавлен только ему.</summary>
        [Fact]
        public void ExpandStepRows_StepRowReplacesCellOnlyOnThatStep()
        {
            var screen = FlowState.PreGame(PreGameScreen.Camera);
            var confirm = new FlowKey(CommandKind.Confirm, null);
            var cancel = new FlowKey(CommandKind.Cancel, null);
            var pressScreen = new FlowKey(CommandKind.Press, "Test.A");
            var main = PreGameSteps.State(PreGameScreen.Camera, "Main");
            var second = PreGameSteps.State(PreGameScreen.Camera, "Second");
            var pressExtra = new FlowKey(CommandKind.Press, "Test.MainExtra");
            var table = Table(
                (screen, confirm, new FlowEdge(null, FlowState.PreGame(PreGameScreen.Menu), "TestScreenConfirm")),
                (screen, cancel, new FlowEdge(null, FlowState.PreGame(PreGameScreen.Menu), "TestScreenCancel")),
                (screen, pressScreen, new FlowEdge(null, FlowState.PreGame(PreGameScreen.Records), "TestScreenPress")),
                (main, confirm, new FlowEdge(null, FlowState.PreGame(PreGameScreen.Records), "TestStepConfirm")),
                (main, pressExtra, new FlowEdge(null, second, "TestStepExtra")));

            // сборщик разливает строки всех экранов с шагами: остальным даём пустые строки
            foreach (var withSteps in PreGameSteps.All.Keys)
            {
                if (!table.ContainsKey(FlowState.PreGame(withSteps)))
                {
                    table.Add(
                        FlowState.PreGame(withSteps),
                        new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>());
                }
            }

            PlayerFlow.ExpandStepRows(table);

            // шаг Main: Confirm заменён клеткой шага, Cancel и Press экрана сохранены, новый ключ добавлен
            Assert.Equal(4, table[main].Count);
            Assert.Equal("TestStepConfirm", table[main][confirm][0].Action);
            Assert.Equal("TestScreenCancel", table[main][cancel][0].Action);
            Assert.Equal("TestScreenPress", table[main][pressScreen][0].Action);
            Assert.Equal("TestStepExtra", table[main][pressExtra][0].Action);

            // соседний шаг Second — точная копия строки экрана, чужой ключ Main не попал
            Assert.Equal(3, table[second].Count);
            Assert.Equal("TestScreenConfirm", table[second][confirm][0].Action);
            Assert.Equal("TestScreenPress", table[second][pressScreen][0].Action);
            Assert.False(table[second].ContainsKey(pressExtra));

            // строка экрана осталась как была
            Assert.Equal(3, table[screen].Count);
            Assert.Equal("TestScreenConfirm", table[screen][confirm][0].Action);
            Assert.Equal("TestScreenPress", table[screen][pressScreen][0].Action);
        }

        /// <summary>(3) Неизвестный шаг у экрана с шагами и шаг у экрана без шагов —
        /// InvalidOperationException с именем состояния.</summary>
        [Fact]
        public void ExpandStepRows_UnknownStepOrStepOnSteplessScreen_Throws()
        {
            var unknown = Table(
                (PreGameSteps.State(PreGameScreen.Camera, "Third"),
                    new FlowKey(CommandKind.Confirm, null),
                    new FlowEdge(null, FlowState.PreGame(PreGameScreen.Menu), "TestX")));
            var error = Assert.Throws<InvalidOperationException>(() => PlayerFlow.ExpandStepRows(unknown));
            Assert.Contains("PreGame.Camera.Third", error.Message, StringComparison.Ordinal);

            var stepless = Table(
                (PreGameSteps.State(PreGameScreen.Menu, "Main"),
                    new FlowKey(CommandKind.Confirm, null),
                    new FlowEdge(null, FlowState.PreGame(PreGameScreen.Menu), "TestX")));
            error = Assert.Throws<InvalidOperationException>(() => PlayerFlow.ExpandStepRows(stepless));
            Assert.Contains("PreGame.Menu.Main", error.Message, StringComparison.Ordinal);
        }

        /// <summary>(4) У экрана с шагами нет строки — InvalidOperationException с именем
        /// состояния.</summary>
        [Fact]
        public void ExpandStepRows_ScreenWithStepsWithoutRow_Throws()
        {
            var table = Table(
                (PreGameSteps.State(PreGameScreen.Camera, "Main"),
                    new FlowKey(CommandKind.Confirm, null),
                    new FlowEdge(null, FlowState.PreGame(PreGameScreen.Menu), "TestX")));

            var error = Assert.Throws<InvalidOperationException>(() => PlayerFlow.ExpandStepRows(table));

            Assert.Contains("PreGame.Camera", error.Message, StringComparison.Ordinal);
        }

        /// <summary>(5) На настоящей таблице: у экранов без шагов новых состояний нет;
        /// на ступени Play состояний ровно по числу шагов PlaySteps (числа раскладки ядра,
        /// 14, в имени факта не пишутся, T111f4b4).</summary>
        [Fact]
        public void RealTable_SteplessScreensHaveNoStepStates_PlayMatchesPlaySteps()
        {
            var stepless = 0;
            foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
            {
                if (PreGameSteps.Of(screen).Count > 0)
                {
                    continue;
                }

                stepless++;
                foreach (var state in PlayerFlow.Table.Keys)
                {
                    Assert.False(
                        state.Stage == Stage.PreGame && state.Screen == screen && !string.IsNullOrEmpty(state.Step),
                        "лишнее состояние: " + state.Name);
                }
            }

            // правило без числа (T111f4b4): экранов без шагов — все экраны перечисления
            // минус экраны с шагами
            Assert.Equal(Enum.GetValues(typeof(PreGameScreen)).Length - PreGameSteps.All.Count, stepless);

            var playStates = 0;
            foreach (var state in PlayerFlow.Table.Keys)
            {
                if (state.Stage == Stage.Play)
                {
                    playStates++;
                }
            }

            Assert.Equal(PlaySteps.All.Count, playStates);
        }

        /// <summary>(6) StepCell (T111f4b2): ключ (вид, цель) и варианты строк в порядке
        /// перечисления, каждый вариант — FlowEdge(Guard, To, Action); пустой список
        /// вариантов — ArgumentException.</summary>
        [Fact]
        public void StepCell_BuildsKeyAndVariantsInOrder()
        {
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            var records = FlowState.PreGame(PreGameScreen.Records);
            var cell = PlayerFlow.StepCell(
                CommandKind.Press,
                "Test.A",
                ("TestGuard", menu, "TestFirst"),
                (null, records, "TestSecond"));

            Assert.Equal(CommandKind.Press, cell.Key.Kind);
            Assert.Equal("Test.A", cell.Key.TargetId);
            Assert.Equal(2, cell.Value.Count);
            Assert.Equal("TestGuard", cell.Value[0].Guard);
            Assert.Equal(menu, cell.Value[0].To);
            Assert.Equal("TestFirst", cell.Value[0].Action);
            Assert.Null(cell.Value[1].Guard);
            Assert.Equal(records, cell.Value[1].To);
            Assert.Equal("TestSecond", cell.Value[1].Action);

            var plain = PlayerFlow.StepCell(CommandKind.Confirm, null, (null, menu, "TestOnly"));
            Assert.Equal(CommandKind.Confirm, plain.Key.Kind);
            Assert.Null(plain.Key.TargetId);
            Assert.Single(plain.Value);

            Assert.Throws<ArgumentException>(() => PlayerFlow.StepCell(CommandKind.Confirm, null));
        }

        /// <summary>(7) AddStepRow (T111f4b2): строка складывается целиком; повтор ключа
        /// в одной строке и повтор состояния — InvalidOperationException с именем
        /// состояния и ключа; ошибочная строка состояние не занимает.</summary>
        [Fact]
        public void AddStepRow_AddsRow_DuplicateKeyOrState_Throws()
        {
            var rows = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>();
            var main = PreGameSteps.State(PreGameScreen.Camera, "Main");
            var confirm = PlayerFlow.StepCell(CommandKind.Confirm, null, (null, FlowState.PreGame(PreGameScreen.Menu), "TestC"));
            var press = PlayerFlow.StepCell(CommandKind.Press, "Test.A", (null, FlowState.PreGame(PreGameScreen.Records), "TestP"));

            PlayerFlow.AddStepRow(rows, main, confirm, press);

            Assert.Equal(2, rows[main].Count);
            Assert.Equal("TestC", rows[main][confirm.Key][0].Action);
            Assert.Equal("TestP", rows[main][press.Key][0].Action);

            var second = PreGameSteps.State(PreGameScreen.Camera, "Second");
            var keyError = Assert.Throws<InvalidOperationException>(
                () => PlayerFlow.AddStepRow(rows, second, confirm, confirm));
            Assert.Contains(second.Name, keyError.Message, StringComparison.Ordinal);
            Assert.Contains("Confirm", keyError.Message, StringComparison.Ordinal);
            Assert.False(rows.ContainsKey(second), "ошибочная строка заняла состояние");

            var stateError = Assert.Throws<InvalidOperationException>(
                () => PlayerFlow.AddStepRow(rows, main, press));
            Assert.Contains(main.Name, stateError.Message, StringComparison.Ordinal);
        }
    }
}

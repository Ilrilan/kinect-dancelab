// T111f5d2a: тесты ядра — сборщик строк Press до игры: слияние двух наборов без правки
// входных словарей, ошибки повтора ключа с именами семейств, вливание ключа Press в строку
// экрана с Confirm и Cancel, создание строки для экрана без строк, помощник клетки Press.
// Наборы в тестах выдуманные: настоящие имена целей и строки приносят задачи семейств.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f5d2a): сборщик строк Press до игры и помощник клетки.</summary>
    public class PlayerFlowPreGameTests
    {
        private static readonly FlowState Styles = FlowState.PreGame(PreGameScreen.Styles);
        private static readonly FlowState Menu = FlowState.PreGame(PreGameScreen.Menu);

        /// <summary>Выдуманный набор семейства из клеток «экран → ключ → варианты».</summary>
        private static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> Family(
            params (FlowState Screen, FlowKey Key, IReadOnlyList<FlowEdge> Variants)[] cells)
        {
            var rows = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>();
            foreach (var cell in cells)
            {
                if (!rows.TryGetValue(cell.Screen, out var row))
                {
                    row = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>();
                    rows.Add(cell.Screen, row);
                }

                ((Dictionary<FlowKey, IReadOnlyList<FlowEdge>>)row).Add(cell.Key, cell.Variants);
            }

            return rows;
        }

        /// <summary>Строка экрана из одного ключа (для проверок MergeScreenRow).</summary>
        private static IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> SingleKeyRow(
            FlowKey key,
            IReadOnlyList<FlowEdge> variants)
        {
            return new Dictionary<FlowKey, IReadOnlyList<FlowEdge>> { [key] = variants };
        }

        /// <summary>(1) Сборщик сливает два набора в один и не меняет входные словари.</summary>
        [Fact]
        public void MergeFamilies_CombinesTwoSets_InputsUnchanged()
        {
            var keyA = new FlowKey(CommandKind.Press, "Test.A");
            var keyB = new FlowKey(CommandKind.Press, "Test.B");
            var first = Family(
                (Styles, keyA, new[] { new FlowEdge(null, FlowState.PreGame(PreGameScreen.Record), "TestActionA") }));
            var second = Family(
                (Styles, keyB, new[] { new FlowEdge(null, Menu, "TestActionB") }));

            var merged = PlayerFlow.MergePreGameFamilies(("Test1", first), ("Test2", second));

            Assert.Equal(2, merged[Styles].Count);
            Assert.True(merged[Styles].ContainsKey(keyA));
            Assert.True(merged[Styles].ContainsKey(keyB));
            Assert.True(first[Styles].Count == 1);
            Assert.True(second[Styles].Count == 1);
            Assert.True(first[Styles].ContainsKey(keyA));
            Assert.True(second[Styles].ContainsKey(keyB));
        }

        /// <summary>(2) Повтор ключа на одном экране — ошибка с именем экрана, ключа и
        /// обоих семейств.</summary>
        [Fact]
        public void MergeFamilies_DuplicateKey_NamesScreenKeyAndBothFamilies()
        {
            var key = new FlowKey(CommandKind.Press, "Test.Dup");
            var variants = new[] { new FlowEdge(null, Menu, "TestAction") };
            var first = Family((Styles, key, variants));
            var second = Family((Styles, key, variants));

            var error = Assert.Throws<InvalidOperationException>(
                () => PlayerFlow.MergePreGameFamilies(("Test1", first), ("Test2", second)));

            Assert.Contains(Styles.Name, error.Message, StringComparison.Ordinal);
            Assert.Contains("Test.Dup", error.Message, StringComparison.Ordinal);
            Assert.Contains("Test1", error.Message, StringComparison.Ordinal);
            Assert.Contains("Test2", error.Message, StringComparison.Ordinal);
        }

        /// <summary>(3) Слияние добавляет ключ Press к строке экрана с Confirm и Cancel,
        /// не трогая их и не меняя входную строку.</summary>
        [Fact]
        public void MergeScreenRow_AddsPressKey_KeepsConfirmAndCancel()
        {
            var confirm = new FlowKey(CommandKind.Confirm, null);
            var cancel = new FlowKey(CommandKind.Cancel, null);
            var existing = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
            {
                [confirm] = new[] { new FlowEdge(null, Menu, "TestYes") },
                [cancel] = new[] { new FlowEdge(null, Menu, "TestNo") },
            };
            var pressKey = new FlowKey(CommandKind.Press, "Test.X");
            var added = SingleKeyRow(
                pressKey,
                new[] { new FlowEdge(null, FlowState.PreGame(PreGameScreen.Record), "TestPress") });

            var merged = PlayerFlow.MergeScreenRow(Styles, existing, "TestScreens", added, "TestFamily");

            Assert.Equal(3, merged.Count);
            Assert.True(merged.ContainsKey(confirm));
            Assert.True(merged.ContainsKey(cancel));
            Assert.True(merged.ContainsKey(pressKey));
            Assert.Equal("TestYes", merged[confirm][0].Action);
            Assert.Equal("TestNo", merged[cancel][0].Action);
            Assert.True(existing.Count == 2);
        }

        /// <summary>(4) Слияние создаёт строку для экрана без строк (Menu).</summary>
        [Fact]
        public void MergeFamilies_CreatesRowForRowlessScreen()
        {
            var key = new FlowKey(CommandKind.Press, "Test.MenuButton");
            var family = Family((Menu, key, new[] { new FlowEdge(null, Styles, "TestFromMenu") }));

            var merged = PlayerFlow.MergePreGameFamilies(("Test1", family));

            Assert.True(merged.ContainsKey(Menu));
            Assert.True(merged[Menu].ContainsKey(key));
            Assert.Equal("TestFromMenu", merged[Menu][key][0].Action);
        }

        /// <summary>(5) Повтор ключа с существующим видом (Back) — ошибка с именами обоих
        /// семейств.</summary>
        [Fact]
        public void MergeScreenRow_DuplicateExistingKind_Throws()
        {
            var back = new FlowKey(CommandKind.Back, null);
            var existing = SingleKeyRow(back, new[] { new FlowEdge(null, Menu, "TestHeaderBack") });
            var added = SingleKeyRow(back, new[] { new FlowEdge(null, Styles, "TestDup") });

            var error = Assert.Throws<InvalidOperationException>(
                () => PlayerFlow.MergeScreenRow(Styles, existing, "TestScreens", added, "TestFamily"));

            Assert.Contains(Styles.Name, error.Message, StringComparison.Ordinal);
            Assert.Contains("TestScreens", error.Message, StringComparison.Ordinal);
            Assert.Contains("TestFamily", error.Message, StringComparison.Ordinal);
        }

        /// <summary>(6) Помощник клетки Press строит строку с именем действия и пустым
        /// условием; ключ клетки — (Press, цель).</summary>
        [Fact]
        public void PressCell_BuildsPressRowWithActionAndNullGuard()
        {
            var to = FlowState.PreGame(PreGameScreen.Camera);
            var cell = PlayerFlow.PressCell("Test.Button", to, "TestAction");

            Assert.Equal(new FlowKey(CommandKind.Press, "Test.Button"), cell.Key);
            var edge = Assert.Single(cell.Value);
            Assert.Null(edge.Guard);
            Assert.Equal("TestAction", edge.Action);
            Assert.Equal(to, edge.To);
        }

        /// <summary>(7) Помощник клетки Press с необязательным условием называет его.</summary>
        [Fact]
        public void PressCell_OptionalGuard_NamesCondition()
        {
            var cell = PlayerFlow.PressCell("Test.Guarded", Menu, "TestAction", "TestGuard");

            Assert.Equal("TestGuard", Assert.Single(cell.Value).Guard);
        }
    }
}

// T112s-b12-b (по ревью): тесты ядра единого поиска цели перехода FlowEdgeTarget на
// настоящей таблице PlayerFlow.Table: перегрузка без guard берёт первый вариант без guard,
// перегрузка с guard берёт вариант с названным guard; каждая ветвь ошибок покрыта:
// нет строки таблицы, нет клетки в строке, нет варианта без guard, нет варианта с guard.

using System;
using System.Linq;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    public class FlowEdgeTargetTests
    {
        private static FlowState Setup(string step) => FlowState.PreGame(PreGameScreen.SceneSetup, step);
        private static FlowKey SolvedCell => new FlowKey(CommandKind.SceneSolved, null);

        /// <summary>Перегрузка без guard: первый вариант без guard, цель равна To таблицы.</summary>
        [Fact]
        public void StepOf_ReturnsFirstUnguardedVariantTo()
        {
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            var key = new FlowKey(CommandKind.Press, Targets.SceneSetupRequested);

            var to = FlowEdgeTarget.StepOf(menu, key);

            Assert.Equal(PlayerFlow.Table[menu][key].First(edge => edge.Guard == null).To.Step, to);
        }

        /// <summary>Перегрузка с guard: вариант с названным guard, цель равна To таблицы.</summary>
        [Fact]
        public void StepOf_ReturnsGuardedVariantTo()
        {
            var to = FlowEdgeTarget.StepOf(Setup("Points"), SolvedCell, PreGameGuards.SceneSolvedPlace);

            Assert.Equal(PlayerFlow.Table[Setup("Points")][SolvedCell]
                .First(edge => edge.Guard == PreGameGuards.SceneSolvedPlace).To.Step, to);
        }

        /// <summary>Нет строки таблицы: ошибка называет строку (обе перегрузки).</summary>
        [Fact]
        public void StepOf_MissingRow_ThrowsWithRowName()
        {
            var missing = FlowState.PreGame(PreGameScreen.Scene3d, "NoScreen");

            var plain = Assert.Throws<InvalidOperationException>(() => FlowEdgeTarget.StepOf(missing, SolvedCell));
            Assert.Contains("строки таблицы нет", plain.Message);
            Assert.Contains(missing.Name, plain.Message);

            var guarded = Assert.Throws<InvalidOperationException>(() => FlowEdgeTarget.StepOf(missing, SolvedCell, PreGameGuards.SceneSolvedPlace));
            Assert.Contains("строки таблицы нет", guarded.Message);
        }

        /// <summary>Нет клетки в строке: ошибка называет строку и клетку (обе перегрузки).</summary>
        [Fact]
        public void StepOf_MissingCell_ThrowsWithCellName()
        {
            var from = Setup("Diagonal"); // клетки SceneSolved на шаге Diagonal нет

            var plain = Assert.Throws<InvalidOperationException>(() => FlowEdgeTarget.StepOf(from, SolvedCell));
            Assert.Contains("строки таблицы нет", plain.Message);
            Assert.Contains("(SceneSolved", plain.Message);

            var guarded = Assert.Throws<InvalidOperationException>(() => FlowEdgeTarget.StepOf(from, SolvedCell, PreGameGuards.SceneSolvedPlace));
            Assert.Contains("строки таблицы нет", guarded.Message);
        }

        /// <summary>Без-guard вариантов нет (все под guard): перегрузка без guard даёт ошибку
        /// с именем строки и клетки, не берёт вариант молча.</summary>
        [Fact]
        public void StepOf_NoUnguardedVariant_Throws()
        {
            var ex = Assert.Throws<InvalidOperationException>(() => FlowEdgeTarget.StepOf(Setup("Points"), new FlowKey(CommandKind.Elapsed, null)));

            Assert.Contains("варианта без guard в строке нет", ex.Message);
            Assert.Contains("(Elapsed", ex.Message);
        }

        /// <summary>Варианта с названным guard нет: перегрузка с guard даёт ошибку с именами
        /// строки, клетки и guard.</summary>
        [Fact]
        public void StepOf_NoVariantWithGuard_ThrowsWithGuardName()
        {
            var ex = Assert.Throws<InvalidOperationException>(() => FlowEdgeTarget.StepOf(Setup("Points"), SolvedCell, "НетТакогоGuard"));

            Assert.Contains("варианта с guard в строке нет", ex.Message);
            Assert.Contains("(SceneSolved", ex.Message);
            Assert.Contains("НетТакогоGuard", ex.Message);
        }
    }
}

// T111f4c: тесты ядра — шаги экрана SceneParams в таблице переходов (specs/player/
// trial-pregame-states.md, «Параметры сцены (экран SceneParams)»): кнопки полосы ушли
// из строки экрана на шаги NoScene, Diagonal и Height; вход на экран двухвариантный
// (сцены нет — NoScene, иначе Diagonal); Cancel и Back остались в строке экрана.

using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4c): шаги NoScene, Diagonal и Height «Параметров сцены».</summary>
    public class PlayerFlowPreGameSceneParamsStepRowsTests
    {
        private static readonly FlowState Menu = FlowState.PreGame(PreGameScreen.Menu);
        private static readonly FlowState SceneParams = FlowState.PreGame(PreGameScreen.SceneParams);
        private static readonly FlowState SetupDiagonal = PreGameSteps.State(PreGameScreen.SceneSetup, "Diagonal");

        /// <summary>Шаг «Параметров сцены» по имени.</summary>
        private static FlowState Step(string step)
        {
            return PreGameSteps.State(PreGameScreen.SceneParams, step);
        }

        /// <summary>Единственный вариант клетки шага: вид, цель (для Press).</summary>
        private static FlowEdge SingleEdge(FlowState step, CommandKind kind, string? target)
        {
            return Assert.Single(PlayerFlow.Table[step][new FlowKey(kind, target)]);
        }

        /// <summary>(1) Шаг NoScene: Confirm и Press SceneSetup.Requested ведут на шаг
        /// Diagonal настройки сцены действием SceneSetup.Requested.</summary>
        [Fact]
        public void NoSceneStep_ConfirmAndRequested_LeadToSetupDiagonal()
        {
            var press = SingleEdge(Step("NoScene"), CommandKind.Press, Targets.SceneSetupRequested);
            Assert.Equal(SetupDiagonal, press.To);
            Assert.Equal(Targets.SceneSetupRequested, press.Action);
            Assert.Null(press.Guard);

            var confirm = SingleEdge(Step("NoScene"), CommandKind.Confirm, null);
            Assert.Equal(SetupDiagonal, confirm.To);
            Assert.Equal(Targets.SceneSetupRequested, confirm.Action);
            Assert.Null(confirm.Guard);
        }

        /// <summary>(2) Шаг Diagonal: SceneParams.Height ведёт на шаг Height; ступень
        /// диагонали и «Сохранить» остаются на шаге Diagonal.</summary>
        [Fact]
        public void DiagonalStep_HeightLeadsToHeight_OthersStay()
        {
            var height = SingleEdge(Step("Diagonal"), CommandKind.Press, Targets.SceneParamsHeight);
            Assert.Equal(Step("Height"), height.To);
            Assert.Equal(Targets.SceneParamsHeight, height.Action);
            Assert.Null(height.Guard);

            foreach (var target in new[] { Targets.SceneParamsDiagonalStepPrefix, Targets.SceneParamsSave })
            {
                var edge = SingleEdge(Step("Diagonal"), CommandKind.Press, target);
                Assert.Equal(Step("Diagonal"), edge.To);
                Assert.Equal(target, edge.Action);
                Assert.Null(edge.Guard);
            }
        }

        /// <summary>(3) Шаг Height: SceneParams.DiagonalMode ведёт на шаг Diagonal; три
        /// кнопки высоты и «Сохранить» остаются на шаге Height.</summary>
        [Fact]
        public void HeightStep_DiagonalModeLeadsToDiagonal_OthersStay()
        {
            var diagonalMode = SingleEdge(Step("Height"), CommandKind.Press, Targets.SceneParamsDiagonalMode);
            Assert.Equal(Step("Diagonal"), diagonalMode.To);
            Assert.Equal(Targets.SceneParamsDiagonalMode, diagonalMode.Action);
            Assert.Null(diagonalMode.Guard);

            foreach (var target in new[] { Targets.SceneParamsHeightDown, Targets.SceneParamsHeightUp, Targets.SceneParamsHeightBySensor, Targets.SceneParamsSave })
            {
                var edge = SingleEdge(Step("Height"), CommandKind.Press, target);
                Assert.Equal(Step("Height"), edge.To);
                Assert.Equal(target, edge.Action);
                Assert.Null(edge.Guard);
            }
        }

        /// <summary>(4) На шагах Diagonal и Height клеток Confirm и SceneSetup.Requested
        /// нет.</summary>
        [Fact]
        public void DiagonalAndHeight_HaveNoConfirmAndRequested()
        {
            foreach (var step in new[] { Step("Diagonal"), Step("Height") })
            {
                var row = PlayerFlow.Table[step];
                Assert.False(row.ContainsKey(new FlowKey(CommandKind.Confirm, null)), step.Name + ": Confirm");
                Assert.False(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.SceneSetupRequested)), step.Name + ": SceneSetup.Requested");
            }
        }

        /// <summary>(5) Клетка входа меню двухвариантная и по порядку: вариант с условием
        /// SceneParamsNoScene ведёт на шаг NoScene, безусловный — на Diagonal; действие
        /// обоих вариантов — цель клетки.</summary>
        [Fact]
        public void MenuEntry_HasTwoVariants_InOrder()
        {
            var variants = PlayerFlow.Table[Menu][new FlowKey(CommandKind.Press, Targets.SceneParamsOpen)];
            Assert.Equal(2, variants.Count);

            Assert.Equal(PreGameGuards.SceneParamsNoScene, variants[0].Guard);
            Assert.Equal(Step("NoScene"), variants[0].To);
            Assert.Equal(Targets.SceneParamsOpen, variants[0].Action);

            Assert.Null(variants[1].Guard);
            Assert.Equal(Step("Diagonal"), variants[1].To);
            Assert.Equal(Targets.SceneParamsOpen, variants[1].Action);
        }

        /// <summary>(6) Строка экрана SceneParams: Cancel и Back ведут на Menu действиями
        /// ShowMenu и HeaderBack; Confirm в строке экрана нет (мост Confirm снят).</summary>
        [Fact]
        public void ScreenRow_CancelAndBack_LeadToMenu()
        {
            var cancel = Assert.Single(PlayerFlow.Table[SceneParams][new FlowKey(CommandKind.Cancel, null)]);
            Assert.Equal(Menu, cancel.To);
            Assert.Equal("ShowMenu", cancel.Action);

            var back = Assert.Single(PlayerFlow.Table[SceneParams][new FlowKey(CommandKind.Back, null)]);
            Assert.Equal(Menu, back.To);
            Assert.Equal("HeaderBack", back.Action);

            Assert.False(PlayerFlow.Table[SceneParams].ContainsKey(new FlowKey(CommandKind.Confirm, null)), "Confirm в строке экрана");
        }
    }
}

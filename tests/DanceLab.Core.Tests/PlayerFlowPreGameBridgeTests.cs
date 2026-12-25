// T111f4k1, T111f4k2: клетки пути входа вдвоём строки экрана Login ведут строками
// с условиями, теми же, что на шаге Duo; строка экрана с мостами LegacyHeadYes и
// LegacyHeadNo снята (T111f4k2), пометки Bridge и строки Legacy… в таблице нет — это
// держит FlowTests.Bridges (факты 4, 5 и «помеченные строки» удалены вместе с ними).
// Camera.Pick: ведёт на карточку записи и не мост.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, таблица Press до игры (T111f5d2a4, T111f4k1): строки входа вдвоём.</summary>
    public class PlayerFlowPreGameBridgeTests
    {
        /// <summary>(а) Строка экрана Login, «Играть вдвоём» (T111f4k1): четыре варианта
        /// с условиями в порядке таблицы (TutorialDue, SceneCheckNoScreen, SceneCheckWanted,
        /// без условия — меню), действие DuoPlay.</summary>
        [Fact]
        public void LoginRow_DuoPlay_FourGuardedVariants()
        {
            var edges = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Login)][
                new FlowKey(CommandKind.Press, Targets.DuoPlay)];

            Assert.Equal(4, edges.Count);
            Assert.Equal(PreGameGuards.TutorialDue, edges[0].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Tutorial, "Point"), edges[0].To);
            Assert.Equal(PreGameGuards.SceneCheckNoScreen, edges[1].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.SceneCheck, "NoScreen"), edges[1].To);
            Assert.Equal(PreGameGuards.SceneCheckWanted, edges[2].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.SceneCheck, "Point1"), edges[2].To);
            Assert.Null(edges[3].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), edges[3].To);
            Assert.All(edges, e => Assert.Equal(Targets.DuoPlay, e.Action));
        }

        /// <summary>(б) Та же строка, «Войти одному» (T111f4k1): четыре варианта в порядке
        /// таблицы с условиями места (DuoSoloTutorialDue, DuoSoloSceneCheckNoScreen,
        /// DuoSoloSceneCheckWanted, без условия — меню), действие DuoSoloPrefix.</summary>
        [Fact]
        public void LoginRow_DuoSoloPrefix_FourGuardedVariants()
        {
            var edges = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Login)][
                new FlowKey(CommandKind.Press, Targets.DuoSoloPrefix)];

            Assert.Equal(4, edges.Count);
            Assert.Equal(PreGameGuards.DuoSoloTutorialDue, edges[0].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Tutorial, "Point"), edges[0].To);
            Assert.Equal(PreGameGuards.DuoSoloSceneCheckNoScreen, edges[1].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.SceneCheck, "NoScreen"), edges[1].To);
            Assert.Equal(PreGameGuards.DuoSoloSceneCheckWanted, edges[2].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.SceneCheck, "Point1"), edges[2].To);
            Assert.Null(edges[3].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), edges[3].To);
            Assert.All(edges, e => Assert.Equal(Targets.DuoSoloPrefix, e.Action));
        }

        /// <summary>(в) Клетки строки экрана и клетки шага Duo на тех же целях равны
        /// вариант в вариант (T111f4k1: одна пара списков вариантов на обе строки).</summary>
        [Fact]
        public void LoginRow_MatchesDuoStepCells_VariantByVariant()
        {
            var screenRow = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Login)];
            var duoRow = PlayerFlow.Table[PreGameSteps.State(PreGameScreen.Login, "Duo")];

            Assert.Equal(
                duoRow[new FlowKey(CommandKind.Press, Targets.DuoPlay)],
                screenRow[new FlowKey(CommandKind.Press, Targets.DuoPlay)]);
            Assert.Equal(
                duoRow[new FlowKey(CommandKind.Press, Targets.DuoSoloPrefix)],
                screenRow[new FlowKey(CommandKind.Press, Targets.DuoSoloPrefix)]);
        }

        /// <summary>(3) Camera.Pick: — явный экран Record (PickCardViewAndClose безусловно
        /// зовёт Show(Record), T111f5d2a4).</summary>
        [Fact]
        public void CameraPick_LeadsToRecord()
        {
            var edges = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Camera)][
                new FlowKey(CommandKind.Press, Targets.CameraPickPrefix)];
            var edge = Assert.Single(edges);

            Assert.Equal(FlowState.PreGame(PreGameScreen.Record), edge.To);
            Assert.Equal(Targets.CameraPickPrefix, edge.Action);
        }
    }
}

// T111f4 (часть e): тесты ядра — строки шагов быстрой проверки (specs/player/trial-pregame-states.md,
// «Быстрая проверка (экран SceneCheck)»): построчно по таблице контракта — условия, цели
// с шагом, действия, порядок вариантов точки 3; строка экрана без Confirm и
// Press SceneSetup.Requested, «Позже» — обычная клетка Press (без пометки моста) в меню,
// Back ведёт в меню на всех шагах.

namespace DanceLab.Core.Tests
{
    using System.Collections.Generic;
    using DanceLab.Core.Flow;
    using Xunit;

    /// <summary>Ядро, Flow (T111f4, часть e): строки шагов SceneCheck и строка экрана.</summary>
    public class PlayerFlowPreGameSceneCheckStepRowsTests
    {
        private static FlowState Step(string step)
        {
            return PreGameSteps.State(PreGameScreen.SceneCheck, step);
        }

        private static FlowState SetupDiagonal()
        {
            return PreGameSteps.State(PreGameScreen.SceneSetup, "Diagonal");
        }

        private static FlowState Menu => FlowState.PreGame(PreGameScreen.Menu);

        private static IReadOnlyList<FlowEdge> Edges(FlowState state, CommandKind kind, string? target = null)
        {
            return PlayerFlow.Table[state][new FlowKey(kind, target)];
        }

        /// <summary>(1) NoScreen (T111f4, часть e): Confirm и «Настроить сцену» ведут
        /// на шаг Diagonal настройки с действием SceneSetup.Requested, покачивание
        /// (Cancel) ведёт в меню с действием SceneCheck.Skipped.</summary>
        [Fact]
        public void NoScreen_OpenSetupOrSkipToMenu()
        {
            var confirm = Assert.Single(Edges(Step("NoScreen"), CommandKind.Confirm));
            Assert.Null(confirm.Guard);
            Assert.Equal(SetupDiagonal(), confirm.To);
            Assert.Equal(Targets.SceneSetupRequested, confirm.Action);

            var press = Assert.Single(Edges(Step("NoScreen"), CommandKind.Press, Targets.SceneSetupRequested));
            Assert.Equal(SetupDiagonal(), press.To);
            Assert.Equal(Targets.SceneSetupRequested, press.Action);

            var cancel = Assert.Single(Edges(Step("NoScreen"), CommandKind.Cancel));
            Assert.Equal(Menu, cancel.To);
            Assert.Equal(Targets.SceneCheckSkipped, cancel.Action);
        }

        /// <summary>(2) Point1 и Point2 (T111f4, часть e): событие точки ведёт на
        /// следующий шаг с действием SceneCheck.PointTaken.</summary>
        [Fact]
        public void Point1AndPoint2_EventLeadsToNextStep()
        {
            var first = Assert.Single(Edges(Step("Point1"), CommandKind.SceneCheckPoint));
            Assert.Null(first.Guard);
            Assert.Equal(Step("Point2"), first.To);
            Assert.Equal(Targets.SceneCheckPointTaken, first.Action);

            var second = Assert.Single(Edges(Step("Point2"), CommandKind.SceneCheckPoint));
            Assert.Equal(Step("Point3"), second.To);
            Assert.Equal(Targets.SceneCheckPointTaken, second.Action);
        }

        /// <summary>(3) Point3 (T111f4, часть e): два варианта в порядке таблицы —
        /// с условием SceneCheckPassed на Done с действием SceneCheck.Passed, без
        /// условия на Failed с действием SceneCheck.Failed.</summary>
        [Fact]
        public void Point3_GuardedPassedThenFailed()
        {
            var edges = Edges(Step("Point3"), CommandKind.SceneCheckPoint);
            Assert.Equal(2, edges.Count);

            Assert.Equal(PreGameGuards.SceneCheckPassed, edges[0].Guard);
            Assert.Equal(Step("Done"), edges[0].To);
            Assert.Equal(Targets.SceneCheckPassed, edges[0].Action);

            Assert.Null(edges[1].Guard);
            Assert.Equal(Step("Failed"), edges[1].To);
            Assert.Equal(Targets.SceneCheckFailed, edges[1].Action);
        }

        /// <summary>(4) Failed (T111f4, часть e): Confirm, Cancel и «Настроить сцену»
        /// ведут как на NoScreen.</summary>
        [Fact]
        public void Failed_OpenSetupOrSkipToMenu()
        {
            var confirm = Assert.Single(Edges(Step("Failed"), CommandKind.Confirm));
            Assert.Equal(SetupDiagonal(), confirm.To);
            Assert.Equal(Targets.SceneSetupRequested, confirm.Action);

            var press = Assert.Single(Edges(Step("Failed"), CommandKind.Press, Targets.SceneSetupRequested));
            Assert.Equal(SetupDiagonal(), press.To);
            Assert.Equal(Targets.SceneSetupRequested, press.Action);

            var cancel = Assert.Single(Edges(Step("Failed"), CommandKind.Cancel));
            Assert.Equal(Menu, cancel.To);
            Assert.Equal(Targets.SceneCheckSkipped, cancel.Action);
        }

        /// <summary>(5) Done (T111f4, часть e): событие Elapsed часов ведёт в меню
        /// с действием SceneCheck.Skipped.</summary>
        [Fact]
        public void Done_ElapsedLeadsToMenu()
        {
            var elapsed = Assert.Single(Edges(Step("Done"), CommandKind.Elapsed));
            Assert.Null(elapsed.Guard);
            Assert.Equal(Menu, elapsed.To);
            Assert.Equal(Targets.SceneCheckSkipped, elapsed.Action);
        }

        /// <summary>(6) Строка экрана (T111f4, часть e): Confirm и Press
        /// SceneSetup.Requested нет, «Позже» — обычная клетка Press (моста нет) в меню,
        /// Back ведёт в меню.</summary>
        [Fact]
        public void ScreenRow_OnlyLaterAndBack_NoBridges()
        {
            var screen = FlowState.PreGame(PreGameScreen.SceneCheck);
            var row = PlayerFlow.Table[screen];
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Confirm, null)));
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Cancel, null)));
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.SceneSetupRequested)));

            var later = Assert.Single(row[new FlowKey(CommandKind.Press, Targets.SceneCheckSkipped)]);
            Assert.False(later.Bridge);
            Assert.Null(later.Guard);
            Assert.Equal(Menu, later.To);
            Assert.Equal(Targets.SceneCheckSkipped, later.Action);

            var back = Assert.Single(row[new FlowKey(CommandKind.Back, null)]);
            Assert.Equal(Menu, back.To);
            Assert.Equal("HeaderBack", back.Action);
        }

        /// <summary>(7) Строка экрана копируется в шаги (ExpandStepRows): «Позже»
        /// и Back есть на каждом из шести шагов.</summary>
        [Fact]
        public void ScreenRow_CopiedIntoEveryStep()
        {
            foreach (var step in PreGameSteps.SceneCheckSteps)
            {
                var row = PlayerFlow.Table[Step(step)];
                Assert.True(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.SceneCheckSkipped)), step);
                Assert.True(row.ContainsKey(new FlowKey(CommandKind.Back, null)), step);
            }
        }
    }
}

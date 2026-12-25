// T111f4f (часть b): тесты ядра — клетки событий строк шагов обучения
// (specs/player/trial-pregame-states.md, «Обучение», разделы «Условия» и «Действия»):
// на Point клетка Elapsed (5 вариантов: TutorialNextNod -> Nod, TutorialNextSideArm ->
// SideArm, TutorialNextFoot -> Foot, TutorialNextHold -> Hold, без условия -> Shake),
// на Nod, SideArm, Foot и Hold клетки TutorialStepDone (варианты до безусловного
// Shake), на Stop клетка StopPoseFired с теми же тремя вариантами, что у «Пропустить»
// (сцена без экрана, сцена с экраном, без условия меню; вариант TutorialDue снят
// поправкой контракта); действие вариантов шага Tutorial.Step, у StopPoseFired —
// Tutorial.Finish. На Shake клетки события нет: покачивание («нет») ведёт строкой
// Cancel.

using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4f, часть b): клетки событий строк шагов обучения.</summary>
    public class PlayerFlowPreGameTutorialEventRowsTests
    {
        private static FlowState Step(string step)
        {
            return PreGameSteps.State(PreGameScreen.Tutorial, step);
        }

        /// <summary>Клетка события шага: ключ (kind, без цели), варианты в порядке
        /// таблицы — условие, цель-состояние, действие.</summary>
        private static void AssertCell(string step, CommandKind kind,
            params (string? Guard, FlowState To, string Action)[] expected)
        {
            var edges = PlayerFlow.Table[Step(step)][new FlowKey(kind, null)];
            Assert.Equal(expected.Length, edges.Count);
            for (var i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i].Guard, edges[i].Guard);
                Assert.Equal(expected[i].To, edges[i].To);
                Assert.Equal(expected[i].Action, edges[i].Action);
            }
        }

        /// <summary>(1) Строка Point: клетка Elapsed, пять вариантов в порядке таблицы,
        /// действие Tutorial.Step.</summary>
        [Fact]
        public void PointRow_Elapsed_MatchesContractOrder()
        {
            AssertCell("Point", CommandKind.Elapsed,
                (PreGameGuards.TutorialNextNod, Step("Nod"), Targets.TutorialStep),
                (PreGameGuards.TutorialNextSideArm, Step("SideArm"), Targets.TutorialStep),
                (PreGameGuards.TutorialNextFoot, Step("Foot"), Targets.TutorialStep),
                (PreGameGuards.TutorialNextHold, Step("Hold"), Targets.TutorialStep),
                (null, Step("Shake"), Targets.TutorialStep));
        }

        /// <summary>(2) Строка Nod: клетка TutorialStepDone, четыре варианта в порядке
        /// таблицы, действие Tutorial.Step.</summary>
        [Fact]
        public void NodRow_TutorialStepDone_MatchesContractOrder()
        {
            AssertCell("Nod", CommandKind.TutorialStepDone,
                (PreGameGuards.TutorialNextSideArm, Step("SideArm"), Targets.TutorialStep),
                (PreGameGuards.TutorialNextFoot, Step("Foot"), Targets.TutorialStep),
                (PreGameGuards.TutorialNextHold, Step("Hold"), Targets.TutorialStep),
                (null, Step("Shake"), Targets.TutorialStep));
        }

        /// <summary>(3) Строка SideArm: клетка TutorialStepDone, три варианта.</summary>
        [Fact]
        public void SideArmRow_TutorialStepDone_MatchesContractOrder()
        {
            AssertCell("SideArm", CommandKind.TutorialStepDone,
                (PreGameGuards.TutorialNextFoot, Step("Foot"), Targets.TutorialStep),
                (PreGameGuards.TutorialNextHold, Step("Hold"), Targets.TutorialStep),
                (null, Step("Shake"), Targets.TutorialStep));
        }

        /// <summary>(4) Строка Foot: клетка TutorialStepDone, два варианта.</summary>
        [Fact]
        public void FootRow_TutorialStepDone_MatchesContractOrder()
        {
            AssertCell("Foot", CommandKind.TutorialStepDone,
                (PreGameGuards.TutorialNextHold, Step("Hold"), Targets.TutorialStep),
                (null, Step("Shake"), Targets.TutorialStep));
        }

        /// <summary>(5) Строка Hold: клетка TutorialStepDone, один безусловный вариант
        /// в Shake.</summary>
        [Fact]
        public void HoldRow_TutorialStepDone_LeadsToShakeUnconditionally()
        {
            AssertCell("Hold", CommandKind.TutorialStepDone,
                (null, Step("Shake"), Targets.TutorialStep));
        }

        /// <summary>(6) Строка Stop: клетка StopPoseFired с теми же тремя вариантами,
        /// что у «Пропустить», в том же порядке; действие вариантов — Tutorial.Finish.</summary>
        [Fact]
        public void StopRow_StopPoseFired_MatchesSkipVariants()
        {
            AssertCell("Stop", CommandKind.StopPoseFired,
                (PreGameGuards.SceneCheckNoScreen, PreGameSteps.State(PreGameScreen.SceneCheck, "NoScreen"), Targets.TutorialFinish),
                (PreGameGuards.SceneCheckWanted, PreGameSteps.State(PreGameScreen.SceneCheck, "Point1"), Targets.TutorialFinish),
                (null, FlowState.PreGame(PreGameScreen.Menu), Targets.TutorialFinish));
        }

        /// <summary>(7) Строка Shake клетки событий шага не получает: Elapsed и
        /// TutorialStepDone в ней отсутствуют, покачивание ведёт строкой Cancel.</summary>
        [Fact]
        public void ShakeRow_HasNoStepEventCells()
        {
            var row = PlayerFlow.Table[Step("Shake")];
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Elapsed, null)));
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.TutorialStepDone, null)));
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.StopPoseFired, null)));
        }
    }
}

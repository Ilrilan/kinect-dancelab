// T111f4f (часть a), шаг 2b: тесты ядра — строки шагов обучения
// (specs/player/trial-pregame-states.md, «Обучение»): на каждом из семи шагов клетка
// Press Tutorial.Skip с тремя вариантами в порядке таблицы (SceneCheckNoScreen ->
// SceneCheck.NoScreen; SceneCheckWanted -> SceneCheck.Point1; без условия -> Menu),
// у всех действие Tutorial.Finish; вариант с TutorialDue снят поправкой контракта
// (T111f4f): обучение только что пройдено или пропущено, заново не открывается;
// на шаге Shake ещё Cancel -> шаг Stop с действием Tutorial.Step, на остальных шагах
// Cancel нет; строка экрана Tutorial без Cancel и Tutorial.Skip, с Back
// (Menu, HeaderBack); клетка Tutorial.Open строки Menu ведёт в состояние шага
// Tutorial.Point.

using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4f): строки шагов обучения.</summary>
    public class PlayerFlowPreGameTutorialStepRowsTests
    {
        private static readonly string[] Steps =
            { "Point", "Nod", "SideArm", "Foot", "Hold", "Shake", "Stop" };

        private static FlowState Step(string step)
        {
            return PreGameSteps.State(PreGameScreen.Tutorial, step);
        }

        /// <summary>Ожидаемые варианты клетки Press Tutorial.Skip в порядке таблицы:
        /// условие, цель-состояние, действие — буквально по контракту.</summary>
        private static (string? Guard, FlowState To, string Action)[] ExpectedSkipVariants()
        {
            return new (string?, FlowState, string)[]
            {
                (PreGameGuards.SceneCheckNoScreen, PreGameSteps.State(PreGameScreen.SceneCheck, "NoScreen"), Targets.TutorialFinish),
                (PreGameGuards.SceneCheckWanted, PreGameSteps.State(PreGameScreen.SceneCheck, "Point1"), Targets.TutorialFinish),
                (null, FlowState.PreGame(PreGameScreen.Menu), Targets.TutorialFinish),
            };
        }

        /// <summary>(1) На каждом шаге у клетки Press Tutorial.Skip ровно четыре
        /// варианта в порядке таблицы.</summary>
        [Fact]
        public void SkipCell_OnEveryStep_MatchesContractOrder()
        {
            var expected = ExpectedSkipVariants();
            foreach (var step in Steps)
            {
                var key = new FlowKey(CommandKind.Press, Targets.TutorialSkip);
                Assert.True(PlayerFlow.Table[Step(step)].ContainsKey(key), step);
                var edges = PlayerFlow.Table[Step(step)][key];
                Assert.Equal(expected.Length, edges.Count);
                for (var i = 0; i < expected.Length; i++)
                {
                    Assert.Equal(expected[i].Guard, edges[i].Guard);
                    Assert.Equal(expected[i].To, edges[i].To);
                    Assert.Equal(expected[i].Action, edges[i].Action);
                }
            }
        }

        /// <summary>(2) Cancel есть только на шаге Shake и ведёт в шаг Stop с
        /// действием Tutorial.Step.</summary>
        [Fact]
        public void CancelCell_OnlyOnShake_LeadsToStopWithStepAction()
        {
            var cancel = new FlowKey(CommandKind.Cancel, null);
            foreach (var step in Steps)
            {
                var has = PlayerFlow.Table[Step(step)].ContainsKey(cancel);
                if (step != "Shake")
                {
                    Assert.False(has, step);
                    continue;
                }

                Assert.True(has, step);
                var edge = Assert.Single(PlayerFlow.Table[Step(step)][cancel]);
                Assert.Null(edge.Guard);
                Assert.Equal(Step("Stop"), edge.To);
                Assert.Equal(Targets.TutorialStep, edge.Action);
            }
        }

        /// <summary>(3) Строка экрана Tutorial: без Cancel и Tutorial.Skip; Back ведёт
        /// в Menu с действием HeaderBack.</summary>
        [Fact]
        public void ScreenRow_HasBack_NoCancelNoSkip()
        {
            var row = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Tutorial)];
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Cancel, null)));
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.TutorialSkip)));
            var back = Assert.Single(row[new FlowKey(CommandKind.Back, null)]);
            Assert.Null(back.Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), back.To);
            Assert.Equal("HeaderBack", back.Action);
        }

        /// <summary>(4) Клетка Tutorial.Open строки Menu ведёт в состояние шага
        /// Tutorial.Point.</summary>
        [Fact]
        public void MenuOpenCell_LeadsToTutorialPointStepState()
        {
            var row = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Menu)];
            var key = new FlowKey(CommandKind.Press, Targets.TutorialOpen);
            Assert.True(row.ContainsKey(key));
            var edge = Assert.Single(row[key]);
            Assert.Null(edge.Guard);
            Assert.Equal(Step("Point"), edge.To);
            Assert.Equal(Targets.TutorialOpen, edge.Action);
        }
    }
}

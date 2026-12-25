// T111f4d (часть b1): тесты ядра — строки событий часов настройки сцены
// (specs/player/trial-pregame-states.md, «Настройка сцены», три строки Elapsed):
// таблица построчно для каждой строки (вид, условие, цель-состояние, действие);
// у клетки Elapsed шага Points ровно один вариант с условием SceneSetupPauseOver.
// Проверка по собранной таблице PlayerFlow.Table.

using System;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4d, часть b1): строки событий часов настройки сцены.</summary>
    public class PlayerFlowPreGameSceneSetupEventRowsTests
    {
        private static FlowState Step(string step)
        {
            return PreGameSteps.State(PreGameScreen.SceneSetup, step);
        }

        /// <summary>Ожидаемые строки Elapsed: шаг, условие, цель-состояние, действие —
        /// буквально по таблице контракта.</summary>
        private static (string Step, string? Guard, FlowState To, string Action)[] ExpectedRows()
        {
            return new (string, string?, FlowState, string)[]
            {
                ("Place", null, Step("Points"), Targets.SceneSetupPoints),
                ("Points", PreGameGuards.SceneSetupPauseOver, Step("Place"), Targets.SceneSetupSecondRound),
                ("Done", null, FlowState.PreGame(PreGameScreen.Menu), Targets.SceneSetupFinish),
            };
        }

        /// <summary>(1) Каждая строка Elapsed построчно: у клетки ровно один вариант,
        /// условие, цель-состояние и действие совпадают с таблицей.</summary>
        [Fact]
        public void ElapsedRows_EveryRow_MatchesContractTable()
        {
            foreach (var (step, guard, to, action) in ExpectedRows())
            {
                var key = new FlowKey(CommandKind.Elapsed, null);
                Assert.True(PlayerFlow.Table[Step(step)].ContainsKey(key), step);
                var edge = Assert.Single(PlayerFlow.Table[Step(step)][key]);
                Assert.Equal(guard, edge.Guard);
                Assert.Equal(to, edge.To);
                Assert.Equal(action, edge.Action);
            }
        }

        /// <summary>(2) У клетки Elapsed шага Points ровно один вариант и его условие —
        /// SceneSetupPauseOver (пауза круга), условие зарегистрировано.</summary>
        [Fact]
        public void PointsElapsedCell_SingleVariant_WithPauseOverGuard()
        {
            var edges = PlayerFlow.Table[Step("Points")][new FlowKey(CommandKind.Elapsed, null)];

            var edge = Assert.Single(edges);
            Assert.Equal(PreGameGuards.SceneSetupPauseOver, edge.Guard);
            Assert.Contains(PreGameGuards.SceneSetupPauseOver, PlayerFlow.Guards);
        }
    }
}

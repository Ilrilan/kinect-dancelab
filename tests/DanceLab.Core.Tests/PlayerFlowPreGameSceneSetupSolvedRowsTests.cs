// T111f4d (часть b2): тесты ядра — строки исходов решателя на шаге Points настройки
// сцены (specs/player/trial-pregame-states.md, «Настройка сцены», пять строк SceneSolved):
// таблица построчно (вид, условие, цель-состояние, действие); у клетки SceneSolved шага
// Points ровно пять вариантов в порядке таблицы, у каждого своё условие; условия
// зарегистрированы. Проверка по собранной таблице PlayerFlow.Table.

using System;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4d, часть b2): строки SceneSolved шага Points.</summary>
    public class PlayerFlowPreGameSceneSetupSolvedRowsTests
    {
        private static FlowState Step(string step)
        {
            return PreGameSteps.State(PreGameScreen.SceneSetup, step);
        }

        /// <summary>Ожидаемые строки SceneSolved: условие, цель-состояние, действие —
        /// буквально по таблице контракта, в порядке вариантов клетки.</summary>
        private static (string? Guard, FlowState To, string Action)[] ExpectedRows()
        {
            return new (string?, FlowState, string)[]
            {
                (PreGameGuards.SceneSolvedRetry, Step("Retry"), Targets.SceneSetupRetry),
                (PreGameGuards.SceneSolvedPlace, Step("Place"), Targets.SceneSetupPlace),
                (PreGameGuards.SceneSolvedSaved, Step("Done"), Targets.SceneSetupDone),
                (PreGameGuards.SceneSolvedSecondRound, Step("Points"), Targets.SceneSetupRoundPause),
                (PreGameGuards.SceneSolvedAccuracyLow, Step("AccuracyLow"), Targets.SceneSetupAccuracyLow),
            };
        }

        /// <summary>(1) Клетка SceneSolved шага Points: ровно пять вариантов в порядке
        /// таблицы, у каждого своё условие, цель-состояние и действие.</summary>
        [Fact]
        public void PointsSceneSolvedCell_FiveVariantsInTableOrder()
        {
            var edges = PlayerFlow.Table[Step("Points")][new FlowKey(CommandKind.SceneSolved, null)];

            Assert.Equal(5, edges.Count);
            for (var i = 0; i < ExpectedRows().Length; i++)
            {
                Assert.Equal(ExpectedRows()[i].Guard, edges[i].Guard);
                Assert.Equal(ExpectedRows()[i].To, edges[i].To);
                Assert.Equal(ExpectedRows()[i].Action, edges[i].Action);
            }
        }

        /// <summary>(2) На прочих шагах настройки команды SceneSolved строки не имеет,
        /// у строки экрана тоже: исход решателя ведёт только шаг Points.</summary>
        [Fact]
        public void SceneSolvedCell_OnlyOnPointsStep()
        {
            var key = new FlowKey(CommandKind.SceneSolved, null);
            foreach (var step in PreGameSteps.Of(PreGameScreen.SceneSetup))
            {
                var has = PlayerFlow.Table[Step(step)].ContainsKey(key);
                Assert.Equal(step == "Points", has);
            }

            Assert.False(PlayerFlow.Table[FlowState.PreGame(PreGameScreen.SceneSetup)].ContainsKey(key));
        }

        /// <summary>(3) Пять условий исходов зарегистрированы в ядре
        /// (PlayerFlow.Guards собран из таблицы).</summary>
        [Fact]
        public void SceneSolvedGuards_RegisteredInCore()
        {
            Assert.Contains(PreGameGuards.SceneSolvedRetry, PlayerFlow.Guards);
            Assert.Contains(PreGameGuards.SceneSolvedPlace, PlayerFlow.Guards);
            Assert.Contains(PreGameGuards.SceneSolvedSaved, PlayerFlow.Guards);
            Assert.Contains(PreGameGuards.SceneSolvedSecondRound, PlayerFlow.Guards);
            Assert.Contains(PreGameGuards.SceneSolvedAccuracyLow, PlayerFlow.Guards);
        }
    }
}

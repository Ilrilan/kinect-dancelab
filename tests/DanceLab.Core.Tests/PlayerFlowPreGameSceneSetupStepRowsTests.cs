// T111f4d (часть a): тесты ядра — строки шагов настройки сцены
// (specs/player/trial-pregame-states.md, «Настройка сцены»): таблица построчно (вид,
// цель, условие, цель-состояние, действие); на Diagonal, Ready, Retry и Done команды
// Cancel строки не имеют; у Confirm на AccuracyLow ровно один вариант с условием
// AccuracyLowNodAllowed; строка экрана SceneSetup без Confirm, Cancel и кнопок шагов;
// клетки SceneSetup.Requested целятся в шаг Diagonal. Проверка по собранной таблице
// PlayerFlow.Table: на шагах лежит копия строки экрана (Back), поверх — клетки шагов.
// Строки Elapsed (часть b1, часы настройки) — в PlayerFlowPreGameSceneSetupEventRowsTests.cs.

using System;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4d): строки шагов настройки сцены.</summary>
    public class PlayerFlowPreGameSceneSetupStepRowsTests
    {
        private static FlowState Step(string step)
        {
            return PreGameSteps.State(PreGameScreen.SceneSetup, step);
        }

        /// <summary>Ожидаемые варианты строк шагов: шаг, вид, цель (для Press), условие,
        /// цель-состояние, действие — буквально по таблице контракта.</summary>
        private static (string Step, CommandKind Kind, string? Target, string? Guard, FlowState To, string Action)[] ExpectedVariants()
        {
            var ready = Step("Ready");
            var points = Step("Points");
            var diagonal = Step("Diagonal");
            return new (string, CommandKind, string?, string?, FlowState, string)[]
            {
                ("Diagonal", CommandKind.Confirm, (string?)null, (string?)null, ready, Targets.SceneSetupNext),
                ("Diagonal", CommandKind.Press, Targets.SceneSetupNext, null, ready, Targets.SceneSetupNext),
                ("Diagonal", CommandKind.Press, Targets.SceneSetupDiagonalStepPrefix, null, diagonal, Targets.SceneSetupDiagonalStepPrefix),
                ("Ready", CommandKind.Confirm, null, null, points, Targets.SceneSetupPoints),
                ("Ready", CommandKind.Press, Targets.SceneSetupReady, null, points, Targets.SceneSetupPoints),
                ("Retry", CommandKind.Confirm, null, null, points, Targets.SceneSetupPoints),
                ("Retry", CommandKind.Press, Targets.SceneSetupRetry, null, points, Targets.SceneSetupPoints),
                ("AccuracyLow", CommandKind.Confirm, null, PreGameGuards.AccuracyLowNodAllowed, ready, Targets.SceneSetupRestart),
                ("AccuracyLow", CommandKind.Press, Targets.SceneSetupRestart, null, ready, Targets.SceneSetupRestart),
                ("AccuracyLow", CommandKind.Cancel, null, null, Step("Done"), Targets.SceneSetupKeep),
                ("AccuracyLow", CommandKind.Press, Targets.SceneSetupKeep, null, Step("Done"), Targets.SceneSetupKeep),
                ("Done", CommandKind.Confirm, null, null, FlowState.PreGame(PreGameScreen.Menu), Targets.SceneSetupFinish),
                ("Done", CommandKind.Press, Targets.SceneSetupFinish, null, FlowState.PreGame(PreGameScreen.Menu), Targets.SceneSetupFinish),
            };
        }

        /// <summary>(1) Таблица построчно: на каждом шаге у клетки ровно один вариант
        /// с ожидаемым условием, целью-состоянием и действием.</summary>
        [Fact]
        public void StepRows_EveryVariant_MatchesContractTable()
        {
            foreach (var (step, kind, target, guard, to, action) in ExpectedVariants())
            {
                var key = new FlowKey(kind, target);
                Assert.True(PlayerFlow.Table[Step(step)].ContainsKey(key), step + ", " + kind);
                var edge = Assert.Single(PlayerFlow.Table[Step(step)][key]);
                Assert.Equal(guard, edge.Guard);
                Assert.Equal(to, edge.To);
                Assert.Equal(action, edge.Action);
            }
        }

        /// <summary>(2) На Diagonal, Ready, Retry и Done команды Cancel строки не имеют
        /// (сегодня покачивание на этих шагах ничего не делает).</summary>
        [Fact]
        public void CancelRows_AbsentOnDiagonalReadyRetryDone()
        {
            foreach (var step in new[] { "Diagonal", "Ready", "Retry", "Done" })
            {
                var machine = new FlowMachine(PlayerFlow.Table, Step(step));
                Assert.Empty(machine.Rows(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture)));
            }
        }

        /// <summary>(3) Confirm на AccuracyLow: ровно один вариант и его условие —
        /// AccuracyLowNodAllowed.</summary>
        [Fact]
        public void ConfirmOnAccuracyLow_SingleVariant_WithNodAllowedGuard()
        {
            var edges = PlayerFlow.Table[Step("AccuracyLow")][new FlowKey(CommandKind.Confirm, null)];

            var edge = Assert.Single(edges);
            Assert.Equal(PreGameGuards.AccuracyLowNodAllowed, edge.Guard);
            Assert.Contains(PreGameGuards.AccuracyLowNodAllowed, PlayerFlow.Guards);
        }

        /// <summary>(4) Строка экрана SceneSetup без Confirm, Cancel и кнопок шагов:
        /// остались Back и общий пункт «Кто играет» (Profile.Open, T111f5d2a2-profiles);
        /// кнопки шагов объявлены на своих шагах.</summary>
        [Fact]
        public void SceneSetupScreenRow_HasOnlyBackAndProfilesOpen()
        {
            var row = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.SceneSetup)];

            Assert.Equal(2, row.Count);
            Assert.Equal("HeaderBack", row[new FlowKey(CommandKind.Back, null)][0].Action);
            Assert.True(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.ProfileOpen)));
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Confirm, null)));
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Cancel, null)));
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.SceneSetupNext)));
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.SceneSetupFinish)));
        }

        /// <summary>(5) Клетки SceneSetup.Requested (Menu, шаги NoScreen и Failed
        /// быстрой проверки, T111f4, часть e; шаг NoScene «Параметров сцены», T111f4c)
        /// целятся в состояние шага Diagonal: настройка открывается с него.</summary>
        [Fact]
        public void SceneSetupRequestedCells_LeadToDiagonalStep()
        {
            var diagonal = Step("Diagonal");
            foreach (var state in new[]
                     {
                         FlowState.PreGame(PreGameScreen.Menu),
                         PreGameSteps.State(PreGameScreen.SceneCheck, "NoScreen"),
                         PreGameSteps.State(PreGameScreen.SceneCheck, "Failed"),
                     })
            {
                var key = new FlowKey(CommandKind.Press, Targets.SceneSetupRequested);
                Assert.True(PlayerFlow.Table[state].ContainsKey(key), state.Name);
                Assert.Equal(diagonal, PlayerFlow.Table[state][key][0].To);
            }

            // T111f4c: клетка экрана SceneParams ушла на шаг NoScene.
            var noScene = PreGameSteps.State(PreGameScreen.SceneParams, "NoScene");
            var requested = new FlowKey(CommandKind.Press, Targets.SceneSetupRequested);
            Assert.True(PlayerFlow.Table[noScene].ContainsKey(requested), "SceneParams.NoScene");
            Assert.Equal(diagonal, PlayerFlow.Table[noScene][requested][0].To);
        }

        /// <summary>(6) На шагах Place и Points копия строки экрана на месте (Back и
        /// общий Profile.Open) рядом со строками шагов; строка Elapsed шагов — в
        /// PlayerFlowPreGameSceneSetupEventRowsTests (часть b1); строка SceneSolved
        /// шага Points — в PlayerFlowPreGameSceneSetupSolvedRowsTests (часть b2).</summary>
        [Fact]
        public void PlaceAndPoints_KeepScreenRowCopy()
        {
            foreach (var step in new[] { "Place", "Points" })
            {
                var row = PlayerFlow.Table[Step(step)];
                Assert.Equal(step == "Points" ? 4 : 3, row.Count); // Points: плюс клетка SceneSolved (часть b2)
                Assert.True(row.ContainsKey(new FlowKey(CommandKind.Back, null)));
                Assert.True(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.ProfileOpen)));
                Assert.True(row.ContainsKey(new FlowKey(CommandKind.Elapsed, null)));
            }
        }

        /// <summary>(7) Диагональная ступень действует только на своём шаге Diagonal:
        /// на прочих шагах клетки Press SceneSetup.DiagonalStep: нет.</summary>
        [Fact]
        public void DiagonalStepCell_OnlyOnDiagonalStep()
        {
            var prefix = new FlowKey(CommandKind.Press, Targets.SceneSetupDiagonalStepPrefix);
            foreach (var step in PreGameSteps.Of(PreGameScreen.SceneSetup))
            {
                var has = PlayerFlow.Table[Step(step)].ContainsKey(prefix);
                Assert.Equal(step == "Diagonal", has);
            }
        }
    }
}

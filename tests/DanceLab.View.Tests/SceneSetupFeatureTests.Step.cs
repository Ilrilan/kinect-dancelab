
using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SceneSetupFeatureTests
    {
        /// <summary>Тик настройки вне своих условий часы не ведёт: заморожены, не активна, не PreGame, чужой экран (S112).</summary>
        [Fact]
        public void StepSceneSetup_GuardsBlockTick()
        {
            host.SceneSetupClock = 0.0;
            host.GesturesFrozenResult = true;
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;
            view.CurrentScreenResult = PreGameScreen.SceneSetup;
            feature.StepSceneSetup(0.5);
            Assert.Equal(0.0, host.SceneSetupClock);

            host.GesturesFrozenResult = false;
            host.SceneSetupActive = false;
            feature.StepSceneSetup(0.5);
            Assert.Equal(0.0, host.SceneSetupClock);

            host.SceneSetupActive = true;
            host.StageResult = Stage.Play;
            feature.StepSceneSetup(0.5);
            Assert.Equal(0.0, host.SceneSetupClock);

            host.StageResult = Stage.PreGame;
            view.CurrentScreenResult = PreGameScreen.Menu;
            feature.StepSceneSetup(0.5);
            Assert.Equal(0.0, host.SceneSetupClock);
        }

        /// <summary>Пауза «Поправка внесена…» кончилась: тик подаёт Elapsed и оставляет шаг
        /// прежним; действие строки (StartSecondRound) ведёт на место центра второго круга
        /// (S113, T110af3b).</summary>
        [Fact]
        public void StepSceneSetup_PauseEndsIntoSecondRoundPlaceCenter()
        {
            view.CurrentScreenResult = PreGameScreen.SceneSetup;
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;
            host.SceneSetupRound = 1;
            host.SceneSetupPauseUntil = 1.0;

            feature.StepSceneSetup(1.5);

            Assert.Single(preGameFlow.Events);
            Assert.Equal(CommandKind.Elapsed, preGameFlow.Events[0].Kind);
            Assert.Null(preGameFlow.Events[0].TargetId);
            Assert.Equal(1.0, host.SceneSetupPauseUntil); // шаг прежний: движение делает действие строки
            Assert.Equal(1, host.SceneSetupRound);
            Assert.Equal(SceneSetupStage.Points, host.SceneSetupStage);

            feature.StartSecondRound(SceneSetupFlowSteps.SecondRoundTo()); // действие строки Elapsed шага Points, как зовёт его таблица (T112s-b12-b: цель из To)

            Assert.Equal(-1.0, host.SceneSetupPauseUntil);
            Assert.Equal(2, host.SceneSetupRound);
            Assert.Equal(SceneSetupStage.Place, host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupStep.Place }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { "Круг 2 из 2 · центр" }, view.SceneSetupPassLineCalls);
            // 0,40 − 0,10 в double больше 0,30 — округление вверх до пяти см даёт 35 (поведение сохранено)
            Assert.Equal(new[] { ("Вернитесь в центр", "Осталось 35 см") }, view.SceneSetupPlaceHintCalls);
        }

        /// <summary>Итог простоял свой срок: тик подаёт Elapsed и не закрывает настройку;
        /// действие строки (FinishSceneSetup) закрывает её и открывает меню (S126, T110ac).</summary>
        [Fact]
        public void StepSceneSetup_DoneStandsSceneSetupDoneSecThenMenuSelf()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Done;
            host.SceneSetupClock = 10.0;
            view.CurrentScreenResult = PreGameScreen.SceneSetup;
            feature.ShowSceneSetupDone(SceneSetupFlowSteps.SolvedDoneTo(), "итог", "результат"); // срок: 10 + SceneSetupDoneSec
            host.SceneSetupClock = 10.0 + 4.5;
            view.ShowCalls.Clear();

            feature.StepSceneSetup(0.1);

            Assert.Single(preGameFlow.Events);
            Assert.Equal(CommandKind.Elapsed, preGameFlow.Events[0].Kind);
            Assert.True(host.SceneSetupActive); // шаг прежний: закрывает действие строки

            feature.FinishSceneSetup(); // действие строки Elapsed шага Done, как зовёт его таблица

            Assert.False(host.SceneSetupActive);
            Assert.Equal(new[] { PreGameScreen.Menu }, view.ShowCalls);
        }
    }
}

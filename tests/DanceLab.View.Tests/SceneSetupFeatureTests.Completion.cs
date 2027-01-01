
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
        /// <summary>Кивок на «Точность низка» разрешён после задержки от открытия шага (S130, T110af3b).</summary>
        [Fact]
        public void SceneSetupAccuracyLowNodAllowed_AfterDelay()
        {
            host.SceneSetupAccuracyLowOpenedAt = double.NaN;
            Assert.False(feature.SceneSetupAccuracyLowNodAllowed());
            host.SceneSetupAccuracyLowOpenedAt = 10.0;
            host.SceneSetupClock = 11.4;
            Assert.False(feature.SceneSetupAccuracyLowNodAllowed());
            host.SceneSetupClock = 11.5;
            Assert.True(feature.SceneSetupAccuracyLowNodAllowed());
        }

        /// <summary>«Повторить настройку» не в шаге «Точность низка» ничего не делает (S113, T110s2).</summary>
        [Fact]
        public void RestartSceneSetup_OnlyFromAccuracyLow()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;

            feature.RestartSceneSetup(SceneSetupFlowSteps.RestartTo()); // T112s-b12-a: шаг из To строки Press SceneSetup.Restart

            Assert.Equal(SceneSetupStage.Points, host.SceneSetupStage);
            Assert.Empty(view.SceneSetupStepCalls);
        }

        /// <summary>«Повторить настройку»: показы сброшены, шаг готовности, диагональ и активность сохранены (S113, T110s2).</summary>
        [Fact]
        public void RestartSceneSetup_ResetsToReady()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.AccuracyLow;
            host.SceneSetupAims.Add(Aim());
            host.SceneSetupRound = 2;

            feature.RestartSceneSetup(SceneSetupFlowSteps.RestartTo()); // T112s-b12-a: шаг из To строки Press SceneSetup.Restart

            Assert.Empty(host.SceneSetupAims);
            Assert.Equal(1, host.SceneSetupRound);
            Assert.Equal(SceneSetupStage.Ready, host.SceneSetupStage);
            Assert.True(host.SceneSetupActive);
            Assert.Equal(new[] { SceneSetupStep.Ready }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { host.SceneSetupHintReady }, view.SceneSetupHintCalls);
        }

        /// <summary>«Сохранить как есть» без решённого экрана не в «Точность низка» ничего не делает: запись сцены не зовётся (S113, T110s2).</summary>
        [Fact]
        public void KeepSceneSetupAsIs_NeedsSolvedAndAccuracyLow()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.AccuracyLow;
            host.SceneSetupSolved = null;

            feature.KeepSceneSetupAsIs(SceneSetupFlowSteps.SolvedDoneTo()); // T112s-b12-b: цель из To строки SceneSolvedSaved

            Assert.True(double.IsNaN(host.Scene.CheckErrorM));
            Assert.Empty(view.SceneSetupStepCalls);
            Assert.Equal(0, sceneCheck.SaveSceneCalls);
        }

        /// <summary>«Сохранить как есть»: последний экран и среднее пишутся в сцену, запись сцены идёт у фичи проверки, шаг итога (S113, S126, T110ac).</summary>
        [Fact]
        public void KeepSceneSetupAsIs_WritesSceneAndShowsDone()
        {
            var solved = new ScreenPlane(new Vec3(0.0, 1.1, -2.0), 180.0, 0.0, 1.8, 1.0);
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.AccuracyLow;
            host.SceneSetupSolved = solved;
            host.SceneSetupLastMeanM = 0.03;

            feature.KeepSceneSetupAsIs(SceneSetupFlowSteps.SolvedDoneTo());

            Assert.Equal(solved, host.Scene.Screen);
            Assert.Equal(SceneSettings.DefaultDiagonalIn, host.Scene.DiagonalIn, 9); // диагональ не выбрана — 65
            Assert.Equal(0.03, host.Scene.CheckErrorM, 9);
            Assert.Equal(1, sceneCheck.SaveSceneCalls); // запись сцены — владелец SceneCheckFeature (S110, T109s)
            Assert.Equal(new[] { SceneSetupStep.Done }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { "Среднее смещение 3.0 см" }, view.SceneSetupResultCalls);
            Assert.Equal(new[] { "Сцена сохранена как есть" }, view.SceneSetupHintCalls);
        }

        /// <summary>Шаг итога: итог стоит с результатом и строкой состояния (S126, T110ac).</summary>
        [Fact]
        public void ShowSceneSetupDone_StandResultWithDoneStep()
        {
            host.SceneSetupClock = 2.0;

            feature.ShowSceneSetupDone(SceneSetupFlowSteps.SolvedDoneTo(), "итог настройки", "результат");

            Assert.Equal(SceneSetupStage.Done, host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupStep.Done }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { "итог настройки" }, view.SceneSetupHintCalls);
            Assert.Equal(new[] { "результат" }, view.SceneSetupResultCalls);
            Assert.Equal(new[] { (0, SetupTargets.Length) }, view.SceneSetupCounterCalls);
            Assert.Equal(new[] { "Кивните или нажмите «Готов»" }, view.SceneSetupStatusCalls);
        }
    }
}

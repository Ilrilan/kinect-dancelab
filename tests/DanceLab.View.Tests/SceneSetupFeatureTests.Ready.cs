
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
        /// <summary>Ступень по внесённой диагонали сцены: 43 и 55 распознаются, прочие — 65 (S112).</summary>
        [Fact]
        public void StepOfCurrentSceneDiagonal_MatchesSceneOr65()
        {
            host.Scene = SceneSettings.Empty.WithDiagonal(43);
            Assert.Equal(43.0, feature.StepOfCurrentSceneDiagonal());
            host.Scene = SceneSettings.Empty.WithDiagonal(55);
            Assert.Equal(55.0, feature.StepOfCurrentSceneDiagonal());
            host.Scene = SceneSettings.Empty.WithDiagonal(70);
            Assert.Equal(SceneSettings.DefaultDiagonalIn, feature.StepOfCurrentSceneDiagonal());
        }

        /// <summary>«Готов»: показы центра первого круга с первой точки, действующий экран — предположение (S112, S120, T110s2).</summary>
        [Fact]
        public void GoSceneSetupReady_StartsPointsAtCenterFirstRound()
        {
            host.Scene = SceneSettings.Empty
                .WithFloor(new FloorInfo(1.2, 0.0, 0.0))
                .WithFacing(0.0, new Vec3(0.0, 0.95, 0.0));
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Ready;

            feature.GoSceneSetupReady(SceneSetupFlowSteps.PointsTo()); // T112s-b12-a: шаг из To строки Confirm шага Ready

            Assert.NotNull(host.SceneSetupActing); // экрана сцены нет — предположение (S120)
            Assert.Equal(SceneSetupStage.Points, host.SceneSetupStage);
            Assert.Equal(0, host.SceneSetupPoint);
            Assert.False(host.SceneSetupZoneAsked);
            Assert.Equal(new[] { SceneSetupStep.Points }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { "Круг 1 из 2 · центр" }, view.SceneSetupPassLineCalls);
            Assert.Equal(new[] { (1, SetupTargets.Length) }, view.SceneSetupCounterCalls);
            Assert.Equal(new[] { "Точка 1 из 5" }, view.SceneSetupStatusCalls);
        }
    }
}

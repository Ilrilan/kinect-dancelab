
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
        /// <summary>«Дальше ›» не в шаге диагонали ничего не делает (S112).</summary>
        [Fact]
        public void GoSceneSetupNext_InactiveIsNoop()
        {
            feature.GoSceneSetupNext(SceneSetupFlowSteps.NextTo()); // T112s-b12-a: шаг из To строки Confirm шага Diagonal

            Assert.False(host.SceneSetupActive);
            Assert.Empty(view.SceneSetupStepCalls);
            Assert.Null(host.SceneSetupDiagonal);
        }

        /// <summary>«Дальше ›» в чужом шаге (уже готовность) ничего не делает (S112).</summary>
        [Fact]
        public void GoSceneSetupNext_WrongStageIsNoop()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Ready;

            feature.GoSceneSetupNext(SceneSetupFlowSteps.NextTo()); // T112s-b12-a: шаг из To строки Confirm шага Diagonal

            Assert.Equal(SceneSetupStage.Ready, host.SceneSetupStage);
            Assert.Empty(view.SceneSetupStepCalls);
        }

        /// <summary>«Дальше ›» с выбранной ступенью: диагональ запомнена, шаг готовности (S112, T109t2).</summary>
        [Fact]
        public void GoSceneSetupNext_TakesSelectedDiagonalAndShowsReady()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Diagonal;
            view.SelectedSetupDiagonalStepResult = 50.0;

            feature.GoSceneSetupNext(SceneSetupFlowSteps.NextTo()); // T112s-b12-a: шаг из To строки Confirm шага Diagonal

            Assert.Equal(50.0, host.SceneSetupDiagonal);
            Assert.Equal(SceneSetupStage.Ready, host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupStep.Ready }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { host.SceneSetupHintReady }, view.SceneSetupHintCalls);
            Assert.Equal(new[] { (0, SetupTargets.Length) }, view.SceneSetupCounterCalls);
            Assert.Equal(new[] { "Кивните или нажмите «Готов», когда встанете" }, view.SceneSetupStatusCalls);
        }
    }
}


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
        /// <summary>Конец настройки экран меню не открывает, если настройка уже закрыта (S112).</summary>
        [Fact]
        public void FinishSceneSetup_ClosesOnlyFromSceneSetupScreen()
        {
            host.SceneSetupActive = true;
            view.CurrentScreenResult = PreGameScreen.Menu;
            feature.FinishSceneSetup();
            Assert.False(host.SceneSetupActive);
            Assert.Empty(view.ShowCalls);

            host.SceneSetupActive = true;
            view.CurrentScreenResult = PreGameScreen.SceneSetup;
            feature.FinishSceneSetup();
            Assert.Equal(new[] { PreGameScreen.Menu }, view.ShowCalls);
        }

        /// <summary>Выход из настройки: флаги сброшены, вид не трогается (T109t3, S124).</summary>
        [Fact]
        public void AbandonSceneSetup_ResetsFlagsOnly()
        {
            host.SceneSetupActive = true;
            host.SceneSetupPauseUntil = 5.0;

            feature.AbandonSceneSetup();

            Assert.False(host.SceneSetupActive);
            Assert.Equal(-1.0, host.SceneSetupPauseUntil);
            Assert.Empty(view.SceneSetupStepCalls);
            Assert.Empty(view.ShowCalls);
        }
    }
}

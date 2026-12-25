using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SceneCheckFeatureTests
    {
        /// <summary>Факт 12: ритуал не дал ни направления с точкой, ни плоскости пола — сцена не меняется (S111).</summary>
        [Fact]
        public void CalibrateSceneFromRitual_NoRitualData_DoesNothing()
        {
            Run((feature, view, host) =>
            {
                feature.CalibrateSceneFromRitual(null);
                Assert.Empty(view.Calls);
                Assert.Equal(0, host.SceneWrites);
            });
        }

        /// <summary>Факт 13: ритуал дал направление и точку, сенсор — плоскость пола: сцена получает
        /// направление корпуса, точку игрока и пол; измеренная высота показывается «рядом» (S111, S133).</summary>
        [Fact]
        public void CalibrateSceneFromRitual_FacingAndPlane_WritesScene()
        {
            Run((feature, view, host) =>
            {
                host.RitualFacingRadValue = 0.2;
                host.RitualRootPosValue = new DanceLab.Core.Scene.Vec3(0.0, 0.95, 0.0);
                var frameScene = new SceneInfo(new double[] { 0.0, 1.0, 0.0, -1.25 }); // пол 1,25 м под сенсором
                feature.CalibrateSceneFromRitual(frameScene);
                Assert.Equal(1, host.SceneWrites);
                Assert.Equal(0.2 * 180.0 / Math.PI, host.SceneValue.FacingDeg, 9);
                Assert.Equal(0.0, host.SceneValue.PlayerStart!.Value.X, 9);
                Assert.Equal(0.95, host.SceneValue.PlayerStart!.Value.Y, 9);
                Assert.Equal(new FloorInfo(1.25, 0.0, 0.0), host.SceneValue.Floor);
                Assert.Contains(view.Calls, c => c == "SetMeasuredSensorHeight 1.25");
            });
        }
    }
}

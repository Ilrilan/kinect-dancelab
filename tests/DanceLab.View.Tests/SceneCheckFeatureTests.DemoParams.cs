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
        /// <summary>Факт 15: известная сцена «Параметров сцены» — демо-экран 65 дюймов, пол 1,2 м,
        /// направление 0 и точка (0; 0,95; 0), проверка 0,05 м (trial-scene S119, T109t1).</summary>
        [Fact]
        public void DemoSceneParams_HasDemoFixture()
        {
            Run((_, _, _) =>
            {
                var scene = SceneCheckFeature.DemoSceneParams();
                Assert.NotNull(scene.Screen);
                Assert.Equal(65.0, scene.DiagonalIn);
                Assert.Equal(new FloorInfo(1.2, 0.0, 0.0), scene.Floor);
                Assert.Equal(0.0, scene.FacingDeg, 9);
                Assert.Equal(0.95, scene.PlayerStart!.Value.Y, 9);
                Assert.Equal(0.05, scene.CheckErrorM, 9);
            });
        }
    }
}

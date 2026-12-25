using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutBandSceneHelpers;

namespace DanceLab.View.Tests
{
    /// <summary>Группа «Узкий корень» файла LayoutBandSceneTests (T111f8u7).</summary>
    public partial class LayoutBandSceneTests
    {
        /// <summary>Ширина узкого окна (площадь 1,65 к 1, «Считалка»): 1287 на 780.</summary>
        private const double NarrowRootWidth = 1287.0;

        // ------------------------------------------------------------------
        // 10. Узкий корень 1287 на 780 (площадь 1,65 к 1): экраны сцены проходят Fits.
        // ------------------------------------------------------------------

        [Fact]
        public void NarrowArea_SceneScreens_Fits()
        {
            foreach (var feed in new Action<PreGameChrome>[]
            {
                chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.Show(PreGameScreen.SceneCheck);
                },
                chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.SetScene(DemoScene());
                    chrome.Show(PreGameScreen.SceneParams);
                },
                chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.Show(PreGameScreen.SceneSetup);
                },
                chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.SetScene(DemoScene());
                    chrome.Show(PreGameScreen.Scene3d);
                },
            })
            {
                var layout = BuildScreen(NarrowRootWidth, feed);
                Assert.True(layout.StripFits || layout.BandBounds.Count == 0,
                    "полоса экрана сцены на площади 1,65 к 1 не проходит Fits");
                var minSide = GestureTargetsMath.MinZoneFrac * layout.Height;
                foreach (var bound in layout.BandBounds)
                {
                    Assert.True(bound.Width >= minSide - Px,
                        "кнопка полосы уже 0,25 H: " + bound.Width.ToString("0", CultureInfo.InvariantCulture));
                }

                Assert.True(layout.AllBounds.Count <= GestureTargetsMath.MaxTargets,
                    "целей больше двенадцати на площади 1,65 к 1");
            }
        }
    }
}

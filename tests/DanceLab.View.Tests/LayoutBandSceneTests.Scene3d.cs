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
    /// <summary>Группа «3D сцена» файла LayoutBandSceneTests (T111f8u7).</summary>
    public partial class LayoutBandSceneTests
    {
        // ------------------------------------------------------------------
        // 9. 3D сцена: рисунок в поле содержания, полосы нет, целей две.
        // ------------------------------------------------------------------

        [Fact]
        public void Scene3dScreen_Band_CanvasInField_NoBand()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(DemoScene());
                chrome.Show(PreGameScreen.Scene3d);
            });

            Assert.True(layout.Chrome.IsBandFrame, "«3D сцена» в новой рамке");
            Assert.Equal(3, layout.AllBounds.Count); // только шапка (S118, T110y3b)
            Assert.Empty(layout.BandBounds); // полосы нет

            // холст растянут на поле содержания (0,154-0,733 H): без полосы поле содержания
            // тянется до строки подсказки, экран отступает на шапку 0,154 H (T110y3b)
            Assert.True(Math.Abs(layout.Scene3dCanvasHeight - ((0.733 - 0.154) * layout.Height)) <= 2.0,
                "холст 3D сцены не на высоту поля содержания: " + layout.Scene3dCanvasHeight.ToString("0", CultureInfo.InvariantCulture));
        }
    }
}

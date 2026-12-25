using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsScreen;
using static DanceLab.View.Tests.LayoutFitsTargets;
using static DanceLab.View.Tests.LayoutFitsAsserts;
using static DanceLab.View.Tests.LayoutFitsProfilesData;
using static DanceLab.View.Tests.LayoutFitsCatalogData;
using static DanceLab.View.Tests.LayoutFitsPages;

namespace DanceLab.View.Tests
{
    /// <summary>Ожидание позы игрового экрана (S104, T109t5): плашка, шрифты от площади.</summary>
    public class LayoutFitsStartGateTests
    {
        /// <summary>Плашка ожидания начальной позы (S104, «Размеры шрифтов», T109t5): GameChrome
        /// строится без окна; планшет шириной не меньше половины ширины площади, по центру
        /// игрового экрана, заголовок «Встаньте, как призрак» 0,04 высоты площади, подсказка
        /// конечностей 0,028 высоты.</summary>
        [Fact]
        public void StartGatePlate_HalfWidth_FontsFromArea()
        {
            Rect plateRect = Rect.Empty;
            double titleFontSize = -1;
            double hintFontSize = -1;
            StaRunner.Run(() =>
            {
                var game = new GameChrome();
                game.SetWindowSize(RootWidth, RootHeight);
                game.ShowStartGate(true);
                game.SetStartGateHint("Правая рука выше");
                var root = new Grid { Width = RootWidth, Height = RootHeight };
                root.Children.Add(game.Overlay);
                Arrange(root, RootWidth, RootHeight);
                var plate = (Border)((Grid)game.StartGateRoot).Children[0];
                plateRect = plate.TransformToAncestor(root).TransformBounds(new Rect(plate.RenderSize));
                titleFontSize = FontSizeOfText(game.Overlay, "Встаньте, как призрак");
                hintFontSize = FontSizeOfText(game.Overlay, "Правая рука выше");
            });

            Assert.True(!plateRect.IsEmpty && plateRect.Width >= (0.5 * RootWidth) - 0.5,
                "плашка ожидания уже половины ширины: " + plateRect.ToString());
            Assert.True(Math.Abs((plateRect.Left + plateRect.Right) / 2.0 - (RootWidth / 2.0)) < 1.0
                && Math.Abs((plateRect.Top + plateRect.Bottom) / 2.0 - (RootHeight / 2.0)) < 1.0,
                "плашка ожидания не по центру игрового экрана: " + plateRect.ToString());
            Assert.True(Math.Abs(titleFontSize - (0.04 * RootHeight)) < 0.1,
                "заголовок плашки ожидания не 0,04 H: " + titleFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(hintFontSize - (0.028 * RootHeight)) < 0.1,
                "подсказка плашки ожидания не 0,028 H: " + hintFontSize.ToString(CultureInfo.InvariantCulture));
        }
    }
}

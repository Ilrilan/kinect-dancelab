using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class LayoutBandTests
    {
        /// <summary>Отступ кольца индикатора листания от края окна, пикселей (T110y1b).</summary>
        private const double RingEdge = 6.0;

        // ------------------------------------------------------------------
        // 5. Шапка на экранах рамки у верхнего края, поле содержания под ней
        //    (правка первого контура T110y1b, пункт 1: на снимках шапка встала
        //    на 0,35 H — при явной высоте Stretch центрировал её в строке 0,733 H).
        // ------------------------------------------------------------------

        [Fact]
        public void BandScreens_HeaderPlates_AtTop_ContentBelow()
        {
            foreach (var feed in new Action<PreGameChrome>[] { MenuInto, GameCatalogInto })
            {
                var layout = BuildScreen(RootWidth, feed);

                Assert.True(layout.Chrome.IsBandFrame, "экран в новой рамке");
                Assert.True(layout.HeaderPlateRects.Count > 0, "видимые плашки шапки не найдены");
                var plateBottomLimit = 0.12 * layout.Height; // низ плашек не ниже 0,12 H (93,6 пикселя)
                foreach (var rect in layout.HeaderPlateRects)
                {
                    Assert.True(rect.Bottom <= plateBottomLimit + Px,
                        "плашка шапки ниже 0,12 H: низ " + rect.Bottom.ToString("0.00", CultureInfo.InvariantCulture)
                        + ", граница " + plateBottomLimit.ToString("0.00", CultureInfo.InvariantCulture));
                }

                // верх поля содержания не выше 0,15 H, то есть не левее шапки (0,154 H)
                var contentTopLimit = 0.15 * layout.Height;
                Assert.True(layout.ContentRect.Top >= contentTopLimit - Px,
                    "поле содержания выше 0,15 H: верх " + layout.ContentRect.Top.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", граница " + contentTopLimit.ToString("0.00", CultureInfo.InvariantCulture));
            }
        }

        // ------------------------------------------------------------------
        // 6. Кольцо индикатора листания целиком внутри окна («Стиль», страница 1)
        //    (правка первого контура T110y1b, пункт 3: кольцо 88 пикселей в поле
        //    88 пикселей резалось краем окна).
        // ------------------------------------------------------------------

        [Fact]
        public void StylesScreen_PageIndicatorRing_InsideWindow()
        {
            var layout = BuildScreen(RootWidth, GameCatalogInto);

            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания не показан");
            Assert.Single(layout.RingRects); // на странице 1 виден только кольцо «›»
            var rect = layout.RingRects[0];
            Assert.True(rect.Left >= RingEdge - Px,
                "кольцо ближе 6 пикселей к левому краю: " + rect.Left.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(rect.Top >= RingEdge - Px,
                "кольцо ближе 6 пикселей к верхнему краю: " + rect.Top.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(rect.Right <= layout.Width - RingEdge + Px,
                "кольцо ближе 6 пикселей к правому краю: правый край " + rect.Right.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(rect.Bottom <= layout.Height - RingEdge + Px,
                "кольцо ближе 6 пикселей к нижнему краю: " + rect.Bottom.ToString("0.00", CultureInfo.InvariantCulture));

            // диаметр — меньшее из 0,113 H и (боковое поле − 12 пикселей); центр — середина
            // бокового поля по горизонтали и центр полосы по вертикали
            var margin = 0.113 * layout.Height;
            var expectedDiameter = Math.Min(0.113 * layout.Height, margin - 12.0);
            Assert.True(Math.Abs(rect.Width - expectedDiameter) <= Px,
                "диаметр кольца " + rect.Width.ToString("0.00", CultureInfo.InvariantCulture)
                + ", ожидалось " + expectedDiameter.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(Math.Abs((rect.Left + rect.Right) / 2.0 - (layout.Width - margin / 2.0)) <= Px,
                "центр кольца не в середине бокового поля справа");
            var bandCenterY = (StripMath.BandTopFrac + StripMath.BandHeightFrac / 2.0) * layout.Height;
            Assert.True(Math.Abs((rect.Top + rect.Bottom) / 2.0 - bandCenterY) <= Px,
                "центр кольца не в центре полосы по вертикали");
        }

        /// <summary>Главное меню с демо-профилями (как в тесте полосы меню).</summary>
        private static void MenuInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            chrome.Show(PreGameScreen.Menu);
        }
    }
}

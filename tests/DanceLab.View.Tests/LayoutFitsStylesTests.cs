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
    /// <summary>«Стиль» (S143): страницы листания и плашки шапки.</summary>
    public class LayoutFitsStylesTests
    {
        [Fact]
        public void StylesScreen_MainField_Fits_Page1()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome));

            AssertFieldFits(layout, "Стиль, страница 1");
            // 19 стилей страницами по 5 (S143, редакция 3, T110y1): страница 1 — пять кнопок
            // полосы, шапка из двух плашек; индикатор: «›» есть, «‹» нет
            Assert.Equal(5, layout.Chrome.BandCount);
            Assert.Equal(5, layout.StripCount);
            Assert.Equal(3, layout.RowCount(0));
            Assert.Equal(8, layout.TotalCount);
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания показан на странице 1");
        }

        [Fact]
        public void StylesScreen_MainField_Fits_Page2()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome), TurnStylesForward);

            AssertFieldFits(layout, "Стиль, страница 2");
            // страница 2 — пять кнопок полосы и обе стрелки индикатора
            Assert.Equal(5, layout.Chrome.BandCount);
            Assert.Equal(8, layout.TotalCount);
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания показан на странице 2");
        }

        [Fact]
        public void StylesScreen_MainField_Fits_Page3()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome), TurnStylesForwardTwice);

            AssertFieldFits(layout, "Стиль, страница 3");
            // 19 стилей: страница 3 — пять кнопок полосы, обе стрелки индикатора
            Assert.Equal(5, layout.Chrome.BandCount);
            Assert.Equal(8, layout.TotalCount);
        }

        /// <summary>Плашки шапки «Стиля» (S142, T109lb2): «‹ Главное» шириной 94.7 стоит на
        /// отступе 50,2 (0,125 H − половина ширины), зона 195x121 без обрезки боком; плашка
        /// профиля проходит без сдвига (центр в 118,8 от правого края при нужных 97,5).</summary>
        [Fact]
        public void HeaderPlates_WidthAndGap_Styles()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome));

            AssertPlates(layout, "Стиль");
        }
    }
}

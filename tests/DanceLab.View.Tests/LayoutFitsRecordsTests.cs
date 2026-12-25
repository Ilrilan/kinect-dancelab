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
    /// <summary>«Записи» (S144, T110y3a): вкладки, страницы и плашки шапки.</summary>
    public class LayoutFitsRecordsTests
    {
        [Fact]
        public void RecordsScreen_MainField_Fits_FirstPage()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome));

            AssertFieldFits(layout, "Записи LO, вкладка базовых, страница 1");
            // рамка T110y3a: полоса — три вкладки класса LO (базовые 12, продвинутые 18,
            // полные 9), в поле содержания ряд из пяти карточек
            Assert.True(layout.Chrome.IsBandFrame, "«Записи» в новой рамке");
            Assert.Equal(3, layout.RowCount(3)); // вкладки в полосе
            Assert.Equal(5, layout.RowCount(2)); // пять карточек ряда поля содержания
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания показан (12 карточек — страницы)");
        }

        [Fact]
        public void RecordsScreen_MainField_Fits_LastPage()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome),
                (chrome, root) => chrome.ShowLastPage());

            AssertFieldFits(layout, "Записи LO, вкладка базовых, последняя страница");
            // 6 карточек базовых, 5 на страницу: последняя — 1 карточка
            Assert.Equal(1, layout.RowCount(2));
        }

        [Fact]
        public void RecordsScreen_MainField_Fits_FullTab()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome),
                (chrome, root) => chrome.SetClass(false, true));

            AssertFieldFits(layout, "Записи LO, вкладка полных, страница 1");
            // рамка T110y3a: вкладка «Полные 9» — три вкладки в полосе, пять карточек ряда
            Assert.Equal(3, layout.RowCount(3));
            Assert.Equal(5, layout.RowCount(2));
        }

        /// <summary>Плашки шапки «Записей» (S142, T109lb2): «‹ Стили» шириной 79.6 стоит на
        /// отступе 57,7 (0,125 H − половина ширины), зона 195x121 без обрезки боком; плашка
        /// профиля проходит без сдвига.</summary>
        [Fact]
        public void HeaderPlates_WidthAndGap_Records()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome));

            AssertPlates(layout, "Записи");
        }
    }
}

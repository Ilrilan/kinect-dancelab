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
    /// <summary>«Ракурсы эталона» (S146, T109zc2): один и два ракурса.</summary>
    public class LayoutFitsViewsTests
    {
        /// <summary>Экран «Ракурсы эталона» при двух ракурсах (S146, T109zc2): ряд 1 — «Один
        /// ракурс», «Два ракурса» (выбрано) и «Второй ›»; ряд 2 пуст; целей жеста шесть
        /// (шапка и три кнопки).</summary>
        [Fact]
        public void ViewsScreen_TwoViews_ThreeButtons_MainFieldFits()
        {
            var layout = BuildScreen(chrome => ViewsScreenInto(chrome, viewCount: 2));

            AssertFieldFits(layout, "Ракурсы эталона: два ракурса");
            Assert.Equal(3, layout.StripCount); // полоса из трёх (S146, T110y2)
            Assert.Equal(3, layout.FieldCount);
            Assert.Equal(6, layout.TotalCount);
            Assert.True(layout.FieldNames.Any(n => n.Contains("Один ракурс")), "кнопка «Один ракурс» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.Any(n => n.Contains("Два ракурса")), "кнопка «Два ракурса» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.Any(n => n.Contains("Второй ›")), "кнопка «Второй ›» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.Equal("Ракурсы эталона", layout.HeaderText);
            AssertPlates(layout, "Ракурсы эталона: два ракурса");
        }

        /// <summary>Экран «Ракурсы эталона» при одном ракурсе (S146, T109zc2): «Второй ›» скрыта,
        /// ряд 1 — две кнопки, целей четыре с шапкой.</summary>
        [Fact]
        public void ViewsScreen_OneView_MainFieldFits()
        {
            var layout = BuildScreen(chrome => ViewsScreenInto(chrome, viewCount: 1));

            AssertFieldFits(layout, "Ракурсы эталона: один ракурс");
            Assert.Equal(2, layout.StripCount); // «Второй ›» скрыта (S146, T110y2)
            Assert.Equal(2, layout.FieldCount);
            Assert.Equal(5, layout.TotalCount);
            Assert.True(layout.FieldNames.All(n => !n.Contains("Второй ›")), "«Второй ›» видна при одном ракурсе: "
                + string.Join(", ", layout.FieldNames));
            AssertPlates(layout, "Ракурсы эталона: один ракурс");
        }
    }
}

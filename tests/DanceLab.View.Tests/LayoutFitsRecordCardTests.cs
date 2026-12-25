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
    /// <summary>Карточка записи (S145, T109lt3): исполнения и парный режим.</summary>
    public class LayoutFitsRecordCardTests
    {
        // ------------------------------------------------------------------
        // Карточка записи (S145, T109lc) и экран «Ракурс» (S146, T109lc):
        // пункт 1 брифа T109lt3 — на каждом состоянии Fits по зонам основного
        // поля истинно, целей не больше 12, в одной ячейке сетки не больше
        // одной цели, плашки шапки проходят ширину, зазор и центр от края.
        // ------------------------------------------------------------------

        /// <summary>Карточка записи с несколькими исполнениями (LO advanced m0 — три) в парном
        /// режиме: окно зовёт SetDuoHeader и SetPlayersSwitch(true, 2) — «Один» и «Вдвоём» видны;
        /// исполнений больше одного — листание «‹» и «›» включено (текущее — среднее). Ряд 1:
        /// четыре ступени скорости и «Ракурс ›»; ряд 2: «Один», «Вдвоём», «‹», «›», «Старт».</summary>
        [Fact]
        public void RecordCard_MultipleTakes_Duo_MainFieldFits()
        {
            var layout = BuildScreen(chrome => RecordCardInto(chrome, duo: true, multipleTakes: true));

            AssertFieldFits(layout, "Карточка записи: три исполнения, парный режим");
            Assert.Equal(4, layout.RowCount(2)); // ряд: «Один», «Вдвоём», «‹», «›» (подпись не цель)
            Assert.Equal(6, layout.StripCount - layout.RowCount(2)); // полоса из шести
            Assert.Equal(13, layout.TotalCount);
            AssertPlates(layout, "Карточка записи: три исполнения, парный режим");
        }

        /// <summary>Карточка записи с несколькими исполнениями вне парного режима: «Один» и
        /// «Вдвоём» скрыты, остаются листание исполнений и «Старт».</summary>
        [Fact]
        public void RecordCard_MultipleTakes_NoDuo_MainFieldFits()
        {
            var layout = BuildScreen(chrome => RecordCardInto(chrome, duo: false, multipleTakes: true));

            AssertFieldFits(layout, "Карточка записи: три исполнения, вне парного");
            Assert.Equal(2, layout.RowCount(2)); // ряд: «‹», «›» и подпись-не-цель
            Assert.Equal(6, layout.StripCount - layout.RowCount(2)); // полоса из шести
            Assert.Equal(11, layout.TotalCount);
            AssertPlates(layout, "Карточка записи: три исполнения, вне парного");
        }

        /// <summary>Карточка записи с одним исполнением (полный танец: исполнение одно) в парном
        /// режиме: листания исполнений нет (S145: «‹» и «›» только когда исполнений больше
        /// одного), ряд 2 — «Один», «Вдвоём», «Старт».</summary>
        [Fact]
        public void RecordCard_OneTake_Duo_MainFieldFits()
        {
            var layout = BuildScreen(chrome => RecordCardInto(chrome, duo: true, multipleTakes: false));

            AssertFieldFits(layout, "Карточка записи: одно исполнение, парный режим");
            Assert.Equal(2, layout.RowCount(2)); // ряд: «Один», «Вдвоём»
            Assert.Equal(6, layout.StripCount - layout.RowCount(2)); // полоса из шести
            Assert.Equal(11, layout.TotalCount);
            AssertPlates(layout, "Карточка записи: одно исполнение, парный режим");
        }

        /// <summary>Карточка записи с одним исполнением вне парного режима: ряд 2 — один «Старт».</summary>
        [Fact]
        public void RecordCard_OneTake_NoDuo_MainFieldFits()
        {
            var layout = BuildScreen(chrome => RecordCardInto(chrome, duo: false, multipleTakes: false));

            AssertFieldFits(layout, "Карточка записи: одно исполнение, вне парного");
            Assert.Equal(0, layout.RowCount(2)); // ряда нет: вне duo и исполнение одно (S145)
            Assert.Equal(6, layout.StripCount); // полоса из шести
            Assert.Equal(9, layout.TotalCount);
            AssertPlates(layout, "Карточка записи: одно исполнение, вне парного");
        }
    }
}

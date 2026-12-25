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
    /// <summary>Главное меню (S140, S142, T110y1, T110ae3): правило сетки, плашки шапки, боковые поля полосы.</summary>
    public class LayoutFitsMenuTests
    {
        // ------------------------------------------------------------------
        // Новые экраны (T109lb): пункт 1 брифа — Fits по зонам основного поля,
        // целей на экране не больше 12.
        // ------------------------------------------------------------------

        [Fact]
        public void MenuScreen_MainField_Fits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Menu);
            });

            AssertFieldFits(layout, "Главное меню");
            // главное меню (S140, рамка редакции 3, T110y1): шесть кнопок полосы — заполнена
            // до предела шести полосных целей кнопкой «Настройки» (T110ae3),
            // «‹ Назад» в шапке нет (S142) — только плашка профиля
            Assert.Equal(6, layout.Chrome.BandCount);
            Assert.Equal(6, layout.StripCount);
            Assert.Equal(1, layout.RowCount(0)); // только плашка профиля
            Assert.True(layout.Chrome.IsBandFrame, "главное меню в новой рамке (полоса снизу)");
        }

        // ------------------------------------------------------------------
        // Плашки шапки (S142): пункт 2 брифа — ширина зоны плашки не меньше
        // 0,25 H (или ширины кнопки, если кнопка шире), зазор между зоной
        // плашки и любой зоной ряда 1 не меньше 0,10 H.
        // ------------------------------------------------------------------

        [Fact]
        public void HeaderPlates_WidthAndGap_Menu()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Menu);
            });

            AssertPlates(layout, "Главное меню");
        }

        // ------------------------------------------------------------------
        // Боковые поля полосы («Считалка», T110y1): полоса по боковым полям
        // 0,062 H, крайние кнопки на равных полях.
        // ------------------------------------------------------------------

        /// <summary>Боковые поля полосы главного меню: у шести кнопок (T110ae3) поля
        /// 0,046 H (35,88 в окне 1320x780), крайние кнопки на равных полях.</summary>
        [Fact]
        public void MainField_SideMargins_Menu()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Menu);
            });

            // меню в новой рамке (T110y1): полоса из шести по боковым полям 0,046 H
            // (35,88 в окне 1320), крайние кнопки на равных полях
            var field = layout.StripZones.OrderBy(z => z.X).ToList();
            Assert.Equal(6, field.Count);
            Assert.Equal(35.88, field.First().X, 2);
            Assert.Equal(35.88, layout.Width - field.Last().Right, 2);
        }
    }
}

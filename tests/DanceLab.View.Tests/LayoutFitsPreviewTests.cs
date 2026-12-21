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
using PlayerTrial;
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
    /// <summary>Режим показа (S106, T109o2): предложение показа и «Показ закончен».</summary>
    public class LayoutFitsPreviewTests
    {
        // ------------------------------------------------------------------
        // Экраны показа (S106, trial-dance-flow.md, T109o2): предложение показа
        // и «Показ закончен» — правило сетки, как у остальных экранов.
        // ------------------------------------------------------------------

        /// <summary>Предложение показа (S106, T109o2; рамка T110y3a): вопрос «Этот танец вы
        /// танцуете впервые. Посмотреть показ?» по центру поля содержания (не цель), полоса из
        /// двух кнопок — «Посмотреть» (подсвечена) и «Сразу танцевать» — цели жеста; целей
        /// четыре с шапкой.</summary>
        [Fact]
        public void PreviewOfferScreen_TwoButtons_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.PreviewOffer);
            });

            AssertFieldFits(layout, "Предложение показа");
            Assert.True(layout.Chrome.IsBandFrame, "предложение показа в новой рамке");
            Assert.Equal(0, layout.RowCount(2)); // вопрос — текст, целей нет
            Assert.Equal(2, layout.RowCount(3)); // полоса: «Посмотреть» и «Сразу танцевать»
            Assert.Equal(5, layout.TotalCount); // + две плашки шапки («‹ Записи», профиль)
            var watch = layout.Targets.FirstOrDefault(t => t.Name.Contains("Посмотреть"));
            var dance = layout.Targets.FirstOrDefault(t => t.Name.Contains("Сразу танцевать"));
            Assert.True(watch != null, "кнопка «Посмотреть» не найдена: " + string.Join(", ", layout.FieldNames));
            Assert.True(dance != null, "кнопка «Сразу танцевать» не найдена: " + string.Join(", ", layout.FieldNames));
            Assert.True(layout.Chrome.BandTitles[0] == "Посмотреть"
                    && layout.Chrome.BandTitles[1] == "Сразу танцевать",
                "полоса предложения: «Посмотреть» первая (подсвечена), «Сразу танцевать» вторая");
            Assert.Equal("Показ", layout.HeaderText);
            AssertPlates(layout, "Предложение показа");
        }

        /// <summary>«Показ закончен» (S106, T109o2; рамка T110y3a): карточка «Показ закончен»
        /// в поле содержания (не цель), полоса из двух кнопок — «Танцевать» (подсвечена) и
        /// «К трекам»; целей четыре с шапкой.</summary>
        [Fact]
        public void PreviewDoneScreen_TwoButtons_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.PreviewDone);
            });

            AssertFieldFits(layout, "Показ закончен");
            Assert.True(layout.Chrome.IsBandFrame, "«Показ закончен» в новой рамке");
            Assert.Equal(0, layout.RowCount(2)); // карточка — текст, целей нет
            Assert.Equal(2, layout.RowCount(3)); // полоса: «Танцевать» и «К трекам»
            Assert.Equal(5, layout.TotalCount); // + две плашки шапки
            var danceTile = layout.Targets.FirstOrDefault(t => t.Name.Contains("Танцевать"));
            var tracksTile = layout.Targets.FirstOrDefault(t => t.Name.Contains("К трекам"));
            Assert.True(danceTile != null, "кнопка «Танцевать» не найдена: " + string.Join(", ", layout.FieldNames));
            Assert.True(tracksTile != null, "кнопка «К трекам» не найдена: " + string.Join(", ", layout.FieldNames));
            Assert.True(layout.Chrome.BandTitles[0] == "Танцевать"
                    && layout.Chrome.BandTitles[1] == "К трекам",
                "полоса итогов показа: «Танцевать» первая (подсвечена), «К трекам» вторая");
            Assert.Equal("Показ закончен", layout.HeaderText);
            AssertPlates(layout, "Показ закончен");
        }
    }
}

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
    /// <summary>История, «Что потренировать» и «Мерки» (S147): страницы листания и таблица.</summary>
    public class LayoutFitsHistoryTests
    {
        /// <summary>«История» с одной страницей (S147): три попытки — три карточки ряда 1,
        /// листания нет (одна страница — кнопок нет). История из трёх попыток построена
        /// тестом: демо-история даёт сразу три страницы.</summary>
        [Fact]
        public void HistoryScreen_OnePage_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetHistory(ShortHistory());
                chrome.Show(PreGameScreen.History);
            });

            AssertFieldFits(layout, "История: три попытки, одна страница");
            Assert.Equal(3, layout.RowCount(2));
            Assert.Equal(0, layout.RowCount(4));
            Assert.Equal(3, layout.FieldCount);
            Assert.Equal(6, layout.TotalCount);
            AssertPlates(layout, "История: три попытки, одна страница");
        }

        /// <summary>«История» с несколькими страницами (S147; рамка T110y3a): демо-история
        /// (S68) — 22 попытки, пять страниц по пять; страница 1 — пять карточек ряда поля
        /// содержания, полосы нет, индикатор листания показан.</summary>
        [Fact]
        public void HistoryScreen_MultiPage_FirstPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome => DemoHistoryInto(chrome));

            AssertFieldFits(layout, "История: 22 попытки, страница 1");
            Assert.Equal(0, layout.Chrome.BandCount); // полосы нет, поле растянуто (T110y3a)
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(5, layout.FieldCount);
            Assert.Equal(8, layout.TotalCount);
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания показан");
            AssertPlates(layout, "История: 22 попытки, страница 1");
        }

        /// <summary>«История», третья страница (22 попытки — пять страниц по пять): пять
        /// карточек, обе стрелки индикатора (листание у края, T110y3a).</summary>
        [Fact]
        public void HistoryScreen_MultiPage_LastPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome => DemoHistoryInto(chrome), TurnRowForwardTwice);

            AssertFieldFits(layout, "История: 22 попытки, страница 3");
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(5, layout.FieldCount);
            Assert.Equal(8, layout.TotalCount);
            AssertPlates(layout, "История: 22 попытки, страница 3");
        }

        /// <summary>«Что потренировать» по пути окна (S147, T103d2b): SetHistory демо-истории,
        /// затем SetRecommendations с правилами ядра (Recommendations.Build по демо-истории и
        /// танцам каталога, как RefreshRecommendations окна) и SetAdvice. Правила дают до трёх
        /// вариантов — одна страница без листания.</summary>
        [Fact]
        public void NextUpScreen_WindowRecommendations_MainFieldFits()
        {
            var layout = BuildScreen(chrome => RecommendationsInto(chrome));

            AssertFieldFits(layout, "Что потренировать: варианты по демо-истории");
            Assert.Equal(3, layout.RowCount(2));
            Assert.Equal(0, layout.RowCount(4));
            Assert.Equal(3, layout.FieldCount);
            Assert.Equal(6, layout.TotalCount);
            AssertPlates(layout, "Что потренировать: варианты по демо-истории");
        }

        /// <summary>«Что потренировать» со страницей с листанием (S147; рамка T110y3a):
        /// правилами ядра больше трёх вариантов не даётся (MaxPicks), живым путём страница
        /// с листанием не строится; состояние построено тем же методом окна
        /// SetRecommendations со списком десяти вариантов — страница 1: пять карточек ряда
        /// поля содержания, полосы нет, индикатор листания показан.</summary>
        [Fact]
        public void NextUpScreen_MultiPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome => ManyRecommendationsInto(chrome));

            AssertFieldFits(layout, "Что потренировать: десять вариантов, страница 1");
            Assert.Equal(0, layout.Chrome.BandCount); // полосы нет, поле растянуто (T110y3a)
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(5, layout.FieldCount);
            Assert.Equal(8, layout.TotalCount);
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания показан");
            AssertPlates(layout, "Что потренировать: десять вариантов, страница 1");
        }

        /// <summary>«Мерки» (S147): таблица мерок выбранного игрока без целей жеста, кроме
        /// шапки; у демо-профиля «Демо» мерки валидны (RitualDemo.StanceMeasures) — шесть
        /// строк таблицы.</summary>
        [Fact]
        public void MeasuresScreen_TableWithoutTargets_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Measures);
            });

            AssertFieldFits(layout, "Мерки: таблица");
            Assert.Equal(0, layout.FieldCount);
            Assert.Equal(3, layout.TotalCount); // только плашки шапки
            AssertPlates(layout, "Мерки: таблица");
        }

        /// <summary>«Мерки», открытые плиткой с «Профиля» (S147; дефект критика T109ld2):
        /// живой путь «Профиль» — «Мерки» чистит ряды целей «Профиля», остаются две шапки,
        /// правило сетки проходит; прямой вход без «Профиля» покрывает предыдущий факт.</summary>
        [Fact]
        public void MeasuresScreen_AfterProfile_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profile);
                chrome.Show(PreGameScreen.Measures);
            });

            AssertFieldFits(layout, "Мерки после «Профиля»");
            Assert.Equal(0, layout.FieldCount);
            Assert.Equal(3, layout.TotalCount); // только плашки шапки
            AssertPlates(layout, "Мерки после «Профиля»");
        }
    }
}

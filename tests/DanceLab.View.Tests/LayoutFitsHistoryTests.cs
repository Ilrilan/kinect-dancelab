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
    /// <summary>История, «Что потренировать» и «Мерки» (S147): страницы листания и таблица;
    /// строка состояния — подсказка жеста и голоса (T112z-e3-c).</summary>
    public class LayoutFitsHistoryTests
    {
        /// <summary>Подсказка по общему правилу с голосом (S84): литерал строки состояния
        /// «Истории» и «Что потренировать» при включённых способах (T112z-e3-a-b).</summary>
        private const string Hint = "Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад · Голос: назовите команду";

        /// <summary>«История» с одной страницей (S147): три попытки — три карточки ряда 1,
        /// листания нет (одна страница — кнопок нет). История из трёх попыток построена
        /// тестом: демо-история даёт сразу три страницы.</summary>
        [Fact]
        public void HistoryScreen_OnePage_MainFieldFits()
        {
            string status = string.Empty;
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetHistory(ShortHistory());
                chrome.Show(PreGameScreen.History);
            }, (chrome, _) => status = chrome.StatusLineText); // внутри STA: свойство WPF

            AssertFieldFits(layout, "История: три попытки, одна страница");
            Assert.Equal(3, layout.RowCount(2));
            Assert.Equal(0, layout.RowCount(4));
            Assert.Equal(3, layout.FieldCount);
            Assert.Equal(6, layout.TotalCount);
            Assert.Equal(Hint, status);
            AssertPlates(layout, "История: три попытки, одна страница");
        }

        /// <summary>«История» с несколькими страницами (S147; рамка T110y3a): демо-история
        /// (S68) — 22 попытки, пять страниц по пять; страница 1 — пять карточек ряда поля
        /// содержания, полосы нет, индикатор листания показан; заголовок со счётом попыток,
        /// строка состояния — подсказка с индикатором страницы (T112z-e3-c).</summary>
        [Fact]
        public void HistoryScreen_MultiPage_FirstPage_MainFieldFits()
        {
            string status = string.Empty, header = string.Empty;
            var layout = BuildScreen(chrome => DemoHistoryInto(chrome), (chrome, _) =>
            {
                status = chrome.StatusLineText; // внутри STA: свойства WPF
                header = chrome.HeaderText;
            });

            AssertFieldFits(layout, "История: 22 попытки, страница 1");
            Assert.Equal(0, layout.Chrome.BandCount); // полосы нет, поле растянуто (T110y3a)
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(5, layout.FieldCount);
            Assert.Equal(8, layout.TotalCount);
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания показан");
            Assert.Equal("История: попыток 22", header);
            Assert.Equal("1 из 5 · " + Hint, status);
            AssertPlates(layout, "История: 22 попытки, страница 1");
        }

        /// <summary>Смена истории на открытом экране «История» (довесок T112z-e3-c-b):
        /// экран показан с короткой историей (одна страница), затем окно присылает
        /// демо-историю — SetHistory перестраивает экран (RebuildHistory): заголовок
        /// «История: попыток N» пересчитан и индикатор листания появился.</summary>
        [Fact]
        public void SetHistory_OnOpenScreen_UpdatesHeadingAndIndicator()
        {
            string headerBefore = string.Empty, headerAfter = string.Empty;
            var indicatorBefore = true;
            var indicatorAfter = false;
            BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetHistory(ShortHistory());
                chrome.Show(PreGameScreen.History);
            }, (chrome, _) =>
            {
                headerBefore = chrome.HeaderText; // внутри STA: свойства WPF
                indicatorBefore = chrome.PageIndicatorVisible;
                chrome.SetHistory(DemoHistory.Build()); // 22 попытки — пять страниц (S68)
                headerAfter = chrome.HeaderText;
                indicatorAfter = chrome.PageIndicatorVisible;
            });

            Assert.Equal("История: попыток 3", headerBefore);
            Assert.False(indicatorBefore, "одна страница — индикатора нет");
            Assert.Equal("История: попыток 22", headerAfter);
            Assert.True(indicatorAfter, "индикатор листания показан после смены истории");
        }

        /// <summary>«История», третья страница (22 попытки — пять страниц по пять): пять
        /// карточек, обе стрелки индикатора (листание у края, T110y3a); индикатор строки
        /// состояния сменился на «3 из 5» (T112z-e3-c).</summary>
        [Fact]
        public void HistoryScreen_MultiPage_LastPage_MainFieldFits()
        {
            string status = string.Empty;
            var layout = BuildScreen(chrome => DemoHistoryInto(chrome), (chrome, root) =>
            {
                TurnRowForwardTwice(chrome, root);
                status = chrome.StatusLineText; // внутри STA: свойство WPF
            });

            AssertFieldFits(layout, "История: 22 попытки, страница 3");
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(5, layout.FieldCount);
            Assert.Equal(8, layout.TotalCount);
            Assert.Equal("3 из 5 · " + Hint, status);
            AssertPlates(layout, "История: 22 попытки, страница 3");
        }

        /// <summary>«Что потренировать» по пути окна (S147, T103d2b): SetHistory демо-истории,
        /// затем SetRecommendations с правилами ядра (Recommendations.Build по демо-истории и
        /// танцам каталога, как RefreshRecommendations окна) и SetAdvice. Правила дают до трёх
        /// вариантов — одна страница без листания; строка состояния — подсказка жеста и голоса
        /// (T112z-e3-c).</summary>
        [Fact]
        public void NextUpScreen_WindowRecommendations_MainFieldFits()
        {
            string status = string.Empty;
            var layout = BuildScreen(chrome => RecommendationsInto(chrome),
                (chrome, _) => status = chrome.StatusLineText); // внутри STA: свойство WPF

            AssertFieldFits(layout, "Что потренировать: варианты по демо-истории");
            Assert.Equal(3, layout.RowCount(2));
            Assert.Equal(0, layout.RowCount(4));
            Assert.Equal(3, layout.FieldCount);
            Assert.Equal(6, layout.TotalCount);
            Assert.Equal(Hint, status);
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

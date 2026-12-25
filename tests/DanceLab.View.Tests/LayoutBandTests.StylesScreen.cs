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
        // ------------------------------------------------------------------
        // 2. «Стиль», страница 1: пять кнопок с листанием, индикатор показан.
        // ------------------------------------------------------------------

        [Fact]
        public void StylesScreen_Page1_PagedBand_WithIndicator()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                GameCatalogInto(chrome);
                chrome.Show(PreGameScreen.Styles);
            });

            Assert.True(layout.Chrome.IsBandFrame, "«Стиль» в новой рамке");
            Assert.Equal(5, layout.BandBounds.Count);
            var slots = StripMath.Slots(5, layout.Width, layout.Height, true);
            for (var i = 0; i < layout.BandBounds.Count; i++)
            {
                Assert.True(Math.Abs(layout.BandBounds[i].Width - slots[i].Width) <= Px,
                    "кнопка " + i + " стиля: ширина " + layout.BandBounds[i].Width.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось " + slots[i].Width.ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(layout.BandBounds[i].X - slots[i].X) <= Px,
                    "кнопка " + i + " стиля: X " + layout.BandBounds[i].X.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось " + slots[i].X.ToString("0.00", CultureInfo.InvariantCulture));
            }

            // поле с листанием 88,14 (0,113 H): первая кнопка от левого края площади
            Assert.True(Math.Abs(layout.BandBounds[0].X - 0.113 * layout.Height) <= Px,
                "поле листаемой полосы " + layout.BandBounds[0].X.ToString("0.00", CultureInfo.InvariantCulture)
                + ", ожидалось " + (0.113 * layout.Height).ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(layout.StripFits, "полоса «Стиля» не проходит Fits по BuildStrip");
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания не показан на странице 1");
            Assert.Equal(4, layout.Chrome.StylesPageCount);
            Assert.Equal(0, layout.Chrome.StylesPage);
            Assert.Equal(5, layout.Chrome.BandTitles.Count);
        }

        // ------------------------------------------------------------------
        // 2a. «Локинг» на второй странице «Стиля» (T110y3h, редакция 3): пять
        //     стилей на странице, «Локинг» седьмой в GenreOrder; листание
        //     TurnStylesPage(1) — тот же вызов, что окно делает в снимке
        //     gesture-point.
        // ------------------------------------------------------------------

        [Fact]
        public void StylesScreen_Locking_OnSecondPage_AfterTurnForward()
        {
            // состояние chrome читается и листается внутри STA-потока (BuildScreen):
            // снаружи доступны только обычные данные, снимаем их копиями
            (int PageBefore, int PageAfter, int PageCount, List<string> First, List<string> Second)? result = null;
            BuildScreen(RootWidth, chrome =>
            {
                GameCatalogInto(chrome);
                chrome.Show(PreGameScreen.Styles);
                var first = new List<string>(chrome.BandTitles);
                var pageBefore = chrome.StylesPage;
                var pageCount = chrome.StylesPageCount;
                // листание вперёд на одну страницу — вызов состояния gesture-point (T110y3h)
                chrome.TurnStylesPage(1);
                result = (pageBefore, chrome.StylesPage, pageCount, first, new List<string>(chrome.BandTitles));
            });

            Assert.True(result != null, "BuildScreen не выполнил feed");
            var state = result!.Value;
            // первая страница: пять кнопок, «Локинг» на ней нет (седьмой в GenreOrder)
            Assert.Equal(0, state.PageBefore);
            Assert.Equal(4, state.PageCount);
            Assert.Equal(5, state.First.Count);
            Assert.DoesNotContain("Локинг", state.First);
            // листание вперёд на страницу 2 показывает «Локинг»
            Assert.Equal(1, state.PageAfter);
            Assert.Contains("Локинг", state.Second);
        }

        // ------------------------------------------------------------------
        // 3. Узкое окно 1287 на 780: площадь 1,65 к 1, полоса помещается.
        // ------------------------------------------------------------------

        [Fact]
        public void NarrowArea_StylesBand_Fits_NotNarrowerThanQuarter()
        {
            var layout = BuildScreen(NarrowRootWidth, chrome =>
            {
                GameCatalogInto(chrome);
                chrome.Show(PreGameScreen.Styles);
            });

            Assert.True(layout.StripFits, "полоса «Стиля» на площади 1,65 к 1 не проходит Fits");
            var minSide = GestureTargetsMath.MinZoneFrac * layout.Height;
            foreach (var bound in layout.BandBounds)
            {
                Assert.True(bound.Width >= minSide - Px,
                    "кнопка полосы уже 0,25 H: " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture));
            }
        }
    }
}

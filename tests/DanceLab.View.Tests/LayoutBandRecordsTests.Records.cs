using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutBandRecordsHelpers;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка рамки «Кнопки снизу» для экранов задачи T110y3a
    /// (specs/player/trial-layout-gesture.md, «Считалка», S141, S144, S147, S149-S151,
    /// контракт «Безоконная проверка раскладки»): «Записи» (вкладки класса в полосе, ряд
    /// карточек по StripMath.Row(5, W, H, paged) в поле содержания, листание у края),
    /// «История» и «Что потренировать» (полоса свёрнута, страницы по пять, кольца индикатора
    /// на высоте ряда), «Мерки» (таблица в поле содержания), обучение (наставник и текст
    /// шага в поле содержания, «Пропустить» и «Нажмите жестом» в полосе), предложение показа
    /// и «Показ закончен» (вопрос/карточка в поле содержания, полоса из двух). Стиль — как
    /// у LayoutBandTests: экран строится в корне 1320 на 780 в потоке STA без окна
    /// (StaRunner), цели собираются по правилу окна, зоны полосы и ряда — по BuildStrip.
    /// Вспомогательные методы продублированы в классе: общих помощников между файлами
    /// тестов задача не заводит.
    /// </summary>
    public partial class LayoutBandRecordsTests
    {
        /// <summary>Ширина узкого окна (площадь 1,65 к 1, «Считалка»): 1287 на 780.</summary>
        private const double NarrowRootWidth = 1287.0;

        // ------------------------------------------------------------------
        // 1. «Записи»: вкладки класса в полосе, ряд карточек по StripMath.Row.
        // ------------------------------------------------------------------

        /// <summary>«Записи» LO (S144, T110y3a): полоса — три вкладки («Базовые 6»,
        /// «Продвинутые N», «Полные N»), ряд карточек в поле содержания — верх 0,295 H,
        /// высота 0,308 H, пять карточек шириной 209,4 (страница с листанием), Fits ряда
        /// по BuildStrip, отступ ряда от плашек шапки и полосы не меньше 0,10 H.</summary>
        [Fact]
        public void RecordsScreen_TabsInBand_CardsRow_ByStripMath()
        {
            var layout = BuildScreen(RootWidth, chrome => RecordsInto(chrome));

            Assert.True(layout.Chrome.IsBandFrame, "«Записи» в новой рамке");
            Assert.Equal(3, layout.BandBounds.Count); // «Базовые 6», «Продвинутые», «Полные»
            Assert.Equal(5, layout.RowBounds.Count); // страница 1 — пять карточек
            var slots = StripMath.Row(5, layout.Width, layout.Height, paged: true);
            for (var i = 0; i < layout.RowBounds.Count; i++)
            {
                var bound = layout.RowBounds[i];
                Assert.True(Math.Abs(bound.X - slots[i].X) <= Px,
                    "карточка " + i + ": X " + bound.X.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидался слот ряда " + slots[i].X.ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(bound.Width - 209.4) <= Px,
                    "карточка " + i + ": ширина " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось 209,4 (поле ряда с листанием 0,113 H)");
                Assert.True(Math.Abs(bound.Y - StripMath.RowTopFrac * layout.Height) <= Px,
                    "карточка " + i + ": верх " + bound.Y.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидался 0,295 H");
                Assert.True(Math.Abs(bound.Height - StripMath.RowHeightFrac * layout.Height) <= Px,
                    "карточка " + i + ": высота " + bound.Height.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалась 0,308 H");
            }

            Assert.True(layout.RowFits, "ряд карточек «Записей» не проходит Fits по BuildStrip");
            Assert.True(layout.StripFits, "полоса вкладок «Записей» не проходит Fits по BuildStrip");

            // отступ ряда от зон шапки и полосы не меньше 0,10 H (S141, бриф T110y3a)
            var minGap = GestureTargetsMath.GapFrac * layout.Height;
            var rowTop = layout.RowBounds.Min(b => b.Y);
            var rowBottom = layout.RowBounds.Max(b => b.Bottom);
            foreach (var plate in layout.HeaderPlateRects)
            {
                Assert.True(rowTop - plate.Bottom >= minGap - Px,
                    "ряд карточек ближе 0,10 H к плашке шапки: зазор "
                    + (rowTop - plate.Bottom).ToString("0.0", CultureInfo.InvariantCulture));
            }

            Assert.True(StripMath.BandTopFrac * layout.Height - rowBottom >= minGap - Px,
                "ряд карточек ближе 0,10 H к полосе: зазор "
                + (StripMath.BandTopFrac * layout.Height - rowBottom).ToString("0.0", CultureInfo.InvariantCulture));
        }

        /// <summary>Листание «Записей» (S144, S149, T110y3a): страница 2 — оставшаяся одна
        /// карточка (шесть базовых по пять на страницу), «‹» и «›» индикатора по краям;
        /// смена вкладки ведёт первую страницу; кольца индикатора — по центру вертикали
        /// ряда карточек в боковых полях 0,113 H.</summary>
        [Fact]
        public void RecordsScreen_TurnPage_SecondPage_TabResets()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                RecordsInto(chrome);
                chrome.TurnPage(1); // листание у края (S149)
            });

            Assert.Equal(1, layout.Chrome.RecordsPage);
            Assert.Equal(2, layout.Chrome.RecordsPageCount);
            Assert.Single(layout.RowBounds); // 6 карточек базовых: страница 2 — одна
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания не показан на странице 2");

            // кольца на высоте ряда: на странице 2 видно только кольцо «‹»
            Assert.Single(layout.RingRects);
            var ring = layout.RingRects[0];
            var rowCenterY = (StripMath.RowTopFrac + StripMath.RowHeightFrac / 2.0) * layout.Height;
            Assert.True(Math.Abs((ring.Top + ring.Bottom) / 2.0 - rowCenterY) <= Px,
                "кольцо индикатора не по центру ряда: центр "
                + ((ring.Top + ring.Bottom) / 2.0).ToString("0.00", CultureInfo.InvariantCulture)
                + ", ожидался " + rowCenterY.ToString("0.00", CultureInfo.InvariantCulture));
            var margin = 0.113 * layout.Height;
            Assert.True(Math.Abs((ring.Left + ring.Right) / 2.0 - (layout.Width - margin / 2.0)) <= Px
                    || Math.Abs((ring.Left + ring.Right) / 2.0 - margin / 2.0) <= Px,
                "кольцо индикатора не в боковом поле ряда");

            // вкладка сбрасывает на первую страницу (S144)
            var first = BuildScreen(RootWidth, chrome =>
            {
                RecordsInto(chrome);
                chrome.TurnPage(1);
                chrome.SetClass(true); // «Продвинутые»
            });
            Assert.Equal(0, first.Chrome.RecordsPage);
            Assert.Equal(5, first.RowBounds.Count);
        }

        /// <summary>«Записи» на узкой площади 1287 на 780 (1,65 к 1): ряд карточек и полоса
        /// вкладок проходят Fits по BuildStrip.</summary>
        [Fact]
        public void RecordsScreen_NarrowRoot_Fits()
        {
            var layout = BuildScreen(NarrowRootWidth, chrome => RecordsInto(chrome));

            Assert.True(layout.Chrome.IsBandFrame, "«Записи» в новой рамке");
            Assert.True(layout.StripFits, "полоса вкладок на площади 1,65 к 1 не проходит Fits");
            Assert.True(layout.RowFits, "ряд карточек на площади 1,65 к 1 не проходит Fits");
        }
    }
}

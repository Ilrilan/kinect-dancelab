using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Слоты полосы кнопок и ряда карточек (specs/player/layout-gesture.md, «Считалка» и
    /// подраздел «Ядро»; S100, задача T110y0). Ожидания — числа спеки для окна 1320 на 780.
    /// </summary>
    public class StripMathTests
    {
        /// <summary>Окно из спеки: 1320 на 780.</summary>
        private const double Width = 1320.0;

        private const double Height = 780.0;

        /// <summary>Допуск сравнений из задачи (0,01 пикселя).</summary>
        private const double Eps = 0.01;

        private static void AssertZone(Zone zone, double x, double y, double width, double height, string message)
        {
            Assert.True(Math.Abs(zone.X - x) <= Eps, message + ": X " + zone.X);
            Assert.True(Math.Abs(zone.Y - y) <= Eps, message + ": Y " + zone.Y);
            Assert.True(Math.Abs(zone.Width - width) <= Eps, message + ": ширина " + zone.Width);
            Assert.True(Math.Abs(zone.Height - height) <= Eps, message + ": высота " + zone.Height);
        }

        /// <summary>Сумма ширин слотов и зазоров между ними.</summary>
        private static double SumWidthsAndGaps(IReadOnlyList<Zone> slots)
        {
            var sum = 0.0;
            for (var i = 0; i < slots.Count; i++)
            {
                sum += slots[i].Width;
                if (i > 0)
                {
                    sum += slots[i].X - slots[i - 1].Right;
                }
            }

            return sum;
        }

        [Fact]
        public void Contract_NumbersMatchSpec()
        {
            Assert.Equal(0.774, StripMath.BandTopFrac);
            Assert.Equal(0.164, StripMath.BandHeightFrac);
            Assert.Equal(0.295, StripMath.RowTopFrac);
            Assert.Equal(0.308, StripMath.RowHeightFrac);
            Assert.Equal(6, StripMath.MaxSlots);
            Assert.Equal(0.165, StripMath.ExplainTopFrac);
            // Верх поля содержания: RowTopFrac минус ExplainTopFrac = 0,13 (T112z-e3-e).
            Assert.Equal(0.13, StripMath.RowTopFrac - StripMath.ExplainTopFrac, 12);
        }

        [Fact]
        public void Slots_FiveButtons_StripFromLeftMargin()
        {
            // Счёт по контракту: m = 0,062 · 780 = 48,36; g = 0,031 · 780 = 24,18;
            // слот = (1320 − 2·48,36 − 4·24,18) / 5 = 225,312. (В прозе спеки числа даны
            // округлённо — 48; 297,6; …; 225,6 — от целых 48 и 24 пикселя; см. отчёт T110y0.)
            var slots = StripMath.Slots(5, Width, Height, paged: false);

            Assert.Equal(5, slots.Count);
            AssertZone(slots[0], 48.36, 603.72, 225.312, 127.92, "первая кнопка");
            AssertZone(slots[1], 297.852, 603.72, 225.312, 127.92, "вторая кнопка");
            AssertZone(slots[2], 547.344, 603.72, 225.312, 127.92, "третья кнопка");
            AssertZone(slots[3], 796.836, 603.72, 225.312, 127.92, "четвёртая кнопка");
            AssertZone(slots[4], 1046.328, 603.72, 225.312, 127.92, "пятая кнопка");
            Assert.True(Math.Abs(slots[4].Right - (Width - 48.36)) <= Eps, "полоса до правого поля");
        }

        [Fact]
        public void Slots_FourButtons()
        {
            // Слот = (1320 − 2·48,36 − 3·24,18) / 4 = 287,685 (спека округляет до 288).
            var slots = StripMath.Slots(4, Width, Height, paged: false);

            Assert.Equal(4, slots.Count);
            AssertZone(slots[0], 48.36, 603.72, 287.685, 127.92, "первая кнопка");
            AssertZone(slots[1], 360.225, 603.72, 287.685, 127.92, "вторая кнопка");
            AssertZone(slots[2], 672.09, 603.72, 287.685, 127.92, "третья кнопка");
            AssertZone(slots[3], 983.955, 603.72, 287.685, 127.92, "четвёртая кнопка");
        }

        [Fact]
        public void Slots_SixButtons_DenseMarginsAndGaps()
        {
            // Шесть без листания: m = 0,046 · 780 = 35,88; g = 0,019 · 780 = 14,82;
            // слот = (1320 − 2·35,88 − 5·14,82) / 6 = 195,69 ≥ 0,25 H — ветка минимума не включается.
            // Спека округляет: 195,7; 35,9; 14,8.
            var slots = StripMath.Slots(6, Width, Height, paged: false);

            Assert.Equal(6, slots.Count);
            AssertZone(slots[0], 35.88, 603.72, 195.69, 127.92, "первая кнопка");
            AssertZone(slots[1], 246.39, 603.72, 195.69, 127.92, "вторая кнопка");
            AssertZone(slots[2], 456.9, 603.72, 195.69, 127.92, "третья кнопка");
            AssertZone(slots[3], 667.41, 603.72, 195.69, 127.92, "четвёртая кнопка");
            AssertZone(slots[4], 877.92, 603.72, 195.69, 127.92, "пятая кнопка");
            AssertZone(slots[5], 1088.43, 603.72, 195.69, 127.92, "шестая кнопка");
            Assert.True(Math.Abs(slots[5].Right - (Width - 35.88)) <= Eps, "полоса до правого поля");
        }

        [Fact]
        public void Slots_ThreeButtons_CappedAndCentered()
        {
            // Слот по формуле 391,64 шире 0,50 H = 390: приравнивается, ряд центрируется с зазором g.
            // Длина ряда 3·390 + 2·24,18 = 1218,36; начало (1320 − 1218,36) / 2 = 50,82.
            var slots = StripMath.Slots(3, Width, Height, paged: false);

            Assert.Equal(3, slots.Count);
            AssertZone(slots[0], 50.82, 603.72, 390.0, 127.92, "первая кнопка");
            AssertZone(slots[1], 465.0, 603.72, 390.0, 127.92, "вторая кнопка");
            AssertZone(slots[2], 879.18, 603.72, 390.0, 127.92, "третья кнопка");
            Assert.True(Math.Abs(slots[0].X - (Width - slots[2].Right)) <= Eps, "поля слева и справа равны");
        }

        [Fact]
        public void Slots_OneButton_CappedAndCentered()
        {
            // Одна кнопка не шире 0,50 H: слот 390, по центру (X = 465).
            var slots = StripMath.Slots(1, Width, Height, paged: false);

            Assert.Single(slots);
            AssertZone(slots[0], 465.0, 603.72, 390.0, 127.92, "одна кнопка");
        }

        [Fact]
        public void Slots_TwoButtons_CappedAndCentered()
        {
            // Две кнопки (замечание критика K3): m = 48,36; g = 24,18; слот по формуле
            // (1320 − 96,72 − 24,18) / 2 = 599,55 шире 0,50 H = 390 — приравнивается,
            // ряд центрируется: начало (1320 − 804,18) / 2 = 257,91.
            var eps = 0.02;
            var slots = StripMath.Slots(2, Width, Height, paged: false);

            Assert.Equal(2, slots.Count);
            Assert.True(Math.Abs(slots[0].X - 257.91) <= eps, "первая кнопка: X " + slots[0].X);
            Assert.True(Math.Abs(slots[1].X - 672.09) <= eps, "вторая кнопка: X " + slots[1].X);
            Assert.True(Math.Abs(slots[0].Width - 390.0) <= eps, "первая кнопка: ширина " + slots[0].Width);
            Assert.True(Math.Abs(slots[1].Width - 390.0) <= eps, "вторая кнопка: ширина " + slots[1].Width);
        }

        [Fact]
        public void Slots_PagedFiveButtons_WideMargins()
        {
            // С листанием: m = 0,113 · 780 = 88,14; g = 24,18; слот = (1320 − 176,28 − 96,72) / 5 = 209,4.
            var slots = StripMath.Slots(5, Width, Height, paged: true);

            Assert.Equal(5, slots.Count);
            AssertZone(slots[0], 88.14, 603.72, 209.4, 127.92, "первая кнопка");
            AssertZone(slots[1], 321.72, 603.72, 209.4, 127.92, "вторая кнопка");
            AssertZone(slots[2], 555.3, 603.72, 209.4, 127.92, "третья кнопка");
            AssertZone(slots[3], 788.88, 603.72, 209.4, 127.92, "четвёртая кнопка");
            AssertZone(slots[4], 1022.46, 603.72, 209.4, 127.92, "пятая кнопка");
            Assert.True(Math.Abs(slots[4].Right - (Width - 88.14)) <= Eps, "полоса до правого поля");
        }

        [Fact]
        public void Slots_SixButtonsInNarrowWindow_SlotAtMinimumGapFromRemainder()
        {
            // Площадь 1,65 к 1: 1287 на 780. Общий слот (1287 − 71,76 − 74,1) / 6 = 190,19 меньше
            // 0,25 H = 195: слот приравнивается к минимуму, зазор — остаток
            // (1287 − 71,76 − 6·195) / 5 = 9,048 (спека округляет до 9,0).
            var slots = StripMath.Slots(6, 1287.0, Height, paged: false);

            Assert.Equal(6, slots.Count);
            AssertZone(slots[0], 35.88, 603.72, 195.0, 127.92, "первая кнопка");
            AssertZone(slots[1], 239.928, 603.72, 195.0, 127.92, "вторая кнопка");
            AssertZone(slots[2], 443.976, 603.72, 195.0, 127.92, "третья кнопка");
            AssertZone(slots[3], 648.024, 603.72, 195.0, 127.92, "четвёртая кнопка");
            AssertZone(slots[4], 852.072, 603.72, 195.0, 127.92, "пятая кнопка");
            AssertZone(slots[5], 1056.12, 603.72, 195.0, 127.92, "шестая кнопка");
            var gap = slots[1].X - slots[0].Right;
            Assert.True(Math.Abs(gap - 9.048) <= Eps, "зазор из остатка " + gap);
            Assert.True(slots[0].Width >= GestureTargetsMath.MinZoneFrac * Height - Eps, "кнопка не уже 0,25 H");
        }

        [Fact]
        public void Row_SameXAndWidths_RowTopAndHeight()
        {
            // Ряд карточек: те же X и ширины, что у полосы; Y = 0,295 · 780 = 230,1,
            // высота = 0,308 · 780 = 240,24.
            var strip = StripMath.Slots(5, Width, Height, paged: false);
            var row = StripMath.Row(5, Width, Height, paged: false);

            Assert.Equal(strip.Count, row.Count);
            for (var i = 0; i < row.Count; i++)
            {
                Assert.True(Math.Abs(row[i].X - strip[i].X) <= Eps, "ряд " + i + ": X");
                Assert.True(Math.Abs(row[i].Width - strip[i].Width) <= Eps, "ряд " + i + ": ширина");
            }

            AssertZone(row[0], 48.36, 230.1, 225.312, 240.24, "первая карточка");
            AssertZone(row[4], 1046.328, 230.1, 225.312, 240.24, "пятая карточка");
        }

        [Fact]
        public void Slots_SumOfWidthsAndGaps_MatchesWidthMinusMargins()
        {
            // Сумма ширин и зазоров равна W минус удвоенное поле; у рядов по центру (3 и 1 кнопка)
            // сумма равна длине ряда (кнопки не шире 0,50 H).
            var sum5 = SumWidthsAndGaps(StripMath.Slots(5, Width, Height, paged: false));
            Assert.True(Math.Abs(sum5 - (Width - 2.0 * 48.36)) <= Eps, "пять: " + sum5);

            var sum4 = SumWidthsAndGaps(StripMath.Slots(4, Width, Height, paged: false));
            Assert.True(Math.Abs(sum4 - (Width - 2.0 * 48.36)) <= Eps, "четыре: " + sum4);

            var sum6 = SumWidthsAndGaps(StripMath.Slots(6, Width, Height, paged: false));
            Assert.True(Math.Abs(sum6 - (Width - 2.0 * 35.88)) <= Eps, "шесть: " + sum6);

            var sumPaged5 = SumWidthsAndGaps(StripMath.Slots(5, Width, Height, paged: true));
            Assert.True(Math.Abs(sumPaged5 - (Width - 2.0 * 88.14)) <= Eps, "пять с листанием: " + sumPaged5);

            var sum3 = SumWidthsAndGaps(StripMath.Slots(3, Width, Height, paged: false));
            Assert.True(Math.Abs(sum3 - (3.0 * 390.0 + 2.0 * 24.18)) <= Eps, "три по центру: " + sum3);

            var sum1 = SumWidthsAndGaps(StripMath.Slots(1, Width, Height, paged: false));
            Assert.True(Math.Abs(sum1 - 390.0) <= Eps, "одна по центру: " + sum1);

            var sum6Narrow = SumWidthsAndGaps(StripMath.Slots(6, 1287.0, Height, paged: false));
            Assert.True(Math.Abs(sum6Narrow - (1287.0 - 2.0 * 35.88)) <= Eps, "шесть в узком окне: " + sum6Narrow);
        }

        [Fact]
        public void Slots_CountOutOfRange_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => StripMath.Slots(0, Width, Height, paged: false));
            Assert.Throws<ArgumentOutOfRangeException>(() => StripMath.Slots(7, Width, Height, paged: false));
            Assert.Throws<ArgumentOutOfRangeException>(() => StripMath.Row(0, Width, Height, paged: false));
            Assert.Throws<ArgumentOutOfRangeException>(() => StripMath.Row(7, Width, Height, paged: false));
        }
    }
}

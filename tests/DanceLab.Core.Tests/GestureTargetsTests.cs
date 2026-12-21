using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Зоны целей жеста (specs/player/trial-gesture-targets.md, «Ядро: размеры целей»):
    /// построение зон, зазор, обрезка краями, выбор курсором, допустимость экрана.
    /// </summary>
    public class GestureTargetsTests
    {
        /// <summary>Окно из спеки: 1320 на 780; минимальная сторона зоны 0.25 · 780 = 195.</summary>
        private const double Width = 1320.0;

        private const double Height = 780.0;
        private const double MinSide = 195.0;
        private const double Gap = 78.0;
        private const double Eps = 1e-9;

        private static void AssertZone(Zone zone, double x, double y, double width, double height, string message)
        {
            Assert.True(Math.Abs(zone.X - x) <= Eps, message + ": X " + zone.X);
            Assert.True(Math.Abs(zone.Y - y) <= Eps, message + ": Y " + zone.Y);
            Assert.True(Math.Abs(zone.Width - width) <= Eps, message + ": ширина " + zone.Width);
            Assert.True(Math.Abs(zone.Height - height) <= Eps, message + ": высота " + zone.Height);
        }

        [Fact]
        public void Contract_NumbersMatchSpec()
        {
            Assert.Equal(0.25, GestureTargetsMath.MinZoneFrac);
            Assert.Equal(0.10, GestureTargetsMath.GapFrac);
            Assert.Equal(0.011, GestureTargetsMath.StripGapFrac);
            Assert.Equal(0.015, GestureTargetsMath.HystFrac);
            Assert.Equal(13, GestureTargetsMath.MaxTargets);
        }

        [Fact]
        public void Build_OneButton_GivesMinimalZoneCenteredOnButton()
        {
            // Кнопка 100 на 50 с центром (660, 390).
            var bounds = new[] { new Zone(610.0, 365.0, 100.0, 50.0) };

            var zones = GestureTargetsMath.Build(bounds, Width, Height);

            Assert.Single(zones);
            AssertZone(zones[0], 660.0 - MinSide / 2.0, 390.0 - MinSide / 2.0, MinSide, MinSide, "одна кнопка");
        }

        [Fact]
        public void Build_LargeButton_KeepsButtonSize()
        {
            // Кнопка 300 на 400 больше минимальной зоны: ширина и высота не меньше кнопки.
            var bounds = new[] { new Zone(510.0, 190.0, 300.0, 400.0) };

            var zones = GestureTargetsMath.Build(bounds, Width, Height);

            Assert.Single(zones);
            AssertZone(zones[0], 510.0, 190.0, 300.0, 400.0, "крупная кнопка");
        }

        [Fact]
        public void Build_TwoButtonsInRow100Apart_Gap78BetweenZones()
        {
            // Кнопки 100 на 50 в ряд, центры (610, 390) и (710, 390): 100 между центрами.
            var bounds = new[]
            {
                new Zone(560.0, 365.0, 100.0, 50.0),
                new Zone(660.0, 365.0, 100.0, 50.0)
            };

            var zones = GestureTargetsMath.Build(bounds, Width, Height);

            Assert.Equal(2, zones.Count);
            var gapBetween = zones[1].X - zones[0].Right;
            Assert.True(Math.Abs(gapBetween - Gap) <= Eps, "зазор " + gapBetween);
        }

        [Fact]
        public void Build_ZoneAtWindowEdge_ClippedByEdge()
        {
            // Кнопка 100 на 50 с центром (30, 390): зона 195 шириной выходит за левый край.
            var bounds = new[] { new Zone(-20.0, 365.0, 100.0, 50.0) };

            var zones = GestureTargetsMath.Build(bounds, Width, Height);

            Assert.Single(zones);
            AssertZone(zones[0], 0.0, 390.0 - MinSide / 2.0, 30.0 + MinSide / 2.0, MinSide, "обрезка краем");
        }

        [Fact]
        public void Pick_PointInZoneAndOnBorder_NearestCenterWins()
        {
            // Зоны [0..100] и [100..300] по ширине, центры (50, 50) и (200, 50).
            var zones = new[]
            {
                new Zone(0.0, 0.0, 100.0, 100.0),
                new Zone(100.0, 0.0, 200.0, 100.0)
            };

            // Центр первой зоны.
            Assert.Equal(0, GestureTargetsMath.Pick(zones, 50.0, 50.0));

            // Граница двух зон: до центра первой 50, до центра второй 100 — первая.
            Assert.Equal(0, GestureTargetsMath.Pick(zones, 100.0, 50.0));

            // Внутри второй зоны.
            Assert.Equal(1, GestureTargetsMath.Pick(zones, 250.0, 50.0));

            // Обратный случай: на границе ближе центр второй зоны.
            var reversed = new[]
            {
                new Zone(0.0, 0.0, 200.0, 100.0),
                new Zone(200.0, 0.0, 100.0, 100.0)
            };
            Assert.Equal(1, GestureTargetsMath.Pick(reversed, 200.0, 50.0));
        }

        [Fact]
        public void Pick_PointOutsideAllZones_ReturnsMinusOne()
        {
            var zones = new[]
            {
                new Zone(0.0, 0.0, 100.0, 100.0),
                new Zone(100.0, 0.0, 200.0, 100.0)
            };

            Assert.Equal(-1, GestureTargetsMath.Pick(zones, 350.0, 50.0));
            Assert.Equal(-1, GestureTargetsMath.Pick(zones, 50.0, 150.0));
            Assert.Equal(-1, GestureTargetsMath.Pick(new Zone[0], 50.0, 50.0));
        }

        [Fact]
        public void Pick_PointInGapBetweenBuiltZones_ReturnsMinusOne()
        {
            // Две кнопки в ряд с центрами в 100: между зонами зазор 78, точка в зазоре вне зон.
            var bounds = new[]
            {
                new Zone(560.0, 365.0, 100.0, 50.0),
                new Zone(660.0, 365.0, 100.0, 50.0)
            };

            var zones = GestureTargetsMath.Build(bounds, Width, Height);

            Assert.Equal(-1, GestureTargetsMath.Pick(zones, 660.0, 390.0));
        }

        [Fact]
        public void Fits_NineZonesOfGrid3x3_True()
        {
            // Девять зон 195 на 195 с шагом 273 (зона плюс зазор), центры в окне 1320 на 780.
            var zones = new List<Zone>();
            double[] xs = { 387.0, 660.0, 933.0 };
            double[] ys = { 117.0, 390.0, 663.0 };
            foreach (var y in ys)
            {
                foreach (var x in xs)
                {
                    zones.Add(new Zone(x - MinSide / 2.0, y - MinSide / 2.0, MinSide, MinSide));
                }
            }

            Assert.True(GestureTargetsMath.Fits(zones, Height));
        }

        [Fact]
        public void Build_Grid3x3OfButtons_FitsTrue()
        {
            // Кнопки 100 на 50 на сетке с шагом 273: зазор между зонами ровно 78, зоны не подрезаются.
            var bounds = new List<Zone>();
            double[] xs = { 387.0, 660.0, 933.0 };
            double[] ys = { 117.0, 390.0, 663.0 };
            foreach (var y in ys)
            {
                foreach (var x in xs)
                {
                    bounds.Add(new Zone(x - 50.0, y - 25.0, 100.0, 50.0));
                }
            }

            var zones = GestureTargetsMath.Build(bounds, Width, Height);

            Assert.Equal(9, zones.Count);
            foreach (var zone in zones)
            {
                Assert.True(Math.Abs(zone.Width - MinSide) <= Eps, "ширина зоны сетки " + zone.Width);
                Assert.True(Math.Abs(zone.Height - MinSide) <= Eps, "высота зоны сетки " + zone.Height);
            }

            Assert.True(GestureTargetsMath.Fits(zones, Height));
        }

        [Fact]
        public void Fits_ThirteenZones_TrueByCount()
        {
            // Тринадцать зон 195 на 195, разнесённые шире любого окна: ровно MaxTargets —
            // 12 плюс кнопка «Нет» в шапке (S155); по числу проходят; ширина окна в Fits не входит.
            var zones = new List<Zone>();
            for (var i = 0; i < 13; i++)
            {
                zones.Add(new Zone(i * 1000.0, 0.0, MinSide, MinSide));
            }

            Assert.Equal(13, zones.Count);
            Assert.True(GestureTargetsMath.Fits(zones, Height));
        }

        [Fact]
        public void Fits_FourteenZones_FalseByCount()
        {
            // Четырнадцать зон 195 на 195: больше MaxTargets (13 с кнопкой «Нет», S155).
            var zones = new List<Zone>();
            for (var i = 0; i < 14; i++)
            {
                zones.Add(new Zone(i * 1000.0, 0.0, MinSide, MinSide));
            }

            Assert.Equal(14, zones.Count);
            Assert.False(GestureTargetsMath.Fits(zones, Height));
        }

        [Fact]
        public void Fits_RowOfButtonsWithStep40_False()
        {
            // Десять кнопок 100 на 50 с шагом 40: зоны подрезаются зазором ниже минимальной стороны.
            var bounds = new List<Zone>();
            for (var i = 0; i < 10; i++)
            {
                bounds.Add(new Zone(100.0 + i * 40.0, 365.0, 100.0, 50.0));
            }

            var zones = GestureTargetsMath.Build(bounds, Width, Height);

            Assert.False(GestureTargetsMath.Fits(zones, Height));
        }

        [Fact]
        public void Build_PairSeparatedOnOneAxis_NotPushed()
        {
            // Зазор по горизонтали 17.5 (меньше 78), по вертикали ровно 78: зоны уже разведены,
            // отодвигать не нужно — ширины остаются 400 и 195.
            var bounds = new[]
            {
                new Zone(0.0, 102.5, 400.0, 195.0),
                new Zone(417.5, 375.5, 195.0, 195.0)
            };

            var zones = GestureTargetsMath.Build(bounds, Width, Height);

            Assert.Equal(2, zones.Count);
            AssertZone(zones[0], 0.0, 102.5, 400.0, 195.0, "зона A не сжата");
            AssertZone(zones[1], 417.5, 375.5, 195.0, 195.0, "зона B не сжата");
        }

        [Fact]
        public void Build_TwoZonesInRowGap40_PushedToGap78()
        {
            // Две зоны 195 на 195 в ряд с зазором 40 (меньше 78) и совпадающими Y:
            // раздвигаются, итоговый зазор 78, каждая сжата на 19 по ширине.
            var bounds = new[]
            {
                new Zone(400.0, 292.5, 195.0, 195.0),
                new Zone(635.0, 292.5, 195.0, 195.0)
            };

            var zones = GestureTargetsMath.Build(bounds, Width, Height);

            Assert.Equal(2, zones.Count);
            AssertZone(zones[0], 400.0, 292.5, 176.0, 195.0, "левая сжата на 19");
            AssertZone(zones[1], 654.0, 292.5, 176.0, 195.0, "правая сжата на 19");
            var gapBetween = zones[1].X - zones[0].Right;
            Assert.True(Math.Abs(gapBetween - Gap) <= Eps, "зазор " + gapBetween);
        }

        [Fact]
        public void Build_PairOverlappingBothAxes_PushedAlongMainAxis()
        {
            // Зоны перекрываются по обеим осям; центры разнесены сильнее по горизонтали
            // (150 против 100): раздвигаются вдоль главной оси, зазор по ней 78.
            var bounds = new[]
            {
                new Zone(500.0, 300.0, 195.0, 195.0),
                new Zone(650.0, 400.0, 195.0, 195.0)
            };

            var zones = GestureTargetsMath.Build(bounds, Width, Height);

            Assert.Equal(2, zones.Count);
            AssertZone(zones[0], 500.0, 300.0, 133.5, 195.0, "левая отодвинута вправо");
            AssertZone(zones[1], 711.5, 400.0, 133.5, 195.0, "правая отодвинута влево");
            var gapBetween = zones[1].X - zones[0].Right;
            Assert.True(Math.Abs(gapBetween - Gap) <= Eps, "зазор " + gapBetween);
        }

        [Fact]
        public void BuildStrip_BandButton_ZoneRaisedToMinimumAndCentered()
        {
            // Кнопка полосы из «Считалки» (в окне 1320 на 780): высота зоны 0,25 H = 195,
            // центр на кнопке: Y = 603,72 + 127,92/2 − 195/2 = 570,18; ширина — границы кнопки.
            var bounds = new[] { new Zone(48.0, 603.72, 225.6, 127.92) };

            var zones = GestureTargetsMath.BuildStrip(bounds, Width, Height);

            Assert.Single(zones);
            AssertZone(zones[0], 48.0, 570.18, 225.6, 195.0, "зона кнопки полосы");
        }

        [Fact]
        public void BuildStrip_TwoAdjacentButtons_GapBetweenZonesKept()
        {
            // Соседние кнопки полосы с зазором 24: зоны не расталкиваются, зазор между зонами 24
            // (внутри полосы зазор задан раскладкой, 0,011-0,031 H, S100).
            var bounds = new[]
            {
                new Zone(48.0, 603.72, 225.6, 127.92),
                new Zone(297.6, 603.72, 225.6, 127.92)
            };

            var zones = GestureTargetsMath.BuildStrip(bounds, Width, Height);

            Assert.Equal(2, zones.Count);
            var gapBetween = zones[1].X - zones[0].Right;
            Assert.True(Math.Abs(gapBetween - 24.0) <= Eps, "зазор " + gapBetween);
        }

        [Fact]
        public void BuildStrip_RowButton_ZoneEqualsButton()
        {
            // Карточка ряда (высота 240,24 больше 0,25 H): зона равна кнопке по всем сторонам.
            var row = StripMath.Row(5, Width, Height, paged: false);
            var bound = row[0];

            var zones = GestureTargetsMath.BuildStrip(new[] { bound }, Width, Height);

            Assert.Single(zones);
            AssertZone(zones[0], bound.X, bound.Y, bound.Width, bound.Height, "зона карточки ряда");
        }

        [Fact]
        public void BuildStrip_SmallButton_ZoneWidthIsButtonHeightIsMinimum()
        {
            // Кнопка 100 на 50: по горизонтали границы кнопки (минимум ширины не добавляется),
            // по вертикали не меньше 0,25 H, центрирована.
            var bounds = new[] { new Zone(610.0, 365.0, 100.0, 50.0) };

            var zones = GestureTargetsMath.BuildStrip(bounds, Width, Height);

            Assert.Single(zones);
            AssertZone(zones[0], 610.0, 292.5, 100.0, 195.0, "зона малой кнопки");
        }

        [Fact]
        public void BuildStrip_ZoneAtWindowEdge_ClippedByEdge()
        {
            // Кнопка частично за левым краем, зона высотой 300 выходит за нижний край: обрезка.
            var bounds = new[] { new Zone(-50.0, 688.0, 225.6, 300.0) };

            var zones = GestureTargetsMath.BuildStrip(bounds, Width, Height);

            Assert.Single(zones);
            AssertZone(zones[0], 0.0, 688.0, 175.6, 92.0, "обрезка краями окна");
        }

        [Fact]
        public void BuildStrip_SixBandButtonsAndRowOfFive_FitTrue()
        {
            // Полоса из шести и ряд из пяти проходят Fits: стороны зон не меньше 0,25 H (S141).
            var bandZones = GestureTargetsMath.BuildStrip(StripMath.Slots(6, Width, Height, paged: false), Width, Height);
            Assert.Equal(6, bandZones.Count);
            Assert.True(GestureTargetsMath.Fits(bandZones, Height));

            var rowZones = GestureTargetsMath.BuildStrip(StripMath.Row(5, Width, Height, paged: false), Width, Height);
            Assert.Equal(5, rowZones.Count);
            Assert.True(GestureTargetsMath.Fits(rowZones, Height));
        }
    }
}

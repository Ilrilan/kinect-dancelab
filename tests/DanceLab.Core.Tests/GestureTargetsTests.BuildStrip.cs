using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using Xunit;
using static DanceLab.Core.Tests.GestureTargetsHelpers;

namespace DanceLab.Core.Tests
{
    public partial class GestureTargetsTests
    {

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
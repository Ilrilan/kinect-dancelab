using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using Xunit;
using static DanceLab.Core.Tests.GestureTargetsHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Зоны целей жеста (specs/player/trial-gesture-targets.md, «Ядро: размеры целей»):
    /// построение зон, зазор, обрезка краями, выбор курсором, допустимость экрана.
    /// </summary>
    public partial class GestureTargetsTests
    {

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
    }
}
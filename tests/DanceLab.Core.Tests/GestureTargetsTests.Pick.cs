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
    }
}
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
    }
}
using DanceLab.Core.Gestures;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Тесты раздвижения пар зон GestureZoneSeparation (выделен при дроблении, T111f8cs1).</summary>
    public class GestureZoneSeparationTests
    {
        [Fact]
        public void ApplyGaps_PushesClosePairToRequiredGap()
        {
            var zones = new[] { new Zone(0.0, 0.0, 100.0, 100.0), new Zone(150.0, 0.0, 100.0, 100.0) };

            GestureZoneSeparation.ApplyGaps(zones, GestureTargetsHelpers.Height);

            GestureTargetsHelpers.AssertZone(zones[0], 0.0, 0.0, 86.0, 100.0, "left");
            GestureTargetsHelpers.AssertZone(zones[1], 164.0, 0.0, 86.0, 100.0, "right");
            Assert.True(zones[1].X - zones[0].Right >= GestureTargetsHelpers.Gap - GestureTargetsHelpers.Eps,
                "horizontal gap below required");
        }

        [Fact]
        public void ApplyGaps_ZonesDoNotIntersect()
        {
            var zones = new[]
            {
                new Zone(0.0, 0.0, 300.0, 300.0),
                new Zone(200.0, 0.0, 300.0, 300.0),
                new Zone(0.0, 200.0, 300.0, 300.0),
                new Zone(200.0, 200.0, 300.0, 300.0),
            };

            GestureZoneSeparation.ApplyGaps(zones, GestureTargetsHelpers.Height);

            for (var i = 0; i < zones.Length; i++)
            {
                for (var j = i + 1; j < zones.Length; j++)
                {
                    Assert.False(Overlap(zones[i], zones[j]), "zones " + i + " and " + j + " intersect");
                }
            }
        }

        [Fact]
        public void ApplyGaps_KeepsZoneOrder()
        {
            var zones = new[]
            {
                new Zone(0.0, 0.0, 300.0, 300.0),
                new Zone(200.0, 0.0, 300.0, 300.0),
                new Zone(400.0, 0.0, 300.0, 300.0),
            };

            GestureZoneSeparation.ApplyGaps(zones, GestureTargetsHelpers.Height);

            Assert.True(zones[0].CenterX < zones[1].CenterX, "first pair order");
            Assert.True(zones[1].CenterX < zones[2].CenterX, "second pair order");
            Assert.True(zones[0].Right <= zones[1].X, "first pair overlap");
            Assert.True(zones[1].Right <= zones[2].X, "second pair overlap");
        }

        [Fact]
        public void ApplyGaps_KeepsZonesInsideField()
        {
            var zones = new[]
            {
                new Zone(0.0, 0.0, 300.0, 300.0),
                new Zone(200.0, 0.0, 300.0, 300.0),
                new Zone(GestureTargetsHelpers.Width - 300.0, 0.0, 300.0, 300.0),
                new Zone(200.0, GestureTargetsHelpers.Height - 300.0, 300.0, 300.0),
            };

            GestureZoneSeparation.ApplyGaps(zones, GestureTargetsHelpers.Height);

            for (var i = 0; i < zones.Length; i++)
            {
                var zone = zones[i];
                Assert.True(zone.X >= -GestureTargetsHelpers.Eps, "left edge " + i);
                Assert.True(zone.Y >= -GestureTargetsHelpers.Eps, "top edge " + i);
                Assert.True(zone.Right <= GestureTargetsHelpers.Width + GestureTargetsHelpers.Eps, "right edge " + i);
                Assert.True(zone.Bottom <= GestureTargetsHelpers.Height + GestureTargetsHelpers.Eps, "bottom edge " + i);
            }
        }

        [Fact]
        public void ApplyGaps_SingleZoneUnchanged()
        {
            var zones = new[] { new Zone(10.0, 20.0, 30.0, 40.0) };

            GestureZoneSeparation.ApplyGaps(zones, GestureTargetsHelpers.Height);

            GestureTargetsHelpers.AssertZone(zones[0], 10.0, 20.0, 30.0, 40.0, "single");
        }

        [Fact]
        public void ApplyGaps_AlreadySeparatedPairUnchanged()
        {
            var zones = new[] { new Zone(0.0, 0.0, 100.0, 100.0), new Zone(200.0, 0.0, 100.0, 100.0) };

            GestureZoneSeparation.ApplyGaps(zones, GestureTargetsHelpers.Height);

            GestureTargetsHelpers.AssertZone(zones[0], 0.0, 0.0, 100.0, 100.0, "left");
            GestureTargetsHelpers.AssertZone(zones[1], 200.0, 0.0, 100.0, 100.0, "right");
        }

        private static bool Overlap(Zone a, Zone b)
        {
            return a.X < b.Right - GestureTargetsHelpers.Eps
                && b.X < a.Right - GestureTargetsHelpers.Eps
                && a.Y < b.Bottom - GestureTargetsHelpers.Eps
                && b.Y < a.Bottom - GestureTargetsHelpers.Eps;
        }
    }
}

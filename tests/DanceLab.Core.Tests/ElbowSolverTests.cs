using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Тесты геометрии локтя: длины костей, предел сгиба, непрерывность направления (T111f8sa7).</summary>
    public class ElbowSolverTests
    {
        private static LimbState WithLengths(double upper, double lower)
        {
            return new LimbState { Preset = true, Lengths = new LimbLengths(upper, lower) };
        }

        private static double Dist(in V a, in V b)
        {
            return (a - b).Length;
        }

        [Fact]
        public void Solve_ReturnsPointAtBoneLengthsFromBothEnds()
        {
            var s = WithLengths(0.3, 0.3);
            var e = ElbowSolver.Solve(s, new V(0, 0, 0), new V(0.5, 0, 0), 150);
            Assert.InRange(Dist(new V(0, 0, 0), e), 0.3 - 1e-9, 0.3 + 1e-9);
            Assert.InRange(Dist(e, new V(0.5, 0, 0)), 0.3 - 1e-9, 0.3 + 1e-9);
        }

        [Fact]
        public void Solve_ClampsSpanToBoneLengths()
        {
            var s = WithLengths(0.3, 0.3);
            var e = ElbowSolver.Solve(s, new V(0, 0, 0), new V(2, 0, 0), 150);
            Assert.InRange(Dist(new V(0, 0, 0), e), 0.3 - 1e-9, 0.3 + 1e-9);
            Assert.True(e.X > 0);
            Assert.True(e.X < 2);
        }

        [Fact]
        public void Solve_KeepsFlexionWithinLimit()
        {
            var s = WithLengths(0.3, 0.3);
            var e = ElbowSolver.Solve(s, new V(0, 0, 0), new V(0.05, 0, 0), 150);
            Assert.InRange(e.X, 0.07, 0.09);
            Assert.True(e.Y < -0.1);
        }

        [Fact]
        public void Solve_ContinuesPreviousFoldDirection()
        {
            var s = WithLengths(0.3, 0.3);
            var first = ElbowSolver.Solve(s, new V(0, 0, 0), new V(0.5, 0, 0), 150);
            var second = ElbowSolver.Solve(s, new V(0, 0, 0), new V(0.5, 0, 0), 150);
            Assert.True(first.Y < 0);
            Assert.Equal(first.X, second.X, 12);
            Assert.Equal(first.Y, second.Y, 12);
            Assert.Equal(first.Z, second.Z, 12);
        }

        [Fact]
        public void Solve_FallsBackToSensorRayWhenPerpParallel()
        {
            var s = WithLengths(0.3, 0.3);
            var e = ElbowSolver.Solve(s, new V(0, 0, 0), new V(0, -0.5, 0), 150);
            Assert.True(e.X > 0.1);
            Assert.InRange(e.Y, -0.25 - 1e-6, -0.25 + 1e-6);
        }
    }
}

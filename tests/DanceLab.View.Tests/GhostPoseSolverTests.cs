using System;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты прямой кинематики и метрики позы призрака (T111f8ea1): RootOf по heading,
    /// Solve на нулевом фрейме (heading 0, lean/turn 0, кости-нули: оси fallback TorsoFrame —
    /// left (1,0,0), up (0,1,0), forward (0,0,1)), PoseSize габарит в метрах, ComputeGroundShift
    /// как 10-й перцентиль низов стоп по треку.
    /// </summary>
    public class GhostPoseSolverTests
    {
        private static readonly GhostLengths Unit = GhostLengths.FromLeg(1.0);

        private static CanonicalFrame ZeroFrame(double heading = 0, double rootForward = 0, double rootSide = 0, double rootHeight = 0)
        {
            return new CanonicalFrame(0.0, new double[24], new bool[8], 0, 0, 0, rootForward, rootSide, rootHeight, heading);
        }

        [Fact]
        public void RootOfFollowsHeadingForwardAndSide()
        {
            var r1 = GhostPoseSolver.RootOf(ZeroFrame(0, rootForward: 1), Unit);
            Assert.Equal(0, r1.X, 10);
            Assert.Equal(1, r1.Z, 10);

            // heading pi/2: fwd = +X, left = -Z, side -1 уводит корень в +Z
            var r2 = GhostPoseSolver.RootOf(ZeroFrame(Math.PI / 2, rootForward: 2, rootSide: -1), Unit);
            Assert.Equal(2, r2.X, 10);
            Assert.Equal(1, r2.Z, 10);
        }

        [Fact]
        public void SolveBuildsTorsoChainOnZeroFrame()
        {
            var j = GhostPoseSolver.Solve(ZeroFrame(), Unit, 0.0);
            Assert.Equal(0, j.Root.X, 10);
            Assert.Equal(0, j.Root.Y, 10);
            Assert.Equal(0.5, j.Neck.Y, 10);
            Assert.Equal(0.18, j.ShL.X, 10);
            Assert.Equal(-0.1, j.HipR.X, 10);
            Assert.Equal(0.73, j.HeadC.Y, 10);
        }

        [Fact]
        public void PoseSizeOfNullReferenceIsZero()
        {
            GhostPoseSolver.PoseSize(null, Unit, 0, 0, 0, 0, out var widthM, out var heightM);
            Assert.Equal(0, widthM, 10);
            Assert.Equal(0, heightM, 10);
        }

        [Fact]
        public void PoseSizeMeasuresZeroPoseWithCapAndBrim()
        {
            GhostPoseSolver.PoseSize(ZeroFrame(), Unit, 0, 0, 0, 0, out var widthM, out var heightM);
            Assert.Equal(0.86409, heightM, 5);
            Assert.Equal(0.479, widthM, 5);
        }

        [Fact]
        public void GroundShiftIsNullSafe()
        {
            Assert.Equal(0, GhostPoseSolver.ComputeGroundShift(null!), 10);
        }

        [Fact]
        public void GroundShiftWithoutValidLegsIsZero()
        {
            var track = new CanonicalTrack(30, 1.0, new[] { ZeroFrame() });
            Assert.Equal(0, GhostPoseSolver.ComputeGroundShift(track), 10);
        }

        [Fact]
        public void GroundShiftIsLowestFootAtTenthPercentile()
        {
            var frames = new CanonicalFrame[10];
            for (var i = 0; i < frames.Length; i++)
            {
                var f = ZeroFrame();
                f.BoneValid[4] = true;
                f.BoneValid[6] = true;
                frames[i] = f;
            }

            var track = new CanonicalTrack(30, 1.0, frames);
            // лодыжки нулевой позы на y = 0, радиус капсулы голени 0.12 * Shin (0.5) = 0.06
            Assert.Equal(-0.06, GhostPoseSolver.ComputeGroundShift(track), 10);
        }
    }
}

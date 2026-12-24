using System;
using System.Collections.Generic;
using DanceLab.Capture;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Тесты достройки конечности по частям тела: ветви ProcessLimb на готовом состоянии (T111f8sa7).</summary>
    public class LimbRebuilderTests
    {
        private const double Step = 1.0 / 30.0;

        private static RawJoint J(string name, double x, double y, double z, string? state = "tracked", double? conf = null)
        {
            return new RawJoint(name, x, y, z, conf, state);
        }

        private static (LimbRebuilder Rebuilder, LimbState S) Make(ReconstructionParameters? parameters = null)
        {
            var p = parameters ?? ReconstructionParameters.ForKinect();
            var gate = new JointGate("kinect-sdk-2", p);
            return (new LimbRebuilder(p, gate), new LimbState());
        }

        private static double Dist(double x1, double y1, double z1, double x2, double y2, double z2)
        {
            return Math.Sqrt(((x1 - x2) * (x1 - x2)) + ((y1 - y2) * (y1 - y2)) + ((z1 - z2) * (z1 - z2)));
        }

        [Fact]
        public void MissingRoot_InvalidatesWholeLimbAndResetsMotion()
        {
            var (r, s) = Make();
            s.LostEnd = 0.7;
            var output = new Dictionary<string, ReconstructedJoint>();
            r.ProcessLimb(s, 0, Step, J("Root", 0, 0, 0, "not-tracked"), J("Mid", 1, 1, 1), J("End", 2, 2, 2), output);
            Assert.Equal(JointOrigin.Invalid, output["Root"].Origin);
            Assert.Equal(JointOrigin.Invalid, output["Mid"].Origin);
            Assert.Equal(JointOrigin.Invalid, output["End"].Origin);
            Assert.Equal(0, s.LostEnd, 9);
            Assert.False(s.LastRoot.HasValue);
        }

        [Fact]
        public void ReliableLimb_MeasuresLearnsBonesAndMarksGate()
        {
            var (r, s) = Make(new ReconstructionParameters { MinSamplesForBones = 2 });
            var output = new Dictionary<string, ReconstructedJoint>();
            for (var i = 0; i < 2; i++)
            {
                r.ProcessLimb(s, i * 33333L, Step, J("Root", 0.5, 0.5, 2.5), J("Mid", 0.78, 0.5, 2.5), J("End", 1.04, 0.5, 2.5), output);
            }

            Assert.Equal(JointOrigin.Measured, output["Mid"].Origin);
            Assert.Equal(JointOrigin.Measured, output["End"].Origin);
            Assert.Equal(1, output["Mid"].Confidence, 9);
            Assert.True(s.Lengths.HasValue);
            Assert.Equal(0.28, s.Lengths.Value.Upper, 9);
            Assert.Equal(0.26, s.Lengths.Value.Lower, 9);
        }

        [Fact]
        public void LostMidWithPresetLengths_ReconstructsElbowOnLine()
        {
            var (r, s) = Make();
            s.Lengths = new LimbLengths(0.28, 0.26);
            s.Preset = true;
            var output = new Dictionary<string, ReconstructedJoint>();
            r.ProcessLimb(s, 0, Step, J("Root", 0.5, 0.5, 2.5), J("Mid", 0.9, 0.9, 0.9, "inferred"), J("End", 1.04, 0.5, 2.5), output);
            var mid = output["Mid"];
            Assert.Equal(JointOrigin.Reconstructed, mid.Origin);
            Assert.Equal(0.5, mid.Confidence, 9);
            Assert.InRange(Dist(mid.X, mid.Y, mid.Z, 0.5, 0.5, 2.5), 0.28 - 1e-6, 0.28 + 1e-6);
            Assert.InRange(Dist(mid.X, mid.Y, mid.Z, 1.04, 0.5, 2.5), 0.26 - 1e-6, 0.26 + 1e-6);
            Assert.True(s.LastForearmDir.HasValue);
            Assert.Equal(JointOrigin.Measured, output["End"].Origin);
        }

        [Fact]
        public void LostEnd_ExtrapolatesAlongForearmWhileWithinHold()
        {
            var (r, s) = Make(new ReconstructionParameters { HoldSeconds = 1.0 });
            s.Lengths = new LimbLengths(0.28, 0.26);
            s.Preset = true;
            s.LastForearmDir = new V(1, 0, 0);
            var output = new Dictionary<string, ReconstructedJoint>();
            r.ProcessLimb(s, 0, Step, J("Root", 0.5, 0.5, 2.5), J("Mid", 0.78, 0.5, 2.5), J("End", 9, 9, 9, "not-tracked"), output);
            var end = output["End"];
            Assert.Equal(JointOrigin.Extrapolated, end.Origin);
            Assert.Equal(0.4, end.Confidence, 9);
            Assert.Equal(1.04, end.X, 9);
            Assert.Equal(0.5, end.Y, 9);
        }

        [Fact]
        public void LostEnd_BeyondHoldSeconds_MarksEndInvalid()
        {
            var (r, s) = Make(new ReconstructionParameters { HoldSeconds = 1.0 });
            s.Lengths = new LimbLengths(0.28, 0.26);
            s.Preset = true;
            s.LastForearmDir = new V(1, 0, 0);
            s.LostEnd = 2.0;
            var output = new Dictionary<string, ReconstructedJoint>();
            r.ProcessLimb(s, 0, Step, J("Root", 0.5, 0.5, 2.5), J("Mid", 0.78, 0.5, 2.5), J("End", 9, 9, 9, "not-tracked"), output);
            Assert.Equal(JointOrigin.Invalid, output["End"].Origin);
            Assert.Equal(JointOrigin.Measured, output["Mid"].Origin);
        }

        [Fact]
        public void LostBoth_HoldsRelativeToRootWithinHoldAndExpiresAfter()
        {
            var (r, s) = Make(new ReconstructionParameters { HoldSeconds = 1.0 });
            var output = new Dictionary<string, ReconstructedJoint>();
            r.ProcessLimb(s, 0, Step, J("Root", 1, 0, 0), J("Mid", 9, 9, 9, "not-tracked"), J("End", 9, 9, 9, "not-tracked"), output);
            Assert.Equal(JointOrigin.Invalid, output["Mid"].Origin);
            Assert.Equal(JointOrigin.Invalid, output["End"].Origin);

            s.LostBoth = 0;
            s.LostEnd = 0;
            s.LastRoot = new V(0, 0, 0);
            s.LastMid = new V(0.28, 0, 0);
            s.LastEnd = new V(0.54, 0, 0);
            output.Clear();
            r.ProcessLimb(s, 33333L, Step, J("Root", 1, 0, 0), J("Mid", 9, 9, 9, "not-tracked"), J("End", 9, 9, 9, "not-tracked"), output);
            Assert.Equal(JointOrigin.Extrapolated, output["Mid"].Origin);
            Assert.Equal(1.28, output["Mid"].X, 9);
            Assert.Equal(1.54, output["End"].X, 9);
            Assert.Equal(0.4, output["End"].Confidence, 9);

            s.LostBoth = 1.5;
            output.Clear();
            r.ProcessLimb(s, 66666L, Step, J("Root", 1, 0, 0), J("Mid", 9, 9, 9, "not-tracked"), J("End", 9, 9, 9, "not-tracked"), output);
            Assert.Equal(JointOrigin.Invalid, output["Mid"].Origin);
            Assert.Equal(JointOrigin.Invalid, output["End"].Origin);
        }
    }
}

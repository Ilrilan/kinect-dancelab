using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Производные величины канонического кадра (T111f8sb5): heading (S39), оси взгляда,
    /// lean/roll/basis (S39), скрутка торса, наклон головы, перемещение корня (S9, S15);
    /// поведение вынесено из Canonicalizer без изменений.
    /// </summary>
    public class TorsoMeasuresTests
    {
        private static ReconstructedJoint J(string name, double x, double y, double z) =>
            new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1);

        private static ReconstructedPose Pose(params ReconstructedJoint[] joints) =>
            new ReconstructedPose(0, new List<ReconstructedJoint>(joints));

        private static ReconstructedPose Standing() => Pose(
            J("SpineBase", 0, 0.95, 0),
            J("Neck", 0, 1.45, 0),
            J("Head", 0, 1.60, 0),
            J("ShoulderLeft", 0.25, 1.40, 0),
            J("ShoulderRight", -0.25, 1.40, 0),
            J("HipLeft", 0.10, 0.90, 0),
            J("HipRight", -0.10, 0.90, 0));

        /// <summary>Наклонённая вперёд фигура: середина плеч на (0, 1.40, 0.25), шея-голова вдоль оси торса.</summary>
        private static ReconstructedPose TiltedForward() => Pose(
            J("SpineBase", 0, 0.95, 0),
            J("Neck", 0, 1.45, 0.125),
            J("Head", 0, 1.63, 0.225),
            J("ShoulderLeft", 0.25, 1.40, 0.25),
            J("ShoulderRight", -0.25, 1.40, 0.25),
            J("HipLeft", 0.10, 0.90, 0),
            J("HipRight", -0.10, 0.90, 0));

        /// <summary>Поворот всех суставов позы вокруг вертикали на phi: (x, z) -> (x·cos φ + z·sin φ, −x·sin φ + z·cos φ).</summary>
        private static ReconstructedPose RotatedY(ReconstructedPose pose, double phi)
        {
            var c = Math.Cos(phi);
            var s = Math.Sin(phi);
            var joints = new List<ReconstructedJoint>();
            foreach (var j in pose.Joints)
            {
                joints.Add(new ReconstructedJoint(j.Name, (j.X * c) + (j.Z * s), j.Y, (-j.X * s) + (j.Z * c), j.Origin, j.Confidence));
            }

            return new ReconstructedPose(pose.DeviceTimeUs, joints);
        }

        private static TorsoAxes BuildFrame(ReconstructedPose pose) => TorsoAxes.Build(
            CanonicalJoints.ResolveLimbs(pose),
            CanonicalJoints.FindAny(pose, "SpineBase", "Waist", "root"),
            CanonicalJoints.FindAny(pose, "Neck", "neck"),
            CanonicalJoints.FindAny(pose, "SpineMid", "Torso", "Chest", "chest"));

        private static void AssertVec(Vec3 actual, Vec3 expected, string what)
        {
            Assert.True(Math.Abs(actual.X - expected.X) < 1e-9, what + ".X: " + actual.X + " против " + expected.X);
            Assert.True(Math.Abs(actual.Y - expected.Y) < 1e-9, what + ".Y: " + actual.Y + " против " + expected.Y);
            Assert.True(Math.Abs(actual.Z - expected.Z) < 1e-9, what + ".Z: " + actual.Z + " против " + expected.Z);
        }

        [Fact]
        public void HeadingFrameUprightWithoutUnwrapperIsZeroAzimuth()
        {
            var (h, fDir, lDir) = TorsoMeasures.HeadingFrame(BuildFrame(Standing()), null);
            Assert.Equal(0.0, h, 12);
            AssertVec(fDir, new Vec3(0, 0, 1), "F");
            AssertVec(lDir, new Vec3(1, 0, 0), "L");
        }

        [Fact]
        public void HeadingFrameTracksRawAzimuthOfTorsoFront()
        {
            var phi = 0.7;
            var (h, fDir, lDir) = TorsoMeasures.HeadingFrame(BuildFrame(RotatedY(Standing(), phi)), null);
            Assert.Equal(Math.Atan2(Math.Sin(phi), Math.Cos(phi)), h, 12);
            AssertVec(fDir, new Vec3(Math.Sin(phi), 0, Math.Cos(phi)), "F");
            AssertVec(lDir, Vec3.Cross(new Vec3(0, 1, 0), fDir), "L");
        }

        [Fact]
        public void CollapsedFrameKeepsHeadingAndLeavesUnwrapperUnfed()
        {
            var heading = new HeadingUnwrapper();
            heading.Update(1.0, 1.0);
            var before = heading.Current;
            var (h, _, _) = TorsoMeasures.HeadingFrame(default(TorsoAxes), heading);
            Assert.Equal(before, heading.Current);
            Assert.Equal(before ?? 0.0, h, 12);

            var (h2, f2, _) = TorsoMeasures.HeadingFrame(default(TorsoAxes), null);
            Assert.Equal(0.0, h2, 12);
            AssertVec(f2, new Vec3(0, 0, 1), "F");
        }

        [Fact]
        public void ComputeUprightGivesZeroAnglesAndIdentityBasis()
        {
            var pose = Standing();
            var frame = BuildFrame(pose);
            var (_, fDir, lDir) = TorsoMeasures.HeadingFrame(frame, null);
            var m = TorsoMeasures.Compute(frame, CanonicalJoints.ResolveLimbs(pose), CanonicalJoints.FindAny(pose, "Neck", "neck"), CanonicalJoints.FindAny(pose, "Head", "head"), fDir, lDir);
            Assert.Equal(0.0, m.Lean, 9);
            Assert.Equal(0.0, m.Roll, 9);
            Assert.Equal(0.0, m.Turn, 9);
            Assert.Equal(0.0, m.HeadTilt, 9);
            var expected = new[] { 1.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 1.0 };
            for (var i = 0; i < 9; i++)
            {
                Assert.Equal(expected[i], m.Basis![i], 9);
            }
        }

        [Fact]
        public void ComputeForwardTiltGivesLeanAndZeroRollTurn()
        {
            var pose = TiltedForward();
            var frame = BuildFrame(pose);
            var (_, fDir, lDir) = TorsoMeasures.HeadingFrame(frame, null);
            var m = TorsoMeasures.Compute(frame, CanonicalJoints.ResolveLimbs(pose), CanonicalJoints.FindAny(pose, "Neck", "neck"), CanonicalJoints.FindAny(pose, "Head", "head"), fDir, lDir);
            Assert.Equal(Math.Atan2(0.25, 0.45), m.Lean, 9);
            Assert.True(Math.Abs(m.Roll) < 1e-12, "roll = " + m.Roll);
            Assert.True(Math.Abs(m.Turn) < 1e-12, "turn = " + m.Turn);
            Assert.True(Math.Abs(m.HeadTilt) < 1e-12, "headTilt = " + m.HeadTilt);
            Assert.Equal(Math.Cos(m.Lean), m.Basis![4], 9);
            Assert.Equal(Math.Sin(m.Lean), m.Basis[5], 9);
        }

        [Fact]
        public void RootDeltasScaleByLegLengthAndSubtractFloor()
        {
            var frame = new TorsoAxes
            {
                RootPos = new Vec3(0.2, 1.0, -0.3),
                RootOk = true,
                Up = new Vec3(0, 1, 0),
                UpOk = true,
                Side = new Vec3(1, 0, 0),
                Forward = new Vec3(0, 0, 1),
            };
            var r = TorsoMeasures.RootDeltas(frame, new Vec3(0, 0, 1), new Vec3(1, 0, 0), 0.8, 0.1);
            Assert.Equal(-0.375, r.RootForward, 9);
            Assert.Equal(0.25, r.RootSide, 9);
            Assert.Equal(1.125, r.RootHeight, 9);

            var collapsed = default(TorsoAxes);
            var r2 = TorsoMeasures.RootDeltas(collapsed, new Vec3(0, 0, 1), new Vec3(1, 0, 0), 0.8, 0.1);
            Assert.Equal(0.0, r2.RootForward, 9);
            Assert.Equal(0.0, r2.RootSide, 9);
            Assert.Equal(0.0, r2.RootHeight, 9);
        }
    }
}

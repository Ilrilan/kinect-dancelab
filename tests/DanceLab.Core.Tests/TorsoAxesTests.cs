using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Каноническая система торса (T111f8sb5): корень, оси вверх/бок/вперёд (S7),
    /// проекция костей и ортогонализация; поведение вынесено из Canonicalizer без изменений.
    /// </summary>
    public class TorsoAxesTests
    {
        private static ReconstructedJoint J(string name, double x, double y, double z) =>
            new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1);

        private static ReconstructedJoint JInvalid(string name) =>
            new ReconstructedJoint(name, 5, 5, 5, JointOrigin.Invalid, 0);

        private static ReconstructedPose Pose(params ReconstructedJoint[] joints) =>
            new ReconstructedPose(0, new List<ReconstructedJoint>(joints));

        /// <summary>Стоящая фигура лицом к +Z: корень (0, 0.95, 0), плечи и бёдра горизонтальны.</summary>
        private static ReconstructedPose Standing() => Pose(
            J("SpineBase", 0, 0.95, 0),
            J("Neck", 0, 1.45, 0),
            J("Head", 0, 1.60, 0),
            J("ShoulderLeft", 0.25, 1.40, 0),
            J("ShoulderRight", -0.25, 1.40, 0),
            J("ElbowLeft", 0.25, 1.40, 0.28),
            J("ElbowRight", -0.25, 1.40, 0.28),
            J("WristLeft", 0.25, 1.40, 0.54),
            J("WristRight", -0.25, 1.40, 0.54),
            J("HipLeft", 0.10, 0.90, 0),
            J("HipRight", -0.10, 0.90, 0),
            J("KneeLeft", 0.10, 0.50, 0),
            J("KneeRight", -0.10, 0.50, 0),
            J("AnkleLeft", 0.10, 0.10, 0),
            J("AnkleRight", -0.10, 0.10, 0));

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
        public void BuildUprightFigureGivesIdentityAxes()
        {
            var pose = Standing();
            var frame = BuildFrame(pose);
            Assert.True(frame.RootOk);
            Assert.True(frame.UpOk);
            AssertVec(frame.RootPos, new Vec3(0, 0.95, 0), "RootPos");
            AssertVec(frame.Up, new Vec3(0, 1, 0), "Up");
            AssertVec(frame.Side, new Vec3(1, 0, 0), "Side");
            AssertVec(frame.Forward, new Vec3(0, 0, 1), "Forward");
        }

        [Fact]
        public void BuildWithoutJointsKeepsDefiniteDefaults()
        {
            var frame = BuildFrame(Pose(J("Head", 0, 1.60, 0)));
            Assert.False(frame.RootOk);
            Assert.False(frame.UpOk);
            AssertVec(frame.Up, new Vec3(0, 1, 0), "Up");
            AssertVec(frame.Side, new Vec3(1, 0, 0), "Side");
            AssertVec(frame.Forward, new Vec3(0, 0, 1), "Forward");
        }

        [Fact]
        public void UpFallsBackToNeckWhenShouldersLost()
        {
            var pose = Pose(
                J("SpineBase", 0, 0.95, 0),
                J("Neck", 0.1, 1.45, 0),
                J("HipLeft", 0.10, 0.90, 0),
                J("HipRight", -0.10, 0.90, 0));

            var frame = BuildFrame(pose);
            Assert.True(frame.UpOk);
            var up = new Vec3(0.1, 0.5, 0).Normalized();
            AssertVec(frame.Up, up, "Up");
            AssertVec(frame.Side, TorsoAxes.Orthogonalized(new Vec3(0.2, 0, 0), up), "Side");
            AssertVec(frame.Forward, Vec3.Cross(frame.Side, up), "Forward");
        }

        [Fact]
        public void SideFallsBackToShoulderLineWhenHipsLost()
        {
            var pose = Pose(
                J("SpineBase", 0, 0.95, 0),
                J("ShoulderLeft", 0.25, 1.40, 0.10),
                J("ShoulderRight", -0.25, 1.40, -0.10));

            var frame = BuildFrame(pose);
            Assert.True(frame.UpOk);
            AssertVec(frame.Up, new Vec3(0, 1, 0), "Up");
            var shoulderLine = new Vec3(0.5, 0, 0.2);
            AssertVec(frame.Side, shoulderLine.Normalized(), "Side");
            AssertVec(frame.Forward, Vec3.Cross(frame.Side, new Vec3(0, 1, 0)), "Forward");
        }

        [Fact]
        public void EmitBoneProjectsDirectionOntoAxes()
        {
            var frame = BuildFrame(Standing());
            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            frame.EmitBone(bones, valid, 2, J("ElbowLeft", 0.25, 1.40, 0.28), J("WristLeft", 0.25, 1.40, 0.54));
            Assert.True(valid[2]);
            AssertVec(new Vec3(bones[6], bones[7], bones[8]), new Vec3(0, 0, 1), "Bone");
        }

        [Fact]
        public void EmitBoneSkipsInvalidJointsAndCollapsedFrame()
        {
            var frame = BuildFrame(Standing());
            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            frame.EmitBone(bones, valid, 3, JInvalid("ElbowRight"), J("WristRight", 0, 0, 0));
            Assert.False(valid[3]);

            var collapsed = default(TorsoAxes);
            collapsed.EmitBone(bones, valid, 4, J("HipLeft", 0, 0, 0), J("KneeLeft", 0, 0, 1));
            Assert.False(valid[4]);
        }

        [Fact]
        public void OrthogonalizedIsUnitAndPerpendicularToUp()
        {
            var o = TorsoAxes.Orthogonalized(new Vec3(3, 0, 4), new Vec3(0, 1, 0));
            AssertVec(o, new Vec3(0.6, 0, 0.8), "Orthogonalized");
            Assert.Equal(0.0, Vec3.Dot(o, new Vec3(0, 1, 0)), 12);
        }
    }
}

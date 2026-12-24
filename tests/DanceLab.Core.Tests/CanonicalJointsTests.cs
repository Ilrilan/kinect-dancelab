using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Таблица имён, поиск и достоверность суставов канонического вида (T111f8sb5):
    /// поведение вынесено из Canonicalizer без изменений.
    /// </summary>
    public class CanonicalJointsTests
    {
        private static ReconstructedJoint J(string name, double x, double y, double z) =>
            new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1);

        private static ReconstructedJoint JInvalid(string name) =>
            new ReconstructedJoint(name, 5, 5, 5, JointOrigin.Invalid, 0);

        private static ReconstructedPose Pose(params ReconstructedJoint[] joints) =>
            new ReconstructedPose(0, new List<ReconstructedJoint>(joints));

        private static ReconstructedPose KinectFigure() => Pose(
            J("ShoulderLeft", 0.25, 1.40, 0.00),
            J("ShoulderRight", -0.25, 1.40, 0.00),
            J("ElbowLeft", 0.25, 1.40, 0.28),
            J("ElbowRight", -0.25, 1.40, 0.28),
            J("WristLeft", 0.25, 1.40, 0.54),
            J("WristRight", -0.25, 1.40, 0.54),
            J("HipLeft", 0.10, 0.90, 0.00),
            J("HipRight", -0.10, 0.90, 0.00),
            J("KneeLeft", 0.10, 0.50, 0.00),
            J("KneeRight", -0.10, 0.50, 0.00),
            J("AnkleLeft", 0.10, 0.10, 0.00),
            J("AnkleRight", -0.10, 0.10, 0.00));

        [Fact]
        public void ResolveLimbsMapsKinectNamesByIndex()
        {
            var j = CanonicalJoints.ResolveLimbs(KinectFigure());
            Assert.Equal(12, j.Length);
            var wrist = CanonicalJoints.P(j[CanonicalJoints.WristL]!);
            Assert.Equal(0.54, wrist.Z, 10);
            var hipR = CanonicalJoints.P(j[CanonicalJoints.HipR]!);
            Assert.Equal(-0.10, hipR.X, 10);
        }

        [Fact]
        public void ResolveLimbsFallsBackToNuitrackAndCanonicalNames()
        {
            var pose = Pose(
                J("LeftShoulder", 1, 0, 0),
                J("hip_l", 2, 0, 0));

            var j = CanonicalJoints.ResolveLimbs(pose);
            Assert.Equal(1.0, CanonicalJoints.P(j[CanonicalJoints.ShoulderL]!).X, 10);
            Assert.Equal(2.0, CanonicalJoints.P(j[CanonicalJoints.HipL]!).X, 10);
        }

        [Fact]
        public void FindAnyReturnsFirstPresentNameOrNull()
        {
            var pose = Pose(J("Neck", 0, 1.45, 0), J("neck", 9, 9, 9));
            var neck = CanonicalJoints.FindAny(pose, "Neck", "neck");
            Assert.Equal(1.45, CanonicalJoints.P(neck!).Y, 10);
            Assert.Null(CanonicalJoints.FindAny(pose, "Head", "head"));
        }

        [Fact]
        public void UsableRejectsMissingAndInvalidJoints()
        {
            ReconstructedJoint? missing = null;
            Assert.False(CanonicalJoints.Usable(missing));
            Assert.False(CanonicalJoints.Usable(JInvalid("ShoulderLeft")));
            Assert.True(CanonicalJoints.Usable(J("ShoulderLeft", 0, 0, 0)));
        }

        [Fact]
        public void PExtractsJointCoordinates()
        {
            var p = CanonicalJoints.P(J("AnkleLeft", 0.1, 0.1, -0.2));
            Assert.Equal(0.1, p.X, 10);
            Assert.Equal(0.1, p.Y, 10);
            Assert.Equal(-0.2, p.Z, 10);
        }
    }
}

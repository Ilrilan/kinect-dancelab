using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>T111f8sb8: мерки из достроенной позы, вынесенные из BodyMeasures.</summary>
    public sealed class PoseMeasuresTests
    {
        private static ReconstructedJoint J(string name, double x, double y, double z, JointOrigin origin = JointOrigin.Measured)
        {
            return new ReconstructedJoint(name, x, y, z, origin, 1.0);
        }

        /// <summary>Стоящая фигура: руки вдоль тела, пол в нуле.</summary>
        private static List<ReconstructedJoint> FullJoints()
        {
            return new List<ReconstructedJoint>
            {
                J("Head", 0.0, 1.75, 0.0),
                J("ShoulderLeft", -0.25, 1.5, 0.0),
                J("ShoulderRight", 0.25, 1.5, 0.0),
                J("ElbowLeft", -0.25, 1.25, 0.0),
                J("ElbowRight", 0.25, 1.25, 0.0),
                J("WristLeft", -0.25, 1.0, 0.0),
                J("WristRight", 0.25, 1.0, 0.0),
                J("HipLeft", -0.15, 1.0, 0.0),
                J("HipRight", 0.15, 1.0, 0.0),
                J("KneeLeft", -0.15, 0.5, 0.0),
                J("KneeRight", 0.15, 0.5, 0.0),
                J("AnkleLeft", -0.15, 0.0, 0.0),
                J("AnkleRight", 0.15, 0.0, 0.0),
            };
        }

        [Fact]
        public void FromPose_NullPose_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => PoseMeasures.FromPose(null!, 0.0));
        }

        [Fact]
        public void FromPose_StandingPose_ComputesMeasures()
        {
            var pose = new ReconstructedPose(1L, FullJoints());

            var m = PoseMeasures.FromPose(pose, 0.0);

            Assert.True(m.IsValid);
            Assert.Equal(1.93, m.HeightM, 10);
            Assert.Equal(0.5, m.ShoulderM, 10);
            Assert.Equal(0.3, m.HipM, 10);
            Assert.Equal(0.5, m.ArmM, 10);
            Assert.Equal(1.0, m.LegM, 10);
            Assert.Equal(0.5, m.TorsoM, 10);
            Assert.Equal(0.0, m.ShoulderElevDeg, 10);
        }

        [Fact]
        public void FromPose_MissingJoint_AllNumbersNaN()
        {
            var joints = FullJoints();
            joints.RemoveAll(j => j.Name == "AnkleRight");
            var pose = new ReconstructedPose(1L, joints);

            var m = PoseMeasures.FromPose(pose, 0.0);

            Assert.False(m.IsValid);
            Assert.True(double.IsNaN(m.HeightM));
            Assert.True(double.IsNaN(m.ShoulderM));
            Assert.True(double.IsNaN(m.HipM));
            Assert.True(double.IsNaN(m.ArmM));
            Assert.True(double.IsNaN(m.LegM));
            Assert.True(double.IsNaN(m.TorsoM));
            Assert.True(double.IsNaN(m.ShoulderElevDeg));
        }

        [Fact]
        public void FromPose_JointWithInvalidOrigin_AllNumbersNaN()
        {
            var joints = FullJoints();
            joints[0] = J("Head", 0.0, 1.75, 0.0, JointOrigin.Invalid);
            var pose = new ReconstructedPose(1L, joints);

            var m = PoseMeasures.FromPose(pose, 0.0);

            Assert.False(m.IsValid);
            Assert.True(double.IsNaN(m.HeightM));
            Assert.True(double.IsNaN(m.ShoulderM));
            Assert.True(double.IsNaN(m.HipM));
            Assert.True(double.IsNaN(m.ArmM));
            Assert.True(double.IsNaN(m.LegM));
            Assert.True(double.IsNaN(m.TorsoM));
            Assert.True(double.IsNaN(m.ShoulderElevDeg));
        }

        [Fact]
        public void ArmElevationDeg_ArmsAlongBody_ZeroBoth()
        {
            var pose = new ReconstructedPose(1L, FullJoints());

            var e = PoseMeasures.ArmElevationDeg(pose);

            Assert.Equal(0.0, e.LeftDeg, 10);
            Assert.Equal(0.0, e.RightDeg, 10);
        }

        [Fact]
        public void ArmElevationDeg_LeftHorizontalRightNoElbow_NinetyAndNaN()
        {
            var joints = new List<ReconstructedJoint>
            {
                J("ShoulderLeft", -0.25, 1.5, 0.0),
                J("ElbowLeft", -0.75, 1.5, 0.0),
                J("ShoulderRight", 0.25, 1.5, 0.0),
            };
            var pose = new ReconstructedPose(1L, joints);

            var e = PoseMeasures.ArmElevationDeg(pose);

            Assert.Equal(90.0, e.LeftDeg, 10);
            Assert.True(double.IsNaN(e.RightDeg));
        }

        [Fact]
        public void ArmElevationDeg_NullPose_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => PoseMeasures.ArmElevationDeg(null!));
        }
    }
}

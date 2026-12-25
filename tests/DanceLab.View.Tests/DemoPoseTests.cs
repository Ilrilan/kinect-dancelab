// T111f8sd9: безоконная проверка правок демо-позы (выделено из Regression/Drivers.cs):
// WithHeadShift сдвигает только сустав «Head» на dxM и dyM, остальные суставы остаются
// как были, у позы без головы суставы не меняются. Окно не создаётся.

using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Правки демо-позы (DemoPose.WithHeadShift), без окна.</summary>
    public class DemoPoseTests
    {
        private static ReconstructedPose Pose(params ReconstructedJoint[] joints)
        {
            return new ReconstructedPose(0, new List<ReconstructedJoint>(joints));
        }

        private static ReconstructedJoint J(string name, double x, double y, double z)
        {
            return new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1.0);
        }

        private static ReconstructedJoint JointOf(ReconstructedPose pose, string name)
        {
            foreach (var joint in pose.Joints)
            {
                if (joint.Name == name)
                {
                    return joint;
                }
            }

            throw new InvalidOperationException("нет сустава " + name);
        }

        private static readonly ReconstructedPose FullPose = Pose(
            J("Head", 0, 1.7, 2.4), J("AnkleLeft", -0.1, 0, 2), J("AnkleRight", 0.1, 0, 2));

        [Fact]
        public void WithHeadShift_ShiftsHeadJointByOffset()
        {
            var shifted = DemoPose.WithHeadShift(FullPose, 0.3, -0.2);

            var head = JointOf(shifted, "Head");
            Assert.Equal(0.3, head.X, 5);
            Assert.Equal(1.5, head.Y, 5);
            Assert.Equal(2.4, head.Z, 5);
        }

        [Fact]
        public void WithHeadShift_KeepsOtherJointsUntouched()
        {
            var shifted = DemoPose.WithHeadShift(FullPose, 0.3, -0.2);

            var left = JointOf(shifted, "AnkleLeft");
            var right = JointOf(shifted, "AnkleRight");
            Assert.Equal(-0.1, left.X, 5);
            Assert.Equal(0, left.Y, 5);
            Assert.Equal(2, left.Z, 5);
            Assert.Equal(0.1, right.X, 5);
        }

        [Fact]
        public void WithHeadShift_WithoutHead_ReturnsUnchangedJoints()
        {
            var pose = Pose(J("AnkleLeft", -0.1, 0, 2), J("AnkleRight", 0.1, 0, 2));

            var shifted = DemoPose.WithHeadShift(pose, 0.3, -0.2);

            Assert.Equal(pose.Joints.Count, shifted.Joints.Count);
            Assert.Equal(-0.1, JointOf(shifted, "AnkleLeft").X, 5);
            Assert.Equal(0.1, JointOf(shifted, "AnkleRight").X, 5);
        }
    }
}

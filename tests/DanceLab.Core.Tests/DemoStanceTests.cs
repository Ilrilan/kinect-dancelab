using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Стойка демо-человека (T111f8sb7, вынесена из GestureDemo в DemoStance): число и
    /// происхождение суставов, кости рук, стороны, сдвиг по X и замена головы.
    /// </summary>
    public class DemoStanceTests
    {
        [Fact]
        public void Stance_TwentyFiveJoints_AllMeasured_AtDepth()
        {
            var stance = DemoStance.Stance();
            Assert.Equal(25, stance.Joints.Count);
            foreach (var joint in stance.Joints)
            {
                Assert.Equal(JointOrigin.Measured, joint.Origin);
                Assert.Equal(1.0, joint.Confidence, 9);
                Assert.Equal(GestureDemo.DepthM, joint.Z, 9);
            }
        }

        [Fact]
        public void Stance_LeftJointsOnPositiveX()
        {
            var stance = DemoStance.Stance();
            Assert.True(stance.Find("ShoulderLeft")!.X > 0.0, "ShoulderLeft.X " + stance.Find("ShoulderLeft")!.X);
            Assert.True(stance.Find("ShoulderRight")!.X < 0.0, "ShoulderRight.X " + stance.Find("ShoulderRight")!.X);
            Assert.True(stance.Find("KneeLeft")!.X > stance.Find("KneeRight")!.X, "левая нога на положительном X");
        }

        [Fact]
        public void Stance_ArmBones_AlongBody()
        {
            var stance = DemoStance.Stance();
            var shoulder = stance.Find("ShoulderLeft")!;
            var elbow = stance.Find("ElbowLeft")!;
            var wrist = stance.Find("WristLeft")!;
            var upper = new Vec3(elbow.X - shoulder.X, elbow.Y - shoulder.Y, elbow.Z - shoulder.Z).Length;
            Assert.Equal(DemoStance.UpperArmM, upper, 9);
            var fore = new Vec3(wrist.X - elbow.X, wrist.Y - elbow.Y, wrist.Z - elbow.Z).Length;
            Assert.Equal(DemoStance.ForearmM, fore, 9);
            Assert.True(elbow.X > shoulder.X, "рука вдоль тела идёт вбок, к положительному X");
        }

        [Fact]
        public void StanceJoints_ShiftMovesEveryJointByX()
        {
            var baseJoints = DemoStance.StanceJoints(new Vec3(0.0, 0.0, 0.0));
            var shifted = DemoStance.StanceJoints(new Vec3(0.5, 0.0, 0.0));
            Assert.Equal(baseJoints.Count, shifted.Count);
            for (var i = 0; i < baseJoints.Count; i++)
            {
                Assert.Equal(baseJoints[i].Name, shifted[i].Name);
                Assert.Equal(baseJoints[i].X + 0.5, shifted[i].X, 9);
                Assert.Equal(baseJoints[i].Y, shifted[i].Y, 9);
                Assert.Equal(baseJoints[i].Z, shifted[i].Z, 9);
            }
        }

        [Fact]
        public void ReplaceHead_MovesHeadOnly()
        {
            var joints = DemoStance.StanceJoints(new Vec3(0.0, 0.0, 0.0));
            DemoStance.ReplaceHead(joints, 0.30, 1.80);
            var pose = new ReconstructedPose(0, joints);
            Assert.Equal(25, pose.Joints.Count);
            var head = pose.Find("Head")!;
            Assert.Equal(0.30, head.X, 9);
            Assert.Equal(1.80, head.Y, 9);
            Assert.Equal(GestureDemo.DepthM, head.Z, 9);
            Assert.Equal(1.52, pose.Find("Neck")!.Y, 9);
        }

        [Fact]
        public void J_BuildsMeasuredJointWithFullConfidence()
        {
            var joint = DemoStance.J("TestJoint", 1.0, 2.0, 3.0);
            Assert.Equal("TestJoint", joint.Name);
            Assert.Equal(1.0, joint.X, 9);
            Assert.Equal(2.0, joint.Y, 9);
            Assert.Equal(3.0, joint.Z, 9);
            Assert.Equal(JointOrigin.Measured, joint.Origin);
            Assert.Equal(1.0, joint.Confidence, 9);
        }
    }
}

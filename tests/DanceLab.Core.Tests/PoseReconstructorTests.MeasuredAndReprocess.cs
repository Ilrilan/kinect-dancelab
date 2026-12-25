using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Capture;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class PoseReconstructorTests
    {
        [Fact]
        public void MeasuredJointsAreReturnedUnchanged()
        {
            var r = new PoseReconstructor("kinect-sdk-2");
            for (var i = 0; i < 90; i++)
            {
                var f = Synth.KinectArm(i);
                var pose = r.Process(f);
                foreach (var j in f.Users[0].Joints)
                {
                    var o = pose.Find(j.Name)!;
                    Assert.Equal(JointOrigin.Measured, o.Origin);
                    Assert.Equal(j.X, o.X);
                    Assert.Equal(j.Y, o.Y);
                    Assert.Equal(j.Z, o.Z);
                }
            }
        }
        [Fact]
        public void WithoutHistoryElbowGoesBehindWristAlongSensorRay()
        {
            var r = new PoseReconstructor("kinect-sdk-2");
            r.SetBoneLengths("ArmLeft", Synth.Upper, Synth.Lower);
            var shoulder = new[] { 0.0, 0.3, 2.5 };
            var wrist = new[] { 0.5, 0.3, 2.5 };
            var pose = r.Process(Synth.Frame(0, Synth.J("ShoulderLeft", shoulder), Synth.J("ElbowLeft", new[] { 9.0, 9.0, 9.0 }, "inferred"), Synth.J("WristLeft", wrist)));
            var elbow = pose.Find("ElbowLeft")!;
            Assert.Equal(JointOrigin.Reconstructed, elbow.Origin);
            Assert.True(elbow.Z > 2.5 + 0.05, "локоть должен быть дальше от сенсора, чем плечо и кисть");
            Assert.InRange(Synth.Dist(shoulder, elbow), Synth.Upper - 1e-6, Synth.Upper + 1e-6);
        }

        [Fact]
        public void BeforeLengthsAreLearnedLostElbowIsInvalid()
        {
            var r = new PoseReconstructor("kinect-sdk-2");
            var pose = r.Process(Synth.KinectArm(0, "inferred"));
            Assert.Equal(JointOrigin.Invalid, pose.Find("ElbowLeft")!.Origin);
            Assert.Equal(JointOrigin.Measured, pose.Find("ShoulderLeft")!.Origin);
            Assert.Equal(JointOrigin.Measured, pose.Find("WristLeft")!.Origin);
        }
        [Fact]
        public void ReprocessingOwnOutputGivesSamePositions()
        {
            var first = new PoseReconstructor("kinect-sdk-2");
            var second = new PoseReconstructor("kinect-sdk-2");
            for (var i = 0; i < 90; i++)
            {
                var (_, e, _) = Synth.Arm(i);
                var lost = i >= 60;
                var pose = first.Process(Synth.KinectArm(i, lost ? "inferred" : "tracked", lost ? new[] { 0.0, 0.0, 0.0 } : null));
                var joints = pose.Joints.Select(j => new RawJoint(j.Name, j.X, j.Y, j.Z, null, j.Origin == JointOrigin.Invalid ? "not-tracked" : "tracked")).ToArray();
                var again = second.Process(Synth.Frame(i, joints));
                foreach (var j in pose.Joints)
                {
                    var a = again.Find(j.Name)!;
                    Assert.InRange(Math.Abs(a.X - j.X) + Math.Abs(a.Y - j.Y) + Math.Abs(a.Z - j.Z), 0, 1e-9);
                }

                Assert.InRange(i, 0, 90);
                Assert.True(e.Length == 3);
            }
        }
    }
}

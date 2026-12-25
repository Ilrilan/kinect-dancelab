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
        private static PoseReconstructor Learned(out int next)
        {
            var r = new PoseReconstructor("kinect-sdk-2");
            for (var i = 0; i < 60; i++)
            {
                r.Process(Synth.KinectArm(i));
            }

            next = 60;
            return r;
        }
        [Fact]
        public void BoneLengthsAreLearnedFromReliableFrames()
        {
            var r = Learned(out _);
            var l = r.BoneLengths["ArmLeft"];
            Assert.InRange(l.Upper, Synth.Upper - 0.002, Synth.Upper + 0.002);
            Assert.InRange(l.Lower, Synth.Lower - 0.002, Synth.Lower + 0.002);
        }

        [Fact]
        public void LostElbowIsReconstructedCloseToTruthWhenHistoryExists()
        {
            var r = Learned(out var n);
            for (var i = n; i < n + 30; i++)
            {
                var (_, e, w) = Synth.Arm(i);
                var garbage = new[] { e[0] + 0.2, e[1] - 0.1, e[2] + 0.1 };
                var pose = r.Process(Synth.KinectArm(i, "inferred", garbage));
                var elbow = pose.Find("ElbowLeft")!;
                Assert.Equal(JointOrigin.Reconstructed, elbow.Origin);
                Assert.True(elbow.Confidence <= 0.6);
                Assert.InRange(Synth.Dist(e, elbow), 0, 0.05);
                Assert.Equal(JointOrigin.Measured, pose.Find("WristLeft")!.Origin);
                Assert.Equal(w[0], pose.Find("WristLeft")!.X);
            }
        }

        [Fact]
        public void ReconstructedElbowKeepsBoneLengths()
        {
            var r = Learned(out var n);
            var l = r.BoneLengths["ArmLeft"];
            for (var i = n; i < n + 20; i++)
            {
                var (s, _, _) = Synth.Arm(i);
                var pose = r.Process(Synth.KinectArm(i, "inferred", new[] { 0.0, 0.0, 0.0 }));
                var elbow = pose.Find("ElbowLeft")!;
                var shoulder = pose.Find("ShoulderLeft")!;
                var wrist = pose.Find("WristLeft")!;
                Assert.InRange(Synth.Dist(shoulder, elbow), l.Upper - 1e-6, l.Upper + 1e-6);
                Assert.InRange(Synth.Dist(elbow, wrist), l.Lower - 0.01, l.Lower + 0.01);
                Assert.Equal(s[0], shoulder.X);
            }
        }
        [Fact]
        public void LostShoulderInvalidatesWholeLimb()
        {
            var r = Learned(out var n);
            var (_, e, w) = Synth.Arm(n);
            var pose = r.Process(Synth.Frame(n, Synth.J("ShoulderLeft", new[] { 0.0, 0.0, 0.0 }, "not-tracked"), Synth.J("ElbowLeft", e), Synth.J("WristLeft", w)));
            Assert.All(new[] { "ShoulderLeft", "ElbowLeft", "WristLeft" }, name => Assert.Equal(JointOrigin.Invalid, pose.Find(name)!.Origin));
        }

        [Fact]
        public void LostWristIsExtrapolatedAlongLastForearmDirection()
        {
            var r = Learned(out var n);
            var pose = r.Process(Synth.KinectArm(n, wristMissing: true));
            var wrist = pose.Find("WristLeft")!;
            Assert.Equal(JointOrigin.Extrapolated, wrist.Origin);
            Assert.InRange(Synth.Dist(Synth.Arm(n).W, wrist), 0, 0.05);
            Assert.InRange(wrist.Confidence, 0.01, 0.4);
        }

        [Fact]
        public void HoldIsLimitedByHoldSeconds()
        {
            var r = Learned(out var n);
            var zero = new[] { 0.0, 0.0, 0.0 };
            var origins = new List<JointOrigin>();
            for (var i = n; i < n + 20; i++)
            {
                var pose = r.Process(Synth.Frame(i, Synth.J("ShoulderLeft", Synth.Shoulder), Synth.J("ElbowLeft", zero, "not-tracked"), Synth.J("WristLeft", zero, "not-tracked")));
                origins.Add(pose.Find("WristLeft")!.Origin);
            }

            Assert.Equal(JointOrigin.Extrapolated, origins[0]);
            Assert.Equal(JointOrigin.Extrapolated, origins[5]);
            Assert.Equal(JointOrigin.Invalid, origins[19]);
        }

        [Fact]
        public void ElbowJumpFasterThanSpeedLimitIsTreatedAsOutlier()
        {
            var r = Learned(out var n);
            var (_, e, _) = Synth.Arm(n);
            var jumped = new[] { e[0] + 1.0, e[1], e[2] };
            var pose = r.Process(Synth.KinectArm(n, "tracked", jumped));
            var elbow = pose.Find("ElbowLeft")!;
            Assert.Equal(JointOrigin.Reconstructed, elbow.Origin);
            Assert.InRange(Synth.Dist(e, elbow), 0, 0.05);
        }
        [Fact]
        public void FrameWithoutUsersGivesEmptyPose()
        {
            var r = Learned(out var n);
            var pose = r.Process(new SkeletonFrame(n * 33333L, 0, new List<TrackedUser>()));
            Assert.Empty(pose.Joints);
        }
    }
}

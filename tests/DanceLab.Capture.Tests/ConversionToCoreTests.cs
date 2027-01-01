using System.Collections.Generic;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Capture.Tests
{
    /// <summary>T112s-a1: перевод типов захвата в минимальные типы ядра Reconstruction (Conversion.ToCore).</summary>
    public class ConversionToCoreTests
    {
        [Fact]
        public void ToCoreTranslatesFrameWithJoints()
        {
            var joints = new List<RawJoint>
            {
                new RawJoint("ShoulderLeft", 0.2, 0.4, 2.5, 0.8, "tracked"),
                new RawJoint("ElbowLeft", 0.3, 0.1, 2.4)
            };
            var frame = new SkeletonFrame(33333L, 444440L, new List<TrackedUser> { new TrackedUser(7, joints) });

            SourceFrame core = Conversion.ToCore(frame);

            Assert.Equal(33333L, core.DeviceTimeUs);
            Assert.Equal(444440L, core.HostTimeUtcTicks);
            Assert.Single(core.Users);
            Assert.Equal(7, core.Users[0].Id);
            Assert.Equal(2, core.Users[0].Joints.Count);
            Assert.Equal("ShoulderLeft", core.Users[0].Joints[0].Name);
            Assert.Equal(0.2, core.Users[0].Joints[0].X);
            Assert.Equal(0.4, core.Users[0].Joints[0].Y);
            Assert.Equal(2.5, core.Users[0].Joints[0].Z);
            Assert.Equal(0.8, core.Users[0].Joints[0].Conf);
            Assert.Equal("tracked", core.Users[0].Joints[0].State);
            Assert.Null(core.Users[0].Joints[1].Conf);
            Assert.Null(core.Users[0].Joints[1].State);

            SourceFrame viaOperator = frame;
            Assert.Equal(core.DeviceTimeUs, viaOperator.DeviceTimeUs);
            Assert.Equal(7, viaOperator.Users[0].Id);
            Assert.Equal(2, viaOperator.Users[0].Joints.Count);
        }

        [Fact]
        public void ToCoreEmptyFrameKeepsTimesWithoutUsers()
        {
            var frame = new SkeletonFrame(111L, 222L, new List<TrackedUser>());

            SourceFrame core = Conversion.ToCore(frame);

            Assert.Equal(111L, core.DeviceTimeUs);
            Assert.Equal(222L, core.HostTimeUtcTicks);
            Assert.Empty(core.Users);

            SourceFrame viaOperator = frame;
            Assert.Empty(viaOperator.Users);
        }

        [Fact]
        public void ToFrameTranslatesJointsByOrigin()
        {
            var scene = new SceneInfo(new[] { 0.0, 1.0, 0.0, -2.0 });
            var source = new SkeletonFrame(777L, 888L, new List<TrackedUser> { new TrackedUser(3, new List<RawJoint>()) }, scene);
            var pose = new ReconstructedPose(777L, new List<ReconstructedJoint>
            {
                new ReconstructedJoint("ShoulderLeft", 0.2, 0.4, 2.5, JointOrigin.Measured, 0.8),
                new ReconstructedJoint("ElbowLeft", 0.3, 0.1, 2.4, JointOrigin.Reconstructed, 0.5),
                new ReconstructedJoint("WristLeft", 0.4, 0.0, 2.3, JointOrigin.Extrapolated, 0.4),
                new ReconstructedJoint("AnkleLeft", 9.0, 9.0, 9.0, JointOrigin.Invalid, 0.7)
            });

            SkeletonFrame frame = Conversion.ToFrame(pose, source);

            Assert.Equal(777L, frame.DeviceTimeUs);
            Assert.Equal(888L, frame.HostTimeUtcTicks);
            Assert.Single(frame.Users);
            Assert.Equal(3, frame.Users[0].Id);
            Assert.Same(scene, frame.Scene);
            Assert.Equal(4, frame.Users[0].Joints.Count);
            Assert.Equal("tracked", frame.Users[0].Joints[0].State);
            Assert.Equal(0.2, frame.Users[0].Joints[0].X);
            Assert.Equal(0.8, frame.Users[0].Joints[0].Conf);
            Assert.Equal("reconstructed", frame.Users[0].Joints[1].State);
            Assert.Equal(0.5, frame.Users[0].Joints[1].Conf);
            Assert.Equal("extrapolated", frame.Users[0].Joints[2].State);
            Assert.Equal(0.4, frame.Users[0].Joints[2].Conf);
            Assert.Equal("not-tracked", frame.Users[0].Joints[3].State);
            Assert.Equal(0.0, frame.Users[0].Joints[3].X);
            Assert.Equal(0.0, frame.Users[0].Joints[3].Y);
            Assert.Equal(0.0, frame.Users[0].Joints[3].Z);
            Assert.Equal(0.0, frame.Users[0].Joints[3].Conf);
        }

        [Fact]
        public void ToFrameEmptyPoseKeepsTimesAndScene()
        {
            var scene = new SceneInfo(new[] { 0.0, 1.0, 0.0, -2.0 });
            var source = new SkeletonFrame(111L, 222L, new List<TrackedUser> { new TrackedUser(3, new List<RawJoint>()) }, scene);

            SkeletonFrame frame = Conversion.ToFrame(new ReconstructedPose(111L, new List<ReconstructedJoint>()), source);

            Assert.Equal(111L, frame.DeviceTimeUs);
            Assert.Equal(222L, frame.HostTimeUtcTicks);
            Assert.Empty(frame.Users);
            Assert.Same(scene, frame.Scene);
        }
    }
}

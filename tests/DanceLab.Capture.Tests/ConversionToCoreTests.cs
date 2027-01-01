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
    }
}

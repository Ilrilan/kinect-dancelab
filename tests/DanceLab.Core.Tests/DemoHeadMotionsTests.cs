using DanceLab.Core.Gestures;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Кивки и покачивания демо-человека (T111f8sb7, вынесены из GestureDemo в DemoHeadMotions):
    /// голова стойки сдвигается расстоянием или углами в позе.
    /// </summary>
    public class DemoHeadMotionsTests
    {
        [Fact]
        public void Nod_MovesHeadVertically_KeepsRestOfStance()
        {
            var stance = DemoStance.Stance();
            var nod = DemoHeadMotions.Nod(0.02);
            var head = nod.Find("Head")!;
            Assert.Equal(DemoStance.HeadYm + 0.02, head.Y, 9);
            Assert.Equal(0.0, head.X, 9);
            Assert.Equal(GestureDemo.DepthM, head.Z, 9);
            var neckStance = stance.Find("Neck")!;
            var neckNod = nod.Find("Neck")!;
            Assert.Equal(neckStance.X, neckNod.X, 9);
            Assert.Equal(neckStance.Y, neckNod.Y, 9);
            Assert.Equal(neckStance.Z, neckNod.Z, 9);
            Assert.Equal(stance.Joints.Count, nod.Joints.Count);
        }

        [Fact]
        public void Shake_MovesHeadSideways()
        {
            var head = DemoHeadMotions.Shake(0.03).Find("Head")!;
            Assert.Equal(0.03, head.X, 9);
            Assert.Equal(DemoStance.HeadYm, head.Y, 9);
            Assert.Equal(GestureDemo.DepthM, head.Z, 9);
        }

        [Fact]
        public void Nod_Zero_HeadAtRestHeight()
        {
            Assert.Equal(DemoStance.HeadYm, DemoHeadMotions.Nod(0.0).Find("Head")!.Y, 9);
        }

        [Fact]
        public void NodByPitch_SetsPitchYawZero()
        {
            var pose = DemoHeadMotions.NodByPitch(15.0);
            Assert.Equal(15.0, pose.HeadPitchDeg, 9);
            Assert.Equal(0.0, pose.HeadYawDeg, 9);
            Assert.Equal(DemoStance.HeadYm, pose.Find("Head")!.Y, 9);
        }

        [Fact]
        public void ShakeByYaw_SetsYawPitchZero()
        {
            var pose = DemoHeadMotions.ShakeByYaw(-25.0);
            Assert.Equal(-25.0, pose.HeadYawDeg, 9);
            Assert.Equal(0.0, pose.HeadPitchDeg, 9);
            Assert.Equal(DemoStance.HeadYm, pose.Find("Head")!.Y, 9);
        }

        [Fact]
        public void Motions_KeepDeviceTimeAndJointCount()
        {
            Assert.Equal(0, DemoHeadMotions.Nod(0.01).DeviceTimeUs);
            Assert.Equal(0, DemoHeadMotions.Shake(0.01).DeviceTimeUs);
            var byAngles = DemoHeadMotions.NodByPitch(10.0);
            Assert.Equal(0, byAngles.DeviceTimeUs);
            Assert.Equal(25, byAngles.Joints.Count);
        }
    }
}

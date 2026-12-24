using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Показ рукой у демо-человека (T111f8sb7, вынесен из GestureDemo в DemoPointing):
    /// точка глаз, луч указания в точку экрана демо-сцены и боковая левая рука.
    /// </summary>
    public class DemoPointingTests
    {
        /// <summary>Окно, пиксели (как в GestureTests).</summary>
        private const double WindowW = 1320.0;

        private const double WindowH = 780.0;

        [Fact]
        public void Eye_IsAtHeadFrontTowardRight()
        {
            // Точка глаз в стойке: вперёд от центра головы по направлению опущенной правой
            // руки (горизонтально в отрицательный X), сдвиг в сторону нулевой (правое плечо
            // на том же луче).
            var eye = DemoPointing.Eye();
            Assert.Equal(-0.10, eye.X, 6);
            Assert.Equal(1.70, eye.Y, 6);
            Assert.Equal(GestureDemo.DepthM, eye.Z, 6);
        }

        [Fact]
        public void PointAt_ArmStraight_ShoulderAtStance_ReachAtHandTip()
        {
            var pose = DemoPointing.PointAt(WindowW / 2.0, WindowH / 2.0, WindowW, WindowH);
            var shoulder = pose.Find("ShoulderRight")!;
            Assert.Equal(-DemoStance.ShoulderXM, shoulder.X, 9);
            Assert.Equal(DemoStance.ShoulderYm, shoulder.Y, 9);
            Assert.Equal(GestureDemo.DepthM, shoulder.Z, 9);
            var elbow = pose.Find("ElbowRight")!;
            var tip = pose.Find("HandTipRight")!;
            var toTip = new Vec3(tip.X - shoulder.X, tip.Y - shoulder.Y, tip.Z - shoulder.Z);
            var toElbow = new Vec3(elbow.X - shoulder.X, elbow.Y - shoulder.Y, elbow.Z - shoulder.Z);
            Assert.Equal(1.0, Vec3.Dot(toTip.Normalized(), toElbow.Normalized()), 9);
            Assert.Equal(DemoStance.ArmM + 0.14, toTip.Length, 9);
        }

        [Fact]
        public void PointAt_TipOnRayFromEyeToSceneTarget()
        {
            var pose = DemoPointing.PointAt(950.0, 280.0, WindowW, WindowH);
            var head = pose.Find("Head")!;
            var shoulder = pose.Find("ShoulderRight")!;
            var tip = pose.Find("HandTipRight")!;
            var origin = PointingRay.Eye(
                new Vec3(head.X, head.Y, head.Z),
                new Vec3(shoulder.X, shoulder.Y, shoulder.Z),
                new Vec3(tip.X, tip.Y, tip.Z));
            var target = GestureDemo.Scene.Point(950.0 / WindowW, 1.0 - (280.0 / WindowH));
            var toTip = new Vec3(tip.X - origin.X, tip.Y - origin.Y, tip.Z - origin.Z);
            var toTarget = new Vec3(target.X - origin.X, target.Y - origin.Y, target.Z - origin.Z);
            Assert.Equal(1.0, Vec3.Dot(toTip.Normalized(), toTarget.Normalized()), 6);
        }

        [Fact]
        public void PointAt_Shifted_RayStillHitsSameSceneTarget()
        {
            // Игрок сдвинут по X на 0.3 м: луч указания проходит в ту же точку экрана.
            var u = 950.0 / WindowW;
            var v = 1.0 - (280.0 / WindowH);
            var target = GestureDemo.Scene.Point(u, v);
            var pose = DemoPointing.PointAt(950.0, 280.0, WindowW, WindowH, 0.3);
            var head = pose.Find("Head")!;
            Assert.Equal(0.3, head.X, 9);
            var shoulder = pose.Find("ShoulderRight")!;
            var tip = pose.Find("HandTipRight")!;
            var origin = PointingRay.Eye(
                new Vec3(head.X, head.Y, head.Z),
                new Vec3(shoulder.X, shoulder.Y, shoulder.Z),
                new Vec3(tip.X, tip.Y, tip.Z));
            var toTip = new Vec3(tip.X - origin.X, tip.Y - origin.Y, tip.Z - origin.Z);
            var toTarget = new Vec3(target.X - origin.X, target.Y - origin.Y, target.Z - origin.Z);
            Assert.Equal(1.0, Vec3.Dot(toTip.Normalized(), toTarget.Normalized()), 6);
        }

        [Fact]
        public void WithSideArm_HorizontalAt90Degrees()
        {
            var pose = DemoPointing.WithSideArm(DemoStance.Stance(), 90.0);
            var shoulder = pose.Find("ShoulderLeft")!;
            var elbow = pose.Find("ElbowLeft")!;
            Assert.Equal(shoulder.Y, elbow.Y, 9);
            Assert.Equal(shoulder.X + DemoStance.UpperArmM, elbow.X, 9);
        }

        [Fact]
        public void WithSideArm_ZeroDegrees_ArmStraightDown()
        {
            var pose = DemoPointing.WithSideArm(DemoStance.Stance(), 0.0);
            var shoulder = pose.Find("ShoulderLeft")!;
            var elbow = pose.Find("ElbowLeft")!;
            Assert.Equal(shoulder.X, elbow.X, 9);
            Assert.Equal(shoulder.Y - DemoStance.UpperArmM, elbow.Y, 9);
        }

        [Fact]
        public void WithSideArm_KeepsOtherJointsAndTime()
        {
            var stance = DemoStance.Stance();
            var pose = DemoPointing.WithSideArm(stance, 45.0);
            Assert.Equal(stance.DeviceTimeUs, pose.DeviceTimeUs);
            Assert.Equal(stance.Joints.Count, pose.Joints.Count);
            Assert.Equal(stance.Find("ShoulderLeft")!.X, pose.Find("ShoulderLeft")!.X, 9);
            Assert.Equal(stance.Find("Head")!.Y, pose.Find("Head")!.Y, 9);
            Assert.Equal(stance.Find("KneeRight")!.X, pose.Find("KneeRight")!.X, 9);
        }

        [Fact]
        public void WithSideArm_AllHandJointsOnOneRayFromShoulder()
        {
            var pose = DemoPointing.WithSideArm(DemoStance.Stance(), 60.0);
            var shoulder = pose.Find("ShoulderLeft")!;
            var elbow = pose.Find("ElbowLeft")!;
            var wrist = pose.Find("WristLeft")!;
            var handTip = pose.Find("HandTipLeft")!;
            var thumb = pose.Find("ThumbLeft")!;
            var dir = new Vec3(elbow.X - shoulder.X, elbow.Y - shoulder.Y, elbow.Z - shoulder.Z).Normalized();
            Assert.Equal(1.0, Vec3.Dot(new Vec3(wrist.X - shoulder.X, wrist.Y - shoulder.Y, wrist.Z - shoulder.Z).Normalized(), dir), 9);
            Assert.Equal(1.0, Vec3.Dot(new Vec3(handTip.X - shoulder.X, handTip.Y - shoulder.Y, handTip.Z - shoulder.Z).Normalized(), dir), 9);
            Assert.Equal(1.0, Vec3.Dot(new Vec3(thumb.X - shoulder.X, thumb.Y - shoulder.Y, thumb.Z - shoulder.Z).Normalized(), dir), 9);
            Assert.Equal(DemoStance.ArmM + 0.14, new Vec3(handTip.X - shoulder.X, handTip.Y - shoulder.Y, handTip.Z - shoulder.Z).Length, 9);
        }
    }
}

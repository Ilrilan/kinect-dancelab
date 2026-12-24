using System;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;
using static DanceLab.Core.Tests.GestureHeadAngleHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>Углы в позе (T110h3, конструктор позы) и прежнее правило по сдвигу точки без углов.</summary>
    public class GestureHeadAnglePoseTests
    {
        [Fact]
        public void ArmsUpHeadShift_WithAngles_NotANod()
        {
            // Подъём рук вверх смещает голову относительно плеч на 17 см (запись владельца),
            // но углы лица (+5, −5) почти не меняются: кивка по углам быть не должно.
            var tracker = new GestureTracker();
            var pose = GestureDemo.Nod(-0.17).WithHeadAngles(5.0, -5.0);
            var nods = 0;
            var shakes = 0;
            for (var i = 0; i < 90; i++)
            {
                var frame = tracker.Update(i * Step, pose);
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            Assert.Equal(0, nods);
            Assert.Equal(0, shakes);
        }

        [Fact]
        public void NoAngles_PointPathRules_NodAndShakeFireOnce()
        {
            // Без углов в позе работают прежние правила по сдвигу точки: Nod(−0,10) —
            // один кадр с Nod; Shake(+0,10) затем Shake(−0,10) — один кадр с Shake.
            var nodTracker = new GestureTracker();
            var nods = 0;
            for (var i = 0; i < 30; i++)
            {
                nods += nodTracker.Update(i * Step, GestureDemo.Stance()).Nod ? 1 : 0;
            }

            for (var i = 30; i < 90; i++)
            {
                nods += nodTracker.Update(i * Step, GestureDemo.Nod(-0.10)).Nod ? 1 : 0;
            }

            Assert.Equal(1, nods);

            var shakeTracker = new GestureTracker();
            var shakes = 0;
            for (var i = 0; i < 30; i++)
            {
                shakes += shakeTracker.Update(i * Step, GestureDemo.Stance()).Shake ? 1 : 0;
            }

            for (var i = 30; i < 39; i++)
            {
                shakes += shakeTracker.Update(i * Step, GestureDemo.Shake(0.10)).Shake ? 1 : 0;
            }

            for (var i = 39; i < 48; i++)
            {
                shakes += shakeTracker.Update(i * Step, GestureDemo.Shake(-0.10)).Shake ? 1 : 0;
            }

            Assert.Equal(1, shakes);
        }

        [Fact]
        public void Pose_ConstructorGivesNaN_WithHeadAnglesCopiesUnchanged()
        {
            var pose = GestureDemo.Stance();
            Assert.True(double.IsNaN(pose.HeadYawDeg), "HeadYawDeg " + pose.HeadYawDeg);
            Assert.True(double.IsNaN(pose.HeadPitchDeg), "HeadPitchDeg " + pose.HeadPitchDeg);

            var withAngles = pose.WithHeadAngles(17.0, -8.0);
            Assert.Equal(17.0, withAngles.HeadYawDeg);
            Assert.Equal(-8.0, withAngles.HeadPitchDeg);
            Assert.Equal(pose.DeviceTimeUs, withAngles.DeviceTimeUs);
            Assert.Same(pose.Joints, withAngles.Joints);

            // Исходная поза не меняется.
            Assert.True(double.IsNaN(pose.HeadYawDeg), "исходная HeadYawDeg " + pose.HeadYawDeg);
            Assert.True(double.IsNaN(pose.HeadPitchDeg), "исходная HeadPitchDeg " + pose.HeadPitchDeg);
        }

        /// <summary>
        /// Правка первого контура T110h3: после потери указывающей руки (стойка дольше
        /// HoldOffSec) ступени успокоения сброшены — первый кадр второго наведения равен
        /// сырым суставам позы (как Calm_PointingStart_FirstFrameEqualsRaw), Still ложен.
        /// </summary>
        [Fact]
        public void PointAt_LostHand_NextPointingStartsRaw()
        {
            var tracker = new GestureTracker();
            var first = GestureDemo.PointAt(950.0, 280.0, WindowW, WindowH);
            GestureFrame frame = default!;
            for (var i = 0; i < 9; i++)
            {
                frame = tracker.Update(i * Step, first);
            }

            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);

            // Стойка дольше HoldOffSec (0,4 с): курсор гаснет, ступени успокоения сбрасываются.
            var lostAt = -1;
            for (var i = 9; i < 45; i++)
            {
                frame = tracker.Update(i * Step, GestureDemo.Stance());
                if (frame.Pointing.Hand == PointingHand.None && lostAt < 0)
                {
                    lostAt = i;
                }
            }

            Assert.True(lostAt >= 0, "курсор не погас после стойки");

            // Второе наведение в другую точку: первый кадр с курсором равен сырым суставам.
            var second = GestureDemo.PointAt(300.0, 550.0, WindowW, WindowH);
            GestureFrame resumed = default!;
            var resumedAt = -1;
            for (var i = 45; i < 75; i++)
            {
                resumed = tracker.Update(i * Step, second);
                if (resumed.Pointing.Hand == PointingHand.Right)
                {
                    resumedAt = i;
                    break;
                }
            }

            Assert.True(resumedAt >= 0, "второе наведение не показало курсор");
            var rawTip = PointingRay.Tip(second, PointingHand.Right)!.Value;
            var headJoint = second.Find("Head")!;
            var shoulderJoint = second.Find("ShoulderRight")!;
            var rawOrigin = PointingRay.Eye(
                new Vec3(headJoint.X, headJoint.Y, headJoint.Z),
                new Vec3(shoulderJoint.X, shoulderJoint.Y, shoulderJoint.Z),
                rawTip);
            Assert.Equal(rawOrigin.X, resumed.Pointing.Origin.X, 9);
            Assert.Equal(rawOrigin.Y, resumed.Pointing.Origin.Y, 9);
            Assert.Equal(rawOrigin.Z, resumed.Pointing.Origin.Z, 9);
            Assert.Equal(rawTip.X, resumed.Pointing.Tip.X, 9);
            Assert.Equal(rawTip.Y, resumed.Pointing.Tip.Y, 9);
            Assert.Equal(rawTip.Z, resumed.Pointing.Tip.Z, 9);
            Assert.False(resumed.Pointing.Still);
            Assert.Equal(default, resumed.Pointing.StillOrigin);
            Assert.Equal(default, resumed.Pointing.StillTip);
        }
    }
}

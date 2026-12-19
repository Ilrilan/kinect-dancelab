using System;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Кивок и покачивание по углам головы (specs/player/trial-gesture-menu.md, T110m):
    /// углы HeadYawDeg/HeadPitchDeg в позе, база углов с HeadAnglesFreezeDeg, пороги
    /// NodPitchDeg и ShakeYawDeg, общий CooldownSec с путём по сдвигу точки, сбросы при
    /// пропавшей позе и пропавших углах. Плюс правка первого контура T110h3: потеря
    /// указывающей руки сбрасывает ступени успокоения. Кадры шагом 1/30 с.
    /// </summary>
    public class GestureHeadAngleTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        /// <summary>Окно регрессий, пиксели (как в GestureTests).</summary>
        private const double WindowW = 1320.0;

        private const double WindowH = 780.0;

        [Fact]
        public void Nod_ByAngles_FiresOnceThenAgainAfterRecovery()
        {
            var tracker = new GestureTracker();
            var nods = 0;
            var shakes = 0;

            // Секунда ровного наклона +5: база углов ставится в (0, +5).
            for (var i = 0; i < 30; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.NodByPitch(5.0));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            // Наклон до −20: ровно один кадр с Nod (25 градусов от базы при пороге 12).
            for (var i = 30; i < 60; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.NodByPitch(-20.0));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            Assert.Equal(1, nods);
            Assert.Equal(0, shakes);

            // Держать наклон ещё секунду (всего две): всё ещё один.
            for (var i = 60; i < 90; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.NodByPitch(-20.0));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            Assert.Equal(1, nods);
            Assert.Equal(0, shakes);

            // Подъём (+5): взвод возвращается (отклонение ближе половины порога), кивка нет.
            for (var i = 90; i < 120; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.NodByPitch(5.0));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            Assert.Equal(1, nods);

            // Второй кивок после CooldownSec: снова ровно один кадр с Nod.
            for (var i = 120; i < 180; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.NodByPitch(-20.0));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            Assert.Equal(2, nods);
            Assert.Equal(0, shakes);

            // Ровные углы (0, 0) пять секунд: ни одного жеста.
            var stillNods = 0;
            var stillShakes = 0;
            for (var i = 180; i < 330; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.NodByPitch(0.0));
                stillNods += frame.Nod ? 1 : 0;
                stillShakes += frame.Shake ? 1 : 0;
            }

            Assert.Equal(0, stillNods);
            Assert.Equal(0, stillShakes);
        }

        [Fact]
        public void Shake_ByAngles_TwoSidesWithinWindow_FiresOnce()
        {
            var tracker = new GestureTracker();
            var shakes = 0;

            // Секунда ровных углов: база (0, 0).
            for (var i = 0; i < 30; i++)
            {
                shakes += tracker.Update(i * Step, GestureDemo.NodByPitch(0.0)).Shake ? 1 : 0;
            }

            // +30 на 0,3 секунды: взвод одной стороны (30 градусов от базы при пороге 15).
            for (var i = 30; i < 39; i++)
            {
                shakes += tracker.Update(i * Step, GestureDemo.ShakeByYaw(30.0)).Shake ? 1 : 0;
            }

            // −30 в пределах ShakeWindowSec: ровно один кадр с Shake.
            for (var i = 39; i < 48; i++)
            {
                shakes += tracker.Update(i * Step, GestureDemo.ShakeByYaw(-30.0)).Shake ? 1 : 0;
            }

            Assert.Equal(1, shakes);
        }

        [Fact]
        public void Shake_ByAngles_SingleSide_NeverFires()
        {
            var tracker = new GestureTracker();
            var shakes = 0;

            // Секунда ровных углов, затем только +30 две секунды: ни одного.
            for (var i = 0; i < 30; i++)
            {
                shakes += tracker.Update(i * Step, GestureDemo.NodByPitch(0.0)).Shake ? 1 : 0;
            }

            for (var i = 30; i < 90; i++)
            {
                shakes += tracker.Update(i * Step, GestureDemo.ShakeByYaw(30.0)).Shake ? 1 : 0;
            }

            Assert.Equal(0, shakes);
        }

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
        public void AnglesLostMidShake_ArmingDropped_NoShake()
        {
            var tracker = new GestureTracker();
            var shakes = 0;
            var nods = 0;

            // Секунда ровных углов: база (0, 0).
            for (var i = 0; i < 30; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.NodByPitch(0.0));
                shakes += frame.Shake ? 1 : 0;
                nods += frame.Nod ? 1 : 0;
            }

            // +30: взвод покачивания.
            for (var i = 30; i < 39; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.ShakeByYaw(30.0));
                shakes += frame.Shake ? 1 : 0;
                nods += frame.Nod ? 1 : 0;
            }

            // Углы пропали (поза без углов) на 0,2 секунды: взвод углов сброшен.
            for (var i = 39; i < 45; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.Nod(0.0));
                shakes += frame.Shake ? 1 : 0;
                nods += frame.Nod ? 1 : 0;
            }

            // Снова углы, в другую сторону: база ставится заново, Shake не срабатывает.
            for (var i = 45; i < 75; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.ShakeByYaw(-30.0));
                shakes += frame.Shake ? 1 : 0;
                nods += frame.Nod ? 1 : 0;
            }

            Assert.Equal(0, shakes);
            Assert.Equal(0, nods);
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
            var rawShoulder = second.Find("ShoulderRight")!;
            var rawWrist = second.Find("WristRight")!;
            Assert.Equal(rawShoulder.X, resumed.Pointing.Shoulder.X, 9);
            Assert.Equal(rawShoulder.Y, resumed.Pointing.Shoulder.Y, 9);
            Assert.Equal(rawShoulder.Z, resumed.Pointing.Shoulder.Z, 9);
            Assert.Equal(rawWrist.X, resumed.Pointing.Wrist.X, 9);
            Assert.Equal(rawWrist.Y, resumed.Pointing.Wrist.Y, 9);
            Assert.Equal(rawWrist.Z, resumed.Pointing.Wrist.Z, 9);
            Assert.False(resumed.Pointing.Still);
            Assert.Equal(default, resumed.Pointing.StillShoulder);
            Assert.Equal(default, resumed.Pointing.StillWrist);
        }
    }
}

using System;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Кивок и покачивание по углам головы (specs/player/trial-gesture-menu.md, T110m, T110m2):
    /// углы HeadYawDeg/HeadPitchDeg в позе, база углов обновляется только в покое (размах угла
    /// за HeadQuietWindowSec не больше HeadQuietRangeDeg, заморозки по расстоянию нет), кадры
    /// без углов в пределах AngleGraceSec не сбрасывают базу и взводы, кивок вне наведения
    /// требует неподвижного yaw, пороги NodPitchDeg и ShakeYawDeg, общий CooldownSec с путём
    /// по сдвигу точки. Плюс правка первого контура T110h3: потеря указывающей руки сбрасывает
    /// ступени успокоения. Кадры шагом 1/30 с.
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

            // Наклон до −20: ровно один кадр с Nod (25 градусов от базы при пороге 12; yaw
            // неподвижен — гейт кива вне наведения пройден).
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

            // +30 на 0,3 секунды: взвод одной стороны (30 градусов от базы при пороге 12).
            for (var i = 30; i < 39; i++)
            {
                shakes += tracker.Update(i * Step, GestureDemo.ShakeByYaw(30.0)).Shake ? 1 : 0;
            }

            // −30 в пределах ShakeWindowSec (теперь 1,4): ровно один кадр с Shake.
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

        /// <summary>
        /// Правило углов головы по записи владельца (T110m2, случай 1): база не следует за
        /// быстрым поворотом — +30 на 0,4 секунды держит базу на месте (размах за окно больше
        /// HeadQuietRangeDeg), затем −30: ровно один кадр с Shake.
        /// </summary>
        [Fact]
        public void FastTurn_BaseDoesNotFollow_OppositeShakeFires()
        {
            var tracker = new GestureTracker();
            var shakes = 0;

            // Секунда ровных углов: база (0, 0).
            for (var i = 0; i < 30; i++)
            {
                shakes += tracker.Update(i * Step, GestureDemo.NodByPitch(0.0)).Shake ? 1 : 0;
            }

            // +30 на 0,4 секунды: взвод одной стороны, база yaw не двигается.
            for (var i = 30; i < 42; i++)
            {
                shakes += tracker.Update(i * Step, GestureDemo.ShakeByYaw(30.0)).Shake ? 1 : 0;
            }

            // −30: ровно один кадр с Shake.
            for (var i = 42; i < 60; i++)
            {
                shakes += tracker.Update(i * Step, GestureDemo.ShakeByYaw(-30.0)).Shake ? 1 : 0;
            }

            Assert.Equal(1, shakes);
        }

        /// <summary>
        /// Правило углов головы по записи владельца (T110m2, случай 2): голова осталась в
        /// повороте (+30 три секунды), база за это время переезжает на место поворота, затем
        /// NodByPitch(−20): ровно один кадр с Nod (пока yaw дальше NodYawOffsetDeg от базы,
        /// гейт вне наведения не пускает, взвод не тратится; когда yaw подтянулся — кивок).
        /// </summary>
        [Fact]
        public void TurnHeld_BaseCatchesUp_NodFires()
        {
            var tracker = new GestureTracker();
            var nods = 0;
            var shakes = 0;

            // Секунда ровных углов: база (0, 0).
            for (var i = 0; i < 30; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.NodByPitch(0.0));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            // Поворот +30 три секунды: база yaw следует (размах за окно нулевой).
            for (var i = 30; i < 120; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.ShakeByYaw(30.0));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            // Наклон −20 при повёрнутой голове: ровно один кадр с Nod.
            for (var i = 120; i < 180; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.NodByPitch(-20.0));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            Assert.Equal(1, nods);
            Assert.Equal(0, shakes);
        }

        /// <summary>
        /// Правило углов головы по записи владельца (T110m2, случай 3): поворот и наклон
        /// одновременно вне наведения — yaw уходит на 25 градусов за 0,3 секунды, в середине
        /// поворота связка pitch-yaw даёт резкий провал наклона до −13 (по записи −11…−13):
        /// ни одного Nod (гейт: размах yaw за NodYawGateSec больше NodYawMovingDeg, потом yaw
        /// дальше NodYawOffsetDeg от базы; когда голова успокоилась, наклон уже не дотягивает
        /// до порога).
        /// </summary>
        [Fact]
        public void TurnAndDip_NoPointing_NoNod()
        {
            var tracker = new GestureTracker();
            var nods = 0;
            var shakes = 0;

            // Секунда ровных углов: база (0, 0).
            for (var i = 0; i < 30; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.NodByPitch(0.0));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            // Поворот на 25 градусов за 0,3 секунды (9 кадров), в середине поворота (кадр 34)
            // провал наклона до −13.
            for (var i = 30; i < 39; i++)
            {
                var yaw = 25.0 * (i - 29) / 9.0;
                var pitch = i < 34 ? 0.0 : -13.0;
                var frame = tracker.Update(i * Step, GestureDemo.Stance().WithHeadAngles(yaw, pitch));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            // Держать поворот и наклон ещё 1,7 секунды: кивка нет.
            for (var i = 39; i < 90; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.Stance().WithHeadAngles(25.0, -13.0));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            Assert.Equal(0, nods);
            Assert.Equal(0, shakes);
        }

        /// <summary>
        /// Правило углов головы по записи владельца (T110m2, случай 4): та же траектория
        /// «поворот + провал наклона», но человек наводит — поднятая указывающая рука неподвижна
        /// в точке, углы меняются по кадрам. Гейт вне наведения не действует: ровно один кадр
        /// с Nod.
        /// </summary>
        [Fact]
        public void TurnAndDip_Pointing_OneNod()
        {
            var tracker = new GestureTracker();
            var nods = 0;
            var shakes = 0;

            // Секунда наведения с ровными углами (курсор появляется после HoldOnSec).
            for (var i = 0; i < 30; i++)
            {
                var pose = GestureDemo.PointAt(950.0, 280.0, WindowW, WindowH).WithHeadAngles(0.0, 0.0);
                var frame = tracker.Update(i * Step, pose);
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            // Поворот на 25 градусов за 0,3 секунды, в середине поворота провал наклона до −13.
            for (var i = 30; i < 39; i++)
            {
                var yaw = 25.0 * (i - 29) / 9.0;
                var pitch = i < 34 ? 0.0 : -13.0;
                var pose = GestureDemo.PointAt(950.0, 280.0, WindowW, WindowH).WithHeadAngles(yaw, pitch);
                var frame = tracker.Update(i * Step, pose);
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            // Держать поворот и наклон ещё 1,7 секунды: всё ещё один.
            for (var i = 39; i < 90; i++)
            {
                var pose = GestureDemo.PointAt(950.0, 280.0, WindowW, WindowH).WithHeadAngles(25.0, -13.0);
                var frame = tracker.Update(i * Step, pose);
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            Assert.Equal(1, nods);
            Assert.Equal(0, shakes);
        }

        /// <summary>
        /// Правило углов головы по записи владельца (T110m2, случай 5): кадры без углов 0,2
        /// секунды (меньше AngleGraceSec) посреди взвода покачивания — база и взвод
        /// сохраняются, после возврата углов и ухода в другую сторону ровно один кадр с Shake.
        /// </summary>
        [Fact]
        public void AnglesAbsent_02s_ArmingKept_ShakeFires()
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

            // +30 на 0,3 секунды: взвод покачивания.
            for (var i = 30; i < 39; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.ShakeByYaw(30.0));
                shakes += frame.Shake ? 1 : 0;
                nods += frame.Nod ? 1 : 0;
            }

            // Углы пропали (поза без углов) на 0,2 секунды: в пределах AngleGraceSec взвод сохранён.
            for (var i = 39; i < 45; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.Nod(0.0));
                shakes += frame.Shake ? 1 : 0;
                nods += frame.Nod ? 1 : 0;
            }

            // Снова углы, в другую сторону: та же база и тот же взвод — ровно один кадр с Shake.
            for (var i = 45; i < 75; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.ShakeByYaw(-30.0));
                shakes += frame.Shake ? 1 : 0;
                nods += frame.Nod ? 1 : 0;
            }

            Assert.Equal(1, shakes);
            Assert.Equal(0, nods);
        }

        /// <summary>
        /// Правило углов головы по записи владельца (T110m2, случай 6): кадры без углов 0,7
        /// секунды (дольше AngleGraceSec) — база и взвод сброшены, после возврата углов Shake
        /// нет.
        /// </summary>
        [Fact]
        public void AnglesAbsent_07s_ArmingDropped_NoShake()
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

            // +30 на 0,3 секунды: взвод покачивания.
            for (var i = 30; i < 39; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.ShakeByYaw(30.0));
                shakes += frame.Shake ? 1 : 0;
                nods += frame.Nod ? 1 : 0;
            }

            // Углы пропали на 0,7 секунды: дольше AngleGraceSec — сброс.
            for (var i = 39; i < 60; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.Nod(0.0));
                shakes += frame.Shake ? 1 : 0;
                nods += frame.Nod ? 1 : 0;
            }

            // Снова углы, в другую сторону: база ставится заново, Shake не срабатывает.
            for (var i = 60; i < 90; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.ShakeByYaw(-30.0));
                shakes += frame.Shake ? 1 : 0;
                nods += frame.Nod ? 1 : 0;
            }

            Assert.Equal(0, shakes);
            Assert.Equal(0, nods);
        }

        /// <summary>
        /// Правило углов головы по записи владельца (T110m2, случай 7): медленный поворот
        /// 3 градуса в секунду четыре секунды — база следует (размах за окно 1,5 градуса),
        /// отставание базы меньше порога покачивания: ни Nod, ни Shake.
        /// </summary>
        [Fact]
        public void SlowTurn_ThreeDegPerSec_FourSec_NoGestures()
        {
            var tracker = new GestureTracker();
            var nods = 0;
            var shakes = 0;

            // Секунда ровных углов: база (0, 0).
            for (var i = 0; i < 30; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.NodByPitch(0.0));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            // Медленный поворот 3 градуса в секунду четыре секунды.
            for (var i = 30; i < 150; i++)
            {
                var yaw = 3.0 * (i - 29) * Step;
                var frame = tracker.Update(i * Step, GestureDemo.ShakeByYaw(yaw));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            Assert.Equal(0, nods);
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

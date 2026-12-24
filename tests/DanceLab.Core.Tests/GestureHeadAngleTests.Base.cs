using System;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;
using static DanceLab.Core.Tests.GestureHeadAngleHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>База углов головы при повороте (T110m2, случаи 1-4 записи владельца): следует только в покое, гейт кива вне наведения.</summary>
    public class GestureHeadAngleBaseTests
    {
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
    }
}

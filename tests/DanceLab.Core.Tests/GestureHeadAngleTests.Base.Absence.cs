using System;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;
using static DanceLab.Core.Tests.GestureHeadAngleHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>Пропажа углов и медленный поворот (T110m2, случаи 5-7 записи владельца): AngleGraceSec и тихое окно.</summary>
    public class GestureHeadAngleBaseAbsenceTests
    {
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
    }
}

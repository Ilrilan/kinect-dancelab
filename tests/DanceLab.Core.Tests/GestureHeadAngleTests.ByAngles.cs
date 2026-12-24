using System;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;
using static DanceLab.Core.Tests.GestureHeadAngleHelpers;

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
    public class GestureHeadAngleByAnglesTests
    {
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
    }
}

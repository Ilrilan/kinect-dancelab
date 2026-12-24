using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Кивок и покачивание по сдвигу точки головы относительно середины плеч (T110m): пороги
    /// NodMinM и ShakeMinM 0,07 м, заморозка базы BaselineFreezeM 0,03 м. Тик 1/30 с, как в
    /// GestureTests.cs; кулдаун 0,8 с общий с путём по углам лица.
    /// </summary>
    public class HeadPointGesturesTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        private static HeadPointGestures Tracker() => new HeadPointGestures(
            GestureTracker.NodMinM, GestureTracker.ShakeMinM, GestureTracker.ShakeWindowSec,
            GestureTracker.BaselineSec, GestureTracker.BaselineFreezeM,
            new GestureCooldown(GestureTracker.CooldownSec));

        private static ReconstructedJoint Joint(string name, double x, double y, double z) =>
            new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1.0);

        private static readonly ReconstructedJoint ShoulderLeft = Joint("ShoulderLeft", -0.2, 1.2, 0.5);

        private static readonly ReconstructedJoint ShoulderRight = Joint("ShoulderRight", 0.2, 1.2, 0.5);

        private static (bool Nod, bool Shake) Feed(HeadPointGestures tracker, double tSec, double headX, double headY) =>
            tracker.Update(tSec, Step, Joint("Head", headX, headY, 0.5), ShoulderLeft, ShoulderRight);

        [Fact]
        public void HeadPoint_Nod_FiresOncePerDrop()
        {
            var tracker = Tracker();
            var first = Feed(tracker, 0.0, 0.0, 1.6);
            Assert.False(first.Nod);
            Assert.False(first.Shake);

            // Голова опустилась на 0,1 м от базы: кивок.
            var drop = Feed(tracker, Step, 0.0, 1.5);
            Assert.True(drop.Nod);
            Assert.False(drop.Shake);

            // Следующий кадр в том же положении: взвод потрачен, повторного кивка нет.
            var repeat = Feed(tracker, 2 * Step, 0.0, 1.5);
            Assert.False(repeat.Nod);
        }

        [Fact]
        public void HeadPoint_Nod_RearmsAfterReturn()
        {
            var tracker = Tracker();
            Feed(tracker, 0.0, 0.0, 1.6);
            Assert.True(Feed(tracker, Step, 0.0, 1.5).Nod);

            // Голова держится опущенной до кадра 25 (0,833 с), потом возвращается на два кадра.
            for (var i = 2; i <= 25; i++)
            {
                Assert.False(Feed(tracker, i * Step, 0.0, 1.5).Nod);
            }

            Feed(tracker, 26 * Step, 0.0, 1.6);
            Feed(tracker, 27 * Step, 0.0, 1.6);

            // Снова опустилась: кулдаун 0,8 с прошёл (0,933 − 0,033) — второй кивок.
            Assert.True(Feed(tracker, 28 * Step, 0.0, 1.5).Nod);
        }

        [Fact]
        public void HeadPoint_Shake_TwoSidesWithinWindow()
        {
            var tracker = Tracker();
            Feed(tracker, 0.0, 0.0, 1.6);
            Feed(tracker, Step, 0.1, 1.6);

            // Обе стороны (0,1 м вправо, затем 0,1 м влево в пределах окна 1,4 с): покачивание.
            var shake = Feed(tracker, 2 * Step, -0.1, 1.6);
            Assert.True(shake.Shake);
            Assert.False(shake.Nod);

            // Взвод потрачен: в том же положении повторного покачивания нет.
            Assert.False(Feed(tracker, 3 * Step, -0.1, 1.6).Shake);
        }

        [Fact]
        public void HeadPoint_BaselineFrozen_OffsetDoesNotDragBase()
        {
            var tracker = Tracker();
            Feed(tracker, 0.0, 0.0, 1.6);

            // Сдвиг 0,05 м больше заморозки 0,03: база не волочится за головой.
            for (var i = 1; i <= 30; i++)
            {
                var frame = Feed(tracker, i * Step, 0.05, 1.6);
                Assert.False(frame.Nod);
                Assert.False(frame.Shake);
            }

            // База осталась на нуле: уход на 0,07 м засчитан стороной покачивания,
            // обратный уход даёт покачивание (при волочащейся базе пороги бы не набрались).
            Feed(tracker, 31 * Step, 0.07, 1.6);
            Assert.True(Feed(tracker, 32 * Step, -0.07, 1.6).Shake);
        }
    }
}

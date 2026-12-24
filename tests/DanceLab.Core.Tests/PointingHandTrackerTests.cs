using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Выбор указывающей руки (T74): условие «рука направлена к экрану», выдержка включения
    /// HoldOnSec 0,25 с, память опущенной руки HoldOffSec 0,4 с. Тик 1/30 с, как в
    /// GestureTests.cs: рука направлена с первого кадра, Hand становится Right на кадре 8
    /// (8/30 ≥ 0,25), память держит до кадра 20 включительно (20/30 − 8/30 = 0,4).
    /// </summary>
    public class PointingHandTrackerTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        private static PointingHandTracker Tracker() => new PointingHandTracker(
            GestureTracker.PointElevMinRad, GestureTracker.PointElevMaxRad, GestureTracker.ReachMinM,
            GestureTracker.ForwardMinM, GestureTracker.HoldOnSec, GestureTracker.HoldOffSec);

        private static ReconstructedJoint Joint(string name, double x, double y, double z) =>
            new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1.0);

        /// <summary>Правая рука направлена к экрану: угол над горизонтом 0,38 рад, длина 0,54 м, кисть ближе к сенсору.</summary>
        private static (ReconstructedJoint, ReconstructedJoint) DirectedRight() =>
            (Joint("ShoulderRight", 0.05, 1.2, 0.5), Joint("WristRight", 0.05, 1.4, 0.0));

        /// <summary>Правая рука опущена вниз.</summary>
        private static (ReconstructedJoint, ReconstructedJoint) LoweredRight() =>
            (Joint("ShoulderRight", 0.05, 1.2, 0.5), Joint("WristRight", 0.05, 0.9, 0.5));

        private static (ReconstructedJoint, ReconstructedJoint) LoweredLeft() =>
            (Joint("ShoulderLeft", -0.05, 1.2, 0.5), Joint("WristLeft", -0.05, 0.9, 0.5));

        private static (ReconstructedJoint, ReconstructedJoint) DirectedLeft() =>
            (Joint("ShoulderLeft", -0.05, 1.2, 0.5), Joint("WristLeft", -0.05, 1.4, 0.0));

        [Fact]
        public void PointingHand_DirectedArm_WaitsHoldOnThenHand()
        {
            var tracker = Tracker();

            // Кадры 0-7: 7/30 = 0,233 меньше HoldOnSec 0,25 — курсора нет.
            for (var i = 0; i <= 7; i++)
            {
                var (hand, _, armDirected) = tracker.Update(i * Step, LoweredLeft().Item1, LoweredLeft().Item2, DirectedRight().Item1, DirectedRight().Item2);
                Assert.Equal(PointingHand.None, hand);
                Assert.True(armDirected);
            }

            // Кадр 8: 8/30 = 0,267 ≥ 0,25 — рука выбрана.
            var (hand8, _, armDirected8) = tracker.Update(8 * Step, LoweredLeft().Item1, LoweredLeft().Item2, DirectedRight().Item1, DirectedRight().Item2);
            Assert.Equal(PointingHand.Right, hand8);
            Assert.True(armDirected8);
        }

        [Fact]
        public void PointingHand_LoweredArm_NeverPoints()
        {
            var tracker = Tracker();
            for (var i = 0; i <= 8; i++)
            {
                var (hand, _, armDirected) = tracker.Update(i * Step, LoweredLeft().Item1, LoweredLeft().Item2, LoweredRight().Item1, LoweredRight().Item2);
                Assert.Equal(PointingHand.None, hand);
                Assert.False(armDirected);
            }
        }

        [Fact]
        public void PointingHand_BothDirected_NoHand()
        {
            var tracker = Tracker();
            for (var i = 0; i <= 8; i++)
            {
                var (hand, handPrev, _) = tracker.Update(i * Step, DirectedLeft().Item1, DirectedLeft().Item2, DirectedRight().Item1, DirectedRight().Item2);
                Assert.Equal(PointingHand.None, hand);
                Assert.Equal(PointingHand.None, handPrev);
            }
        }

        [Fact]
        public void PointingHand_LoweredArm_HoldsHandThroughHoldOff()
        {
            var tracker = Tracker();
            for (var i = 0; i <= 8; i++)
            {
                tracker.Update(i * Step, LoweredLeft().Item1, LoweredLeft().Item2, DirectedRight().Item1, DirectedRight().Item2);
            }

            // Кадры 9-20: память HoldOffSec (0,4 с с кадра 8) держит руку.
            for (var i = 9; i <= 20; i++)
            {
                var (hand, _, armDirected) = tracker.Update(i * Step, LoweredLeft().Item1, LoweredLeft().Item2, LoweredRight().Item1, LoweredRight().Item2);
                Assert.Equal(PointingHand.Right, hand);
                Assert.False(armDirected);
            }

            // Кадр 21: 13/30 = 0,433 больше HoldOffSec — рука потеряна.
            var (hand21, _, _) = tracker.Update(21 * Step, LoweredLeft().Item1, LoweredLeft().Item2, LoweredRight().Item1, LoweredRight().Item2);
            Assert.Equal(PointingHand.None, hand21);
        }

        [Fact]
        public void PointingHand_Reset_ClearsMemory()
        {
            var tracker = Tracker();
            for (var i = 0; i <= 8; i++)
            {
                tracker.Update(i * Step, LoweredLeft().Item1, LoweredLeft().Item2, DirectedRight().Item1, DirectedRight().Item2);
            }

            tracker.Update(9 * Step, LoweredLeft().Item1, LoweredLeft().Item2, LoweredRight().Item1, LoweredRight().Item2);
            tracker.Reset();

            var (hand, _, _) = tracker.Update(10 * Step, LoweredLeft().Item1, LoweredLeft().Item2, LoweredRight().Item1, LoweredRight().Item2);
            Assert.Equal(PointingHand.None, hand);
        }
    }
}

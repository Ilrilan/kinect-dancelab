using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Подтверждение второй рукой в сторону (S152, T110ah1): указывающая рука правая, вторая
    /// левая отведена вбок (угол 90 градусов от вертикали, длина 0,55 м). Окно распознавания
    /// SideArmSettleSec 0,3 с — подтверждение на 9-м кадре после начала окна (9/30 = 0,3);
    /// опущенная рука (угол 16 градусов, меньше SideArmRestDeg 35) возвращает взвод.
    /// </summary>
    public class SideArmTrackerTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        private static SideArmTracker Tracker() => new SideArmTracker(
            GestureTracker.SideArmMinDeg, GestureTracker.SideArmMaxDeg, GestureTracker.SideArmReachMinM,
            GestureTracker.SideArmOutMin, GestureTracker.SideArmRestDeg, GestureTracker.SideArmSettleSec);

        private static ReconstructedJoint Joint(string name, double x, double y, double z) =>
            new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1.0);

        private static readonly ReconstructedJoint ShoulderLeft = Joint("ShoulderLeft", -0.2, 1.2, 0.5);

        private static readonly ReconstructedJoint ShoulderRight = Joint("ShoulderRight", 0.2, 1.2, 0.5);

        /// <summary>Левая рука отведена вбок: угол 90 градусов, длина 0,55 м.</summary>
        private static readonly ReconstructedJoint WristLeftSide = Joint("WristLeft", -0.75, 1.2, 0.5);

        /// <summary>Правая рука отведена вбок (для смены указывающей руки).</summary>
        private static readonly ReconstructedJoint WristRightSide = Joint("WristRight", 0.75, 1.2, 0.5);

        /// <summary>Левая рука опущена: угол 16 градусов, меньше SideArmRestDeg.</summary>
        private static readonly ReconstructedJoint WristLeftDown = Joint("WristLeft", -0.3, 0.85, 0.5);

        private static readonly ReconstructedJoint WristRightDown = Joint("WristRight", 0.3, 0.85, 0.5);

        private static bool Feed(SideArmTracker tracker, double tSec, PointingHand hand, PointingHand handPrev, ReconstructedJoint wristLeft, ReconstructedJoint wristRight) =>
            tracker.Update(tSec, hand, handPrev, ShoulderLeft, wristLeft, ShoulderRight, wristRight);

        /// <summary>Девять кадров с отведённой левой рукой при указывающей правой: подтверждение на 9-м.</summary>
        private static void DriveToConfirm(SideArmTracker tracker)
        {
            for (var i = 0; i <= 9; i++)
            {
                Feed(tracker, i * Step, PointingHand.Right, i == 0 ? PointingHand.None : PointingHand.Right, WristLeftSide, WristRightDown);
            }
        }

        [Fact]
        public void SideArm_ConfirmsAfterSettleWindow()
        {
            var tracker = Tracker();
            var out8 = false;
            for (var i = 0; i <= 8; i++)
            {
                out8 = Feed(tracker, i * Step, PointingHand.Right, i == 0 ? PointingHand.None : PointingHand.Right, WristLeftSide, WristRightDown);
            }

            // 8/30 = 0,267 меньше окна 0,3 — подтверждения ещё нет.
            Assert.True(out8);
            Assert.Equal(0, tracker.ConfirmCount);

            Feed(tracker, 9 * Step, PointingHand.Right, PointingHand.Right, WristLeftSide, WristRightDown);
            Assert.Equal(1, tracker.ConfirmCount);
        }

        [Fact]
        public void SideArm_HandNone_OutFalse_CountFrozen()
        {
            var tracker = Tracker();
            DriveToConfirm(tracker);

            // Hand None: SideArmOut ложь, окно сброшено, счётчик не меняется.
            var outNone = Feed(tracker, 10 * Step, PointingHand.None, PointingHand.Right, WristLeftSide, WristRightDown);
            Assert.False(outNone);
            Assert.Equal(1, tracker.ConfirmCount);
        }

        [Fact]
        public void SideArm_LowerThenRaise_SecondConfirmation()
        {
            var tracker = Tracker();
            DriveToConfirm(tracker);

            // Шесть кадров рука опущена: угол 16 градусов меньше SideArmRestDeg — взвод вернулся.
            for (var i = 10; i <= 15; i++)
            {
                Assert.False(Feed(tracker, i * Step, PointingHand.Right, PointingHand.Right, WristLeftDown, WristRightDown));
            }

            Assert.Equal(1, tracker.ConfirmCount);

            // Снова в стороне: окно с кадра 16 — второе подтверждение на кадре 25 (25/30 = 0,833 = 16/30 + 0,3).
            for (var i = 16; i <= 24; i++)
            {
                Feed(tracker, i * Step, PointingHand.Right, PointingHand.Right, WristLeftSide, WristRightDown);
            }

            Assert.Equal(1, tracker.ConfirmCount);
            Feed(tracker, 25 * Step, PointingHand.Right, PointingHand.Right, WristLeftSide, WristRightDown);
            Assert.Equal(2, tracker.ConfirmCount);
        }

        [Fact]
        public void SideArm_HandSwitch_RestartsWindow()
        {
            var tracker = Tracker();

            // Пять кадров: указывает правая, левая в стороне (окно с кадра 0).
            for (var i = 0; i <= 4; i++)
            {
                Feed(tracker, i * Step, PointingHand.Right, i == 0 ? PointingHand.None : PointingHand.Right, WristLeftSide, WristRightDown);
            }

            // Смена указывающей руки на левую: вторая теперь правая, окно начинается с кадра 5.
            // Подтверждение на кадре 14 (14/30 − 5/30 = 0,3), на кадре 13 ещё нет.
            Feed(tracker, 5 * Step, PointingHand.Left, PointingHand.Right, WristLeftDown, WristRightSide);
            for (var i = 6; i <= 13; i++)
            {
                Feed(tracker, i * Step, PointingHand.Left, PointingHand.Left, WristLeftDown, WristRightSide);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Feed(tracker, 14 * Step, PointingHand.Left, PointingHand.Left, WristLeftDown, WristRightSide);
            Assert.Equal(1, tracker.ConfirmCount);
        }
    }
}

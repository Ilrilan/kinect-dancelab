using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;
using static DanceLab.Core.Tests.GestureSideArmHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Подтверждение второй рукой в сторону (specs/player/trial-gesture-menu-change.md, S152,
    /// T110ah1): указывающая рука — правая в центр окна (GestureDemo.PointAt), вторая —
    /// GestureDemo.WithSideArm или собранная вручную замена суставов левой руки. Тик 1/30 с,
    /// как в GestureTests.cs; счётчик читается из Pointing кадра Update.
    /// Номера кадров выведены из правила: HoldOnSec 0,25 с — Hand становится Right на кадре 8
    /// (8/30 ≥ 0,25, рука направлена с первого кадра); окно SideArmSettleSec 0,3 с —
    /// подтверждение на 9-м кадре после первого кадра с SideArmOut (9/30 = 0,3, на 8-м ещё
    /// нет: 8/30 &lt; 0,3).
    /// </summary>
    public partial class GestureSideArmTests
    {

        [Fact]
        public void SideArm_FirstFrameOut_ConfirmsThroughWindow()
        {
            var tracker = new GestureTracker();
            var pose = SideArmPose(90.0);
            GestureFrame frame = default!;

            // До HoldOnSec курсора нет: Hand None — SideArmOut ложь.
            for (var i = 0; i < PointingFrame; i++)
            {
                frame = tracker.Update(i * Step, pose);
                Assert.Equal(PointingHand.None, frame.Pointing.Hand);
                Assert.False(frame.Pointing.SideArmOut);
            }

            // Первый кадр наведения: рука уже в стороне — SideArmOut истинно сразу,
            // подтверждение засчитывается через окно.
            frame = tracker.Update(PointingFrame * Step, pose);
            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            Assert.True(frame.Pointing.SideArmOut);

            // 8 кадров после первого: 8/30 < 0,3 — счётчик ещё 0.
            for (var i = PointingFrame + 1; i <= PointingFrame + SettleFrames - 1; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            Assert.Equal(0, frame.Pointing.SideArmConfirmCount);

            // 9 кадров после первого: 9/30 = 0,3 — подтверждение.
            frame = tracker.Update((PointingFrame + SettleFrames) * Step, pose);
            Assert.Equal(1, frame.Pointing.SideArmConfirmCount);
            Assert.True(frame.Pointing.SideArmOut);
        }

        [Fact]
        public void SideArm_HoldsThreeSeconds_SingleConfirmation()
        {
            var tracker = new GestureTracker();
            var pose = SideArmPose(90.0);
            DriveToConfirm(tracker, pose);

            // Рука держится в стороне ещё 3 секунды: повторных подтверждений нет.
            for (var i = PointingFrame + SettleFrames + 1; i <= PointingFrame + SettleFrames + 90; i++)
            {
                var frame = tracker.Update(i * Step, pose);
                Assert.True(frame.Pointing.SideArmOut);
                Assert.Equal(1, frame.Pointing.SideArmConfirmCount);
            }
        }

        [Fact]
        public void SideArm_LowerSixFrames_RaiseAgain_SecondConfirmation()
        {
            var tracker = new GestureTracker();
            var pointing = SideArmPose(90.0);
            DriveToConfirm(tracker, pointing);

            // Рука вниз (deg 10, меньше SideArmRestDeg): SideArmOut ложь, счётчик не меняется.
            var lowered = SideArmPose(10.0);
            for (var i = PointingFrame + SettleFrames + 1; i <= PointingFrame + SettleFrames + 6; i++)
            {
                var frame = tracker.Update(i * Step, lowered);
                Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
                Assert.False(frame.Pointing.SideArmOut);
                Assert.Equal(1, frame.Pointing.SideArmConfirmCount);
            }

            // Снова 90: окно заново — счётчик 2 на 9-м кадре после подъёма.
            var first = PointingFrame + SettleFrames + 7;
            for (var i = first; i <= first + SettleFrames - 2; i++)
            {
                tracker.Update(i * Step, pointing);
            }

            Assert.Equal(1, tracker.Update((first + SettleFrames - 1) * Step, pointing).Pointing.SideArmConfirmCount);
            Assert.Equal(2, tracker.Update((first + SettleFrames) * Step, pointing).Pointing.SideArmConfirmCount);
        }

        [Fact]
        public void SideArm_Reset_ClearsCounter()
        {
            var tracker = new GestureTracker();
            var pose = SideArmPose(90.0);
            DriveToConfirm(tracker, pose);

            tracker.Reset();

            // Первый кадр после Reset: счётчик обнулён (иначе был бы 1), рука не в стороне.
            var frame = tracker.Update(0.0, GestureDemo.Stance());
            Assert.Equal(PointingHand.None, frame.Pointing.Hand);
            Assert.False(frame.Pointing.SideArmOut);
            Assert.Equal(0, frame.Pointing.SideArmConfirmCount);

            // Наведение начинается заново: подтверждение снова через HoldOnSec и окно.
            DriveToConfirm(tracker, pose);
        }

        /// <summary>Наводление и подтверждение через окно: кадры 0..PointingFrame+SettleFrames включительно.</summary>
        private static void DriveToConfirm(GestureTracker tracker, ReconstructedPose pose)
        {
            GestureFrame frame = default!;
            for (var i = 0; i <= PointingFrame + SettleFrames; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            Assert.Equal(1, frame.Pointing.SideArmConfirmCount);
        }
    }
}
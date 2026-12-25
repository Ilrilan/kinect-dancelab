using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;
using static DanceLab.Core.Tests.GestureSideArmHelpers;

namespace DanceLab.Core.Tests
{
    public partial class GestureSideArmTests
    {

        [Fact]
        public void SideArm_BentWristQuarterMeter_NotOut()
        {
            var tracker = new GestureTracker();
            var pose = BentLeftArm(SideArmPose(0.0), 60.0, 0.25);
            GestureFrame frame = default!;
            for (var i = 0; i <= PointingFrame + SettleFrames + 2; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            // Запястье в 0,25 метра от плеча под углом 60: длина меньше SideArmReachMinM.
            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            Assert.False(frame.Pointing.SideArmOut);
            Assert.Equal(0, frame.Pointing.SideArmConfirmCount);
        }

        [Fact]
        public void SideArm_BelowMinDeg_NotOut()
        {
            var tracker = new GestureTracker();
            var pose = SideArmPose(30.0);
            GestureFrame frame = default!;
            for (var i = 0; i <= PointingFrame + SettleFrames + 2; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            // Угол 30 ниже SideArmMinDeg (45).
            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            Assert.False(frame.Pointing.SideArmOut);
            Assert.Equal(0, frame.Pointing.SideArmConfirmCount);
        }

        [Fact]
        public void SideArm_AboveMaxDeg_NotOut()
        {
            var tracker = new GestureTracker();
            var pose = SideArmPose(125.0);
            GestureFrame frame = default!;
            for (var i = 0; i <= PointingFrame + SettleFrames + 2; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            // Угол 125 выше SideArmMaxDeg (115); указывающая остаётся правая (кисть левой
            // не ближе к сенсору: z не изменился).
            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            Assert.False(frame.Pointing.SideArmOut);
            Assert.Equal(0, frame.Pointing.SideArmConfirmCount);
        }

        /// <summary>
        /// Левая рука согнута: локоть на 0,30 м от плеча под углом 30, запястье на wristM
        /// от плеча под углом deg (обе — от вертикали вниз, вбок); кисть вдоль локоть → запястье.
        /// </summary>
        private static ReconstructedPose BentLeftArm(ReconstructedPose pose, double deg, double wristM)
        {
            var s = Point(pose.Find("ShoulderLeft")!);
            var elbow = s + (Dir(30.0) * 0.30);
            var wrist = s + (Dir(deg) * wristM);
            return WithLeftArmJoints(pose, elbow, wrist);
        }

        /// <summary>Единичное направление под углом deg от вертикали вниз, вбок в сторону левого плеча (положительный X).</summary>
        private static Vec3 Dir(double deg)
        {
            var rad = deg * Math.PI / 180.0;
            return new Vec3(Math.Sin(rad), -Math.Cos(rad), 0.0);
        }
    }
}
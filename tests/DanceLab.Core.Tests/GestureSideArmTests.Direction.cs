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
        public void SideArm_InFrontOfChest_NotOut()
        {
            var tracker = new GestureTracker();
            var pose = LeftWristAt(SideArmPose(0.0), 0.10, 0.0, -0.50);
            GestureFrame frame = default!;
            for (var i = 0; i <= PointingFrame + SettleFrames + 2; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            // Запястье на 0,10 м наружу и на 0,50 м к экрану от плеча. Проверяет правило
            // Hand None: смещение к экрану 0,50 м больше ForwardMinM (0,10), поэтому левая
            // рука тоже «направлена к экрану» — обе направлены, указывающей нет.
            // Долю бокового направления отдельно проверяет SideArm_BackAndSlightlyOut_NotOut.
            Assert.Equal(PointingHand.None, frame.Pointing.Hand);
            Assert.False(frame.Pointing.SideArmOut);
            Assert.Equal(0, frame.Pointing.SideArmConfirmCount);
        }

        [Fact]
        public void SideArm_BackAndSlightlyOut_NotOut()
        {
            var tracker = new GestureTracker();
            var pose = LeftWristAt(SideArmPose(0.0), 0.15, -0.10, 0.42);
            GestureFrame frame = default!;
            for (var i = 0; i < 20; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            // Запястье на 0,15 м наружу, на 0,10 вниз и на 0,42 назад от плеча: рука отведена
            // назад и лишь чуть вбок. Длина 0,46 (>= SideArmReachMinM 0,45) и угол 77 градусов
            // (в пределах SideArmMinDeg..SideArmMaxDeg) пороги проходят, не хватает только
            // доли бокового направления: 0,15 меньше половины горизонтальной длины 0,45
            // (0,15 < 0,5 * 0,446). Назад — от экрана: запястье дальше сенсора, левая рука не
            // «направлена к экрану», указывающая остаётся правая.
            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            Assert.False(frame.Pointing.SideArmOut);
            Assert.Equal(0, frame.Pointing.SideArmConfirmCount);
        }

        [Fact]
        public void SideArm_BothArmsDirected_HandNone_NotOut()
        {
            var tracker = new GestureTracker();
            var pose = BothArmsDirected();
            GestureFrame frame = default!;
            for (var i = 0; i <= PointingFrame + 2; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            Assert.Equal(PointingHand.None, frame.Pointing.Hand);
            Assert.False(frame.Pointing.SideArmOut);
            Assert.Equal(0, frame.Pointing.SideArmConfirmCount);
        }

        /// <summary>Запястье, смещённое от плеча на (dX наружу, dY вверх, dZ к экрану); локоть на 0,30 м по тому же направлению.</summary>
        private static ReconstructedPose LeftWristAt(ReconstructedPose pose, double dX, double dY, double dZ)
        {
            var s = Point(pose.Find("ShoulderLeft")!);
            var offset = new Vec3(dX, dY, dZ);
            var elbow = s + (offset.Normalized() * 0.30);
            var wrist = s + offset;
            return WithLeftArmJoints(pose, elbow, wrist);
        }

        /// <summary>Правая рука PointAt, зеркально перенесённая на левую сторону: обе руки к экрану.</summary>
        private static ReconstructedPose BothArmsDirected()
        {
            var source = GestureDemo.PointAt(AimX, AimY, WindowW, WindowH);
            var joints = new List<ReconstructedJoint>(source.Joints.Count);
            foreach (var joint in source.Joints)
            {
                if (joint.Name.EndsWith("Right"))
                {
                    joints.Add(new ReconstructedJoint(
                        joint.Name.Substring(0, joint.Name.Length - "Right".Length) + "Left",
                        -joint.X, joint.Y, joint.Z, joint.Origin, joint.Confidence));
                    joints.Add(joint);
                    continue;
                }

                if (IsLeftArmJoint(joint.Name))
                {
                    continue;
                }

                joints.Add(joint);
            }

            return new ReconstructedPose(source.DeviceTimeUs, joints);
        }

        private static bool IsLeftArmJoint(string name)
        {
            return name == "ShoulderLeft" || name == "ElbowLeft" || name == "WristLeft"
                || name == "HandLeft" || name == "HandTipLeft" || name == "ThumbLeft";
        }
    }
}
using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;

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
    public class GestureSideArmTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        private const double WindowW = 1320.0;

        private const double WindowH = 780.0;

        /// <summary>Центр окна: указывающая правая рука.</summary>
        private const double AimX = 660.0;

        private const double AimY = 390.0;

        /// <summary>Первый кадр с курсором (HoldOnSec = 0,25: 8/30 ≥ 0,25, рука направлена с первого кадра).</summary>
        private const int PointingFrame = 8;

        /// <summary>Столько кадров после первого кадра с SideArmOut нужно окну 0,3 с (9/30).</summary>
        private const int SettleFrames = 9;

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

        /// <summary>Правая рука в центр окна, левая выпрямлена под углом deg от вертикали вниз.</summary>
        private static ReconstructedPose SideArmPose(double deg)
        {
            return GestureDemo.WithSideArm(GestureDemo.PointAt(AimX, AimY, WindowW, WindowH), deg);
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

        /// <summary>Запястье, смещённое от плеча на (dX наружу, dY вверх, dZ к экрану); локоть на 0,30 м по тому же направлению.</summary>
        private static ReconstructedPose LeftWristAt(ReconstructedPose pose, double dX, double dY, double dZ)
        {
            var s = Point(pose.Find("ShoulderLeft")!);
            var offset = new Vec3(dX, dY, dZ);
            var elbow = s + (offset.Normalized() * 0.30);
            var wrist = s + offset;
            return WithLeftArmJoints(pose, elbow, wrist);
        }

        /// <summary>Замена суставов левой руки (плечо на месте), кисть вдоль локоть → запястье, как в стойке.</summary>
        private static ReconstructedPose WithLeftArmJoints(ReconstructedPose pose, Vec3 elbow, Vec3 wrist)
        {
            var dir = (wrist - elbow).Normalized();
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                switch (joint.Name)
                {
                    case "ElbowLeft":
                        joints.Add(J("ElbowLeft", elbow));
                        break;
                    case "WristLeft":
                        joints.Add(J("WristLeft", wrist));
                        break;
                    case "HandLeft":
                        joints.Add(J("HandLeft", wrist + (dir * 0.08)));
                        break;
                    case "HandTipLeft":
                        joints.Add(J("HandTipLeft", wrist + (dir * 0.14)));
                        break;
                    case "ThumbLeft":
                        joints.Add(J("ThumbLeft", wrist + (dir * 0.05)));
                        break;
                    default:
                        joints.Add(joint);
                        break;
                }
            }

            return new ReconstructedPose(pose.DeviceTimeUs, joints);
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

        /// <summary>Единичное направление под углом deg от вертикали вниз, вбок в сторону левого плеча (положительный X).</summary>
        private static Vec3 Dir(double deg)
        {
            var rad = deg * Math.PI / 180.0;
            return new Vec3(Math.Sin(rad), -Math.Cos(rad), 0.0);
        }

        private static Vec3 Point(ReconstructedJoint joint)
        {
            return new Vec3(joint.X, joint.Y, joint.Z);
        }

        private static ReconstructedJoint J(string name, Vec3 p)
        {
            return new ReconstructedJoint(name, p.X, p.Y, p.Z, JointOrigin.Measured, 1.0);
        }
    }
}

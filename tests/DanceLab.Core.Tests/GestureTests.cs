using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро жестов (specs/player/trial-gesture-menu.md, T74): наведение, кивок, покачивание, математика экрана, наставник.</summary>
    public class GestureTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        [Fact]
        public void PointAt_HoldOnShowsCursor_HoldOffKeepsThenDrops()
        {
            var tracker = new GestureTracker();
            GestureFrame frame = default!;

            // До HoldOnSec курсора нет.
            for (var i = 0; i < 6; i++)
            {
                frame = tracker.Update(i * Step, GestureDemo.PointAt(0.35, 0.10));
            }

            Assert.Equal(PointingHand.None, frame.Pointing.Hand);

            // После HoldOnSec: правая рука и углы наведения равны аргументам PointAt.
            for (var i = 6; i < 9; i++)
            {
                frame = tracker.Update(i * Step, GestureDemo.PointAt(0.35, 0.10));
            }

            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            Assert.True(Math.Abs(frame.Pointing.YawRad - 0.35) <= 0.02, "yaw " + frame.Pointing.YawRad);
            Assert.True(Math.Abs(frame.Pointing.PitchRad - 0.10) <= 0.02, "pitch " + frame.Pointing.PitchRad);
            Assert.True(frame.Pointing.PersonVisible);

            // Рука опущена: курсор держится HoldOffSec с последними значениями.
            for (var i = 9; i < 18; i++)
            {
                frame = tracker.Update(i * Step, GestureDemo.Stance());
            }

            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            Assert.True(Math.Abs(frame.Pointing.YawRad - 0.35) <= 0.02, "yaw при удержании " + frame.Pointing.YawRad);
            Assert.True(Math.Abs(frame.Pointing.PitchRad - 0.10) <= 0.02, "pitch при удержании " + frame.Pointing.PitchRad);

            // После HoldOffSec курсор пропал.
            for (var i = 18; i < 33; i++)
            {
                frame = tracker.Update(i * Step, GestureDemo.Stance());
            }

            Assert.Equal(PointingHand.None, frame.Pointing.Hand);
        }

        [Fact]
        public void PointAt_NegativeAngles_GivesNegativeYawAndPitch()
        {
            var tracker = new GestureTracker();
            GestureFrame frame = default!;
            for (var i = 0; i < 9; i++)
            {
                frame = tracker.Update(i * Step, GestureDemo.PointAt(-0.30, -0.15));
            }

            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            Assert.True(frame.Pointing.YawRad < -0.28, "yaw " + frame.Pointing.YawRad);
            Assert.True(frame.Pointing.PitchRad < -0.13, "pitch " + frame.Pointing.PitchRad);
        }

        [Fact]
        public void PointAt_BothArmsDirected_NoPointer()
        {
            var tracker = new GestureTracker();
            var pose = BothArmsPointing();
            GestureFrame frame = default!;
            for (var i = 0; i < 10; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            Assert.Equal(PointingHand.None, frame.Pointing.Hand);
            Assert.True(frame.Pointing.PersonVisible);
        }

        [Fact]
        public void ToScreen_MapsCenterAndEdges()
        {
            var center = GestureMath.ToScreen(0.0, 0.0, 1265.0, 714.0);
            AssertClose(632.5, center.X);
            AssertClose(357.0, center.Y);

            var right = GestureMath.ToScreen(GestureTracker.YawHalfRad, 0.0, 1265.0, 714.0);
            AssertClose(1265.0, right.X);
            AssertClose(357.0, right.Y);

            var bottom = GestureMath.ToScreen(0.0, -GestureTracker.PitchDownRad, 1265.0, 714.0);
            AssertClose(632.5, bottom.X);
            AssertClose(714.0, bottom.Y);

            var clamped = GestureMath.ToScreen(2.0, 2.0, 1265.0, 714.0);
            AssertClose(1265.0, clamped.X);
            AssertClose(0.0, clamped.Y);
        }

        [Fact]
        public void FromScreen_ToScreen_RoundTrip()
        {
            var angles = GestureMath.FromScreen(900.0, 200.0, 1265.0, 714.0);
            var back = GestureMath.ToScreen(angles.YawRad, angles.PitchRad, 1265.0, 714.0);
            AssertClose(900.0, back.X);
            AssertClose(200.0, back.Y);
        }

        [Fact]
        public void Nod_FiresOncePerDrop_AgainAfterRecovery()
        {
            var tracker = new GestureTracker();
            var nods = 0;
            var shakes = 0;

            for (var i = 0; i < 30; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.Stance());
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            // Голова опущена на все 60 кадров (2 с): ровно один кивок на первом кадре.
            for (var i = 30; i < 90; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.Nod(-0.10));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            Assert.Equal(1, nods);
            Assert.Equal(0, shakes);

            // Подъём и второй кивок после CooldownSec: снова ровно один кадр с Nod.
            for (var i = 90; i < 120; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.Stance());
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            for (var i = 120; i < 180; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.Nod(-0.10));
                nods += frame.Nod ? 1 : 0;
                shakes += frame.Shake ? 1 : 0;
            }

            Assert.Equal(2, nods);
            Assert.Equal(0, shakes);

            // Стоит неподвижно 5 с: ни одного жеста.
            var stillNods = 0;
            var stillShakes = 0;
            for (var i = 180; i < 330; i++)
            {
                var frame = tracker.Update(i * Step, GestureDemo.Stance());
                stillNods += frame.Nod ? 1 : 0;
                stillShakes += frame.Shake ? 1 : 0;
            }

            Assert.Equal(0, stillNods);
            Assert.Equal(0, stillShakes);
        }

        [Fact]
        public void Shake_TwoSidesWithinWindow_FiresOnce()
        {
            var tracker = new GestureTracker();
            var shakes = 0;
            for (var i = 0; i < 30; i++)
            {
                shakes += tracker.Update(i * Step, GestureDemo.Stance()).Shake ? 1 : 0;
            }

            for (var i = 30; i < 39; i++)
            {
                shakes += tracker.Update(i * Step, GestureDemo.Shake(0.10)).Shake ? 1 : 0;
            }

            for (var i = 39; i < 48; i++)
            {
                shakes += tracker.Update(i * Step, GestureDemo.Shake(-0.10)).Shake ? 1 : 0;
            }

            Assert.Equal(1, shakes);
        }

        [Fact]
        public void Shake_SingleSide_NeverFires()
        {
            var tracker = new GestureTracker();
            var shakes = 0;
            for (var i = 0; i < 60; i++)
            {
                shakes += tracker.Update(i * Step, GestureDemo.Shake(0.10)).Shake ? 1 : 0;
            }

            Assert.Equal(0, shakes);
        }

        /// <summary>Без человека пять секунд: курсора и жестов нет; после возвращения наведение держится HoldOnSec заново (сброс по GraceSec).</summary>
        [Fact]
        public void NoPose_GivesEmptyFramesAndResets()
        {
            var tracker = new GestureTracker();
            var pose = GestureDemo.PointAt(0.0, 0.0);
            GestureFrame frame = default!;
            for (var i = 0; i < 10; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            Assert.Equal(PointingHand.Right, frame.Pointing.Hand); // человек указывает на экран

            var gestures = 0;
            for (var i = 10; i < 160; i++)
            {
                frame = tracker.Update(i * Step, null); // пять секунд без человека
                gestures += frame.Nod ? 1 : 0;
                gestures += frame.Shake ? 1 : 0;
                Assert.Equal(PointingHand.None, frame.Pointing.Hand);
            }

            Assert.False(frame.Pointing.PersonVisible);
            Assert.Equal(0, gestures);

            // человек вернулся: состояние сброшено, наведение держится HoldOnSec заново, а не сразу
            for (var i = 160; i < 166; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            Assert.Equal(PointingHand.None, frame.Pointing.Hand); // 0.17 секунды после возвращения: меньше HoldOnSec

            for (var i = 166; i < 169; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            Assert.Equal(PointingHand.Right, frame.Pointing.Hand); // 0.27 секунды после возвращения
        }

        [Fact]
        public void MissingElbow_FrameWithoutHuman()
        {
            var tracker = new GestureTracker();
            var joints = new List<ReconstructedJoint>();
            foreach (var joint in GestureDemo.Stance().Joints)
            {
                if (joint.Name != "ElbowLeft")
                {
                    joints.Add(joint);
                }
            }

            var frame = tracker.Update(0.0, new ReconstructedPose(0, joints));
            Assert.Equal(PointingHand.None, frame.Pointing.Hand);
            Assert.False(frame.Pointing.PersonVisible);
            Assert.False(frame.Nod);
            Assert.False(frame.Shake);
        }

        [Fact]
        public void Leader_PoseAt_BonesUnitValidAndHeadingThreeQuarter()
        {
            foreach (TutorialStep step in Enum.GetValues(typeof(TutorialStep)))
            {
                var frame = GestureLeader.PoseAt(step, 1.0);
                // три четверти: π + π/4 = 3.92699 (буквально)
                Assert.True(Math.Abs(frame.HeadingRad - 3.92699) <= 0.00001, "heading " + frame.HeadingRad);
                Assert.Equal(CanonicalFrame.BoneCount * 3, frame.Bones.Length);
                for (var i = 0; i < CanonicalFrame.BoneCount; i++)
                {
                    var x = frame.Bones[(i * 3) + 0];
                    var y = frame.Bones[(i * 3) + 1];
                    var z = frame.Bones[(i * 3) + 2];
                    var norm = Math.Sqrt((x * x) + (y * y) + (z * z));
                    Assert.True(Math.Abs(norm - 1.0) <= 1e-9, $"{step} кость {CanonicalFrame.BoneNames[i]}: длина {norm}");
                    Assert.True(frame.BoneValid[i], $"{step} кость {CanonicalFrame.BoneNames[i]}: невалидна");
                }
            }
        }

        [Fact]
        public void Leader_Point_RightArmTowardViewer()
        {
            // наставник повёрнут в три четверти, но правая рука в мире всё равно смотрит на зрителя:
            // ось зрителя равна направлению π, то есть (0, 0, −1); кость переводится в мир системой торса
            foreach (var step in new[] { TutorialStep.Point, TutorialStep.Dwell })
            {
                var frame = GestureLeader.PoseAt(step, 1.0);
                var torso = frame.TorsoFrame();
                foreach (var bone in new[] { "uArmR", "lArmR" })
                {
                    var local = frame.Bone(bone)!.Value;
                    var world = (torso.Left * local.X) + (torso.Up * local.Y) + (torso.Forward * local.Z);
                    Assert.True(-world.Z >= 0.9, step + " " + bone + " к зрителю " + (-world.Z));
                }
            }
        }

        [Fact]
        public void Leader_BodyTurnedThreeQuarters_RightSideToViewer()
        {
            var frame = GestureLeader.PoseAt(TutorialStep.Point, 1.0);
            var torso = frame.TorsoFrame();

            // тело повёрнуто на 45 градусов: проекция оси взгляда наставника на ось зрителя равна 0.70711 (буквально)
            Assert.True(Math.Abs((-torso.Forward.Z) - 0.70711) <= 0.0001, "ось взгляда к зрителю " + (-torso.Forward.Z));

            // правый бок ближе к зрителю: ось правого плеча направлена к нему (−0.70711 по оси зрителя)
            Assert.True(Math.Abs((-torso.Left.Z) - (-0.70711)) <= 0.0001, "правый бок к зрителю " + (-torso.Left.Z));
        }

        [Fact]
        public void Leader_HeadShift_Schedule()
        {
            var nodEarly = GestureLeader.HeadShift(TutorialStep.Nod, 0.2);
            AssertClose(0.0, nodEarly.XM);
            AssertClose(-0.09, nodEarly.YM);

            var nodLate = GestureLeader.HeadShift(TutorialStep.Nod, 1.0);
            AssertClose(0.0, nodLate.XM);
            AssertClose(0.0, nodLate.YM);

            var shakeRight = GestureLeader.HeadShift(TutorialStep.Shake, 0.2);
            AssertClose(0.10, shakeRight.XM);
            AssertClose(0.0, shakeRight.YM);

            var shakeLeft = GestureLeader.HeadShift(TutorialStep.Shake, 1.2);
            AssertClose(-0.10, shakeLeft.XM);
            AssertClose(0.0, shakeLeft.YM);
        }

        /// <summary>PointAt с правой рукой, зеркально перенесённой на левую сторону: обе руки к экрану.</summary>
        private static ReconstructedPose BothArmsPointing()
        {
            var source = GestureDemo.PointAt(-0.30, -0.15);
            var joints = new List<ReconstructedJoint>(source.Joints.Count);
            foreach (var joint in source.Joints)
            {
                if (joint.Name.EndsWith("Right"))
                {
                    joints.Add(new ReconstructedJoint(
                        joint.Name.Substring(0, joint.Name.Length - "Right".Length) + "Left",
                        -joint.X, joint.Y, joint.Z, joint.Origin, joint.Confidence));

                    // Правая рука остаётся указывающей: зеркальная копия добавляется рядом.
                    joints.Add(joint);
                    continue;
                }

                // Стойка левой руки выбрасывается: вместо неё идёт зеркальная указывающая рука.
                if (IsLeftArmJoint(joint.Name))
                {
                    continue;
                }

                joints.Add(joint);
            }

            return new ReconstructedPose(0, joints);
        }

        private static bool IsLeftArmJoint(string name)
        {
            return name == "ShoulderLeft" || name == "ElbowLeft" || name == "WristLeft"
                || name == "HandLeft" || name == "HandTipLeft" || name == "ThumbLeft";
        }

        private static void AssertClose(double expected, double actual)
        {
            Assert.True(Math.Abs(actual - expected) <= 1e-9, $"ожидалось {expected}, получено {actual}");
        }
    }
}

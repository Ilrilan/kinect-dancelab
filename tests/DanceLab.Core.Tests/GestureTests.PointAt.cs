using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;
using static DanceLab.Core.Tests.GestureTestsHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро жестов (specs/player/trial-gesture-menu.md, T74): наведение, кивок, покачивание, математика экрана, наставник.</summary>
    public class GesturePointAtTests
    {
        /// <summary>Точка наведения справа-сверху центра окна, пиксели (луч вправо и вверх).</summary>
        private const double AimRightX = 950.0;

        private const double AimRightY = 280.0;

        [Fact]
        public void PointAt_HoldOnShowsCursor_HoldOffKeepsThenDrops()
        {
            var tracker = new GestureTracker();
            var pose = GestureDemo.PointAt(AimRightX, AimRightY, WindowW, WindowH);
            GestureFrame frame = default!;

            // До HoldOnSec курсора нет.
            for (var i = 0; i < 6; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            Assert.Equal(PointingHand.None, frame.Pointing.Hand);

            // После HoldOnSec: правая рука и курсор по лучу в точке наведения.
            for (var i = 6; i < 9; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            var cursor = Cursor(frame.Pointing);
            Assert.True(Math.Abs(cursor.X - AimRightX) <= 3.0, "x " + cursor.X);
            Assert.True(Math.Abs(cursor.Y - AimRightY) <= 3.0, "y " + cursor.Y);
            Assert.True(frame.Pointing.PersonVisible);

            // Рука опущена: курсор держится HoldOffSec с последним лучом (та же точка).
            for (var i = 9; i < 18; i++)
            {
                frame = tracker.Update(i * Step, GestureDemo.Stance());
            }

            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            var held = Cursor(frame.Pointing);
            Assert.True(Math.Abs(held.X - AimRightX) <= 3.0, "x при удержании " + held.X);
            Assert.True(Math.Abs(held.Y - AimRightY) <= 3.0, "y при удержании " + held.Y);

            // После HoldOffSec курсор пропал.
            for (var i = 18; i < 33; i++)
            {
                frame = tracker.Update(i * Step, GestureDemo.Stance());
            }

            Assert.Equal(PointingHand.None, frame.Pointing.Hand);
        }

        [Fact]
        public void PointAt_DirectedTrueWhileDirected_FalseOnHoldAndNone()
        {
            var tracker = new GestureTracker();
            var pose = GestureDemo.PointAt(AimRightX, AimRightY, WindowW, WindowH);
            GestureFrame frame = default!;

            // До HoldOnSec курсора нет (Hand None) — Directed ложь (T110h6).
            for (var i = 0; i < 6; i++)
            {
                frame = tracker.Update(i * Step, pose);
                Assert.False(frame.Pointing.Directed);
            }

            Assert.Equal(PointingHand.None, frame.Pointing.Hand);

            // Рука направлена, трекер выдаёт новый луч: Directed истина.
            for (var i = 6; i < 9; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            Assert.True(frame.Pointing.Directed);

            // Рука опущена: пока Hand держится HoldOffSec (выданный луч стоит на последних
            // значениях), Directed ложь.
            for (var i = 9; i < 18; i++)
            {
                frame = tracker.Update(i * Step, GestureDemo.Stance());
                if (frame.Pointing.Hand == PointingHand.Right)
                {
                    Assert.False(frame.Pointing.Directed);
                }
            }

            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            Assert.False(frame.Pointing.Directed);

            // После HoldOffSec Hand None — Directed ложь.
            for (var i = 18; i < 33; i++)
            {
                frame = tracker.Update(i * Step, GestureDemo.Stance());
            }

            Assert.Equal(PointingHand.None, frame.Pointing.Hand);
            Assert.False(frame.Pointing.Directed);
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

        /// <summary>PointAt с правой рукой, зеркально перенесённой на левую сторону: обе руки к экрану.</summary>
        private static ReconstructedPose BothArmsPointing()
        {
            var source = GestureDemo.PointAt(120.0, 650.0, WindowW, WindowH);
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
    }
}

using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;
using static DanceLab.Core.Tests.GestureTestsHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>Кивок и покачивание по демо-позам и устойчивость к пропавшему человеку и суставу.</summary>
    public class GestureGesturesTests
    {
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
            var pose = GestureDemo.PointAt(WindowW / 2.0, WindowH / 2.0, WindowW, WindowH);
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
    }
}

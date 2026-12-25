using System;
using DanceLab.Core.Canonical;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Окно скоростей одного источника SpeedTrack (вынесено из AttemptScorer, T111f8sg2):
    /// сглаживание направлений, частота кадров и разрывы, скорость по последним двум кадрам.
    /// </summary>
    public class SpeedTrackTests
    {
        /// <summary>Кадр: кость 0 валидна и направлена под углом angle вокруг Z; кость 1 направлена под углом secondAngle и валидна лишь при secondValid.</summary>
        private static (double[] Bones, bool[] Valid) Pose(double angle, double secondAngle, bool secondValid)
        {
            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            bones[0] = Math.Cos(angle);
            bones[1] = Math.Sin(angle);
            valid[0] = true;
            bones[3] = Math.Cos(secondAngle);
            bones[4] = Math.Sin(secondAngle);
            valid[1] = secondValid;
            return (bones, valid);
        }

        private static (double[] Bones, bool[] Valid) Pose(double angle) => Pose(angle, 0.0, false);

        [Fact]
        public void FirstFrameHasNoSpeed()
        {
            var track = new SpeedTrack();
            var pose = Pose(0.0);
            Assert.Equal(0.0, track.Update(0.0, pose.Bones, pose.Valid), 10);
        }

        [Fact]
        public void StaticPoseGivesZeroSpeed()
        {
            var track = new SpeedTrack();
            for (var k = 0; k < 4; k++)
            {
                var pose = Pose(0.0);
                Assert.Equal(0.0, track.Update(k * 0.05, pose.Bones, pose.Valid), 10);
            }
        }

        [Fact]
        public void SmoothedSpeedMatchesRotationRate()
        {
            // 20 к/с выше MinSmoothFps, разрыв 0.05 с меньше MaxSmoothGapSec: скорость по сглаженным
            // направлениям; пока окно растёт, среднее направление отстаёт вдвое (второй вызов —
            // половина угла за интервал), на полном окне пяти кадров скорость равна угловой скорости
            var track = new SpeedTrack();
            const double delta = 0.04;
            double second = 0.0, last = 0.0;
            for (var k = 0; k < 8; k++)
            {
                var pose = Pose(k * delta);
                var speed = track.Update(k * 0.05, pose.Bones, pose.Valid);
                if (k == 1)
                {
                    second = speed;
                }

                last = speed;
            }

            Assert.Equal(delta / 0.1, second, 10);
            Assert.Equal(delta / 0.05, last, 10);
        }

        [Fact]
        public void LongGapUsesRawPairSpeed()
        {
            // разрыв 0.5 с больше MaxSmoothGapSec: скорость по последним двум кадрам без сглаживания
            var track = new SpeedTrack();
            var first = Pose(0.0);
            Assert.Equal(0.0, track.Update(0.0, first.Bones, first.Valid), 10);
            var second = Pose(0.04);
            Assert.Equal(0.04 / 0.5, track.Update(0.5, second.Bones, second.Valid), 10);
        }

        [Fact]
        public void RareFramesUseRawPairSpeed()
        {
            // 10 к/с ниже MinSmoothFps: скорость по последним двум кадрам без сглаживания
            var track = new SpeedTrack();
            var first = Pose(0.0);
            Assert.Equal(0.0, track.Update(0.0, first.Bones, first.Valid), 10);
            for (var k = 1; k < 3; k++)
            {
                var pose = Pose(k * 0.04);
                Assert.Equal(0.04 / 0.1, track.Update(k * 0.1, pose.Bones, pose.Valid), 10);
            }
        }

        [Fact]
        public void BonesInvalidInBothFramesAreExcluded()
        {
            // кость 1 вращается, но невалидна в обоих кадрах: в скорость идёт только кость 0,
            // установившаяся скорость равна угловой скорости кости 0
            var track = new SpeedTrack();
            const double delta = 0.04;
            var last = 0.0;
            for (var k = 0; k < 8; k++)
            {
                var pose = Pose(k * delta, (k + 5) * delta, false);
                last = track.Update(k * 0.05, pose.Bones, pose.Valid);
            }

            Assert.Equal(delta / 0.05, last, 10);
        }

        [Fact]
        public void NoValidBonesGivesZeroSpeed()
        {
            var track = new SpeedTrack();
            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            Assert.Equal(0.0, track.Update(0.0, bones, valid), 10);
            Assert.Equal(0.0, track.Update(0.05, bones, valid), 10);
        }
    }
}

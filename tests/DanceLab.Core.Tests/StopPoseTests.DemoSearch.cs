using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Settings;
using Xunit;
using static DanceLab.Core.Tests.StopPoseHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Демо-кадр StopPoseDemo проходит условие позы трекера и срабатывает через HoldSec; поиск интервалов позы остановки в синтетическом эталоне при разных speed и HoldSec. Выделено из StopPoseTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class StopPoseDemoSearchTests
    {
        /// <summary>Демо-кадр StopPoseDemo.Pose() проходит условие позы трекера: все обязательные кости
        /// валидны, basis задан, правое плечо ~45° от вертикали вбок, торс вертикален, ноги у вертикали.</summary>
        [Fact]
        public void DemoPosePassesCondition()
        {
            var frame = StopPoseDemo.Pose();
            Assert.True(frame.HasTorsoBasis);
            foreach (var name in new[] { "uArmR", "uArmL", "thighL", "thighR", "shinL", "shinR" })
            {
                var index = Array.IndexOf(CanonicalFrame.BoneNames, name);
                Assert.True(frame.BoneValid[index], "Кость " + name + " невалидна в демо-кадре");
            }

            var torso = frame.TorsoFrame();
            var vertical = new Vec3(torso.Left.Y, torso.Up.Y, torso.Forward.Y);
            var deg = 180.0 / Math.PI;
            var right = ToVec(frame.Bone("uArmR")!.Value);
            var rightAngleDeg = LineAngleDeg(right, vertical);
            Assert.InRange(rightAngleDeg, 30.0, 65.0);
            Assert.True(Math.Abs(rightAngleDeg - StopPoseDemo.ArmDeg) < 0.5, "правое плечо " + rightAngleDeg);
            Assert.True(-right.X >= 0.5, "плечо не вбок от тела: " + right.X);
            Assert.True(Math.Abs(right.Z) < 0.5, "плечо вперёд/назад: " + right.Z);
            Assert.True(LineAngleDeg(ToVec(frame.Bone("uArmL")!.Value), vertical) <= 30.0);
            Assert.True(Math.Acos(Math.Max(0.0, Math.Min(1.0, torso.Up.Y))) * deg <= 15.0);
            Assert.True(LineAngleDeg(ToVec(frame.Bone("thighL")!.Value), vertical) <= 25.0);
            Assert.True(LineAngleDeg(ToVec(frame.Bone("thighR")!.Value), vertical) <= 25.0);
            Assert.True(LineAngleDeg(ToVec(frame.Bone("shinL")!.Value), vertical) <= 25.0);
            Assert.True(LineAngleDeg(ToVec(frame.Bone("shinR")!.Value), vertical) <= 25.0);

            // И через трекер: демо-кадр срабатывает через HoldSec ровно одним кадром.
            var tracker = new StopPoseTracker();
            var firedCount = 0;
            for (var k = 0; k <= 20; k++) // 0..5 с
            {
                var t = k * Step;
                if (tracker.Update(t, t, StopPoseDemo.Pose()) == StopPoseState.Fired)
                {
                    firedCount++;
                }
            }

            Assert.Equal(1, firedCount);
        }

        /// <summary>Поиск в синтетическом эталоне с интервалом позы 5 секунд: при speed 1 и HoldSec 4
        /// находит интервал длиной 5, при HoldSec 6 не находит; при speed 0,5 и HoldSec 8 находит
        /// (порог 4 секунды трека), при HoldSec 12 не находит.</summary>
        [Theory]
        [InlineData(1.0, 4.0, true)]
        [InlineData(1.0, 6.0, false)]
        [InlineData(0.5, 8.0, true)]
        [InlineData(0.5, 12.0, false)]
        public void SearchOnSyntheticTrack(double speed, double holdSec, bool shouldFind)
        {
            var frames = new List<CanonicalFrame>();
            for (var k = 0; k <= 40; k++) // 0..10 с
            {
                var t = k * Step;
                frames.Add(t >= 2.5 && t <= 7.5 ? PoseFrame(t, 8.0, StopPoseDemo.ArmDeg) : StanceFrame(t));
            }

            var track = new CanonicalTrack(1.0 / Step, 0.83, frames);
            var found = StopPoseSearch.Find(track, new StopPoseParams { HoldSec = holdSec }, speed);
            if (shouldFind)
            {
                var interval = Assert.Single(found);
                Assert.Equal(2.5, interval.FromSec, 9);
                Assert.Equal(7.5, interval.ToSec, 9);
                Assert.Equal(5.0, interval.ToSec - interval.FromSec, 9);
            }
            else
            {
                Assert.Empty(found);
            }
        }

        private static Vec3 ToVec((double X, double Y, double Z) bone)
        {
            return new Vec3(bone.X, bone.Y, bone.Z);
        }

        /// <summary>Угол с вертикальной прямой, градусы.</summary>
        private static double LineAngleDeg(Vec3 bone, Vec3 vertical)
        {
            return Math.Atan2(Vec3.Cross(bone, vertical).Length, Math.Abs(Vec3.Dot(bone, vertical))) * (180.0 / Math.PI);
        }
    }
}

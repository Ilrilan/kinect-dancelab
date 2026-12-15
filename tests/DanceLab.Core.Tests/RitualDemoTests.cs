using System;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Призрак-руководитель и демо-человек (specs/player/trial-pre-game.md, S59, T72):
    /// счёты StepAt, ключевые углы и единичность костей руководителя, прохождение ритуала
    /// демо-человеком с задержкой 0.3 с, мерки стойки и равенство углов через задержку.
    /// </summary>
    public class RitualDemoTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        private readonly ITestOutputHelper _output;

        public RitualDemoTests(ITestOutputHelper output)
        {
            _output = output;
        }

        /// <summary>Угол левого плеча руководителя из кадра: atan2(x, −y) направления uArmL, градусы.</summary>
        private static double LeaderLeftAngleDeg(double tSec)
        {
            var bone = RitualLeader.PoseAt(tSec).Bone("uArmL")!.Value;
            return Math.Atan2(bone.X, -bone.Y) * 180.0 / Math.PI;
        }

        [Fact]
        public void StepAtGivesCountsAndCaptions()
        {
            Assert.Equal(0, RitualLeader.StepAt(0.5).Count);
            Assert.Equal(string.Empty, RitualLeader.StepAt(0.5).Caption);
            Assert.Equal(1, RitualLeader.StepAt(1.5).Count);
            Assert.Equal("в стороны", RitualLeader.StepAt(1.5).Caption);
            Assert.Equal(2, RitualLeader.StepAt(3.0).Count);
            Assert.Equal("вверх", RitualLeader.StepAt(3.0).Caption);
            Assert.Equal(3, RitualLeader.StepAt(4.4).Count);
            Assert.Equal("вниз", RitualLeader.StepAt(4.4).Caption);
            Assert.Equal(0, RitualLeader.StepAt(5.0).Count);
            Assert.Equal(string.Empty, RitualLeader.StepAt(5.0).Caption);
        }

        [Fact]
        public void LeaderArmAngleFollowsKeys()
        {
            Assert.Equal(8.0, LeaderLeftAngleDeg(0.5), 6);
            Assert.Equal(8.0, LeaderLeftAngleDeg(6.0), 6);
            Assert.Equal(90.0, LeaderLeftAngleDeg(2.0), 6);
            Assert.Equal(150.0, LeaderLeftAngleDeg(3.5), 6);

            // На подъёме 1.0..1.4 угол не убывает.
            var previous = double.NegativeInfinity;
            for (var t = 1.0; t <= 1.4; t += Step)
            {
                var angle = LeaderLeftAngleDeg(t);
                Assert.True(angle >= previous, "Угол подъёма убывает в t = " + t);
                previous = angle;
            }
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(1.2)]
        [InlineData(2.8)]
        [InlineData(4.4)]
        public void AllLeaderBonesAreUnitAndValid(double tSec)
        {
            var frame = RitualLeader.PoseAt(tSec);
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                Assert.True(frame.BoneValid[i], "Кость " + CanonicalFrame.BoneNames[i] + " невалидна");
                var x = frame.Bones[i * 3];
                var y = frame.Bones[(i * 3) + 1];
                var z = frame.Bones[(i * 3) + 2];
                var length = Math.Sqrt((x * x) + (y * y) + (z * z));
                Assert.Equal(1.0, length, 9);
            }
        }

        [Fact]
        public void DemoPassesRitualWithLag()
        {
            var tracker = new RitualTracker();
            RitualState state = null!;
            var doneAt = -1.0;
            for (var k = 0; k <= 210; k++)
            {
                var t = k * Step;
                state = tracker.Update(t, RitualDemo.PoseAt(t), 0.0);
                if (doneAt < 0 && state.Phase == RitualPhase.Done)
                {
                    doneAt = t;
                }
            }

            _output.WriteLine("Первый Done на {0} с (счёт {1})", doneAt, state.Count);
            Assert.InRange(doneAt, 4.9, 6.5);
            Assert.Equal(3, state.Count);
            Assert.NotNull(state.Measures);
            Assert.True(state.Measures!.IsValid);
            Assert.True(ProfileMatcher.Similarity(state.Measures, RitualDemo.StanceMeasures()) > 0.999);
            Assert.True(Math.Abs(state.ShoulderElevDeg!.Value - 150.0) < 1.0);
        }

        [Fact]
        public void StanceMeasuresMatchSyntheticSkeleton()
        {
            var m = RitualDemo.StanceMeasures();
            Assert.Equal(0.0 - 1.70 + BodyMeasures.HeadTopM, m.HeightM, 9);
            Assert.Equal(0.40, m.ShoulderM, 9);
            Assert.Equal(0.20, m.HipM, 9);
            Assert.Equal(0.56, m.ArmM, 9);

            // Ноги: бедро (0.10, 0.92) → колено (0.11, 0.50) → лодыжка (0.11, 0.09), обе стороны одинаковы.
            var thighM = Math.Sqrt((0.01 * 0.01) + (0.42 * 0.42));
            Assert.Equal(thighM + 0.41, m.LegM, 9);
            Assert.Equal(0.50, m.TorsoM, 9);
        }

        [Theory]
        [InlineData(1.5)]
        [InlineData(2.0)]
        [InlineData(3.1)]
        [InlineData(4.6)]
        public void DemoRepeatsLeaderWithLag(double tSec)
        {
            var demoDeg = BodyMeasures.ArmElevationDeg(RitualDemo.PoseAt(tSec)).LeftDeg;
            var leaderDeg = LeaderLeftAngleDeg(tSec - RitualDemo.LagSec);
            Assert.True(Math.Abs(demoDeg - leaderDeg) < 0.5, $"t={tSec}: демо {demoDeg}, руководитель {leaderDeg}");
        }
    }
}

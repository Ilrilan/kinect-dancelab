using System;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Призрак-руководитель и демо-человек (specs/player/trial-pre-game.md, S59, T72):
    /// счёты StepAt, ключевые углы и единичность костей руководителя в темпе удержаний
    /// (LeaderHoldSec = HoldSec + 0.5, где HoldSec — умолчание настроек,
    /// specs/player/trial-settings.md), прохождение ритуала демо-человеком
    /// с задержкой LagSec и завершение не позже чем за 2 c до TimeoutSec,
    /// мерки стойки и равенство углов через задержку.
    /// </summary>
    public class RitualDemoTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        /// <summary>Удержание, от которого строятся руководитель и трекер: умолчание настроек.</summary>
        private const double HoldSec = TuningSettings.DefaultHoldSec;

        // Времена расписания руководителя от переданного удержания (константы стойки и
        // переходов — из RitualLeader, удержания — от HoldSec).
        private const double LeaderHoldSec = HoldSec + 0.5;
        private const double OutHoldEndSec = RitualLeader.LiftOutEndSec + LeaderHoldSec;
        private const double LiftUpEndSec = OutHoldEndSec + 0.4;
        private const double UpHoldEndSec = LiftUpEndSec + LeaderHoldSec;
        private const double DurationSec = RitualLeader.LiftOutEndSec + LeaderHoldSec + 0.4 + LeaderHoldSec + 0.5 + LeaderHoldSec;

        private static readonly RitualLeader Leader = new RitualLeader(HoldSec);

        private readonly ITestOutputHelper _output;

        public RitualDemoTests(ITestOutputHelper output)
        {
            _output = output;
        }

        /// <summary>Угол левого плеча руководителя из кадра: atan2(x, −y) направления uArmL, градусы.</summary>
        private static double LeaderLeftAngleDeg(double tSec)
        {
            var bone = Leader.PoseAt(tSec).Bone("uArmL")!.Value;
            return Math.Atan2(bone.X, -bone.Y) * 180.0 / Math.PI;
        }

        [Fact]
        public void StepAtGivesCountsAndCaptions()
        {
            Assert.Equal(0, Leader.StepAt(RitualLeader.StanceEndSec - 0.5).Count);
            Assert.Equal(string.Empty, Leader.StepAt(RitualLeader.StanceEndSec - 0.5).Caption);
            Assert.Equal(1, Leader.StepAt(RitualLeader.LiftOutEndSec + 0.1).Count);
            Assert.Equal("в стороны", Leader.StepAt(RitualLeader.LiftOutEndSec + 0.1).Caption);
            Assert.Equal(2, Leader.StepAt(OutHoldEndSec + 0.1).Count);
            Assert.Equal("вверх", Leader.StepAt(OutHoldEndSec + 0.1).Caption);
            Assert.Equal(3, Leader.StepAt(UpHoldEndSec + 0.1).Count);
            Assert.Equal("вниз", Leader.StepAt(UpHoldEndSec + 0.1).Caption);
            Assert.Equal(0, Leader.StepAt(DurationSec + 0.1).Count);
            Assert.Equal(string.Empty, Leader.StepAt(DurationSec + 0.1).Caption);
        }

        [Fact]
        public void LeaderArmAngleFollowsKeys()
        {
            Assert.Equal(8.0, LeaderLeftAngleDeg(RitualLeader.StanceEndSec - 0.5), 6);
            Assert.Equal(8.0, LeaderLeftAngleDeg(DurationSec + 0.5), 6);
            Assert.Equal(90.0, LeaderLeftAngleDeg(RitualLeader.LiftOutEndSec + 0.6), 6);
            Assert.Equal(150.0, LeaderLeftAngleDeg(UpHoldEndSec - 0.2), 6);

            // На подъёме StanceEndSec..LiftOutEndSec угол не убывает.
            var previous = double.NegativeInfinity;
            for (var t = RitualLeader.StanceEndSec; t <= RitualLeader.LiftOutEndSec; t += Step)
            {
                var angle = LeaderLeftAngleDeg(t);
                Assert.True(angle >= previous, "Угол подъёма убывает в t = " + t);
                previous = angle;
            }
        }

        [Theory]
        [InlineData(RitualLeader.StanceEndSec - 0.5)]  // стартовая стойка
        [InlineData(RitualLeader.LiftOutEndSec + 0.6)] // удержание «в стороны»
        [InlineData(LiftUpEndSec + 0.2)]               // удержание «вверх»
        [InlineData(UpHoldEndSec + 0.2)]               // опускание
        [InlineData(DurationSec + 0.2)]                // финальная стойка
        public void AllLeaderBonesAreUnitAndValid(double tSec)
        {
            var frame = Leader.PoseAt(tSec);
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
            var tracker = new RitualTracker(HoldSec);
            RitualState state = null!;
            var doneAt = -1.0;
            var lastFrame = (int)Math.Round((DurationSec + RitualDemo.LagSec) / Step);
            for (var k = 0; k <= lastFrame; k++)
            {
                var t = k * Step;
                state = tracker.Update(t, RitualDemo.PoseAt(t, Leader), 0.0);
                if (doneAt < 0 && state.Phase == RitualPhase.Done)
                {
                    doneAt = t;
                }
            }

            _output.WriteLine("Первый Done на {0} с (счёт {1})", doneAt, state.Count);
            Assert.Equal(3, state.Count);

            // Счёт 3 засчитывается, пока призрак стоит в финальной стойке (после LowerEndSec):
            // нижняя граница — самое раннее завершение демо (конец удержания «вверх» плюс
            // задержка и HoldSec). Верхняя — не позже чем за 2 c до TimeoutSec от первого кадра.
            Assert.InRange(
                doneAt,
                UpHoldEndSec + RitualDemo.LagSec + HoldSec,
                RitualTracker.TimeoutSec - 2.0);
            Assert.NotNull(state.Measures);
            Assert.True(state.Measures!.IsValid);
            Assert.True(ProfileMatcher.Similarity(state.Measures, RitualDemo.StanceMeasures()) > 0.999);
            Assert.True(Math.Abs(state.ShoulderElevDeg!.Value - 150.0) < 1.0);
        }

        [Fact]
        public void StanceMeasuresMatchSyntheticSkeleton()
        {
            var m = RitualDemo.StanceMeasures();
            Assert.Equal(1.70 + BodyMeasures.HeadTopM, m.HeightM, 9);
            Assert.Equal(0.40, m.ShoulderM, 9);
            Assert.Equal(0.20, m.HipM, 9);
            Assert.Equal(0.56, m.ArmM, 9);

            // Ноги: бедро (0.10, 0.92) → колено (0.11, 0.50) → лодыжка (0.11, 0.09), обе стороны одинаковы.
            var thighM = Math.Sqrt((0.01 * 0.01) + (0.42 * 0.42));
            Assert.Equal(thighM + 0.41, m.LegM, 9);
            Assert.Equal(0.50, m.TorsoM, 9);
        }

        [Theory]
        [InlineData(RitualLeader.LiftOutEndSec + 0.6)] // удержание «в стороны»
        [InlineData(LiftUpEndSec + 0.2)]               // удержание «вверх»
        [InlineData(UpHoldEndSec + 0.2)]               // опускание
        [InlineData(DurationSec + 0.2)]                // финальная стойка
        public void DemoRepeatsLeaderWithLag(double tSec)
        {
            var demoDeg = BodyMeasures.ArmElevationDeg(RitualDemo.PoseAt(tSec, Leader)).LeftDeg;
            var leaderDeg = LeaderLeftAngleDeg(tSec - RitualDemo.LagSec);
            Assert.True(Math.Abs(demoDeg - leaderDeg) < 0.5, $"t={tSec}: демо {demoDeg}, руководитель {leaderDeg}");
        }
    }
}

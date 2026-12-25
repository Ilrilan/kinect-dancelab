using DanceLab.Core.Canonical;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Итоговая оценка кадра AttemptFrameScore (вынесено из AttemptScorer, T111f8sg2): мёртвая зона,
    /// насыщение, вес доли движения (player/trial S5, player/trial-scoring-motion).
    /// </summary>
    public class AttemptFrameScoreTests
    {
        [Fact]
        public void DeviationBelowDeadZoneGivesFullScore()
        {
            // DeadZone по умолчанию 0.35: отклонение меньше — максимальный балл
            Assert.Equal(1.0, AttemptFrameScore.FromDeviation(new ScoringParams(), 0.2), 10);
        }

        [Fact]
        public void DeviationAtOrBeyondSaturationGivesZero()
        {
            // Saturation по умолчанию 1.0: от насыщения и больше — ноль
            Assert.Equal(0.0, AttemptFrameScore.FromDeviation(new ScoringParams(), 1.0), 10);
            Assert.Equal(0.0, AttemptFrameScore.FromDeviation(new ScoringParams(), 1.5), 10);
        }

        [Fact]
        public void DeviationBetweenScalesLinearly()
        {
            // линейный участок: (0.6 - 0.35) / (1.0 - 0.35) = 0.25/0.65 (S22)
            Assert.Equal(1.0 - (0.25 / 0.65), AttemptFrameScore.FromDeviation(new ScoringParams(), 0.6), 10);
        }

        [Fact]
        public void MotionWeightZeroKeepsFormScore()
        {
            var pars = new ScoringParams { MotionWeight = 0.0 };
            Assert.Equal(0.7, AttemptFrameScore.ApplyMotion(pars, 0.7, 0.0), 10);
        }

        [Fact]
        public void MotionWeightOneMultipliesByMotionShare()
        {
            var pars = new ScoringParams { MotionWeight = 1.0 };
            Assert.Equal(0.4, AttemptFrameScore.ApplyMotion(pars, 0.8, 0.5), 10);
        }

        [Fact]
        public void HalfWeightBlendsFormAndMotion()
        {
            var pars = new ScoringParams { MotionWeight = 0.5 };
            Assert.Equal(0.8 * (0.5 + (0.5 * 0.4)), AttemptFrameScore.ApplyMotion(pars, 0.8, 0.4), 10);
        }
    }
}

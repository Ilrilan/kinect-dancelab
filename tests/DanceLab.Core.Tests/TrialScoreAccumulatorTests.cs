using DanceLab.Core.Canonical;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Накопление показателей по кадрам TrialScoreAccumulator (вынесено из TrialScorer, T111f8sg2):
    /// бегущее окно, накопленный итог, доля кадров с движением эталона, дебаунс грубых ошибок.
    /// </summary>
    public class TrialScoreAccumulatorTests
    {
        [Fact]
        public void EmptyAccumulatorGivesZeroes()
        {
            var acc = new TrialScoreAccumulator(new TrialParams());
            Assert.Equal(0.0, acc.RunningMean(), 10);
            Assert.Equal(0.0, acc.TotalMean(), 10);
            Assert.Equal(0.0, acc.MotionRatio(), 10);
            Assert.Equal(0, acc.Errors);
        }

        [Fact]
        public void SingleCoveredFrameIsCountedFully()
        {
            var acc = new TrialScoreAccumulator(new TrialParams());
            acc.Add(1.0, 0.8, true);
            Assert.Equal(0.8, acc.RunningMean(), 10);
            Assert.Equal(0.8, acc.TotalMean(), 10);
            Assert.Equal(1.0, acc.MotionRatio(), 10);
        }

        [Fact]
        public void RunningWindowDropsOldFramesButTotalKeepsThem()
        {
            var pars = new TrialParams { RunningWindow = 1.0 };
            var acc = new TrialScoreAccumulator(pars);
            acc.Add(0.0, 1.0, false);
            acc.Add(2.0, 0.5, false);
            Assert.Equal(0.5, acc.RunningMean(), 10);
            Assert.Equal(0.75, acc.TotalMean(), 10);
        }

        [Fact]
        public void MotionRatioCountsOnlyFramesWithMovingReference()
        {
            var acc = new TrialScoreAccumulator(new TrialParams());
            acc.Add(0.0, 1.0, true);
            acc.Add(0.1, 1.0, false);
            acc.Add(0.2, 1.0, true);
            acc.Add(0.3, 1.0, false);
            Assert.Equal(0.5, acc.MotionRatio(), 10);
        }

        [Fact]
        public void MotionRatioDenominatorKeepsAllFrames()
        {
            // знаменатель — все покрытые кадры попытки, а не кадры бегущего окна: кадр на 0 с
            // выпал из окна (RunningWindow 3.0 по умолчанию), но остался в итоге и в доле движения
            var acc = new TrialScoreAccumulator(new TrialParams());
            acc.Add(0.0, 1.0, true);
            acc.Add(10.0, 1.0, false);
            Assert.Equal(0.5, acc.MotionRatio(), 10);
            Assert.Equal(1.0, acc.RunningMean(), 10);
        }

        [Fact]
        public void ErrorEpisodeCountsOnceAndReopensAfterLowFrame()
        {
            var acc = new TrialScoreAccumulator(new TrialParams());
            acc.CountError(true);
            acc.CountError(true);
            acc.CountError(true);
            Assert.Equal(1, acc.Errors);
            acc.CountError(false);
            acc.CountError(true);
            Assert.Equal(2, acc.Errors);
        }
    }
}

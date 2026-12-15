using System;
using DanceLab.Core.Canonical;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Шкала сложности и звёзды (specs/player/trial-pre-game.md, S65, T66): доли, зажим, округление.</summary>
    public class DifficultyScaleTests
    {
        private static TrackStats Stats(double tempo, double lowPose, double turns, double armsUp)
            => new TrackStats(0.0, tempo, lowPose, turns, armsUp);

        [Fact]
        public void DefaultRefsAndWeights()
        {
            Assert.Equal(2.61, DifficultyScale.Default.TempoRef, 12);
            Assert.Equal(0.125, DifficultyScale.Default.LowPoseRef, 12);
            Assert.Equal(9.6, DifficultyScale.Default.TurnsRef, 12);
            Assert.Equal(0.35, DifficultyScale.Default.ArmsUpRef, 12);
            var w = DifficultyScale.Default.Weights;
            Assert.Equal(4, w.Length);
            Assert.Equal(0.30, w[0], 12);
            Assert.Equal(0.25, w[1], 12);
            Assert.Equal(0.15, w[2], 12);
            Assert.Equal(0.30, w[3], 12);
        }

        [Fact]
        public void AllAtRefsScoreOneDifficultyFive()
        {
            var d = DifficultyScale.Default;
            var w = d.Weights;
            var s = Stats(d.TempoRef, d.LowPoseRef, d.TurnsRef, d.ArmsUpRef);
            // Каждый столбик полон: score = сумма весов.
            Assert.Equal(w[0] + w[1] + w[2] + w[3], d.Score(s), 12);
            Assert.Equal(5, s.Difficulty(d));
        }

        [Fact]
        public void AllZeroScoreZeroDifficultyOne()
        {
            var d = DifficultyScale.Default;
            var s = Stats(0.0, 0.0, 0.0, 0.0);
            Assert.Equal(0.0, d.Score(s), 12);
            Assert.Equal(1, s.Difficulty(d));
        }

        [Fact]
        public void TenTimesRefsScoreOne()
        {
            var d = DifficultyScale.Default;
            var s = Stats(10 * d.TempoRef, 10 * d.LowPoseRef, 10 * d.TurnsRef, 10 * d.ArmsUpRef);
            Assert.Equal(1.0, d.Score(s), 12);
        }

        [Fact]
        public void PartialScoresAndStars()
        {
            var d = DifficultyScale.Default;
            var onlyTempo = Stats(d.TempoRef, 0.0, 0.0, 0.0);
            Assert.Equal(d.Weights[0], d.Score(onlyTempo), 12);
            // 1 + round(4 · 0.30) = 1 + round(1.2) = 2.
            Assert.Equal(2, onlyTempo.Difficulty(d));

            var tempoAndArms = Stats(d.TempoRef, 0.0, 0.0, d.ArmsUpRef);
            Assert.Equal(d.Weights[0] + d.Weights[3], d.Score(tempoAndArms), 12);
            // 1 + round(4 · 0.60) = 1 + round(2.4) = 3.
            Assert.Equal(3, tempoAndArms.Difficulty(d));
        }

        [Fact]
        public void NonPositiveRefFractionOne()
        {
            // Опорное число по поворотам 0: доля считается равной 1, score = 0.15.
            var d = new DifficultyScale(2.61, 0.125, 0.0, 0.35, new[] { 0.30, 0.25, 0.15, 0.30 });
            var s = Stats(0.0, 0.0, 0.0, 0.0);
            Assert.Equal(0.15, d.Score(s), 12);
            // 1 + round(4 · 0.15) = 1 + round(0.6) = 2.
            Assert.Equal(2, s.Difficulty(d));
        }

        [Fact]
        public void WeightsSumAboveOneClampedToOne()
        {
            var d = new DifficultyScale(2.61, 0.125, 9.6, 0.35, new[] { 0.5, 0.5, 0.5, 0.5 });
            var s = Stats(2.61, 0.125, 9.6, 0.35);
            // Сумма долей по весам 2.0, зажим до 1.
            Assert.Equal(1.0, d.Score(s), 12);
        }

        [Fact]
        public void WrongWeightsLengthThrows()
        {
            Assert.Throws<ArgumentException>(
                () => new DifficultyScale(2.61, 0.125, 9.6, 0.35, new[] { 0.3, 0.3, 0.3 }));
            Assert.Throws<ArgumentException>(
                () => new DifficultyScale(2.61, 0.125, 9.6, 0.35, null!));
        }

        [Fact]
        public void RoundToEvenOnHalf()
        {
            var d = new DifficultyScale(1.0, 1.0, 1.0, 1.0, new[] { 1.0, 0.0, 0.0, 0.0 });
            // 4 · 0.375 = 1.5 → Math.Round к чётному даёт 2, звёзды 3 (не 2).
            Assert.Equal(3, Stats(0.375, 0.0, 0.0, 0.0).Difficulty(d));
            // 4 · 0.625 = 2.5 → к чётному 2, звёзды 3 (не 4).
            Assert.Equal(3, Stats(0.625, 0.0, 0.0, 0.0).Difficulty(d));
        }

        [Fact]
        public void WeightsArrayCopied()
        {
            var w = new[] { 0.1, 0.2, 0.3, 0.4 };
            var d = new DifficultyScale(1.0, 1.0, 1.0, 1.0, w);
            w[0] = 99.0;
            Assert.Equal(0.1, d.Weights[0], 12);
            Assert.Equal(4, d.Weights.Length);
        }

        [Fact]
        public void NullArgumentsThrow()
        {
            Assert.Throws<ArgumentNullException>(() => DifficultyScale.Default.Score(null!));
            Assert.Throws<ArgumentNullException>(() => Stats(0.0, 0.0, 0.0, 0.0).Difficulty(null!));
        }
    }
}

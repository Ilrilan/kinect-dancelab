using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Вспомогательные расчёты TrackStatsCompute (T111f8sb6): Compute по списку кадров — пустой список, темп с лагом, низкие позы, повороты, руки вверх, один кадр.</summary>
    public class TrackStatsComputeTests
    {
        private static readonly string[] AllBones = { "uArmL", "uArmR", "lArmL", "lArmR", "thighL", "thighR", "shinL", "shinR" };

        /// <summary>Кадр: кость name направлена по dir, остальные семь — вниз (0,-1,0); validFrom — сколько костей валидно.</summary>
        private static CanonicalFrame Frame(double t, string name, double[] dir, double rootHeight, double heading, int validFrom = 8)
        {
            var bones = new double[24];
            var valid = new bool[8];
            for (var i = 0; i < 8; i++)
            {
                var v = AllBones[i] == name ? dir : new double[] { 0.0, -1.0, 0.0 };
                bones[i * 3] = v[0];
                bones[(i * 3) + 1] = v[1];
                bones[(i * 3) + 2] = v[2];
                valid[i] = i < validFrom;
            }

            return new CanonicalFrame(t, bones, valid, 0, 0, 0, 0, 0, rootHeight, heading);
        }

        private static TrackStats Compute(params CanonicalFrame[] frames) => TrackStatsCompute.Compute(new List<CanonicalFrame>(frames));

        [Fact]
        public void EmptyListYieldsZeroStats()
        {
            // Кадров нет: все показатели нули.
            var stats = TrackStatsCompute.Compute(new List<CanonicalFrame>());
            Assert.Equal(0, stats.DurationSec, 9);
            Assert.Equal(0, stats.TempoRadPerSec, 9);
            Assert.Equal(0, stats.LowPoseFrac, 9);
            Assert.Equal(0, stats.TurnsPerMin, 9);
            Assert.Equal(0, stats.ArmsUpFrac, 9);
        }

        [Fact]
        public void TempoOnLagPair()
        {
            // Пара через 0.25 с, лаг 1: uArmL повёрнута на 90°, остальные те же
            // → средний угол пары (π/2)/8, темп (π/2 / 0.25) / 8.
            var stats = Compute(
                Frame(0.0, "uArmL", new[] { 0.0, -1.0, 0.0 }, 0.9, 0),
                Frame(0.25, "uArmL", new[] { 0.0, 0.0, -1.0 }, 0.9, 0));
            Assert.Equal(Math.PI / 2 / TrackStats.TempoLagSec / 8, stats.TempoRadPerSec, 9);
        }

        [Fact]
        public void LowPoseFractionByNearestRankH90()
        {
            // Восемь кадров на высоте 1.0 и два на 0.3: H90 = 1.0, порог 0.6, ниже ровно два кадра → 0.2.
            var frames = new List<CanonicalFrame>();
            for (var i = 0; i < 10; i++)
            {
                frames.Add(Frame(i * 0.5, "uArmL", new[] { 0.0, -1.0, 0.0 }, i < 2 ? 0.3 : 1.0, 0));
            }

            var stats = TrackStatsCompute.Compute(frames);
            Assert.Equal(0.2, stats.LowPoseFrac, 9);
        }

        [Fact]
        public void TurnsPerMinuteOnSmoothedHeadings()
        {
            // Три кадра через 0.5 с, полуокно 1 кадр: сглаживание гасит краевые скачки,
            // остаётся 7.5 оборота в минуту (то же правило, что в TrackStatsTests).
            var frames = new List<CanonicalFrame>();
            var headings = new[] { 0.0, Math.PI / 2, -Math.PI / 2 };
            for (var i = 0; i < 3; i++)
            {
                frames.Add(Frame(i * 0.5, "uArmL", new[] { 0.0, -1.0, 0.0 }, 0.9, headings[i]));
            }

            var stats = TrackStatsCompute.Compute(frames);
            Assert.Equal(7.5, stats.TurnsPerMin, 9);
        }

        [Fact]
        public void ArmsUpFractionCountsValidShouldersOnly()
        {
            // Первый кадр: uArmL вверх (y > 0); второй: обе руки вниз; третий: обе руки невалидны → 1/3.
            var stats = Compute(
                Frame(0.0, "uArmL", new[] { 0.0, 1.0, 0.0 }, 0.9, 0),
                Frame(0.5, "uArmL", new[] { 0.0, -1.0, 0.0 }, 0.9, 0),
                Frame(1.0, "uArmL", new[] { 0.0, -1.0, 0.0 }, 0.9, 0, validFrom: 0));
            Assert.Equal(1.0 / 3.0, stats.ArmsUpFrac, 9);
        }

        [Fact]
        public void SingleFrameGivesDurationOnly()
        {
            // Один кадр: длительность по его времени, остальные показатели нули (пар нет).
            var stats = Compute(Frame(1.25, "uArmL", new[] { 0.0, -1.0, 0.0 }, 0.9, 0));
            Assert.Equal(1.25, stats.DurationSec, 9);
            Assert.Equal(0, stats.TempoRadPerSec, 9);
            Assert.Equal(0, stats.TurnsPerMin, 9);
            Assert.Equal(0, stats.ArmsUpFrac, 9);
        }
    }
}

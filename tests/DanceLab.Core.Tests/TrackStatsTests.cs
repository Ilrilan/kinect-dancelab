using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Показатели трека (specs/player/trial-pre-game.md, S65, T64): темп с лагом, низкие позы, повороты со сглаживанием, руки вверх, короткие треки.</summary>
    public class TrackStatsTests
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

        private static CanonicalTrack Track(params CanonicalFrame[] frames) => new CanonicalTrack(60, 0.8, frames);

        [Fact]
        public void TempoOnKnownTurn()
        {
            // Пара через 0.25 с, лаг round(0.25 / 0.25) = 1: uArmL повёрнута на 90°, остальные те же
            // → средний угол пары (π/2)/8, темп (π/2 / 0.25) / 8.
            var track = Track(
                Frame(0.0, "uArmL", new[] { 0.0, -1.0, 0.0 }, 0.9, 0),
                Frame(0.25, "uArmL", new[] { 0.0, 0.0, -1.0 }, 0.9, 0));
            var stats = TrackStats.Compute(track);
            Assert.Equal(Math.PI / 2 / TrackStats.TempoLagSec / 8, stats.TempoRadPerSec, 9);
        }

        [Fact]
        public void TempoSkipsBoneInvalidInOneFrame()
        {
            // Та же пара, но uArmR невалидна во втором кадре: средний угол по семи костям.
            var a = Frame(0.0, "uArmL", new[] { 0.0, -1.0, 0.0 }, 0.9, 0);
            var b = Frame(0.25, "uArmL", new[] { 0.0, 0.0, -1.0 }, 0.9, 0);
            b.BoneValid[1] = false;
            var stats = TrackStats.Compute(Track(a, b));
            Assert.Equal(Math.PI / 2 / TrackStats.TempoLagSec / 7, stats.TempoRadPerSec, 9);
        }

        [Fact]
        public void TempoUsesLagOfFiveFrames()
        {
            // Шесть кадров через 0.05 с: dt = 0.05, лаг round(0.25 / 0.05) = 5, единственная пара (0, 5);
            // uArmL равномерно поворачивается от (0,-1,0) к (0,0,-1), между кадрами 0 и 5 угол 90°,
            // остальные кости те же → темп (π/2 / 0.25) / 8.
            var frames = new List<CanonicalFrame>();
            for (var i = 0; i < 6; i++)
            {
                var angle = (Math.PI / 2) * i / 5.0;
                var dir = new[] { 0.0, -Math.Cos(angle), -Math.Sin(angle) };
                frames.Add(Frame(i * 0.05, "uArmL", dir, 0.9, 0));
            }

            var stats = TrackStats.Compute(Track(frames.ToArray()));
            Assert.Equal(Math.PI / 2 / TrackStats.TempoLagSec / 8, stats.TempoRadPerSec, 9);
        }

        [Fact]
        public void TempoAveragesAlternatingBoneOverAllLagPairs()
        {
            // Десять кадров через 0.05 с, лаг 5: uArmL стоит на месте, uArmR чередует направления A и B
            // по чётности кадра; каждая пара (i, i+5) видит в uArmR угол между A и B,
            // ожидание считается по этому углу.
            var dirA = new[] { 0.0, -1.0, 0.0 };
            var dirB = new[] { 0.0, 0.0, -1.0 };
            var frames = new List<CanonicalFrame>();
            for (var i = 0; i < 10; i++)
            {
                frames.Add(Frame(i * 0.05, "uArmR", i % 2 == 0 ? dirA : dirB, 0.9, 0));
            }

            var stats = TrackStats.Compute(Track(frames.ToArray()));
            var expectedAngle = Vec3.Angle(
                new Vec3(dirA[0], dirA[1], dirA[2]),
                new Vec3(dirB[0], dirB[1], dirB[2]));
            Assert.Equal(expectedAngle / TrackStats.TempoLagSec / 8, stats.TempoRadPerSec, 9);
        }

        [Fact]
        public void LowPoseFractionByNearestRankH90()
        {
            // Восемь кадров на высоте 1.0 и два на 0.3: H90 по ближайшему рангу 1.0,
            // ниже порога 0.6 · H90 ровно два кадра → доля 0.2.
            var heights = new List<double>();
            var frames = new List<CanonicalFrame>();
            for (var i = 0; i < 10; i++)
            {
                var h = i < 2 ? 0.3 : 1.0;
                heights.Add(h);
                frames.Add(Frame(i * 0.5, "uArmL", new[] { 0.0, -1.0, 0.0 }, h, 0));
            }

            var sorted = new List<double>(heights);
            sorted.Sort();
            var h90 = sorted[(int)Math.Ceiling(0.9 * sorted.Count) - 1];
            var low = 0;
            foreach (var h in heights)
            {
                if (h < 0.6 * h90)
                {
                    low++;
                }
            }

            var stats = TrackStats.Compute(Track(frames.ToArray()));
            Assert.Equal(1.0, h90, 9);
            Assert.Equal((double)low / heights.Count, stats.LowPoseFrac, 9);
            Assert.Equal(0.2, stats.LowPoseFrac, 9);
        }

        [Fact]
        public void TurnsPerMinuteOnSmoothedHeadings()
        {
            // Три кадра через 0.5 с: полуокно round(0.5 / 0.5) = 1 кадр; ожидание по правилу —
            // сначала скользящее среднее по трём значениям (у краёв окно короче),
            // затем сумма модулей разностей соседних / 2π / (1/60) минуты.
            var headings = new[] { 0.0, Math.PI / 2, -Math.PI / 2 };
            var frames = new List<CanonicalFrame>();
            for (var i = 0; i < 3; i++)
            {
                frames.Add(Frame(i * 0.5, "uArmL", new[] { 0.0, -1.0, 0.0 }, 0.9, headings[i]));
            }

            var w = Math.Max(1, (int)Math.Round(TrackStats.TurnSmoothSec / 0.5));
            var smoothed = new double[3];
            for (var i = 0; i < 3; i++)
            {
                var from = Math.Max(0, i - w);
                var to = Math.Min(2, i + w);
                var sum = 0.0;
                for (var j = from; j <= to; j++)
                {
                    sum += headings[j];
                }

                smoothed[i] = sum / (to - from + 1);
            }

            var turnSum = 0.0;
            for (var i = 1; i < 3; i++)
            {
                turnSum += Math.Abs(smoothed[i] - smoothed[i - 1]);
            }

            var expected = (turnSum / (2 * Math.PI)) / (1.0 / 60);
            var stats = TrackStats.Compute(Track(frames.ToArray()));
            Assert.Equal(expected, stats.TurnsPerMin, 9);
            // Сглаживание погасило краевые скачки: осталась одна восьмая оборота за 1/60 минуты.
            Assert.Equal(7.5, stats.TurnsPerMin, 9);
        }

        [Fact]
        public void ArmsUpFraction()
        {
            // Первый кадр: uArmL вверх (y > 0); второй: обе руки вниз; третий: обе руки невалидны → 1/3.
            var track = Track(
                Frame(0.0, "uArmL", new[] { 0.0, 1.0, 0.0 }, 0.9, 0),
                Frame(0.5, "uArmL", new[] { 0.0, -1.0, 0.0 }, 0.9, 0),
                Frame(1.0, "uArmL", new[] { 0.0, -1.0, 0.0 }, 0.9, 0, validFrom: 0));
            var stats = TrackStats.Compute(track);
            Assert.Equal(1.0 / 3.0, stats.ArmsUpFrac, 9);
        }

        [Fact]
        public void ShortTrackHasZeroMetricsExceptDuration()
        {
            // Спокойный трек 0.5 с (кости и поза не меняются): все показатели, кроме длительности, нули.
            var calm = Track(
                Frame(0.0, "uArmL", new[] { 0.0, -1.0, 0.0 }, 0.9, 0),
                Frame(0.5, "uArmL", new[] { 0.0, -1.0, 0.0 }, 0.9, 0));
            var stats = TrackStats.Compute(calm);
            Assert.Equal(0.5, stats.DurationSec, 9);
            Assert.Equal(0, stats.TempoRadPerSec, 9);
            Assert.Equal(0, stats.LowPoseFrac, 9);
            Assert.Equal(0, stats.TurnsPerMin, 9);
            Assert.Equal(0, stats.ArmsUpFrac, 9);

            // Один кадр: длительность по его времени, остальное нули (пар нет).
            var single = Track(Frame(1.25, "uArmL", new[] { 0.0, -1.0, 0.0 }, 0.9, 0));
            var stats1 = TrackStats.Compute(single);
            Assert.Equal(1.25, stats1.DurationSec, 9);
            Assert.Equal(0, stats1.TempoRadPerSec, 9);
            Assert.Equal(0, stats1.LowPoseFrac, 9);
            Assert.Equal(0, stats1.TurnsPerMin, 9);
            Assert.Equal(0, stats1.ArmsUpFrac, 9);
        }

        [Fact]
        public void PairWithEqualTimestampIsSkipped()
        {
            // Пара с разностью времени <= 0 пропускается: повторный Compute конечен и совпадает.
            var track = Track(
                Frame(0.0, "uArmL", new[] { 0.0, -1.0, 0.0 }, 0.9, 0),
                Frame(0.5, "uArmL", new[] { 0.0, 0.0, -1.0 }, 0.9, 0),
                Frame(0.5, "uArmL", new[] { 0.0, 1.0, 0.0 }, 0.9, 0));
            var first = TrackStats.Compute(track);
            var second = TrackStats.Compute(track);
            Assert.Equal(Math.PI / 2 / 0.5 / 8, first.TempoRadPerSec, 9);
            Assert.False(double.IsNaN(first.TempoRadPerSec) || double.IsInfinity(first.TempoRadPerSec));
            Assert.False(double.IsNaN(second.TurnsPerMin) || double.IsInfinity(second.TurnsPerMin));
            Assert.Equal(first.TempoRadPerSec, second.TempoRadPerSec, 9);
            Assert.Equal(first.TurnsPerMin, second.TurnsPerMin, 9);
        }
    }
}

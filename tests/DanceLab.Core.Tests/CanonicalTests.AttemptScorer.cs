using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class CanonicalTests
    {
        /// <summary>Инвариант player S8: эталон против самого себя — максимум оценки и ноль ошибок.</summary>
        [Fact]
        public void SelfScoringGivesMaxScoreAndNoErrors()
        {
            var track = CanonSynth.Track(600, 60);
            var scorer = new AttemptScorer(track);
            AttemptScore last = null!;
            for (var k = 0; k <= 300; k++)
            {
                var t = k / 30.0;
                last = scorer.Update(t, CanonSynth.Motion(t));
            }

            Assert.InRange(last.Total01, 0.97, 1.0);
            Assert.InRange(last.Running01, 0.97, 1.0);
            Assert.Equal(0, last.Errors);
            Assert.Equal(1.0, last.Coverage, 12);
        }

        /// <summary>Инвариант player S7: постоянный лаг внутри окна не занижает оценку, сдвиг его находит.</summary>
        [Theory]
        [InlineData(0.2)]
        [InlineData(-0.2)]
        public void ConstantLagWithinWindowDoesNotLowerScore(double lag)
        {
            var track = CanonSynth.Track(600, 60);
            var scorer = new AttemptScorer(track);
            AttemptScore last = null!;
            for (var k = 0; k <= 300; k++)
            {
                var t = k / 30.0;
                last = scorer.Update(t, CanonSynth.Motion(t - lag));
            }

            Assert.InRange(last.ShiftSec, lag - 0.06, lag + 0.06);
            Assert.True(last.Total01 > 0.9, "Total01=" + last.Total01.ToString("0.000"));
            Assert.True(last.Running01 > 0.95, "Running01=" + last.Running01.ToString("0.000"));
            Assert.Equal(0, last.Errors);
        }

        /// <summary>Статичный эталон: все кости (0,-1,0).</summary>
        private static CanonicalTrack StaticTrack() =>
            new CanonicalTrack(60, 0.7111, new List<CanonicalFrame> { CanonSynth.Tilted(0.0) }, "static", null);

        /// <summary>
        /// Кадр подвижного эталона (T109w2): все кости плавно разворачиваются вокруг X с постоянной
        /// угловой скоростью 0.9 рад/с (52°/с — заведомо больше MotionMinRadPerSec 0.15). Постоянная
        /// скорость делает окна сглаживания игрока и эталона строго симметричными: при равных кадрах
        /// скорости равны точно и доля движения 1. У нижних validBones костей покрытие 0; extraTilt
        /// добавляет отклонение от эталона (кадр игрока, отличного от эталона).
        /// </summary>
        private static CanonicalFrame Swinging(double t, int validBones = 8, double extraTilt = 0.0)
        {
            var v = CanonSynth.RotX(new[] { 0.0, -1.0, 0.0 }, (0.9 * t) + extraTilt);
            var bones = new double[24];
            var valid = new bool[8];
            for (var i = 0; i < 8; i++)
            {
                bones[i * 3] = v[0];
                bones[(i * 3) + 1] = v[1];
                bones[(i * 3) + 2] = v[2];
                valid[i] = i < validBones;
            }

            return new CanonicalFrame(t, bones, valid, 0, 0, 0, 0, 0, 0.9, 0);
        }

        /// <summary>Подвижный эталон 60 к/с, 1 с: кости качаются в фазе (T109w2).</summary>
        private static CanonicalTrack SwingingTrack()
        {
            var list = new List<CanonicalFrame>();
            for (var k = 0; k < 60; k++)
            {
                list.Add(Swinging(k / 60.0));
            }

            return new CanonicalTrack(60, 0.7111, list, "swing", null);
        }

        [Fact]
        public void ErrorCounterCountsErrorEpisodesNotFrames()
        {
            var scorer = new AttemptScorer(StaticTrack());
            var t = 0.0;
            AttemptScore s = null!;
            for (var k = 0; k < 5; k++)
            {
                t += 1.0 / 30.0;
                s = scorer.Update(t, CanonSynth.Tilted(1.0));
            }

            // непрерывная серия выше порога — один эпизод, одна ошибка (T14/P0.3, раньше +1 на кадр)
            Assert.Equal(1, s.Errors);

            // ниже порога счёт не растёт и эпизод закрывается
            Assert.Equal(1, scorer.Update(t += 1.0 / 30.0, CanonSynth.Tilted(0.5)).Errors);

            // после хорошей позы новая серия выше порога — вторая ошибка
            for (var k = 0; k < 5; k++)
            {
                t += 1.0 / 30.0;
                s = scorer.Update(t, CanonSynth.Tilted(1.0));
            }

            Assert.Equal(2, s.Errors);

            // выше порога при покрытии ниже минимума: ошибку не добавляет и эпизод закрывает
            var low = scorer.Update(t += 1.0 / 30.0, CanonSynth.Tilted(1.0, 2));
            Assert.Equal(2, low.Errors);
            Assert.Equal(0.25, low.Coverage, 12);

            // после закрытия эпизода покрытием очередная плохая серия — третья ошибка
            var next = scorer.Update(t += 1.0 / 30.0, CanonSynth.Tilted(1.0));
            Assert.Equal(3, next.Errors);
        }

        /// <summary>T14/P0.3: две секунды плохой позы (60 кадров при 30 кадр/с) — одна ошибка, не 60.</summary>
        [Fact]
        public void SixtyBadFramesCountAsOneError()
        {
            var scorer = new AttemptScorer(StaticTrack());
            AttemptScore s = null!;
            for (var k = 1; k <= 60; k++)
            {
                s = scorer.Update(k / 30.0, CanonSynth.Tilted(1.0));
            }

            Assert.Equal(1, s.Errors);
        }

        /// <summary>T14/P0.4: 3 валидные кости ниже MinCoverageBones — кадр непокрытый: без оценки и ошибок, покрытие наружу фактическое.</summary>
        [Fact]
        public void ThreeValidBonesBelowMinCoverageGiveNoScoreOrErrors()
        {
            var scorer = new AttemptScorer(StaticTrack());
            var s = scorer.Update(1.0 / 30.0, CanonSynth.Tilted(1.0, 3));
            Assert.Equal(0, s.Errors);
            Assert.Equal(0.0, s.Total01, 12);
            Assert.Equal(0.0, s.Running01, 12);
            Assert.Equal(3.0 / 8.0, s.Coverage, 12);
        }

        /// <summary>T14/P0.4: ровно 4 валидные кости — кадр покрыт: оценка пишется, ошибка считается.</summary>
        [Fact]
        public void FourValidBonesAtMinCoverageScoreAndCountErrors()
        {
            // подвижный эталон (T109w2): кости качаются, игрок равен эталону, кроме кадра с отклонением
            var scorer = new AttemptScorer(SwingingTrack());
            scorer.Update(1.0 / 30.0, Swinging(1.0 / 30.0)); // разгон: применённый сдвиг у нуля
            var bad = scorer.Update(2.0 / 30.0, Swinging(2.0 / 30.0, 4, 1.0)); // отклонение 1 рад, 4 кости
            Assert.Equal(1, bad.Errors);

            var mid = scorer.Update(3.0 / 30.0, Swinging(3.0 / 30.0, 4));
            var mid2 = scorer.Update(4.0 / 30.0, Swinging(4.0 / 30.0, 4));
            Assert.Equal(1, mid2.Errors);
            Assert.True(mid2.Total01 > 0.3, "Total01=" + mid2.Total01.ToString("0.000"));
            Assert.Equal(0.5, mid2.Coverage, 12);
        }

        [Fact]
        public void ZeroCoverageFramesDoNotScoreOrCountErrors()
        {
            // подвижный эталон (T109w2): игрок равен эталону, первый кадр без валидных костей
            var scorer = new AttemptScorer(SwingingTrack());
            var s = scorer.Update(1.0 / 30.0, Swinging(1.0 / 30.0, 0));
            Assert.Equal(0, s.Errors);
            Assert.Equal(0.0, s.Total01, 12);
            Assert.Equal(0.0, s.Running01, 12);
            Assert.Equal(0.0, s.Coverage, 12);

            // после восстановления видимости оценка появляется (3 кости — ещё непокрыт, 8 — покрыт)
            scorer.Update(2.0 / 30.0, Swinging(2.0 / 30.0, 3));
            var s3 = scorer.Update(3.0 / 30.0, Swinging(3.0 / 30.0));
            Assert.True(s3.Total01 > 0.99);
            Assert.Equal(1.0, s3.Coverage, 12);
        }
    }
}

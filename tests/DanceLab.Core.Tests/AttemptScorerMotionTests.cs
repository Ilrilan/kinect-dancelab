using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.Core.Tests
{
    /// <summary>Оценка за движения (player/trial-scoring-motion, T109w): балл кадра умножается на долю движения.</summary>
    public class AttemptScorerMotionTests
    {
        private readonly ITestOutputHelper _output;

        public AttemptScorerMotionTests(ITestOutputHelper output)
        {
            _output = output;
        }

        // ——— фиксстуры ———

        /// <summary>Кадр стойки RitualDemo (руки вдоль тела, 8°), приведённый канонизатором.</summary>
        private static CanonicalFrame StanceFrame(double t)
        {
            var stance = Canonicalizer.ToCanonical(RitualDemo.PoseAt(0), null, 0.83);
            return new CanonicalFrame(t, stance.Bones, stance.BoneValid, stance.TorsoLeanRad, stance.TorsoTurnRad,
                stance.HeadTiltRad, stance.RootForward, stance.RootSide, stance.RootHeight, stance.HeadingRad,
                stance.TorsoRollRad, stance.TorsoBasis);
        }

        /// <summary>Эталон 60 к/с: движение CanonSynth.Motion до holdSec, дальше удержание позы движения.</summary>
        private static CanonicalTrack MovementThenHold(int frames, double holdSec)
        {
            var list = new List<CanonicalFrame>();
            for (var k = 0; k < frames; k++)
            {
                var t = k / 60.0;
                list.Add(CanonSynth.Motion(Math.Min(t, holdSec)));
            }

            return new CanonicalTrack(60, 0.7111, list, "synth-hold", null);
        }

        /// <summary>Кормит скорера кадрами игрока playerAt через 1/fps секунды seconds секунд, возвращает последний балл.</summary>
        private static AttemptScore Feed(CanonicalTrack track, Func<double, CanonicalFrame> playerAt, double seconds, ScoringParams? pars = null, double fps = 30.0)
        {
            var scorer = new AttemptScorer(track, pars);
            AttemptScore last = null!;
            var updates = (int)Math.Round(seconds * fps);
            for (var k = 0; k <= updates; k++)
            {
                last = scorer.Update(k / fps, playerAt(k / fps));
            }

            return last;
        }

        [Fact]
        public void MotionParamsHaveSpecDefaults()
        {
            var p = new ScoringParams();
            Assert.Equal(0.15, p.MotionMinRadPerSec, 10);
            Assert.Equal(2.0, p.MotionHalfDivisor, 10);
            Assert.Equal(1.0, p.MotionWeight, 10);
        }

        [Fact]
        public void MotionWeightZeroKeepsFormScoreAndOneGivesZero()
        {
            // неподвижный игрок на движущемся эталоне (T109x2): эталон 4 секунды движется,
            // затем 12 секунд держит позу стойки. MotionWeight 0 — итог равен баллу формы
            // без доли движения (больше 0,3: удержание позы, в которой игрок и так стоит,
            // форму засчитывает); MotionWeight 1 — баллы даёт только движение, а игрок
            // двигался ни разу, итог ноль. Эталон движется четверть времени — больше
            // пятой части из инварианта S22 (specs/core/scoring.md).
            var list = new List<CanonicalFrame>();
            for (var k = 0; k < 240; k++)
            {
                list.Add(CanonSynth.Motion(k / 60.0));
            }

            for (var k = 240; k < 961; k++)
            {
                list.Add(StanceFrame(k / 60.0));
            }

            var track = new CanonicalTrack(60, 0.7111, list, "synth-hold-stance", null);
            var withMotion = Feed(track, StanceFrame, 16.0, new ScoringParams { MotionWeight = 1.0 });
            var formOnly = Feed(track, StanceFrame, 16.0, new ScoringParams { MotionWeight = 0.0 });
            _output.WriteLine("mw1: Total01=" + withMotion.Total01.ToString("0.000") + " MotionShare=" + withMotion.MotionShare.ToString("0.000")
                + " | mw0: Total01=" + formOnly.Total01.ToString("0.000") + " MotionShare=" + formOnly.MotionShare.ToString("0.000"));
            Assert.Equal(0.0, withMotion.Total01, 10);
            Assert.True(formOnly.Total01 > 0.3, "Total01=" + formOnly.Total01.ToString("0.000"));
        }

        [Fact]
        public void StillPlayerOnMovingReferenceGetsNoScore()
        {
            // неподвижная стойка на эталоне, который движется все 10 секунд: баллов нет (S120)
            var track = CanonSynth.Track(600, 60);
            var s = Feed(track, StanceFrame, 10.0);
            _output.WriteLine("still/moving: Total01=" + s.Total01.ToString("0.000") + " MotionShare=" + s.MotionShare.ToString("0.000") + " Errors=" + s.Errors);
            Assert.True(s.Total01 <= 0.05, "Total01=" + s.Total01.ToString("0.000"));
            Assert.True(s.MotionShare >= 0.95, "MotionShare=" + s.MotionShare.ToString("0.000"));
        }

        [Fact]
        public void StillPlayerOnMovementThenHoldGetsNoScore()
        {
            // 4 секунды движения + 4 секунды удержания позы: неподвижный игрок не получает ничего (S121)
            var track = MovementThenHold(481, 4.0);
            var s = Feed(track, StanceFrame, 8.0);
            _output.WriteLine("still/hold: Total01=" + s.Total01.ToString("0.000") + " MotionShare=" + s.MotionShare.ToString("0.000"));
            Assert.True(s.Total01 <= 0.05, "Total01=" + s.Total01.ToString("0.000"));
        }

        [Fact]
        public void ExactPlayerGetsHoldCreditForWholeHold()
        {
            // игрок повторил движение точно и стоит в позе всё удержание: баллы удержания засчитаны
            // за всё удержание, без ограничения времени (S121, правка 18.12.2026 T109w2); итог не ниже 0,9
            var track = MovementThenHold(481, 4.0);
            var s = Feed(track, t => CanonSynth.Motion(Math.Min(t, 4.0)), 8.0);
            _output.WriteLine("exact hold: Total01=" + s.Total01.ToString("0.000") + " MotionShare=" + s.MotionShare.ToString("0.000"));
            Assert.True(s.Total01 >= 0.9, "Total01=" + s.Total01.ToString("0.000"));
        }

        [Fact]
        public void ReferenceAgainstItselfScoresAtLeast099()
        {
            // эталон, сравненный сам с собой через скорер: сглаживание скоростей у игрока и эталона
            // одинаковое, задержки между скоростями нет (правка 18.12.2026 T109w2); итог не ниже 0,99
            var track = CanonSynth.Track(600, 60);
            var s = Feed(track, t => CanonSynth.Motion(t), 10.0);
            _output.WriteLine("self: Total01=" + s.Total01.ToString("0.000") + " MotionShare=" + s.MotionShare.ToString("0.000"));
            Assert.True(s.Total01 >= 0.99, "Total01=" + s.Total01.ToString("0.000"));
        }

        [Fact]
        public void HalfSpeedPlayerScoresAboutHalfAndLessThanExact()
        {
            // игрок повторяет движение вдвое медленнее (кадры растянуты), окно сдвига 2 секунды (S120):
            // итог ниже итога точного игрока не менее чем в 1,6 раза
            var track = MovementThenHold(481, 4.0);
            var pars = new ScoringParams { ShiftWindow = 2.0 };
            var exact = Feed(track, t => CanonSynth.Motion(Math.Min(t, 4.0)), 8.0, pars);
            var slow = Feed(track, t => CanonSynth.Motion(Math.Min(t / 2.0, 4.0)), 8.0, pars);
            _output.WriteLine("slow: exact=" + exact.Total01.ToString("0.000") + " slow=" + slow.Total01.ToString("0.000") + " ratio=" + (exact.Total01 / slow.Total01).ToString("0.00") + " slowMotion=" + slow.MotionShare.ToString("0.000"));
            Assert.True(exact.Total01 >= slow.Total01 * 1.6,
                "ratio=" + (exact.Total01 / slow.Total01).ToString("0.00") + " exact=" + exact.Total01.ToString("0.000") + " slow=" + slow.Total01.ToString("0.000"));
        }

        [Fact]
        public void FasterPlayerGetsFullMotion()
        {
            // игрок движется быстрее эталона (кадры сжаты, шаг движения 1/1.1 от эталонного):
            // доля движения полная, штрафа за скорость нет — итог не ниже итога точного игрока минус 0,05 (S120)
            var track = CanonSynth.Track(600, 60);
            var exact = Feed(track, t => CanonSynth.Motion(t), 8.0);
            var fast = Feed(track, t => CanonSynth.Motion(1.1 * t), 8.0);
            _output.WriteLine("fast: exact=" + exact.Total01.ToString("0.000") + " fast=" + fast.Total01.ToString("0.000") + " MotionShare=" + fast.MotionShare.ToString("0.000"));
            Assert.True(fast.MotionShare >= 0.95, "MotionShare=" + fast.MotionShare.ToString("0.000"));
            Assert.True(fast.Total01 >= exact.Total01 - 0.05,
                "fast=" + fast.Total01.ToString("0.000") + " exact=" + exact.Total01.ToString("0.000"));
        }
    }
}

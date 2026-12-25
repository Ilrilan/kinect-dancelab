using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Canonical;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Инварианты метрики пробы на синтетических кадрах (specs/core/scoring.md, S15 и S20; T109y2):
    /// шум растущей амплитуды монотонно ухудшает результат (S15), недоворот — масштаб отклонений костей
    /// от нейтрального направления — монотонно ухудшает результат и при 0,5 строго хуже точного
    /// повторения (S20). Каждый инвариант проверяется в двух режимах: MotionWeight 1 (по умолчанию)
    /// и 0 (чистый балл формы, player/trial-scoring-motion).
    /// </summary>
    public class AttemptScorerInvariantTests
    {
        private readonly ITestOutputHelper _output;

        public AttemptScorerInvariantTests(ITestOutputHelper output)
        {
            _output = output;
        }

        // ——— синтетический эталон: рука и нога описывают плавные дуги ———

        private const double ArcFreqHz = 0.4;

        private static readonly double[] ArcAmpRad = { 2.0, 2.0, 2.0, 2.0, 1.0, 1.0, 1.0, 1.0 };

        private static readonly double[][] ArcBases =
        {
            new[] { 0.0, 0.0, 1.0 }, new[] { 0.0, 0.0, 1.0 }, new[] { 0.0, 0.0, 1.0 }, new[] { 0.0, 0.0, 1.0 },
            new[] { 0.0, -1.0, 0.0 }, new[] { 0.0, -1.0, 0.0 }, new[] { 0.0, -1.0, 0.0 }, new[] { 0.0, -1.0, 0.0 },
        };

        /// <summary>Кадр дуг: каждая кость повёрнута от нейтрального направления (bases) на угол,
        /// умноженный на scale; scale 1 — эталон, меньше 1 — недоворот (S20).</summary>
        private static CanonicalFrame ArcFrame(double t, double scale)
        {
            var bones = new double[24];
            var valid = new bool[8];
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                var angle = scale * ArcAmpRad[i] * Math.Sin((2 * Math.PI * ArcFreqHz * t) + (0.7 * i));
                var v = CanonSynth.RotX(ArcBases[i], angle);
                bones[i * 3] = v[0];
                bones[(i * 3) + 1] = v[1];
                bones[(i * 3) + 2] = v[2];
                valid[i] = true;
            }

            return new CanonicalFrame(t, bones, valid, 0, 0, 0, 0, 0, 0.9, 0);
        }

        /// <summary>Детерминированный компонент шума в [-1, 1): фиксированное зерно задано формулой
        /// от времени, номера кости и оси — без генератора со состоянием, одинаково на всех ступенях.</summary>
        private static double Hash(double t, double i, double c)
        {
            var s = Math.Sin((t * 12.9898) + (i * 78.233) + (c * 37.719)) * 43758.5453;
            return (2 * (s - Math.Floor(s))) - 1.0;
        }

        /// <summary>Кадр игрока: точный повтор эталона плюс шум направлений костей с перенормировкой;
        /// смещения одинаковы на всех ступенях, растёт только амплитуда amp (S15).</summary>
        private static CanonicalFrame NoisyArc(double t, double amp)
        {
            var f = ArcFrame(t, 1.0);
            if (amp <= 0)
            {
                return f;
            }

            var bones = new double[24];
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                var x = f.Bones[i * 3] + (amp * Hash(t, i, 0));
                var y = f.Bones[(i * 3) + 1] + (amp * Hash(t, i, 1));
                var z = f.Bones[(i * 3) + 2] + (amp * Hash(t, i, 2));
                var len = Math.Sqrt((x * x) + (y * y) + (z * z));
                bones[i * 3] = x / len;
                bones[(i * 3) + 1] = y / len;
                bones[(i * 3) + 2] = z / len;
            }

            return new CanonicalFrame(f.TSec, bones, f.BoneValid, f.TorsoLeanRad, f.TorsoTurnRad, f.HeadTiltRad,
                f.RootForward, f.RootSide, f.RootHeight, f.HeadingRad);
        }

        /// <summary>Эталон: 600 кадров дуг, 60 к/с (10 секунд) — больше 150 кадров из задачи.</summary>
        private static CanonicalTrack ArcTrack()
        {
            var list = new List<CanonicalFrame>();
            for (var k = 0; k < 600; k++)
            {
                list.Add(ArcFrame(k / 60.0, 1.0));
            }

            return new CanonicalTrack(60, 0.7111, list, "synth-invariants", null);
        }

        /// <summary>Кормит скорера кадрами игрока playerAt через 1/30 секунды 10 секунд, возвращает последний балл.</summary>
        private static AttemptScore Feed(CanonicalTrack track, Func<double, CanonicalFrame> playerAt, ScoringParams pars)
        {
            var scorer = new AttemptScorer(track, pars);
            AttemptScore last = null!;
            for (var k = 0; k <= 300; k++)
            {
                last = scorer.Update(k / 30.0, playerAt(k / 30.0));
            }

            return last;
        }

        private static string N(double v) => v.ToString("0.0000", CultureInfo.InvariantCulture);

        [Fact]
        public void NoiseMonotonicallyWorsensScore()
        {
            // S15 (specs/core/scoring.md): шум растущей амплитуды поверх эталона монотонно ухудшает
            // результат. Игрок повторяет эталон в точности; к его кадрам добавлен детерминированный
            // шум с фиксированным зерном: одинаковые кости и одинаковые смещения на всех ступенях,
            // растёт только амплитуда. Ступени: без шума, 0.25, 0.5, 1.0 рад. Рост итога на соседних
            // ступенях не больше 0,005. Проверка в двух режимах: MotionWeight 1 и 0.
            var track = ArcTrack();
            var amps = new[] { 0.0, 0.25, 0.5, 1.0 };
            foreach (var mw in new[] { 1.0, 0.0 })
            {
                var totals = new List<double>();
                foreach (var amp in amps)
                {
                    var pars = new ScoringParams { MotionWeight = mw };
                    var s = Feed(track, t => NoisyArc(t, amp), pars);
                    totals.Add(s.Total01);
                    _output.WriteLine("noise mw=" + mw.ToString("0.0", CultureInfo.InvariantCulture)
                        + " amp=" + amp.ToString("0.00", CultureInfo.InvariantCulture)
                        + ": Total01=" + N(s.Total01)
                        + " MotionShare=" + s.MotionShare.ToString("0.000", CultureInfo.InvariantCulture));
                }

                for (var k = 1; k < totals.Count; k++)
                {
                    Assert.True(totals[k] <= totals[k - 1] + 0.005,
                        "шум должен не улучшать итог: mw=" + mw.ToString("0.0", CultureInfo.InvariantCulture)
                        + " ступени " + amps[k - 1].ToString("0.00", CultureInfo.InvariantCulture) + " -> "
                        + amps[k].ToString("0.00", CultureInfo.InvariantCulture) + ": "
                        + N(totals[k - 1]) + " -> " + N(totals[k]));
                }
            }
        }

        [Fact]
        public void UnderRotationWorsensScore()
        {
            // S20 (specs/core/scoring.md): недоворот — отклонение каждой кости от нейтрального
            // направления умножено на коэффициент (ступени 1,0; 0,9; 0,7; 0,5). Итог не растёт с
            // уменьшением коэффициента (рост соседних ступеней не больше 0,005); недоворот 0,5
            // строго хуже точного повторения. Проверка в двух режимах: MotionWeight 1 и 0.
            var track = ArcTrack();
            var scales = new[] { 1.0, 0.9, 0.7, 0.5 };
            foreach (var mw in new[] { 1.0, 0.0 })
            {
                var totals = new List<double>();
                foreach (var scale in scales)
                {
                    var pars = new ScoringParams { MotionWeight = mw };
                    var s = Feed(track, t => ArcFrame(t, scale), pars);
                    totals.Add(s.Total01);
                    _output.WriteLine("under mw=" + mw.ToString("0.0", CultureInfo.InvariantCulture)
                        + " scale=" + scale.ToString("0.00", CultureInfo.InvariantCulture)
                        + ": Total01=" + N(s.Total01)
                        + " MotionShare=" + s.MotionShare.ToString("0.000", CultureInfo.InvariantCulture));
                }

                for (var k = 1; k < totals.Count; k++)
                {
                    Assert.True(totals[k] <= totals[k - 1] + 0.005,
                        "недоворот должен не улучшать итог: mw=" + mw.ToString("0.0", CultureInfo.InvariantCulture)
                        + " ступени " + scales[k - 1].ToString("0.00", CultureInfo.InvariantCulture) + " -> "
                        + scales[k].ToString("0.00", CultureInfo.InvariantCulture) + ": "
                        + N(totals[k - 1]) + " -> " + N(totals[k]));
                }

                Assert.True(totals[totals.Count - 1] < totals[0],
                    "недоворот 0,5 должен быть строго хуже точного повторения: mw="
                    + mw.ToString("0.0", CultureInfo.InvariantCulture) + ": "
                    + N(totals[totals.Count - 1]) + " против " + N(totals[0]));
            }
        }
    }
}

// T111f8ag: чистые функции порогов оценки ScoringParams.CoverageOk и ScoringParams.PoseScore01,
// перенесённые из окна (tools/player/MainWindow.Solver.cs) в ядро. Гейт покрытия (T14/P0.4):
// округлённое число валидных костей сравнения не меньше MinCoverageBones. Кривая мёртвой зоны и
// насыщения скорера (S22): 1 - clamp((clamp(mean, 0, Saturation) - DeadZone) / (Saturation - DeadZone), 0, 1).

using System;
using DanceLab.Core.Canonical;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Пороги оценки попытки на ScoringParams (specs/player/architecture.md, T111f8ag): граница
    /// гейта покрытия — ровно MinCoverageBones даёт истину, на единицу меньше — ложь; отклонение не
    /// больше мёртвой зоны — оценка 1, не меньше насыщения — 0, посередине диапазона — 0,5
    /// (линейность), отрицательное отклонение — 1; вырожденный диапазон (насыщение не больше мёртвой
    /// зоны) не даёт деления на ноль.
    /// </summary>
    public class ScoringParamsScoreTests
    {
        /// <summary>Кадр: все кости направлены (0,-1,0); валидны только кости из списка validBones.</summary>
        private static CanonicalFrame Frame(params int[] validBones)
        {
            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                bones[(i * 3) + 1] = -1.0;
                valid[i] = Array.IndexOf(validBones, i) >= 0;
            }

            return new CanonicalFrame(0.0, bones, valid, 0, 0, 0, 0, 0, 0, 0);
        }

        /// <summary>Гейт покрытия: округлённое число валидных костей ровно MinCoverageBones — истина.</summary>
        [Fact]
        public void CoverageOk_ExactThreshold_True()
        {
            var p = new ScoringParams { MinCoverageBones = 4 };
            var comparison = AttemptComparer.Compare(Frame(0, 1, 2, 3, 4, 5, 6, 7), Frame(0, 1, 2, 3));
            Assert.Equal(4, (int)Math.Round(comparison.Coverage * CanonicalFrame.BoneCount));
            Assert.True(p.CoverageOk(comparison));
        }

        /// <summary>Гейт покрытия: округлённое число валидных костей на единицу меньше — ложь.</summary>
        [Fact]
        public void CoverageOk_OneBelowThreshold_False()
        {
            var p = new ScoringParams { MinCoverageBones = 4 };
            var comparison = AttemptComparer.Compare(Frame(0, 1, 2, 3, 4, 5, 6, 7), Frame(0, 1, 2));
            Assert.Equal(3, (int)Math.Round(comparison.Coverage * CanonicalFrame.BoneCount));
            Assert.False(p.CoverageOk(comparison));
        }

        /// <summary>Отклонение не больше мёртвой зоны (граница 0,35 включительно и ниже) — оценка 1.</summary>
        [Fact]
        public void PoseScore01_AtOrBelowDeadZone_One()
        {
            var p = new ScoringParams();
            Assert.Equal(1.0, p.PoseScore01(0.35), 12);
            Assert.Equal(1.0, p.PoseScore01(0.0), 12);
        }

        /// <summary>Отклонение не меньше насыщения (граница 1,0 включительно и выше) — оценка 0.</summary>
        [Fact]
        public void PoseScore01_AtOrAboveSaturation_Zero()
        {
            var p = new ScoringParams();
            Assert.Equal(0.0, p.PoseScore01(1.0), 12);
            Assert.Equal(0.0, p.PoseScore01(2.0), 12);
        }

        /// <summary>Посередине между мёртвой зоной и насыщением — 0,5 (линейность кривой).</summary>
        [Fact]
        public void PoseScore01_MidpointBetweenDeadZoneAndSaturation_Half()
        {
            var p = new ScoringParams();
            var midpoint = (p.DeadZone + p.Saturation) / 2.0;
            Assert.Equal(0.5, p.PoseScore01(midpoint), 12);
        }

        /// <summary>Отрицательное отклонение — оценка 1: ниже мёртвой зоны кривая не опускается.</summary>
        [Fact]
        public void PoseScore01_NegativeDeviation_One()
        {
            var p = new ScoringParams();
            Assert.Equal(1.0, p.PoseScore01(-0.1), 12);
        }

        /// <summary>Вырожденный диапазон (насыщение не больше мёртвой зоны): деления на ноль нет,
        /// результат конечен. Фактическое поведение перенесённого тела: оценка 1 при любом отклонении —
        /// числитель clamp(mean, 0, Saturation) - DeadZone не превышает Saturation - DeadZone <= 0.</summary>
        [Fact]
        public void PoseScore01_DegenerateRange_NoDivisionByZero()
        {
            var equal = new ScoringParams { DeadZone = 0.5, Saturation = 0.5 };
            var less = new ScoringParams { DeadZone = 0.5, Saturation = 0.3 };
            var above = equal.PoseScore01(0.7);
            var below = equal.PoseScore01(0.2);
            Assert.False(double.IsNaN(above) || double.IsInfinity(above));
            Assert.False(double.IsNaN(below) || double.IsInfinity(below));
            Assert.Equal(1.0, above, 12);
            Assert.Equal(1.0, below, 12);
            Assert.Equal(1.0, less.PoseScore01(0.7), 12);
        }
    }
}

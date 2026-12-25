using System;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Итоговая оценка одного кадра (player/trial S5, player/trial-scoring-motion): мёртвая зона и
    /// насыщение переводят среднее отклонение в балл формы от 0 до 1, затем балл умножается на
    /// 1 − MotionWeight + MotionWeight · m. Вынесено из AttemptScorer (задача T111f8sg2), код перенесён
    /// слово в слово; тип новый, объявлен internal.
    /// </summary>
    internal static class AttemptFrameScore
    {
        /// <summary>Балл формы кадра по среднему отклонению: мёртвая зона и насыщение, оценка от 0 до 1.</summary>
        public static double FromDeviation(ScoringParams p, double meanDeviationRad)
        {
            var effective = Math.Max(0, Math.Min(meanDeviationRad, p.Saturation) - p.DeadZone);
            var span = Math.Max(p.Saturation - p.DeadZone, 1e-9);
            var score = 1.0 - (effective / span);
            return score;
        }

        /// <summary>Балл кадра: балл формы, умноженный на 1 − MotionWeight + MotionWeight · m (player/trial-scoring-motion).</summary>
        public static double ApplyMotion(ScoringParams p, double score, double motion)
        {
            return score * (1.0 - p.MotionWeight + (p.MotionWeight * motion));
        }
    }
}

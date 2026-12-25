using System;
using System.Collections.Generic;

namespace DanceLab.Core.Canonical
{
    /// <summary>Пробные пороги оценки (player/trial S5, S7; значения из брифа до натанцовки, меняются реестром оценок).</summary>
    public sealed class ScoringParams
    {
        /// <summary>Мёртвая зона среднего отклонения, радиан: меньше — оценка максимальная.</summary>
        public double DeadZone { get; set; } = 0.35;

        /// <summary>Насыщение, радиан: среднее отклонение от него и больше даёт нулевую оценку.</summary>
        public double Saturation { get; set; } = 1.0;

        /// <summary>Порог грубой ошибки по среднему отклонению (без мёртвой зоны), радиан.</summary>
        public double ErrorThreshold { get; set; } = 0.8;

        /// <summary>Полуширина окна поиска временного сдвига, секунды.</summary>
        public double ShiftWindow { get; set; } = 0.35;

        /// <summary>Максимальная скорость изменения применённого сдвига, секунды за секунду.</summary>
        public double ShiftRate { get; set; } = 0.1;

        /// <summary>Окно бегущего процента, секунды.</summary>
        public double RunningWindow { get; set; } = 3.0;

        /// <summary>Минимальное число костей в сравнении для оценки и счётчика ошибок (T14/P0.4): ниже кадр непокрыт, как при Coverage 0.</summary>
        public int MinCoverageBones { get; set; } = 4;

        /// <summary>Эталон движется: средняя по костям угловая скорость больше (player/trial-scoring-motion; на глаз).</summary>
        public double MotionMinRadPerSec { get; set; } = 0.15;

        /// <summary>Игрок двигался вместе с эталоном, если его скорость не меньше эталонной, делённой на это (на глаз).</summary>
        public double MotionHalfDivisor { get; set; } = 2.0;

        /// <summary>Вес доли движения в балле кадра (player/trial-scoring-motion): 1 — доля движения
        /// применяется; 0 — балл кадра равен баллу формы без доли (измерение --scan-still и отладка, T109x2).</summary>
        public double MotionWeight { get; set; } = 1.0;

        /// <summary>Гейт покрытия (T14/P0.4): валидных костей в сравнении не меньше MinCoverageBones.</summary>
        public bool CoverageOk(AttemptComparison comparison) =>
            (int)Math.Round(comparison.Coverage * CanonicalFrame.BoneCount) >= MinCoverageBones;

        /// <summary>Кривая мёртвой зоны/насыщения скорера (ScoringParams) на одном среднем отклонении:
        /// 1 - clamp((clamp(mean, 0, Saturation) - DeadZone) / (Saturation - DeadZone), 0, 1) (S22).</summary>
        public double PoseScore01(double meanDevRad)
        {
            var dead = DeadZone;
            var sat = Saturation;
            var span = Math.Max(sat - dead, 1e-9);
            var clamped = Math.Max(0.0, Math.Min(meanDevRad, sat));
            var x = Math.Max(0.0, Math.Min((clamped - dead) / span, 1.0));
            return 1.0 - x;
        }
    }
}

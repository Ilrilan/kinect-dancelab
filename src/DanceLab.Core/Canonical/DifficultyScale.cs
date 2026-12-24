using System;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Шкала сложности: опорные числа (при показателе, равном опорному, столбик полон) и веса
    /// столбиков в порядке темп, низкие позы, повороты, руки вверх (specs/player/trial-pre-game.md, S65, T66).
    /// Вынесена из TrackStats.cs задачей T111f8sb6.
    /// </summary>
    public sealed class DifficultyScale
    {
        /// <summary>Опорный темп, рад в секунду.</summary>
        public double TempoRef { get; }

        /// <summary>Опорная доля низких поз.</summary>
        public double LowPoseRef { get; }

        /// <summary>Опорные обороты в минуту.</summary>
        public double TurnsRef { get; }

        /// <summary>Опорная доля кадров с руками вверх.</summary>
        public double ArmsUpRef { get; }

        /// <summary>Веса столбиков; ровно четыре; копия массива из конструктора.</summary>
        public double[] Weights { get; }

        /// <summary>Опорные числа и копия массива весов; весов не ровно четыре — ArgumentException.</summary>
        public DifficultyScale(double tempoRef, double lowPoseRef, double turnsRef, double armsUpRef, double[] weights)
        {
            if (weights == null || weights.Length != 4)
            {
                throw new ArgumentException("Ожидается массив весов из четырёх элементов.", nameof(weights));
            }

            TempoRef = tempoRef;
            LowPoseRef = lowPoseRef;
            TurnsRef = turnsRef;
            ArmsUpRef = armsUpRef;
            Weights = (double[])weights.Clone();
        }

        /// <summary>
        /// Оценка 0..1: сумма weights[i] · min(1, показатель[i] / опорное[i]); опорное число
        /// не положительно — доля считается равной 1; результат зажат в 0..1, NaN считается нулём
        /// (specs/player/trial-pre-game.md, S65, T66).
        /// </summary>
        public double Score(TrackStats stats)
        {
            if (stats == null)
            {
                throw new ArgumentNullException(nameof(stats));
            }

            var f0 = Fraction(0, stats.TempoRadPerSec);
            var f1 = Fraction(1, stats.LowPoseFrac);
            var f2 = Fraction(2, stats.TurnsPerMin);
            var f3 = Fraction(3, stats.ArmsUpFrac);

            var sum = (Weights[0] * f0) + (Weights[1] * f1) + (Weights[2] * f2) + (Weights[3] * f3);
            if (double.IsNaN(sum))
            {
                return 0.0;
            }

            return Math.Max(0.0, Math.Min(1.0, sum));
        }

        /// <summary>
        /// Отношение показателя к опорному числу, зажатое сверху единицей (specs/player/trial-labels.md,
        /// раздел 4): та же дробь, из которой сложены столбики и звёзды. metric 0 — темп, 1 — низкие
        /// позы, 2 — повороты, 3 — руки выше плеч; опорное число не положительно — 1; NaN показателя — 0;
        /// stats null — ArgumentNullException, metric вне 0..3 — ArgumentOutOfRangeException.
        /// </summary>
        public double Ratio(TrackStats stats, int metric)
        {
            if (stats == null)
            {
                throw new ArgumentNullException(nameof(stats));
            }

            if (metric < 0 || metric > 3)
            {
                throw new ArgumentOutOfRangeException(nameof(metric), "Ожидается показатель 0..3: темп, низкие позы, повороты, руки выше плеч.");
            }

            var value = metric == 0 ? stats.TempoRadPerSec
                : metric == 1 ? stats.LowPoseFrac
                : metric == 2 ? stats.TurnsPerMin
                : stats.ArmsUpFrac;
            var fraction = Fraction(metric, value);
            return double.IsNaN(fraction) ? 0.0 : fraction;
        }

        /// <summary>
        /// Уровень показателя для слов карточки (specs/player/trial-labels.md, раздел 4):
        /// отношение меньше 0,5 — Low, меньше 0,9 — Mid, иначе High.
        /// </summary>
        public MetricLevel Level(TrackStats stats, int metric)
        {
            var ratio = Ratio(stats, metric);
            return ratio < 0.5 ? MetricLevel.Low : ratio < 0.9 ? MetricLevel.Mid : MetricLevel.High;
        }

        /// <summary>
        /// Доля показателя для оценки и отношения: опорное число не положительно — 1, иначе
        /// показатель на опорное, зажат сверху единицей (NaN проходит насквозь — Score считает
        /// сумму и возвращает 0, Ratio сам заменяет NaN на 0) (S65, T66).
        /// </summary>
        private double Fraction(int metric, double value)
        {
            double reference = metric == 0 ? TempoRef : metric == 1 ? LowPoseRef : metric == 2 ? TurnsRef : ArmsUpRef;
            return reference > 0 ? Math.Min(1.0, value / reference) : 1.0;
        }

        /// <summary>Шкала по умолчанию: опорные числа и веса из спеки (набор из 60 записей, 2026-12-15).</summary>
        public static DifficultyScale Default { get; } =
            new DifficultyScale(2.61, 0.125, 9.6, 0.35, new[] { 0.30, 0.25, 0.15, 0.30 });
    }
}

using System;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Объективные показатели эталонного трека (specs/player/trial-pre-game.md, S65, T64):
    /// длительность, темп по углам костей, доля низких поз, повороты в минуту, доля кадров с руками вверх.
    /// Итоговые величины и звёзды (Difficulty); расчёт по кадрам — TrackStatsCompute,
    /// шкала сложности — DifficultyScale (specs/player/trial-pre-game.md, S65, T66).
    /// </summary>
    public sealed class TrackStats
    {
        /// <summary>Расстояние между кадрами пары для темпа, секунды.</summary>
        public const double TempoLagSec = 0.25;

        /// <summary>Полуокно сглаживания направления взгляда, секунды.</summary>
        public const double TurnSmoothSec = 0.5;

        /// <summary>Готовые значения, для шкалы и отображения.</summary>
        public TrackStats(double durationSec, double tempoRadPerSec, double lowPoseFrac, double turnsPerMin, double armsUpFrac)
        {
            DurationSec = durationSec;
            TempoRadPerSec = tempoRadPerSec;
            LowPoseFrac = lowPoseFrac;
            TurnsPerMin = turnsPerMin;
            ArmsUpFrac = armsUpFrac;
        }

        /// <summary>Время последнего кадра эталона; кадров нет — 0.</summary>
        public double DurationSec { get; }

        /// <summary>Темп: угловая скорость костей на парах кадров через TempoLagSec, рад в секунду.</summary>
        public double TempoRadPerSec { get; }

        /// <summary>Доля кадров с корнем ниже 0.6 · H90.</summary>
        public double LowPoseFrac { get; }

        /// <summary>Обороты в минуту: сумма |Δ сглаженного направления взгляда| / 2π.</summary>
        public double TurnsPerMin { get; }

        /// <summary>Доля кадров, где плечо хотя бы одной руки направлено вверх.</summary>
        public double ArmsUpFrac { get; }

        /// <summary>
        /// Звёзды 1..5: 1 + round(4 · score), округление Math.Round к ближайшему чётному
        /// на половине (specs/player/trial-pre-game.md, S65, T66).
        /// </summary>
        public int Difficulty(DifficultyScale scale)
        {
            if (scale == null)
            {
                throw new ArgumentNullException(nameof(scale));
            }

            var stars = 1 + (int)Math.Round(4.0 * scale.Score(this));
            return Math.Max(1, Math.Min(5, stars));
        }

        /// <summary>Считает показатели по кадрам трека (правила в specs/player/trial-pre-game.md, S65).</summary>
        public static TrackStats Compute(CanonicalTrack track)
        {
            if (track == null)
            {
                throw new ArgumentNullException(nameof(track));
            }

            return TrackStatsCompute.Compute(track.Frames);
        }
    }
}

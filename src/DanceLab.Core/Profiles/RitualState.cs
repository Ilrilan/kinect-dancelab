namespace DanceLab.Core.Profiles
{
    /// <summary>Состояние ритуала на одном кадре (specs/player/trial-pre-game.md, S63, T67).</summary>
    public sealed class RitualState
    {
        public RitualState(RitualPhase phase, int count, double progress01, BodyMeasures? measures, double? shoulderElevDeg, bool fullyVisible)
        {
            Phase = phase;
            Count = count;
            Progress01 = progress01;
            Measures = measures;
            ShoulderElevDeg = shoulderElevDeg;
            FullyVisible = fullyVisible;
        }

        public RitualPhase Phase { get; }

        /// <summary>Число засчитанных счётов: 1 «в стороны», 2 «вверх», 3 «вниз», иначе 0.</summary>
        public int Count { get; }

        /// <summary>Доля удержания текущей фазы (в Settle доля SettleSec), 0..1.</summary>
        public double Progress01 { get; }

        /// <summary>Мерки: в Done медиана удержания «в стороны» (при отказе стойки), в TimedOut медиана стойки, иначе null.</summary>
        public BodyMeasures? Measures { get; }

        /// <summary>Медиана угла удержания «вверх», заполнено только в Done при наличии образцов.</summary>
        public double? ShoulderElevDeg { get; }

        /// <summary>Голова и обе лодыжки на месте и не с происхождением Invalid.</summary>
        public bool FullyVisible { get; }
    }
}

namespace DanceLab.Core.Profiles
{
    /// <summary>Фаза ритуала знакомства (specs/player/trial-pre-game.md, S59, S63, T67).</summary>
    public enum RitualPhase
    {
        /// <summary>Человека нет или ритуал ещё не начат.</summary>
        Waiting,

        /// <summary>Стойка с руками вдоль тела.</summary>
        Settle,

        /// <summary>Первый счёт: руки в стороны.</summary>
        ArmsOut,

        /// <summary>Второй счёт: руки вверх.</summary>
        ArmsUp,

        /// <summary>Третий счёт: руки вниз.</summary>
        ArmsDown,

        /// <summary>Ритуал завершён, состояние держится до Reset.</summary>
        Done,

        /// <summary>Таймаут без завершения, состояние держится до Reset.</summary>
        TimedOut,
    }
}

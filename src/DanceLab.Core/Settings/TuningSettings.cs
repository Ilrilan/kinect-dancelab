using System;
using System.Globalization;

namespace DanceLab.Core.Settings
{
    /// <summary>
    /// Настройка игры: время удержания позы и жеста (specs/player/trial-settings.md, Contract,
    /// раздел «Ядро»). Одно значение на все удержания игры; <see cref="HoldSec"/> всегда в
    /// границах MinHoldSec..MaxHoldSec. Единственное число умолчания — DefaultHoldSec (S5).
    /// </summary>
    public sealed class TuningSettings
    {
        /// <summary>Удержание по умолчанию, секунды: единственное число умолчания в коде (S5; выбор владельца 20.12.2026).</summary>
        public const double DefaultHoldSec = 2.5;

        /// <summary>Нижняя граница настройки, секунды (на глаз).</summary>
        public const double MinHoldSec = 1.0;

        /// <summary>Верхняя граница настройки, секунды (на глаз).</summary>
        public const double MaxHoldSec = 6.0;

        /// <summary>Шаг кнопок «−»/«+», секунды (на глаз).</summary>
        public const double HoldStepSec = 0.5;

        /// <summary>Время удержания позы и жеста, секунды; всегда в границах MinHoldSec..MaxHoldSec.</summary>
        public double HoldSec { get; }

        /// <summary>Умолчание: DefaultHoldSec.</summary>
        public static TuningSettings Default { get; } = new TuningSettings(DefaultHoldSec);

        /// <summary>Значение вне границ прижимается к ближайшей границе; NaN даёт умолчание.</summary>
        public TuningSettings(double holdSec)
        {
            HoldSec = double.IsNaN(holdSec)
                ? DefaultHoldSec
                : Math.Max(MinHoldSec, Math.Min(MaxHoldSec, holdSec));
        }

        /// <summary>Копия с другим удержанием; границы держит конструктор.</summary>
        public TuningSettings WithHoldSec(double holdSec)
        {
            return new TuningSettings(holdSec);
        }

        /// <summary>Копия со сдвигом на steps шагов по HoldStepSec; выход за границу остаётся на границе, steps 0 — то же значение.</summary>
        public TuningSettings StepHold(int steps)
        {
            return new TuningSettings(HoldSec + (steps * HoldStepSec));
        }

        /// <summary>Число секунд со словом «секунда» по-русски (specs/player/trial-settings.md,
        /// подпись экрана настроек и счёт обучения, T110ae4): целое 1 — «1 секунду», целые 2..4 —
        /// «N секунды», целые 5 и больше — «N секунд», дробное — «N,N секунды» (запятая, один
        /// знак). Числа в инвариантной культуре.</summary>
        public static string HoldWords(double holdSec)
        {
            if (holdSec == Math.Floor(holdSec))
            {
                var whole = (int)holdSec;
                var word = whole == 1 ? "секунду" : whole >= 2 && whole <= 4 ? "секунды" : "секунд";
                return whole.ToString(CultureInfo.InvariantCulture) + " " + word;
            }

            return holdSec.ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',') + " секунды";
        }
    }
}

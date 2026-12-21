using System;
using System.Globalization;

namespace DanceLab.Core.Settings
{
    /// <summary>
    /// Настройка игры: время удержания позы и жеста (specs/player/trial-settings.md, Contract,
    /// раздел «Ядро») и включатели способов подтверждения (specs/player/
    /// trial-gesture-menu-confirmation.md, S156, T156). <see cref="HoldSec"/> всегда в границах
    /// MinHoldSec..MaxHoldSec; шесть логических полей (Nod, Shake, SideArm, Foot, CursorHold,
    /// Voice) по умолчанию включены. Единственное число умолчания — DefaultHoldSec (S5).
    /// Правило сохранения живёт здесь: <see cref="HasConfirmMethod"/> — включён хотя бы один
    /// способ сказать «да» (кивок, вторая рука, удержание курсора, нога, голос).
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

        /// <summary>Кивок — способ сказать «да» (S156); по умолчанию включён.</summary>
        public bool Nod { get; }

        /// <summary>Покачивание головой — способ сказать «нет»; по умолчанию включён (S156).</summary>
        public bool Shake { get; }

        /// <summary>Вторая рука в сторону — способ сказать «да» (S156); по умолчанию включён.</summary>
        public bool SideArm { get; }

        /// <summary>Нога — способ сказать «да» (правая) и «нет» (левая); по умолчанию включена (S156).</summary>
        public bool Foot { get; }

        /// <summary>Удержание курсора — способ сказать «да» (S156); по умолчанию включён.</summary>
        public bool CursorHold { get; }

        /// <summary>Голосовые команды — способ сказать «да» и «нет» (S156); по умолчанию включён.</summary>
        public bool Voice { get; }

        /// <summary>Включён хотя бы один способ сказать «да» — кивок, вторая рука, удержание
        /// курсора, нога или голос (S156): единственное правило сохранения, покачивание («нет»)
        /// в него не входит. Ложь — настройки с таким набором не сохраняются.</summary>
        public bool HasConfirmMethod => Nod || SideArm || CursorHold || Foot || Voice;

        /// <summary>Умолчание: DefaultHoldSec, все способы включены.</summary>
        public static TuningSettings Default { get; } = new TuningSettings(DefaultHoldSec);

        /// <summary>Значение вне границ прижимается к ближайшей границе; NaN даёт умолчание.
        /// Включатели способов по умолчанию включены (S156).</summary>
        public TuningSettings(double holdSec)
            : this(holdSec, true, true, true, true, true, true)
        {
        }

        /// <summary>Полный конструктор: чтение файла (TuningStore) и проверки таблицы
        /// HasConfirmMethod; пропущенные включатели включены.</summary>
        public TuningSettings(double holdSec, bool nod, bool shake, bool sideArm, bool foot, bool cursorHold, bool voice)
        {
            HoldSec = double.IsNaN(holdSec)
                ? DefaultHoldSec
                : Math.Max(MinHoldSec, Math.Min(MaxHoldSec, holdSec));
            Nod = nod;
            Shake = shake;
            SideArm = sideArm;
            Foot = foot;
            CursorHold = cursorHold;
            Voice = voice;
        }

        /// <summary>Копия с другим удержанием; границы держит конструктор, включатели переносятся (S156).</summary>
        public TuningSettings WithHoldSec(double holdSec)
        {
            return new TuningSettings(holdSec, Nod, Shake, SideArm, Foot, CursorHold, Voice);
        }

        /// <summary>Копия со сдвигом на steps шагов по HoldStepSec; выход за границу остаётся на границе, steps 0 — то же значение.</summary>
        public TuningSettings StepHold(int steps)
        {
            return WithHoldSec(HoldSec + (steps * HoldStepSec));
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

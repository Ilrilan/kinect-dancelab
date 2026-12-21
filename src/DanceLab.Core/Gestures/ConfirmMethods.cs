namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Маска включённых способов подтверждения (specs/player/trial-gesture-menu-confirmation.md,
    /// S156, T156): пять логических свойств — кивок, покачивание, вторая рука, нога, удержание
    /// курсора. Один тип для контроллера жестов (GestureController.Methods) и для проверок;
    /// окно — единственный писатель — собирает маску из TuningSettings при старте и в
    /// ApplyTuning. Выключенный способ не даёт ни нажатия, ни события, ни строки ввода.
    /// </summary>
    public sealed class ConfirmMethods
    {
        /// <summary>Кивок: «да» с наведённой целью и без неё (FreeNod).</summary>
        public bool Nod { get; set; }

        /// <summary>Покачивание головой: «нет, назад».</summary>
        public bool Shake { get; set; }

        /// <summary>Вторая рука в сторону: «да».</summary>
        public bool SideArm { get; set; }

        /// <summary>Нога: правая — «да», левая — «нет».</summary>
        public bool Foot { get; set; }

        /// <summary>Удержание курсора на цели: «да» (S154).</summary>
        public bool CursorHold { get; set; }

        /// <summary>Все способы включены: умолчание контроллера и раздачи до чтения настройки.</summary>
        public static ConfirmMethods All { get; } = new ConfirmMethods
        {
            Nod = true,
            Shake = true,
            SideArm = true,
            Foot = true,
            CursorHold = true
        };

        /// <summary>Новая маска с теми же включателями (окно и проверки строят копии, общий
        /// экземпляр <see cref="All"/> не меняют).</summary>
        public ConfirmMethods Clone()
        {
            return new ConfirmMethods
            {
                Nod = Nod,
                Shake = Shake,
                SideArm = SideArm,
                Foot = Foot,
                CursorHold = CursorHold
            };
        }
    }
}

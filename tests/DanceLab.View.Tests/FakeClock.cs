using System;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    /// <summary>Общая подкладка часов (T112s-a9): фиксированный момент, двигает его только тест.
    /// Собирает прежние формы подстановки: ClockTests.FakeClock (T112s-a6, перенесена сюда) и
    /// часы якоря из GhostCanvasAnchorResetTests.Helpers (имена Utc, Now, AdvanceSec сохранены).
    /// Одноимённые подкладки Func&lt;double&gt; Seconds в SessionJournalTests.Helpers и
    /// GestureControllerJournalTests часами IClock не являются и остаются на месте.</summary>
    internal sealed class FakeClock : IClock
    {
        private DateTime utc;

        internal FakeClock(DateTime startUtc)
        {
            utc = startUtc;
        }

        /// <summary>Момент по умолчанию прежней подкладки часов якоря (GhostCanvasAnchorResetTests).</summary>
        internal FakeClock() : this(new DateTime(2026, 12, 19, 12, 0, 0, DateTimeKind.Utc))
        {
        }

        public DateTime UtcNow => utc;

        /// <summary>Момент как метод: прежняя форма Func&lt;DateTime&gt; у часов якоря.</summary>
        internal DateTime Now() => utc;

        /// <summary>Момент: прежнее имя свойства подкладки часов якоря.</summary>
        internal DateTime Utc => utc;

        internal void AdvanceSeconds(double seconds)
        {
            utc = utc.AddSeconds(seconds);
        }

        /// <summary>Двигает время: прежнее имя метода подкладки часов якоря.</summary>
        internal void AdvanceSec(double seconds) => AdvanceSeconds(seconds);
    }
}

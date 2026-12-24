// <summary>
// Правила рекомендаций (specs/player/trial-history.md, разделы 4 и 8): каждое правило —
// своей фикстурой с буквальным ожидаемым списком; приоритет правил, запрет танца,
// танцеванного сегодня, отсутствие следующей ступени, отсечение четвёртого варианта.
// </summary>

using System;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Общие помощники тестов рекомендаций (выделены из RecommendationsTests.cs при дроблении, T111f8u5): тестовая дата, построители связок и попыток, буквальная сверка одного варианта.
    /// </summary>
    internal static class RecommendationsHelpers
    {
        /// <summary>Сегодня в тестах — 17.12.2026 (местная дата параметром, время машины не участвует).</summary>
        internal static readonly DateTime TodayLocal = new DateTime(2026, 12, 17);

        /// <summary>Полдень местного дня минус заданное число дней, в UTC: ToLocalTime даёт тот же полдень.</summary>
        internal static DateTime UtcDaysAgo(int days)
        {
            return new DateTime(2026, 12, 17, 12, 0, 0, DateTimeKind.Local).AddDays(-days).ToUniversalTime();
        }

        /// <summary>Базовая связка стиля с номером по умолчанию «3»; полный танец — full: true, номер пустой.</summary>
        internal static DanceRef D(string seq, string genreCode, string genreName, bool advanced = false,
            bool full = false, string typeNo = "3", string title = "Название")
        {
            return new DanceRef(seq, genreCode, genreName, advanced, full, typeNo, 120.0, title);
        }

        /// <summary>Оконченная попытка танца: итог переменный, число ошибок — параметром, остальное — постоянное.</summary>
        internal static TrialAttempt A(string seq, DateTime t, double total, int errors = 1, bool done = true)
        {
            return new TrialAttempt(t, seq, "LO", "basic", "3", "Название", total, errors, 0.8, 120.0, 1.0, done);
        }

        /// <summary>Буквальная сверка одного варианта.</summary>
        internal static void AssertPick(Recommendation pick, string seq, RecommendationReason reason,
            double lastTotal01, int attempts)
        {
            Assert.Equal(seq, pick.Seq);
            Assert.Equal(reason, pick.Reason);
            Assert.Equal(lastTotal01, pick.LastTotal01);
            Assert.Equal(attempts, pick.Attempts);
        }
    }
}
// <summary>
// Правила рекомендаций (specs/player/trial-history.md, разделы 4 и 8): каждое правило —
// своей фикстурой с буквальным ожидаемым списком; приоритет правил, запрет танца,
// танцеванного сегодня, отсутствие следующей ступени, отсечение четвёртого варианта.
// </summary>


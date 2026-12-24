using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;
using static DanceLab.Core.Tests.RecommendationsHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Правила 1 и 2 (specs/player/trial-history.md, разделы 4 и 8): две попытки с ростом ниже цели по величине прогресса, давний низкий результат по возрасту давности без свежего танца; танец, подходящий под оба правила, встречается один раз с причиной Progress. Выделено из RecommendationsTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class RecommendationsRule12Tests
    {
        /// <summary>Правило 1: две попытки с ростом ниже цели — по величине прогресса, по убыванию.</summary>
        [Fact]
        public void Rule1_Progress_OrderByProgressDesc()
        {
            var catalog = new[]
            {
                D("b3", "LO", "Локинг"),
                D("b1", "LO", "Локинг", typeNo: "1")
            };
            var history = new[]
            {
                A("b1", UtcDaysAgo(7), 0.40),
                A("b1", UtcDaysAgo(5), 0.44),
                A("b3", UtcDaysAgo(7), 0.55),
                A("b3", UtcDaysAgo(5), 0.70)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Equal(2, picks.Count);
            AssertPick(picks[0], "b3", RecommendationReason.Progress, 0.70, 2);
            AssertPick(picks[1], "b1", RecommendationReason.Progress, 0.44, 2);
        }

        /// <summary>Правило 2: лучшая ниже цели, последняя попытка семь дней назад и раньше; свежий танец не входит.</summary>
        [Fact]
        public void Rule2_Stale_OldestFirst_FreshExcluded()
        {
            var catalog = new[]
            {
                D("s1", "LO", "Локинг"),
                D("s2", "LO", "Локинг"),
                D("s3", "LO", "Локинг"),
                D("fresh", "LO", "Локинг")
            };
            // Пары попыток убывающие, чтобы правила 1 (рост) ни один танец не забрал.
            var history = new[]
            {
                A("s1", UtcDaysAgo(16), 0.50),
                A("s2", UtcDaysAgo(14), 0.57),
                A("s2", UtcDaysAgo(13), 0.55),
                A("s3", UtcDaysAgo(11), 0.65),
                A("s3", UtcDaysAgo(8), 0.60),
                A("fresh", UtcDaysAgo(2), 0.50)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Equal(3, picks.Count);
            AssertPick(picks[0], "s1", RecommendationReason.Stale, 0.50, 1);
            AssertPick(picks[1], "s2", RecommendationReason.Stale, 0.55, 2);
            AssertPick(picks[2], "s3", RecommendationReason.Stale, 0.60, 2);
        }

        /// <summary>
        /// Приоритет: танец, подходящий и под правило 1, и под правило 2, встречается один раз
        /// с причиной Progress и стоит раньше танца чистого правила 2.
        /// </summary>
        [Fact]
        public void Priority_Rule1BeatsRule2_SingleEntry()
        {
            var catalog = new[]
            {
                D("d1", "LO", "Локинг"),
                D("d2", "LO", "Локинг")
            };
            var history = new[]
            {
                A("d1", UtcDaysAgo(16), 0.40),
                A("d1", UtcDaysAgo(14), 0.44),
                A("d2", UtcDaysAgo(8), 0.50)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Equal(2, picks.Count);
            AssertPick(picks[0], "d1", RecommendationReason.Progress, 0.44, 2);
            AssertPick(picks[1], "d2", RecommendationReason.Stale, 0.50, 1);
        }
    }
}

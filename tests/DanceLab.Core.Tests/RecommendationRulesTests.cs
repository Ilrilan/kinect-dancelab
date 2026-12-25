using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Правила рекомендаций (T111f8sb3, RecommendationRules): сборка переносит пустые входы,
    /// порядок правил по приоритету (Progress, Stale, NewStyle) и отсечение до трёх вариантов.
    /// Поведение самих правил покрыто RecommendationsTests.
    /// </summary>
    public class RecommendationRulesTests
    {
        /// <summary>Сегодня в тестах — 17.12.2026 (местная дата параметром, время машины не участвует).</summary>
        private static readonly DateTime TodayLocal = new DateTime(2026, 12, 17);

        /// <summary>Полдень местного дня минус заданное число дней, в UTC: ToLocalTime даёт тот же полдень.</summary>
        private static DateTime UtcDaysAgo(int days)
        {
            return new DateTime(2026, 12, 17, 12, 0, 0, DateTimeKind.Local).AddDays(-days).ToUniversalTime();
        }

        /// <summary>Базовая связка стиля с номером по умолчанию «3».</summary>
        private static DanceRef D(string seq, string genreCode)
        {
            return new DanceRef(seq, genreCode, "Стиль", false, false, "3", 120.0, "Название");
        }

        /// <summary>Оконченная попытка танца: итог переменный, стиль — постоянный LO.</summary>
        private static AttemptRecord A(string seq, DateTime t, double total)
        {
            return new AttemptRecord(t, seq, "LO", "basic", "3", "Название", total, 1, 0.8, 120.0, 1.0, true);
        }

        [Fact]
        public void Build_NullHistoryAndNullCatalog_EmptyList()
        {
            var picks = RecommendationRules.Build(null!, null!, TodayLocal);

            Assert.Empty(picks);
        }

        [Fact]
        public void Build_RulesInPriorityOrder()
        {
            var catalog = new List<DanceRef> { D("p", "LO"), D("s", "LO"), D("n", "JB") };
            var history = new List<AttemptRecord>
            {
                A("p", UtcDaysAgo(5), 0.40),
                A("p", UtcDaysAgo(3), 0.44),
                A("s", UtcDaysAgo(10), 0.30)
            };

            var picks = RecommendationRules.Build(history, catalog, TodayLocal);

            Assert.Equal(3, picks.Count);
            Assert.Equal(RecommendationReason.Progress, picks[0].Reason);
            Assert.Equal(RecommendationReason.Stale, picks[1].Reason);
            Assert.Equal(RecommendationReason.NewStyle, picks[2].Reason);
        }

        [Fact]
        public void Build_TrimsToThreeVariants()
        {
            var catalog = new List<DanceRef>
            {
                D("lo", "LO"),
                D("jb", "JB"),
                D("hi", "HI"),
                D("po", "PO")
            };

            var picks = RecommendationRules.Build(new List<AttemptRecord>(), catalog, TodayLocal);

            Assert.Equal(3, picks.Count);
            Assert.Equal("lo", picks[0].Seq);
            Assert.Equal("jb", picks[1].Seq);
            Assert.Equal("hi", picks[2].Seq);
        }
    }
}

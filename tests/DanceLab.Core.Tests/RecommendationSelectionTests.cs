using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Отбор и поиск вариантов рекомендаций (T111f8sb3, RecommendationSelection): первый
    /// подходящий танец каталога, базовая связка по стилю и номеру, местная дата попытки,
    /// добавление годного варианта с числами и отказы (пустой вариант, повтор, попытка сегодня).
    /// </summary>
    public class RecommendationSelectionTests
    {
        /// <summary>Сегодня в тестах — 17.12.2026 (местная дата параметром, время машины не участвует).</summary>
        private static readonly DateTime TodayLocal = new DateTime(2026, 12, 17);

        /// <summary>Полдень местного дня минус заданное число дней, в UTC: ToLocalTime даёт тот же полдень.</summary>
        private static DateTime UtcDaysAgo(int days)
        {
            return new DateTime(2026, 12, 17, 12, 0, 0, DateTimeKind.Local).AddDays(-days).ToUniversalTime();
        }

        /// <summary>Базовая связка стиля по умолчанию; уровень меняется флагами.</summary>
        private static DanceRef D(string seq, string genreCode = "LO", bool advanced = false,
            bool full = false, string typeNo = "3")
        {
            return new DanceRef(seq, genreCode, "Стиль", advanced, full, typeNo, 120.0, "Название");
        }

        /// <summary>Оконченная попытка танца: итог переменный, стиль — постоянный LO.</summary>
        private static AttemptRecord A(string seq, DateTime t, double total = 0.5)
        {
            return new AttemptRecord(t, seq, "LO", "basic", "3", "Название", total, 1, 0.8, 120.0, 1.0, true);
        }

        [Fact]
        public void FindFirst_FirstMatchOrNull()
        {
            var dances = new List<DanceRef> { D("a", "JB"), D("b", "LO"), D("c", "LO") };

            Assert.Equal("b", RecommendationSelection.FindFirst(dances, d => d.GenreCode == "LO")!.Seq);
            Assert.Null(RecommendationSelection.FindFirst(dances, d => d.GenreCode == "XX"));
        }

        [Fact]
        public void BasicLink_SameStyleAndNumber_BasicOnly()
        {
            var dances = new List<DanceRef>
            {
                D("adv", advanced: true),
                D("ful", full: true, typeNo: ""),
                D("a3", "JB"),
                D("b3")
            };

            Assert.Equal("b3", RecommendationSelection.BasicLink(dances, "LO", "3")!.Seq);
            Assert.Null(RecommendationSelection.BasicLink(dances, "XX", "3"));
        }

        [Fact]
        public void HasFinishedOn_TrueOnlyOnSameLocalDate()
        {
            var todayAttempt = new Dictionary<string, List<AttemptRecord>>
            {
                ["a"] = new List<AttemptRecord> { A("a", UtcDaysAgo(0)), A("a", UtcDaysAgo(2)) }
            };
            var yesterdayOnly = new Dictionary<string, List<AttemptRecord>>
            {
                ["b"] = new List<AttemptRecord> { A("b", UtcDaysAgo(1)) }
            };

            Assert.True(RecommendationSelection.HasFinishedOn(todayAttempt, "a", TodayLocal));
            Assert.False(RecommendationSelection.HasFinishedOn(yesterdayOnly, "b", TodayLocal));
            Assert.False(RecommendationSelection.HasFinishedOn(todayAttempt, "zz", TodayLocal));
        }

        [Fact]
        public void AddVariant_AppendsWithLastTotalAndAttempts()
        {
            var finished = new Dictionary<string, List<AttemptRecord>>
            {
                ["a"] = new List<AttemptRecord> { A("a", UtcDaysAgo(2), 0.40), A("a", UtcDaysAgo(1), 0.55) }
            };
            var result = new List<Recommendation>();
            var added = new HashSet<string>(StringComparer.Ordinal);

            RecommendationSelection.AddVariant(result, added, finished, TodayLocal, D("a"),
                RecommendationReason.Progress);

            Assert.Single(result);
            Assert.Equal("a", result[0].Seq);
            Assert.Equal(RecommendationReason.Progress, result[0].Reason);
            Assert.Equal(0.55, result[0].LastTotal01);
            Assert.Equal(2, result[0].Attempts);
            Assert.Contains("a", added);
        }

        [Fact]
        public void AddVariant_SkipsNullDuplicateAndFinishedToday()
        {
            var finished = new Dictionary<string, List<AttemptRecord>>
            {
                ["y"] = new List<AttemptRecord> { A("y", UtcDaysAgo(0)) }
            };
            var result = new List<Recommendation>();
            var added = new HashSet<string>(StringComparer.Ordinal);

            RecommendationSelection.AddVariant(result, added, finished, TodayLocal, null, RecommendationReason.Stale);
            RecommendationSelection.AddVariant(result, added, finished, TodayLocal, D("x"), RecommendationReason.Stale);
            RecommendationSelection.AddVariant(result, added, finished, TodayLocal, D("x"), RecommendationReason.Stale);
            RecommendationSelection.AddVariant(result, added, finished, TodayLocal, D("y"), RecommendationReason.Stale);

            Assert.Single(result);
            Assert.Equal("x", result[0].Seq);
        }
    }
}

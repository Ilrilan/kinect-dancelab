using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;
using static DanceLab.Core.Tests.RecommendationsHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Правило 3, следующая ступень: базовая связка получает продвинутую с тем же номером, продвинутая получает полный танец с наименьшим числом попыток, полный танец получает другой полный танец; без следующей ступени в каталоге вариант не даётся. Выделено из RecommendationsTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class RecommendationsRule3Tests
    {
        /// <summary>Правило 3 у базовой связки: продвинутая того же стиля с тем же номером, чужой номер не берётся.</summary>
        [Fact]
        public void Rule3_Basic_GivesAdvancedWithSameNumber()
        {
            var catalog = new[]
            {
                D("b3", "LO", "Локинг"),
                D("a3", "LO", "Локинг", advanced: true),
                D("a4", "LO", "Локинг", advanced: true, typeNo: "4")
            };
            var history = new[]
            {
                A("b3", UtcDaysAgo(10), 0.90),
                A("b3", UtcDaysAgo(9), 0.92),
                A("b3", UtcDaysAgo(8), 0.95)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Single(picks);
            AssertPick(picks[0], "a3", RecommendationReason.NextStep, double.NaN, 0);
        }

        /// <summary>Правило 3 у продвинутой связки: полный танец стиля с наименьшим числом попыток.</summary>
        [Fact]
        public void Rule3_Advanced_GivesFullWithFewestAttempts()
        {
            var catalog = new[]
            {
                D("a3", "LO", "Локинг", advanced: true),
                D("fA", "LO", "Локинг", full: true, typeNo: ""),
                D("fB", "LO", "Локинг", full: true, typeNo: ""),
                D("fC", "LO", "Локинг", full: true, typeNo: "")
            };
            var history = new[]
            {
                A("a3", UtcDaysAgo(10), 0.86),
                A("a3", UtcDaysAgo(9), 0.88),
                A("a3", UtcDaysAgo(8), 0.90),
                A("fB", UtcDaysAgo(5), 0.30),
                A("fC", UtcDaysAgo(12), 0.50),
                A("fC", UtcDaysAgo(5), 0.45)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Single(picks);
            AssertPick(picks[0], "fA", RecommendationReason.NextStep, double.NaN, 0);
        }

        /// <summary>
        /// Правило 3 у полного танца с тремя попытками не ниже 0,85: другой полный танец того же
        /// стиля с наименьшим числом попыток; сам источник следующим шагом не становится.
        /// </summary>
        [Fact]
        public void Rule3_Full_GivesOtherFullWithFewestAttempts()
        {
            var catalog = new[]
            {
                D("fA", "LO", "Локинг", full: true, typeNo: ""),
                D("fB", "LO", "Локинг", full: true, typeNo: ""),
                D("fC", "LO", "Локинг", full: true, typeNo: "")
            };
            var history = new[]
            {
                A("fA", UtcDaysAgo(10), 0.86),
                A("fA", UtcDaysAgo(9), 0.88),
                A("fA", UtcDaysAgo(8), 0.90),
                A("fB", UtcDaysAgo(5), 0.30),
                A("fC", UtcDaysAgo(12), 0.50),
                A("fC", UtcDaysAgo(5), 0.45)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Single(picks);
            AssertPick(picks[0], "fB", RecommendationReason.NextStep, 0.30, 1);
        }

        /// <summary>Базовая связка освоена, продвинутой с тем же номером в каталоге нет — правило 3 не даёт варианта.</summary>
        [Fact]
        public void Rule3_BasicWithoutAdvanced_NotOffered()
        {
            var catalog = new[] { D("b3", "LO", "Локинг") };
            var history = new[]
            {
                A("b3", UtcDaysAgo(10), 0.90),
                A("b3", UtcDaysAgo(9), 0.92),
                A("b3", UtcDaysAgo(8), 0.95)
            };

            Assert.Empty(Recommendations.Build(history, catalog, TodayLocal));
        }
    }
}

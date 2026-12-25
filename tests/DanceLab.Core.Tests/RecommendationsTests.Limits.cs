using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;
using static DanceLab.Core.Tests.RecommendationsHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Ограничения списка: танец с оконченной попыткой сегодня не предлагается, четвёртый по порядку вариант отсечён, без материала список пуст, тексты причин дословны из раздела 4. Выделено из RecommendationsTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class RecommendationsLimitsTests
    {
        /// <summary>Танец с оконченной попыткой сегодня не предлагается, даже когда правило срабатывает.</summary>
        [Fact]
        public void TodayDance_NotOffered()
        {
            var basicCatalog = new[]
            {
                D("b3", "LO", "Локинг"),
                D("a3", "LO", "Локинг", advanced: true)
            };
            var basicHistory = new[]
            {
                A("b3", UtcDaysAgo(2), 0.55),
                A("b3", UtcDaysAgo(0), 0.70)
            };
            Assert.Empty(Recommendations.Build(basicHistory, basicCatalog, TodayLocal));

            // Вариант следующей ступени, танцеванный сегодня, тоже не предлагается.
            var fullCatalog = new[]
            {
                D("fA", "LO", "Локинг", full: true, typeNo: ""),
                D("fB", "LO", "Локинг", full: true, typeNo: "")
            };
            var fullHistory = new[]
            {
                A("fA", UtcDaysAgo(10), 0.86),
                A("fA", UtcDaysAgo(9), 0.88),
                A("fA", UtcDaysAgo(8), 0.90),
                A("fB", UtcDaysAgo(0), 0.90)
            };
            Assert.Empty(Recommendations.Build(fullHistory, fullCatalog, TodayLocal));
        }

        /// <summary>Четвёртый по порядку вариант в список не попадает (правило 1 даёт четыре кандидата).</summary>
        [Fact]
        public void FourthVariant_NotIncluded()
        {
            var catalog = new[]
            {
                D("p1", "LO", "Локинг"),
                D("p2", "LO", "Локинг"),
                D("p3", "LO", "Локинг"),
                D("p4", "LO", "Локинг")
            };
            var history = new[]
            {
                A("p1", UtcDaysAgo(10), 0.40),
                A("p1", UtcDaysAgo(8), 0.44),
                A("p2", UtcDaysAgo(10), 0.50),
                A("p2", UtcDaysAgo(8), 0.55),
                A("p3", UtcDaysAgo(10), 0.60),
                A("p3", UtcDaysAgo(8), 0.66),
                A("p4", UtcDaysAgo(10), 0.70),
                A("p4", UtcDaysAgo(8), 0.80)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Equal(3, picks.Count);
            AssertPick(picks[0], "p4", RecommendationReason.Progress, 0.80, 2);
            AssertPick(picks[1], "p3", RecommendationReason.Progress, 0.66, 2);
            AssertPick(picks[2], "p2", RecommendationReason.Progress, 0.55, 2);
        }

        /// <summary>Материала нет — пустой список: пустые история и каталог.</summary>
        [Fact]
        public void NoMaterial_EmptyList()
        {
            Assert.Empty(Recommendations.Build(new AttemptRecord[0], new DanceRef[0], TodayLocal));
            Assert.Empty(Recommendations.Build(new List<AttemptRecord>(), new List<DanceRef>(), TodayLocal));
        }

        /// <summary>Тексты причин по-русски, дословно из раздела 4.</summary>
        [Fact]
        public void ReasonTexts_Literal()
        {
            Assert.Equal("есть прогресс, стоит закрепить",
                Recommendations.RecommendationReasonText(RecommendationReason.Progress));
            Assert.Equal("давно не танцевали, оценка была низкой",
                Recommendations.RecommendationReasonText(RecommendationReason.Stale));
            Assert.Equal("связка получилась, попробуйте следующую ступень",
                Recommendations.RecommendationReasonText(RecommendationReason.NextStep));
            Assert.Equal("много грубых ошибок, начните с базы",
                Recommendations.RecommendationReasonText(RecommendationReason.ManyErrors));
            Assert.Equal("стиль ещё не пробовали",
                Recommendations.RecommendationReasonText(RecommendationReason.NewStyle));
        }
    }
}

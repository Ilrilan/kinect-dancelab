using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;
using static DanceLab.Core.Tests.RecommendationsHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Правила 4 и 5: больше пяти грубых ошибок в продвинутой связке возвращает к базовой с тем же номером (ровно пять не считается, без базовой вариант не даётся), стиль без оконченных попыток получает первую по порядку базовую связку после правила 1. Выделено из RecommendationsTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class RecommendationsRule45Tests
    {
        /// <summary>Правило 4: больше пяти грубых ошибок в последней попытке продвинутой связки — базовая с тем же номером.</summary>
        [Fact]
        public void Rule4_ManyErrors_GivesBasicWithSameNumber()
        {
            var catalog = new[]
            {
                D("b3", "LO", "Локинг"),
                D("a3", "LO", "Локинг", advanced: true)
            };
            var history = new[] { A("a3", UtcDaysAgo(3), 0.40, errors: 7) };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Single(picks);
            AssertPick(picks[0], "b3", RecommendationReason.ManyErrors, double.NaN, 0);
        }

        /// <summary>Ровно пять грубых ошибок правило 4 не считает («больше пяти»).</summary>
        [Fact]
        public void Rule4_FiveErrors_NotEnough()
        {
            var catalog = new[]
            {
                D("b3", "LO", "Локинг"),
                D("a3", "LO", "Локинг", advanced: true)
            };
            var history = new[] { A("a3", UtcDaysAgo(3), 0.40, errors: 5) };

            Assert.Empty(Recommendations.Build(history, catalog, TodayLocal));
        }

        /// <summary>Продвинутая связка с ошибками, но базовой с тем же номером в каталоге нет — правило 4 не даёт варианта.</summary>
        [Fact]
        public void Rule4_AdvancedWithoutBasic_NotOffered()
        {
            var catalog = new[]
            {
                D("a3", "LO", "Локинг", advanced: true),
                D("b4", "LO", "Локинг", typeNo: "4")
            };
            var history = new[] { A("a3", UtcDaysAgo(3), 0.40, errors: 7) };

            Assert.Empty(Recommendations.Build(history, catalog, TodayLocal));
        }

        /// <summary>Правило 5: стиль без оконченных попыток — первая по порядку каталога базовая связка; идёт после правила 1.</summary>
        [Fact]
        public void Rule5_NewStyle_FirstBasicOfStyle_AfterRule1()
        {
            var catalog = new[]
            {
                D("b1", "LO", "Локинг", typeNo: "1"),
                D("c1", "CH", "Чарльстон", typeNo: "1"),
                D("c2", "CH", "Чарльстон", typeNo: "2"),
                D("fch", "CH", "Чарльстон", full: true, typeNo: "")
            };
            var history = new[]
            {
                A("b1", UtcDaysAgo(3), 0.50),
                A("b1", UtcDaysAgo(2), 0.55)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Equal(2, picks.Count);
            AssertPick(picks[0], "b1", RecommendationReason.Progress, 0.55, 2);
            AssertPick(picks[1], "c1", RecommendationReason.NewStyle, double.NaN, 0);
        }
    }
}

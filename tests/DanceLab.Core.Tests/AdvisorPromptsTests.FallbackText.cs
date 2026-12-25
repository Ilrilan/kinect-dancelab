using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class AdvisorPromptsTests
    {
        /// <summary>Шаблонная фраза для одного варианта — буквальный текст (кавычки „ и “).</summary>
        [Fact]
        public void FallbackText_OnePick_Literal()
        {
            var picks = new[] { new Recommendation("b3", RecommendationReason.Progress, 0.70, 2) };

            var text = AdvisorPrompts.FallbackText(picks, Catalog());

            Assert.Equal("Начните с танца \u201EЛокинг · базовая связка 3\u201C — есть прогресс, стоит закрепить.", text);
        }

        /// <summary>Шаблонная фраза для двух вариантов — буквальный текст; третий не входит.</summary>
        [Fact]
        public void FallbackText_TwoPicks_Literal()
        {
            var picks = new[]
            {
                new Recommendation("b3", RecommendationReason.Progress, 0.70, 2),
                new Recommendation("c1", RecommendationReason.NewStyle, double.NaN, 0),
                new Recommendation("f2", RecommendationReason.NextStep, double.NaN, 0)
            };

            var text = AdvisorPrompts.FallbackText(picks, Catalog());

            Assert.Equal("Начните с танца \u201EЛокинг · базовая связка 3\u201C — есть прогресс, стоит закрепить. " +
                "Потом возьмите \u201EЧарльстон · базовая связка 1\u201C — стиль ещё не пробовали.", text);
        }
    }
}

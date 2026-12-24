using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Шаблонная фраза без модели (T111f8sa5): пустой список, один и два варианта,
    /// вариант вне каталога, лишние варианты не входят.</summary>
    public class FallbackTextBuilderTests
    {
        private static IReadOnlyList<DanceRef> Catalog()
        {
            return new[]
            {
                new DanceRef("b3", "LO", "Локинг", false, false, "3", 154.5, "Metallic Funk"),
                new DanceRef("c1", "CH", "Чарльстон", false, false, "1", 148.0, "Charleston Bounce")
            };
        }

        [Fact]
        public void NoPicks_EmptyString()
        {
            Assert.Equal("", FallbackTextBuilder.Build(new Recommendation[0], Catalog()));
            Assert.Equal("", FallbackTextBuilder.Build(null, null));
        }

        [Fact]
        public void OnePick_Literal()
        {
            var picks = new[] { new Recommendation("b3", RecommendationReason.Progress, 0.70, 2) };

            var text = FallbackTextBuilder.Build(picks, Catalog());

            Assert.Equal("Начните с танца \u201EЛокинг · базовая связка 3\u201C — есть прогресс, стоит закрепить.",
                text);
        }

        [Fact]
        public void TwoPicks_ThirdIgnored()
        {
            var picks = new[]
            {
                new Recommendation("b3", RecommendationReason.Progress, 0.70, 2),
                new Recommendation("c1", RecommendationReason.NewStyle, double.NaN, 0),
                new Recommendation("b3", RecommendationReason.Stale, 0.40, 3)
            };

            var text = FallbackTextBuilder.Build(picks, Catalog());

            Assert.Equal("Начните с танца \u201EЛокинг · базовая связка 3\u201C — есть прогресс, стоит закрепить. " +
                "Потом возьмите \u201EЧарльстон · базовая связка 1\u201C — стиль ещё не пробовали.", text);
        }

        [Fact]
        public void UnknownSeq_UsesSeqText()
        {
            var picks = new[] { new Recommendation("zz", RecommendationReason.Stale, double.NaN, 0) };

            var text = FallbackTextBuilder.Build(picks, Catalog());

            Assert.Equal("Начните с танца \u201Ezz\u201C — давно не танцевали, оценка была низкой.", text);
        }
    }
}

using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Тексты причин рекомендаций (T111f8sb3, RecommendationTexts): каждая известная причина —
    /// свой русский текст, неизвестная причина — пустая строка, публичный метод Recommendations
    /// передаёт вопрос в RecommendationTexts.
    /// </summary>
    public class RecommendationTextsTests
    {
        [Fact]
        public void Progress_Text()
        {
            Assert.Equal("есть прогресс, стоит закрепить",
                RecommendationTexts.RecommendationReasonText(RecommendationReason.Progress));
        }

        [Fact]
        public void Stale_Text()
        {
            Assert.Equal("давно не танцевали, оценка была низкой",
                RecommendationTexts.RecommendationReasonText(RecommendationReason.Stale));
        }

        [Fact]
        public void NextStep_Text()
        {
            Assert.Equal("связка получилась, попробуйте следующую ступень",
                RecommendationTexts.RecommendationReasonText(RecommendationReason.NextStep));
        }

        [Fact]
        public void ManyErrors_Text()
        {
            Assert.Equal("много грубых ошибок, начните с базы",
                RecommendationTexts.RecommendationReasonText(RecommendationReason.ManyErrors));
        }

        [Fact]
        public void NewStyle_Text()
        {
            Assert.Equal("стиль ещё не пробовали",
                RecommendationTexts.RecommendationReasonText(RecommendationReason.NewStyle));
        }

        [Fact]
        public void UnknownReason_EmptyText()
        {
            Assert.Equal("", RecommendationTexts.RecommendationReasonText((RecommendationReason)999));
        }

        [Fact]
        public void PublicRecommendationReasonText_DelegatesToTexts()
        {
            Assert.Equal("стиль ещё не пробовали",
                Recommendations.RecommendationReasonText(RecommendationReason.NewStyle));
        }
    }
}

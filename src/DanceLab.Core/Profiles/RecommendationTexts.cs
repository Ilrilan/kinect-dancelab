// T111f8sb3 (дробление Recommendations.cs): русские тексты причин рекомендаций вынесены
// из Recommendations.cs, код перенесён слово в слово.
namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Русские тексты причин рекомендаций (specs/player/trial-history.md, раздел 4).
    /// Внутренняя часть Recommendations.
    /// </summary>
    internal static class RecommendationTexts
    {
        /// <summary>Русский текст причины рекомендации (раздел 4); неизвестная причина — пустая строка.</summary>
        internal static string RecommendationReasonText(RecommendationReason reason)
        {
            switch (reason)
            {
                case RecommendationReason.Progress:
                    return "есть прогресс, стоит закрепить";
                case RecommendationReason.Stale:
                    return "давно не танцевали, оценка была низкой";
                case RecommendationReason.NextStep:
                    return "связка получилась, попробуйте следующую ступень";
                case RecommendationReason.ManyErrors:
                    return "много грубых ошибок, начните с базы";
                case RecommendationReason.NewStyle:
                    return "стиль ещё не пробовали";
                default:
                    return "";
            }
        }
    }
}

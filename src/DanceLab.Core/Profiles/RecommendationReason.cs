// T111f8sb3 (дробление Recommendations.cs): код причины рекомендации вынесен из
// Recommendations.cs в отдельный файл, код перенесён слово в слово.
namespace DanceLab.Core.Profiles
{
    /// <summary>Причина рекомендации (раздел 4); русский текст — Recommendations.RecommendationReasonText.</summary>
    public enum RecommendationReason
    {
        Progress,
        Stale,
        NextStep,
        ManyErrors,
        NewStyle
    }
}

// T111f8sb3 (дробление Recommendations.cs): публичная поверхность прежняя (Mastery01,
// Build, RecommendationReasonText); правила — RecommendationRules, отбор и поиск вариантов —
// RecommendationSelection, тексты причин — RecommendationTexts.
using System;
using System.Collections.Generic;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Правила раздела «Что потренировать дальше» (specs/player/trial-history.md, раздел 4, S8):
    /// пять правил по порядку приоритета, из их вариантов — первые три. Публичная поверхность:
    /// константа Mastery01, Build и RecommendationReasonText; реализация вынесена во
    /// внутренние типы RecommendationRules, RecommendationSelection и RecommendationTexts.
    /// </summary>
    public static class Recommendations
    {
        /// <summary>Цель освоения: с этой черты связка считается получившейся (S8).</summary>
        public const double Mastery01 = 0.85;

        /// <summary>
        /// Строит рекомендации: правила 1-5 по порядку приоритета, каждый кандидат — танец
        /// каталога. Учитываются только оконченные попытки (Done); вариант с оконченной
        /// попыткой сегодня (местная дата равна todayLocal) не предлагается; повторно тот же
        /// танец не предлагается; вариант без следующей ступени не предлагается. Итог —
        /// первые три варианта; вариантов нет — пустой список.
        /// </summary>
        public static IReadOnlyList<Recommendation> Build(IReadOnlyList<TrialAttempt> history,
            IReadOnlyList<DanceRef> catalog, DateTime todayLocal)
        {
            return RecommendationRules.Build(history, catalog, todayLocal);
        }

        /// <summary>Русский текст причины рекомендации (раздел 4); неизвестная причина — пустая строка.</summary>
        public static string RecommendationReasonText(RecommendationReason reason)
        {
            return RecommendationTexts.RecommendationReasonText(reason);
        }
    }
}

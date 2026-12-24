using System.Collections.Generic;
using System.Text;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Шаблонная фраза без модели (specs/player/trial-history.md, раздел 5): «Начните с танца
    /// „…" — причина.» и, если есть второй вариант, через пробел «Потом возьмите „…" —
    /// причина.» Остальные варианты не входят. Вынесено из AdvisorPrompts как отдельная
    /// сущность (T111f8sa5).
    /// </summary>
    internal static class FallbackTextBuilder
    {
        /// <summary>Кавычки шаблонной фразы: открывающая „ и закрывающая “ (раздел 5).</summary>
        private const char QuoteOpen = '\u201E';
        private const char QuoteClose = '\u201C';

        /// <summary>
        /// Шаблонная фраза без модели (раздел 5): «Начните с танца „…" — причина.» и, если есть
        /// второй вариант, через пробел «Потом возьмите „…" — причина.» Остальные варианты не
        /// входят. Кавычки те же: „ и “.
        /// </summary>
        public static string Build(IReadOnlyList<Recommendation>? picks, IReadOnlyList<DanceRef>? catalog)
        {
            var dances = new List<DanceRef>();
            if (catalog != null)
            {
                foreach (var dance in catalog)
                {
                    if (dance != null)
                    {
                        dances.Add(dance);
                    }
                }
            }

            var text = new StringBuilder();
            var added = 0;
            if (picks != null)
            {
                foreach (var pick in picks)
                {
                    if (pick == null)
                    {
                        continue;
                    }

                    if (added >= 2)
                    {
                        break;
                    }

                    var dance = DanceCatalog.Find(dances, pick.Seq);
                    var name = dance != null ? DanceNames.RecommendationName(dance) : pick.Seq;
                    var reason = Recommendations.RecommendationReasonText(pick.Reason);
                    if (added == 0)
                    {
                        text.Append("Начните с танца ").Append(QuoteOpen).Append(name).Append(QuoteClose)
                            .Append(" — ").Append(reason).Append('.');
                    }
                    else
                    {
                        text.Append(" Потом возьмите ").Append(QuoteOpen).Append(name).Append(QuoteClose)
                            .Append(" — ").Append(reason).Append('.');
                    }

                    added++;
                }
            }

            return text.ToString();
        }
    }
}

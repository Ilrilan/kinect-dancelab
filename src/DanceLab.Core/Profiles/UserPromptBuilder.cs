using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Пользовательский образец по шаблону раздела 5 (specs/player/trial-history.md): сводка
    /// истории (попытки, стили — средний и последний итог целыми процентами), танцы
    /// сегодняшнего дня, варианты с причинами и числами, последняя строка — совет. Вынесено
    /// из AdvisorPrompts как отдельная сущность (T111f8sa5); дату «сегодня» сборщик получает
    /// параметром.
    /// </summary>
    internal static class UserPromptBuilder
    {
        private const string VariantsLine = "Варианты на следующую тренировку (порядок уже выбран):";
        private const string AdviceLine =
            "Совет: назови вариант, с которого начать, и почему; можно добавить один следующий вариант.";
        private const string NotDancedHint = "ещё не танцевали";
        private const string NoDanceTodayHint = "никакой танец";
        private const string NoStylesHint = "нет";

        /// <summary>
        /// Пользовательский образец по шаблону раздела 5: сводка истории (попытки, стили —
        /// средний и последний итог целыми процентами, танцы сегодняшнего местного дня),
        /// варианты с причинами и числами, последняя строка — совет. Стиль без оконченных
        /// попыток в сводку не входит (нет ни среднего, ни последнего итога).
        /// </summary>
        public static string Build(HistorySummary? summary, IReadOnlyList<TrialAttempt>? history,
            IReadOnlyList<Recommendation>? picks, IReadOnlyList<DanceRef>? catalog, DateTime today)
        {
            // Русские названия стилей из каталога: код → название первого встреченного танца кода.
            var dances = new List<DanceRef>();
            var genreNames = new Dictionary<string, string>(StringComparer.Ordinal);
            if (catalog != null)
            {
                foreach (var dance in catalog)
                {
                    if (dance == null)
                    {
                        continue;
                    }

                    dances.Add(dance);
                    if (!genreNames.ContainsKey(dance.GenreCode))
                    {
                        genreNames.Add(dance.GenreCode, dance.GenreName);
                    }
                }
            }

            var text = new StringBuilder();
            text.Append("Сводка игрока: попыток ").Append(summary != null ? summary.TotalCount : 0).Append('.');

            AppendStyles(text, summary, genreNames);
            AppendToday(text, history, genreNames, today);
            AppendPicks(text, picks, dances);

            text.Append(AdviceLine);
            return text.ToString();
        }

        /// <summary>Стили сводки (по алфавиту кодов, как их отдаёт TrialHistory.Summary) через точку с запятой.</summary>
        private static void AppendStyles(StringBuilder text, HistorySummary? summary,
            Dictionary<string, string> genreNames)
        {
            text.Append(" Стили:");
            var styleWritten = false;
            if (summary != null)
            {
                foreach (var style in summary.Styles)
                {
                    if (style == null || style.MeanTotal01 == null || style.LastTotal01 == null)
                    {
                        continue;
                    }

                    var name = genreNames.TryGetValue(style.Style, out var genreName) ? genreName : style.Style;
                    text.Append(styleWritten ? "; " : " ");
                    text.Append(name)
                        .Append(" — средний итог ").Append(PercentText(style.MeanTotal01.Value))
                        .Append(", последний ").Append(PercentText(style.LastTotal01.Value));
                    styleWritten = true;
                }
            }

            if (!styleWritten)
            {
                text.Append(' ').Append(NoStylesHint);
            }

            text.Append('.');
        }

        /// <summary>
        /// Танцы сегодняшнего местного дня: то же полное название той же функцией, что у
        /// вариантов и списка истории (раздел 5, T103d2f); без повторов по полному
        /// названию, в порядке истории. Кода стиля в словаре нет — сам код, как в сводке.
        /// </summary>
        private static void AppendToday(StringBuilder text, IReadOnlyList<TrialAttempt>? history,
            Dictionary<string, string> genreNames, DateTime today)
        {
            text.Append(" Сегодня танцевали:");
            var seenNames = new HashSet<string>(StringComparer.Ordinal);
            var dancedWritten = false;
            if (history != null)
            {
                foreach (var attempt in history)
                {
                    if (attempt == null || attempt.T.ToLocalTime().Date != today)
                    {
                        continue;
                    }

                    var genreName = genreNames.TryGetValue(attempt.Style, out var todayGenre) ? todayGenre : attempt.Style;
                    var danceName = DanceNames.RecommendationName(genreName, attempt.Level == "advanced",
                        attempt.Level == "full", attempt.TypeNo, attempt.Title);
                    if (!seenNames.Add(danceName))
                    {
                        continue;
                    }

                    text.Append(dancedWritten ? ", " : " ").Append(danceName);
                    dancedWritten = true;
                }
            }

            if (!dancedWritten)
            {
                text.Append(' ').Append(NoDanceTodayHint);
            }

            text.Append('.');
        }

        /// <summary>Варианты по порядку списка, с нумерацией: название — причина (числа или «ещё не танцевали»).</summary>
        private static void AppendPicks(StringBuilder text, IReadOnlyList<Recommendation>? picks,
            List<DanceRef> dances)
        {
            text.Append('\n').Append(VariantsLine).Append('\n');
            var number = 0;
            if (picks != null)
            {
                foreach (var pick in picks)
                {
                    if (pick == null)
                    {
                        continue;
                    }

                    number++;
                    var dance = DanceCatalog.Find(dances, pick.Seq);
                    var name = dance != null ? DanceNames.RecommendationName(dance) : pick.Seq;
                    text.Append(number.ToString(CultureInfo.InvariantCulture)).Append(". ").Append(name)
                        .Append(" — ").Append(Recommendations.RecommendationReasonText(pick.Reason)).Append(' ');
                    if (pick.Attempts > 0 && !double.IsNaN(pick.LastTotal01))
                    {
                        text.Append("(последняя оценка ").Append(PercentText(pick.LastTotal01))
                            .Append(" %, попыток ").Append(pick.Attempts.ToString(CultureInfo.InvariantCulture))
                            .Append(')');
                    }
                    else
                    {
                        text.Append('(').Append(NotDancedHint).Append(')');
                    }

                    text.Append(".\n");
                }
            }
        }

        /// <summary>Доля от 0 до 1 целыми процентами («0.72» → «72»), середина округляется от нуля.</summary>
        private static string PercentText(double total01)
        {
            return Math.Round(total01 * 100.0, MidpointRounding.AwayFromZero).ToString(CultureInfo.InvariantCulture);
        }
    }
}

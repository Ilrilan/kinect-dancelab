// HistoryTexts.cs — тексты «Истории» и «Что потренировать»: строка-карточка попытки, название
// танца, проценты, строка варианта. Вынесено из PreGameChrome.Profiles.cs (T111f8sl21, правило
// размеров файлов): код перенесён слово в слово, поведение не меняется; каталог рекомендаций,
// из которого берётся название варианта, передаётся параметром.

using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Тексты строк «Истории» и «Что потренировать» (history, раздел 6, T103d2b, T103d2e).
    /// Вынесено из PreGameChrome.Profiles.cs без изменения кода (T111f8sl21).
    /// </summary>
    internal static class HistoryTexts
    {
        /// <summary>Текст строки-карточки попытки (history, раздел 6, T103d2e): время, название
        /// со стилем первым, итог и грубые ошибки; неоконченная — «не окончена».</summary>
        internal static string HistoryRowText(AttemptRecord attempt)
        {
            var result = attempt.Done ? Pct(attempt.Total01) : "не окончена";
            return attempt.T.ToLocalTime().ToString("dd.MM HH:mm", System.Globalization.CultureInfo.InvariantCulture)
                + " · " + DanceLabel(attempt)
                + " · " + result
                + " · грубых ошибок " + attempt.Errors.ToString("0", System.Globalization.CultureInfo.InvariantCulture);
        }
        /// <summary>Полное название танца по попытке (history, раздел 6, T103d2e): форму
        /// («Локинг · базовая связка 5», «Брейк · AlphaTeam») даёт одна функция ядра
        /// AdvisorPrompts.RecommendationName — окно название из частей само не составляет.</summary>
        internal static string DanceLabel(AttemptRecord attempt)
        {
            return AdvisorPrompts.RecommendationName(
                RecordCatalog.GenreName(attempt.Style),
                attempt.Level == "advanced",
                attempt.Level == "full",
                attempt.TypeNo,
                attempt.Title);
        }
        /// <summary>Доля итога в целых процентах, как в карточке результата («72 %»).</summary>
        internal static string Pct(double total01)
        {
            // пробел перед знаком процента неразрывный (U+00A0): перенос не отрывает «%»
            // от числа в карточках истории (ux-profiles 4, бриф T112z-e3-a)
            return (total01 * 100.0).ToString("0", System.Globalization.CultureInfo.InvariantCulture) + "\u00A0%";
        }
        /// <summary>Числа строки варианта (history, раздел 6, T103d2b): «Последняя оценка 64 %,
        /// попыток 5»; у варианта без попыток — «ещё не танцевали». Одна функция для экрана и
        /// набора pregame (T112z-g1): проверка берёт текст построителем продукта, а не своим
        /// литералом, иначе расхождение типографики (неразрывный пробел) набор не замечает.</summary>
        internal static string RecommendNumbersText(Recommendation pick)
        {
            return pick.Attempts > 0 && !double.IsNaN(pick.LastTotal01)
                ? "Последняя оценка " + Pct(pick.LastTotal01) + ", попыток "
                    + pick.Attempts.ToString("0", System.Globalization.CultureInfo.InvariantCulture)
                : "ещё не танцевали";
        }
        /// <summary>Строка варианта (history, раздел 6, T103d2b, T103d2e): «Локинг · базовая
        /// связка 3: есть прогресс, стоит закрепить. Последняя оценка 64 %, попыток 5»; у варианта
        /// без попыток вместо второго предложения «ещё не танцевали». dance — танец каталога
        /// рекомендаций с seq варианта; нет — null, названием становится seq.</summary>
        internal static string RecommendRowText(Recommendation pick, DanceRef? dance)
        {
            var title = dance != null ? DanceRefTitle(dance) : pick.Seq;
            var reason = Recommendations.RecommendationReasonText(pick.Reason);
            return title + ": " + reason + ". " + RecommendNumbersText(pick);
        }
        /// <summary>Полное название танца каталога (history, раздел 6, T103d2e): форму со
        /// стилем первым («Локинг · базовая связка 3», «Брейк · AlphaTeam») даёт одна функция
        /// ядра AdvisorPrompts.RecommendationName, как в списке истории и образце модели.</summary>
        internal static string DanceRefTitle(DanceRef dance)
        {
            return AdvisorPrompts.RecommendationName(dance);
        }
    }
}

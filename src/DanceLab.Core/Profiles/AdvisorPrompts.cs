using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DanceLab.Core.Profiles
{
    /// <summary>Результат проверки ответа модели (specs/player/trial-history.md, раздел 5, S9).</summary>
    public sealed class AnswerCheck
    {
        /// <summary>true — ответ годен для показа игроку.</summary>
        public bool Ok { get; }

        /// <summary>Почему ответ не принят; ответ прошёл — пустая строка.</summary>
        public string Reason { get; }

        public AnswerCheck(bool ok, string reason)
        {
            Ok = ok;
            Reason = reason ?? "";
        }
    }

    /// <summary>
    /// Образцы запроса к модели, сборка пользовательского текста, проверка ответа и шаблонная
    /// фраза без модели (specs/player/trial-history.md, раздел 5). Образцы записаны в коде и
    /// игроком не меняются (S11).
    /// </summary>
    public static class AdvisorPrompts
    {
        /// <summary>Системный образец: роль наставника DanceLab и правила ответа (раздел 5, дословно).</summary>
        public const string SystemPrompt =
            "Ты — наставник танцевальной игры DanceLab. Пиши по-русски ровно два-три предложения. " +
            "Советуй только варианты из списка игрока, называй их так, как в списке. " +
            "Используй только сведения из сообщения: не придумывай числа, названия и факты. " +
            "Без обещаний и оценок личности. Дружелюбно и коротко.";

        /// <summary>Кавычки шаблонной фразы: открывающая „ и закрывающая “ (раздел 5).</summary>
        private const char QuoteOpen = '\u201E';
        private const char QuoteClose = '\u201C';

        private const string VariantsLine = "Варианты на следующую тренировку (порядок уже выбран):";
        private const string AdviceLine =
            "Совет: назови вариант, с которого начать, и почему; можно добавить один следующий вариант.";
        private const string NotDancedHint = "ещё не танцевали";
        private const string NoDanceTodayHint = "никакой танец";
        private const string NoStylesHint = "нет";
        private const string ThinkTag = "<think>";
        private const int MinSentences = 2;
        private const int MaxSentences = 4;
        private const int MaxAnswerLength = 600;
        private const int MinNameWordLength = 4;

        /// <summary>
        /// Полное название танца для экранов истории и советов (specs/player/trial-labels.md,
        /// раздел 3; specs/player/trial-history.md, раздел 5, Revision 3): стиль первым, та же
        /// форма, что заголовок игрового экрана. У связок «{стиль} · {ступень} связка {номер}» —
        /// «Локинг · базовая связка 5», «Локинг · продвинутая связка 3»; у полного танца
        /// с названием «{стиль} · {название}» — «Брейк · AlphaTeam», без названия
        /// «{стиль} · Танец {номер}» — «Локинг · Танец 3», без номера «{стиль} · Танец».
        /// </summary>
        public static string RecommendationName(DanceRef dance)
        {
            return RecommendationName(dance.GenreName, dance.Advanced, dance.Full, dance.TypeNo, dance.Title);
        }

        /// <summary>То же название по частям попытки или записи: название стиля, признаки
        /// «продвинутая» и «полный танец», номер связки, название полного танца. Пустая ссылка
        /// вместо номера или названия читается как пустая строка, исключения нет; у связки
        /// без номера названия «{стиль} · {ступень} связка» пробела на конце нет. Одну форму
        /// для всех экранов истории и советов строит только эта функция; окно название
        /// из частей само не составляет.</summary>
        public static string RecommendationName(string genreName, bool advanced, bool full,
            string? typeNo, string? title)
        {
            typeNo ??= "";
            title ??= "";
            if (full)
            {
                if (title.Length > 0)
                {
                    return genreName + " · " + title;
                }

                return typeNo.Length > 0 ? genreName + " · Танец " + typeNo : genreName + " · Танец";
            }

            var kind = advanced ? "продвинутая связка" : "базовая связка";
            return typeNo.Length > 0 ? genreName + " · " + kind + " " + typeNo : genreName + " · " + kind;
        }

        /// <summary>
        /// Пользовательский образец по шаблону раздела 5: сводка истории (попытки, стили —
        /// средний и последний итог целыми процентами, танцы сегодняшнего местного дня),
        /// варианты с причинами и числами, последняя строка — совет. «Сегодня» — местная дата
        /// машины на момент сборки; стиль без оконченных попыток в сводку не входит (нет ни
        /// среднего, ни последнего итога).
        /// </summary>
        public static string BuildUserPrompt(HistorySummary summary, IReadOnlyList<TrialAttempt> history,
            IReadOnlyList<Recommendation> picks, IReadOnlyList<DanceRef> catalog)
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

            // Стили сводки (по алфавиту кодов, как их отдаёт TrialHistory.Summary) через точку с запятой.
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

            // Танцы сегодняшнего местного дня: то же полное название той же функцией, что у
            // вариантов и списка истории (раздел 5, T103d2f); без повторов по полному
            // названию, в порядке истории. Кода стиля в словаре нет — сам код, как в сводке.
            var today = DateTime.Now.Date;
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
                    var danceName = RecommendationName(genreName, attempt.Level == "advanced",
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

            // Варианты по порядку списка, с нумерацией: название — причина (числа или «ещё не танцевали»).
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
                    var dance = FindDance(dances, pick.Seq);
                    var name = dance != null ? RecommendationName(dance) : pick.Seq;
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

            text.Append(AdviceLine);
            return text.ToString();
        }

        /// <summary>
        /// Проверка ответа модели (раздел 5): текст не пуст; предложений от двух до четырёх;
        /// нет тега think и латинских букв; встречается хоть одно название варианта; каждое
        /// число ответа есть в пользовательском образце; длина не больше 600 знаков.
        /// </summary>
        public static AnswerCheck ValidateAnswer(string answer, string userPrompt,
            IReadOnlyList<string> variantNames)
        {
            if (string.IsNullOrWhiteSpace(answer))
            {
                return new AnswerCheck(false, "Ответ модели пуст.");
            }

            if (!EndsWithSentenceEnd(answer))
            {
                return new AnswerCheck(false, "Текст оборван.");
            }

            var sentenceCount = CountSentences(answer);
            if (sentenceCount < MinSentences || sentenceCount > MaxSentences)
            {
                return new AnswerCheck(false, "Предложений " + sentenceCount.ToString(CultureInfo.InvariantCulture)
                    + ", а должно быть от " + MinSentences.ToString(CultureInfo.InvariantCulture)
                    + " до " + MaxSentences.ToString(CultureInfo.InvariantCulture) + ".");
            }

            if (answer.IndexOf(ThinkTag, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return new AnswerCheck(false, "В ответе есть скрытые рассуждения в теге think.");
            }

            if (HasLatinLetters(answer))
            {
                return new AnswerCheck(false, "В ответе есть латинские буквы.");
            }

            if (!ContainsVariantName(answer, variantNames))
            {
                return new AnswerCheck(false, "В ответе нет ни одного названия варианта.");
            }

            var promptNumbers = new HashSet<string>(ExtractNumbers(userPrompt ?? ""), StringComparer.Ordinal);
            foreach (var number in ExtractNumbers(answer))
            {
                if (!promptNumbers.Contains(number))
                {
                    return new AnswerCheck(false, "В ответе есть число, которого нет в рекомендациях: " + number + ".");
                }
            }

            if (answer.Length > MaxAnswerLength)
            {
                return new AnswerCheck(false, "Ответ длиннее " + MaxAnswerLength.ToString(CultureInfo.InvariantCulture) + " знаков.");
            }

            return new AnswerCheck(true, "");
        }

        /// <summary>
        /// Шаблонная фраза без модели (раздел 5): «Начните с танца „…" — причина.» и, если есть
        /// второй вариант, через пробел «Потом возьмите „…" — причина.» Остальные варианты не
        /// входят. Кавычки те же: „ и “.
        /// </summary>
        public static string FallbackText(IReadOnlyList<Recommendation> picks, IReadOnlyList<DanceRef> catalog)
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

                    var dance = FindDance(dances, pick.Seq);
                    var name = dance != null ? RecommendationName(dance) : pick.Seq;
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

        /// <summary>Доля от 0 до 1 целыми процентами («0.72» → «72»), середина округляется от нуля.</summary>
        private static string PercentText(double total01)
        {
            return Math.Round(total01 * 100.0, MidpointRounding.AwayFromZero).ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Танец каталога с заданным seq; нет — null.</summary>
        private static DanceRef? FindDance(List<DanceRef> dances, string seq)
        {
            foreach (var dance in dances)
            {
                if (dance.Seq == seq)
                {
                    return dance;
                }
            }

            return null;
        }

        /// <summary>
        /// Заканчивается ли текст знаком конца предложения (точка, вопросительный и
        /// восклицательный знак, многоточие …); хвостовые пробелы не мешают. Оборванный по
        /// лимиту токенов ответ последним знаком точку иметь не может (specs/player/trial-history.md, раздел 5).
        /// </summary>
        private static bool EndsWithSentenceEnd(string text)
        {
            var end = text.Length - 1;
            while (end >= 0 && char.IsWhiteSpace(text[end]))
            {
                end--;
            }

            if (end < 0)
            {
                return false;
            }

            var c = text[end];
            return c == '.' || c == '?' || c == '!' || c == '…';
        }

        /// <summary>
        /// Число предложений: границы — точка, вопросительный и восклицательный знак,
        /// многоточие; точка внутри числа (цифра-точка-цифра) границей не считается; куски без
        /// букв и цифр между границами предложениями не считаются.
        /// </summary>
        private static int CountSentences(string text)
        {
            var count = 0;
            var hasText = false;
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                var insideNumber = c == '.' && i > 0 && char.IsDigit(text[i - 1])
                    && i + 1 < text.Length && char.IsDigit(text[i + 1]);
                if ((c == '.' && !insideNumber) || c == '?' || c == '!' || c == '…')
                {
                    if (hasText)
                    {
                        count++;
                        hasText = false;
                    }
                }
                else if (!char.IsWhiteSpace(c))
                {
                    hasText = true;
                }
            }

            if (hasText)
            {
                count++;
            }

            return count;
        }

        /// <summary>Есть ли в тексте латинские буквы.</summary>
        private static bool HasLatinLetters(string text)
        {
            foreach (var c in text)
            {
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Встречается ли хоть одно название варианта. Точное совпадение фразы требовать нельзя:
        /// модель склоняет («базовую связку»), поэтому название считается найденным, когда в
        /// тексте есть хоть одно его слово из четырёх букв и больше («Локинг», «связка»); у
        /// названия без длинных слов — точное вхождение без знаков (регистр и знаки прочёркиваются).
        /// </summary>
        private static bool ContainsVariantName(string answer, IReadOnlyList<string>? variantNames)
        {
            if (variantNames == null)
            {
                return false;
            }

            var words = new HashSet<string>(WordTokens(answer), StringComparer.Ordinal);
            foreach (var name in variantNames)
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    continue;
                }

                var matched = false;
                var comparable = false;
                foreach (var token in WordTokens(name))
                {
                    if (token.Length < MinNameWordLength)
                    {
                        continue;
                    }

                    comparable = true;
                    if (words.Contains(token))
                    {
                        matched = true;
                        break;
                    }
                }

                if (!comparable)
                {
                    matched = Normalize(answer).IndexOf(Normalize(name), StringComparison.Ordinal) >= 0;
                }

                if (matched)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Слова текста: куски из букв и цифр, нижний регистр; знаки — границы слов.</summary>
        private static List<string> WordTokens(string text)
        {
            var result = new List<string>();
            var start = -1;
            for (var i = 0; i <= text.Length; i++)
            {
                var isTokenChar = i < text.Length && char.IsLetterOrDigit(text[i]);
                if (isTokenChar)
                {
                    if (start < 0)
                    {
                        start = i;
                    }
                }
                else if (start >= 0)
                {
                    result.Add(text.Substring(start, i - start).ToLowerInvariant());
                    start = -1;
                }
            }

            return result;
        }

        /// <summary>Нижний регистр, остаются только буквы и цифры (сравнение без знаков, раздел 5).</summary>
        private static string Normalize(string text)
        {
            var builder = new StringBuilder(text.Length);
            foreach (var c in text)
            {
                if (char.IsLetterOrDigit(c))
                {
                    builder.Append(char.ToLowerInvariant(c));
                }
            }

            return builder.ToString();
        }

        /// <summary>
        /// Числа текста как строки: цифры, внутри которых точка или запятая («3», «0.85»,
        /// «3,5»); точка или запятая без цифры сразу после — граница числа («1.» в конце
        /// предложения даёт «1»).
        /// </summary>
        private static List<string> ExtractNumbers(string text)
        {
            var result = new List<string>();
            var i = 0;
            while (i < text.Length)
            {
                if (!char.IsDigit(text[i]))
                {
                    i++;
                    continue;
                }

                var start = i;
                while (i < text.Length && char.IsDigit(text[i]))
                {
                    i++;
                }

                while (i + 1 < text.Length && (text[i] == '.' || text[i] == ',') && char.IsDigit(text[i + 1]))
                {
                    i++;
                    while (i < text.Length && char.IsDigit(text[i]))
                    {
                        i++;
                    }
                }

                result.Add(text.Substring(start, i - start));
            }

            return result;
        }
    }
}

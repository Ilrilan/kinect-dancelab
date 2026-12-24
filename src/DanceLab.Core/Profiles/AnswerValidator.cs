using System;
using System.Collections.Generic;
using System.Globalization;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Проверка ответа модели (specs/player/trial-history.md, раздел 5): текст не пуст;
    /// предложений от двух до четырёх; нет тега think и латинских букв; встречается хоть одно
    /// название варианта; каждое число ответа есть в пользовательском образце; длина не больше
    /// 600 знаков. Вынесено из AdvisorPrompts как отдельная сущность (T111f8sa5); текстовые
    /// правила живут в AnswerTextRules.
    /// </summary>
    internal static class AnswerValidator
    {
        private const string ThinkTag = "<think>";
        private const int MinSentences = 2;
        private const int MaxSentences = 4;
        private const int MaxAnswerLength = 600;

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

            if (!AnswerTextRules.EndsWithSentenceEnd(answer))
            {
                return new AnswerCheck(false, "Текст оборван.");
            }

            var sentenceCount = AnswerTextRules.CountSentences(answer);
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

            if (AnswerTextRules.HasLatinLetters(answer))
            {
                return new AnswerCheck(false, "В ответе есть латинские буквы.");
            }

            if (!AnswerTextRules.ContainsVariantName(answer, variantNames))
            {
                return new AnswerCheck(false, "В ответе нет ни одного названия варианта.");
            }

            var promptNumbers = new HashSet<string>(AnswerTextRules.ExtractNumbers(userPrompt ?? ""), StringComparer.Ordinal);
            foreach (var number in AnswerTextRules.ExtractNumbers(answer))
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
    }
}

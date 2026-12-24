using System;
using System.Collections.Generic;
using System.Text;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Текстовые правила проверки ответа модели (specs/player/trial-history.md, раздел 5):
    /// конец предложения, число предложений, латинские буквы, вхождение названия варианта,
    /// числа текста. Чистые функции над строкой. Вынесено из AdvisorPrompts как отдельная
    /// сущность (T111f8sa5).
    /// </summary>
    internal static class AnswerTextRules
    {
        /// <summary>Слово названия варианта считается совпадением от этой длины.</summary>
        private const int MinNameWordLength = 4;

        /// <summary>
        /// Заканчивается ли текст знаком конца предложения (точка, вопросительный и
        /// восклицательный знак, многоточие …); хвостовые пробелы не мешают. Оборванный по
        /// лимиту токенов ответ последним знаком точку иметь не может (specs/player/trial-history.md, раздел 5).
        /// </summary>
        public static bool EndsWithSentenceEnd(string text)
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
        public static int CountSentences(string text)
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
        public static bool HasLatinLetters(string text)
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
        public static bool ContainsVariantName(string answer, IReadOnlyList<string>? variantNames)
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
        public static List<string> WordTokens(string text)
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
        public static string Normalize(string text)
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
        public static List<string> ExtractNumbers(string text)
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

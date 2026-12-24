using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Текстовые правила ответа модели (T111f8sa5): предложения, латиница,
    /// слова и нормализация, числа текста, название варианта.</summary>
    public class AnswerTextRulesTests
    {
        [Fact]
        public void CountSentences_Boundaries()
        {
            Assert.Equal(3, AnswerTextRules.CountSentences("Раз. Два? Три!"));
            Assert.Equal(3, AnswerTextRules.CountSentences("Раз… Два… Три."));
            // Точка внутри числа границей не считается.
            Assert.Equal(1, AnswerTextRules.CountSentences("Итог 0.85 из 1."));
            // Куски без букв и цифр между границами предложениями не считаются.
            Assert.Equal(0, AnswerTextRules.CountSentences(" .. ! "));
        }

        [Fact]
        public void EndsWithSentenceEnd()
        {
            Assert.True(AnswerTextRules.EndsWithSentenceEnd("Текст."));
            Assert.True(AnswerTextRules.EndsWithSentenceEnd("Вопрос?"));
            Assert.True(AnswerTextRules.EndsWithSentenceEnd("Многоточие…"));
            Assert.True(AnswerTextRules.EndsWithSentenceEnd("Точка.   "));
            Assert.False(AnswerTextRules.EndsWithSentenceEnd("Без знака"));
            Assert.False(AnswerTextRules.EndsWithSentenceEnd("   "));
        }

        [Fact]
        public void HasLatinLetters()
        {
            Assert.True(AnswerTextRules.HasLatinLetters("Попробуй Locking"));
            Assert.False(AnswerTextRules.HasLatinLetters("Связка номер 3"));
        }

        [Fact]
        public void WordTokensAndNormalize()
        {
            Assert.Equal(new[] { "раз", "два", "3", "дня" }, AnswerTextRules.WordTokens("Раз-два, 3 дня"));
            Assert.Equal(new List<string>(), AnswerTextRules.WordTokens("…!"));
            Assert.Equal("связка3", AnswerTextRules.Normalize("Связка-3!"));
            Assert.Equal("", AnswerTextRules.Normalize(" · "));
        }

        [Fact]
        public void ExtractNumbers_DotsAndCommasInside()
        {
            Assert.Equal(new[] { "0.85", "3" }, AnswerTextRules.ExtractNumbers("Оценка 0.85, попыток 3."));
            Assert.Equal(new[] { "3,5" }, AnswerTextRules.ExtractNumbers("темп 3,5"));
            Assert.Equal(new[] { "1" }, AnswerTextRules.ExtractNumbers("Номер 1."));
            Assert.Equal(new List<string>(), AnswerTextRules.ExtractNumbers("без чисел"));
        }

        [Fact]
        public void ContainsVariantName_LongWordFromName()
        {
            var names = new[] { "Локинг · базовая связка 3" };
            Assert.True(AnswerTextRules.ContainsVariantName("Хорошая связка ждёт тебя. Потом повторим.", names));
            // Склонённые формы длинных слов не совпадают.
            Assert.False(AnswerTextRules.ContainsVariantName("Возьмите базовую связку. Потом повторим.", names));
        }

        [Fact]
        public void ContainsVariantName_ShortNameExactNormalized()
        {
            var names = new[] { "5" };
            // У названия без длинных слов — точное вхождение без знаков.
            Assert.True(AnswerTextRules.ContainsVariantName("Связка номер 5 готова. Потом повторим.", names));
            Assert.False(AnswerTextRules.ContainsVariantName("Пятая связка готова. Потом повторим.", names));
        }

        [Fact]
        public void ContainsVariantName_NullAndEmptyNames()
        {
            Assert.False(AnswerTextRules.ContainsVariantName("Любой текст тут.", null));
            Assert.False(AnswerTextRules.ContainsVariantName("Любой текст тут.", new[] { "", "  " }));
        }
    }
}

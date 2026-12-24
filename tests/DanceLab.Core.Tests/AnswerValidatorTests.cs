using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Проверка ответа модели (T111f8sa5): годные и негодные случаи по каждому
    /// правилу; в образце числа 1, 2 и 3.</summary>
    public class AnswerValidatorTests
    {
        private const string UserPrompt =
            "Варианты: 1. Локинг · базовая связка 3. 2. Чарльстон · базовая связка 1.";

        private static readonly string[] Names =
        {
            "Локинг · базовая связка 3",
            "Чарльстон · базовая связка 1"
        };

        [Fact]
        public void GoodAnswer_Passes()
        {
            var check = AnswerValidator.ValidateAnswer(
                "Первая связка подходит для начала. Потом попробуйте номер 2.", UserPrompt, Names);

            Assert.True(check.Ok);
            Assert.Equal("", check.Reason);
        }

        [Fact]
        public void EmptyText_Rejected()
        {
            Assert.Equal("Ответ модели пуст.", AnswerValidator.ValidateAnswer("", UserPrompt, Names).Reason);
            Assert.Equal("Ответ модели пуст.", AnswerValidator.ValidateAnswer("   ", UserPrompt, Names).Reason);
        }

        [Fact]
        public void TruncatedText_Rejected()
        {
            var check = AnswerValidator.ValidateAnswer(
                "Первая связка подходит для начала. Потом попробуйте номер 2", UserPrompt, Names);

            Assert.False(check.Ok);
            Assert.Equal("Текст оборван.", check.Reason);
        }

        [Fact]
        public void SentenceCount_Rejected()
        {
            var check = AnswerValidator.ValidateAnswer("Раз. Два. Три. Четыре. Пять.", UserPrompt, Names);

            Assert.False(check.Ok);
            Assert.Equal("Предложений 5, а должно быть от 2 до 4.", check.Reason);
        }

        [Fact]
        public void ThinkTag_Rejected()
        {
            var check = AnswerValidator.ValidateAnswer(
                "<think>План</think> Первая связка подходит для начала. Потом попробуйте номер 2.",
                UserPrompt, Names);

            Assert.False(check.Ok);
            Assert.Equal("В ответе есть скрытые рассуждения в теге think.", check.Reason);
        }

        [Fact]
        public void LatinLetters_Rejected()
        {
            var check = AnswerValidator.ValidateAnswer(
                "Первая связка Locking для начала. Потом попробуйте номер 2.", UserPrompt, Names);

            Assert.False(check.Ok);
            Assert.Equal("В ответе есть латинские буквы.", check.Reason);
        }

        [Fact]
        public void ForeignNumber_Rejected()
        {
            var check = AnswerValidator.ValidateAnswer(
                "Первая связка подходит для начала. Оценка 99 будет расти.", UserPrompt, Names);

            Assert.False(check.Ok);
            Assert.Equal("В ответе есть число, которого нет в рекомендациях: 99.", check.Reason);
        }

        [Fact]
        public void TooLong_Rejected()
        {
            var answer = "Первая связка подходит для начала. Потом попробуйте номер 2 и ещё "
                + new string('х', 600) + ".";

            var check = AnswerValidator.ValidateAnswer(answer, UserPrompt, Names);

            Assert.True(answer.Length > 600);
            Assert.False(check.Ok);
            Assert.StartsWith("Ответ длиннее", check.Reason);
        }
    }
}

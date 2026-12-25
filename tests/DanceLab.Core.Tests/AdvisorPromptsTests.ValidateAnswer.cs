using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class AdvisorPromptsTests
    {
        /// <summary>Годный ответ образца: два предложения, названия вариантов нового вида, числа из образца.</summary>
        [Fact]
        public void ValidateAnswer_GoodAnswer_Passes()
        {
            var (userPrompt, names) = Fixture();
            var answer = "Начните с танца „Локинг · базовая связка 3“: там есть прогресс, стоит закрепить. " +
                "Потом можно взять „Чарльстон · базовая связка 1“ — этот стиль ещё не пробовали.";

            var check = AdvisorPrompts.ValidateAnswer(answer, userPrompt, names);

            Assert.True(check.Ok);
            Assert.Equal("", check.Reason);
        }

        /// <summary>Ответ с названием нового вида (со «·» и строчной ступенью) принимается проверкой.</summary>
        [Fact]
        public void ValidateAnswer_NewNameForm_Accepted()
        {
            var (userPrompt, names) = Fixture();
            var answer = "Советую „Локинг · базовая связка 3“ — есть прогресс, стоит закрепить. " +
                "Следующим можно взять „Чарльстон · базовая связка 1“.";

            var check = AdvisorPrompts.ValidateAnswer(answer, userPrompt, names);

            Assert.True(check.Ok);
            Assert.Equal("", check.Reason);
        }

        [Fact]
        public void ValidateAnswer_OneSentence_Rejected()
        {
            var (userPrompt, names) = Fixture();
            var answer = "Начните с танца „Локинг · базовая связка 3“: там есть прогресс, стоит закрепить.";

            Assert.False(AdvisorPrompts.ValidateAnswer(answer, userPrompt, names).Ok);
        }

        [Fact]
        public void ValidateAnswer_FiveSentences_Rejected()
        {
            var (userPrompt, names) = Fixture();

            Assert.False(AdvisorPrompts.ValidateAnswer("Раз. Два. Три. Четыре. Пять.", userPrompt, names).Ok);
        }

        /// <summary>Число 99 в ответе не встречается в пользовательском образце — ответ не принят.</summary>
        [Fact]
        public void ValidateAnswer_ForeignNumber_Rejected()
        {
            var (userPrompt, names) = Fixture();
            var answer = "Начните с танца „Локинг · базовая связка 3“: там есть прогресс, стоит закрепить. " +
                "Оценка 99 говорит сама за себя.";

            Assert.False(AdvisorPrompts.ValidateAnswer(answer, userPrompt, names).Ok);
        }

        [Fact]
        public void ValidateAnswer_EmptyText_Rejected()
        {
            var (userPrompt, names) = Fixture();

            Assert.False(AdvisorPrompts.ValidateAnswer("", userPrompt, names).Ok);
            Assert.False(AdvisorPrompts.ValidateAnswer("   ", userPrompt, names).Ok);
        }

        [Fact]
        public void ValidateAnswer_ThinkTag_Rejected()
        {
            var (userPrompt, names) = Fixture();
            var answer = "<think>Модель размышляет</think> Начните с танца „Локинг · базовая связка 3“: там есть прогресс, стоит закрепить. " +
                "Потом можно взять „Чарльстон · базовая связка 1“.";

            Assert.False(AdvisorPrompts.ValidateAnswer(answer, userPrompt, names).Ok);
        }

        [Fact]
        public void ValidateAnswer_LatinLetters_Rejected()
        {
            var (userPrompt, names) = Fixture();
            var answer = "Начните с танца „Локинг · базовая связка 3“: там есть прогресс, стоит закрепить. " +
                "Потом станцуйте Locking шаг за шагом.";

            Assert.False(AdvisorPrompts.ValidateAnswer(answer, userPrompt, names).Ok);
        }

        /// <summary>Ни одного слова ни из одного названия варианта — ответ не принят.</summary>
        [Fact]
        public void ValidateAnswer_NoVariantName_Rejected()
        {
            var (userPrompt, names) = Fixture();
            var answer = "Стоит выбрать то, что нравится больше всего, и начать. Завтра получится ещё лучше.";

            Assert.False(AdvisorPrompts.ValidateAnswer(answer, userPrompt, names).Ok);
        }

        /// <summary>Годный по содержанию, но длиннее 600 знаков — не принят.</summary>
        [Fact]
        public void ValidateAnswer_TooLong_Rejected()
        {
            var (userPrompt, names) = Fixture();
            var answer = "Начните с танца „Локинг · базовая связка 3“: там есть прогресс, стоит закрепить. " +
                new string('х', 600) + ". Потом можно взять „Чарльстон · базовая связка 1“ и продолжить.";

            Assert.True(answer.Length > 600);
            Assert.False(AdvisorPrompts.ValidateAnswer(answer, userPrompt, names).Ok);
        }

        /// <summary>Ответ, оборванный по лимиту токенов (в конце нет знака конца предложения), не принят с причиной «Текст оборван.».</summary>
        [Fact]
        public void ValidateAnswer_TruncatedText_Rejected()
        {
            var (userPrompt, names) = Fixture();
            var answer = "Начните с танца „Локинг · базовая связка 3“: там есть прогресс, стоит закрепить. " +
                "Потом можно взять „Чарльстон · базовая связка 1“";

            var check = AdvisorPrompts.ValidateAnswer(answer, userPrompt, names);

            Assert.False(check.Ok);
            Assert.Equal("Текст оборван.", check.Reason);
        }
    }
}

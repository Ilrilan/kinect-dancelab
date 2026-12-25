using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class AdvisorPromptsTests
    {
        /// <summary>Пользовательский образец на фикстуре — буквальный текст целиком, со всеми переводами строк.</summary>
        [Fact]
        public void BuildUserPrompt_Fixture_LiteralText()
        {
            var (userPrompt, _) = Fixture();

            var expected =
                "Сводка игрока: попыток 8. Стили: Джаз — средний итог 57, последний 54; " +
                "Локинг — средний итог 75, последний 50. Сегодня танцевали: Локинг · базовая связка 3.\n" +
                "Варианты на следующую тренировку (порядок уже выбран):\n" +
                "1. Локинг · базовая связка 3 — есть прогресс, стоит закрепить (последняя оценка 70 %, попыток 2).\n" +
                "2. Локинг · Locking Encore — связка получилась, попробуйте следующую ступень (ещё не танцевали).\n" +
                "3. Чарльстон · базовая связка 1 — стиль ещё не пробовали (ещё не танцевали).\n" +
                "Совет: назови вариант, с которого начать, и почему; можно добавить один следующий вариант.";

            Assert.Equal(expected, userPrompt);
        }

        /// <summary>Кусок образца от «Сегодня танцевали:» до конца строки.</summary>
        private static string TodayLine(string userPrompt)
        {
            var start = userPrompt.IndexOf("Сегодня танцевали:", StringComparison.Ordinal);
            var end = userPrompt.IndexOf('\n', start);
            return userPrompt.Substring(start, end - start);
        }

        /// <summary>Сегодняшняя попытка фикстуры (a3, базовая связка 3) названа полным названием той же функцией.</summary>
        [Fact]
        public void BuildUserPrompt_TodayAttempt_UsesFullName()
        {
            var (userPrompt, _) = Fixture();

            Assert.Equal("Сегодня танцевали: " +
                AdvisorPrompts.RecommendationName("Локинг", false, false, "3", "Lock It Up") + ".",
                TodayLine(userPrompt));
        }

        /// <summary>Две попытки одного танца сегодня — в строке «Сегодня танцевали» одно название.</summary>
        [Fact]
        public void BuildUserPrompt_SameDanceTwiceToday_OneName()
        {
            var catalog = Catalog();
            var history = new List<AttemptRecord>
            {
                A("b3", DateTime.Now.Date.AddHours(10), 0.50),
                A("b3", DateTime.Now.Date.AddHours(11), 0.60)
            };
            var summary = AttemptHistory.Summary(history);
            var picks = Recommendations.Build(history, catalog, DateTime.Now.Date);

            var userPrompt = AdvisorPrompts.BuildUserPrompt(summary, history, picks, catalog);

            Assert.Equal("Сегодня танцевали: Локинг · базовая связка 3.", TodayLine(userPrompt));
        }
    }
}

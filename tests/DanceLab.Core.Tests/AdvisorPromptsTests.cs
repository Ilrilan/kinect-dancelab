using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Работа с текстом модели (specs/player/trial-history.md, раздел 5, S9, S11): системный
    /// образец, названия вариантов, пользовательский образец на фикстуре (буквальный текст),
    /// проверка ответа на годных и негодных случаях, шаблонная фраза.
    /// </summary>
    public class AdvisorPromptsTests
    {
        /// <summary>Каталог фикстуры: два стиля с попытками и Чарльстон без попыток (для правила 5).</summary>
        private static IReadOnlyList<DanceRef> Catalog()
        {
            return new List<DanceRef>
            {
                new DanceRef("b3", "LO", "Локинг", false, false, "3", 154.5, "Metallic Funk"),
                new DanceRef("a3", "LO", "Локинг", true, false, "3", 160.0, "Lock It Up"),
                new DanceRef("f1", "LO", "Локинг", false, true, "", 210.0, "Locking Grand Finale"),
                new DanceRef("f2", "LO", "Локинг", false, true, "", 205.0, "Locking Encore"),
                new DanceRef("c1", "CH", "Чарльстон", false, false, "1", 148.0, "Charleston Bounce"),
                new DanceRef("j1", "JB", "Джаз", false, false, "1", 132.0, "Jazz Roots")
            };
        }

        /// <summary>История фикстуры: локинг с ростом и освоенный полный танец, убывающий джаз, продвинутая сегодня.</summary>
        private static IReadOnlyList<TrialAttempt> History()
        {
            return new List<TrialAttempt>
            {
                A("f1", DateTime.Now.AddDays(-16), 0.90),
                A("f1", DateTime.Now.AddDays(-15), 0.92),
                A("f1", DateTime.Now.AddDays(-14), 0.95),
                A("b3", DateTime.Now.AddDays(-7), 0.55),
                A("b3", DateTime.Now.AddDays(-5), 0.70),
                A("j1", DateTime.Now.AddDays(-4), 0.60),
                A("j1", DateTime.Now.AddDays(-3), 0.54),
                A("a3", DateTime.Now, 0.50)
            };
        }

        /// <summary>Оконченная попытка фикстуры; стиль и название берутся по seq.</summary>
        private static TrialAttempt A(string seq, DateTime t, double total)
        {
            var style = seq == "c1" ? "CH" : seq == "j1" ? "JB" : "LO";
            var title = seq switch
            {
                "b3" => "Metallic Funk",
                "a3" => "Lock It Up",
                "f1" => "Locking Grand Finale",
                "f2" => "Locking Encore",
                "c1" => "Charleston Bounce",
                _ => "Jazz Roots"
            };
            return new TrialAttempt(t, seq, style, "basic", "3", title, total, 1, 0.8, 120.0, 1.0, true);
        }

        /// <summary>Пользовательский образец и названия вариантов фикстуры (общие для проверок ответа).</summary>
        private static (string UserPrompt, IReadOnlyList<string> Names) Fixture()
        {
            var history = History();
            var catalog = Catalog();
            var summary = TrialHistory.Summary(history);
            var picks = Recommendations.Build(history, catalog, DateTime.Now.Date);
            return (AdvisorPrompts.BuildUserPrompt(summary, history, picks, catalog), PickNames(picks, catalog));
        }

        /// <summary>Названия вариантов по каталогу в порядке списка.</summary>
        private static IReadOnlyList<string> PickNames(IReadOnlyList<Recommendation> picks,
            IReadOnlyList<DanceRef> catalog)
        {
            var names = new List<string>();
            foreach (var pick in picks)
            {
                foreach (var dance in catalog)
                {
                    if (dance.Seq == pick.Seq)
                    {
                        names.Add(AdvisorPrompts.RecommendationName(dance));
                        break;
                    }
                }
            }

            return names;
        }

        [Fact]
        public void SystemPrompt_IsVerbatim()
        {
            Assert.Equal("Ты — наставник танцевальной игры DanceLab. Пиши по-русски ровно два-три предложения. " +
                "Советуй только варианты из списка игрока, называй их так, как в списке. " +
                "Используй только сведения из сообщения: не придумывай числа, названия и факты. " +
                "Без обещаний и оценок личности. Дружелюбно и коротко.", AdvisorPrompts.SystemPrompt);
        }

        [Fact]
        public void RecommendationName_ThreeLevels()
        {
            Assert.Equal("Локинг · базовая связка 3",
                AdvisorPrompts.RecommendationName(new DanceRef("b3", "LO", "Локинг", false, false, "3", 120.0, "X")));
            Assert.Equal("Локинг · продвинутая связка 3",
                AdvisorPrompts.RecommendationName(new DanceRef("a3", "LO", "Локинг", true, false, "3", 120.0, "X")));
            Assert.Equal("Брейк · AlphaTeam",
                AdvisorPrompts.RecommendationName(new DanceRef("f1", "BR", "Брейк", false, true, "", 120.0, "AlphaTeam")));
        }

        /// <summary>Полный танец без названия: с номером «Танец N», без номера просто «Танец».</summary>
        [Fact]
        public void RecommendationName_FullWithoutTitle()
        {
            Assert.Equal("Локинг · Танец 3",
                AdvisorPrompts.RecommendationName(new DanceRef("f1", "LO", "Локинг", false, true, "3", 120.0, "")));
            Assert.Equal("Локинг · Танец",
                AdvisorPrompts.RecommendationName(new DanceRef("f2", "LO", "Локинг", false, true, "", 120.0, "")));
        }

        /// <summary>Перегрузка по частям даёт тот же текст, что перегрузка по DanceRef.</summary>
        [Fact]
        public void RecommendationName_PartsOverload_MatchesDanceRef()
        {
            var dances = new[]
            {
                new DanceRef("b3", "LO", "Локинг", false, false, "3", 120.0, "Metallic Funk"),
                new DanceRef("a3", "LO", "Локинг", true, false, "3", 120.0, "Lock It Up"),
                new DanceRef("f1", "BR", "Брейк", false, true, "", 120.0, "AlphaTeam"),
                new DanceRef("f2", "LO", "Локинг", false, true, "3", 120.0, ""),
                new DanceRef("f3", "LO", "Локинг", false, true, "", 120.0, "")
            };
            foreach (var dance in dances)
            {
                Assert.Equal(AdvisorPrompts.RecommendationName(dance),
                    AdvisorPrompts.RecommendationName(dance.GenreName, dance.Advanced, dance.Full,
                        dance.TypeNo, dance.Title));
            }
        }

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
            var history = new List<TrialAttempt>
            {
                A("b3", DateTime.Now.Date.AddHours(10), 0.50),
                A("b3", DateTime.Now.Date.AddHours(11), 0.60)
            };
            var summary = TrialHistory.Summary(history);
            var picks = Recommendations.Build(history, catalog, DateTime.Now.Date);

            var userPrompt = AdvisorPrompts.BuildUserPrompt(summary, history, picks, catalog);

            Assert.Equal("Сегодня танцевали: Локинг · базовая связка 3.", TodayLine(userPrompt));
        }

        /// <summary>Пустая ссылка вместо номера или названия читается как пустая строка, без исключения;
        /// у связки без номера нет пробела на конце.</summary>
        [Fact]
        public void RecommendationName_PartsOverload_NullParts_NoException()
        {
            Assert.Equal("Локинг · базовая связка",
                AdvisorPrompts.RecommendationName("Локинг", false, false, null, null));
            Assert.Equal("Локинг · продвинутая связка",
                AdvisorPrompts.RecommendationName("Локинг", true, false, null, "Metallic Funk"));
            Assert.Equal("Локинг · Танец",
                AdvisorPrompts.RecommendationName("Локинг", false, true, null, null));
        }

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

        /// <summary>Шаблонная фраза для одного варианта — буквальный текст (кавычки „ и “).</summary>
        [Fact]
        public void FallbackText_OnePick_Literal()
        {
            var picks = new[] { new Recommendation("b3", RecommendationReason.Progress, 0.70, 2) };

            var text = AdvisorPrompts.FallbackText(picks, Catalog());

            Assert.Equal("Начните с танца \u201EЛокинг · базовая связка 3\u201C — есть прогресс, стоит закрепить.", text);
        }

        /// <summary>Шаблонная фраза для двух вариантов — буквальный текст; третий не входит.</summary>
        [Fact]
        public void FallbackText_TwoPicks_Literal()
        {
            var picks = new[]
            {
                new Recommendation("b3", RecommendationReason.Progress, 0.70, 2),
                new Recommendation("c1", RecommendationReason.NewStyle, double.NaN, 0),
                new Recommendation("f2", RecommendationReason.NextStep, double.NaN, 0)
            };

            var text = AdvisorPrompts.FallbackText(picks, Catalog());

            Assert.Equal("Начните с танца \u201EЛокинг · базовая связка 3\u201C — есть прогресс, стоит закрепить. " +
                "Потом возьмите \u201EЧарльстон · базовая связка 1\u201C — стиль ещё не пробовали.", text);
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

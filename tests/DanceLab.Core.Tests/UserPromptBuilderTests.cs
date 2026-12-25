using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Пользовательский образец (T111f8sa5): сводка, танцы сегодняшнего дня
    /// с повторами, варианты с числами, пустые разделы. Дата «сегодня» — параметр.</summary>
    public class UserPromptBuilderTests
    {
        private static readonly DateTime Today = new DateTime(2026, 12, 24);

        /// <summary>Время попытки в местном времени: ToLocalTime() его не сдвигает.</summary>
        private static DateTime Local(int day, int hour)
        {
            return new DateTime(2026, 12, day, hour, 0, 0, DateTimeKind.Local);
        }

        private static AttemptRecord A(string seq, string style, string typeNo, string title, DateTime t, double total)
        {
            return new AttemptRecord(t, seq, style, "basic", typeNo, title, total, 1, 0.8, 120.0, 1.0, true);
        }

        private static IReadOnlyList<DanceRef> Catalog()
        {
            return new List<DanceRef>
            {
                new DanceRef("b3", "LO", "Локинг", false, false, "3", 154.5, "Metallic Funk"),
                new DanceRef("c1", "CH", "Чарльстон", false, false, "1", 148.0, "Charleston Bounce")
            };
        }

        private const string AdviceLine =
            "Совет: назови вариант, с которого начать, и почему; можно добавить один следующий вариант.";

        /// <summary>Полный образец на фикстуре: два стиля в сводке, один танец сегодня, один вариант.</summary>
        [Fact]
        public void Build_Fixture_LiteralText()
        {
            var attempts = new List<AttemptRecord>
            {
                A("c1", "CH", "1", "Charleston Bounce", Local(23, 9), 0.50),
                A("b3", "LO", "3", "Metallic Funk", Local(22, 10), 0.50),
                A("b3", "LO", "3", "Metallic Funk", Local(23, 11), 0.55),
                A("b3", "LO", "3", "Metallic Funk", Local(24, 12), 0.60)
            };
            var summary = new HistorySummary(4, new List<StyleTotals>
            {
                new StyleTotals("CH", 1, 0.50, 0.50),
                new StyleTotals("LO", 3, 0.55, 0.60)
            }, attempts);
            var picks = new[] { new Recommendation("b3", RecommendationReason.Progress, 0.60, 3) };

            var text = UserPromptBuilder.Build(summary, attempts, picks, Catalog(), Today);

            Assert.Equal("Сводка игрока: попыток 4. Стили: Чарльстон — средний итог 50, последний 50; " +
                "Локинг — средний итог 55, последний 60. Сегодня танцевали: Локинг · базовая связка 3.\n" +
                "Варианты на следующую тренировку (порядок уже выбран):\n" +
                "1. Локинг · базовая связка 3 — есть прогресс, стоит закрепить (последняя оценка 60 %, попыток 3).\n" +
                AdviceLine, text);
        }

        /// <summary>Пустые разделы читаются подсказками: «нет», «никакой танец»; список вариантов пуст.</summary>
        [Fact]
        public void Build_Nulls_HintsInsteadOfSections()
        {
            var text = UserPromptBuilder.Build(null, null, null, null, Today);

            Assert.Equal("Сводка игрока: попыток 0. Стили: нет. Сегодня танцевали: никакой танец.\n" +
                "Варианты на следующую тренировку (порядок уже выбран):\n" + AdviceLine, text);
        }

        /// <summary>Две попытки одного танца сегодня — название один раз; второй танец добавляется следом.</summary>
        [Fact]
        public void Build_TodayAttempts_DedupByName()
        {
            var attempts = new List<AttemptRecord>
            {
                A("b3", "LO", "3", "Metallic Funk", Local(24, 10), 0.50),
                A("b3", "LO", "3", "Metallic Funk", Local(24, 11), 0.60),
                A("c1", "CH", "1", "Charleston Bounce", Local(24, 12), 0.40)
            };
            var summary = new HistorySummary(3, new List<StyleTotals>(), attempts);

            var text = UserPromptBuilder.Build(summary, attempts, new Recommendation[0], Catalog(), Today);

            Assert.Equal("Сводка игрока: попыток 3. Стили: нет. " +
                "Сегодня танцевали: Локинг · базовая связка 3, Чарльстон · базовая связка 1.\n" +
                "Варианты на следующую тренировку (порядок уже выбран):\n" + AdviceLine, text);
        }

        /// <summary>Варианты: проценты целыми с округлением от нуля, без попыток — «ещё не танцевали»,
        /// вариант вне каталога называется по seq.</summary>
        [Fact]
        public void Build_Picks_PercentNotDancedAndUnknownSeq()
        {
            var picks = new[]
            {
                new Recommendation("b3", RecommendationReason.Progress, 0.725, 3),
                new Recommendation("c1", RecommendationReason.NewStyle, double.NaN, 0),
                new Recommendation("zz", RecommendationReason.ManyErrors, double.NaN, 0)
            };

            var text = UserPromptBuilder.Build(null, null, picks, Catalog(), Today);

            Assert.Equal("Сводка игрока: попыток 0. Стили: нет. Сегодня танцевали: никакой танец.\n" +
                "Варианты на следующую тренировку (порядок уже выбран):\n" +
                "1. Локинг · базовая связка 3 — есть прогресс, стоит закрепить (последняя оценка 73 %, попыток 3).\n" +
                "2. Чарльстон · базовая связка 1 — стиль ещё не пробовали (ещё не танцевали).\n" +
                "3. zz — много грубых ошибок, начните с базы (ещё не танцевали).\n" +
                AdviceLine, text);
        }
    }
}

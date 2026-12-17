using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Правила рекомендаций (specs/player/trial-history.md, разделы 4 и 8): каждое правило —
    /// своей фикстурой с буквальным ожидаемым списком; приоритет правил, запрет танца,
    /// танцеванного сегодня, отсутствие следующей ступени, отсечение четвёртого варианта.
    /// </summary>
    public class RecommendationsTests
    {
        /// <summary>Сегодня в тестах — 17.12.2026 (местная дата параметром, время машины не участвует).</summary>
        private static readonly DateTime TodayLocal = new DateTime(2026, 12, 17);

        /// <summary>Полдень местного дня минус заданное число дней, в UTC: ToLocalTime даёт тот же полдень.</summary>
        private static DateTime UtcDaysAgo(int days)
        {
            return new DateTime(2026, 12, 17, 12, 0, 0, DateTimeKind.Local).AddDays(-days).ToUniversalTime();
        }

        /// <summary>Базовая связка стиля с номером по умолчанию «3»; полный танец — full: true, номер пустой.</summary>
        private static DanceRef D(string seq, string genreCode, string genreName, bool advanced = false,
            bool full = false, string typeNo = "3", string title = "Название")
        {
            return new DanceRef(seq, genreCode, genreName, advanced, full, typeNo, 120.0, title);
        }

        /// <summary>Оконченная попытка танца: итог переменный, число ошибок — параметром, остальное — постоянное.</summary>
        private static TrialAttempt A(string seq, DateTime t, double total, int errors = 1, bool done = true)
        {
            return new TrialAttempt(t, seq, "LO", "basic", "3", "Название", total, errors, 0.8, 120.0, 1.0, done);
        }

        /// <summary>Буквальная сверка одного варианта.</summary>
        private static void AssertPick(Recommendation pick, string seq, RecommendationReason reason,
            double lastTotal01, int attempts)
        {
            Assert.Equal(seq, pick.Seq);
            Assert.Equal(reason, pick.Reason);
            Assert.Equal(lastTotal01, pick.LastTotal01);
            Assert.Equal(attempts, pick.Attempts);
        }

        /// <summary>Правило 1: две попытки с ростом ниже цели — по величине прогресса, по убыванию.</summary>
        [Fact]
        public void Rule1_Progress_OrderByProgressDesc()
        {
            var catalog = new[]
            {
                D("b3", "LO", "Локинг"),
                D("b1", "LO", "Локинг", typeNo: "1")
            };
            var history = new[]
            {
                A("b1", UtcDaysAgo(7), 0.40),
                A("b1", UtcDaysAgo(5), 0.44),
                A("b3", UtcDaysAgo(7), 0.55),
                A("b3", UtcDaysAgo(5), 0.70)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Equal(2, picks.Count);
            AssertPick(picks[0], "b3", RecommendationReason.Progress, 0.70, 2);
            AssertPick(picks[1], "b1", RecommendationReason.Progress, 0.44, 2);
        }

        /// <summary>Правило 2: лучшая ниже цели, последняя попытка семь дней назад и раньше; свежий танец не входит.</summary>
        [Fact]
        public void Rule2_Stale_OldestFirst_FreshExcluded()
        {
            var catalog = new[]
            {
                D("s1", "LO", "Локинг"),
                D("s2", "LO", "Локинг"),
                D("s3", "LO", "Локинг"),
                D("fresh", "LO", "Локинг")
            };
            // Пары попыток убывающие, чтобы правила 1 (рост) ни один танец не забрал.
            var history = new[]
            {
                A("s1", UtcDaysAgo(16), 0.50),
                A("s2", UtcDaysAgo(14), 0.57),
                A("s2", UtcDaysAgo(13), 0.55),
                A("s3", UtcDaysAgo(11), 0.65),
                A("s3", UtcDaysAgo(8), 0.60),
                A("fresh", UtcDaysAgo(2), 0.50)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Equal(3, picks.Count);
            AssertPick(picks[0], "s1", RecommendationReason.Stale, 0.50, 1);
            AssertPick(picks[1], "s2", RecommendationReason.Stale, 0.55, 2);
            AssertPick(picks[2], "s3", RecommendationReason.Stale, 0.60, 2);
        }

        /// <summary>Правило 3 у базовой связки: продвинутая того же стиля с тем же номером, чужой номер не берётся.</summary>
        [Fact]
        public void Rule3_Basic_GivesAdvancedWithSameNumber()
        {
            var catalog = new[]
            {
                D("b3", "LO", "Локинг"),
                D("a3", "LO", "Локинг", advanced: true),
                D("a4", "LO", "Локинг", advanced: true, typeNo: "4")
            };
            var history = new[]
            {
                A("b3", UtcDaysAgo(10), 0.90),
                A("b3", UtcDaysAgo(9), 0.92),
                A("b3", UtcDaysAgo(8), 0.95)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Single(picks);
            AssertPick(picks[0], "a3", RecommendationReason.NextStep, double.NaN, 0);
        }

        /// <summary>Правило 3 у продвинутой связки: полный танец стиля с наименьшим числом попыток.</summary>
        [Fact]
        public void Rule3_Advanced_GivesFullWithFewestAttempts()
        {
            var catalog = new[]
            {
                D("a3", "LO", "Локинг", advanced: true),
                D("fA", "LO", "Локинг", full: true, typeNo: ""),
                D("fB", "LO", "Локинг", full: true, typeNo: ""),
                D("fC", "LO", "Локинг", full: true, typeNo: "")
            };
            var history = new[]
            {
                A("a3", UtcDaysAgo(10), 0.86),
                A("a3", UtcDaysAgo(9), 0.88),
                A("a3", UtcDaysAgo(8), 0.90),
                A("fB", UtcDaysAgo(5), 0.30),
                A("fC", UtcDaysAgo(12), 0.50),
                A("fC", UtcDaysAgo(5), 0.45)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Single(picks);
            AssertPick(picks[0], "fA", RecommendationReason.NextStep, double.NaN, 0);
        }

        /// <summary>
        /// Правило 3 у полного танца с тремя попытками не ниже 0,85: другой полный танец того же
        /// стиля с наименьшим числом попыток; сам источник следующим шагом не становится.
        /// </summary>
        [Fact]
        public void Rule3_Full_GivesOtherFullWithFewestAttempts()
        {
            var catalog = new[]
            {
                D("fA", "LO", "Локинг", full: true, typeNo: ""),
                D("fB", "LO", "Локинг", full: true, typeNo: ""),
                D("fC", "LO", "Локинг", full: true, typeNo: "")
            };
            var history = new[]
            {
                A("fA", UtcDaysAgo(10), 0.86),
                A("fA", UtcDaysAgo(9), 0.88),
                A("fA", UtcDaysAgo(8), 0.90),
                A("fB", UtcDaysAgo(5), 0.30),
                A("fC", UtcDaysAgo(12), 0.50),
                A("fC", UtcDaysAgo(5), 0.45)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Single(picks);
            AssertPick(picks[0], "fB", RecommendationReason.NextStep, 0.30, 1);
        }

        /// <summary>Базовая связка освоена, продвинутой с тем же номером в каталоге нет — правило 3 не даёт варианта.</summary>
        [Fact]
        public void Rule3_BasicWithoutAdvanced_NotOffered()
        {
            var catalog = new[] { D("b3", "LO", "Локинг") };
            var history = new[]
            {
                A("b3", UtcDaysAgo(10), 0.90),
                A("b3", UtcDaysAgo(9), 0.92),
                A("b3", UtcDaysAgo(8), 0.95)
            };

            Assert.Empty(Recommendations.Build(history, catalog, TodayLocal));
        }

        /// <summary>Правило 4: больше пяти грубых ошибок в последней попытке продвинутой связки — базовая с тем же номером.</summary>
        [Fact]
        public void Rule4_ManyErrors_GivesBasicWithSameNumber()
        {
            var catalog = new[]
            {
                D("b3", "LO", "Локинг"),
                D("a3", "LO", "Локинг", advanced: true)
            };
            var history = new[] { A("a3", UtcDaysAgo(3), 0.40, errors: 7) };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Single(picks);
            AssertPick(picks[0], "b3", RecommendationReason.ManyErrors, double.NaN, 0);
        }

        /// <summary>Ровно пять грубых ошибок правило 4 не считает («больше пяти»).</summary>
        [Fact]
        public void Rule4_FiveErrors_NotEnough()
        {
            var catalog = new[]
            {
                D("b3", "LO", "Локинг"),
                D("a3", "LO", "Локинг", advanced: true)
            };
            var history = new[] { A("a3", UtcDaysAgo(3), 0.40, errors: 5) };

            Assert.Empty(Recommendations.Build(history, catalog, TodayLocal));
        }

        /// <summary>Продвинутая связка с ошибками, но базовой с тем же номером в каталоге нет — правило 4 не даёт варианта.</summary>
        [Fact]
        public void Rule4_AdvancedWithoutBasic_NotOffered()
        {
            var catalog = new[]
            {
                D("a3", "LO", "Локинг", advanced: true),
                D("b4", "LO", "Локинг", typeNo: "4")
            };
            var history = new[] { A("a3", UtcDaysAgo(3), 0.40, errors: 7) };

            Assert.Empty(Recommendations.Build(history, catalog, TodayLocal));
        }

        /// <summary>Правило 5: стиль без оконченных попыток — первая по порядку каталога базовая связка; идёт после правила 1.</summary>
        [Fact]
        public void Rule5_NewStyle_FirstBasicOfStyle_AfterRule1()
        {
            var catalog = new[]
            {
                D("b1", "LO", "Локинг", typeNo: "1"),
                D("c1", "CH", "Чарльстон", typeNo: "1"),
                D("c2", "CH", "Чарльстон", typeNo: "2"),
                D("fch", "CH", "Чарльстон", full: true, typeNo: "")
            };
            var history = new[]
            {
                A("b1", UtcDaysAgo(3), 0.50),
                A("b1", UtcDaysAgo(2), 0.55)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Equal(2, picks.Count);
            AssertPick(picks[0], "b1", RecommendationReason.Progress, 0.55, 2);
            AssertPick(picks[1], "c1", RecommendationReason.NewStyle, double.NaN, 0);
        }

        /// <summary>
        /// Приоритет: танец, подходящий и под правило 1, и под правило 2, встречается один раз
        /// с причиной Progress и стоит раньше танца чистого правила 2.
        /// </summary>
        [Fact]
        public void Priority_Rule1BeatsRule2_SingleEntry()
        {
            var catalog = new[]
            {
                D("d1", "LO", "Локинг"),
                D("d2", "LO", "Локинг")
            };
            var history = new[]
            {
                A("d1", UtcDaysAgo(16), 0.40),
                A("d1", UtcDaysAgo(14), 0.44),
                A("d2", UtcDaysAgo(8), 0.50)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Equal(2, picks.Count);
            AssertPick(picks[0], "d1", RecommendationReason.Progress, 0.44, 2);
            AssertPick(picks[1], "d2", RecommendationReason.Stale, 0.50, 1);
        }

        /// <summary>Танец с оконченной попыткой сегодня не предлагается, даже когда правило срабатывает.</summary>
        [Fact]
        public void TodayDance_NotOffered()
        {
            var basicCatalog = new[]
            {
                D("b3", "LO", "Локинг"),
                D("a3", "LO", "Локинг", advanced: true)
            };
            var basicHistory = new[]
            {
                A("b3", UtcDaysAgo(2), 0.55),
                A("b3", UtcDaysAgo(0), 0.70)
            };
            Assert.Empty(Recommendations.Build(basicHistory, basicCatalog, TodayLocal));

            // Вариант следующей ступени, танцеванный сегодня, тоже не предлагается.
            var fullCatalog = new[]
            {
                D("fA", "LO", "Локинг", full: true, typeNo: ""),
                D("fB", "LO", "Локинг", full: true, typeNo: "")
            };
            var fullHistory = new[]
            {
                A("fA", UtcDaysAgo(10), 0.86),
                A("fA", UtcDaysAgo(9), 0.88),
                A("fA", UtcDaysAgo(8), 0.90),
                A("fB", UtcDaysAgo(0), 0.90)
            };
            Assert.Empty(Recommendations.Build(fullHistory, fullCatalog, TodayLocal));
        }

        /// <summary>Четвёртый по порядку вариант в список не попадает (правило 1 даёт четыре кандидата).</summary>
        [Fact]
        public void FourthVariant_NotIncluded()
        {
            var catalog = new[]
            {
                D("p1", "LO", "Локинг"),
                D("p2", "LO", "Локинг"),
                D("p3", "LO", "Локинг"),
                D("p4", "LO", "Локинг")
            };
            var history = new[]
            {
                A("p1", UtcDaysAgo(10), 0.40),
                A("p1", UtcDaysAgo(8), 0.44),
                A("p2", UtcDaysAgo(10), 0.50),
                A("p2", UtcDaysAgo(8), 0.55),
                A("p3", UtcDaysAgo(10), 0.60),
                A("p3", UtcDaysAgo(8), 0.66),
                A("p4", UtcDaysAgo(10), 0.70),
                A("p4", UtcDaysAgo(8), 0.80)
            };

            var picks = Recommendations.Build(history, catalog, TodayLocal);

            Assert.Equal(3, picks.Count);
            AssertPick(picks[0], "p4", RecommendationReason.Progress, 0.80, 2);
            AssertPick(picks[1], "p3", RecommendationReason.Progress, 0.66, 2);
            AssertPick(picks[2], "p2", RecommendationReason.Progress, 0.55, 2);
        }

        /// <summary>Материала нет — пустой список: пустые история и каталог.</summary>
        [Fact]
        public void NoMaterial_EmptyList()
        {
            Assert.Empty(Recommendations.Build(new TrialAttempt[0], new DanceRef[0], TodayLocal));
            Assert.Empty(Recommendations.Build(new List<TrialAttempt>(), new List<DanceRef>(), TodayLocal));
        }

        /// <summary>Тексты причин по-русски, дословно из раздела 4.</summary>
        [Fact]
        public void ReasonTexts_Literal()
        {
            Assert.Equal("есть прогресс, стоит закрепить",
                Recommendations.RecommendationReasonText(RecommendationReason.Progress));
            Assert.Equal("давно не танцевали, оценка была низкой",
                Recommendations.RecommendationReasonText(RecommendationReason.Stale));
            Assert.Equal("связка получилась, попробуйте следующую ступень",
                Recommendations.RecommendationReasonText(RecommendationReason.NextStep));
            Assert.Equal("много грубых ошибок, начните с базы",
                Recommendations.RecommendationReasonText(RecommendationReason.ManyErrors));
            Assert.Equal("стиль ещё не пробовали",
                Recommendations.RecommendationReasonText(RecommendationReason.NewStyle));
        }
    }
}

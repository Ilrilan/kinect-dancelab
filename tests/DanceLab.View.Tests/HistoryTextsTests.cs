// HistoryTextsTests.cs — проверки текстов «Истории» и «Что потренировать» (T111f8sl21): строка
// попытки, название танца, проценты, строка варианта, название танца каталога. Без окна.

using System;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public sealed class HistoryTextsTests
    {
        private static AttemptRecord Attempt(DateTime t, double total, int errors, bool done)
        {
            return new AttemptRecord(t, "s14", "LO", "basic", "14", "Связка 14",
                total, errors, 0.8, 42.0, 1.0, done);
        }

        [Fact]
        public void Pct_shows_whole_percent_with_sign()
        {
            Assert.Equal("72\u00A0%", HistoryTexts.Pct(0.72)); // пробел перед «%» неразрывный (ux-profiles 4)
            Assert.Equal("50\u00A0%", HistoryTexts.Pct(0.5));
        }

        [Fact]
        public void DanceLabel_builds_name_with_genre_first()
        {
            var attempt = Attempt(new DateTime(2026, 1, 10, 12, 0, 0, DateTimeKind.Local), 0.72, 2, true);
            Assert.Equal(
                AdvisorPrompts.RecommendationName(
                    RecordCatalog.GenreName("LO"), false, false, "14", "Связка 14"),
                HistoryTexts.DanceLabel(attempt));
        }

        [Fact]
        public void HistoryRowText_joins_time_dance_result_errors()
        {
            var attempt = Attempt(new DateTime(2026, 1, 10, 12, 0, 0, DateTimeKind.Local), 0.72, 2, true);
            var dance = AdvisorPrompts.RecommendationName(
                RecordCatalog.GenreName("LO"), false, false, "14", "Связка 14");
            Assert.Equal(
                "10.01 12:00 · " + dance + " · 72\u00A0% · грубых ошибок 2",
                HistoryTexts.HistoryRowText(attempt));
        }

        [Fact]
        public void HistoryRowText_marks_unfinished_attempt()
        {
            var attempt = Attempt(new DateTime(2026, 1, 10, 12, 0, 0, DateTimeKind.Local), 0.3, 0, false);
            Assert.Contains("не окончена", HistoryTexts.HistoryRowText(attempt));
        }

        [Fact]
        public void DanceRefTitle_returns_kernel_name_for_catalog_dance()
        {
            var dance = new DanceRef("s14", "LO", "Локинг", false, false, "14", 120.0, "Связка 14");
            Assert.Equal(
                AdvisorPrompts.RecommendationName(dance),
                HistoryTexts.DanceRefTitle(dance));
        }

        [Fact]
        public void RecommendRowText_uses_catalog_title_and_last_score()
        {
            var dance = new DanceRef("s14", "LO", "Локинг", false, false, "14", 120.0, "Связка 14");
            var pick = new Recommendation("s14", RecommendationReason.Progress, 0.64, 5);
            var row = HistoryTexts.RecommendRowText(pick, dance);
            Assert.StartsWith(HistoryTexts.DanceRefTitle(dance) + ": ", row);
            Assert.EndsWith("Последняя оценка 64\u00A0%, попыток 5", row);
        }

        [Fact]
        public void RecommendRowText_shows_reason_and_numbers_with_non_breaking_space_before_pct()
        {
            var pick = new Recommendation("s14", RecommendationReason.Progress, 0.64, 5);
            var row = HistoryTexts.RecommendRowText(pick, null);
            Assert.Contains(Recommendations.RecommendationReasonText(RecommendationReason.Progress), row); // причина тем же построителем, что и на экране
            Assert.Contains("Последняя оценка 64\u00A0%, попыток 5", row); // неразрывный пробел перед «%» (T112z-g1)
        }

        [Fact]
        public void RecommendRowText_without_catalog_tells_no_dances_yet()
        {
            var pick = new Recommendation("s31", RecommendationReason.NewStyle, double.NaN, 0);
            var row = HistoryTexts.RecommendRowText(pick, null);
            Assert.StartsWith("s31: ", row);
            Assert.EndsWith("ещё не танцевали", row);
        }
    }
}

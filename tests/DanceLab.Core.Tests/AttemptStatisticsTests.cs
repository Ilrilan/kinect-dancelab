using System;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Поверхность показателей и сводки AttemptStatistics (T111f8sa6): показатели танца на
    /// буквальных числах, исключение неоконченных и показов, сводка по стилям по алфавиту.
    /// </summary>
    public class AttemptStatisticsTests
    {
        [Fact]
        public void DanceMetrics_NoFinished_AllNull()
        {
            var metrics = AttemptStatistics.DanceMetrics(new AttemptRecord[0]);

            Assert.Equal(0, metrics.Count);
            Assert.Null(metrics.Best01);
            Assert.Null(metrics.Last01);
            Assert.Null(metrics.Previous01);
            Assert.Null(metrics.FirstThreeMean01);
            Assert.Null(metrics.LastThreeMean01);
            Assert.Null(metrics.Trend01);
            Assert.Equal("", metrics.TrendWord);
        }

        /// <summary>Две попытки: тренд равен last − first, слово роста по порогу раздела 3.</summary>
        [Fact]
        public void DanceMetrics_TwoAttempts_TrendIsLastMinusFirst()
        {
            var metrics = AttemptStatistics.DanceMetrics(new[]
            {
                A(Utc(2026, 12, 15, 10, 0, 0), 0.5),
                A(Utc(2026, 12, 16, 10, 0, 0), 0.7)
            });

            Assert.Equal(2, metrics.Count);
            Assert.Equal(0.7, metrics.Best01);
            Assert.Equal(0.7, metrics.Last01);
            Assert.Equal(0.5, metrics.Previous01);
            Assert.Equal(0.2, metrics.Trend01);
            Assert.Equal("растёт", metrics.TrendWord);
        }

        /// <summary>Четыре попытки: тренд равен среднему последних трёх минус среднее первых трёх.</summary>
        [Fact]
        public void DanceMetrics_FourAttempts_TrendIsMeansDifference()
        {
            var metrics = AttemptStatistics.DanceMetrics(new[]
            {
                A(Utc(2026, 12, 12, 10, 0, 0), 0.90),
                A(Utc(2026, 12, 13, 10, 0, 0), 0.60),
                A(Utc(2026, 12, 14, 10, 0, 0), 0.70),
                A(Utc(2026, 12, 15, 10, 0, 0), 0.72)
            });

            Assert.Equal(4, metrics.Count);
            Assert.Equal(0.90, metrics.Best01);
            Assert.Equal(0.72, metrics.Last01);
            Assert.Equal(0.70, metrics.Previous01);
            Assert.Equal(0.7333, metrics.FirstThreeMean01!.Value, 4);
            Assert.Equal(0.6733, metrics.LastThreeMean01!.Value, 4);
            Assert.Equal(-0.06, metrics.Trend01!.Value, 10);
            Assert.Equal("падает", metrics.TrendWord);
        }

        /// <summary>Неоконченная попытка и показ (S106) не входят в показатели танца.</summary>
        [Fact]
        public void DanceMetrics_PreviewAndUnfinishedExcluded()
        {
            var metrics = AttemptStatistics.DanceMetrics(new[]
            {
                A(Utc(2026, 12, 15, 10, 0, 0), 0.5),
                A(Utc(2026, 12, 15, 11, 0, 0), 0.9, done: false),
                A(Utc(2026, 12, 16, 10, 0, 0), 0.95, preview: true)
            });

            Assert.Equal(1, metrics.Count);
            Assert.Equal(0.5, metrics.Best01);
            Assert.Equal(0.5, metrics.Last01);
            Assert.Null(metrics.Previous01);
        }

        /// <summary>Сводка: показ не входит ни в TotalCount, ни в стили; стили по алфавиту, по каждому оконченные.</summary>
        [Fact]
        public void Summary_ExcludesPreview_GroupsByStyleAlphabetically()
        {
            var summary = AttemptStatistics.Summary(new[]
            {
                A(Utc(2026, 12, 15, 10, 0, 0), 0.5, style: "lock"),
                A(Utc(2026, 12, 15, 11, 0, 0), 0.9, style: "house"),
                A(Utc(2026, 12, 16, 10, 0, 0), 0.7, style: "lock"),
                A(Utc(2026, 12, 16, 11, 0, 0), 0.1, style: "house", done: false),
                A(Utc(2026, 12, 16, 12, 0, 0), 0.4, style: "funk", done: false),
                A(Utc(2026, 12, 16, 13, 0, 0), 0.95, style: "lock", preview: true)
            });

            Assert.Equal(5, summary.TotalCount);
            Assert.Equal(3, summary.Styles.Count);
            Assert.Equal("funk", summary.Styles[0].Style);
            Assert.Equal(0, summary.Styles[0].FinishedCount);
            Assert.Null(summary.Styles[0].MeanTotal01);
            Assert.Null(summary.Styles[0].LastTotal01);
            Assert.Equal("house", summary.Styles[1].Style);
            Assert.Equal(1, summary.Styles[1].FinishedCount);
            Assert.Equal(0.9, summary.Styles[1].MeanTotal01);
            Assert.Equal(0.9, summary.Styles[1].LastTotal01);
            Assert.Equal("lock", summary.Styles[2].Style);
            Assert.Equal(2, summary.Styles[2].FinishedCount);
            Assert.Equal(0.6, summary.Styles[2].MeanTotal01);
            Assert.Equal(0.7, summary.Styles[2].LastTotal01);
        }

        /// <summary>Попытка напрямую: время, итог, признак окончания, стиль и показ переменные.</summary>
        private static AttemptRecord A(DateTime t, double total, bool done = true, string style = "lock", bool preview = false)
        {
            return new AttemptRecord(t, "fd052", style, "basic", "3", "Metallic Funk", total, 2, 0.8, 120.5, 1.0, done, preview);
        }

        private static DateTime Utc(int year, int month, int day, int hour, int minute, int second)
        {
            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
        }
    }
}

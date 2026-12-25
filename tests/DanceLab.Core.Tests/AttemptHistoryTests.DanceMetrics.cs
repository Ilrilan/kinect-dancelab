using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class AttemptHistoryTests
    {
        /// <summary>Неоконченная попытка не входит ни в число, ни в лучший, ни в последний итог.</summary>
        [Fact]
        public void DanceMetrics_ExcludesUnfinished()
        {
            var metrics = AttemptHistory.DanceMetrics(new[]
            {
                A(Utc(2026, 12, 15, 10, 0, 0), 0.5),
                A(Utc(2026, 12, 15, 11, 0, 0), 0.9, done: false),
                A(Utc(2026, 12, 16, 10, 0, 0), 0.7)
            });

            Assert.Equal(2, metrics.Count);
            Assert.Equal(0.7, metrics.Best01);
            Assert.Equal(0.7, metrics.Last01);
            Assert.Equal(0.5, metrics.Previous01);
            Assert.Null(metrics.FirstThreeMean01);
            Assert.Null(metrics.LastThreeMean01);
            Assert.Equal(0.2, metrics.Trend01);
            Assert.Equal("растёт", metrics.TrendWord);
        }

        [Fact]
        public void DanceMetrics_SingleAttempt_NoGrowth()
        {
            var metrics = AttemptHistory.DanceMetrics(new[] { A(Utc(2026, 12, 15, 10, 0, 0), 0.6) });

            Assert.Equal(1, metrics.Count);
            Assert.Equal(0.6, metrics.Best01);
            Assert.Equal(0.6, metrics.Last01);
            Assert.Null(metrics.Previous01);
            Assert.Null(metrics.FirstThreeMean01);
            Assert.Null(metrics.LastThreeMean01);
            Assert.Null(metrics.Trend01);
            Assert.Equal("", metrics.TrendWord);
        }

        [Fact]
        public void DanceMetrics_EmptyList_NoGrowth()
        {
            var metrics = AttemptHistory.DanceMetrics(new AttemptRecord[0]);

            Assert.Equal(0, metrics.Count);
            Assert.Null(metrics.Best01);
            Assert.Null(metrics.Last01);
            Assert.Null(metrics.Previous01);
            Assert.Null(metrics.FirstThreeMean01);
            Assert.Null(metrics.LastThreeMean01);
            Assert.Null(metrics.Trend01);
            Assert.Equal("", metrics.TrendWord);
        }

        /// <summary>
        /// Слово роста на буквальных числах. Пара 0,70 → 0,73 даёт ровно +0,03: по разделу 3
        /// контракта «не меньше +0,03 — растёт» ожидается «растёт»; бриф T103a писал для этой
        /// пары «на месте» — расхождение с контрактом зафиксировано в отчёте задачи.
        /// </summary>
        [Theory]
        [InlineData(0.70, 0.73, "растёт", 0.03)]
        [InlineData(0.70, 0.74, "растёт", 0.04)]
        [InlineData(0.74, 0.70, "падает", -0.04)]
        public void DanceMetrics_TwoAttempts_TrendWordOnLiteralNumbers(double firstTotal, double lastTotal, string expectedWord, double expectedTrend)
        {
            var metrics = AttemptHistory.DanceMetrics(new[]
            {
                A(Utc(2026, 12, 15, 10, 0, 0), firstTotal),
                A(Utc(2026, 12, 16, 10, 0, 0), lastTotal)
            });

            Assert.Equal(expectedWord, metrics.TrendWord);
            Assert.Equal(expectedTrend, metrics.Trend01);
        }

        /// <summary>
        /// Четыре попытки 0,90; 0,60; 0,70; 0,72 (числа из брифа T103a, поправка координатора):
        /// среднее первых трёх 0,7333, последних трёх 0,6733, тренд −0,06 — «падает».
        /// </summary>
        [Fact]
        public void DanceMetrics_FourAttempts_LiteralTrend()
        {
            var metrics = AttemptHistory.DanceMetrics(new[]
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
    }
}

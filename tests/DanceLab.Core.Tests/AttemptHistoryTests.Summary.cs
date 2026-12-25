using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class AttemptHistoryTests
    {
        /// <summary>Сводка: всего попыток (включая неоконченные), по стилям — оконченные, средний и последний итог; стили по алфавиту.</summary>
        [Fact]
        public void Summary_ByStyles_TotalCountAndStyleTotals()
        {
            var summary = AttemptHistory.Summary(new[]
            {
                A(Utc(2026, 12, 15, 10, 0, 0), 0.5, style: "lock"),
                A(Utc(2026, 12, 15, 11, 0, 0), 0.9, style: "house"),
                A(Utc(2026, 12, 16, 10, 0, 0), 0.7, style: "lock"),
                A(Utc(2026, 12, 16, 11, 0, 0), 0.1, style: "house", done: false),
                A(Utc(2026, 12, 16, 12, 0, 0), 0.4, style: "funk", done: false)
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

        /// <summary>Стили, которые танцевали в заданную местную дату; попытка соседнего дня не считается.</summary>
        [Fact]
        public void Summary_StylesDancedOn_LocalDate()
        {
            var local = new DateTime(2026, 12, 17, 12, 0, 0, DateTimeKind.Local);
            var summary = AttemptHistory.Summary(new[]
            {
                A(local.ToUniversalTime(), 0.7, style: "lock"),
                A(local.ToUniversalTime().AddHours(2.0), 0.8, style: "house"),
                A(local.ToUniversalTime().AddHours(-26.0), 0.5, style: "funk")
            });

            Assert.Equal(new[] { "house", "lock" }, summary.StylesDancedOn(local.Date));
            Assert.Equal(new[] { "funk" }, summary.StylesDancedOn(local.Date.AddDays(-1.0)));
            Assert.Empty(summary.StylesDancedOn(local.Date.AddDays(1.0)));
        }
    }
}

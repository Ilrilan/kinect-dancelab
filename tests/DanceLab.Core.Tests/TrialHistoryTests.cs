using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>История попыток (specs/player/trial-history.md, разделы 2, 3 и 8): чтение, повреждённые строки, порядок, дополнение, показатели танца на буквальных числах, сводка по стилям.</summary>
    public class TrialHistoryTests : IDisposable
    {
        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public TrialHistoryTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-trial-history-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(_dir, true);
            }
            catch
            {
                // каталог во временной папке: мгновенная занятость Windows не должна ломать тест
            }
        }

        [Fact]
        public void Load_NoFile_ReturnsEmpty()
        {
            var loaded = TrialHistory.Load(Path.Combine(_dir, "missing.jsonl"));

            Assert.Empty(loaded);
        }

        [Fact]
        public void Load_EmptyAndBlankFile_ReturnsEmpty()
        {
            var empty = Path.Combine(_dir, "empty.jsonl");
            var blank = Path.Combine(_dir, "blank.jsonl");
            File.WriteAllText(empty, "");
            File.WriteAllText(blank, "\n   \n");

            Assert.Empty(TrialHistory.Load(empty));
            Assert.Empty(TrialHistory.Load(blank));
        }

        /// <summary>Не JSON, JSON не с того поля (total строкой) — строки пропускаются, остальные читаются.</summary>
        [Fact]
        public void Load_SkipsDamagedLines_ReadsRest()
        {
            var path = Path.Combine(_dir, "history.jsonl");
            File.WriteAllLines(path, new[]
            {
                Line("2026-12-15T10:00:00Z", "0.5"),
                "{ это не json",
                "{\"t\":\"2026-12-15T12:00:00Z\",\"total\":\"0.9\"}",
                Line("2026-12-16T10:00:00Z", "0.7", done: false)
            });

            var loaded = TrialHistory.Load(path);

            Assert.Equal(2, loaded.Count);
            Assert.Equal(0.5, loaded[0].Total01);
            Assert.True(loaded[0].Done);
            Assert.Equal(0.7, loaded[1].Total01);
            Assert.False(loaded[1].Done);
        }

        /// <summary>Порядок по времени; при равном времени — порядок строк файла.</summary>
        [Fact]
        public void Load_OrdersByTime_ThenByLine()
        {
            var path = Path.Combine(_dir, "history.jsonl");
            File.WriteAllLines(path, new[]
            {
                Line("2026-12-16T10:00:00Z", "0.9"),
                Line("2026-12-15T10:00:00Z", "0.5"),
                Line("2026-12-15T11:00:00Z", "0.6", style: "house"),
                Line("2026-12-15T11:00:00Z", "0.65", style: "funk")
            });

            var loaded = TrialHistory.Load(path);

            Assert.Equal(4, loaded.Count);
            Assert.Equal(0.5, loaded[0].Total01);
            Assert.Equal(0.6, loaded[1].Total01);
            Assert.Equal("house", loaded[1].Style);
            Assert.Equal(0.65, loaded[2].Total01);
            Assert.Equal("funk", loaded[2].Style);
            Assert.Equal(0.9, loaded[3].Total01);
        }

        /// <summary>Дополнение создаёт каталог и файл; строка с датой до секунды и полями раздела 2 читается обратно.</summary>
        [Fact]
        public void Append_CreatesDirectoryAndFile_LineRoundTrips()
        {
            var path = Path.Combine(_dir, "sub", "history", "p1.jsonl");
            var attempt = new TrialAttempt(Utc(2026, 12, 17, 14, 3, 0),
                "kthstreet_gLO_sFM_cAll_d02_mLO_ch01_boogiewonderland_001", "lock", "basic", "3", "Metallic Funk",
                0.72, 3, 0.85, 154.5, 1.05, true);

            TrialHistory.Append(path, attempt);

            Assert.True(File.Exists(path));
            var lines = File.ReadAllLines(path);
            Assert.Single(lines);
            Assert.Contains("\"t\":\"2026-12-17T14:03:00Z\"", lines[0], StringComparison.Ordinal);
            Assert.Contains("\"typeNo\":\"3\"", lines[0], StringComparison.Ordinal);
            Assert.Contains("\"seq\":\"kthstreet_gLO_sFM_cAll_d02_mLO_ch01_boogiewonderland_001\"",
                lines[0], StringComparison.Ordinal);
            // Числа при записи округляются до четырёх знаков (ToDto) и пишутся коротко
            // (RoundedDoubleConverter): их точный вид в строке файла проверяется тестом
            // Append_StringSeqRoundTrip_NumbersWrittenShort, а здесь — круговое чтение.
            Assert.Contains("\"total\":", lines[0], StringComparison.Ordinal);

            var loaded = TrialHistory.Load(path);
            Assert.Single(loaded);
            Assert.Equal(new DateTime(2026, 12, 17, 14, 3, 0, DateTimeKind.Utc), loaded[0].T);
            Assert.Equal("kthstreet_gLO_sFM_cAll_d02_mLO_ch01_boogiewonderland_001", loaded[0].Seq);
            Assert.Equal("lock", loaded[0].Style);
            Assert.Equal("basic", loaded[0].Level);
            Assert.Equal("3", loaded[0].TypeNo);
            Assert.Equal("Metallic Funk", loaded[0].Title);
            Assert.Equal(0.72, loaded[0].Total01);
            Assert.Equal(3, loaded[0].Errors);
            Assert.Equal(0.85, loaded[0].Coverage01);
            Assert.Equal(154.5, loaded[0].Sec);
            Assert.Equal(1.05, loaded[0].Speed);
            Assert.True(loaded[0].Done);
        }

        /// <summary>
        /// Круг «запись → чтение» со строковым seq каталога (T103a2): обе строки-примеры контракта
        /// проходят туда и обратно; число в строке файла записано коротко (0.72, а не 17-значная
        /// форма double).
        /// </summary>
        [Fact]
        public void Append_StringSeqRoundTrip_NumbersWrittenShort()
        {
            var path = Path.Combine(_dir, "history.jsonl");
            TrialHistory.Append(path, new TrialAttempt(Utc(2026, 12, 17, 14, 3, 0),
                "kthstreet_gLO_sFM_cAll_d02_mLO_ch01_boogiewonderland_001",
                "lock", "basic", "3", "Metallic Funk", 0.72, 3, 0.85, 154.5, 1.05, true));
            TrialHistory.Append(path, new TrialAttempt(Utc(2026, 12, 17, 15, 30, 0),
                "gJB_sBM_cAll_d07_mJB0_ch01",
                "jazz", "full", "", "Boogie Wonderland", 0.62, 1, 0.77, 95.5, 1.0, false));

            var lines = File.ReadAllLines(path);
            Assert.Equal(2, lines.Length);
            Assert.Contains("\"seq\":\"kthstreet_gLO_sFM_cAll_d02_mLO_ch01_boogiewonderland_001\"",
                lines[0], StringComparison.Ordinal);
            Assert.Contains("\"seq\":\"gJB_sBM_cAll_d07_mJB0_ch01\"", lines[1], StringComparison.Ordinal);
            Assert.Contains("\"total\":0.72", lines[0], StringComparison.Ordinal);

            var loaded = TrialHistory.Load(path);
            Assert.Equal(2, loaded.Count);
            Assert.Equal("kthstreet_gLO_sFM_cAll_d02_mLO_ch01_boogiewonderland_001", loaded[0].Seq);
            Assert.Equal("gJB_sBM_cAll_d07_mJB0_ch01", loaded[1].Seq);
            Assert.Equal(0.72, loaded[0].Total01);
            Assert.False(loaded[1].Done);
        }

        /// <summary>Три дополнения: две попытки с равным временем идут в порядке строк, третья, поздняя, — после них.</summary>
        [Fact]
        public void Append_TwiceAndMore_LoadReadsAllInOrder()
        {
            var path = Path.Combine(_dir, "history.jsonl");
            TrialHistory.Append(path, A(Utc(2026, 12, 15, 10, 0, 0), 0.5));
            TrialHistory.Append(path, A(Utc(2026, 12, 15, 10, 0, 0), 0.7));
            TrialHistory.Append(path, A(Utc(2026, 12, 15, 11, 0, 0), 0.9));

            var loaded = TrialHistory.Load(path);

            Assert.Equal(3, File.ReadAllLines(path).Length);
            Assert.Equal(3, loaded.Count);
            Assert.Equal(0.5, loaded[0].Total01);
            Assert.Equal(0.7, loaded[1].Total01);
            Assert.Equal(0.9, loaded[2].Total01);
        }

        /// <summary>Неоконченная попытка не входит ни в число, ни в лучший, ни в последний итог.</summary>
        [Fact]
        public void DanceMetrics_ExcludesUnfinished()
        {
            var metrics = TrialHistory.DanceMetrics(new[]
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
            var metrics = TrialHistory.DanceMetrics(new[] { A(Utc(2026, 12, 15, 10, 0, 0), 0.6) });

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
            var metrics = TrialHistory.DanceMetrics(new TrialAttempt[0]);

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
            var metrics = TrialHistory.DanceMetrics(new[]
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
            var metrics = TrialHistory.DanceMetrics(new[]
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

        /// <summary>Сводка: всего попыток (включая неоконченные), по стилям — оконченные, средний и последний итог; стили по алфавиту.</summary>
        [Fact]
        public void Summary_ByStyles_TotalCountAndStyleTotals()
        {
            var summary = TrialHistory.Summary(new[]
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
            var summary = TrialHistory.Summary(new[]
            {
                A(local.ToUniversalTime(), 0.7, style: "lock"),
                A(local.ToUniversalTime().AddHours(2.0), 0.8, style: "house"),
                A(local.ToUniversalTime().AddHours(-26.0), 0.5, style: "funk")
            });

            Assert.Equal(new[] { "house", "lock" }, summary.StylesDancedOn(local.Date));
            Assert.Equal(new[] { "funk" }, summary.StylesDancedOn(local.Date.AddDays(-1.0)));
            Assert.Empty(summary.StylesDancedOn(local.Date.AddDays(1.0)));
        }

        /// <summary>Строка истории вручную: время, итог и признак окончания переменные, остальное — постоянные поля раздела 2.</summary>
        private static string Line(string t, string total, bool done = true, string style = "lock")
        {
            return "{\"t\":\"" + t + "\",\"seq\":\"fd052\",\"style\":\"" + style + "\",\"level\":\"basic\",\"typeNo\":\"3\","
                + "\"title\":\"Metallic Funk\",\"total\":" + total + ",\"errors\":2,\"coverage\":0.8,"
                + "\"sec\":120.5,\"speed\":1.0,\"done\":" + (done ? "true" : "false") + "}";
        }

        /// <summary>Попытка напрямую: время, итог, признак окончания и стиль переменные, остальное — постоянные поля.</summary>
        private static TrialAttempt A(DateTime t, double total, bool done = true, string style = "lock")
        {
            return new TrialAttempt(t, "fd052", style, "basic", "3", "Metallic Funk", total, 2, 0.8, 120.5, 1.0, done);
        }

        private static DateTime Utc(int year, int month, int day, int hour, int minute, int second)
        {
            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
        }
    }
}

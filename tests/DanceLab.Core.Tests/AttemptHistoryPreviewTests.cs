using System;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Пометка показа в истории (specs/player/dance-flow.md, S106): поле preview
    /// пишется и читается, отсутствие поля — попытка, сводки (DanceMetrics, Summary,
    /// StylesDancedOn) показы игнорируют, поиск строки по seq видит и попытки, и показы.</summary>
    public class AttemptHistoryPreviewTests : IDisposable
    {
        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public AttemptHistoryPreviewTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-trial-preview-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Показ записывается строкой с preview true и читается обратно показом.</summary>
        [Fact]
        public void Append_PreviewTrue_FieldWritten_RoundTrips()
        {
            var path = Path.Combine(_dir, "history.jsonl");

            AttemptHistory.Append(path, P(Utc(2026, 12, 17, 14, 3, 0), 0.0));

            var lines = File.ReadAllLines(path);
            Assert.Single(lines);
            Assert.Contains("\"preview\":true", lines[0], StringComparison.Ordinal);

            var loaded = AttemptHistory.Load(path);
            Assert.Single(loaded);
            Assert.True(loaded[0].Preview);
            Assert.Equal("fd052", loaded[0].Seq);
            Assert.Equal(0.0, loaded[0].Total01);
            Assert.Equal(0.0, loaded[0].Errors);
        }

        /// <summary>Попытка пишется без поля preview; строка без поля (старые версии) читается попыткой.</summary>
        [Fact]
        public void NoField_MeansAttempt_ReadsFalse()
        {
            var appended = Path.Combine(_dir, "appended.jsonl");
            AttemptHistory.Append(appended, A(Utc(2026, 12, 17, 10, 0, 0), 0.7));

            var lines = File.ReadAllLines(appended);
            Assert.Single(lines);
            Assert.DoesNotContain("preview", lines[0], StringComparison.Ordinal);

            var raw = Path.Combine(_dir, "raw.jsonl");
            File.WriteAllText(raw, RawLine("2026-12-16T10:00:00Z"));
            var loaded = AttemptHistory.Load(raw);

            Assert.Single(loaded);
            Assert.False(loaded[0].Preview);
            Assert.True(loaded[0].Done);
        }

        /// <summary>Показатели танца: показ не меняет число попыток, лучший и последний итог.</summary>
        [Fact]
        public void DanceMetrics_IgnoresPreview()
        {
            var metrics = AttemptHistory.DanceMetrics(new[]
            {
                A(Utc(2026, 12, 15, 10, 0, 0), 0.7),
                A(Utc(2026, 12, 16, 10, 0, 0), 0.5),
                P(Utc(2026, 12, 16, 11, 0, 0), 0.9)
            });

            Assert.Equal(2, metrics.Count);
            Assert.Equal(0.7, metrics.Best01);
            Assert.Equal(0.5, metrics.Last01);
            Assert.Equal(-0.2, metrics.Trend01!.Value, 10);
            Assert.Equal("падает", metrics.TrendWord);
        }

        /// <summary>Сводка: показ не считается ни в TotalCount, ни в стилях (даже с done true).</summary>
        [Fact]
        public void Summary_IgnoresPreview()
        {
            var summary = AttemptHistory.Summary(new[]
            {
                A(Utc(2026, 12, 15, 10, 0, 0), 0.7),
                A(Utc(2026, 12, 16, 10, 0, 0), 0.5),
                P(Utc(2026, 12, 16, 11, 0, 0), 0.9, style: "house")
            });

            Assert.Equal(2, summary.TotalCount);
            Assert.Single(summary.Styles);
            Assert.Equal("lock", summary.Styles[0].Style);
            Assert.Equal(2, summary.Styles[0].FinishedCount);
            Assert.Equal(0.6, summary.Styles[0].MeanTotal01);
            Assert.Equal(0.5, summary.Styles[0].LastTotal01);
        }

        /// <summary>StylesDancedOn: день, где был только показ, остаётся пустым; соседний день с попыткой виден.</summary>
        [Fact]
        public void Summary_StylesDancedOn_IgnoresPreviewOnlyDay()
        {
            var local = new DateTime(2026, 12, 17, 12, 0, 0, DateTimeKind.Local);
            var summary = AttemptHistory.Summary(new[]
            {
                A(local.ToUniversalTime().AddHours(-26.0), 0.5, style: "funk"),
                P(local.ToUniversalTime(), 0.0, style: "house")
            });

            Assert.Equal(1, summary.TotalCount);
            Assert.Empty(summary.StylesDancedOn(local.Date));
            Assert.Equal(new[] { "funk" }, summary.StylesDancedOn(local.Date.AddDays(-1.0)));
        }

        /// <summary>Есть ли строка с этим seq: и попытка, и показ дают true; другой seq и пустая история — false.</summary>
        [Fact]
        public void HasRowWithSeq_SeesAttemptsAndPreviews()
        {
            var attempts = new[]
            {
                A(Utc(2026, 12, 15, 10, 0, 0), 0.7),
                P(Utc(2026, 12, 16, 10, 0, 0), 0.0, seq: "fd999")
            };

            Assert.True(AttemptHistory.HasRowWithSeq(attempts, "fd052"));
            Assert.True(AttemptHistory.HasRowWithSeq(attempts, "fd999"));
            Assert.False(AttemptHistory.HasRowWithSeq(attempts, "fd111"));
            Assert.False(AttemptHistory.HasRowWithSeq(attempts, ""));
            Assert.False(AttemptHistory.HasRowWithSeq(Array.Empty<AttemptRecord>(), "fd052"));
            Assert.False(AttemptHistory.HasRowWithSeq(null!, "fd052"));
        }

        /// <summary>Попытка: время, итог и стиль переменные, остальное — поля раздела 2 trial-history.</summary>
        private static AttemptRecord A(DateTime t, double total, string style = "lock", string seq = "fd052")
        {
            return new AttemptRecord(t, seq, style, "basic", "3", "Metallic Funk", total, 2, 0.8, 120.5, 1.0, true);
        }

        /// <summary>Показ (S106): preview true, total 0, остальное — как у попытки.</summary>
        private static AttemptRecord P(DateTime t, double total, string style = "lock", string seq = "fd052")
        {
            return new AttemptRecord(t, seq, style, "basic", "3", "Metallic Funk", total, 0, 0.0, 61.0, 1.0, true, preview: true);
        }

        /// <summary>Строка истории вручную без поля preview — как строки, написанные до показов.</summary>
        private static string RawLine(string t)
        {
            return "{\"t\":\"" + t + "\",\"seq\":\"fd052\",\"style\":\"lock\",\"level\":\"basic\",\"typeNo\":\"3\","
                + "\"title\":\"Metallic Funk\",\"total\":0.7,\"errors\":2,\"coverage\":0.8,"
                + "\"sec\":120.5,\"speed\":1.0,\"done\":true}";
        }

        private static DateTime Utc(int year, int month, int day, int hour, int minute, int second)
        {
            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
        }
    }
}

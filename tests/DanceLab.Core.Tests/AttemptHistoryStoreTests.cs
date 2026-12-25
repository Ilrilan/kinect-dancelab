using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Поверхность хранилища файла истории AttemptHistoryStore (T111f8sa6): чтение отсутствующего
    /// файла, создание каталога при дополнении, формат строки (даты до секунды, числа коротко,
    /// поле preview опциональное), порядок строк по времени.
    /// </summary>
    public class AttemptHistoryStoreTests : IDisposable
    {
        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public AttemptHistoryStoreTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-trial-store-tests-" + Guid.NewGuid().ToString("N"));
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
        public void Load_MissingFile_ReturnsEmpty()
        {
            Assert.Empty(AttemptHistoryStore.Load(Path.Combine(_dir, "missing.jsonl")));
        }

        /// <summary>Дополнение создаёт вложенный каталог; дата до секунды в UTC, числа короткой формой.</summary>
        [Fact]
        public void Append_CreatesDirectory_WritesSecondsUtcAndShortNumbers()
        {
            var path = Path.Combine(_dir, "sub", "history", "p1.jsonl");

            AttemptHistoryStore.Append(path, A(Utc(2026, 12, 17, 14, 3, 0), 0.72));

            Assert.True(File.Exists(path));
            var line = File.ReadAllText(path);
            Assert.Contains("\"t\":\"2026-12-17T14:03:00Z\"", line, StringComparison.Ordinal);
            Assert.Contains("\"total\":0.72", line, StringComparison.Ordinal);
            Assert.Contains("\"coverage\":0.8", line, StringComparison.Ordinal);
            Assert.Contains("\"sec\":120.5", line, StringComparison.Ordinal);
            Assert.Contains("\"done\":true", line, StringComparison.Ordinal);
        }

        /// <summary>Поле preview необязательное (S106): false не пишется, строка остаётся без него.</summary>
        [Fact]
        public void Append_DefaultPreview_OmitsPreviewField()
        {
            var path = Path.Combine(_dir, "history.jsonl");

            AttemptHistoryStore.Append(path, A(Utc(2026, 12, 17, 14, 3, 0), 0.72));

            var line = File.ReadAllText(path);
            Assert.DoesNotContain("\"preview\"", line, StringComparison.Ordinal);

            var loaded = AttemptHistoryStore.Load(path);
            Assert.Single(loaded);
            Assert.False(loaded[0].Preview);
        }

        /// <summary>Показ (preview true) пишется в строку и читается обратно показом.</summary>
        [Fact]
        public void Append_PreviewTrue_WritesFieldAndRoundTrips()
        {
            var path = Path.Combine(_dir, "history.jsonl");
            var preview = A(Utc(2026, 12, 17, 15, 0, 0), 0.7, preview: true);

            AttemptHistoryStore.Append(path, preview);

            Assert.Contains("\"preview\":true", File.ReadAllText(path), StringComparison.Ordinal);

            var loaded = AttemptHistoryStore.Load(path);
            Assert.Single(loaded);
            Assert.True(loaded[0].Preview);
            Assert.True(loaded[0].Done);
        }

        /// <summary>Чтение упорядочивает по времени, при равном времени — по порядку строк файла.</summary>
        [Fact]
        public void Load_OrdersByTime_ThenByLineOrder()
        {
            var path = Path.Combine(_dir, "history.jsonl");
            File.WriteAllLines(path, new[]
            {
                Line("2026-12-16T10:00:00Z", "0.9"),
                Line("2026-12-15T11:00:00Z", "0.6", style: "house"),
                Line("2026-12-15T11:00:00Z", "0.65", style: "funk"),
                Line("2026-12-15T10:00:00Z", "0.5")
            });

            var loaded = AttemptHistoryStore.Load(path);

            Assert.Equal(4, loaded.Count);
            Assert.Equal(0.5, loaded[0].Total01);
            Assert.Equal("house", loaded[1].Style);
            Assert.Equal(0.65, loaded[2].Total01);
            Assert.Equal("funk", loaded[2].Style);
            Assert.Equal(0.9, loaded[3].Total01);
        }

        /// <summary>Попытка напрямую: время, итог и стиль переменные, остальное — постоянные поля.</summary>
        private static AttemptRecord A(DateTime t, double total, bool done = true, string style = "lock", bool preview = false)
        {
            return new AttemptRecord(t, "fd052", style, "basic", "3", "Metallic Funk", total, 2, 0.8, 120.5, 1.0, done, preview);
        }

        /// <summary>Строка истории вручную: время, итог и стиль переменные.</summary>
        private static string Line(string t, string total, bool done = true, string style = "lock")
        {
            return "{\"t\":\"" + t + "\",\"seq\":\"fd052\",\"style\":\"" + style + "\",\"level\":\"basic\",\"typeNo\":\"3\","
                + "\"title\":\"Metallic Funk\",\"total\":" + total + ",\"errors\":2,\"coverage\":0.8,"
                + "\"sec\":120.5,\"speed\":1.0,\"done\":" + (done ? "true" : "false") + "}";
        }

        private static DateTime Utc(int year, int month, int day, int hour, int minute, int second)
        {
            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
        }
    }
}

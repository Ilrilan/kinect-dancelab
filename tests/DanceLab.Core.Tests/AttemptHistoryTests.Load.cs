using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>История попыток (specs/player/history.md, разделы 2, 3 и 8): чтение, повреждённые строки, порядок, дополнение, показатели танца на буквальных числах, сводка по стилям.</summary>
    public partial class AttemptHistoryTests
    {
        [Fact]
        public void Load_NoFile_ReturnsEmpty()
        {
            var loaded = AttemptHistory.Load(Path.Combine(_dir, "missing.jsonl"));

            Assert.Empty(loaded);
        }

        [Fact]
        public void Load_EmptyAndBlankFile_ReturnsEmpty()
        {
            var empty = Path.Combine(_dir, "empty.jsonl");
            var blank = Path.Combine(_dir, "blank.jsonl");
            File.WriteAllText(empty, "");
            File.WriteAllText(blank, "\n   \n");

            Assert.Empty(AttemptHistory.Load(empty));
            Assert.Empty(AttemptHistory.Load(blank));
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

            var loaded = AttemptHistory.Load(path);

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

            var loaded = AttemptHistory.Load(path);

            Assert.Equal(4, loaded.Count);
            Assert.Equal(0.5, loaded[0].Total01);
            Assert.Equal(0.6, loaded[1].Total01);
            Assert.Equal("house", loaded[1].Style);
            Assert.Equal(0.65, loaded[2].Total01);
            Assert.Equal("funk", loaded[2].Style);
            Assert.Equal(0.9, loaded[3].Total01);
        }

        /// <summary>Строка истории вручную: время, итог и признак окончания переменные, остальное — постоянные поля раздела 2.</summary>
        private static string Line(string t, string total, bool done = true, string style = "lock")
        {
            return "{\"t\":\"" + t + "\",\"seq\":\"fd052\",\"style\":\"" + style + "\",\"level\":\"basic\",\"typeNo\":\"3\","
                + "\"title\":\"Metallic Funk\",\"total\":" + total + ",\"errors\":2,\"coverage\":0.8,"
                + "\"sec\":120.5,\"speed\":1.0,\"done\":" + (done ? "true" : "false") + "}";
        }
    }
}

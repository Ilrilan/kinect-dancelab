using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class AttemptHistoryTests
    {
        /// <summary>Дополнение создаёт каталог и файл; строка с датой до секунды и полями раздела 2 читается обратно.</summary>
        [Fact]
        public void Append_CreatesDirectoryAndFile_LineRoundTrips()
        {
            var path = Path.Combine(_dir, "sub", "history", "p1.jsonl");
            var attempt = new AttemptRecord(Utc(2026, 12, 17, 14, 3, 0),
                "kthstreet_gLO_sFM_cAll_d02_mLO_ch01_boogiewonderland_001", "lock", "basic", "3", "Metallic Funk",
                0.72, 3, 0.85, 154.5, 1.05, true);

            AttemptHistory.Append(path, attempt);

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

            var loaded = AttemptHistory.Load(path);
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
            AttemptHistory.Append(path, new AttemptRecord(Utc(2026, 12, 17, 14, 3, 0),
                "kthstreet_gLO_sFM_cAll_d02_mLO_ch01_boogiewonderland_001",
                "lock", "basic", "3", "Metallic Funk", 0.72, 3, 0.85, 154.5, 1.05, true));
            AttemptHistory.Append(path, new AttemptRecord(Utc(2026, 12, 17, 15, 30, 0),
                "gJB_sBM_cAll_d07_mJB0_ch01",
                "jazz", "full", "", "Boogie Wonderland", 0.62, 1, 0.77, 95.5, 1.0, false));

            var lines = File.ReadAllLines(path);
            Assert.Equal(2, lines.Length);
            Assert.Contains("\"seq\":\"kthstreet_gLO_sFM_cAll_d02_mLO_ch01_boogiewonderland_001\"",
                lines[0], StringComparison.Ordinal);
            Assert.Contains("\"seq\":\"gJB_sBM_cAll_d07_mJB0_ch01\"", lines[1], StringComparison.Ordinal);
            Assert.Contains("\"total\":0.72", lines[0], StringComparison.Ordinal);

            var loaded = AttemptHistory.Load(path);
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
            AttemptHistory.Append(path, A(Utc(2026, 12, 15, 10, 0, 0), 0.5));
            AttemptHistory.Append(path, A(Utc(2026, 12, 15, 10, 0, 0), 0.7));
            AttemptHistory.Append(path, A(Utc(2026, 12, 15, 11, 0, 0), 0.9));

            var loaded = AttemptHistory.Load(path);

            Assert.Equal(3, File.ReadAllLines(path).Length);
            Assert.Equal(3, loaded.Count);
            Assert.Equal(0.5, loaded[0].Total01);
            Assert.Equal(0.7, loaded[1].Total01);
            Assert.Equal(0.9, loaded[2].Total01);
        }
    }
}

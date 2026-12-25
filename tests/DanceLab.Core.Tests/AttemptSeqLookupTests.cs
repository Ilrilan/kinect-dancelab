using System;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Поверхность поиска по seq AttemptSeqLookup (T111f8sa6): пустые входы дают false,
    /// находится строка попытки и строка показа (S106), чужой seq не находится.
    /// </summary>
    public class AttemptSeqLookupTests
    {
        /// <summary>attempts null, пустая история, пустой или отсутствующий seq — false.</summary>
        [Fact]
        public void HasRowWithSeq_EmptyInputs_ReturnsFalse()
        {
            Assert.False(AttemptSeqLookup.HasRowWithSeq(null!, "fd052"));
            Assert.False(AttemptSeqLookup.HasRowWithSeq(new AttemptRecord[0], "fd052"));

            var attempts = new[] { A("fd052") };
            Assert.False(AttemptSeqLookup.HasRowWithSeq(attempts, ""));
            Assert.False(AttemptSeqLookup.HasRowWithSeq(attempts, null!));
        }

        [Fact]
        public void HasRowWithSeq_FindsAttemptRow_ReturnsTrue()
        {
            var attempts = new[] { A("other001"), A("fd052") };

            Assert.True(AttemptSeqLookup.HasRowWithSeq(attempts, "fd052"));
            Assert.False(AttemptSeqLookup.HasRowWithSeq(attempts, "fd053"));
        }

        /// <summary>Строка показа тоже считается (S106): предложение открыто, пока нет ни одной строки с seq.</summary>
        [Fact]
        public void HasRowWithSeq_MatchesPreviewRow_ReturnsTrue()
        {
            var preview = new AttemptRecord(Utc(2026, 12, 17, 15, 0, 0), "fd052", "lock", "basic", "3",
                "Metallic Funk", 0.7, 2, 0.8, 120.5, 1.0, true, preview: true);

            Assert.True(AttemptSeqLookup.HasRowWithSeq(new[] { preview }, "fd052"));
        }

        private static AttemptRecord A(string seq)
        {
            return new AttemptRecord(Utc(2026, 12, 15, 10, 0, 0), seq, "lock", "basic", "3",
                "Metallic Funk", 0.5, 2, 0.8, 120.5, 1.0, true);
        }

        private static DateTime Utc(int year, int month, int day, int hour, int minute, int second)
        {
            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
        }
    }
}

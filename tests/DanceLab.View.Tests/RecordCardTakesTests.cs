// RecordCardTakesTests.cs — поверхность сущности «ряд исполнений» (T111f8sl3): фильтр
// исполнений той же связки и запоминание выбора переехали из RecordCardFeature.cs слово
// в слово, поведение не меняется. Каталог приходит Func-ом; окно не создаётся.

using System.Collections.Generic;
using System.Linq;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordCardTakesTests
    {
        private static RecordEntry Entry(string seq, string genre, bool advanced, string typeNo, string dancer = "")
        {
            return new RecordEntry(seq, genre, advanced, typeNo, "smpl", full: false, dancer: dancer);
        }

        private static RecordCardTakes Takes(params RecordEntry[] entries)
        {
            var list = entries.ToList();
            return new RecordCardTakes(() => list);
        }

        [Fact]
        public void TakesOf_FullEntry_ReturnsOnlyItself()
        {
            var entry = new RecordEntry("fd052", "LO", advanced: false, typeNo: "m3", source: "smpl", full: true);
            var takes = Takes(entry, Entry("gLO_sBM_cAll_d01_mLO5_ch02", "LO", false, "mLO5", "01"));
            var result = takes.TakesOf(entry);
            Assert.Single(result);
            Assert.Same(entry, result[0]);
        }

        [Fact]
        public void TakesOf_GroupsSameStyleClassNumber_SortsByDancer()
        {
            var second = Entry("gLO_sBM_cAll_d02_mLO5_ch02", "LO", false, "mLO5", "02");
            var first = Entry("gLO_sBM_cAll_d01_mLO5_ch01", "LO", false, "mLO5", "01");
            var otherNumber = Entry("gLO_sBM_cAll_d03_mLO6_ch02", "LO", false, "mLO6", "03");
            var otherGenre = Entry("gBR_sBM_cAll_d04_mLO5_ch02", "BR", false, "mLO5", "04");
            var otherLevel = Entry("gLO_sFM_cAll_d05_mLO5_ch02", "LO", true, "mLO5", "05");
            var entry = Entry("gLO_sBM_cAll_d02_mLO5_ch04", "LO", false, "mLO5", "02");

            var result = Takes(second, otherGenre, first, otherLevel, otherNumber).TakesOf(entry);

            Assert.Equal(2, result.Count);
            Assert.Equal("01", result[0].Dancer);
            Assert.Equal("02", result[1].Dancer);
        }

        [Fact]
        public void ResolveTake_ReturnsRememberedTake()
        {
            var entry = Entry("gLO_sBM_cAll_d01_mLO5_ch02", "LO", false, "mLO5", "01");
            var remembered = Entry("gLO_sBM_cAll_d02_mLO5_ch02", "LO", false, "mLO5", "02");
            var takes = Takes(entry, remembered);
            takes.Remember(entry, remembered.Seq);
            Assert.Equal(remembered.Seq, takes.ResolveTake(entry.Seq));
        }

        [Fact]
        public void ResolveTake_UnknownSeq_ReturnsSeq()
        {
            var takes = Takes();
            Assert.Equal("zzz", takes.ResolveTake("zzz"));
        }

        [Fact]
        public void ResolveTake_EntryMissingFromCatalog_ReturnsSeq()
        {
            var takes = Takes(Entry("gLO_sBM_cAll_d01_mLO5_ch02", "LO", false, "mLO5", "01"));
            Assert.Equal("gLO_sBM_cAll_d09_mLO5_ch02", takes.ResolveTake("gLO_sBM_cAll_d09_mLO5_ch02"));
        }
    }
}

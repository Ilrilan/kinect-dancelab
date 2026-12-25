// RecordCardsBuilderTests.cs — проверки группировки записей в карточки стиля (T111f8sl9):
// связки по номеру типа, фильтр класса, полные танцы, чужой стиль, сортировка сравнением
// из конструктора, поиск группы по номеру типа.

using System;
using System.Collections.Generic;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public sealed class RecordCardsBuilderTests
    {
        private static RecordCardsBuilder Builder(Comparison<RecordEntry>? compare = null)
        {
            return new RecordCardsBuilder(compare ?? ((a, b) => 0));
        }

        private static RecordEntry Entry(string genreCode, bool advanced, string typeNo,
            bool full = false, string dancer = "")
        {
            return new RecordEntry("gLO_sBM_cAll_d14", genreCode, advanced, typeNo, "smpl",
                full: full, dancer: dancer);
        }

        [Fact]
        public void Build_groups_combo_entries_of_same_type_into_one_group()
        {
            var records = new List<RecordEntry>
            {
                Entry("LO", false, "14"),
                Entry("LO", false, "5"),
                Entry("LO", false, "14"),
            };
            var cards = Builder().Build(records, "LO", advanced: false, full: false);
            Assert.Equal(2, cards.Count);
            Assert.Equal("14", cards[0].TypeNo);            // порядок групп — по первому появлению номера
            Assert.Equal(2, cards[0].Takes.Count);
            Assert.False(cards[0].Full);
            Assert.False(cards[0].Advanced);
        }

        [Fact]
        public void Build_filters_entries_by_class_and_skips_full()
        {
            var records = new List<RecordEntry>
            {
                Entry("LO", false, "14"),
                Entry("LO", true, "14"),
                Entry("LO", true, "15", full: true),        // полные на связках не участвуют
            };
            var cards = Builder().Build(records, "LO", advanced: true, full: false);
            var card = Assert.Single(cards);
            Assert.True(card.Advanced);
            Assert.Single(card.Takes);
        }

        [Fact]
        public void Build_full_tab_makes_one_group_per_dance()
        {
            var records = new List<RecordEntry>
            {
                Entry("LO", false, "fd052", full: true),
                Entry("LO", true, "fd053", full: true),
                Entry("LO", false, "14"),
            };
            var cards = Builder().Build(records, "LO", advanced: false, full: true);
            Assert.Equal(2, cards.Count);
            Assert.All(cards, c => Assert.True(c.Full));
            Assert.All(cards, c => Assert.Single(c.Takes));
            Assert.Equal("fd052", cards[0].TypeNo);         // порядок каталога сохраняется
        }

        [Fact]
        public void Build_ignores_entries_of_other_genre()
        {
            var records = new List<RecordEntry>
            {
                Entry("ZZ", false, "14"),
                Entry("LO", false, "14"),
            };
            var cards = Builder().Build(records, "LO", advanced: false, full: false);
            Assert.Single(cards);
        }

        [Fact]
        public void Build_sorts_takes_with_injected_comparison()
        {
            Comparison<RecordEntry> byDancer = (a, b) => string.CompareOrdinal(a.Dancer, b.Dancer);
            var records = new List<RecordEntry>
            {
                Entry("LO", false, "14", dancer: "12"),
                Entry("LO", false, "14", dancer: "04"),
            };
            var cards = Builder(byDancer).Build(records, "LO", advanced: false, full: false);
            Assert.Equal("04", cards[0].Takes[0].Dancer);
            Assert.Equal("12", cards[0].Takes[1].Dancer);
        }

        [Fact]
        public void FindOfType_returns_first_take_of_requested_type()
        {
            var fifth = Entry("LO", false, "5");
            var records = new List<RecordEntry>
            {
                Entry("LO", false, "14"),
                fifth,
            };
            var found = Builder().FindOfType(records, "LO", advanced: false, full: false, typeNumber: 5);
            Assert.NotNull(found);
            Assert.Same(fifth, found!.Takes[0]);
        }

        [Fact]
        public void FindOfType_returns_null_when_type_missing_or_not_a_number()
        {
            var records = new List<RecordEntry>
            {
                Entry("LO", false, "14"),
                Entry("LO", false, "fd052", full: true),
            };
            Assert.Null(Builder().FindOfType(records, "LO", false, false, 99));     // номера нет
            Assert.Null(Builder().FindOfType(records, "LO", false, true, 52));      // fd052 не число
        }
    }
}

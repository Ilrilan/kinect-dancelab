// T111f8sd2: безоконные факты порядка каталога (RecordOrder.Compare, вынесен из
// RecordCatalog.cs): стиль по GenreOrder, класс basic-advanced-full, номер типа и
// номер танцора как число, при равенстве имя записи.

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>RecordOrder: сравнение записей каталога.</summary>
    public class RecordOrderTests
    {
        private static RecordEntry Row(string seq, string genre, bool advanced, string typeNo, string dancer, bool full = false)
        {
            return new RecordEntry(seq, genre, advanced, typeNo, "smpl", full, dancer);
        }

        /// <summary>Стиль по GenreOrder решает раньше остальных ключей (KR раньше LH, LH раньше LO).</summary>
        [Fact]
        public void GenreOrderBeatsOtherKeys()
        {
            Assert.True(RecordOrder.Compare(
                Row("b", "KR", true, "9", "99"),
                Row("a", "LH", false, "0", "01")) < 0);
            Assert.True(RecordOrder.Compare(
                Row("b", "LH", true, "9", "99"),
                Row("a", "LO", false, "0", "01")) < 0);
        }

        /// <summary>Внутри стиля: basic, потом advanced, потом full.</summary>
        [Fact]
        public void BasicThenAdvancedThenFull()
        {
            Assert.True(RecordOrder.Compare(
                Row("s1", "LO", false, "0", "1"),
                Row("s2", "LO", true, "0", "1")) < 0);
            Assert.True(RecordOrder.Compare(
                Row("s2", "LO", true, "0", "1"),
                Row("s3", "LO", false, "0", "1", full: true)) < 0);
        }

        /// <summary>Номер типа сравнивается как число: m2 раньше m10 (как строки было бы наоборот).</summary>
        [Fact]
        public void TypeNumberComparesNumerically()
        {
            Assert.True(RecordOrder.Compare(
                Row("s1", "LO", false, "2", "1"),
                Row("s2", "LO", false, "10", "1")) < 0);
        }

        /// <summary>Номер танцора сравнивается как число: d2 раньше d10.</summary>
        [Fact]
        public void DancerNumberComparesNumerically()
        {
            Assert.True(RecordOrder.Compare(
                Row("s1", "LO", false, "0", "2"),
                Row("s2", "LO", false, "0", "10")) < 0);
        }

        /// <summary>При равенстве остальных ключей — имя записи; одинаковые строки равны.</summary>
        [Fact]
        public void SeqBreaksTies()
        {
            Assert.True(RecordOrder.Compare(
                Row("sA", "LO", false, "0", "1"),
                Row("sB", "LO", false, "0", "1")) < 0);
            Assert.Equal(0, RecordOrder.Compare(
                Row("sA", "LO", false, "0", "1"),
                Row("sA", "LO", false, "0", "1")));
        }
    }
}

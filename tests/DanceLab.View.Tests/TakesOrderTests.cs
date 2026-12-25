// TakesOrderTests.cs — порядок исполнений без окна (T111f8sl6, T95): с видео сначала (файл
// видео подставляется во временный корень через Root), по номеру танцора как число, затем
// по имени строки; поиск номера текущего исполнения по ссылке и по Seq. Окно не создаётся.
using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class TakesOrderTests : IDisposable
    {
        private readonly string root;

        public TakesOrderTests()
        {
            root = Path.Combine(Path.GetTempPath(), "takes-order-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        private RecordEntry Entry(string seq, string dancer = "")
        {
            var entry = new RecordEntry(seq, "LO", advanced: false, typeNo: "14", source: "smpl", dancer: dancer);
            entry.Root = root; // до первого VideoCameras: видео ищется во временном корне
            return entry;
        }

        private void AddVideo(RecordEntry entry, string camera)
        {
            var dir = Path.Combine(root, "data", "aist", "video", "10M");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, entry.Seq.Replace("cAll", camera) + ".mp4"), "x");
        }

        [Fact]
        public void Compare_WithVideoFirst()
        {
            var with = Entry("gLO_sBM_cAll_d02", "02");
            AddVideo(with, "c03");
            var without = Entry("gLO_sBM_cAll_d10", "10");

            Assert.True(with.HasVideo);
            Assert.False(without.HasVideo);
            Assert.True(TakesOrder.Compare(with, without) < 0);
            Assert.True(TakesOrder.Compare(without, with) > 0);
        }

        [Fact]
        public void Compare_DancerNumberAsIntegerNotText()
        {
            var two = Entry("gLO_sBM_cAll_d02", "2");
            var ten = Entry("gLO_sBM_cAll_d10", "10");

            Assert.True(TakesOrder.Compare(ten, two) > 0); // по числу 10 > 2; по имени строки было бы 10 < 2
            Assert.Equal(0, TakesOrder.Compare(two, Entry("gLO_sBM_cAll_d02", "2"))); // равные — по имени, имена равны
        }

        [Fact]
        public void Compare_SameDancerBySeqName()
        {
            var first = Entry("gLO_sBM_cAll_d04_mLO5_ch01", "04");
            var second = Entry("gLO_sBM_cAll_d04_mLO7_ch01", "04");

            Assert.True(TakesOrder.Compare(first, second) < 0);
        }

        [Fact]
        public void Compare_NonNumericDancerFallsBackToSeq()
        {
            var first = Entry("gLO_sBM_cAll_dXX_mLO5_ch01", "XX");
            var second = Entry("gLO_sBM_cAll_dXX_mLO7_ch01", "XX");

            Assert.True(TakesOrder.Compare(first, second) < 0);
        }

        [Fact]
        public void IndexOf_FindsByReferenceThenBySeq()
        {
            var takes = new List<RecordEntry> { Entry("gLO_sBM_cAll_d02", "02"), Entry("gLO_sBM_cAll_d10", "10") };

            Assert.Equal(-1, TakesOrder.IndexOf(takes, null));
            Assert.Equal(1, TakesOrder.IndexOf(takes, takes[1])); // по ссылке
            Assert.Equal(0, TakesOrder.IndexOf(takes, Entry("gLO_sBM_cAll_d02", "02"))); // другой объект, тот же Seq
            Assert.Equal(-1, TakesOrder.IndexOf(takes, Entry("gZZ_sXX_cAll_d99", "99"))); // нет в списке
        }
    }
}

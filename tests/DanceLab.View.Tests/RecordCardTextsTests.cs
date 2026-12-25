// RecordCardTextsTests.cs — названия карточки записи без окна (T111f8sl6, S145, T95, T98):
// «Связка N» у связки, песня или «Танец N» у полного танца, «Танцор N» с «без видео» и без,
// «Исполнение k» без номера танцора. Видео подставляется во временный корень через Root.
using System;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordCardTextsTests : IDisposable
    {
        private readonly string root;

        public RecordCardTextsTests()
        {
            root = Path.Combine(Path.GetTempPath(), "record-card-titles-tests-" + Guid.NewGuid().ToString("N"));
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

        private RecordEntry Entry(string seq, string typeNo, bool full = false, string title = "", string dancer = "")
        {
            var entry = new RecordEntry(seq, "LO", advanced: false, typeNo: typeNo, source: "smpl",
                full: full, title: title, dancer: dancer);
            entry.Root = root; // до первого VideoCameras: видео ищется во временном корне
            return entry;
        }

        [Fact]
        public void RecordTitle_ChorusUsesTypeNo_FullUsesSongOrDance()
        {
            Assert.Equal("Связка 5", RecordCardTexts.RecordTitle(Entry("gLO_sBM_cAll_d02", "5")));
            Assert.Equal("GoodTimes", RecordCardTexts.RecordTitle(Entry("gLO_fd052", "fd052", full: true, title: "GoodTimes")));
            Assert.Equal("Танец fd053", RecordCardTexts.RecordTitle(Entry("gLO_fd053", "fd053", full: true)));
        }

        [Fact]
        public void DanceTitle_SongOrDanceNumber()
        {
            Assert.Equal("GoodTimes", RecordCardTexts.DanceTitle(Entry("gLO_fd052", "fd052", full: true, title: "GoodTimes")));
            Assert.Equal("Танец 14", RecordCardTexts.DanceTitle(Entry("gLO_fd014", "14", full: true)));
        }

        [Fact]
        public void TakeTitle_DancerNumberWithoutLeadingZeros_NoVideoSuffix()
        {
            Assert.Equal("Танцор 4 · без видео", RecordCardTexts.TakeTitle(Entry("gLO_sBM_cAll_d04", "14", dancer: "04"), 2));
        }

        [Fact]
        public void TakeTitle_WithVideoOmitsSuffix()
        {
            var entry = Entry("gLO_sBM_cAll_d04", "14", dancer: "04");
            var dir = Path.Combine(root, "data", "aist", "video", "10M");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "gLO_sBM_c01_d04.mp4"), "x");

            Assert.Equal("Танцор 4", RecordCardTexts.TakeTitle(entry, 0));
        }

        [Fact]
        public void TakeTitle_NoDancerNumberUsesOrder()
        {
            Assert.Equal("Исполнение 3", RecordCardTexts.TakeTitle(Entry("fLO052", "052"), 2));
        }
    }
}

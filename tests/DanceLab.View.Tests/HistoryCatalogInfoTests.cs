// T111f8sd7: безоконная проверка отображения «строка каталога или имя seq → поля строки
// истории и название танца» (HistoryCatalogInfo; методы переехали из HistoryFeature слово
// в слово, прежние факты HistoryFeatureTests остаются без изменений). Подставных типов
// не нужно: запись каталога строится конструктором.

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Отображение каталога в тексты строки истории без окна.</summary>
    public class HistoryCatalogInfoTests
    {
        private static RecordEntry Full(string seq, string typeNo, string title = "") =>
            new RecordEntry(seq, "LO", advanced: false, typeNo: typeNo, source: "smpl", full: true, title: title);

        private static RecordEntry Chorus(string genreCode, bool advanced, string typeNo) =>
            new RecordEntry("g" + genreCode + "_s" + (advanced ? "FM" : "BM") + "_cAll_d14", genreCode,
                advanced: advanced, typeNo: typeNo, source: "smpl");

        /// <summary>Факт: полный танец с песней — название песни, класс full, номер пустой
        /// (trial-history, раздел 2, T103c).</summary>
        [Fact]
        public void Fields_FullDanceWithSong()
        {
            HistoryCatalogInfo.Fields("gLO_fd052", Full("gLO_fd052", "fd052", "GoodTimes"),
                out var style, out var level, out var typeNo, out var title);

            Assert.Equal("LO", style);
            Assert.Equal("full", level);
            Assert.Equal(string.Empty, typeNo);
            Assert.Equal("GoodTimes", title);
        }

        /// <summary>Факт: полный танец без песни — «Танец N».</summary>
        [Fact]
        public void Fields_FullDanceWithoutSong()
        {
            HistoryCatalogInfo.Fields("gLO_fd053", Full("gLO_fd053", "fd053"),
                out _, out _, out _, out var title);

            Assert.Equal("Танец fd053", title);
        }

        /// <summary>Факт: связка — класс по признаку advanced, номер записи, название стиля.</summary>
        [Fact]
        public void Fields_AdvancedChorus()
        {
            HistoryCatalogInfo.Fields("gLO_sFM_c01_r01", Chorus("LO", advanced: true, "01"),
                out var style, out var level, out var typeNo, out var title);

            Assert.Equal("LO", style);
            Assert.Equal("advanced", level);
            Assert.Equal("01", typeNo);
            Assert.Equal("Локинг", title);
        }

        /// <summary>Факт: базовая связка — класс basic.</summary>
        [Fact]
        public void Fields_BasicChorus()
        {
            HistoryCatalogInfo.Fields("gLO_sBM_c01_r01", Chorus("LO", advanced: false, "01"),
                out _, out var level, out _, out _);

            Assert.Equal("basic", level);
        }

        /// <summary>Факт: записи нет ни в одном каталоге — стиль, класс и номер из имени seq
        /// (как в GameTrackTitle).</summary>
        [Fact]
        public void Fields_FromSeqNameWhenNoEntry()
        {
            HistoryCatalogInfo.Fields("gLO_sBM_cAll_d14_mLO5_ch02", null,
                out var style, out var level, out var typeNo, out var title);

            Assert.Equal("LO", style);
            Assert.Equal("basic", level);
            Assert.Equal("5", typeNo);
            Assert.Equal(string.Empty, title);
        }

        /// <summary>Факт: имя seq с sFM — класс advanced.</summary>
        [Fact]
        public void Fields_FromSeqNameAdvanced()
        {
            HistoryCatalogInfo.Fields("gLO_sFM_cAll_d14_mLO5_ch02", null,
                out _, out var level, out _, out _);

            Assert.Equal("advanced", level);
        }

        /// <summary>Факт: название танца карточкой записи: у связки — название стиля,
        /// у полного танца — песня или «Танец N» (trial-history, раздел 4).</summary>
        [Fact]
        public void CardTitle_FormatsByEntryKind()
        {
            Assert.Equal("GoodTimes", HistoryCatalogInfo.CardTitle(Full("gLO_fd052", "fd052", "GoodTimes")));
            Assert.Equal("Танец fd053", HistoryCatalogInfo.CardTitle(Full("gLO_fd053", "fd053")));
            Assert.Equal("ZZ", HistoryCatalogInfo.CardTitle(Chorus("ZZ", advanced: false, "14"))); // неизвестный код — сам код
        }
    }
}

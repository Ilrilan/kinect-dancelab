// RecordCardTitlesTests.cs — поверхность сущности «заголовок трека» (T111f8sl3): статическая
// функция GameTrackTitle переехала из RecordCardFeature.cs слово в слово, поведение не меняется.
// Без окна и без экземпляра: чистая функция от имени записи и строки каталога.

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordCardTitlesTests
    {
        [Fact]
        public void GameTrackTitle_DebugForm_BuildsFromName()
        {
            var title = RecordCardTitles.GameTrackTitle("gLO_sBM_cAll_d14_mLO5_ch02", gameForm: false, entry: null);
            Assert.Equal("LO · базовый · mLO5", title);
        }

        [Fact]
        public void GameTrackTitle_DebugForm_AdvancedLevel()
        {
            var title = RecordCardTitles.GameTrackTitle("gLO_sFM_cAll_d01_mLO2_ch01", gameForm: false, entry: null);
            Assert.Equal("LO · продвинутый · mLO2", title);
        }

        [Fact]
        public void GameTrackTitle_GameForm_BasicCombo_NamesStyleAndNumber()
        {
            var title = RecordCardTitles.GameTrackTitle("gLO_sBM_cAll_d14_mLO5_ch02", gameForm: true, entry: null);
            Assert.Equal("Локинг · базовая связка 5", title);
        }

        [Fact]
        public void GameTrackTitle_GameForm_AdvancedCombo_NamesStyleAndNumber()
        {
            var title = RecordCardTitles.GameTrackTitle("gLO_sFM_cAll_d02_mLO3_ch01", gameForm: true, entry: null);
            Assert.Equal("Локинг · продвинутая связка 3", title);
        }

        [Fact]
        public void GameTrackTitle_GameForm_ForeignLevel_KeepsName()
        {
            var seq = "gLO_sXX_cAll_d14_mLO5_ch02";
            var title = RecordCardTitles.GameTrackTitle(seq, gameForm: true, entry: null);
            Assert.Equal(seq, title);
        }

        [Fact]
        public void GameTrackTitle_ShortName_KeepsName()
        {
            var title = RecordCardTitles.GameTrackTitle("abc", gameForm: true, entry: null);
            Assert.Equal("abc", title);
        }

        [Fact]
        public void GameTrackTitle_FullEntryWithTitle_ShowsStyleAndSong()
        {
            var entry = new RecordEntry("fd052", "LO", advanced: false, typeNo: "m3", source: "smpl", full: true, title: "AlphaTeam");
            var title = RecordCardTitles.GameTrackTitle("fd052", gameForm: true, entry: entry);
            Assert.Equal("Локинг · AlphaTeam", title);
        }

        [Fact]
        public void GameTrackTitle_FullEntryWithoutTitle_ShowsDanceNumber()
        {
            var entry = new RecordEntry("fd052", "LO", advanced: false, typeNo: "m3", source: "smpl", full: true);
            var title = RecordCardTitles.GameTrackTitle("fd052", gameForm: true, entry: entry);
            Assert.Equal("Локинг · Танец 3", title);
        }
    }
}

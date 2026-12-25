// T111f8sd2: безоконные факты подгрузки эталонов (RecordTrackLoader, вынесен из
// RecordCatalog.cs): нет файла и повреждённый JSON дают null без исключения, валидный
// JSON даёт Track и Stats, EnsureStats читает непрочитанные и берёт Stats из таблицы
// без чтения диска. Эталон — минимальный валидный JSON формата 2 (два кадра).

using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>RecordTrackLoader: ленивая подгрузка эталона и показателей.</summary>
    public class RecordTrackLoaderTests : IDisposable
    {
        private const string TrackJson = @"{
  ""formatVersion"": 2,
  ""sequence"": ""s"",
  ""video"": ""v.mp4"",
  ""fps"": 60,
  ""frameCount"": 2,
  ""legLengthCm"": 71.3,
  ""frames"": [
    { ""t"": 0.0,
      ""bones"": { ""uArmL"": [0,0,1], ""uArmR"": [0,0,1], ""lArmL"": [0,0,1], ""lArmR"": [0,0,1], ""thighL"": [0,1,0], ""thighR"": [0,1,0], ""shinL"": [0,1,0], ""shinR"": [0,1,0] },
      ""torso"": { ""lean"": 0.0, ""turn"": 0.0, ""roll"": 0, ""basis"": [1,0,0, 0,1,0, 0,0,1] }, ""head"": { ""tilt"": 0.0 },
      ""root"": { ""forward"": 0.0, ""side"": 0.0, ""height"": 0.9, ""heading"": 0.0 } },
    { ""t"": 0.5,
      ""bones"": { ""uArmL"": [1,0,0], ""uArmR"": [0,0,1], ""lArmL"": [0,0,1], ""lArmR"": [0,0,1], ""thighL"": [0,1,0], ""thighR"": [0,1,0], ""shinL"": [0,1,0], ""shinR"": [0,1,0] },
      ""torso"": { ""lean"": 0.5, ""turn"": 0.2, ""roll"": 0, ""basis"": [1,0,0, 0,1,0, 0,0,1] }, ""head"": { ""tilt"": 0.1 },
      ""root"": { ""forward"": 1.0, ""side"": -1.0, ""height"": 0.8, ""heading"": 1.0 } }
  ]
}";

        private readonly string root;

        public RecordTrackLoaderTests()
        {
            root = Path.Combine(Path.GetTempPath(), "record-track-loader-tests-" + Guid.NewGuid().ToString("N"));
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

        private static RecordEntry Entry()
        {
            return new RecordEntry("gLO_sBM_cAll_d14_mLO5_ch02", "LO", false, "5", "smpl");
        }

        private string TrackFile(RecordEntry entry, string content)
        {
            var dir = Path.Combine(root, "data", "derived", "trial");
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, entry.Seq + ".canonical.json");
            File.WriteAllText(path, content);
            return path;
        }

        /// <summary>Файла эталона нет: Track и Stats null, попытка чтения зафиксирована, без исключения.</summary>
        [Fact]
        public void MissingTrackStaysNullWithoutException()
        {
            var entry = Entry();
            RecordTrackLoader.LoadTrack(entry, root);
            Assert.Null(entry.Track);
            Assert.Null(entry.Stats);
            Assert.True(entry.TrackRead);
        }

        /// <summary>Повреждённый JSON: Track null, исключение наружу не идёт.</summary>
        [Fact]
        public void CorruptedJsonStaysNullWithoutException()
        {
            var entry = Entry();
            TrackFile(entry, "{ broken");
            RecordTrackLoader.LoadTrack(entry, root);
            Assert.Null(entry.Track);
            Assert.True(entry.TrackRead);
        }

        /// <summary>Валидный JSON: Track прочитан, Stats посчитаны по кадрам (длительность 0.5 с).</summary>
        [Fact]
        public void ValidTrackLoadsTrackAndStats()
        {
            var entry = Entry();
            TrackFile(entry, TrackJson);
            RecordTrackLoader.LoadTrack(entry, root);
            Assert.NotNull(entry.Track);
            Assert.Equal("s", entry.Track!.Sequence);
            Assert.NotNull(entry.Stats);
            Assert.Equal(0.5, entry.Stats!.DurationSec, 9);
        }

        /// <summary>EnsureStats читает каждую непрочитанную запись от заданного корня.</summary>
        [Fact]
        public void EnsureStatsReadsEveryUnreadEntry()
        {
            var entries = new List<RecordEntry>
            {
                Entry(),
                new RecordEntry("gKR_sFM_cAll_d02_mKR1_ch01", "KR", true, "1", "smpl"),
            };
            RecordTrackLoader.EnsureStats(entries, root);
            Assert.True(entries[0].TrackRead);
            Assert.True(entries[1].TrackRead);
        }

        /// <summary>EnsureStats с таблицей: Stats из таблицы, диск не читался.</summary>
        [Fact]
        public void EnsureStatsTableSetsStatsWithoutReading()
        {
            var entry = Entry();
            var stats = new TrackStats(30.0, 1.5, 0.2, 4.0, 0.1);
            var table = new Dictionary<string, TrackStats> { [entry.Seq] = stats };
            RecordTrackLoader.EnsureStats(new List<RecordEntry> { entry }, root, table);
            Assert.Same(stats, entry.Stats);
            Assert.False(entry.TrackRead);
        }
    }
}

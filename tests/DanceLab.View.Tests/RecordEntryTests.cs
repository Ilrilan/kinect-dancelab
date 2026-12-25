// T111f8sd2: безоконные факты поверхности RecordEntry (строка каталога, вынесена из
// RecordCatalog.cs): поля строки, ленивое чтение эталона без диска, освобождение эталона,
// список камер видео по имени записи, Stats из таблицы без чтения эталона.

using System;
using System.IO;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>RecordEntry: поля строки, ленивый эталон, ReleaseTrack, камеры видео.</summary>
    public class RecordEntryTests : IDisposable
    {
        private readonly string root;

        public RecordEntryTests()
        {
            root = Path.Combine(Path.GetTempPath(), "record-entry-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Запись с корнем данных во временном каталоге: эталон и видео не найдутся.</summary>
        private RecordEntry Entry()
        {
            var entry = new RecordEntry("gLO_sBM_cAll_d14_mLO5_ch02", "LO", true, "5", "smpl",
                false, "14", "Good Times", "data/x.wav");
            entry.Root = root;
            return entry;
        }

        /// <summary>Конструктор сохраняет поля строки каталога.</summary>
        [Fact]
        public void ConstructorKeepsRowFields()
        {
            var entry = Entry();
            Assert.Equal("gLO_sBM_cAll_d14_mLO5_ch02", entry.Seq);
            Assert.Equal("LO", entry.GenreCode);
            Assert.Equal("Локинг", entry.GenreName);
            Assert.True(entry.Advanced);
            Assert.Equal("5", entry.TypeNo);
            Assert.Equal("smpl", entry.Source);
            Assert.False(entry.Full);
            Assert.Equal("14", entry.Dancer);
            Assert.Equal("Good Times", entry.Title);
            Assert.Equal("data/x.wav", entry.Music);
        }

        /// <summary>Неизвестный код стиля показывается как есть.</summary>
        [Fact]
        public void UnknownGenreShownAsIs()
        {
            var entry = new RecordEntry("s", "XX", false, "0", "smpl");
            entry.Root = root;
            Assert.Equal("XX", entry.GenreName);
        }

        /// <summary>Имя не вида gXX_sYY_cAll_… — камер видео нет.</summary>
        [Fact]
        public void NonAistNameHasNoVideo()
        {
            var entry = new RecordEntry("demo_walk_01", "LO", false, "0", "smpl");
            entry.Root = root;
            Assert.Empty(entry.VideoCameras());
            Assert.False(entry.HasVideo);
        }

        /// <summary>Имя AIST++ без файлов видео — список пуст, считается один раз.</summary>
        [Fact]
        public void AistNameWithoutFilesHasNoVideoAndCaches()
        {
            var entry = Entry();
            var cameras = entry.VideoCameras();
            Assert.Empty(cameras);
            Assert.Same(cameras, entry.VideoCameras());   // считается один раз при первом обращении
            Assert.False(entry.HasVideo);
        }

        /// <summary>Ленивый эталон: файла нет — Track и Stats null, попытка чтения зафиксирована.</summary>
        [Fact]
        public void MissingTrackStaysNullAndMarksRead()
        {
            var entry = Entry();
            Assert.Null(entry.Track);
            Assert.True(entry.TrackRead);
            Assert.Null(entry.Stats);
        }

        /// <summary>ReleaseTrack сбрасывает прочитанность; повторное обращение читает снова.</summary>
        [Fact]
        public void ReleaseTrackAllowsReread()
        {
            var entry = Entry();
            Assert.Null(entry.Track);
            entry.ReleaseTrack();
            Assert.False(entry.TrackRead);
            Assert.Null(entry.Track);
            Assert.True(entry.TrackRead);
        }

        /// <summary>Stats из таблицы: показатели отданы, эталон не читался.</summary>
        [Fact]
        public void StatsFromTableDoesNotReadTrack()
        {
            var entry = Entry();
            var stats = new TrackStats(30.0, 1.5, 0.2, 4.0, 0.1);
            entry.Stats = stats;
            Assert.Same(stats, entry.Stats);
            Assert.False(entry.TrackRead);
        }
    }
}

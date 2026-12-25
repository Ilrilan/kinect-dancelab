// T111f8sd2: безоконные факты разбора файла набора (RecordSetReader, вынесен из
// RecordCatalog.cs): пропуск пустых строк и комментариев, поля строки каталога,
// токен music= и прочерк названия, порядок файла сохраняется без сортировки.

using System;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>RecordSetReader: разбор строк файла набора.</summary>
    public class RecordSetReaderTests : IDisposable
    {
        private readonly string root;

        public RecordSetReaderTests()
        {
            root = Path.Combine(Path.GetTempPath(), "record-set-reader-tests-" + Guid.NewGuid().ToString("N"));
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

        private string SetFile(string content)
        {
            var path = Path.Combine(root, "set-" + Guid.NewGuid().ToString("N") + ".txt");
            File.WriteAllText(path, content);
            return path;
        }

        /// <summary>Файла набора нет — FileNotFoundException вызывающему.</summary>
        [Fact]
        public void MissingSetFileThrowsFileNotFoundException()
        {
            Assert.Throws<FileNotFoundException>(() =>
                RecordSetReader.Read(Path.Combine(root, "nope.txt")));
        }

        /// <summary>Пустые строки и строки с # пропускаются.</summary>
        [Fact]
        public void CommentsAndEmptyLinesSkipped()
        {
            var entries = RecordSetReader.Read(SetFile("# header\n\na JB m0 smpl\n   \nb KR m1 coco\n"));
            Assert.Equal(2, entries.Count);
            Assert.Equal("a", entries[0].Seq);
            Assert.Equal("b", entries[1].Seq);
        }

        /// <summary>Поля строки: жанр, уровень, номер типа без m, источник, music= и название.</summary>
        [Fact]
        public void ParsesRowFields()
        {
            var entries = RecordSetReader.Read(SetFile(
                "gLO_sBM_cAll_d14_mLO5_ch02 LO advanced m5 smpl music=data/x.wav Good Times\n"));
            var entry = Assert.Single(entries);
            Assert.Equal("LO", entry.GenreCode);
            Assert.True(entry.Advanced);
            Assert.False(entry.Full);
            Assert.Equal("5", entry.TypeNo);
            Assert.Equal("smpl", entry.Source);
            Assert.Equal("data/x.wav", entry.Music);
            Assert.Equal("Good Times", entry.Title);
            Assert.Equal("14", entry.Dancer);
        }

        /// <summary>Короткая строка с уровнем basic и без хвоста: недостающие поля пустые.</summary>
        [Fact]
        public void MinimalRowDefaults()
        {
            var entries = RecordSetReader.Read(SetFile("s JB basic m0 smpl\n"));
            var entry = Assert.Single(entries);
            Assert.Equal("JB", entry.GenreCode);
            Assert.False(entry.Advanced);
            Assert.False(entry.Full);
            Assert.Equal("0", entry.TypeNo);
            Assert.Equal("smpl", entry.Source);
            Assert.Equal(string.Empty, entry.Title);
            Assert.Equal(string.Empty, entry.Music);
            Assert.Equal(string.Empty, entry.Dancer);
        }

        /// <summary>Полный танец с прочерком хвоста: уровень full, названия и музыки нет.</summary>
        [Fact]
        public void FullRowDashMeansNoTitle()
        {
            var entries = RecordSetReader.Read(SetFile("gKR_sFM_cAll_d02_mKR1_ch01 KR full fd052 smpl -\n"));
            var entry = Assert.Single(entries);
            Assert.True(entry.Full);
            Assert.False(entry.Advanced);
            Assert.Equal("fd052", entry.TypeNo);
            Assert.Equal("02", entry.Dancer);
            Assert.Equal(string.Empty, entry.Title);
            Assert.Equal(string.Empty, entry.Music);
        }

        /// <summary>Читатель возвращает записи в порядке файла: сортирует RecordCatalog.Load.</summary>
        [Fact]
        public void KeepsFileOrderWithoutSorting()
        {
            var entries = RecordSetReader.Read(SetFile("a LO advanced m1 smpl\nb LO m0 smpl\n"));
            Assert.Equal(2, entries.Count);
            Assert.Equal("a", entries[0].Seq);
            Assert.Equal("b", entries[1].Seq);
        }
    }
}

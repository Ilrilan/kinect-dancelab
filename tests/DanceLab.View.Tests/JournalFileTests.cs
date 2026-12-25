using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Файловая часть журнала (T111f8sk2): поверхность JournalFile. Без окна: файл во временном
    /// каталоге, часы теста двигает сам тест.
    /// </summary>
    public class JournalFileTests
    {
        private static string NewPath()
        {
            return Path.Combine(Path.GetTempPath(), "journal-file-tests-" + Guid.NewGuid().ToString("N") + ".jsonl");
        }

        /// <summary>Чтение строк файла, пока писатель держит его открытым: FileShare.ReadWrite.</summary>
        private static List<string> ReadAll(string path)
        {
            var lines = new List<string>();
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream, new UTF8Encoding(false));
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                lines.Add(line);
            }

            return lines;
        }

        [Fact]
        public void Write_BuildsJsonlWithKeysInContractOrder()
        {
            double now = 3.25;
            var path = NewPath();
            var file = new JournalFile(path, () => now);
            Assert.True(file.Active);
            now = 15.75;
            file.Write("state", "вес", "лево", "право", "ввод", "шаг");
            var lines = ReadAll(path);
            Assert.Equal("{\"seq\":1,\"t\":12.500,\"kind\":\"state\",\"what\":\"вес\",\"from\":\"лево\"," +
                         "\"to\":\"право\",\"reason\":\"ввод\",\"details\":\"шаг\"}", Assert.Single(lines));
            Assert.Equal(1, file.Seq);
            file.Close();
        }

        [Fact]
        public void Write_SecondLineIncrementsSeqAndT()
        {
            double now = 1.0;
            var path = NewPath();
            var file = new JournalFile(path, () => now);
            file.Write("start", details: "s");
            now = 2.5;
            file.Write("input", "стоп");
            var lines = ReadAll(path);
            Assert.Equal(2, lines.Count);
            Assert.StartsWith("{\"seq\":1,\"t\":0.000,\"kind\":\"start\"", lines[0]);
            Assert.StartsWith("{\"seq\":2,\"t\":1.500,\"kind\":\"input\"", lines[1]);
            Assert.Equal(2, file.Seq);
            file.Close();
        }

        [Fact]
        public void Close_DisablesWritingAndIsRepeatable()
        {
            var path = NewPath();
            var file = new JournalFile(path, () => 1.0);
            file.Write("start");
            file.Close();
            file.Close(); // повторный Close безвреден
            Assert.False(file.Active);
            file.Write("after"); // после Close ничего не пишется
            Assert.Equal(1, file.Seq);
            Assert.Single(ReadAll(path));
        }

        [Fact]
        public void Fail_DisablesWriting()
        {
            var path = NewPath();
            var file = new JournalFile(path, () => 1.0);
            file.Write("start");
            file.Fail();
            Assert.False(file.Active);
            file.Write("after"); // после ошибки диска ничего не пишется
            Assert.Equal(1, file.Seq);
            Assert.Single(ReadAll(path));
        }
    }
}

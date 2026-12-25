using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SessionJournalTests
    {
        /// <summary>Часы теста: Now двигает сам тест, класс видит Func-секунды.</summary>
        private sealed class FakeClock
        {
            public double Now;
            public Func<double> Seconds => () => Now;
        }

        /// <summary>Чтение строк журнала, пока писатель держит файл открытым: FileShare.ReadWrite
        /// (File.ReadAllLines на net48 открывает с FileShare.Read и получает отказ).</summary>
        private static string[] ReadAll(string path)
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream, new UTF8Encoding(false));
            var lines = new List<string>();
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                lines.Add(line);
            }

            return lines.ToArray();
        }

        private static JournalLine[] ParseAll(string path)
        {
            return ReadAll(path).Select(JournalLine.Parse).ToArray();
        }
    }
}

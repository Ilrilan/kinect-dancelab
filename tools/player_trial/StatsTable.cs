using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DanceLab.Core.Canonical;

namespace PlayerTrial
{
    /// <summary>
    /// Таблица показателей по набору записей (--stats, specs/player/trial-pre-game.md, S65, T64, T66):
    /// TSV в InvariantCulture без окна; строка на запись каталога, последняя колонка — звёзды
    /// по шкале Default, у записи без эталона — прочерки.
    /// </summary>
    internal static class StatsTable
    {
        private const string Header =
            "seq\tgenre\tlevel\ttype\tsource\tdurationSec\ttempoRadPerSec\tlowPoseFrac\tturnsPerMin\tarmsUpFrac\tstars";

        /// <summary>
        /// Читает набор setPath, подгружает эталоны и показатели и пишет TSV в outPath
        /// (каталог создаётся при необходимости). Код возврата 0, если у всех записей
        /// есть показатели, иначе 1.
        /// </summary>
        public static int Run(string root, string setPath, string outPath)
        {
            var entries = RecordCatalog.Load(setPath);
            RecordCatalog.EnsureStats(entries, root);

            var lines = new List<string> { Header };
            var complete = true;
            foreach (var entry in entries)
            {
                if (entry.Stats == null)
                {
                    complete = false;
                    lines.Add(entry.Seq + "\t" + entry.GenreCode + "\t" + Level(entry) + "\t" + entry.TypeNo
                              + "\t" + entry.Source + "\t-\t-\t-\t-\t-\t-");
                    continue;
                }

                var s = entry.Stats;
                lines.Add(entry.Seq + "\t" + entry.GenreCode + "\t" + Level(entry) + "\t" + entry.TypeNo
                          + "\t" + entry.Source + "\t" + F6(s.DurationSec) + "\t" + F6(s.TempoRadPerSec)
                          + "\t" + F6(s.LowPoseFrac) + "\t" + F6(s.TurnsPerMin) + "\t" + F6(s.ArmsUpFrac)
                          + "\t" + s.Difficulty(DifficultyScale.Default));
            }

            var dir = Path.GetDirectoryName(outPath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            File.WriteAllLines(outPath, lines);
            return complete ? 0 : 1;
        }

        private static string Level(RecordEntry entry) => entry.Advanced ? "advanced" : "basic";

        private static string F6(double value) => value.ToString("F6", CultureInfo.InvariantCulture);
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>
    /// Таблица показателей по набору записей (--stats, specs/player/pre-game.md, S65, T64, T66):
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
        public static int Run(string root, string setPath, string outPath, DifficultyScale? difficultyScale = null)
        {
            var scale = difficultyScale ?? DifficultyScale.Default; // шкала приходит при сборке (T112s-b6-b); без передачи — умолчание ядра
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
                          + "\t" + s.Difficulty(scale));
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

        /// <summary>
        /// Читает готовую таблицу показателей (specs/player/catalog.md, S6): словарь
        /// Seq → TrackStats по колонкам durationSec, tempoRadPerSec, lowPoseFrac, turnsPerMin,
        /// armsUpFrac. Колонки находятся по заголовку, не по позиции. Файла нет, заголовка нет,
        /// строка с прочерками или повреждена — пропуск, без исключения наружу.
        /// </summary>
        public static IReadOnlyDictionary<string, TrackStats> Load(string path)
        {
            var result = new Dictionary<string, TrackStats>(StringComparer.Ordinal);
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                return result;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path);
            }
            catch (Exception)
            {
                return result;                       // нечитаемый файл: без таблицы
            }

            if (lines.Length == 0)
            {
                return result;
            }

            // Колонки по заголовку; одной из нужных нет — таблица не читается.
            var header = lines[0].Split('\t');
            var seqAt = Array.IndexOf(header, "seq");
            var at = new[]
            {
                Array.IndexOf(header, "durationSec"),
                Array.IndexOf(header, "tempoRadPerSec"),
                Array.IndexOf(header, "lowPoseFrac"),
                Array.IndexOf(header, "turnsPerMin"),
                Array.IndexOf(header, "armsUpFrac"),
            };
            if (seqAt < 0 || at.Any(i => i < 0))
            {
                return result;
            }

            var width = Math.Max(seqAt, at.Max());
            for (var i = 1; i < lines.Length; i++)
            {
                var cells = lines[i].Split('\t');
                if (cells.Length <= width || cells[seqAt].Length == 0)
                {
                    continue;                        // повреждённая строка
                }

                var values = new double[at.Length];
                var ok = true;
                for (var k = 0; k < at.Length; k++)
                {
                    if (!TryMetric(cells[at[k]], out values[k]))
                    {
                        ok = false;                  // прочерк или не число: строка пропускается
                        break;
                    }
                }

                if (ok)
                {
                    result[cells[seqAt]] = new TrackStats(values[0], values[1], values[2], values[3], values[4]);
                }
            }

            return result;
        }

        /// <summary>Число показателя из ячейки; прочерк, пустая или не число — false.</summary>
        private static bool TryMetric(string cell, out double value)
        {
            var trimmed = cell.Trim();
            if (trimmed.Length == 0 || trimmed == "-")
            {
                value = 0;
                return false;
            }

            return double.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }
    }
}

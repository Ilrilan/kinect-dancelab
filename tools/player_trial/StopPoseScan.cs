using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using DanceLab.Core.Canonical;

namespace PlayerTrial
{
    /// <summary>
    /// Измерение позы остановки в эталонах (--scan-stop-pose, specs/player/trial-dance-flow.md,
    /// T109l), без окна и без сенсора. Обход записей игрового каталога (RecordCatalog.LoadGame,
    /// как читает игра; эталоны data/derived/trial/&lt;seq&gt;.canonical.json через ленивое
    /// RecordEntry.Track) и для каждой записи и каждой ступени скорости 1, 1.5 и 2 строка:
    /// seq, длительность, число интервалов позы при HoldSec 4, самый длинный интервал
    /// (от-до, секунды трека). Затем таблица ложных срабатываний: строки — порог 3..7 секунд
    /// реального времени, колонки — скорость 1, 1.5 и 2, в ячейке число записей, где есть хотя
    /// бы один интервал не короче порога (для порога Find с новым StopPoseParams, HoldSec
    /// которого равен порогу). В конце список десяти записей с самым длинным интервалом
    /// (HoldSec 4, скорость 1 — самый широкий фильтр, скорость интервал не сдвигает, только
    /// отсекает по длине). Эталон записи освобождается после обработки (ReleaseTrack).
    /// </summary>
    internal static class StopPoseScan
    {
        private const double HoldSec = 4.0;                      // HoldSec построчных измерений (спека, умолчание)
        private static readonly double[] Speeds = { 1.0, 1.5, 2.0 };
        private static readonly double[] Thresholds = { 3.0, 4.0, 5.0, 6.0, 7.0 };
        private const int TopCount = 10;

        /// <summary>Измерение по всем записям игрового каталога; строки — в log. Код возврата 0.</summary>
        public static int Run(string root, Action<string> log)
        {
            try
            {
                Console.OutputEncoding = Encoding.UTF8;          // кириллица в перенаправленный вывод
            }
            catch (IOException)
            {
                // нет консольного дескриптора: вывод остаётся в кодировке по умолчанию
            }

            var entries = RecordCatalog.LoadGame(Path.Combine(root, "specs", "player"));
            log("scan-stop-pose: записей в каталоге " + entries.Count.ToString(CultureInfo.InvariantCulture)
                    + ", HoldSec " + Num(HoldSec) + ", скорости " + NumList(Speeds)
                    + ", пороги " + NumList(Thresholds));
            log("формат строки: seq | длительность с трека | скорость | интервалов при HoldSec 4 | самый длинный интервал от-до (длина)");

            var rows = new List<Row>(entries.Count);
            var noTrack = new List<string>();
            var withTrack = 0;
            var table = new Dictionary<(double Threshold, double Speed), int>();   // записи с хотя бы одним интервалом
            foreach (var threshold in Thresholds)
            {
                foreach (var speed in Speeds)
                {
                    table[(threshold, speed)] = 0;
                }
            }

            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                var track = entry.Track;                         // ленивое чтение canonical.json
                if (track == null)
                {
                    noTrack.Add(entry.Seq);
                    log(entry.Seq + " | нет эталона data/derived/trial/" + entry.Seq + ".canonical.json");
                    continue;
                }

                withTrack++;
                var durationSec = track.Frames[track.Frames.Count - 1].TSec;
                var longest = new Dictionary<double, (double FromSec, double ToSec)?>();   // по скорости
                var counts = new Dictionary<double, int>();
                foreach (var speed in Speeds)
                {
                    IReadOnlyList<(double FromSec, double ToSec)> holdIntervals = null!;
                    foreach (var threshold in Thresholds)
                    {
                        var found = StopPoseSearch.Find(track, new StopPoseParams { HoldSec = threshold }, speed);
                        table[(threshold, speed)] += found.Count > 0 ? 1 : 0;
                        if (threshold == HoldSec)
                        {
                            holdIntervals = found;
                        }
                    }

                    counts[speed] = holdIntervals!.Count;
                    (double FromSec, double ToSec)? best = null;
                    foreach (var interval in holdIntervals)
                    {
                        if (best == null || interval.ToSec - interval.FromSec > best.Value.ToSec - best.Value.FromSec)
                        {
                            best = interval;
                        }
                    }

                    longest[speed] = best;
                }

                foreach (var speed in Speeds)
                {
                    var best = longest[speed];
                    var span = best == null ? "нет" : Range(best.Value);
                    log(entry.Seq + " | " + Num(durationSec) + " | " + Num(speed) + " | "
                            + counts[speed].ToString(CultureInfo.InvariantCulture) + " | " + span);
                }

                if (longest[1.0] != null)
                {
                    var best = longest[1.0]!.Value;
                    rows.Add(new Row(entry.Seq, durationSec, best.FromSec, best.ToSec));
                }

                entry.ReleaseTrack();                            // эталон больше не нужен
                if ((i + 1) % 50 == 0)
                {
                    log("... обработано " + (i + 1).ToString(CultureInfo.InvariantCulture) + " из "
                            + entries.Count.ToString(CultureInfo.InvariantCulture));
                }
            }

            log("");
            log("=== Таблица ложных срабатываний: число записей с хотя бы одним интервалом не короче порога ===");
            log("порог, с реального времени\tскорость 1\tскорость 1.5\tскорость 2");
            foreach (var threshold in Thresholds)
            {
                var cells = new List<string>();
                foreach (var speed in Speeds)
                {
                    cells.Add(table[(threshold, speed)].ToString(CultureInfo.InvariantCulture));
                }

                log(Num(threshold) + "\t" + string.Join("\t", cells));
            }

            log("");
            log("=== Десять записей с самым длинным интервалом (HoldSec " + Num(HoldSec) + ", скорость 1) ===");
            rows.Sort((a, b) =>
            {
                var byLength = (b.ToSec - b.FromSec).CompareTo(a.ToSec - a.FromSec);
                return byLength != 0 ? byLength : string.CompareOrdinal(a.Seq, b.Seq);
            });
            for (var i = 0; i < rows.Count && i < TopCount; i++)
            {
                var row = rows[i];
                log((i + 1).ToString(CultureInfo.InvariantCulture) + ". " + row.Seq + " | длительность "
                        + Num(row.DurationSec) + " | " + Range((row.FromSec, row.ToSec)));
            }

            if (noTrack.Count > 0)
            {
                log("");
                log("Записей без эталона: " + noTrack.Count.ToString(CultureInfo.InvariantCulture));
            }

            log("Итог: записей в каталоге " + entries.Count.ToString(CultureInfo.InvariantCulture)
                    + ", с эталоном " + withTrack.ToString(CultureInfo.InvariantCulture)
                    + ", с интервалом при HoldSec " + Num(HoldSec) + " и скорости 1: "
                    + rows.Count.ToString(CultureInfo.InvariantCulture)
                    + ", без эталона " + noTrack.Count.ToString(CultureInfo.InvariantCulture));
            log("RESULT: PASS");
            return 0;
        }

        private readonly struct Row
        {
            public Row(string seq, double durationSec, double fromSec, double toSec)
            {
                Seq = seq;
                DurationSec = durationSec;
                FromSec = fromSec;
                ToSec = toSec;
            }

            public string Seq { get; }
            public double DurationSec { get; }
            public double FromSec { get; }
            public double ToSec { get; }
        }

        /// <summary>Интервал в секундах трека: «от-до (длина)».</summary>
        private static string Range((double FromSec, double ToSec) interval)
        {
            return Num(interval.FromSec) + "-" + Num(interval.ToSec) + " ("
                    + Num(interval.ToSec - interval.FromSec) + " с)";
        }

        private static string Num(double value)
        {
            return value.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private static string NumList(double[] values)
        {
            var parts = new List<string>();
            foreach (var v in values)
            {
                parts.Add(Num(v));
            }

            return string.Join(", ", parts);
        }
    }
}

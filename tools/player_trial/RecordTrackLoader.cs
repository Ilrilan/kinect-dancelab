// T111f8sd2: подгрузка эталонов с показателями вынесена из RecordCatalog.cs в свой файл
// (правило размеров файлов); обёртки прежних сигнатур остались в RecordCatalog.

using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Canonical;

namespace PlayerTrial
{
    /// <summary>
    /// Подгружает эталоны data/derived/trial/&lt;Seq&gt;.canonical.json и считает показатели
    /// (specs/player/trial-catalog.md, S6, раздел 5); запись с уже прочитанным эталоном
    /// пропускается. Нет файла или JSON повреждён: Track и Stats остаются null, исключение
    /// наружу не идёт.
    /// </summary>
    internal static class RecordTrackLoader
    {
        /// <summary>Читает эталоны непрочитанных записей от заданного корня данных.</summary>
        internal static void EnsureStats(List<RecordEntry> entries, string root)
        {
            foreach (var entry in entries)
            {
                if (entry.TrackRead)
                {
                    continue;                       // эталон считается один раз
                }

                LoadTrack(entry, root);
            }
        }

        /// <summary>Показатели из готовой таблицы (specs/player/trial-catalog.md, S6): запись со
        /// строкой таблицы получает Stats из таблицы, эталон за ней не читается; записи без
        /// строки не трогаются — с диска здесь не читается ничего, показатели посчитает ленивое
        /// свойство RecordEntry.Stats при первом обращении.</summary>
        internal static void EnsureStats(List<RecordEntry> entries, string root, IReadOnlyDictionary<string, TrackStats> table)
        {
            foreach (var entry in entries)
            {
                if (table != null && table.TryGetValue(entry.Seq, out var stats))
                {
                    entry.Stats = stats;            // строка таблицы есть: эталон не читается
                }
            }
        }

        /// <summary>
        /// Читает эталон одной записи (specs/player/trial-catalog.md, раздел 5): Track получает файл
        /// или null (нет файла, JSON повреждён — исключение наружу не идёт); Stats без значения
        /// считается по прочитанному эталону. Вызывается ленивыми свойствами RecordEntry.Track и Stats.
        /// </summary>
        internal static void LoadTrack(RecordEntry entry, string root)
        {
            var path = Path.Combine(root, "data", "derived", "trial", entry.Seq + ".canonical.json");
            CanonicalTrack? track = null;
            if (File.Exists(path))
            {
                try
                {
                    track = CanonicalTrack.Load(path);
                }
                catch (Exception)
                {
                    track = null;                   // повреждённый JSON: без эталона
                }
            }

            entry.Track = track;                    // попытка чтения зафиксирована, повторов нет
            if (entry.Stats == null && track != null)
            {
                entry.Stats = TrackStats.Compute(track);
            }
        }
    }
}

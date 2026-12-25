using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>
    /// Обход игрового каталога с ленивой загрузкой эталонов, общий для обоих замеров без окна
    /// (T109x2): --scan-stop-pose (T109l) и --scan-still (T109x). Записи — RecordCatalog.LoadGame
    /// по specs/player (как читает игра); для каждой записи эталон читается лениво
    /// (RecordEntry.Track, data/derived/trial), нет эталона — строка замера, после обработки
    /// ReleaseTrack (длинные танцы, T98), прогресс каждые 50 записей. Исключения замера хелпер
    /// не ловит: ловить их (или не ловить) решает сам замер внутри process.
    /// </summary>
    internal static class CatalogScan
    {
        /// <summary>Записи игрового каталога: все game-catalog*.txt каталога specs/player.</summary>
        public static List<RecordEntry> Load(string root)
        {
            return RecordCatalog.LoadGame(Path.Combine(root, "specs", "player"));
        }

        /// <summary>
        /// Обходит записи: для записи без эталона печатает noTrackLine и собирает её имя,
        /// для записи с эталоном вызывает process и освобождает эталон (ReleaseTrack);
        /// каждые 50 записей печатает progressLine(готово, всего). Возвращает имена записей
        /// без эталона.
        /// </summary>
        public static List<string> Walk(List<RecordEntry> entries, Action<string> log,
            Func<RecordEntry, string> noTrackLine, Func<int, int, string> progressLine,
            Action<RecordEntry, CanonicalTrack> process)
        {
            var noTrack = new List<string>();
            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                var track = entry.Track;                        // ленивое чтение canonical.json
                if (track == null)
                {
                    noTrack.Add(entry.Seq);
                    log(noTrackLine(entry));
                    continue;
                }

                process(entry, track);
                entry.ReleaseTrack();                           // эталон больше не нужен
                if ((i + 1) % 50 == 0)
                {
                    log(progressLine(i + 1, entries.Count));
                }
            }

            return noTrack;
        }

        /// <summary>Число в инвариантной культуре для строк прогресса и сообщений.</summary>
        public static string Inv(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }
    }
}

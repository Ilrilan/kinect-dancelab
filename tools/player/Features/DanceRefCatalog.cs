// DanceRefCatalog — танцы каталога для правил рекомендаций (T111f8sd7): кеш списка
// DanceRef переехал из HistoryFeature (поля danceRefs/danceRefsSource, методы
// EnsureDanceRefs и FindDanceRef) слово в слово; HistoryFeature держит поле danceRefs
// в согласии с кешем (его читает окно) и ведёт к нему прежними методами.

using System.Collections.Generic;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Список танцев каталога для правил рекомендаций (DanceRef, trial-history,
    /// раздел 4, T103d2b): строится один раз на каталог окна; source — какой каталог строил.</summary>
    internal sealed class DanceRefCatalog
    {
        private List<DanceRef>? items;

        private List<RecordEntry>? source;

        /// <summary>Список танцев каталога для правил рекомендаций (trial-history, раздел 4, T103d2b):
        /// строится по записям каталога игры, порядок списка — порядок каталога, по нему правила
        /// перебирают танцы. Длительность — какая известна окну (показатели записи), название —
        /// какое показывает карточка записи.</summary>
        internal List<DanceRef> Ensure(List<RecordEntry> catalog)
        {
            if (items != null && ReferenceEquals(source, catalog))
            {
                return items;
            }

            var refs = new List<DanceRef>();
            foreach (var entry in catalog)
            {
                refs.Add(new DanceRef(
                    entry.Seq,
                    entry.GenreCode,
                    entry.GenreName,
                    entry.Advanced,
                    entry.Full,
                    entry.TypeNo,
                    entry.Stats?.DurationSec ?? 0.0,
                    HistoryCatalogInfo.CardTitle(entry)));
            }

            items = refs;
            source = catalog;
            return refs;
        }

        /// <summary>Танец каталога рекомендаций с заданным seq; нет — null.</summary>
        internal DanceRef? Find(string seq)
        {
            if (items == null)
            {
                return null;
            }

            foreach (var dance in items)
            {
                if (dance.Seq == seq)
                {
                    return dance;
                }
            }

            return null;
        }
    }
}

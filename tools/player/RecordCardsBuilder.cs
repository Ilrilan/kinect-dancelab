// RecordCardsBuilder.cs — группировка записей библиотеки в карточки стиля (T111f8sl9, правило
// размеров файлов): связки одного стиля, класса и номера типа; полные — по одному танцу.
// Вынесено из PreGameChrome.Styles.cs (тела BuildCards и RecordOfType); вложенная карточка
// библиотеки RecordCard осталась приватной в PreGameChrome.cs, перевод групп в неё делает
// обёртка BuildCards в PreGameChrome.Styles.cs.

using System;
using System.Collections.Generic;

namespace DanceLab.Player
{
    /// <summary>
    /// Группировка записей каталога в карточки стиля (T95, разделы 5-6; T98, раздел 12): связки —
    /// записи стиля без Full и класса advanced, сгруппированные по номеру типа в порядке каталога;
    /// полные — по одной группе на танец (одно исполнение), в порядке каталога. Takes каждой группы
    /// сортируются сравнением из конструктора (в PreGameChrome — CompareTakes).
    /// </summary>
    internal sealed class RecordCardsBuilder
    {
        private readonly Comparison<RecordEntry> compareTakes;

        /// <summary>Группа карточки библиотеки: записи одного стиля, класса и номера типа;
        /// у полных — один танец.</summary>
        public sealed class Group
        {
            public string GenreCode = string.Empty;
            public bool Full;
            public bool Advanced;
            public string TypeNo = string.Empty;
            public List<RecordEntry> Takes = new List<RecordEntry>();
        }

        public RecordCardsBuilder(Comparison<RecordEntry> compareTakes)
        {
            this.compareTakes = compareTakes;
        }

        /// <summary>Группирует записи стиля по вкладке класса (T95, разделы 5-6; T98, раздел 12):
        /// Takes отсортированы сравнением из конструктора — с видео сначала, затем по номеру
        /// танцора, затем по имени.</summary>
        public List<Group> Build(List<RecordEntry> records, string genreCode, bool advanced, bool full)
        {
            var cards = new List<Group>();
            if (full)
            {
                foreach (var entry in records)
                {
                    if (entry.GenreCode != genreCode || !entry.Full)
                    {
                        continue;
                    }

                    var card = new Group
                    {
                        GenreCode = entry.GenreCode,
                        Full = true,
                        Advanced = entry.Advanced,
                        TypeNo = entry.TypeNo,
                    };
                    card.Takes.Add(entry);
                    cards.Add(card);
                }

                return cards;
            }

            foreach (var entry in records)
            {
                if (entry.GenreCode != genreCode || entry.Full || entry.Advanced != advanced)
                {
                    continue;
                }

                var card = cards.Find(c => c.TypeNo == entry.TypeNo);
                if (card == null)
                {
                    card = new Group
                    {
                        GenreCode = entry.GenreCode,
                        Full = entry.Full,
                        Advanced = entry.Advanced,
                        TypeNo = entry.TypeNo,
                    };
                    cards.Add(card);
                }

                card.Takes.Add(entry);
            }

            foreach (var card in cards)
            {
                card.Takes.Sort(compareTakes);
            }

            return cards;
        }

        /// <summary>Первая группа номера типа на вкладке класса (T95, разделы 9-10; S87, T82):
        /// группы с таким номером на вкладке нет — null.</summary>
        public Group? FindOfType(List<RecordEntry> records, string genreCode, bool advanced, bool full, int typeNumber)
        {
            foreach (var card in Build(records, genreCode, advanced, full))
            {
                if (int.TryParse(card.TypeNo, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var number)
                    && number == typeNumber)
                {
                    return card;
                }
            }

            return null;
        }
    }
}

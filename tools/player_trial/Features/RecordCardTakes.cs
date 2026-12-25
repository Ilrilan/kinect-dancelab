// RecordCardTakes.cs — ряд исполнений связки (T111f8sl3, правило размеров файлов): поле и
// методы группы «исполнения» переехали из RecordCardFeature.cs слово в слово, поведение
// не меняется. Каталог окна приходит Func-ом (узкая поверхность вместо host); запоминание
// выбора из OpenRecord — метод Remember, строка слова в слово. Обёртки с прежними именами
// остались в RecordCardFeature (TakesOf, ResolveTake).

using System;
using System.Collections.Generic;
using System.Linq;

namespace PlayerTrial
{
    /// <summary>Ряд исполнений связки карточки записи (T95, разделы 5, 9): тот же стиль, класс
    /// и номер, порядок CompareTakes; выбор запоминается на время запуска окна.</summary>
    internal sealed class RecordCardTakes
    {
        private readonly Func<List<RecordEntry>> catalog; // каталог окна: читается в момент вызова

        /// <summary>Запомненное исполнение связки «стиль, класс, номер → имя» на время запуска окна
        /// (specs/player/trial-catalog.md, раздел 5, T95): открытие связки из библиотеки берёт его,
        /// иначе первое.</summary>
        internal readonly Dictionary<string, string> takeSelection = new Dictionary<string, string>();

        public RecordCardTakes(Func<List<RecordEntry>> catalog)
        {
            this.catalog = catalog;
        }

        /// <summary>Исполнения связки записи (T95, раздел 5): тот же стиль, класс и номер,
        /// порядок CompareTakes — с видео сначала, затем по номеру танцора, затем по имени.
        /// Полный танец — единственное исполнение сам, а не связки того же номера
        /// (specs/player/trial-catalog.md, раздел 12, поправка первого контура T98a).</summary>
        internal List<RecordEntry> TakesOf(RecordEntry entry)
        {
            if (entry.Full)
            {
                return new List<RecordEntry> { entry };
            }

            var takes = catalog().Where(e => !e.Full
                && e.GenreCode == entry.GenreCode
                && e.Advanced == entry.Advanced
                && e.TypeNo == entry.TypeNo).ToList();
            takes.Sort(PreGameChrome.CompareTakes);
            return takes;
        }
        /// <summary>Ключ связки в takeSelection (T95, раздел 9): стиль, класс, номер.</summary>
        private static string TakeKey(RecordEntry entry)
        {
            return entry.GenreCode + "|" + (entry.Full ? "full" : entry.Advanced ? "advanced" : "basic")
                + "|" + entry.TypeNo;
        }
        /// <summary>Запоминание выбора при открытии карточки (T95, раздел 5): строка из
        /// OpenRecord слово в слово, у ряда исполнений она своя.</summary>
        internal void Remember(RecordEntry entry, string seq)
        {
            takeSelection[TakeKey(entry)] = seq;
        }
        /// <summary>Открытие связки из библиотеки (T95, раздел 5): запомненное исполнение,
        /// если оно есть, иначе первое — Seq из цели команды Record.Open.</summary>
        internal string ResolveTake(string seq)
        {
            var entry = catalog().FirstOrDefault(e => e.Seq == seq);
            if (entry != null && takeSelection.TryGetValue(TakeKey(entry), out var remembered))
            {
                return remembered;
            }

            return seq;
        }
    }
}

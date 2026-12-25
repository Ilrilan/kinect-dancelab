// HistoryCatalogInfo — соответствие «строка каталога или имя seq → поля строки истории
// и название танца» (T111f8sd7): методы CatalogHistoryFields и DanceRefCardTitle переехали
// из HistoryFeature слово в слово; HistoryFeature и DanceRefCatalog ведут к ним прежними
// именами и сигнатурами.

using System.Text.RegularExpressions;

namespace DanceLab.Player
{
    /// <summary>Отображение каталога в тексты строки истории (T111f8sd7): без состояния,
    /// только два статических метода.</summary>
    internal static class HistoryCatalogInfo
    {
        /// <summary>Стиль, класс, номер и название записи для строки истории (trial-history,
        /// раздел 2, T103c): из каталога, название — как показывает карточка записи; записи нет
        /// ни в одном каталоге — разбор имени seq, как в GameTrackTitle. Общий путь попыток
        /// (AppendAttemptCore) и показов (WritePreviewRow, S106, T109o2).</summary>
        internal static void Fields(string seq, RecordEntry? entry, out string style, out string level, out string typeNo, out string title)
        {
            if (entry != null)
            {
                style = entry.GenreCode;
                level = entry.Full ? "full" : entry.Advanced ? "advanced" : "basic";
                typeNo = entry.Full ? string.Empty : entry.TypeNo;
                // название — вторая строка правой колонки карточки записи, без заголовка уровня
                title = entry.Full
                    ? (entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo)
                    : entry.GenreName;
            }
            else
            {
                // записи нет ни в одном каталоге: стиль, класс и номер из имени, как в GameTrackTitle
                var parts = seq.Split('_');
                style = parts.Length > 0 ? parts[0].TrimStart('g') : string.Empty;
                level = parts.Length > 1 && parts[1] == "sFM" ? "advanced" : "basic";
                typeNo = string.Empty;
                title = string.Empty;
                if (parts.Length > 4)
                {
                    var number = Regex.Match(parts[4], @"\d+");
                    if (number.Success)
                    {
                        typeNo = number.Value;
                    }
                }
            }
        }

        /// <summary>Название танца, каким его показывает карточка записи (trial-history, раздел 4):
        /// у связки — название стиля, у полного танца — песня или «Танец N».</summary>
        internal static string CardTitle(RecordEntry entry)
        {
            return entry.Full
                ? (entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo)
                : entry.GenreName;
        }
    }
}

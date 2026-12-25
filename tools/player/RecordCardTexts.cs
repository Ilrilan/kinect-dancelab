// RecordCardTexts.cs — названия карточки записи: «Связка N», песня или «Танец N», «Танцор N».
// Вынесено из PreGameChrome.Card.cs (T111f8sl6, S145, T95, T98): код перенесён слово в слово;
// снаружи класса вызовы идут через обёртки PreGameChrome.RecordTitle и DanceTitle.

namespace DanceLab.Player
{
    /// <summary>
    /// Тексты названий карточки записи: название записи по виду, название танца и подпись
    /// исполнения (S145, T95, T98). Код перенесён из PreGameChrome.Card.cs без изменений (T111f8sl6).
    /// </summary>
    internal static class RecordCardTexts
    {
        /// <summary>Название записи (S145): у связки «Связка N» по номеру типа, у полного танца
        /// песня или «Танец N» (DanceTitle).</summary>
        internal static string RecordTitle(RecordEntry entry)
        {
            return entry.Full ? DanceTitle(entry) : "Связка " + entry.TypeNo;
        }
        /// <summary>Название танца (T98, раздел 12): песня; в каталоге прочерк — «Танец N» по номеру типа.</summary>
        internal static string DanceTitle(RecordEntry entry)
        {
            return entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo;
        }
        /// <summary>Подпись исполнения (T95, раздел 7): «Танцор N» — номер танцора без ведущих
        /// нулей, у исполнения без видео через точку «без видео»; без номера танцора — «Исполнение k»
        /// по порядку.</summary>
        internal static string TakeTitle(RecordEntry take, int index)
        {
            if (int.TryParse(take.Dancer, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var dancer))
            {
                return "Танцор " + dancer.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + (take.HasVideo ? string.Empty : " · без видео");
            }

            return "Исполнение " + (index + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}

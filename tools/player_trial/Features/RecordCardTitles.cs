// RecordCardTitles.cs — заголовок трека игрового экрана и отладки (T111f8sl3, правило размеров
// файлов): статический метод GameTrackTitle переехал из RecordCardFeature.cs слово в слово,
// поведение не меняется. RecordCardFeature.GameTrackTitle остаётся обёрткой с прежней
// сигнатурой — её зовут MainWindow.Card.cs и прежние тесты фичи.

using System.Text.RegularExpressions;

namespace PlayerTrial
{
    /// <summary>Заголовок трека (вынесено из RecordCardFeature, T111f8sl3).</summary>
    internal static class RecordCardTitles
    {
        /// <summary>
        /// Название трека для игрового экрана (specs/player/trial-labels.md, раздел 3): у полного
        /// танца из каталога игры — «Брейк · AlphaTeam» (стиль и песня), без песни «Локинг · Танец 3»
        /// (T98c, specs/player/trial-catalog.md, раздел 12); форма оформления не важна — в отладке
        /// то же. У связок в игре «Локинг · базовая связка 5» — название стиля через
        /// RecordCatalog.GenreName по коду из имени записи (gLO…), класс «базовая связка» (sBM) или
        /// «продвинутая связка» (sFM), номер связки — цифры части mXXN (mLO5 даёт 5); чужой формат
        /// имени остаётся как есть. В отладке «LO · базовый · mLO5» по имени
        /// gLO_sBM_cAll_d14_mLO5_ch02 (S52).
        /// </summary>
        internal static string GameTrackTitle(string seq, bool gameForm, RecordEntry? entry)
        {
            // полный танец, открытый из каталога: заголовок по записи, а не по имени файла (T98c)
            if (entry is { Full: true })
            {
                var dance = entry.Title.Length > 0
                    ? entry.Title
                    : "Танец " + entry.TypeNo.TrimStart('m'); // номер танца в стиле, без буквы m
                return entry.GenreName + " · " + dance;
            }

            var parts = seq.Split('_');
            if (parts.Length < 5)
            {
                return seq;
            }

            if (!gameForm)
            {
                var level = parts[1] == "sBM" ? "базовый" : "продвинутый";
                return parts[0].TrimStart('g') + " · " + level + " · " + parts[4];
            }

            // другой класс или номер без цифр — чужое имя, остаётся как есть
            if (parts[1] != "sBM" && parts[1] != "sFM")
            {
                return seq;
            }

            var number = Regex.Match(parts[4], @"\d+");
            if (!number.Success)
            {
                return seq;
            }

            return RecordCatalog.GenreName(parts[0].TrimStart('g')) + " · "
                + (parts[1] == "sBM" ? "базовая связка " : "продвинутая связка ") + number.Value;
        }
    }
}

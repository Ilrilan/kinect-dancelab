// ScreenTitles.cs — заголовки экранов для «хлебных крошек» шапки (S142): чистое соответствие
// «экран -> текст». Статические подписи живут в таблице ScreenTable (T112s-a2,
// specs/player/architecture.md, принцип 7: список экранов живёт один раз); здесь остались
// только динамические части: жанр вкладки записей (S144), название записи карточки (S145),
// счёт попыток «Истории» (T112z-e3-c), заголовок заглушки.

using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Заголовки экранов до трека (S142): текст «хлебных крошек» по текущему экрану
    /// (specs/player/pre-game.md). Статические подписи берёт из ScreenTable (T112s-a2),
    /// динамические части собирает здесь.
    /// </summary>
    internal static class ScreenTitles
    {
        /// <summary>Текст крошек по экрану: stubTitle — заголовок заглушки, genreCode — код жанра
        /// открытой вкладки записей (S144), recordTitle — название записи карточки или null
        /// (S145; на карточке без записи заголовок «Записи»), historyCount — число попыток
        /// «Истории» (T112z-e3-c).</summary>
        public static string For(PreGameScreen screen, string stubTitle, string genreCode, string? recordTitle,
            int historyCount = 0)
        {
            switch (screen)
            {
                case PreGameScreen.Records:
                    return "Записи: " + RecordCatalog.GenreName(genreCode);
                case PreGameScreen.Record:
                    // заголовок карточки — название записи («Связка 1»), стиль называют «‹ Записи»
                    // и строка состояния (S145, уточнение 18.12.2026; T109lm)
                    return recordTitle ?? ScreenTable.Describe(screen).Title;
                case PreGameScreen.History:
                    // счёт попыток в заголовке (ux-profiles 2, T112z-e3-c): «История: попыток 22»,
                    // как «Записи: Локин» (S144); строка состояния остаётся подсказке жестов
                    return "История: попыток " + historyCount.ToString(System.Globalization.CultureInfo.InvariantCulture);
                case PreGameScreen.Stub:
                    return stubTitle;
                default:
                    return ScreenTable.Describe(screen).Title;
            }
        }
    }
}

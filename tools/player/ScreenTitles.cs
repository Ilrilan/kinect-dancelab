// ScreenTitles.cs — заголовки экранов для «хлебных крошек» шапки (S142): чистое соответствие
// «экран -> текст». Вынесено из PreGameChrome.Navigation.cs, метод SetBreadcrumbs
// (T111f8sl4, specs/player/architecture.md): switch перенесён слово в слово, обращения
// к приватным членам (stubTitle, genreCode, currentRecord) заменены параметрами, поведение прежнее.

using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Заголовки экранов до трека (S142): текст «хлебных крошек» по текущему экрану
    /// (specs/player/pre-game.md). Вынесено из PreGameChrome.SetBreadcrumbs (T111f8sl4).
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
                case PreGameScreen.Login:
                    return "Вход";
                case PreGameScreen.Menu:
                    return "Главное меню";
                case PreGameScreen.Styles:
                    return "Стиль";
                case PreGameScreen.Records:
                    return "Записи: " + RecordCatalog.GenreName(genreCode);
                case PreGameScreen.Record:
                    // заголовок карточки — название записи («Связка 1»), стиль называют «‹ Записи»
                    // и строка состояния (S145, уточнение 18.12.2026; T109lm)
                    return recordTitle ?? "Записи";
                case PreGameScreen.Camera:
                    return "Ракурс"; // экран положений (S146, T109lc)
                case PreGameScreen.Views:
                    return "Ракурсы эталона"; // экран числа ракурсов (S146, T109zc2)
                case PreGameScreen.Tutorial:
                    return "Обучение";
                case PreGameScreen.SceneCheck:
                    return "Проверка сцены";
                case PreGameScreen.SceneParams:
                    return "Параметры сцены"; // S117, T109t1
                case PreGameScreen.SceneSetup:
                    return "Настройка сцены"; // S112, T109t2
                case PreGameScreen.Scene3d:
                    return "3D сцена"; // S118, T109t2
                case PreGameScreen.Settings:
                    return "Настройки"; // specs/player/settings.md, S2, T110ae3
                case PreGameScreen.Profiles:
                    return "Кто играет"; // S147, T109ld
                case PreGameScreen.Profile:
                    return "Профиль";
                case PreGameScreen.ProfileEdit:
                    return "Изменить"; // S147, T109ld
                case PreGameScreen.ProfileColours:
                    return "Цвет";
                case PreGameScreen.ProfileDelete:
                    return "Удалить";
                case PreGameScreen.History:
                    // счёт попыток в заголовке (ux-profiles 2, T112z-e3-c): «История: попыток 22»,
                    // как «Записи: Локин» (S144); строка состояния остаётся подсказке жестов
                    return "История: попыток " + historyCount.ToString(System.Globalization.CultureInfo.InvariantCulture);
                case PreGameScreen.NextUp:
                    return "Что потренировать";
                case PreGameScreen.Measures:
                    return "Мерки";
                case PreGameScreen.PreviewOffer:
                    return "Показ"; // предложение показа (S106, T109o2)
                case PreGameScreen.PreviewDone:
                    return "Показ закончен"; // конец показа (S106, T109o2)
                case PreGameScreen.Stub:
                    return stubTitle;
                default:
                    return string.Empty;
            }
        }
    }
}

// BackButtonLabels.cs — подпись кнопки «‹ Назад» шапки по уровню экрана (S142, словарь меток):
// чистое соответствие «экран -> текст». Вынесено из PreGameChrome.Navigation.cs, метод
// BackButtonText (T111f8sl4, specs/player/trial-architecture.md): switch перенесён слово в слово,
// обращения к приватным членам (ProfileReturnScreen, editBack, editBackCloses) заменены
// параметрами, поведение прежнее.

using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>
    /// Подписи «‹ Назад» (S142, словарь меток specs/player/trial-labels.md): куда ведёт кнопка
    /// шапки. Вынесено из PreGameChrome.BackButtonText (T111f8sl4).
    /// </summary>
    internal static class BackButtonLabels
    {
        /// <summary>Текст «‹ Назад» по уровню: profileReturnScreen — экран, откуда открыто
        /// поддерево профилей (S67, S142); editBack и editBackCloses — состояние редактора
        /// профиля (S147, T107c3).</summary>
        public static string For(PreGameScreen screen, PreGameScreen profileReturnScreen, PreGameScreen editBack, bool editBackCloses)
        {
            switch (screen)
            {
                case PreGameScreen.Styles:
                case PreGameScreen.Tutorial:
                case PreGameScreen.SceneCheck: // шапка общая на быстрой проверке (S114, T109t4)
                case PreGameScreen.SceneParams: // параметры сцены открыты из главного меню (S117, T109t1)
                case PreGameScreen.Settings: // настройки открыты из главного меню — экран первого уровня (S2, specs/player/trial-settings.md, T110ae4)
                case PreGameScreen.SceneSetup:
                case PreGameScreen.Scene3d:
                case PreGameScreen.Stub:
                    return "‹ Главное";
                case PreGameScreen.Records:
                    return "‹ Стили";
                case PreGameScreen.Record:
                    return "‹ Записи";
                case PreGameScreen.Views:
                    return "‹ Ракурс"; // «‹ Назад» с «Ракурсов эталона» ведёт на «Ракурс» (S146, T109zc2)
                case PreGameScreen.Profiles:
                    return profileReturnScreen == PreGameScreen.Menu
                        ? "‹ Главное"
                        : profileReturnScreen == PreGameScreen.Login ? "‹ Назад"
                        : profileReturnScreen == PreGameScreen.Styles ? "‹ Стили" : "‹ Записи";
                case PreGameScreen.Profile:
                    return "‹ Кто играет"; // S147, T109ld
                case PreGameScreen.ProfileEdit:
                    if (editBackCloses)
                    {
                        return "‹ Назад"; // создание со входа: закрытие экранов профилей (S67, T107c3)
                    }

                    return editBack == PreGameScreen.Profiles ? "‹ Кто играет" : "‹ Профиль";
                case PreGameScreen.ProfileColours:
                case PreGameScreen.ProfileDelete:
                case PreGameScreen.History:
                case PreGameScreen.NextUp:
                case PreGameScreen.Measures:
                    return "‹ Профиль"; // S147, T109ld
                case PreGameScreen.PreviewOffer:
                case PreGameScreen.PreviewDone:
                    return "‹ Назад"; // ведёт на карточку записи, подпись без уровня (S106, 19.12.2026; T109lm)
                default:
                    return "‹ Назад";
            }
        }
    }
}

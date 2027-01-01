// BackButtonLabels.cs — подпись кнопки «‹ Назад» шапки (S142, словарь меток): статичную
// строку читает из таблицы дескрипторов ScreenTable, два динамических экрана считает по
// правилу из дескриптора (T112s-b3, specs/player/architecture.md, принцип 7). Раньше
// переключался по экрану (T111f8sl4): строки перенесены в дескрипторы слово в слово,
// поведение прежнее.

using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Подписи «‹ Назад» (S142, словарь меток specs/player/labels.md): куда ведёт кнопка
    /// шапки. Статичные строки живут в ScreenTable (T112s-b3).
    /// </summary>
    internal static class BackButtonLabels
    {
        /// <summary>Текст «‹ Назад» по уровню: profileReturnScreen — экран, откуда открыто
        /// поддерево профилей (S67, S142); editBack и editBackCloses — состояние редактора
        /// профиля (S147, T107c3).</summary>
        public static string For(PreGameScreen screen, PreGameScreen profileReturnScreen, PreGameScreen editBack, bool editBackCloses)
        {
            ScreenDescriptor descriptor = ScreenTable.Describe(screen);
            switch (descriptor.BackLabelRule)
            {
                case BackLabelRule.ByProfileReturnScreen:
                    return profileReturnScreen == PreGameScreen.Menu
                        ? "‹ Главное"
                        : profileReturnScreen == PreGameScreen.Login ? "‹ Назад"
                        : profileReturnScreen == PreGameScreen.Styles ? "‹ Стили" : "‹ Записи";
                case BackLabelRule.ByEditorState:
                    if (editBackCloses)
                    {
                        return "‹ Назад"; // создание со входа: закрытие экранов профилей (S67, T107c3)
                    }

                    return editBack == PreGameScreen.Profiles ? "‹ Кто играет" : "‹ Профиль";
                default:
                    return descriptor.BackLabel;
            }
        }
    }
}

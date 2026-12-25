// DuoSlotButtons.cs — кнопки места экрана входа вдвоём (duel, раздел 4).
// Перенос из PreGameChrome (T111f7b, specs/player/architecture.md).

namespace DanceLab.Player
{
    /// <summary>Кнопки места (duel, раздел 4, T107c2): None — счёт идёт, Solo — «Войти одному»,
    /// Confirm — «Это я» и «Выбрать профиль», Choose — «Выбрать профиль» и «Новый профиль».</summary>
    internal enum DuoSlotButtons
    {
        None,

        Solo,

        Confirm,

        Choose,
    }
}

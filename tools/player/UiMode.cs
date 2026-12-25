// Режим оформления окна пробного плеера (S50): «Отладка» и «Игра».
// Вынесен из GameChrome.cs, задача T111f8d,
// правило о размерах файлов (specs/player/architecture.md, «Размеры и размещение»).

namespace DanceLab.Player
{
    /// <summary>Режим оформления окна пробного плеера (S50): «Отладка» и «Игра».</summary>
    internal enum UiMode
    {
        Debug,
        Game,
    }
}

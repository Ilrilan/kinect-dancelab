// T111f5d2a: семейство Login — имена целей нажатия до игры: вход и вдвоём
// (specs/player/trial-architecture.md, пункт T111f5d2a). Правило имени: цель вида
// <Область>.<Кнопка>; цель с аргументом строится функцией, ключ строки для неё
// заканчивается двоеточием, аргумент не содержит двоеточия — по образцу PauseCameraPrefix
// и PauseCamera в Targets.cs. Настоящие имена и константы приносит задача семейств.

namespace DanceLab.Core.Flow
{
    /// <summary>Части класса Targets: семейство Login (вход и вдвоём); константы имён
    /// добавит задача семейств.</summary>
    public static partial class Targets
    {
    }
}

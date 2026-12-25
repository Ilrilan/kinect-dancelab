// T111f4c: часть каталога состояний обхода — состояния шагов семейства Misc (T111f4c-j):
// два шага экрана настроек — страница удержания и страница способов (подача: экран
// Settings и страница).

using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Settings;

namespace DanceLab.View.Tests
{
    /// <summary>Часть GestureTargetsTree: состояния шагов семейства Misc (T111f4c-j).</summary>
    internal static partial class GestureTargetsTree
    {
        /// <summary>Состояния шагов семейства Misc (T111f4c): шаги экрана настроек.</summary>
        internal static IEnumerable<State> MiscVariants()
        {
            yield return new State(
                "Настройки: шаг удержания",
                PreGameScreen.Settings,
                c => { c.SetTuning(new TuningSettings(2.5)); c.Show(PreGameScreen.Settings); },
                null);
            yield return new State(
                "Настройки: страница способов",
                PreGameScreen.Settings,
                c => { c.SetTuning(new TuningSettings(2.5)); c.Show(PreGameScreen.Settings); },
                (c, r) => c.ShowMethodsPage());
        }
    }
}

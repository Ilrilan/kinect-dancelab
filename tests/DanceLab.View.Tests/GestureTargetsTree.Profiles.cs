// T111f4b2: часть каталога состояний обхода — состояния шагов семейства Profiles
// (T111f4c-j): список «Кто играет» на шагах Plain и FromLogin; адрес возврата списка
// пишет вид при входе в поддерево профилей с непрофильного экрана (PreGameChrome.
// Navigation.cs), поэтому кормление перед показом списка явно показывает экран входа.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using static DanceLab.View.Tests.LayoutFitsProfilesData;

namespace DanceLab.View.Tests
{
    /// <summary>Часть GestureTargetsTree: состояния шагов семейства Profiles (T111f4c-j).</summary>
    internal static partial class GestureTargetsTree
    {
        /// <summary>Состояния шагов семейства Profiles (T111f4c-j): список с демо-профилями,
        /// открытый с главного меню (шаг Plain) и со входа (шаг FromLogin); экран входа
        /// показывается явно, чтобы адрес возврата не зависел от порядка обхода каталога.</summary>
        internal static IEnumerable<State> ProfilesVariants()
        {
            yield return new State(
                "Кто играет: список с главного меню (шаг Plain)",
                PreGameScreen.Profiles,
                c => { DemoProfilesInto(c); c.Show(PreGameScreen.Menu); c.Show(PreGameScreen.Profiles); },
                null);
            yield return new State(
                "Кто играет: список со входа (шаг FromLogin)",
                PreGameScreen.Profiles,
                c => { DemoProfilesInto(c); c.Show(PreGameScreen.Login); c.Show(PreGameScreen.Profiles); },
                null);
        }
    }
}

// T111f4b2: часть каталога состояний обхода — состояния шагов семейства Profiles
// (T111f4c-j): пока каталог пуст, состояния приносит задача семейства.

using System.Collections.Generic;

namespace DanceLab.View.Tests
{
    /// <summary>Часть GestureTargetsTree: состояния шагов семейства Profiles (T111f4c-j).</summary>
    internal static partial class GestureTargetsTree
    {
        /// <summary>Состояния шагов семейства Profiles (T111f4c-j); пока пусто.</summary>
        internal static IEnumerable<State> ProfilesVariants()
        {
            yield break;
        }
    }
}

// T111f4b2: часть каталога состояний обхода — состояния шагов семейства Record
// (T111f4c-j); шаги «Ракурса» приносит задача ряда ракурса (T111f4c).

using System.Collections.Generic;
using DanceLab.Core.Flow;
using static DanceLab.View.Tests.LayoutFitsCatalogData;

namespace DanceLab.View.Tests
{
    /// <summary>Часть GestureTargetsTree: состояния шагов семейства Record (T111f4c-j).</summary>
    internal static partial class GestureTargetsTree
    {
        /// <summary>Состояния шагов семейства Record (T111f4c-j): основной ряд и ряд второго
        /// ракурса «Ракурса» кормятся тем же путём, каким их кормит каталог состояний.</summary>
        internal static IEnumerable<State> RecordVariants()
        {
            yield return new State(
                "Ракурс: основной ряд (шаг Main)",
                PreGameScreen.Camera,
                c => CameraScreenInto(c, AllNinePositions()),
                null);
            yield return new State(
                "Ракурс: ряд второго ракурса (шаг Second)",
                PreGameScreen.Camera,
                c => CameraScreenInto(c, AllNinePositions()),
                (c, r) => { c.SetViewsState(2, "c03"); c.OpenSecondRow(); });
        }
    }
}

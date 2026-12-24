// T111f5d2a: семейство Record — строки Press до игры: запись, ракурсы, показ записи
// (specs/player/trial-architecture.md, пункт T111f5d2a). Пока набор пуст: настоящие имена
// целей и строки приносит задача семейств, она же наполняет только этот файл.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки Press семейства Record (запись, ракурсы, показ
    /// записи) в виде «экран → (ключ строки → варианты строк)».</summary>
    public static partial class PlayerFlow
    {
        internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> PreGameRecordRows()
        {
            return new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>();
        }
    }
}

// T111f2c1: часть таблицы PlayerFlow — строка корня ступени Play (specs/player/
// trial-architecture.md, Contract «Ядро: автомат состояний»). Пока ход танца не перенесён
// (T111f3), ключ таблицы один: Cancel покачиванием — мост LegacyShake (цель — тот же корень,
// состояние не меняется, путь решает прежний код окна).

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: корень ступени Play — строка одна.</summary>
    public static partial class PlayerFlow
    {
        // Корень ступени Play: ключ таблицы, пока ход танца не перенесён (T111f3) — строка одна.
        private static readonly FlowState PlayRoot = FlowState.Play(string.Empty);

        private static readonly IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, FlowEdge>> PlayRows =
            new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, FlowEdge>>
        {
            [PlayRoot] = Row(
                (CommandKind.Cancel, PlayRoot, "LegacyShake")),
        };
    }
}

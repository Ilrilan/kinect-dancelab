// T111f4d (часть b1): записывающая раковина событий до игры для тестов фич: Emit
// добавляет пару (вид, цель) в список, команды в автомат не подаются.

namespace DanceLab.View.Tests
{
    using System.Collections.Generic;
    using DanceLab.Core.Flow;
    using DanceLab.Player;

    /// <summary>Раковина событий до игры в тестах (T111f4d): хранит записанные пары.</summary>
    internal sealed class RecordingPreGameFlow : IPreGameFlow
    {
        /// <summary>Записанные события в порядке подачи: пары (вид, цель).</summary>
        internal List<(CommandKind Kind, string? TargetId)> Events { get; } = new();

        /// <inheritdoc/>
        public void Emit(CommandKind kind, string? targetId)
        {
            Events.Add((kind, targetId));
        }
    }
}

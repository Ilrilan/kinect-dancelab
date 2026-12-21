// T111f3b4: записывающий двойник поверхности хода фичи попытки (specs/player/trial-play-states.md,
// «Контракт (проект)» → «Поверхность хода фичи попытки»): Emit кладёт команду в список, автомат
// не трогает — факты фичи проверяют поданные события без окна. Все фичи попытки в тестах
// получают его в конструкторе (AttemptFeatureTests, AttemptPauseScreensTests, AttemptEventTests).

using System.Collections.Generic;
using DanceLab.Core.Flow;
using PlayerTrial;

namespace DanceLab.View.Tests
{
    /// <summary>Двойник IAttemptFlow: поданные события попытки записываются для проверок.</summary>
    internal sealed class StubAttemptFlow : IAttemptFlow
    {
        /// <summary>Поданные события в порядке подачи: вид и цель команды.</summary>
        public List<(CommandKind Kind, string? TargetId)> Events { get; } = new List<(CommandKind, string?)>();

        public void Emit(CommandKind kind, string? targetId)
        {
            Events.Add((kind, targetId));
        }
    }
}

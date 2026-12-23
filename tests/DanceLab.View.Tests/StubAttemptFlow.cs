// T111f3b4+T111f3c1a: записывающий двойник поверхности хода фичи попытки (specs/player/trial-play-states.md,
// «Контракт (проект)» → «Поверхность хода фичи попытки»): Emit кладёт команду в список, автомат
// не трогает — факты фичи проверяют поданные события без окна; Jump кладёт шаг в список Jumps,
// Step — свойство с установкой (по умолчанию пустая строка: двойник не на ступени Play).
// Все фичи попытки в тестах получают его в конструкторе (AttemptFeatureTests,
// AttemptPauseScreensTests, AttemptEventTests, AttemptStepTests).

using System.Collections.Generic;
using DanceLab.Core.Flow;
using PlayerTrial;

namespace DanceLab.View.Tests
{
    /// <summary>Двойник IAttemptFlow: поданные события попытки и записанные шаги — для проверок.</summary>
    internal sealed class StubAttemptFlow : IAttemptFlow
    {
        /// <summary>Поданные события в порядке подачи: вид и цель команды.</summary>
        public List<(CommandKind Kind, string? TargetId)> Events { get; } = new List<(CommandKind, string?)>();

        /// <summary>Шаг ступени Play у автомата; тест ставит непустой, чтобы фича была «на ступени».</summary>
        public string Step { get; set; } = string.Empty;

        /// <summary>Записанные переходы в порядке записи: аргументы Jump (шаг уже по условиям метода, Outcome применён).</summary>
        public List<string> Jumps { get; } = new List<string>();

        public void Emit(CommandKind kind, string? targetId)
        {
            Events.Add((kind, targetId));
        }

        public void Jump(string step)
        {
            Jumps.Add(step);
            Step = step; // как настоящий AttemptFlow.Jump: автомат встаёт на шаг раньше действия (C1c-1)
        }

        /// <summary>Программные переходы в порядке записи: шаг ступени Play и причина (B7a).</summary>
        public List<(string Step, string Reason)> ProgramNotes { get; } = new List<(string, string)>();

        public void NoteProgram(string step, string reason)
        {
            ProgramNotes.Add((step, reason));
            Step = step; // программный переход переводит автомат на шаг, как координатор (C1c-1)
        }
    }
}

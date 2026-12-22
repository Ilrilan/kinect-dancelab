// T111f8p (T111f8, specs/player/trial-architecture.md): контракт IAttemptFlow фичи попытки — вынесен из AttemptFeature.cs слово в слово.

using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Поверхность хода фичи попытки (specs/player/trial-play-states.md, «Контракт
    /// (проект)» → «Поверхность хода фичи попытки», T111f3b4 + T111f3c1): фича подаёт события
    /// попытки через окно и пишет шаг автомата; переходников ввода она не знает (принцип 1
    /// родительского контракта, К7). Реализует окно и передаёт фиче в конструкторе
    /// (образец — IAttemptActions).</summary>
    internal interface IAttemptFlow
    {
        /// <summary>Подаёт событие попытки в автомат с источником Program.</summary>
        void Emit(CommandKind kind, string? targetId);

        /// <summary>Текущий шаг ступени Play у автомата: имя без Play., суффикс .Stop
        /// сохраняется; вне ступени Play — пустая строка (T111f3c1).</summary>
        string Step { get; }

        /// <summary>Запись шага автомата тем же единственным методом записи FlowMachine.Jump,
        /// что у водителей проверок; строку журнала не пишет (T111f3c1).</summary>
        void Jump(string step);

        /// <summary>Программный переход в шаг ступени Play (B7a, specs/player/trial-architecture-change.md):
        /// автомат пишет тем же Jump, строку flow пишет координатор с источником Program
        /// («откуда → куда; Program; причина»); таблицу не спрашивает. Для программных входов, которые
        /// всегда ведут в один известный шаг: начало показа, вход в попытку.</summary>
        void NoteProgram(string step, string reason);
    }
}

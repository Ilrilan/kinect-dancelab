// T111f3b4+T111f3c1a: реализация поверхности хода фичи попытки (specs/player/trial-play-states.md,
// «Контракт (проект)» → «Поверхность хода фичи попытки»): источник Program и подача в общий
// вход; Step читает шаг у автомата. Шаг ступени Play пишет только автомат: координатор по
// строке таблицы, программным переходам (NoteProgram) и границе ступени, водители проверок и
// снимков из окна (IGameChecks.StagePlay). С задачи C2 изменения автомата
// (specs/player/trial-architecture-change.md) сверка «шаг = линза(поля)» снята: семь признаков
// хода читаются из шага автомата и данных носителя (AttemptFlags), сверки нет чему расходиться.
// Фича попытки переходников ввода не знает (принцип 1 родительского контракта, К7): окно
// отдаёт ей эту поверхность в конструкторе, как IAttemptActions.

namespace PlayerTrial
{
    using System;
    using DanceLab.Core.Flow;

    /// <summary>Раковина событий попытки: Emit подаёт команду в общий вход с источником
    /// Program; Step читает шаг ступени Play у автомата (T111f3c1a); маршалирование в поток
    /// интерфейса ведёт UserInput (К9).</summary>
    internal sealed class AttemptFlow : IAttemptFlow
    {
        private readonly UserInput input;
        private readonly FlowMachine machine;
        private readonly FlowCoordinator coordinator;

        /// <summary>Части окно отдаёт в конструкторе: вход команд, автомат и координатор (для
        /// программных переходов NoteProgram).</summary>
        public AttemptFlow(UserInput input, FlowMachine machine, FlowCoordinator coordinator)
        {
            this.input = input ?? throw new ArgumentNullException(nameof(input));
            this.machine = machine ?? throw new ArgumentNullException(nameof(machine));
            this.coordinator = coordinator ?? throw new ArgumentNullException(nameof(coordinator));
        }

        /// <summary>Событие попытки в автомат: тот же вид и та же цель, источник Program
        /// (спека trial-play-states.md, «Команды и события ступени Play», «Путь события»).</summary>
        public void Emit(CommandKind kind, string? targetId)
        {
            input.Submit(new FlowCommand(kind, targetId, FlowSource.Program));
        }

        /// <summary>Текущий шаг ступени Play у автомата: имя без Play., суффикс .Stop
        /// сохраняется; вне ступени Play — пустая строка (T111f3c1).</summary>
        public string Step => machine.State.Stage == Stage.Play ? machine.State.Step : string.Empty;

        /// <summary>Программный переход в шаг ступени Play (B7a): «откуда» — текущее состояние
        /// автомата; автомат и строку flow пишет координатор (NoteProgram).</summary>
        public void NoteProgram(string step, string reason)
        {
            coordinator.NoteProgram(machine.State, FlowState.Play(step), reason);
        }
    }
}

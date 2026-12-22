// T111f3b4+T111f3c1a: реализация поверхности хода фичи попытки (specs/player/trial-play-states.md,
// «Контракт (проект)» → «Поверхность хода фичи попытки»): источник Program и подача в общий
// вход; с T111f3c1a фича пишет шаг автомата — Jump тем же единственным методом записи
// FlowMachine.Jump, что у водителей проверок, Step читает шаг у автомата; после записи Jump
// сверяет «шаг = линза(поля)» и при расхождении сообщает координатору (строку flow с
// окончанием «; флаги разошлись» пишет координатор — писатель строки остаётся один; линза
// снимается в части 2, T111f3c1). Фича попытки переходников ввода не знает (принцип 1
// родительского контракта, К7): окно отдаёт ей эту поверхность в конструкторе, как IAttemptActions.

namespace PlayerTrial
{
    using System;
    using DanceLab.Core.Flow;

    /// <summary>Раковина событий попытки: Emit подаёт команду в общий вход с источником
    /// Program; Step и Jump — шаг ступени Play у автомата (T111f3c1a); маршалирование в поток
    /// интерфейса ведёт UserInput (К9).</summary>
    internal sealed class AttemptFlow : IAttemptFlow
    {
        private readonly UserInput input;
        private readonly FlowMachine machine;
        private readonly Func<FlowState> readLens;
        private readonly FlowCoordinator coordinator;

        /// <summary>Части окно отдаёт в конструкторе: автомат, тот же читатель линзы
        /// ReadFlowState, что передан координатору, и координатор (T111f3c1a).</summary>
        public AttemptFlow(UserInput input, FlowMachine machine, Func<FlowState> readLens, FlowCoordinator coordinator)
        {
            this.input = input ?? throw new ArgumentNullException(nameof(input));
            this.machine = machine ?? throw new ArgumentNullException(nameof(machine));
            this.readLens = readLens ?? throw new ArgumentNullException(nameof(readLens));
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

        /// <summary>Запись шага автомата тем же единственным методом записи FlowMachine.Jump,
        /// строку журнала не пишет (T111f3c1); после записи — сверка с линзой: расхождение
        /// уходит координатору, строку flow с окончанием пишет только он (T111f3c1a).</summary>
        public void Jump(string step)
        {
            machine.Jump(FlowState.Play(step));
            var lens = readLens();
            if (!lens.Equals(FlowState.Play(step)))
            {
                coordinator.NoteFlagMismatch(lens.Step); // шаг линзы без Play.
            }
        }

        /// <summary>Программный переход в шаг ступени Play (B7a): «откуда» — текущее состояние
        /// автомата; автомат и строку flow пишет координатор (NoteProgram).</summary>
        public void NoteProgram(string step, string reason)
        {
            coordinator.NoteProgram(machine.State, FlowState.Play(step), reason);
        }
    }
}

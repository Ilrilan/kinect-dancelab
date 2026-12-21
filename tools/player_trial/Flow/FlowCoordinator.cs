// T111f2b1+T111f3b0: проведение команды (specs/player/trial-architecture.md, Contract
// «Переходники: один вход команд»): вход → FlowMachine → действие по имени → строка
// журнала перехода. readState — временная линза состояния окна (правило «Временная
// линза», снимается в T111f5d): перед каждой командой координатор берёт состояние у окна
// и делает Jump (на ступени Play окно отдаёт именованный шаг — линза PlayLens, T111f3b0);
// после действия сверяет состояние окна с допустимыми исходами строки — To или один из
// AlsoTo (у строк-мостов сверка не делается: их путь решает прежний код) и при
// расхождении дописывает «; окно осталось: <имя>» — детектор ошибки таблицы. Строка flow
// описана в specs/player/trial-debug-journal.md (Contract, «Строка flow»).

namespace PlayerTrial
{
    using System;
    using System.Linq;
    using DanceLab.Core.Flow;

    /// <summary>Раковина UserInput: проводит команду через автомат, действие и журнал.</summary>
    internal sealed class FlowCoordinator
    {
        private readonly FlowMachine machine;
        private readonly FlowActions actions;
        private readonly SessionJournal? journal;
        private readonly Func<FlowState> readState;

        public FlowCoordinator(
            FlowMachine machine,
            FlowActions actions,
            SessionJournal? journal,
            Func<FlowState> readState)
        {
            this.machine = machine ?? throw new ArgumentNullException(nameof(machine));
            this.actions = actions ?? throw new ArgumentNullException(nameof(actions));
            this.journal = journal;
            this.readState = readState ?? throw new ArgumentNullException(nameof(readState));
        }

        /// <summary>Программный переход, которого в таблице нет (specs/player/trial-debug-journal.md,
        /// строка flow; specs/player/trial-scene-players.md, «Возврат в начало», T131b2): пишет ту же
        /// строку flow «<откуда>.Name → <куда>.Name; Program; <причина>», таблицу не спрашивает и
        /// состояние машины не меняет; окончания «окно осталось» нет — показ экрана окно проверяет само.</summary>
        public void NoteProgram(FlowState from, FlowState to, string reason)
        {
            journal?.Note("flow", from.Name + " → " + to.Name + "; Program; " + reason);
        }

        /// <summary>Единственный подписчик раковины UserInput: строки нет — команда ничего не делает.</summary>
        public void Handle(FlowCommand command)
        {
            machine.Jump(readState());

            var step = machine.Send(command);
            if (step == null)
            {
                return; // строки нет — команда ничего не делает (принцип 9)
            }

            actions.Execute(step); // исключения из действия не глотаются

            var details = step.From.Name + " → " + step.To.Name + "; " + step.Command.Kind;
            if (step.Command.Kind == CommandKind.Press)
            {
                details += " [" + step.Command.TargetId + "]";
            }

            details += "; " + step.Command.Source;

            var isBridge = step.Action.StartsWith("Legacy", StringComparison.Ordinal);
            if (!isBridge)
            {
                var windowState = readState();
                if (!windowState.Equals(step.To) && !(step.AlsoTo?.Contains(windowState) ?? false))
                {
                    details += "; окно осталось: " + windowState.Name;
                }
            }

            journal?.Note("flow", details);
        }
    }
}

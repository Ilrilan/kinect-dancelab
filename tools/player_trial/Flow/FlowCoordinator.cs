// T111f2b1+T111f3b0+T111f3c1a+T111f3c1b: проведение команды (specs/player/trial-architecture.md,
// Contract «Переходники: один вход команд»): вход → FlowMachine → действие по имени → строка
// журнала перехода. readState — временная линза состояния окна (правило «Временная
// линза», снимается в T111f5d): перед каждой командой координатор сверяет автомат с линзой
// без выравнивания (T111f3c1b: оба на ступени Play и шаги разные — NoteFlagMismatch) и затем
// делает Jump по линзе — пересинхронизация остаётся до части 2 (T111f3c1); после действия
// сверяет состояние окна с допустимыми исходами строки — To или один из
// AlsoTo (у строк-мостов сверка не делается: их путь решает прежний код) и при
// расхождении дописывает «; окно осталось: <имя>» — детектор ошибки таблицы. С T111f3c1a
// фича сама пишет шаг автомата (AttemptFlow.Jump), линза остаётся сверкой до части 2:
// расхождение «шаг фичи = линза(поля)» окно сообщает NoteFlagMismatch, и следующая строка
// flow (действие или NoteProgram) получает окончание «; флаги разошлись: <шаг>» — писатель
// строки flow остаётся один. Строка flow описана в specs/player/trial-debug-journal.md
// (Contract, «Строка flow»).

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
        private string? flagMismatch; // замечание о расхождении шага фичи и линзы (T111f3c1a) — до следующей строки flow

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
        /// состояние машины не меняет; окончания «окно осталось» нет — показ экрана окно проверяет само.
        /// Ждущее замечание о расхождении флагов (T111f3c1a) уходит в эту строку.</summary>
        public void NoteProgram(FlowState from, FlowState to, string reason)
        {
            journal?.Note("flow", from.Name + " → " + to.Name + "; Program; " + reason + FlagMismatchSuffix());
        }

        /// <summary>Замечание о расхождении «шаг фичи = линза(поля)» (T111f3c1a, спека
        /// trial-play-states.md, этап T111f3c1): окно сообщает шаг линзы после записи Jump;
        /// замечание живёт до следующей строки flow (в Handle или NoteProgram — что раньше),
        /// та получает окончание «; флаги разошлись: <шаг>». Пересинхронизация линзой, сверка
        /// исхода и текст строки без расхождения не меняются (линза снимается в части 2).</summary>
        public void NoteFlagMismatch(string lensStep)
        {
            flagMismatch = lensStep;
        }

        /// <summary>Окончание строки flow по ждущему замечанию (T111f3c1a): замечание снимается —
        /// окончание дописывается ровно один раз; замечания нет — пустая строка.</summary>
        private string FlagMismatchSuffix()
        {
            var note = flagMismatch;
            flagMismatch = null;
            return note == null ? string.Empty : "; флаги разошлись: " + note;
        }

        /// <summary>Единственный подписчик раковины UserInput: строки нет — команда ничего не делает.
        /// Перед командой — сверка автомата с линзой без выравнивания (T111f3c1b): оба на ступени
        /// Play и шаги разные — замечание о флагах в окончание следующей строки flow; затем прежняя
        /// пересинхронизация по линзе (остаётся до части 2, T111f3c1).</summary>
        public void Handle(FlowCommand command)
        {
            var lens = readState();
            if (machine.State.Stage == Stage.Play && lens.Stage == Stage.Play && machine.State != lens)
            {
                NoteFlagMismatch(lens.Step); // шаг линзы без Play.: окончание «; флаги разошлись: <шаг линзы>»
            }

            machine.Jump(lens);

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

            journal?.Note("flow", details + FlagMismatchSuffix()); // замечание о флагах уходит в первую строку после Jump (T111f3c1a)
        }
    }
}

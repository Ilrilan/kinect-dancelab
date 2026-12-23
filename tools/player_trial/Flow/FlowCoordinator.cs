// T111f2b1+T111f3b0+T111f3c1a+T111f3c1b: проведение команды (specs/player/trial-architecture.md,
// Contract «Переходники: один вход команд»): вход → FlowMachine → действие по имени → строка
// журнала перехода. readState — временная линза состояния окна (правило «Временная
// линза», снимается в T111f5d). T111f3c1b, правило границы: автомат или линза вне ступени
// Play (вход на ступень, выход из неё, экраны до игры) — автомат следует за окном (Jump по
// линзе); оба на ступени Play — записи нет, при неравенстве NoteFlagMismatch: команда ищется
// по шагу автомата, который написали фича, водители и программные переходы. После действия
// сверяет состояние окна с целью строки — To (у строк-мостов сверка не делается: их путь
// решает прежний код) и при
// расхождении дописывает «; окно осталось: <имя>» — детектор ошибки таблицы. С T111f3c1a
// расхождение «шаг = линза(поля)» окно сообщает NoteFlagMismatch, и следующая строка
// flow (действие или NoteProgram) получает окончание «; флаги разошлись: <шаг>» — писатель
// строки flow остаётся один. Строка flow описана в specs/player/trial-debug-journal.md
// (Contract, «Строка flow»). Изменение trial-architecture-change.md (сценарии S1, S5, S8):
// переход — фазы (правило границы, подбор строки по условиям реестра FlowGuards, Jump,
// действие, сверка исхода, журнал); команда изнутри перехода ждёт его конца в очереди
// и разбирается в порядке подачи, после исключения оставшиеся команды очереди не
// исполняются; отказ по условию строки — строка «отказано: <имена>» без смены
// состояния и действия (S5).
// С задачи C1b изменения автомата (specs/player/trial-architecture-change.md) причина журнала
// действия ставится координатором до Jump: строка смены признака несёт причину действия,
// тела действий причин не пишут; отказ и отсутствие строки причин не ставят.

namespace PlayerTrial
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using DanceLab.Core.Flow;

    /// <summary>Раковина UserInput: проводит команду через автомат, действие и журнал.</summary>
    internal sealed class FlowCoordinator
    {
        private readonly FlowMachine machine;
        private readonly FlowActions actions;
        private readonly FlowGuards guards;
        private readonly SessionJournal? journal;
        private readonly Func<FlowState> readState;
        private readonly Queue<FlowCommand> pending = new Queue<FlowCommand>();
        private bool inTransition; // фазы перехода: команды изнутри ждут его конца (S8)
        private string? flagMismatch; // замечание о расхождении шага фичи и линзы (T111f3c1a) — до следующей строки flow

        public FlowCoordinator(
            FlowMachine machine,
            FlowActions actions,
            FlowGuards guards,
            SessionJournal? journal,
            Func<FlowState> readState)
        {
            this.machine = machine ?? throw new ArgumentNullException(nameof(machine));
            this.actions = actions ?? throw new ArgumentNullException(nameof(actions));
            this.guards = guards ?? throw new ArgumentNullException(nameof(guards));
            this.journal = journal;
            this.readState = readState ?? throw new ArgumentNullException(nameof(readState));
        }

        /// <summary>Программный переход, которого в таблице нет (specs/player/trial-debug-journal.md,
        /// строка flow; specs/player/trial-scene-players.md, «Возврат в начало», T131b2): пишет ту же
        /// строку flow «<откуда>.Name → <куда>.Name; Program; <причина>», таблицу не спрашивает, а
        /// переход пишет в автомат тем же Jump (T111f3c1b); окончания «окно осталось» нет — показ
        /// экрана окно проверяет само. Ждущее замечание о расхождении флагов (T111f3c1a) уходит
        /// в эту строку.</summary>
        public void NoteProgram(FlowState from, FlowState to, string reason)
        {
            machine.Jump(to); // программный переход пишется автомату тем же методом записи (T111f3c1b)
            journal?.Note("flow", from.Name + " → " + to.Name + "; Program; " + reason + FlagMismatchSuffix());
        }

        /// <summary>Замечание о расхождении «шаг фичи = линза(поля)» (T111f3c1a, спека
        /// trial-play-states.md, этап T111f3c1): окно сообщает шаг линзы после записи Jump;
        /// замечание живёт до следующей строки flow (в Handle или NoteProgram — что раньше),
        /// та получает окончание «; флаги разошлись: <шаг>». С T111f3c1b выравнивания нет:
        /// расхождение остаётся до действия — команда ищется по шагу автомата.</summary>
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

        /// <summary>Единственный подписчик раковины UserInput: фазы перехода и очередь (S8).
        /// Команда изнутри перехода (из действия) ждёт его конца и разбирается в порядке
        /// подачи; после исключения оставшиеся команды очереди не исполняются.</summary>
        public void Handle(FlowCommand command)
        {
            if (inTransition)
            {
                pending.Enqueue(command); // команда изнутри перехода ждёт его конца (S8)
                return;
            }

            inTransition = true;
            try
            {
                Transition(command);
                while (pending.Count > 0)
                {
                    Transition(pending.Dequeue()); // команды разбираются в порядке подачи
                }
            }
            finally
            {
                inTransition = false;
                pending.Clear(); // после исключения оставшиеся команды не исполняются
            }
        }

        /// <summary>Один переход (фазы): правило границы ступени Play (T111f3c1b), подбор строки
        /// через Find с условиями реестра, Jump, действие, сверка исхода, журнал; с C1b причина
        /// действия ставится в журнал до Jump. Строки нет —
        /// команда ничего не делает; все условия строки ложны — строка «отказано: <имена>»,
        /// состояние и действие не меняются (S5).</summary>
        private void Transition(FlowCommand command)
        {
            var lens = readState();
            if (machine.State.Stage == Stage.Play && lens.Stage == Stage.Play)
            {
                if (machine.State != lens)
                {
                    NoteFlagMismatch(lens.Step); // шаг линзы без Play.: окончание «; флаги разошлись: <шаг линзы>»
                }
            }
            else
            {
                machine.Jump(lens); // граница ступени Play и экраны до игры: автомат следует за окном
            }

            var from = machine.State;
            var denied = new List<string>();
            var edge = machine.Find(command, e =>
            {
                if (e.Guard == null || guards.Pass(new FlowStep(from, command, e.To, e.Action, e.Guard))) // условие видит прежний шаг, команду и цель варианта
                {
                    return true;
                }

                denied.Add(e.Guard);
                return false;
            });

            if (edge == null)
            {
                if (denied.Count == 0)
                {
                    return; // строки нет — команда ничего не делает (принцип 9)
                }

                journal?.Note("flow", Head(from, from, command) + "; отказано: " + string.Join(", ", denied) + FlagMismatchSuffix());
                return; // отказ по условию строки (S5): состояние и действие не меняются
            }

            var reason = actions.ReasonOf(edge.Action); // причина журнала — до смены шага (C1b): строка смены признака несёт причину действия
            if (reason != null)
            {
                journal?.Reason(reason);
            }

            machine.Jump(edge.To); // фаза смены состояния: единственная запись по строке
            var step = new FlowStep(from, command, edge.To, edge.Action, edge.Guard);

            actions.Execute(step); // исключения из действия не глотаются

            var details = Head(step.From, step.To, step.Command);
            var isBridge = step.Action.StartsWith("Legacy", StringComparison.Ordinal);
            if (!isBridge)
            {
                var windowState = readState();
                if (!windowState.Equals(step.To))
                {
                    details += "; окно осталось: " + windowState.Name;
                }
            }

            journal?.Note("flow", details + FlagMismatchSuffix()); // замечание о флагах уходит в первую строку после Jump (T111f3c1a)
        }

        /// <summary>Начало строки flow (specs/player/trial-debug-journal.md, «Строка flow»): откуда → куда; вид команды; для Press цель в скобках; источник.</summary>
        private static string Head(FlowState from, FlowState to, FlowCommand command)
        {
            var head = from.Name + " → " + to.Name + "; " + command.Kind;
            if (command.Kind == CommandKind.Press)
            {
                head += " [" + command.TargetId + "]";
            }

            return head + "; " + command.Source;
        }
    }
}

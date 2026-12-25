// T111f2b1+T111f3b0+T111f3c1a+T111f3c1b: проведение команды (specs/player/architecture.md,
// Contract «Переходники: один вход команд»): вход → FlowMachine → действие по имени → строка
// журнала перехода. readState — временное чтение состояния окна (правило «Временная
// линза», снимается в T111f5d): на ступени Play это шаг самого автомата (AttemptFlow.Step),
// вне её экран окна. T111f3c1b, правило границы: автомат или окно вне ступени Play (вход на
// ступень, выход из неё, экраны до игры) — автомат следует за окном (Jump по чтению окна);
// оба на ступени Play — записи нет, команда ищется по шагу автомата, который написали
// таблица, программные переходы и водители проверок. С задачи C2 изменения автомата
// (specs/player/architecture-change.md) сверка «шаг = линза(поля)» и окончание строки
// flow «; флаги разошлись» сняты: признаки хода читаются из шага автомата, сверке нет чему
// расходиться. После действия сверяется состояние окна с целью строки — To, сверка
// выполняется всегда (T111f4k2: пометки Bridge и строки-мосты сняты) и при расхождении
// дописывается «; окно осталось: <имя>» — детектор ошибки таблицы. Строка flow описана в
// specs/player/debug-journal.md (Contract, «Строка flow»). Изменение
// architecture-change.md (сценарии S1, S5, S8): переход — фазы (правило границы, подбор
// строки по условиям реестра FlowGuards, Jump, действие, сверка исхода, журнал); команда
// изнутри перехода ждёт его конца в очереди и разбирается в порядке подачи, после исключения
// оставшиеся команды очереди не исполняются; отказ по условию строки — строка
// «отказано: <имена>» без смены состояния и действия (S5).
// С задачи C1b изменения автомата (specs/player/architecture-change.md) причина журнала
// действия ставится координатором до Jump: строка смены признака несёт причину действия,
// тела действий причин не пишут; отказ и отсутствие строки причин не ставят.

namespace DanceLab.Player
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

        /// <summary>Программный переход, которого в таблице нет (specs/player/debug-journal.md,
        /// строка flow; specs/player/trial-scene-players.md, «Возврат в начало», T131b2): пишет ту же
        /// строку flow «<откуда>.Name → <куда>.Name; Program; <причина>», таблицу не спрашивает, а
        /// переход пишет в автомат тем же Jump (T111f3c1b); окончания «окно осталось» нет — показ
        /// экрана окно проверяет само.</summary>
        public void NoteProgram(FlowState from, FlowState to, string reason)
        {
            machine.Jump(to); // программный переход пишется автомату тем же методом записи (T111f3c1b)
            journal?.Note("flow", from.Name + " → " + to.Name + "; Program; " + reason);
        }

        private int programDepth; // глубина программного перехода: показы экранов внутри тела строк не пишут (T111f6b)

        /// <summary>Причина строки смены экрана вне действия строки, когда код её не назвал (T111f6b).</summary>
        internal const string WindowMovedReason = "экран сменился вне строки таблицы";

        /// <summary>Окно сменило экран или ступень (T111f6b, specs/player/debug-journal.md, строка flow):
        /// вне действия строки и вне программного перехода автомат следует за окном тем же Jump,
        /// и смена пишется строкой flow «<откуда> → <куда>; Program; <причина>» в момент смены.
        /// Тот же экран и ступень (сменился только шаг) строкой не пишется: это делает детектор
        /// «шаг догнан» при следующей команде. Внутри действия строки строку пишет действие.</summary>
        internal void WindowMoved()
        {
            if (inTransition || programDepth > 0)
            {
                return;
            }

            var lens = readState();
            var before = machine.State;
            if (before.Stage == lens.Stage && before.Screen == lens.Screen)
            {
                return;
            }

            machine.Jump(lens);
            journal?.Note("flow", before.Name + " → " + lens.Name + "; Program; " + WindowMovedReason);
        }

        /// <summary>Программный переход с телом (T111f6b): показы экранов внутри тела строк не пишут,
        /// после тела автомат следует за окном и пишется одна строка flow с названной причиной —
        /// как NoteProgram, только «куда» читается из окна после тела (возврат в начало, T131b2).</summary>
        internal void Program(string reason, Action body)
        {
            if (inTransition)
            {
                body(); // внутри действия строки строку пишет действие
                return;
            }

            var before = machine.State;
            programDepth++;
            try
            {
                body();
            }
            finally
            {
                programDepth--;
            }

            var lens = readState();
            machine.Jump(lens);
            journal?.Note("flow", before.Name + " → " + lens.Name + "; Program; " + reason);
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
        /// действия ставится в журнал до Jump. Догон шага на том же экране пишется в журнал
        /// (T111f4b, детектор пропущенного события); пустой шаг автомата — строка вела целью
        /// без шага (правило 3 механизма), шаг окна принимается молча. Строки нет —
        /// команда ничего не делает; все условия строки ложны — строка «отказано: <имена>»,
        /// состояние и действие не меняются (S5).</summary>
        private void Transition(FlowCommand command)
        {
            var lens = readState();
            if (machine.State.Stage != Stage.Play || lens.Stage != Stage.Play)
            {
                var before = machine.State; // прежнее состояние автомата для строки догона шага (T111f4b)
                machine.Jump(lens); // граница ступени Play и экраны до игры: автомат следует за окном
                if (before.Stage == Stage.PreGame && lens.Stage == Stage.PreGame
                    && before.Screen == lens.Screen && before.Step.Length > 0
                    && before.Step != lens.Step)
                {
                    // автомат отстал от окна по шагу на том же экране: детектор пропущенного
                    // события (T111f4b), тем же способом, что программный переход (NoteProgram);
                    // пустой шаг автомата (цель без шага, правило 3 механизма) догона не пишет:
                    // автомат принимает шаг окна молча
                    journal?.Note("flow", before.Name + " → " + lens.Name + "; Program; шаг догнан");
                }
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

                journal?.Note("flow", Head(from, from, command) + "; отказано: " + string.Join(", ", denied));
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
            var windowState = readState();
            // Правило 3 механизма (specs/player/pregame-states.md): сверка исхода
            // сравнивает экран всегда, а шаг только когда оба его назвали; цель без шага
            // или окно без шага (у экрана цели нет читателя шага) расхождением не считаются
            var mismatch = windowState.Stage != step.To.Stage
                || windowState.Screen != step.To.Screen
                || (step.To.Step.Length > 0 && windowState.Step.Length > 0
                    && windowState.Step != step.To.Step);
            if (mismatch)
            {
                details += "; окно осталось: " + windowState.Name;
            }

            journal?.Note("flow", details);
        }

        /// <summary>Начало строки flow (specs/player/debug-journal.md, «Строка flow»): откуда → куда; вид команды; для Press цель в скобках; источник.</summary>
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

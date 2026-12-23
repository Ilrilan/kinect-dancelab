// C1b (изменение автомата, specs/player/trial-architecture-change.md): безоконная проверка причины
// журнала действия. Причина объявляется при регистрации действия; координатор ставит её в журнал до
// смены шага, поэтому строка смены шага автомата и строка изменения признака в теле действия несут
// причину действия. Действие без причины и отказ по условию строки причин не ставят: следующая смена
// без причины получает умолчание наблюдателя. Журнал настоящий, во временном каталоге. Окно не создаётся.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Координатор, без окна: причина журнала действия ставится до смены шага (C1b).</summary>
    public class FlowCoordinatorReasonTests : IDisposable
    {
        private readonly string root;

        public FlowCoordinatorReasonTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-coordinator-reason-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        /// <summary>Строки state журнала: файл читает читатель окна (писатель держит файл открытым,
        /// FileShare.ReadWrite), как в AttemptCarrierOpenReasonTests.</summary>
        private static JournalLine[] States(SessionJournal journal)
        {
            return MainWindow.ReadJournalLines(journal.Path)
                .Select(JournalLine.Parse)
                .Where(line => line.Kind == "state")
                .ToArray();
        }

        /// <summary>Таблица: из Playing событие PlaybackEnded ведёт действием AttemptFinish в Final.</summary>
        private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> FinishTable()
        {
            var playing = FlowState.Play(PlaySteps.Playing);
            var final = FlowState.Play(PlaySteps.Final);
            return new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [playing] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.PlaybackEnded, null)] = new[] { new FlowEdge(null, final, "AttemptFinish") },
                },
            };
        }

        /// <summary>Таблица: из Playing кнопка «плей/пауза» ведёт действием Pause в PauseMenu по условию
        /// CarrierOpen, которое в тесте ложно.</summary>
        private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> DeniedTable()
        {
            var playing = FlowState.Play(PlaySteps.Playing);
            var pauseMenu = FlowState.Play(PlaySteps.PauseMenu);
            return new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [playing] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Press, Targets.PlayPause)] = new[] { new FlowEdge("CarrierOpen", pauseMenu, "Pause") },
                },
            };
        }

        /// <summary>Факт 1: действие с причиной. Наблюдатель шага автомата меняется в момент Jump,
        /// наблюдатель паузы — в теле действия; обе строки несут причину действия, тело действия
        /// причин не пишет.</summary>
        [Fact]
        public void Handle_ActionWithReason_StateLinesCarryIt()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(FinishTable(), FlowState.Play(PlaySteps.Playing));
            var paused = false;
            var actions = new FlowActions();
            actions.Register("AttemptFinish", _ => paused = true, "конец трека");
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => machine.State);
            journal.Watch("step", () => machine.State.Step, "auto");
            journal.Watch("paused", () => paused ? "да" : "нет", "поза остановки танца");
            journal.BeginTick(); // первое наблюдение запоминается без строки

            coordinator.Handle(new FlowCommand(CommandKind.PlaybackEnded, null, FlowSource.Program));

            journal.EndTick();
            var states = States(journal);
            Assert.Equal(2, states.Length);
            Assert.Equal(PlaySteps.Playing, states[0].From);
            Assert.Equal(PlaySteps.Final, states[0].To);
            Assert.Equal("конец трека", states[0].Reason);
            Assert.Equal("нет", states[1].From);
            Assert.Equal("да", states[1].To);
            Assert.Equal("конец трека", states[1].Reason);
            journal.Dispose();
        }

        /// <summary>Факт 2: действие без причины. Изменение признака в теле получает умолчание
        /// наблюдателя: причина действия не появилась.</summary>
        [Fact]
        public void Handle_ActionWithoutReason_DefaultReasonStays()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(FinishTable(), FlowState.Play(PlaySteps.Playing));
            var paused = false;
            var actions = new FlowActions();
            actions.Register("AttemptFinish", _ => paused = true);
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => machine.State);
            journal.Watch("paused", () => paused ? "да" : "нет", "поза остановки танца");
            journal.BeginTick(); // первое наблюдение запоминается без строки

            coordinator.Handle(new FlowCommand(CommandKind.PlaybackEnded, null, FlowSource.Program));

            journal.EndTick();
            Assert.Single(States(journal));
            Assert.Equal("поза остановки танца", States(journal)[0].Reason);
            journal.Dispose();
        }

        /// <summary>Факт 3: отказ по условию строки. Состояние и действие не меняются, причина
        /// действия не ставится: изменение признака после отказа получает умолчание наблюдателя.</summary>
        [Fact]
        public void Handle_DeniedActionWithReason_NoReasonSet()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(DeniedTable(), FlowState.Play(PlaySteps.Playing));
            var calls = 0;
            var paused = false;
            var actions = new FlowActions();
            actions.Register("Pause", _ =>
            {
                calls++;
                paused = true;
            }, "тестовая причина");
            var guards = new FlowGuards();
            guards.Register("CarrierOpen", _ => false);
            var coordinator = new FlowCoordinator(machine, actions, guards, journal, () => machine.State);
            journal.Watch("paused", () => paused ? "да" : "нет", "поза остановки танца");
            journal.BeginTick(); // первое наблюдение запоминается без строки

            coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Pointer));
            paused = true; // смена после отказа без причины

            journal.EndTick();
            Assert.Equal(0, calls);
            Assert.Equal(FlowState.Play(PlaySteps.Playing), machine.State);
            Assert.Single(States(journal));
            Assert.Equal("поза остановки танца", States(journal)[0].Reason);
            journal.Dispose();
        }
    }
}

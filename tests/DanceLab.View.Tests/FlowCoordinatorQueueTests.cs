// Изменение автомата состояний (specs/player/trial-architecture-change.md, сценарий S8):
// безоконная проверка очереди команд — команда, поданная из действия через Handle, ждёт
// конца перехода и исполняется после него в порядке подачи; в теле следующего действия
// виден результат, который первое действие выставило после подачи; три команды по цепочке —
// порядок подачи; команда без строки из очереди ничего не делает; исключение из действия
// разбираемой команды доходит наружу, остаток очереди не исполняется, следующая команда
// идёт обычным путём; команда из очереди с отказом по условию пишет только строку отказа.
// Журнал — SessionJournal.Start во временном каталоге. Окно не создаётся.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Координатор, без окна: очередь команд из действий (сценарий S8).</summary>
    public class FlowCoordinatorQueueTests : IDisposable
    {
        private static readonly FlowState S0 = FlowState.PreGame(PreGameScreen.Menu);
        private static readonly FlowState S1 = FlowState.PreGame(PreGameScreen.Styles);
        private static readonly FlowState S2 = FlowState.PreGame(PreGameScreen.Records);
        private static readonly FlowState S3 = FlowState.PreGame(PreGameScreen.Login);

        private readonly string root;

        public FlowCoordinatorQueueTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-coordinator-queue-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Строки flow журнала (файл открыт писателем: FileShare.ReadWrite, как в FlowCoordinatorTests).</summary>
        private static string[] FlowLines(SessionJournal journal)
        {
            using var stream = new FileStream(journal.Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream, new UTF8Encoding(false));
            var lines = new List<string>();
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                var parsed = JournalLine.Parse(line);
                if (parsed.Kind == "flow")
                {
                    lines.Add(parsed.Details);
                }
            }

            return lines.ToArray();
        }

        /// <summary>Цепочка строк Cancel: from → to с действием action; одна строка на состояние.</summary>
        private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> Chain(
            params (FlowState From, FlowState To, string Action)[] links)
        {
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>();
            foreach (var (from, to, action) in links)
            {
                table[from] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Cancel, null)] = new[] { new FlowEdge(to, action) },
                };
            }

            return table;
        }

        /// <summary>Части координатора: машина по таблице (старт S0), действия, реестр условий
        /// (по умолчанию пустой) и координатор с журналом во временном каталоге.</summary>
        private (SessionJournal Journal, FlowMachine Machine, FlowActions Actions, FlowCoordinator Coordinator) Parts(
            Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> table,
            FlowGuards? guards = null)
        {
            var machine = new FlowMachine(table, S0);
            var actions = new FlowActions();
            guards ??= new FlowGuards();
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var coordinator = new FlowCoordinator(machine, actions, guards, journal, () => machine.State);
            return (journal, machine, actions, coordinator);
        }

        /// <summary>Действие первой команды подаёт вторую через Handle: вторая исполняется после
        /// конца первого перехода (строки flow по порядку), и в её теле виден результат,
        /// выставленный первым действием после подачи.</summary>
        [Fact]
        public void Action_SubmitsCommand_SecondRunsAfterFirst_SeesPostSubmitValue()
        {
            var (journal, machine, actions, coordinator) = Parts(Chain((S0, S1, "First"), (S1, S2, "Second")));
            var setAfterSubmit = string.Empty;
            var secondSaw = string.Empty;
            actions.Register("First", _ =>
            {
                coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture)); // подача из действия (S8)
                setAfterSubmit = "готово"; // выставлено после подачи, до конца первого перехода
            });
            actions.Register("Second", _ => secondSaw = setAfterSubmit);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal("готово", secondSaw); // второе действие — после кода первого после подачи
            Assert.Equal(
                new[]
                {
                    "PreGame.Menu → PreGame.Styles; Cancel; Gesture",
                    "PreGame.Styles → PreGame.Records; Cancel; Gesture",
                },
                FlowLines(journal)); // строки flow по порядку: первая, затем вторая
            Assert.Equal(S2, machine.State);
            journal.Dispose();
        }

        /// <summary>Три команды по цепочке (каждое действие подаёт следующую): исполнение
        /// в порядке подачи, три строки flow в том же порядке.</summary>
        [Fact]
        public void Chain_OfThreeCommands_RunsInSubmissionOrder()
        {
            var (journal, machine, actions, coordinator) = Parts(Chain((S0, S1, "Step1"), (S1, S2, "Step2"), (S2, S3, "Step3")));
            var order = new List<string>();
            actions.Register("Step1", _ =>
            {
                order.Add("Step1");
                coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));
            });
            actions.Register("Step2", _ =>
            {
                order.Add("Step2");
                coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));
            });
            actions.Register("Step3", _ => order.Add("Step3"));

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(new[] { "Step1", "Step2", "Step3" }, order); // порядок подачи
            Assert.Equal(
                new[]
                {
                    "PreGame.Menu → PreGame.Styles; Cancel; Gesture",
                    "PreGame.Styles → PreGame.Records; Cancel; Gesture",
                    "PreGame.Records → PreGame.Login; Cancel; Gesture",
                },
                FlowLines(journal));
            Assert.Equal(S3, machine.State);
            journal.Dispose();
        }

        /// <summary>Команда без строки, поданная из очереди: ничего не делает — строки flow нет,
        /// состояние прежнее, исключений нет.</summary>
        [Fact]
        public void QueuedCommand_WithoutRow_DoesNothing()
        {
            var (journal, machine, actions, coordinator) = Parts(Chain((S0, S1, "First"))); // у S1 строк Cancel нет
            actions.Register("First", _ => coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture)));

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(S1, machine.State);
            Assert.Equal(
                new[] { "PreGame.Menu → PreGame.Styles; Cancel; Gesture" },
                FlowLines(journal)); // вторая строка не пишется
            journal.Dispose();
        }

        /// <summary>Исключение из действия второй команды доходит наружу, остаток очереди
        /// не исполняется; следующая команда после этого исполняется обычным путём.</summary>
        [Fact]
        public void SecondActionThrows_Propagates_QueueCleared_NextRunsNormally()
        {
            var (journal, machine, actions, coordinator) = Parts(Chain((S0, S1, "First"), (S1, S2, "Boom"), (S2, S0, "Recover")));
            actions.Register("First", _ =>
            {
                coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture)); // упадёт в действии
                coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture)); // должен остаться неисполненным
            });
            actions.Register("Boom", _ => throw new InvalidOperationException("действие упало"));
            actions.Register("Recover", _ => { });

            Assert.Throws<InvalidOperationException>(
                () => coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture)));

            Assert.Equal(
                new[] { "PreGame.Menu → PreGame.Styles; Cancel; Gesture" },
                FlowLines(journal)); // упавшая команда строки не пишет, третья из очереди не исполняется

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(S0, machine.State); // машина не застряла: обычный путь
            Assert.Equal(
                new[]
                {
                    "PreGame.Menu → PreGame.Styles; Cancel; Gesture",
                    "PreGame.Records → PreGame.Menu; Cancel; Gesture",
                },
                FlowLines(journal));
            journal.Dispose();
        }

        /// <summary>Команда, поданная из действия, получает отказ по условию: в журнале
        /// только её строка отказа (S5) — действий и других строк нет, состояние не меняется.</summary>
        [Fact]
        public void QueuedCommand_DeniedByGuards_OnlyDenyLine()
        {
            var table = Chain((S0, S1, "First"));
            table[S1] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
            {
                [new FlowKey(CommandKind.Back, null)] = new[] // два варианта с условиями «A» и «B»
                {
                    new FlowEdge(S1, "StayA", null, "A"),
                    new FlowEdge(S1, "StayB", null, "B"),
                },
            };
            var guards = new FlowGuards();
            guards.Register("A", _ => false);
            guards.Register("B", _ => false);
            var (journal, machine, actions, coordinator) = Parts(table, guards);
            var calls = 0;
            actions.Register("First", _ => coordinator.Handle(new FlowCommand(CommandKind.Back, null, FlowSource.Gesture)));
            actions.Register("StayA", _ => calls++);
            actions.Register("StayB", _ => calls++);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(S1, machine.State); // состояние только по первой строке
            Assert.Equal(0, calls); // действия отказанных вариантов не исполнялись
            Assert.Equal(
                new[]
                {
                    "PreGame.Menu → PreGame.Styles; Cancel; Gesture",
                    "PreGame.Styles → PreGame.Styles; Back; Gesture; отказано: A, B",
                },
                FlowLines(journal)); // из очереди написана только строка отказа
            journal.Dispose();
        }
    }
}

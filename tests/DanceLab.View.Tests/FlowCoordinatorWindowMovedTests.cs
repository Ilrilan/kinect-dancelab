// Строка перехода в момент смены экрана (T111f6b, specs/player/debug-journal.md, строка flow):
// WindowMoved вне действия строки и вне программного перехода пишет строку flow «Program» в
// момент смены, автомат следует за окном; тот же экран и ступень (сменился только шаг) строкой
// не пишется; внутри действия строки строку не пишет (пишет действие); Program пишет одну
// строку с названной причиной, показы экранов внутри тела молчат; журнала нет — исключений нет.
// Журнал — SessionJournal.Start во временном каталоге. Окно не создаётся.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Координатор, без окна: строка перехода в момент смены экрана (T111f6b).</summary>
    public class FlowCoordinatorWindowMovedTests : IDisposable
    {
        private readonly string root;

        public FlowCoordinatorWindowMovedTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-coordinator-window-moved-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Строки flow журнала (файл открыт писателем: FileShare.ReadWrite, как в FlowCoordinatorQueueTests).</summary>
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

        /// <summary>Части координатора: машина по таблице (старт start), действия, пустой реестр
        /// условий и координатор с «временной линзой» readState и журналом во временном каталоге
        /// (withJournal = false — журнала нет, координатор получает null).</summary>
        private (SessionJournal? Journal, FlowMachine Machine, FlowActions Actions, FlowCoordinator Coordinator) Parts(
            IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> table,
            FlowState start,
            Func<FlowState> readState,
            bool withJournal = true)
        {
            var machine = new FlowMachine(table, start);
            var actions = new FlowActions();
            var journal = withJournal ? SessionJournal.Start(root, string.Empty, () => 0)! : null;
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, readState);
            return (journal, machine, actions, coordinator);
        }

        /// <summary>Смена экрана вне действия строки: одна строка flow «Program» в момент смены,
        /// автомат следует за окном (Jump по линзе).</summary>
        [Fact]
        public void WindowMoved_OutsideTransition_WritesProgramLine_MachineFollows()
        {
            var lens = FlowState.PreGame(PreGameScreen.Menu);
            var (journal, machine, _, coordinator) = Parts(
                PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login), () => lens);

            coordinator.WindowMoved();

            Assert.Equal(
                "PreGame.Login → PreGame.Menu; Program; экран сменился вне строки таблицы",
                Assert.Single(FlowLines(journal!)));
            Assert.Equal(lens, machine.State);
            journal!.Dispose();
        }

        /// <summary>Тот же экран и ступень, сменился только шаг: строки нет, шаг автомата прежний
        /// (пустой) — догон шага делает детектор «шаг догнан» при следующей команде.</summary>
        [Fact]
        public void WindowMoved_SameScreen_OnlyStepChanged_WritesNothing()
        {
            var lens = FlowState.PreGame(PreGameScreen.Login, "счёт");
            var (journal, machine, _, coordinator) = Parts(
                PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login), () => lens);

            coordinator.WindowMoved();

            Assert.Empty(FlowLines(journal!));
            Assert.Equal(string.Empty, machine.State.Step);
            journal!.Dispose();
        }

        /// <summary>Смена экрана внутри действия строки (цель «First» из FlowCoordinatorQueueTests:
        /// Menu → Styles): WindowMoved строку не пишет, после Handle ровно одна строка flow —
        /// строка действия, без «Program».</summary>
        [Fact]
        public void WindowMoved_InsideAction_WritesOnlyRowLine()
        {
            var lens = FlowState.PreGame(PreGameScreen.Menu);
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            var styles = FlowState.PreGame(PreGameScreen.Styles);
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [menu] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Cancel, null)] = new[] { new FlowEdge(null, styles, "First") },
                },
            };
            var (journal, machine, actions, coordinator) = Parts(table, menu, () => lens);
            actions.Register("First", _ =>
            {
                lens = styles; // окно сменило экран внутри действия
                coordinator.WindowMoved();
            });

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(
                new[] { "PreGame.Menu → PreGame.Styles; Cancel; Gesture" },
                FlowLines(journal!));
            Assert.Equal(styles, machine.State);
            journal!.Dispose();
        }

        /// <summary>Program: показы экранов внутри тела (WindowMoved) молчат, после тела одна
        /// строка flow с названной причиной, автомат на «куда» из окна.</summary>
        [Fact]
        public void Program_WritesOneLineWithReason_ShowsInsideAreSilent()
        {
            var lens = FlowState.PreGame(PreGameScreen.Login);
            var (journal, machine, _, coordinator) = Parts(
                PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login), () => lens);

            coordinator.Program("возврат в начало: тест", () =>
            {
                lens = FlowState.PreGame(PreGameScreen.Styles);
                coordinator.WindowMoved(); // показ экрана внутри тела: строки не пишет
                lens = FlowState.PreGame(PreGameScreen.Menu);
                coordinator.WindowMoved();
            });

            Assert.Equal(
                "PreGame.Login → PreGame.Menu; Program; возврат в начало: тест",
                Assert.Single(FlowLines(journal!)));
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), machine.State);
            journal!.Dispose();
        }

        /// <summary>Журнала нет (null): вызов не бросает, автомат следует за окном.</summary>
        [Fact]
        public void WindowMoved_NullJournal_NoExceptions()
        {
            var lens = FlowState.PreGame(PreGameScreen.Menu);
            var (journal, machine, _, coordinator) = Parts(
                PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login), () => lens, withJournal: false);

            coordinator.WindowMoved();

            Assert.Null(journal);
            Assert.Equal(lens, machine.State);
        }
    }
}

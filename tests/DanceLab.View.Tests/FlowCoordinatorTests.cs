// T111f2b1: безоконная проверка проведения команды (specs/player/trial-architecture.md,
// Contract «Переходники: один вход команд»; строка flow — specs/player/trial-debug-journal.md):
// строки нет — действия и строки flow нет; настоящая строка — действие один раз и точный текст
// в журнале; временная линза состояния (правило границы T111f3c1b: вне ступени Play автомат
// следует за окном, здесь оба вне её; сверка с To после действия, у мостов сверка не делается);
// Press с целью; журнал null — исключений нет. Журнал —
// SessionJournal.Start во временном каталоге. Окно не создаётся.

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
    /// <summary>Координатор, без окна: FlowCoordinator (строки таблицы, линза, мосты, журнал).</summary>
    public class FlowCoordinatorTests : IDisposable
    {
        private readonly string root;

        public FlowCoordinatorTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-coordinator-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Чтение строк журнала при открытом писателе: FileShare.ReadWrite (как в SessionJournalTests).</summary>
        private static string[] ReadAll(string path)
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream, new UTF8Encoding(false));
            var lines = new List<string>();
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                lines.Add(line);
            }

            return lines.ToArray();
        }

        private static JournalLine[] ParseAll(string path)
        {
            return ReadAll(path).Select(JournalLine.Parse).ToArray();
        }

        /// <summary>Строки нет (Menu + Cancel): действия нет, строки flow нет.</summary>
        [Fact]
        public void Handle_MissingRow_NoAction_NoFlowLine()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Menu));
            var calls = 0;
            var actions = new FlowActions();
            actions.Register("ShowMenu", _ => calls++);
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => machine.State);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(0, calls);
            Assert.DoesNotContain(ParseAll(journal.Path), l => l.Kind == "flow");
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), machine.State);
            journal.Dispose();
        }

        /// <summary>Настоящая строка: действие исполнено один раз, в журнале строка flow с точным текстом.</summary>
        [Fact]
        public void Handle_TableRow_ActionOnce_ExactFlowLine()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Styles));
            var calls = 0;
            var actions = new FlowActions();
            actions.Register("ShowMenu", _ => calls++);
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => machine.State);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(1, calls);
            var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
            Assert.Equal("PreGame.Styles → PreGame.Menu; Cancel; Gesture", flow.Details);
            journal.Dispose();
        }

        /// <summary>Линза: автомат стартовал в Login, readState даёт Styles — Cancel после Handle даёт Menu.</summary>
        [Fact]
        public void Handle_LensWindowStyles_MachineMovesToMenu()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login));
            var windowState = FlowState.PreGame(PreGameScreen.Styles); // окно показывает Styles
            var actions = new FlowActions();
            actions.Register("ShowMenu", _ => { });
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => windowState);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), machine.State);
            journal.Dispose();
        }

        /// <summary>Расхождение: действие не меняет readState — строка кончается «; окно осталось: PreGame.Styles».</summary>
        [Fact]
        public void Handle_WindowStateStays_FlowLineEndsWithWindowRemained()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Styles));
            var windowState = FlowState.PreGame(PreGameScreen.Styles); // действие окно не трогает
            var actions = new FlowActions();
            actions.Register("ShowMenu", _ => { });
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => windowState);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
            Assert.EndsWith("; окно осталось: PreGame.Styles", flow.Details, StringComparison.Ordinal);
            Assert.Equal(
                "PreGame.Styles → PreGame.Menu; Cancel; Gesture; окно осталось: PreGame.Styles",
                flow.Details);
            journal.Dispose();
        }

        /// <summary>Мост: действие LegacyHeadYes меняет readState на Menu, в строке flow нет «окно осталось».</summary>
        [Fact]
        public void Handle_Bridge_NoWindowRemainedText()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login));
            var windowState = FlowState.PreGame(PreGameScreen.Login);
            var actions = new FlowActions();
            actions.Register("LegacyHeadYes", _ => windowState = FlowState.PreGame(PreGameScreen.Menu));
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => windowState);

            coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));

            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), windowState); // прежний код решил путь
            var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
            Assert.Equal("PreGame.Login → PreGame.Login; Confirm; Gesture", flow.Details);
            Assert.DoesNotContain("окно осталось", flow.Details, StringComparison.Ordinal);
            journal.Dispose();
        }

        /// <summary>Press с целью: в тексте строки «; Press [Start]; Gesture».</summary>
        [Fact]
        public void Handle_PressWithTarget_FlowLineContainsTarget()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [menu] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Press, "Start")] = new[] { new FlowEdge(null, menu, "PressStart") },
                },
            };
            var machine = new FlowMachine(table, menu);
            var actions = new FlowActions();
            actions.Register("PressStart", _ => { });
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => machine.State);

            coordinator.Handle(new FlowCommand(CommandKind.Press, "Start", FlowSource.Gesture));

            var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
            Assert.Equal("PreGame.Menu → PreGame.Menu; Press [Start]; Gesture", flow.Details);
            Assert.Contains("; Press [Start]; Gesture", flow.Details, StringComparison.Ordinal);
            journal.Dispose();
        }

        /// <summary>Журнала нет (null): исключений нет, действие исполнено, строка не пишется.</summary>
        [Fact]
        public void Handle_NullJournal_NoExceptions()
        {
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Styles));
            var calls = 0;
            var actions = new FlowActions();
            actions.Register("ShowMenu", _ => calls++);
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), null, () => machine.State);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(1, calls);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), machine.State);
        }

        /// <summary>Исключение из действия не глотается: доходит до вызывающего.</summary>
        [Fact]
        public void Handle_ActionThrows_ExceptionPropagates()
        {
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Styles));
            var actions = new FlowActions();
            actions.Register("ShowMenu", _ => throw new InvalidOperationException("действие упало"));
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), null, () => machine.State);

            Assert.Throws<InvalidOperationException>(
                () => coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture)));
        }
    }
}

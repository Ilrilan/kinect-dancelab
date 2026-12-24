// T111f5d2a4: мост — свойство Bridge строки таблицы, не приставка имени действия
// (specs/player/trial-architecture.md, пункт T111f5d2a4). Безоконная проверка координатора:
// строка с Bridge = true, чьё действие уводит окно на другой экран, окончания
// «окно осталось» не получает; строка без Bridge при расхождении получает его, даже если
// имя действия начинается с Legacy. Окно не создаётся; помощники чтения журнала свои.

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
    /// <summary>Координатор, без окна (T111f5d2a4): признак моста читается из строки таблицы.</summary>
    public class FlowCoordinatorBridgeTests : IDisposable
    {
        private readonly string root;

        public FlowCoordinatorBridgeTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-coordinator-bridge-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Чтение строк журнала при открытом писателе: FileShare.ReadWrite.</summary>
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

        /// <summary>Таблица с одной Press-клеткой на экране Menu.</summary>
        private static FlowMachine MachineWithCell(FlowEdge edge)
        {
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [menu] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Press, "Test.Cell")] = new[] { edge },
                },
            };
            return new FlowMachine(table, menu);
        }

        /// <summary>(1) Строка с Bridge = true: действие уводит окно на другой экран —
        /// окончания «окно осталось» в строке нет.</summary>
        [Fact]
        public void Handle_BridgeRow_WindowMovedElsewhere_NoWindowRemained()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            var styles = FlowState.PreGame(PreGameScreen.Styles);
            var machine = MachineWithCell(new FlowEdge(null, menu, "Test.BridgeAction") { Bridge = true });
            var windowState = menu;
            var actions = new FlowActions();
            actions.Register("Test.BridgeAction", _ => windowState = styles);
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => windowState);

            coordinator.Handle(new FlowCommand(CommandKind.Press, "Test.Cell", FlowSource.Pointer));

            Assert.Equal(styles, windowState);
            var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
            Assert.Equal("PreGame.Menu → PreGame.Menu; Press [Test.Cell]; Pointer", flow.Details);
            Assert.DoesNotContain("окно осталось", flow.Details, StringComparison.Ordinal);
            journal.Dispose();
        }

        /// <summary>(2) Строка с именем действия на Legacy, но без Bridge: приставка больше
        /// не признак моста — при расхождении строки появляется «окно осталось».</summary>
        [Fact]
        public void Handle_LegacyNameWithoutBridge_WindowRemainedPresent()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            var styles = FlowState.PreGame(PreGameScreen.Styles);
            var machine = MachineWithCell(new FlowEdge(null, menu, "LegacyHeadYes"));
            var windowState = menu;
            var actions = new FlowActions();
            actions.Register("LegacyHeadYes", _ => windowState = styles);
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => windowState);

            coordinator.Handle(new FlowCommand(CommandKind.Press, "Test.Cell", FlowSource.Pointer));

            Assert.Equal(styles, windowState);
            var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
            Assert.EndsWith("; окно осталось: PreGame.Styles", flow.Details, StringComparison.Ordinal);
            journal.Dispose();
        }
    }
}

// Изменение автомата состояний (specs/player/trial-architecture-change.md, сценарий S5):
// безоконная проверка отказа по условию строки — на одном ключе два варианта с условиями
// «A» и «B»: оба ложны — состояние автомата не меняется, действия не исполняются, в журнале
// одна строка «<откуда> → <откуда>; <вид> [<цель>]; <источник>; отказано: A, B» (Press с
// целью и без; для вида без цели скобок нет); первый ложен, второй истинен — исполняется
// второй вариант, строка flow обычная, окончаний «отказано» нет; условие не
// зарегистрировано — исключение. Журнал — SessionJournal.Start во временном каталоге.
// Окно не создаётся.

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
    /// <summary>Координатор, без окна: отказ по условию строки (сценарий S5).</summary>
    public class FlowCoordinatorDenyTests : IDisposable
    {
        private readonly string root;

        public FlowCoordinatorDenyTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-coordinator-deny-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Таблица: на ключе key два варианта — «A» ведёт в Styles (действие GoA),
        /// «B» ведёт в Records (GoB).</summary>
        private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> Variants(FlowKey key)
        {
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            var styles = FlowState.PreGame(PreGameScreen.Styles);
            var records = FlowState.PreGame(PreGameScreen.Records);
            return new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [menu] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [key] = new[]
                    {
                        new FlowEdge(styles, "GoA", null, "A"),
                        new FlowEdge(records, "GoB", null, "B"),
                    },
                },
            };
        }

        /// <summary>Оба условия ложны: состояние автомата не меняется, действия не исполняются,
        /// в журнале одна строка «отказано: A, B» (Cancel — вида без цели скобок нет).</summary>
        [Fact]
        public void Handle_AllVariantsDenied_NoStateChange_OneDenyLine()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(Variants(new FlowKey(CommandKind.Cancel, null)), FlowState.PreGame(PreGameScreen.Menu));
            var calls = 0;
            var actions = new FlowActions();
            actions.Register("GoA", _ => calls++);
            actions.Register("GoB", _ => calls++);
            var guards = new FlowGuards();
            guards.Register("A", _ => false);
            guards.Register("B", _ => false);
            var coordinator = new FlowCoordinator(machine, actions, guards, journal, () => machine.State);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), machine.State); // состояние не меняется
            Assert.Equal(0, calls); // действия не исполняются
            Assert.Equal(
                "PreGame.Menu → PreGame.Menu; Cancel; Gesture; отказано: A, B",
                Assert.Single(FlowLines(journal)));
            journal.Dispose();
        }

        /// <summary>Оба условия ложны, вид Press с целью: в строке отказа «Press [Start]».</summary>
        [Fact]
        public void Handle_AllVariantsDenied_PressWithTarget_BracketsInLine()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(Variants(new FlowKey(CommandKind.Press, "Start")), FlowState.PreGame(PreGameScreen.Menu));
            var actions = new FlowActions();
            actions.Register("GoA", _ => { });
            actions.Register("GoB", _ => { });
            var guards = new FlowGuards();
            guards.Register("A", _ => false);
            guards.Register("B", _ => false);
            var coordinator = new FlowCoordinator(machine, actions, guards, journal, () => machine.State);

            coordinator.Handle(new FlowCommand(CommandKind.Press, "Start", FlowSource.Gesture));

            Assert.Equal(
                "PreGame.Menu → PreGame.Menu; Press [Start]; Gesture; отказано: A, B",
                Assert.Single(FlowLines(journal)));
            journal.Dispose();
        }

        /// <summary>Оба условия ложны, вид Press без цели: скобки у Press по виду команды,
        /// цель внутри пустая — «Press []» (текст строки не менялся).</summary>
        [Fact]
        public void Handle_AllVariantsDenied_PressWithoutTarget_EmptyBrackets()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(Variants(new FlowKey(CommandKind.Press, null)), FlowState.PreGame(PreGameScreen.Menu));
            var actions = new FlowActions();
            actions.Register("GoA", _ => { });
            actions.Register("GoB", _ => { });
            var guards = new FlowGuards();
            guards.Register("A", _ => false);
            guards.Register("B", _ => false);
            var coordinator = new FlowCoordinator(machine, actions, guards, journal, () => machine.State);

            coordinator.Handle(new FlowCommand(CommandKind.Press, null, FlowSource.Gesture));

            Assert.Equal(
                "PreGame.Menu → PreGame.Menu; Press []; Gesture; отказано: A, B",
                Assert.Single(FlowLines(journal)));
            journal.Dispose();
        }

        /// <summary>Первое условие ложно, второе истинно: исполняется второй вариант (GoB,
        /// машина в Records), строка flow обычная, окончаний «отказано» нет.</summary>
        [Fact]
        public void Handle_FirstVariantDenied_SecondPasses_SecondExecuted()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(Variants(new FlowKey(CommandKind.Cancel, null)), FlowState.PreGame(PreGameScreen.Menu));
            var callsA = 0;
            var callsB = 0;
            var actions = new FlowActions();
            actions.Register("GoA", _ => callsA++);
            actions.Register("GoB", _ => callsB++);
            var guards = new FlowGuards();
            guards.Register("A", _ => false);
            guards.Register("B", _ => true);
            var coordinator = new FlowCoordinator(machine, actions, guards, journal, () => machine.State);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(FlowState.PreGame(PreGameScreen.Records), machine.State);
            Assert.Equal(0, callsA);
            Assert.Equal(1, callsB);
            var lines = FlowLines(journal);
            Assert.Single(lines);
            Assert.Equal("PreGame.Menu → PreGame.Records; Cancel; Gesture", lines[0]); // строка обычная
            Assert.DoesNotContain("отказано", lines[0], StringComparison.Ordinal);
            journal.Dispose();
        }

        /// <summary>Условие не зарегистрировано: исключение доходит до вызывающего,
        /// состояние автомата не меняется, строки flow нет.</summary>
        [Fact]
        public void Handle_GuardNotRegistered_Throws_StateKept()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(Variants(new FlowKey(CommandKind.Cancel, null)), FlowState.PreGame(PreGameScreen.Menu));
            var calls = 0;
            var actions = new FlowActions();
            actions.Register("GoA", _ => calls++);
            actions.Register("GoB", _ => calls++);
            var guards = new FlowGuards();
            guards.Register("A", _ => false); // «B» не зарегистрировано
            var coordinator = new FlowCoordinator(machine, actions, guards, journal, () => machine.State);

            Assert.Throws<InvalidOperationException>(
                () => coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture)));

            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), machine.State);
            Assert.Equal(0, calls);
            Assert.Empty(FlowLines(journal));
            journal.Dispose();
        }
    }
}

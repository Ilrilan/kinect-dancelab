// T111f3c1a: безоконная проверка замечания о расхождении флагов (specs/player/trial-play-states.md,
// «Этап T111f3c1»): FlowCoordinator.NoteFlagMismatch живёт до следующей строки flow — строка
// действия (Handle) и строка NoteProgram получают окончание «; флаги разошлись: <шаг>» ровно
// один раз, дальнейшие строки — без него. Вынесено из FlowCoordinatorTests (правило размера
// файла). Журнал — SessionJournal.Start во временном каталоге, как там; окно не создаётся.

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
    /// <summary>Координатор: окончание «; флаги разошлись» на следующей строке flow.</summary>
    public class FlowCoordinatorMismatchTests : IDisposable
    {
        private readonly string root;

        public FlowCoordinatorMismatchTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-coordinator-mismatch-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Замечание о расхождении флагов: следующая строка flow действия получает
        /// окончание «; флаги разошлись: <шаг>» ровно один раз, дальнейшие — без него.</summary>
        [Fact]
        public void NoteFlagMismatch_NextHandleFlowLine_EndsWithSuffixOnce()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var login = FlowState.PreGame(PreGameScreen.Login);
            var styles = FlowState.PreGame(PreGameScreen.Styles);
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [login] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Cancel, null)] = new[] { new FlowEdge(null, styles, "ShowStyles") },
                },
                [styles] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Cancel, null)] = new[] { new FlowEdge(null, login, "ShowMenu") },
                },
            };
            var machine = new FlowMachine(table, login);
            var actions = new FlowActions();
            actions.Register("ShowStyles", _ => { });
            actions.Register("ShowMenu", _ => { });
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => machine.State);

            coordinator.NoteFlagMismatch("Paused");
            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));
            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture)); // замечание снято

            var lines = FlowLines(journal);
            Assert.Equal(2, lines.Length);
            Assert.Equal("PreGame.Login → PreGame.Styles; Cancel; Gesture; флаги разошлись: Paused", lines[0]);
            Assert.Equal("PreGame.Styles → PreGame.Login; Cancel; Gesture", lines[1]); // без окончания
            journal.Dispose();
        }

        /// <summary>Замечание о расхождении флагов: строка NoteProgram получает окончание
        /// «; флаги разошлись: <шаг>» ровно один раз.</summary>
        [Fact]
        public void NoteFlagMismatch_NextNoteProgramLine_EndsWithSuffixOnce()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login));
            var coordinator = new FlowCoordinator(machine, new FlowActions(), new FlowGuards(), journal, () => machine.State);

            coordinator.NoteFlagMismatch("Playing");
            coordinator.NoteProgram(FlowState.PreGame(PreGameScreen.Login), FlowState.PreGame(PreGameScreen.Menu), "тест");
            coordinator.NoteProgram(FlowState.PreGame(PreGameScreen.Menu), FlowState.PreGame(PreGameScreen.Login), "тест"); // замечание снято

            var lines = FlowLines(journal);
            Assert.Equal(2, lines.Length);
            Assert.Equal("PreGame.Login → PreGame.Menu; Program; тест; флаги разошлись: Playing", lines[0]);
            Assert.Equal("PreGame.Menu → PreGame.Login; Program; тест", lines[1]); // без окончания
            journal.Dispose();
        }

        /// <summary>Сверка перед командой без выравнивания (T111f3c1b): автомат и линза оба на
        /// ступени Play и шаги разные — записи нет, команда ищется по шагу автомата, строка flow
        /// получает окончание «; флаги разошлись: <шаг линзы>».</summary>
        [Fact]
        public void Handle_PlayStageMachineDiffersFromLens_CommandByMachineStep()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var playing = FlowState.Play(PlaySteps.Playing);
            var paused = FlowState.Play(PlaySteps.Paused);
            var window = paused; // линза окна: шаг, которого автомат не знает
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [playing] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Cancel, null)] = new[] { new FlowEdge(null, paused, "EnterPause") },
                },
            };
            var machine = new FlowMachine(table, playing);
            var actions = new FlowActions();
            actions.Register("EnterPause", step => window = step.To); // окно пришло: сверка исхода сходится
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => window);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            var line = Assert.Single(FlowLines(journal));
            Assert.Equal("Play.Playing → Play.Paused; Cancel; Gesture; флаги разошлись: Paused", line);
            Assert.Equal(FlowState.Play(PlaySteps.Paused), machine.State); // исход строки таблицы, не выравнивание
            journal.Dispose();
        }

        /// <summary>Вне ступени Play расхождения нет (T111f3c1b): автомат и линза оба на PreGame
        /// с разными состояниями — строка flow без окончания.</summary>
        [Fact]
        public void Handle_OutsidePlayStage_NoMismatchSuffix()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var login = FlowState.PreGame(PreGameScreen.Login);
            var styles = FlowState.PreGame(PreGameScreen.Styles);
            var window = styles; // состояния разные, но оба вне ступени Play
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [styles] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Cancel, null)] = new[] { new FlowEdge(null, login, "ShowMenu") },
                },
            };
            var machine = new FlowMachine(table, login);
            var actions = new FlowActions();
            actions.Register("ShowMenu", step => window = step.To);
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => window);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            var line = Assert.Single(FlowLines(journal));
            Assert.Equal("PreGame.Styles → PreGame.Login; Cancel; Gesture", line);
            journal.Dispose();
        }
    }
}

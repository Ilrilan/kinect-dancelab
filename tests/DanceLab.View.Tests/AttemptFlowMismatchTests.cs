// T111f3c1a+T111f3c1b: безоконная проверка расхождения линзы и шага фичи (specs/player/
// trial-play-states.md, «Этап T111f3c1»): Jump сообщает шаг линзы, следующая строка flow
// получает окончание «; флаги разошлись: <шаг>» ровно один раз, дальше — без него.
// Вынесено из AttemptFlowTests (правило размера файла). Журнал — SessionJournal.Start во
// временном каталоге, как в FlowCoordinatorTests; окно не создаётся.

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
    /// <summary>AttemptFlow: окончание «; флаги разошлись» на следующей строке flow.</summary>
    public class AttemptFlowMismatchTests : IDisposable
    {
        private readonly string root;

        public AttemptFlowMismatchTests()
        {
            root = Path.Combine(Path.GetTempPath(), "attempt-flow-mismatch-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Линза разошлась с записанным шагом: Jump сообщает шаг линзы, следующая строка flow
        /// получает окончание «; флаги разошлись: Paused» ровно один раз, дальше — без окончания.
        /// Выравнивания нет (T111f3c1b): команда входит по шагу автомата, действие фичи пишет поля
        /// и шаг (как в живом окне) — вторая команда входит с автоматом, равным линзе,
        /// нового замечания не ставит.</summary>
        [Fact]
        public void Jump_LensDiffers_NextFlowLineEndsWithMismatchOnce()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var playing = FlowState.Play(PlaySteps.Playing);
            var paused = FlowState.Play(PlaySteps.Paused);
            var pauseMenu = FlowState.Play(PlaySteps.PauseMenu);
            var resume = new FlowKey(CommandKind.Resume, null);
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [playing] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>> { [resume] = new[] { new FlowEdge(null, pauseMenu, "PauseResume") } },
                [pauseMenu] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>> { [resume] = new[] { new FlowEdge(null, pauseMenu, "StayMenu") } }, // «тот же шаг»: вторая команда находит строку
            };
            var machine = new FlowMachine(table, paused);
            var lens = paused; // линза стоит на Paused: поля окна не совпали с шагом фичи
            var actions = new FlowActions();
            actions.Register("PauseResume", _ =>
            {
                lens = pauseMenu; // действие записывает поля: линза = исход строки
                machine.Jump(pauseMenu); // и шаг — как в живом окне (T111f3c1a)
            });
            actions.Register("StayMenu", _ => { });
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => lens);
            var input = new UserInput(coordinator.Handle, run => run(), new InputOptions());
            var flow = new AttemptFlow(input, machine, () => lens, coordinator);

            flow.Jump(PlaySteps.Playing); // записан Playing, линза Paused — расхождение
            coordinator.Handle(new FlowCommand(CommandKind.Resume, null, FlowSource.Voice));
            coordinator.Handle(new FlowCommand(CommandKind.Resume, null, FlowSource.Voice)); // замечание снято

            var lines = FlowLines(journal);
            Assert.Equal(2, lines.Length);
            Assert.EndsWith("; флаги разошлись: Paused", lines[0], StringComparison.Ordinal);
            Assert.DoesNotContain("флаги разошлись", lines[1], StringComparison.Ordinal);
            journal.Dispose();
        }
    }
}

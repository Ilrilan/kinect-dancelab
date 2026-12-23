// T111f3b4+T111f3c1a: безоконная проверка реализации окна AttemptFlow (specs/player/trial-play-states.md,
// «Контракт (проект)» → «Поверхность хода фичи попытки»): Emit подаёт команду в UserInput
// с тем же видом и той же целью и источником Program (виды-события попытки принимает только
// Program); маршалер зовётся ровно один раз на команду (К9, контракт «Переходники»).
// С T111f3c1a: Step читает шаг ступени Play у автомата (имя без Play., суффикс .Stop как есть,
// вне ступени — пустая строка); Jump пишет шаг автомату и сверяет с линзой — при совпадении
// координатор не зван; факт расхождения («; флаги разошлись» один раз, T111f3c1b) —
// в AttemptFlowMismatchTests.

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
    /// <summary>AttemptFlow: подача события попытки в общий вход, шаг автомата и сверка с линзой.</summary>
    public class AttemptFlowTests : IDisposable
    {
        private readonly string root;

        public AttemptFlowTests()
        {
            root = Path.Combine(Path.GetTempPath(), "attempt-flow-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Строка таблицы Resume: from → PauseMenu, действие кладёт линзу в to (окно сменило поля).</summary>
        private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> Row(FlowState from, FlowState to)
        {
            return new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [from] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Resume, null)] = new[] { new FlowEdge(null, to, "PauseResume") },
                },
            };
        }

        /// <summary>Каждый вид события доходит в раковину с тем же видом и целью,
        /// источник Program; маршалер — один вызов на Emit.</summary>
        [Fact]
        public void Emit_SubmitsSameKindAndTarget_FromProgram_OneMarshalPerCommand()
        {
            var submitted = new List<FlowCommand>();
            var marshalCalls = 0;
            var input = new UserInput(submitted.Add, run => { marshalCalls++; run(); }, new InputOptions());
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.Play(PlaySteps.Playing));
            var actions = new FlowActions();
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), null, () => machine.State);
            var flow = new AttemptFlow(input, machine, () => machine.State, coordinator);

            flow.Emit(CommandKind.CountdownTick, null);
            flow.Emit(CommandKind.StartPoseHeld, null);
            flow.Emit(CommandKind.PlaybackEnded, null);
            flow.Emit(CommandKind.StopPoseFired, "1");

            Assert.Equal(4, marshalCalls);
            Assert.Equal(new[]
            {
                new FlowCommand(CommandKind.CountdownTick, null, FlowSource.Program),
                new FlowCommand(CommandKind.StartPoseHeld, null, FlowSource.Program),
                new FlowCommand(CommandKind.PlaybackEnded, null, FlowSource.Program),
                new FlowCommand(CommandKind.StopPoseFired, "1", FlowSource.Program),
            }, submitted);
        }

        /// <summary>Step: на ступени Play — имя шага без Play., суффикс .Stop как есть; вне ступени — пустая строка.</summary>
        [Fact]
        public void Step_OnPlayStage_NameWithoutPrefix_OutsideStage_Empty()
        {
            var input = new UserInput(_ => { }, run => run(), new InputOptions());
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.Play(PlaySteps.Playing));
            var coordinator = new FlowCoordinator(machine, new FlowActions(), new FlowGuards(), null, () => machine.State);
            var flow = new AttemptFlow(input, machine, () => machine.State, coordinator);

            Assert.Equal("Playing", flow.Step);
            machine.Jump(FlowState.Play(PlaySteps.WithStop(PlaySteps.PauseMenu)));
            Assert.Equal("PauseMenu.Stop", flow.Step); // суффикс .Stop сохраняется
            machine.Jump(FlowState.PreGame(PreGameScreen.Menu));
            Assert.Equal(string.Empty, flow.Step); // вне ступени Play
        }

        /// <summary>Jump пишет шаг автомату тем же FlowMachine.Jump; Step читает записанный шаг.</summary>
        [Fact]
        public void Jump_WritesStepToMachine()
        {
            var input = new UserInput(_ => { }, run => run(), new InputOptions());
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login));
            var coordinator = new FlowCoordinator(machine, new FlowActions(), new FlowGuards(), null, () => machine.State);
            var flow = new AttemptFlow(input, machine, () => machine.State, coordinator);

            machine.Jump(FlowState.Play(PlaySteps.Playing)); // вход на ступень — дело окна
            flow.Jump(PlaySteps.PauseMenu);

            Assert.Equal(FlowState.Play(PlaySteps.PauseMenu), machine.State);
            Assert.Equal("PauseMenu", flow.Step);
        }

        /// <summary>Линза совпала с записанным шагом: координатор не зван — в строке flow нет «флаги разошлись».</summary>
        [Fact]
        public void Jump_LensMatches_NoFlagMismatchSuffix()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var playing = FlowState.Play(PlaySteps.Playing);
            var pauseMenu = FlowState.Play(PlaySteps.PauseMenu);
            var machine = new FlowMachine(Row(playing, pauseMenu), playing);
            var lens = playing;
            var actions = new FlowActions();
            actions.Register("PauseResume", _ => lens = pauseMenu); // действие записывает поля: линза = исход строки
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => lens);
            var input = new UserInput(coordinator.Handle, run => run(), new InputOptions());
            var flow = new AttemptFlow(input, machine, () => lens, coordinator);

            flow.Jump(PlaySteps.Playing); // линза Play.Playing — совпала
            coordinator.Handle(new FlowCommand(CommandKind.Resume, null, FlowSource.Voice));

            var line = Assert.Single(FlowLines(journal));
            Assert.Equal("Play.Playing → Play.PauseMenu; Resume; Voice", line);
            journal.Dispose();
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
    }
}

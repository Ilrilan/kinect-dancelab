// T111f3b4+T111f3c1a: безоконная проверка реализации окна AttemptFlow (specs/player/trial-play-states.md,
// «Контракт (проект)» → «Поверхность хода фичи попытки»): Emit подаёт команду в UserInput
// с тем же видом и той же целью и источником Program (виды-события попытки принимает только
// Program); маршалер зовётся ровно один раз на команду (К9, контракт «Переходники»).
// Step читает шаг ступени Play у автомата (имя без Play., суффикс .Stop как есть, вне
// ступени — пустая строка). С задачи C2 изменения автомата (specs/player/trial-architecture-change.md)
// сверка шага с линзой и окончание «; флаги разошлись» сняты, член Jump снят: записывающих
// фактов здесь нет, правило границы — FlowCoordinatorBoundaryTests.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>AttemptFlow: подача события попытки в общий вход и чтение шага автомата.</summary>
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
            var flow = new AttemptFlow(input, machine, coordinator);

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
            var flow = new AttemptFlow(input, machine, coordinator);

            Assert.Equal("Playing", flow.Step);
            machine.Jump(FlowState.Play(PlaySteps.WithStop(PlaySteps.PauseMenu)));
            Assert.Equal("PauseMenu.Stop", flow.Step); // суффикс .Stop сохраняется
            machine.Jump(FlowState.PreGame(PreGameScreen.Menu));
            Assert.Equal(string.Empty, flow.Step); // вне ступени Play
        }
    }
}

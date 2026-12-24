// T111f4b: безоконная проверка поверхности событий до игры (specs/player/trial-pregame-states.md,
// «Окно»): Emit подаёт команду в UserInput с тем же видом и той же целью и источником Program
// (виды-события до игры принимает только Program); маршалер зовётся ровно один раз на команду
// (К9, контракт «Переходники»).

using System.Collections.Generic;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>PreGameFlow: подача события до игры в общий вход.</summary>
    public class PreGameFlowTests
    {
        /// <summary>Каждый вид события доходит в раковину с тем же видом и целью,
        /// источник Program; маршалер — один вызов на Emit.</summary>
        [Fact]
        public void Emit_SubmitsSameKindAndTarget_FromProgram_OneMarshalPerCommand()
        {
            var submitted = new List<FlowCommand>();
            var marshalCalls = 0;
            var input = new UserInput(submitted.Add, run => { marshalCalls++; run(); }, new InputOptions());
            var flow = new PreGameFlow(input);

            flow.Emit(CommandKind.Elapsed, null);
            flow.Emit(CommandKind.SceneSolved, "done");
            flow.Emit(CommandKind.LoginOutcome, "known");

            Assert.Equal(3, marshalCalls);
            Assert.Equal(new[]
            {
                new FlowCommand(CommandKind.Elapsed, null, FlowSource.Program),
                new FlowCommand(CommandKind.SceneSolved, "done", FlowSource.Program),
                new FlowCommand(CommandKind.LoginOutcome, "known", FlowSource.Program),
            }, submitted);
        }
    }
}

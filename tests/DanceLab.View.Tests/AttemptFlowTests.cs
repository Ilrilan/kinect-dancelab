// T111f3b4: безоконная проверка реализации окна AttemptFlow (specs/player/trial-play-states.md,
// «Контракт (проект)» → «Поверхность хода фичи попытки»): Emit подаёт команду в UserInput
// с тем же видом и той же целью и источником Program (виды-события попытки принимает только
// Program); маршалер зовётся ровно один раз на команду (К9, контракт «Переходники»).

using System.Collections.Generic;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>AttemptFlow: подача события попытки в общий вход.</summary>
    public class AttemptFlowTests
    {
        /// <summary>Каждый вид события доходит в раковину с тем же видом и целью,
        /// источник Program; маршалер — один вызов на Emit.</summary>
        [Fact]
        public void Emit_SubmitsSameKindAndTarget_FromProgram_OneMarshalPerCommand()
        {
            var submitted = new List<FlowCommand>();
            var marshalCalls = 0;
            var input = new UserInput(submitted.Add, run => { marshalCalls++; run(); }, new InputOptions());
            var flow = new AttemptFlow(input);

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
    }
}

// T111f3a: тесты ядра — допустимые исходы строки таблицы FlowEdge.AlsoTo
// (specs/player/trial-play-states.md, «Контракт» → «Новое публичное API»):
// по умолчанию null, третий позиционный член читается, To и Action — как раньше.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f3a): FlowEdge — список допустимых исходов, кроме первого.</summary>
    public class FlowEdgeTests
    {
        /// <summary>(1) AlsoTo по умолчанию null; To и Action читаются как раньше.</summary>
        [Fact]
        public void AlsoTo_DefaultIsNull_ToAndActionAsBefore()
        {
            var to = FlowState.Play(PlaySteps.Playing);
            var edge = new FlowEdge(to, "PauseResume");

            Assert.Equal(to, edge.To);
            Assert.Equal("PauseResume", edge.Action);
            Assert.Null(edge.AlsoTo);
        }

        /// <summary>(2) Три позиционных аргумента: AlsoTo хранит список исходов, кроме первого.</summary>
        [Fact]
        public void AlsoTo_ThirdPositionalArgument_ReadsBack()
        {
            var to = FlowState.Play(PlaySteps.Playing);
            var alsoPrepare = FlowState.Play(PlaySteps.Prepare);
            var alsoPausedStop = FlowState.Play(PlaySteps.Paused + PlaySteps.StopSuffix);
            var edge = new FlowEdge(to, "PauseResume", new List<FlowState> { alsoPrepare, alsoPausedStop });

            Assert.Equal(to, edge.To);
            Assert.Equal("PauseResume", edge.Action);
            Assert.NotNull(edge.AlsoTo);
            Assert.Equal(2, edge.AlsoTo.Count);
            Assert.Equal(alsoPrepare, edge.AlsoTo[0]);
            Assert.Equal(alsoPausedStop, edge.AlsoTo[1]);
        }

        /// <summary>(3) Записи с двумя и тремя аргументами (без AlsoTo) равны — прежние
        /// конструкторы таблицы не меняют равенство строк.</summary>
        [Fact]
        public void AlsoTo_TwoArgAndNullExplicit_AreEqual()
        {
            var to = FlowState.Play(PlaySteps.Final);
            Assert.Equal(new FlowEdge(to, "AttemptFinish"), new FlowEdge(to, "AttemptFinish", null));
        }
    }
}

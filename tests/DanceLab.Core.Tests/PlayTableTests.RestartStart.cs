using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
public partial class PlayTableTests
    {

        /// <summary>(е, B2) Клетка «Сначала» (Restart) в каждом из 13 шагов семейства —
        /// ровно 3 варианта по порядку: [GateWanted] RestartHeld -> WaitStartPose,
        /// [CountdownRunning] RestartCountdown -> Countdown, Restart -> Playing.</summary>
        [Fact]
        public void RestartCell_ThreeVariantsByEffect()
        {
            var expected = new[]
            {
                (PlayGuards.GateWanted, "RestartHeld", PlaySteps.WaitStartPose),
                (PlayGuards.CountdownRunning, "RestartCountdown", PlaySteps.Countdown),
                (null, "Restart", PlaySteps.Playing),
            };
            foreach (var step in FamilySteps())
            {
                var edges = PlayerFlow.Table[PlaySteps.State(step)][new FlowKey(CommandKind.Restart, null)];
                Assert.Equal(3, edges.Count);
                for (var i = 0; i < expected.Length; i++)
                {
                    Assert.Equal(expected[i].Item1, edges[i].Guard);
                    Assert.Equal(expected[i].Item2, edges[i].Action);
                    Assert.Equal(PlaySteps.State(expected[i].Item3), edges[i].To);
                }
            }
        }

        /// <summary>(ж, B2) Клетка «Старт» (Start) в 13 шагах и Retry итогов — ровно 2 варианта
        /// по порядку: [GateWanted] StartHeld -> WaitStartPose, Start -> Countdown
        /// (строки показа проверяет факт (р), B4).</summary>
        [Fact]
        public void StartCell_TwoVariantsByEffect()
        {
            var expected = new[]
            {
                (PlayGuards.GateWanted, "StartHeld", PlaySteps.WaitStartPose),
                (null, "Start", PlaySteps.Countdown),
            };
            foreach (var (step, kind) in FamilySteps()
                .Select(s => (s, CommandKind.Start))
                .Append((PlaySteps.Final, CommandKind.Retry)))
            {
                var edges = PlayerFlow.Table[PlaySteps.State(step)][new FlowKey(kind, null)];
                Assert.Equal(2, edges.Count);
                for (var i = 0; i < expected.Length; i++)
                {
                    Assert.Equal(expected[i].Item1, edges[i].Guard);
                    Assert.Equal(expected[i].Item2, edges[i].Action);
                    Assert.Equal(PlaySteps.State(expected[i].Item3), edges[i].To);
                }
            }
        }

        /// <summary>(з, B2) Тик отсчёта шага Countdown — ровно 2 варианта: [CountdownNotLastTick]
        /// CountdownTickStep -> Countdown, CountdownEnd -> Playing.</summary>
        [Fact]
        public void CountdownTick_TwoVariantsByEffect()
        {
            var edges = PlayerFlow.Table[PlaySteps.State(PlaySteps.Countdown)][new FlowKey(CommandKind.CountdownTick, null)];
            Assert.Equal(2, edges.Count);
            Assert.Equal(PlayGuards.CountdownNotLastTick, edges[0].Guard);
            Assert.Equal("CountdownTickStep", edges[0].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.Countdown), edges[0].To);
            Assert.Null(edges[1].Guard);
            Assert.Equal("CountdownEnd", edges[1].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.Playing), edges[1].To);
        }

        /// <summary>Шаги семейства рестарта и старта (B2): 13 шагов — без Preview (его строки
        /// не тронуты, задачи B1 и B4).</summary>
        private static IEnumerable<string> FamilySteps()
        {
            return PlaySteps.All.Where(s => s != PlaySteps.Preview);
        }
    }
}

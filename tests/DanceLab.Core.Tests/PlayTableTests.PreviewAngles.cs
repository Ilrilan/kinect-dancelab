using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
public partial class PlayTableTests
    {

        /// <summary>(р, B4) Строки показа и конца носителя: у шага Preview конец носителя, поза
        /// остановки и «Стоп показа» — по одному варианту без условия с целью PreGame.PreviewDone;
        /// «Старт» и тик отсчёта — клетки выбора, остающиеся в Preview; у шага Final ключа
        /// PlaybackEnded нет (повторный сигнал конца носителя на итогах ничего не делает).</summary>
        [Fact]
        public void PreviewRows_OneTargetByCondition()
        {
            var preview = PlayerFlow.Table[PlaySteps.State(PlaySteps.Preview)];

            var carrier = preview[new FlowKey(CommandKind.PlaybackEnded, null)];
            Assert.Single(carrier);
            Assert.Null(carrier[0].Guard);
            Assert.Equal("PreviewEndByCarrier", carrier[0].Action);
            Assert.Equal(FlowState.PreGame(PreGameScreen.PreviewDone), carrier[0].To);

            var pose = preview[new FlowKey(CommandKind.StopPoseFired, null)];
            Assert.Single(pose);
            Assert.Null(pose[0].Guard);
            Assert.Equal("PreviewEndByPose", pose[0].Action);
            Assert.Equal(FlowState.PreGame(PreGameScreen.PreviewDone), pose[0].To);

            var press = preview[new FlowKey(CommandKind.Press, Targets.StopPreview)];
            Assert.Single(press);
            Assert.Null(press[0].Guard);
            Assert.Equal("PreviewEnd", press[0].Action);
            Assert.Equal(FlowState.PreGame(PreGameScreen.PreviewDone), press[0].To);

            var start = preview[new FlowKey(CommandKind.Start, null)];
            Assert.Equal(2, start.Count);
            Assert.Equal(PlayGuards.GateWanted, start[0].Guard);
            Assert.Equal("StartHeld", start[0].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.Preview), start[0].To);
            Assert.Null(start[1].Guard);
            Assert.Equal("Start", start[1].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.Preview), start[1].To);

            var tick = preview[new FlowKey(CommandKind.CountdownTick, null)];
            Assert.Equal(2, tick.Count);
            Assert.Equal(PlayGuards.CountdownNotLastTick, tick[0].Guard);
            Assert.Equal("CountdownTickStep", tick[0].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.Preview), tick[0].To);
            Assert.Null(tick[1].Guard);
            Assert.Equal("PreviewCountdownEnd", tick[1].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.Preview), tick[1].To);

            Assert.False(PlayerFlow.Table[PlaySteps.State(PlaySteps.Final)].ContainsKey(new FlowKey(CommandKind.PlaybackEnded, null))); // повторный конец носителя на итогах ничего не делает
        }

        /// <summary>(р, B5) Клетки выбора ракурса на экранах паузы — по 2 варианта на обеих
        /// строках суффикса: [AngleAvailable] SwitchAngle -> PauseMenu, SwitchAngle -> шаг
        /// экрана (PauseCamera или PauseViews); три исхода — PauseMenu, PauseCamera, PauseViews.</summary>
        [Fact]
        public void AngleChoiceCells_TwoVariantsOnBothSuffixRows()
        {
            var cells = new List<(string Step, string Target, string ScreenStep)>
            {
                (PlaySteps.PauseCamera, Targets.PauseCameraPrefix, PlaySteps.PauseCamera),
                (PlaySteps.PauseCamera, Targets.CameraPrefix, PlaySteps.PauseCamera),
                (PlaySteps.PauseViews, Targets.CameraPrefix, PlaySteps.PauseViews),
            };
            foreach (var (step, target, screenStep) in cells)
            {
                foreach (var stop in new[] { false, true })
                {
                    var from = PlaySteps.State(stop ? step + PlaySteps.StopSuffix : step);
                    var edges = PlayerFlow.Table[from][new FlowKey(CommandKind.Press, target)];
                    Assert.Equal(2, edges.Count);
                    Assert.Equal(PlayGuards.AngleAvailable, edges[0].Guard);
                    Assert.Equal("SwitchAngle", edges[0].Action);
                    Assert.Equal(PlaySteps.State(stop ? PlaySteps.PauseMenu + PlaySteps.StopSuffix : PlaySteps.PauseMenu), edges[0].To);
                    Assert.Null(edges[1].Guard);
                    Assert.Equal("SwitchAngle", edges[1].Action);
                    Assert.Equal(PlaySteps.State(stop ? screenStep + PlaySteps.StopSuffix : screenStep), edges[1].To);
                }
            }
        }
    }
}

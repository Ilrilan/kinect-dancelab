using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class FlowCoordinatorPreviewCarrierFamilyTests
    {
        /// <summary>(д, B4) Конец носителя в показе: действие PreviewEndByCarrier ведёт в
        /// PreGame.PreviewDone; шаг пишет автомат.</summary>
        [Fact]
        public void Preview_PlaybackEnded_PreviewEndByCarrier()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Preview));

            h.Coordinator.Handle(new FlowCommand(CommandKind.PlaybackEnded, null, FlowSource.Program));

            Assert.Equal("PreviewEndByCarrier", h.Executed);
            Assert.Equal(FlowState.PreGame(PreGameScreen.PreviewDone), h.WindowState);
            Assert.Equal(FlowState.PreGame(PreGameScreen.PreviewDone), h.Machine.State);
            Assert.Equal(new[] { "Play.Preview → PreGame.PreviewDone; PlaybackEnded; Program" }, h.FlowLines());
            Assert.False(h.HasRefusal());
            Assert.DoesNotContain("окно осталось", h.FlowLines()[0], StringComparison.Ordinal);
        }

        /// <summary>(е, B4) Поза остановки в показе: действие PreviewEndByPose ведёт в
        /// PreGame.PreviewDone; шаг пишет автомат.</summary>
        [Fact]
        public void Preview_StopPoseFired_PreviewEndByPose()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Preview));

            h.Coordinator.Handle(new FlowCommand(CommandKind.StopPoseFired, null, FlowSource.Program));

            Assert.Equal("PreviewEndByPose", h.Executed);
            Assert.Equal(FlowState.PreGame(PreGameScreen.PreviewDone), h.WindowState);
            Assert.Equal(FlowState.PreGame(PreGameScreen.PreviewDone), h.Machine.State);
            Assert.Equal(new[] { "Play.Preview → PreGame.PreviewDone; StopPoseFired; Program" }, h.FlowLines());
            Assert.False(h.HasRefusal());
        }

        /// <summary>(ж, B4) «Стоп показа» в показе: действие PreviewEnd ведёт в
        /// PreGame.PreviewDone; шаг пишет автомат.</summary>
        [Fact]
        public void Preview_PressStopPreview_PreviewEnd()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Preview));

            h.Coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.StopPreview, FlowSource.Pointer));

            Assert.Equal("PreviewEnd", h.Executed);
            Assert.Equal(FlowState.PreGame(PreGameScreen.PreviewDone), h.WindowState);
            Assert.Equal(FlowState.PreGame(PreGameScreen.PreviewDone), h.Machine.State);
            Assert.Equal(new[] { "Play.Preview → PreGame.PreviewDone; Press [StopPreview]; Pointer" }, h.FlowLines());
            Assert.False(h.HasRefusal());
        }
    }
}
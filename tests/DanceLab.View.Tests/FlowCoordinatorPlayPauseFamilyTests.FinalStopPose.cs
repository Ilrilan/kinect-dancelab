using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class FlowCoordinatorPlayPauseFamilyTests
    {
        /// <summary>Final | Press PlayPause, носитель идёт: Pause, машина остаётся в Final.</summary>
        [Fact]
        public void Final_PressPlayPause_CarrierMoving_ChoosesPause()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Final), carrierOpen: true, carrierAtEnd: false, musicEnded: false, carrierMoving: true, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Pointer));

            Assert.Equal("Pause", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Final), h.Machine.State);
            Assert.False(h.HasRefusal());
        }

        /// <summary>Final | Press PlayPause, носитель на конце: RestartFromEnd, машина
        /// в Playing (T20).</summary>
        [Fact]
        public void Final_PressPlayPause_CarrierAtEnd_ChoosesRestartFromEnd()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Final), carrierOpen: true, carrierAtEnd: true, musicEnded: false, carrierMoving: false, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Pointer));

            Assert.Equal("RestartFromEnd", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Playing), h.Machine.State);
            Assert.False(h.HasRefusal());
        }

        /// <summary>Final | Press PlayPause, носитель на паузе и не на конце: Resume, машина
        /// остаётся в Final (принято: продолжение под карточкой).</summary>
        [Fact]
        public void Final_PressPlayPause_CarrierPaused_ChoosesResume()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Final), carrierOpen: true, carrierAtEnd: false, musicEnded: false, carrierMoving: false, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Pointer));

            Assert.Equal("Resume", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Final), h.Machine.State);
            Assert.False(h.HasRefusal());
        }

        /// <summary>Final | Press PlayPause, носитель не открыт: клетка без безусловного
        /// варианта — отказ, действий нет.</summary>
        [Fact]
        public void Final_PressPlayPause_CarrierClosed_Refusal()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Final), carrierOpen: false, carrierAtEnd: false, musicEnded: false, carrierMoving: false, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Pointer));

            Assert.Equal(string.Empty, h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Final), h.Machine.State);
            Assert.True(h.HasRefusal());
        }

        /// <summary>Playing | StopPoseFired, носитель открыт: PauseByStopPose, машина в
        /// PauseMenu.Stop — пауза с отметкой отката (B3).</summary>
        [Fact]
        public void Playing_StopPoseFired_ChoosesPauseByStopPose()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Playing), carrierOpen: true, carrierAtEnd: false, musicEnded: false, carrierMoving: true, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.StopPoseFired, "0", FlowSource.Program));

            Assert.Equal("PauseByStopPose", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.PauseMenu + PlaySteps.StopSuffix), h.Machine.State);
            Assert.False(h.HasRefusal());
        }
    }
}
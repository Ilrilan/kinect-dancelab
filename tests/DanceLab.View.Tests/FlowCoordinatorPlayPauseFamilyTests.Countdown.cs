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
        /// <summary>Prepare | CountdownTick, остаток 3: CountdownTickStep, машина в Prepare.</summary>
        [Fact]
        public void Prepare_CountdownTick_AtThree_ChoosesTickStep()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Prepare), carrierOpen: true, carrierAtEnd: false, musicEnded: false, carrierMoving: false, remaining: 3);
            h.Coordinator.Handle(new FlowCommand(CommandKind.CountdownTick, null, FlowSource.Program));

            Assert.Equal("CountdownTickStep", h.Executed);
            Assert.Equal(2, h.Remaining);
            Assert.Equal(FlowState.Play(PlaySteps.Prepare), h.Machine.State);
            Assert.False(h.HasRefusal());
        }

        /// <summary>Prepare | CountdownTick, остаток 1 и обычный пуск: PrepareEnd, машина
        /// в Playing.</summary>
        [Fact]
        public void Prepare_CountdownTick_AtOne_ChoosesPrepareEnd()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Prepare), carrierOpen: true, carrierAtEnd: false, musicEnded: false, carrierMoving: false, remaining: 1);
            h.Coordinator.Handle(new FlowCommand(CommandKind.CountdownTick, null, FlowSource.Program));

            Assert.Equal("PrepareEnd", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Playing), h.Machine.State);
            Assert.False(h.HasRefusal());
        }

        /// <summary>Prepare | CountdownTick, остаток 1, носитель не открыт: PrepareEndHalted,
        /// машина в Paused — отсчёт кончается без пуска.</summary>
        [Fact]
        public void Prepare_CountdownTick_CarrierClosed_ChoosesPrepareEndHalted()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Prepare), carrierOpen: false, carrierAtEnd: false, musicEnded: false, carrierMoving: false, remaining: 1);
            h.Coordinator.Handle(new FlowCommand(CommandKind.CountdownTick, null, FlowSource.Program));

            Assert.Equal("PrepareEndHalted", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Paused), h.Machine.State);
            Assert.False(h.HasRefusal());
        }
    }
}
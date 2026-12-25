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
        /// <summary>Paused | Resume, музыка кончилась: ResumeTail, машина в Playing.</summary>
        [Fact]
        public void Paused_Resume_MusicEnded_ChoosesResumeTail()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Paused), carrierOpen: true, carrierAtEnd: false, musicEnded: true, carrierMoving: false, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Resume, null, FlowSource.Pointer));

            Assert.Equal("ResumeTail", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Playing), h.Machine.State);
            Assert.False(h.HasRefusal());
        }

        /// <summary>Paused.Stop | Cancel, отметка отката: ResumeWithRollback, машина в Prepare
        /// (условие Rollback — чистый предикат шага).</summary>
        [Fact]
        public void PausedStop_Cancel_Rollback_ChoosesResumeWithRollback()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Paused + PlaySteps.StopSuffix), carrierOpen: true, carrierAtEnd: false, musicEnded: false, carrierMoving: false, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal("ResumeWithRollback", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Prepare), h.Machine.State);
            Assert.False(h.HasRefusal());
        }

        /// <summary>Paused.Stop | Resume, музыка кончилась и носитель на конце: всё равно
        /// ResumeWithRollback — условие Rollback первое в клетке.</summary>
        [Fact]
        public void PausedStop_Resume_MusicEndedAndAtEnd_StillRollbackFirst()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Paused + PlaySteps.StopSuffix), carrierOpen: true, carrierAtEnd: true, musicEnded: true, carrierMoving: false, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Resume, null, FlowSource.Pointer));

            Assert.Equal("ResumeWithRollback", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Prepare), h.Machine.State);
            Assert.False(h.HasRefusal());
        }
        /// <summary>PauseViews.Stop | Resume: ResumeWithRollback, машина в Prepare — клетка
        /// одна на все восемь состояний паузы.</summary>
        [Fact]
        public void PauseViewsStop_Resume_ChoosesResumeWithRollback()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.PauseViews + PlaySteps.StopSuffix), carrierOpen: true, carrierAtEnd: false, musicEnded: false, carrierMoving: false, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Resume, null, FlowSource.Pointer));

            Assert.Equal("ResumeWithRollback", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Prepare), h.Machine.State);
            Assert.False(h.HasRefusal());
        }
    }
}
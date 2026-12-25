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
        /// <summary>(з, B4) «Старт» в показе с сенсором: условие GateWanted истинно — показ
        /// стоит и ждёт начальную позу (StartHeld), шаг Preview не меняется (S104).</summary>
        [Fact]
        public void Preview_Start_GateWanted_StartHeld()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Preview));
            h.GateWanted = true;

            h.Coordinator.Handle(new FlowCommand(CommandKind.Start, null, FlowSource.Pointer));

            Assert.Equal("StartHeld", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Preview), h.WindowState);
            Assert.Equal(FlowState.Play(PlaySteps.Preview), h.Machine.State);
            Assert.Equal(new[] { "Play.Preview → Play.Preview; Start; Pointer" }, h.FlowLines());
            Assert.False(h.HasRefusal());
        }

        /// <summary>(з, B4) «Старт» в показе без сенсора: условие GateWanted ложно — отсчёт
        /// поверх показа (Start), шаг Preview не меняется (S106).</summary>
        [Fact]
        public void Preview_Start_NoGate_Start()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Preview));

            h.Coordinator.Handle(new FlowCommand(CommandKind.Start, null, FlowSource.Pointer));

            Assert.Equal("Start", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Preview), h.WindowState);
            Assert.Equal(FlowState.Play(PlaySteps.Preview), h.Machine.State);
            Assert.Equal(new[] { "Play.Preview → Play.Preview; Start; Pointer" }, h.FlowLines());
            Assert.False(h.HasRefusal());
        }

        /// <summary>(и, B4) Тик отсчёта поверх показа, остаток не нулевой: условие
        /// CountdownNotLastTick истинно — CountdownTickStep, шаг Preview не меняется.</summary>
        [Fact]
        public void Preview_CountdownTick_NotLastTick_TickStep()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Preview));
            h.CountdownNotLastTick = true;

            h.Coordinator.Handle(new FlowCommand(CommandKind.CountdownTick, null, FlowSource.Program));

            Assert.Equal("CountdownTickStep", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Preview), h.WindowState);
            Assert.Equal(FlowState.Play(PlaySteps.Preview), h.Machine.State);
            Assert.Equal(new[] { "Play.Preview → Play.Preview; CountdownTick; Program" }, h.FlowLines());
            Assert.False(h.HasRefusal());
        }

        /// <summary>(и, B4) Тик отсчёта поверх показа на нуле: условие CountdownNotLastTick
        /// ложно — PreviewCountdownEnd, шаг Preview не меняется (S106).</summary>
        [Fact]
        public void Preview_CountdownTick_LastTick_PreviewCountdownEnd()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Preview));

            h.Coordinator.Handle(new FlowCommand(CommandKind.CountdownTick, null, FlowSource.Program));

            Assert.Equal("PreviewCountdownEnd", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Preview), h.WindowState);
            Assert.Equal(FlowState.Play(PlaySteps.Preview), h.Machine.State);
            Assert.Equal(new[] { "Play.Preview → Play.Preview; CountdownTick; Program" }, h.FlowLines());
            Assert.False(h.HasRefusal());
        }
    }
}
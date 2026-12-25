// Изменение specs/player/trial-architecture-change.md, этап B, задача B4 (показ и конец
// носителя): безоконная проверка координатора на настоящей таблице с настоящими FlowGuards,
// FlowActions и журналом (образец FlowCoordinatorPauseScreensFamilyTests.cs): строки
// PlaybackEnded шагов Playing, Countdown и Prepare ведут действие AttemptFinish в Final,
// у Final строки PlaybackEnded нет (повторный сигнал ничего не делает), строки показа
// Preview ведут действия PreviewEndByCarrier, PreviewEndByPose и PreviewEnd в
// PreGame.PreviewDone; «Старт» и тик отсчёта поверх показа остаются в Preview по условиям
// GateWanted и CountdownNotLastTick. Действие по эффекту ставит окно-двойник в цель строки;
// шаг по строке пишет автомат, действия шага не пишут. Окно не создаётся.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Координатор, без окна: строки показа и конца носителя (B4).</summary>
    public partial class FlowCoordinatorPreviewCarrierFamilyTests : IDisposable
    {
        /// <summary>(а, B4) Конец носителя на Playing: действие AttemptFinish, шаг Final пишет
        /// автомат; в журнале одна строка перехода.</summary>
        [Fact]
        public void Playing_PlaybackEnded_AttemptFinish_Final()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Playing));

            h.Coordinator.Handle(new FlowCommand(CommandKind.PlaybackEnded, null, FlowSource.Program));

            Assert.Equal("AttemptFinish", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Final), h.WindowState);
            Assert.Equal(FlowState.Play(PlaySteps.Final), h.Machine.State);
            Assert.Equal(new[] { "Play.Playing → Play.Final; PlaybackEnded; Program" }, h.FlowLines());
            Assert.False(h.HasRefusal());
            Assert.DoesNotContain("окно осталось", h.FlowLines()[0], StringComparison.Ordinal);
        }

        /// <summary>(б, B4) Конец носителя на Countdown: то же — AttemptFinish, Final.</summary>
        [Fact]
        public void Countdown_PlaybackEnded_AttemptFinish_Final()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Countdown));

            h.Coordinator.Handle(new FlowCommand(CommandKind.PlaybackEnded, null, FlowSource.Program));

            Assert.Equal("AttemptFinish", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Final), h.WindowState);
            Assert.Equal(FlowState.Play(PlaySteps.Final), h.Machine.State);
            Assert.Equal(new[] { "Play.Countdown → Play.Final; PlaybackEnded; Program" }, h.FlowLines());
            Assert.False(h.HasRefusal());
        }

        /// <summary>(в, B4) Конец носителя на Prepare: то же — AttemptFinish, Final.</summary>
        [Fact]
        public void Prepare_PlaybackEnded_AttemptFinish_Final()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Prepare));

            h.Coordinator.Handle(new FlowCommand(CommandKind.PlaybackEnded, null, FlowSource.Program));

            Assert.Equal("AttemptFinish", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Final), h.WindowState);
            Assert.Equal(FlowState.Play(PlaySteps.Final), h.Machine.State);
            Assert.Equal(new[] { "Play.Prepare → Play.Final; PlaybackEnded; Program" }, h.FlowLines());
            Assert.False(h.HasRefusal());
        }

        /// <summary>(г, B4) Повторный конец носителя на итогах: строки нет — действия нет,
        /// состояние прежнее, в журнале ноль строк flow (правило идемпотентности).</summary>
        [Fact]
        public void Final_PlaybackEnded_NoRow_Quiet()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Final));

            h.Coordinator.Handle(new FlowCommand(CommandKind.PlaybackEnded, null, FlowSource.Program));

            Assert.Equal(string.Empty, h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Final), h.WindowState);
            Assert.Equal(FlowState.Play(PlaySteps.Final), h.Machine.State);
            Assert.Empty(h.FlowLines());
        }
    }
}
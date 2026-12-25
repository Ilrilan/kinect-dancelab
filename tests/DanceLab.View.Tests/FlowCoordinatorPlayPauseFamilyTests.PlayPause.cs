// Изменение specs/player/trial-architecture-change.md, этап B, задачи B1 и B3 (плей/пауза,
// меню паузы, конец отсчёта «Приготовиться» и поза остановки): безоконная проверка координатора
// на настоящей таблице с настоящими FlowGuards, FlowActions и журналом (образец
// FlowCoordinatorRestartFamilyTests.cs): варианты строк плей/паузы выбираются условиями
// CarrierOpen, CarrierClosed, CarrierAtEnd, MusicEnded, CarrierMoving и Rollback; действие
// по эффекту ставит окно-двойник в цель строки, при ложных всех условиях клетка без
// безусловного варианта даёт строку отказа (S5). Состояние-двойник окна — замыкания
// carrierOpen, carrierAtEnd, musicEnded, carrierMoving и remaining; условие Rollback —
// чистый предикат шага, как в окне; readState возвращает шаг, который ставит действие.
// Условия зарегистрированы теми же строками, что в окне (MainWindow.RegisterFlowGuards).
// Окно не создаётся.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Координатор, без окна: выбор вариантов строк плей/паузы условиями (B1, B3).</summary>
    public partial class FlowCoordinatorPlayPauseFamilyTests : IDisposable
    {
        /// <summary>Playing | Press PlayPause, носитель открыт: действие Pause, машина в
        /// PauseMenu, строка «Play.Playing → Play.PauseMenu; Press [PlayPause]; Pointer».</summary>
        [Fact]
        public void Playing_PressPlayPause_CarrierOpen_ChoosesPause()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Playing), carrierOpen: true, carrierAtEnd: false, musicEnded: false, carrierMoving: true, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Pointer));

            Assert.Equal("Pause", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.PauseMenu), h.Machine.State);
            Assert.Equal(new[] { "Play.Playing → Play.PauseMenu; Press [PlayPause]; Pointer" }, h.FlowLines());
            Assert.False(h.HasRefusal());
        }

        /// <summary>Playing | Press PlayPause, носитель не открыт: строка отказа
        /// «Play.Playing → Play.Playing; Press [PlayPause]; Pointer; отказано: CarrierOpen»,
        /// действий нет (S5).</summary>
        [Fact]
        public void Playing_PressPlayPause_CarrierClosed_Refusal()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Playing), carrierOpen: false, carrierAtEnd: false, musicEnded: false, carrierMoving: false, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Pointer));

            Assert.Equal(string.Empty, h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Playing), h.Machine.State);
            Assert.Equal(new[] { "Play.Playing → Play.Playing; Press [PlayPause]; Pointer; отказано: CarrierOpen" }, h.FlowLines());
            Assert.True(h.HasRefusal());
        }

        /// <summary>Paused | Press PlayPause, носитель открыт и не на конце: Resume, машина
        /// в Playing.</summary>
        [Fact]
        public void Paused_PressPlayPause_CarrierOpen_ChoosesResume()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Paused), carrierOpen: true, carrierAtEnd: false, musicEnded: false, carrierMoving: false, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Pointer));

            Assert.Equal("Resume", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Playing), h.Machine.State);
            Assert.False(h.HasRefusal());
        }
        /// <summary>Paused | Press PlayPause, носитель на конце: RestartFromEnd, машина
        /// в Playing.</summary>
        [Fact]
        public void Paused_PressPlayPause_CarrierAtEnd_ChoosesRestartFromEnd()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Paused), carrierOpen: true, carrierAtEnd: true, musicEnded: false, carrierMoving: false, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Pointer));

            Assert.Equal("RestartFromEnd", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Playing), h.Machine.State);
            Assert.False(h.HasRefusal());
        }
    }
}
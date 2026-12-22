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
    public class FlowCoordinatorPreviewCarrierFamilyTests : IDisposable
    {
        private readonly string root;

        public FlowCoordinatorPreviewCarrierFamilyTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-preview-carrier-family-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        /// <summary>Стенд: настоящая таблица, настоящие реестры, координатор и журнал;
        /// условия и действия — замыкания на двойники окна.</summary>
        private sealed class Harness : IDisposable
        {
            public FlowMachine Machine { get; }
            public FlowCoordinator Coordinator { get; }
            public SessionJournal Journal { get; }
            public string Executed { get; private set; } = string.Empty;
            public bool GateWanted { get; set; }
            public bool CountdownNotLastTick { get; set; }
            public FlowState WindowState { get; private set; }

            public Harness(string root, FlowState initial)
            {
                WindowState = initial;
                Journal = SessionJournal.Start(root, string.Empty, () => 0)!;
                Machine = new FlowMachine(PlayerFlow.Table, initial);

                var guards = new FlowGuards();
                guards.Register(PlayGuards.GateWanted, _ => GateWanted); // те же строки, что в RegisterFlowGuards окна
                guards.Register(PlayGuards.CountdownNotLastTick, _ => CountdownNotLastTick);

                var actions = new FlowActions();
                actions.Register("AttemptFinish", step => { Executed = "AttemptFinish"; WindowState = step.To; });
                actions.Register("PreviewEndByCarrier", step => { Executed = "PreviewEndByCarrier"; WindowState = step.To; });
                actions.Register("PreviewEndByPose", step => { Executed = "PreviewEndByPose"; WindowState = step.To; });
                actions.Register("PreviewEnd", step => { Executed = "PreviewEnd"; WindowState = step.To; });
                actions.Register("LeaveAttempt", step => { Executed = "LeaveAttempt"; WindowState = step.To; });
                actions.Register("StartHeld", step => { Executed = "StartHeld"; WindowState = step.To; });
                actions.Register("Start", step => { Executed = "Start"; WindowState = step.To; });
                actions.Register("CountdownTickStep", step => { Executed = "CountdownTickStep"; WindowState = step.To; });
                actions.Register("PreviewCountdownEnd", step => { Executed = "PreviewCountdownEnd"; WindowState = step.To; });

                Coordinator = new FlowCoordinator(Machine, actions, guards, Journal, () => WindowState);
            }

            /// <summary>Закрытие журнала писателя.</summary>
            public void Dispose()
            {
                Journal.Dispose();
            }

            /// <summary>Строки flow журнала (файл открыт писателем: FileShare.ReadWrite).</summary>
            public string[] FlowLines()
            {
                using var stream = new FileStream(Journal.Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var reader = new StreamReader(stream, new UTF8Encoding(false));
                var lines = new List<string>();
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    var parsed = JournalLine.Parse(line);
                    if (parsed.Kind == "flow")
                    {
                        lines.Add(parsed.Details);
                    }
                }

                return lines.ToArray();
            }

            /// <summary>Всякий ли отказ записан: поиск «отказано» по всем строкам журнала.</summary>
            public bool HasRefusal()
            {
                using var stream = new FileStream(Journal.Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var reader = new StreamReader(stream, new UTF8Encoding(false));
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (JournalLine.Parse(line).Details.IndexOf("отказано", StringComparison.Ordinal) >= 0)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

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

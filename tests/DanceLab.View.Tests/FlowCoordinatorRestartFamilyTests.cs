// Изменение specs/player/trial-architecture-change.md, этап B, задача B2 (рестарт и старт):
// безоконная проверка координатора на настоящей таблице с настоящими FlowGuards, FlowActions
// и журналом (образцы AttemptFlowTests.cs и FlowCoordinatorOutcomeTests.cs): варианты строк
// семейства рестарта и старта выбираются условиями GateWanted, CountdownRunning,
// CountdownNotLastTick; действие по эффекту ставит окно-двойник в цель строки, строка отказа
// не появляется. Состояние-двойник окна — замыкания gateWanted, timerRunning, remaining;
// readState возвращает шаг-двойник, который ставит действие. Условия зарегистрированы теми
// же строками, что в окне (MainWindow.RegisterFlowGuards). Окно не создаётся.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Координатор, без окна: выбор вариантов строк рестарта и старта условиями (B2).</summary>
    public class FlowCoordinatorRestartFamilyTests : IDisposable
    {
        private readonly string root;

        public FlowCoordinatorRestartFamilyTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-restart-family-tests-" + Guid.NewGuid().ToString("N"));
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
        /// условия и действия — замыкания на двойники окна. Журнал освобождается: на большой
        /// перебор без Dispose писатели копятся и SessionJournal.Start возвращает null.</summary>
        private sealed class Harness : IDisposable
        {
            public FlowMachine Machine { get; }
            public FlowCoordinator Coordinator { get; }
            public SessionJournal Journal { get; }
            public string Executed { get; private set; } = string.Empty;
            public bool GateWanted { get; set; }
            public bool TimerRunning { get; set; }
            public int Remaining { get; set; }
            public FlowState WindowState { get; private set; }

            public Harness(string root, FlowState initial, bool gateWanted, bool timerRunning, int remaining)
            {
                GateWanted = gateWanted;
                TimerRunning = timerRunning;
                Remaining = remaining;
                WindowState = initial;
                Journal = SessionJournal.Start(root, string.Empty, () => 0)!;
                Machine = new FlowMachine(PlayerFlow.Table, initial);

                var guards = new FlowGuards();
                guards.Register(PlayGuards.GateWanted, _ => GateWanted); // та же строка, что в RegisterFlowGuards окна
                guards.Register(PlayGuards.CountdownRunning, _ => TimerRunning);
                guards.Register(PlayGuards.CountdownNotLastTick, _ => Remaining > 1);

                var actions = new FlowActions();
                actions.Register("Restart", _ => { Executed = "Restart"; WindowState = Step(PlaySteps.Playing); });
                actions.Register("RestartHeld", _ => { Executed = "RestartHeld"; WindowState = Step(PlaySteps.WaitStartPose); });
                actions.Register("RestartCountdown", _ => { Executed = "RestartCountdown"; WindowState = Step(PlaySteps.Countdown); });
                actions.Register("Start", _ => { Executed = "Start"; WindowState = Step(PlaySteps.Countdown); });
                actions.Register("StartHeld", _ => { Executed = "StartHeld"; WindowState = Step(PlaySteps.WaitStartPose); });
                actions.Register("AttemptStart", _ => { Executed = "AttemptStart"; WindowState = Step(PlaySteps.Preview); });
                actions.Register("CountdownTickStep", _ => { Executed = "CountdownTickStep"; Remaining--; WindowState = Step(PlaySteps.Countdown); });
                actions.Register("CountdownEnd", _ => { Executed = "CountdownEnd"; WindowState = Step(PlaySteps.Playing); });
                actions.Register("CountdownRestart", _ => { Executed = "CountdownRestart"; WindowState = Step(PlaySteps.Countdown); });

                Coordinator = new FlowCoordinator(Machine, actions, guards, Journal, () => WindowState);
            }

            /// <summary>Шаг-двойник: действие ставит окно в цель своей строки.</summary>
            private static FlowState Step(string name)
            {
                return FlowState.Play(name);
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

        /// <summary>Тик отсчёта шага Countdown при остатке 3: действие CountdownTickStep,
        /// машина в Countdown, строка «Play.Countdown → Play.Countdown; CountdownTick; Program».</summary>
        [Fact]
        public void CountdownTick_AtThree_ChoosesTickStep()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Countdown), gateWanted: false, timerRunning: true, remaining: 3);
            h.Coordinator.Handle(new FlowCommand(CommandKind.CountdownTick, null, FlowSource.Program));

            Assert.Equal("CountdownTickStep", h.Executed);
            Assert.Equal(2, h.Remaining);
            Assert.Equal(FlowState.Play(PlaySteps.Countdown), h.Machine.State);
            Assert.Equal(new[] { "Play.Countdown → Play.Countdown; CountdownTick; Program" }, h.FlowLines());
            Assert.False(h.HasRefusal());
        }

        /// <summary>Тик отсчёта шага Countdown при остатке 1: действие CountdownEnd, машина
        /// в Playing, строка «Play.Countdown → Play.Playing; CountdownTick; Program».</summary>
        [Fact]
        public void CountdownTick_AtOne_ChoosesEnd()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Countdown), gateWanted: false, timerRunning: true, remaining: 1);
            h.Coordinator.Handle(new FlowCommand(CommandKind.CountdownTick, null, FlowSource.Program));

            Assert.Equal("CountdownEnd", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Playing), h.Machine.State);
            Assert.Equal(new[] { "Play.Countdown → Play.Playing; CountdownTick; Program" }, h.FlowLines());
            Assert.False(h.HasRefusal());
        }

        /// <summary>Playing | Restart, ожидание позы нужно: действие RestartHeld, машина
        /// в WaitStartPose, отказов нет.</summary>
        [Fact]
        public void Playing_Restart_GateWanted_ChoosesRestartHeld()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Playing), gateWanted: true, timerRunning: false, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Restart, null, FlowSource.Gesture));

            Assert.Equal("RestartHeld", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.WaitStartPose), h.Machine.State);
            Assert.Equal(FlowState.Play(PlaySteps.WaitStartPose), h.WindowState); // отказов и расхождений нет
            Assert.False(h.HasRefusal());
        }

        /// <summary>Countdown | Restart, таймер идёт, ожидание не нужно: RestartCountdown,
        /// машина в Countdown.</summary>
        [Fact]
        public void Countdown_Restart_TimerRunning_ChoosesRestartCountdown()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Countdown), gateWanted: false, timerRunning: true, remaining: 3);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Restart, null, FlowSource.Gesture));

            Assert.Equal("RestartCountdown", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Countdown), h.Machine.State);
            Assert.False(h.HasRefusal());
        }

        /// <summary>Countdown | Restart, таймер идёт и ожидание нужно: RestartHeld, машина
        /// в WaitStartPose (условие ожидания сильнее идущего отсчёта).</summary>
        [Fact]
        public void Countdown_Restart_TimerRunningAndGate_ChoosesRestartHeld()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Countdown), gateWanted: true, timerRunning: true, remaining: 3);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Restart, null, FlowSource.Gesture));

            Assert.Equal("RestartHeld", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.WaitStartPose), h.Machine.State);
            Assert.False(h.HasRefusal());
        }

        /// <summary>Final | Retry, ожидание не нужно: действие Start, машина в Countdown.</summary>
        [Fact]
        public void Final_Retry_NoGate_ChoosesStart()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Final), gateWanted: false, timerRunning: false, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Retry, null, FlowSource.Pointer));

            Assert.Equal("Start", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Countdown), h.Machine.State);
            Assert.False(h.HasRefusal());
        }

        /// <summary>Paused.Stop | Start, ожидание нужно: StartHeld, машина в WaitStartPose,
        /// строка «Play.Paused.Stop → Play.WaitStartPose; Start; Gesture».</summary>
        [Fact]
        public void PausedStop_Start_GateWanted_ChoosesStartHeld()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Paused + PlaySteps.StopSuffix), gateWanted: true, timerRunning: false, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.Start, null, FlowSource.Gesture));

            Assert.Equal("StartHeld", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.WaitStartPose), h.Machine.State);
            Assert.Equal(new[] { "Play.Paused.Stop → Play.WaitStartPose; Start; Gesture" }, h.FlowLines());
            Assert.False(h.HasRefusal());
        }

        /// <summary>WaitStartPose | StartPoseHeld: действие CountdownRestart, машина в Countdown.</summary>
        [Fact]
        public void WaitStartPose_StartPoseHeld_ChoosesCountdownRestart()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.WaitStartPose), gateWanted: true, timerRunning: false, remaining: 0);
            h.Coordinator.Handle(new FlowCommand(CommandKind.StartPoseHeld, null, FlowSource.Program));

            Assert.Equal("CountdownRestart", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.Countdown), h.Machine.State);
            Assert.False(h.HasRefusal());
        }

        /// <summary>Отказов нет: для каждого шага из PlaySteps.All, команд Restart и Start и
        /// всех четырёх наборов значений gateWanted и timerRunning журнал не содержит
        /// «отказано»; Preview для Restart строки не имеет — команды нет, строки журнала нет.</summary>
        [Fact]
        public void RestartAndStart_AcrossAllSteps_NoRefusals()
        {
            foreach (var step in PlaySteps.All)
            {
                foreach (var kind in new[] { CommandKind.Restart, CommandKind.Start })
                {
                    foreach (var gate in new[] { false, true })
                    {
                        foreach (var timer in new[] { false, true })
                        {
                            using var h = new Harness(root, FlowState.Play(step), gate, timer, remaining: 3);
                            h.Coordinator.Handle(new FlowCommand(kind, null, FlowSource.Gesture));

                            Assert.False(h.HasRefusal(), "отказ на шаге " + step + ", команда " + kind);
                        }
                    }
                }
            }
        }
    }
}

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
    public class FlowCoordinatorPlayPauseFamilyTests : IDisposable
    {
        private readonly string root;

        public FlowCoordinatorPlayPauseFamilyTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-play-pause-family-tests-" + Guid.NewGuid().ToString("N"));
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
            public bool CarrierOpen { get; set; }
            public bool CarrierAtEnd { get; set; }
            public bool MusicEnded { get; set; }
            public bool CarrierMoving { get; set; }
            public int Remaining { get; set; }
            public FlowState WindowState { get; private set; }

            public Harness(string root, FlowState initial, bool carrierOpen, bool carrierAtEnd, bool musicEnded, bool carrierMoving, int remaining)
            {
                CarrierOpen = carrierOpen;
                CarrierAtEnd = carrierAtEnd;
                MusicEnded = musicEnded;
                CarrierMoving = carrierMoving;
                Remaining = remaining;
                WindowState = initial;
                Journal = SessionJournal.Start(root, string.Empty, () => 0)!;
                Machine = new FlowMachine(PlayerFlow.Table, initial);

                var guards = new FlowGuards();
                guards.Register(PlayGuards.CarrierOpen, _ => CarrierOpen); // те же строки, что в RegisterFlowGuards окна
                guards.Register(PlayGuards.CarrierClosed, _ => !CarrierOpen);
                guards.Register(PlayGuards.CarrierAtEnd, _ => CarrierAtEnd);
                guards.Register(PlayGuards.MusicEnded, _ => MusicEnded);
                guards.Register(PlayGuards.CarrierMoving, _ => CarrierMoving);
                guards.Register(PlayGuards.Rollback, step => PlaySteps.HasStopSuffix(step.From.Step)); // чистый предикат шага
                guards.Register(PlayGuards.CountdownNotLastTick, _ => Remaining > 1); // тик Prepare: не последний

                var actions = new FlowActions();
                actions.Register("Pause", step => { Executed = "Pause"; WindowState = step.To; });
                actions.Register("PauseByStopPose", step => { Executed = "PauseByStopPose"; WindowState = step.To; });
                actions.Register("Resume", step => { Executed = "Resume"; WindowState = step.To; });
                actions.Register("ResumeTail", step => { Executed = "ResumeTail"; WindowState = step.To; });
                actions.Register("ResumeWithRollback", step => { Executed = "ResumeWithRollback"; WindowState = step.To; });
                actions.Register("RestartFromEnd", step => { Executed = "RestartFromEnd"; WindowState = step.To; });
                actions.Register("CountdownTickStep", step => { Executed = "CountdownTickStep"; Remaining--; WindowState = step.To; });
                actions.Register("PrepareEnd", step => { Executed = "PrepareEnd"; WindowState = step.To; });
                actions.Register("PrepareEndTail", step => { Executed = "PrepareEndTail"; WindowState = step.To; });
                actions.Register("PrepareEndRestart", step => { Executed = "PrepareEndRestart"; WindowState = step.To; });
                actions.Register("PrepareEndHalted", step => { Executed = "PrepareEndHalted"; WindowState = step.To; });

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

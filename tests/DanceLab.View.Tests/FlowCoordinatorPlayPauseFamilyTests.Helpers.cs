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
    }
}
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
    }
}
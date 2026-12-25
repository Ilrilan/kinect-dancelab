// Тесты сущности AttemptFlowCommands (T111f8af4): команды автомата фичи попытки — тела явных
// реализаций IAttemptActions (сброс новой записи, уход в библиотеку, вход в показ, продолжение
// или удержание носителя, применение шага к носителю). Хост сущности — локальная заглушка,
// вид — существующая StubAttemptView, журнал настоящий во временном каталоге; окно не запускается.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Threading;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка фичи и окна для команд автомата (T111f8af4): ровно члены
    /// IAttemptCommandsHost; порядок зовов ядер и записи канала — в общий список.</summary>
    internal sealed class StubFlowCommandsHost : IAttemptCommandsHost
    {
        public List<string> Calls { get; } = new List<string>(); // ядра и канал в порядке вызова
        public bool CarrierHaltedValue;
        public bool StartGateValue;
        public bool PausedValue;
        public int CountdownRemainingValue = 3;
        public DispatcherTimer CountdownTimerValue = new DispatcherTimer();
        public SessionJournal? JournalValue; // настоящий журнал во временном каталоге: причины читает тест

        public void NoteProgram(string step, string reason) => Calls.Add("NoteProgram " + step + " " + reason);
        public bool CarrierHalted { get => CarrierHaltedValue; set => CarrierHaltedValue = value; }
        public bool StartGate => StartGateValue;
        public bool Paused => PausedValue;
        public int CountdownRemaining { set => CountdownRemainingValue = value; }
        public SessionJournal? Journal => JournalValue;
        public DispatcherTimer CountdownTimer => CountdownTimerValue;
        public void RestartFromZeroCore() => Calls.Add("RestartFromZeroCore");
        public void SetPauseMenuCore(bool open) => Calls.Add("SetPauseMenuCore " + open);
        public void HideFinalOverlayCore() => Calls.Add("HideFinalOverlayCore");
        public void ResetStopPoseTrackers() => Calls.Add("ResetStopPoseTrackers");
        public void ResetStartGateHold() => Calls.Add("ResetStartGateHold");
        public void ClosePauseCameraScreensCore() => Calls.Add("ClosePauseCameraScreensCore");
    }

    public class AttemptFlowCommandsTests : IDisposable
    {
        private readonly string root;

        public AttemptFlowCommandsTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-commands-" + Guid.NewGuid().ToString("N"));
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

        private static (AttemptFlowCommands Commands, StubFlowCommandsHost Host, StubAttemptView View) Create()
        {
            var host = new StubFlowCommandsHost();
            var view = new StubAttemptView();
            return (new AttemptFlowCommands(host, view), host, view);
        }

        /// <summary>Настоящий журнал с наблюдателем паузы носителя: строки state читаются назад
        /// с диска (писатель держит файл открытым, FileShare.ReadWrite), часы теста стоят на нуле.</summary>
        private SessionJournal StartJournal(StubFlowCommandsHost host)
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0.0)!;
            journal.Watch("paused", () => host.CarrierHalted ? "да" : "нет", "поза остановки танца");
            return journal;
        }

        /// <summary>Причина последней строки state журнала.</summary>
        private static string? LastStateReason(SessionJournal journal)
        {
            return MainWindow.ReadJournalLines(journal.Path)
                .Select(JournalLine.Parse)
                .Where(line => line.Kind == "state")
                .Select(line => line.Reason)
                .LastOrDefault();
        }

        /// <summary>Факт 1: загружена новая запись — носитель идёт, меню паузы закрыто, таймер
        /// отсчёта остановлен, трекеры позы остановки сброшены; вид не трогается.</summary>
        [Fact]
        public void ResetForNewRecord_Unhalts_StopsTimer_ResetsTrackers()
        {
            var (commands, host, view) = Create();
            host.CarrierHaltedValue = true;
            host.CountdownTimerValue.Start();

            commands.ResetForNewRecord();

            Assert.False(host.CarrierHaltedValue);
            Assert.False(host.CountdownTimerValue.IsEnabled);
            Assert.Equal(new[] { "SetPauseMenuCore False", "ResetStopPoseTrackers" }, host.Calls);
            Assert.Empty(view.Calls);
        }

        /// <summary>Факт 2: уход в библиотеку — сброс удержания старта, закрытие показа, меню
        /// паузы и экранов ракурсов, остановка таймера отсчёта.</summary>
        [Fact]
        public void LeaveToPreGame_ResetsHold_ClosesMenus_Screens_StopsTimer()
        {
            var (commands, host, view) = Create();
            host.CountdownTimerValue.Start();

            commands.LeaveToPreGame();

            Assert.Equal(new[] { "ResetStartGateHold", "SetPauseMenuCore False", "ClosePauseCameraScreensCore" }, host.Calls);
            Assert.False(host.CountdownTimerValue.IsEnabled);
            Assert.Equal(new[] { "SetPreview False" }, view.Calls);
        }

        /// <summary>Факт 3: вход в показ — программный переход в Preview пишется до тела, ядра
        /// зовутся в прежнем порядке, отсчёт ставится в ноль, таймер остановлен, режим показа
        /// включён последним.</summary>
        [Fact]
        public void BeginPreview_CallsCoresInOrder_SetsZeroCountdown()
        {
            var (commands, host, view) = Create();
            host.CountdownRemainingValue = 3;
            host.CountdownTimerValue.Start();

            commands.BeginPreview();

            Assert.Equal(new[]
            {
                "NoteProgram " + PlaySteps.Preview + " показ",
                "HideFinalOverlayCore",
                "SetPauseMenuCore False",
                "ResetStopPoseTrackers",
                "RestartFromZeroCore",
            }, host.Calls);
            Assert.Equal(0, host.CountdownRemainingValue);
            Assert.False(host.CountdownTimerValue.IsEnabled);
            Assert.Equal(new[] { "SetCountdownOverlay False", "ShowCountdown null", "ShowPrepare null", "SetPreview True" }, view.Calls);
        }

        /// <summary>Факт 4: носитель открылся на остановленном носителе — продолжение хода с
        /// явной причиной «смена ракурса» в журнале (B7e).</summary>
        [Fact]
        public void ResumeOrHold_FromHalted_Resumes_AndReasonsJournal()
        {
            var (commands, host, _) = Create();
            var journal = host.JournalValue = StartJournal(host);
            host.CarrierHaltedValue = true;
            journal.BeginTick(); // первое наблюдение запоминается без строки: носитель стоит

            commands.ResumeOrHold(resume: true);

            Assert.False(host.CarrierHaltedValue); // продолжает ход
            journal.EndTick();
            Assert.Equal("смена ракурса", LastStateReason(journal));
            journal.Dispose();
        }

        /// <summary>Факт 5: носитель открылся на идущем — ставится удержание; без журнала
        /// причина не пишется и вызов не падает.</summary>
        [Fact]
        public void ResumeOrHold_OnMoving_SetsHold()
        {
            var (commands, host, _) = Create();

            commands.ResumeOrHold(resume: false);

            Assert.True(host.CarrierHaltedValue);
        }

        /// <summary>Факт 6: носитель открылся в ожидании начальной позы — носитель держится
        /// на нуле с явной причиной «носитель открыт» в журнале (B7e).</summary>
        [Fact]
        public void HoldAtZero_InStartGate_Holds_AndReasonsJournal()
        {
            var (commands, host, _) = Create();
            var journal = host.JournalValue = StartJournal(host);
            host.StartGateValue = true;
            journal.BeginTick();

            var hold = commands.HoldAtZero(previewScreenOpen: false);

            Assert.True(hold);
            Assert.True(host.CarrierHaltedValue);
            journal.EndTick();
            Assert.Equal("носитель открыт", LastStateReason(journal));
            journal.Dispose();
        }

        /// <summary>Факт 7: применить шаг к носителю (C1c-2) — halted ставится по признаку паузы
        /// хода и возвращается зовущему.</summary>
        [Fact]
        public void ApplyStepToCarrier_SetsHaltedByPauseFlag()
        {
            var (commands, host, _) = Create();

            host.PausedValue = true;
            Assert.True(commands.ApplyStepToCarrier());
            Assert.True(host.CarrierHaltedValue);

            host.PausedValue = false;
            Assert.False(commands.ApplyStepToCarrier());
            Assert.False(host.CarrierHaltedValue);
        }
    }
}

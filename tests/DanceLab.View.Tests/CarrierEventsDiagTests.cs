// T112w-d (SW8): строка диагностики общего выхода MediaOpened (канал RestartDiag): ветки
// restore / hold / open, запрошенная позиция восстановления и позиция носителя. Заглушка
// StubCarrierEventsHost (CarrierEventsTests.cs) запоминает полный текст вызовов RestartDiag
// в DiagCalls; способ подачи событий — как в существующих тестах CarrierEventsTests.cs.

using System;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Факты трёх веток MediaOpened в диагностической строке (SW8): restore при
    /// восстановлении позиции, hold при удержании на нуле, open при обычном открытии;
    /// первый аргумент канала — прежний «музыка-открыта». Каждый факт проверяет и вызовы
    /// операций попытки по журналу заглушки (T112a1-c).</summary>
    public class CarrierEventsDiagTests
    {
        [Fact]
        public void MediaOpened_WithPendingRestore_ReportsRestoreBranch()
        {
            var host = new StubCarrierEventsHost { PendingRestoreValue = TimeSpan.FromSeconds(3.5) };
            var attempt = new StubCarrierAttempt();
            StaRunner.Run(() =>
            {
                host.SetupWpf();
                var events = new CarrierEvents(host, () => attempt);

                events.MediaOpened();

                var diag = Assert.Single(host.DiagCalls);
                Assert.StartsWith("музыка-открыта ", diag);
                Assert.Contains("ветка=restore", diag);
                Assert.Contains("pendingRestore=3.500", diag);
                Assert.Matches(@"pos=\d+\.\d{3}", diag);
                Assert.Null(host.PendingRestoreValue); // позиция восстановлена и обнулена
                Assert.Contains("ApplyStepToCarrier", attempt.Calls); // на ступени Play восстановление идёт через шаг автомата (C1c-2)
                Assert.DoesNotContain(attempt.Calls, call => call.StartsWith("ResumeOrHold", StringComparison.Ordinal)); // на Play операция вне-Play ветки не зовётся
            });
        }

        [Fact]
        public void MediaOpened_WithHoldAtZero_ReportsHoldBranch()
        {
            var host = new StubCarrierEventsHost { StageValue = Stage.PreGame };
            var attempt = new StubCarrierAttempt { HoldAtZeroReturnValue = true };
            StaRunner.Run(() =>
            {
                host.SetupWpf();
                var events = new CarrierEvents(host, () => attempt);

                events.MediaOpened();

                var diag = Assert.Single(host.DiagCalls);
                Assert.StartsWith("музыка-открыта ", diag);
                Assert.Contains("ветка=hold", diag);
                Assert.Contains("pendingRestore=нет", diag);
                Assert.Matches(@"pos=\d+\.\d{3}", diag);
                Assert.Contains("HoldAtZero False", attempt.Calls); // вне Play нулевое удержание зовётся; экран показа не открыт, причина false
                Assert.DoesNotContain("ApplyStepToCarrier", attempt.Calls); // шаг автомата на ступени Play не звался
                Assert.DoesNotContain(attempt.Calls, call => call.StartsWith("ResumeOrHold", StringComparison.Ordinal)); // restore-ветка не входила
            });
        }

        [Fact]
        public void MediaOpened_WithApplyStepHoldAtPlay_ReportsHoldBranch()
        {
            var host = new StubCarrierEventsHost { StageValue = Stage.Play };
            var attempt = new StubCarrierAttempt { ApplyStepToCarrierReturnValue = true };
            StaRunner.Run(() =>
            {
                host.SetupWpf();
                var events = new CarrierEvents(host, () => attempt);

                events.MediaOpened();

                var diag = Assert.Single(host.DiagCalls);
                Assert.StartsWith("музыка-открыта ", diag);
                Assert.Contains("ветка=hold", diag);
                Assert.Contains("pendingRestore=нет", diag);
                Assert.Matches(@"pos=\d+\.\d{3}", diag);
                Assert.Contains("ApplyStepToCarrier", attempt.Calls); // hold на ступени Play идёт через шаг автомата
                Assert.DoesNotContain(attempt.Calls, call => call.StartsWith("ResumeOrHold", StringComparison.Ordinal)); // restore-ветка не входила
                Assert.DoesNotContain(attempt.Calls, call => call.StartsWith("HoldAtZero", StringComparison.Ordinal)); // на Play HoldAtZero не зовётся
            });
        }

        [Fact]
        public void MediaOpened_WithoutRestoreOrHold_ReportsOpenBranch()
        {
            var host = new StubCarrierEventsHost();
            var attempt = new StubCarrierAttempt();
            StaRunner.Run(() =>
            {
                host.SetupWpf();
                var events = new CarrierEvents(host, () => attempt);

                events.MediaOpened();

                var diag = Assert.Single(host.DiagCalls);
                Assert.StartsWith("музыка-открыта ", diag);
                Assert.Contains("ветка=open", diag);
                Assert.Contains("pendingRestore=нет", diag);
                Assert.Matches(@"pos=\d+\.\d{3}", diag);
                Assert.DoesNotContain(attempt.Calls, call => call.StartsWith("HoldAtZero", StringComparison.Ordinal)); // на ступени Play решает шаг автомата
                Assert.Contains("ApplyStepToCarrier", attempt.Calls); // на ступени Play обработчик обязан позвать шаг автомата
                Assert.DoesNotContain(attempt.Calls, call => call.StartsWith("ResumeOrHold", StringComparison.Ordinal)); // restore-ветка не входила
            });
        }

        [Fact]
        public void MediaOpened_WithRestoreBeforePlay_CallsResumeOrHold()
        {
            var host = new StubCarrierEventsHost
            {
                PendingRestoreValue = TimeSpan.FromSeconds(3.5),
                StageValue = Stage.PreGame,
            };
            var attempt = new StubCarrierAttempt();
            StaRunner.Run(() =>
            {
                host.SetupWpf();
                var events = new CarrierEvents(host, () => attempt);

                events.MediaOpened();

                var diag = Assert.Single(host.DiagCalls);
                Assert.StartsWith("музыка-открыта ", diag);
                Assert.Contains("ветка=restore", diag);
                Assert.Contains("pendingRestore=3.500", diag);
                Assert.Matches(@"pos=\d+\.\d{3}", diag);
                Assert.Null(host.PendingRestoreValue); // позиция восстановлена и обнулена
                Assert.Contains("ResumeOrHold False", attempt.Calls); // вне ступени Play восстановление идёт через ResumeOrHold
                Assert.DoesNotContain("ApplyStepToCarrier", attempt.Calls); // восстановление вне Play идёт без шага автомата
                Assert.DoesNotContain("ResumeOrHold True", attempt.Calls); // причина «смена ракурса» не ставилась
            });
        }

        [Fact]
        public void MediaOpened_WithRestoreBeforePlayAndResume_CallsResumeOrHoldWithTrue()
        {
            var host = new StubCarrierEventsHost
            {
                PendingRestoreValue = TimeSpan.FromSeconds(3.5),
                PendingResumeValue = true,
                StageValue = Stage.PreGame,
            };
            var attempt = new StubCarrierAttempt();
            StaRunner.Run(() =>
            {
                host.SetupWpf();
                var events = new CarrierEvents(host, () => attempt);

                events.MediaOpened();

                var diag = Assert.Single(host.DiagCalls);
                Assert.StartsWith("музыка-открыта ", diag);
                Assert.Contains("ветка=restore", diag);
                Assert.Contains("pendingRestore=3.500", diag);
                Assert.Matches(@"pos=\d+\.\d{3}", diag);
                Assert.Null(host.PendingRestoreValue); // позиция восстановлена и обнулена
                Assert.False(host.PendingResumeValue); // флаг возобновления сброшен (tools/player/Features/CarrierEvents.cs:58)
                Assert.Contains("ResumeOrHold True", attempt.Calls); // причина «смена ракурса» активна: носитель пускается после восстановления
                Assert.DoesNotContain("ResumeOrHold False", attempt.Calls);
                Assert.DoesNotContain("ApplyStepToCarrier", attempt.Calls); // вне Play шаг автомата не зовётся
            });
        }
    }
}

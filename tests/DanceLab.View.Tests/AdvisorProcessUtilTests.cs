// T111f8sd1: тесты операций над процессом AdvisorProcessUtil (вынесены из AdvisorClient.cs):
// SafeId и SafeExitCode не падают на незапущенном процессе, DisposeQuietly безопасен для
// null и незапущенного процесса, TryKill на незапущенном процессе уходит в debugLog.
// Без сети, без окна и без реальных процессов.

using System.Collections.Generic;
using System.Diagnostics;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Операции над процессом AdvisorProcessUtil (T111f8sd1): безопасное поведение
    /// на незапущенном Process и на null.</summary>
    public class AdvisorProcessUtilTests
    {
        [Fact]
        public void SafeId_UnstartedProcess_ReturnsZero()
        {
            using var process = new Process();
            Assert.Equal(0, AdvisorProcessUtil.SafeId(process));
        }

        [Fact]
        public void SafeExitCode_UnstartedProcess_ReturnsMinusOne()
        {
            using var process = new Process();
            Assert.Equal(-1, AdvisorProcessUtil.SafeExitCode(process));
        }

        [Fact]
        public void DisposeQuietly_NullProcess_DoesNotThrow()
        {
            Assert.Null(Record.Exception(() => AdvisorProcessUtil.DisposeQuietly(null)));
        }

        [Fact]
        public void DisposeQuietly_UnstartedProcess_DoesNotThrow()
        {
            using var process = new Process();
            Assert.Null(Record.Exception(() => AdvisorProcessUtil.DisposeQuietly(process)));
        }

        [Fact]
        public void TryKill_UnstartedProcess_ReportsToDebugLog()
        {
            var log = new List<string>();
            using var process = new Process();
            AdvisorProcessUtil.TryKill(process, log.Add);
            Assert.Contains(log, message => message.StartsWith("advisor: остановка llama-server"));
        }
    }
}

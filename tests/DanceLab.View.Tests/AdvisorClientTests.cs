// T111f8sd1: тесты фасада AdvisorClient после дробления: публичная поверхность прежняя.
// Модель не установлена (пути не существуют): Installed false, AskAsync даёт Ok false
// с причиной, Open ничего не делает, StopNow не меняет статус и не пишет в лог.
// Без сети и без окна.

using System.Collections.Generic;
using System.Threading.Tasks;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Фасад AdvisorClient (T111f8sd1): поведение на машине без модели —
    /// прежние ответы и отсутствие побочных эффектов.</summary>
    public class AdvisorClientTests
    {
        private static AdvisorClient CreateClient(List<string> log)
        {
            return new AdvisorClient(@"C:\nonexistent-advisor-root", log.Add);
        }

        [Fact]
        public void FreshClient_NotInstalled_StatusNotInstalled()
        {
            var log = new List<string>();
            using var client = CreateClient(log);
            Assert.False(client.Installed);
            Assert.Equal(AdvisorStatus.NotInstalled, client.Status);
        }

        [Fact]
        public async Task AskAsync_NotInstalled_FailsWithReason()
        {
            var log = new List<string>();
            using var client = CreateClient(log);
            var answer = await client.AskAsync("система", "пользователь");
            Assert.False(answer.Ok);
            Assert.Equal(string.Empty, answer.Text);
            Assert.Equal("Модель не установлена.", answer.Reason);
        }

        [Fact]
        public void Open_NotInstalled_DoesNothing()
        {
            var log = new List<string>();
            using var client = CreateClient(log);
            client.Open();
            Assert.Empty(log);
            Assert.Equal(AdvisorStatus.NotInstalled, client.Status);
        }

        [Fact]
        public void StopNow_FreshClient_NoLogAndStatusUnchanged()
        {
            var log = new List<string>();
            using var client = CreateClient(log);
            client.StopNow();
            Assert.Empty(log);
            Assert.Equal(AdvisorStatus.NotInstalled, client.Status);
        }
    }
}

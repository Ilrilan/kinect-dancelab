// T111f8sd1: тесты запуска AdvisorServer (вынесен из AdvisorClient.cs): чужой готовый
// сервер на порту делает StartAsync успешным без своего процесса, отсутствие файла
// llama-server даёт Failed, флаг stopping отменяет запуск до старта процесса, исходное
// состояние пустое. Без сети, без окна и без реальных процессов: транспорт подменён
// AdvisorHttpStubHandler, путь к llama-server не существует.

using System.Collections.Generic;
using System.Threading.Tasks;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Запуск AdvisorServer (T111f8sd1): внешняя готовность, отказ по отсутствию
    /// файла, guard по stopping, исходное состояние.</summary>
    public class AdvisorServerTests
    {
        private const string AnswerJson = "{\"choices\":[{\"message\":{\"content\":\"ок\"}}]}";

        private static AdvisorServer CreateServer(int healthCode, List<string> log, List<AdvisorStatus> statuses)
        {
            var http = AdvisorHttpTestFactory.Create(healthCode, AnswerJson, false, log.Add);
            return new AdvisorServer(
                @"C:\nonexistent-advisor-root",
                @"C:\nonexistent-advisor-root\models\qwen.gguf",
                @"C:\nonexistent-advisor-root\llama-server.exe",
                new object(), log.Add, http, statuses.Add, () => false);
        }

        [Fact]
        public async Task StartAsync_ForeignServerReady_ReturnsTrueWithoutOwnProcess()
        {
            var log = new List<string>();
            var statuses = new List<AdvisorStatus>();
            var server = CreateServer(200, log, statuses);
            Assert.True(await server.StartAsync());
            Assert.Equal(new[] { AdvisorStatus.Loading, AdvisorStatus.Ready }, statuses);
            Assert.True(server.externalProcess);
            Assert.Null(server.process);
        }

        [Fact]
        public async Task StartAsync_MissingServerFile_SetsFailedAndReturnsFalse()
        {
            var log = new List<string>();
            var statuses = new List<AdvisorStatus>();
            var server = CreateServer(404, log, statuses);
            Assert.False(await server.StartAsync());
            Assert.Equal(new[] { AdvisorStatus.Loading, AdvisorStatus.Failed }, statuses);
            Assert.Null(server.process);
            Assert.Contains(log, message => message.Contains("запуск llama-server не удался"));
        }

        [Fact]
        public async Task StartAsync_AfterStoppingFlag_ReturnsFalseWithoutSpawn()
        {
            var log = new List<string>();
            var statuses = new List<AdvisorStatus>();
            var server = CreateServer(404, log, statuses);
            server.stopping = true;
            Assert.False(await server.StartAsync());
            Assert.Equal(new[] { AdvisorStatus.Loading }, statuses);
            Assert.DoesNotContain(log, message => message.Contains("запуск llama-server"));
        }

        [Fact]
        public void FreshServer_HasNoProcessAndNoStatuses()
        {
            var log = new List<string>();
            var statuses = new List<AdvisorStatus>();
            var server = CreateServer(200, log, statuses);
            Assert.Null(server.process);
            Assert.False(server.externalProcess);
            Assert.False(server.stopping);
            Assert.Empty(statuses);
        }
    }
}

// T111f8sd1: тесты HTTP-транспорта советника AdvisorHttp (вынесен из AdvisorClient.cs):
// порт и адреса прежние, POST /v1/chat/completions собирает messages и лимиты, ответ
// берётся из choices[0].message.content, /health считает готовым по коду 200, Dispose
// безопасен дважды. Без сети и без окна: транспорт подменяется фабрикой
// AdvisorHttpTestFactory (заглушка и фабрика лежат в tests/DanceLab.View.Tests,
// ссылка System.Net.Http в тестовом проекте есть, задача T111f8sg1).

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Транспорт AdvisorHttp (T111f8sd1): адреса, тело запроса, разбор ответа,
    /// готовность по /health, идемпотентный Dispose. Транспорт подменён заглушкой.</summary>
    public class AdvisorHttpTests
    {
        private const string AnswerJson = "{\"choices\":[{\"message\":{\"content\":\"ответ модели\"}}]}";

        [Fact]
        public void Port_Is18790()
        {
            Assert.Equal(18790, AdvisorHttp.Port);
        }

        [Fact]
        public void HealthUrl_IsLocalHealthEndpoint()
        {
            Assert.Equal("http://127.0.0.1:18790/health", AdvisorHttp.HealthUrl);
        }

        [Fact]
        public void CompletionsUrl_IsChatCompletionsEndpoint()
        {
            Assert.Equal("http://127.0.0.1:18790/v1/chat/completions", AdvisorHttp.CompletionsUrl);
        }

        [Fact]
        public async Task PostChatAsync_ReturnsChoiceContent()
        {
            var log = new List<string>();
            using var http = AdvisorHttpTestFactory.Create(200, AnswerJson, false, log.Add);
            Assert.Equal("ответ модели", await http.PostChatAsync("система", "пользователь", 120, TimeSpan.FromSeconds(10)));
        }

        [Fact]
        public async Task PostChatAsync_SendsSystemAndUserWithLimits()
        {
            var log = new List<string>();
            string? body = null;
            using var http = AdvisorHttpTestFactory.Create(200, AnswerJson, false, log.Add, captured => body = captured);
            await http.PostChatAsync("система", "пользователь", 120, TimeSpan.FromSeconds(10));
            Assert.NotNull(body);
            Assert.Contains("\"role\":\"system\"", body!);
            Assert.Contains("\"role\":\"user\"", body!);
            Assert.Contains("\"max_tokens\":120", body!);
            Assert.Contains("\"stream\":false", body!);
        }

        [Fact]
        public async Task HealthOkAsync_TrueOn200()
        {
            var log = new List<string>();
            using var http = AdvisorHttpTestFactory.Create(200, AnswerJson, false, log.Add);
            Assert.True(await http.HealthOkAsync(TimeSpan.FromSeconds(5)));
        }

        [Fact]
        public async Task HealthOkAsync_FalseOnOtherCodeOrSendFailure()
        {
            var log = new List<string>();
            using var http = AdvisorHttpTestFactory.Create(500, AnswerJson, false, log.Add);
            Assert.False(await http.HealthOkAsync(TimeSpan.FromSeconds(5)));

            var failingLog = new List<string>();
            using var failingHttp = AdvisorHttpTestFactory.Create(200, AnswerJson, true, failingLog.Add);
            Assert.False(await failingHttp.HealthOkAsync(TimeSpan.FromSeconds(5)));
        }

        [Fact]
        public void Dispose_TwiceDoesNotThrow()
        {
            var log = new List<string>();
            var http = AdvisorHttpTestFactory.Create(200, AnswerJson, false, log.Add);
            http.Dispose();
            Assert.Null(Record.Exception(http.Dispose));
        }
    }
}

// T111f8sd1: подменный транспорт для безоконных тестов AdvisorHttp/AdvisorServer в
// DanceLab.View.Tests. Живёт в player_trial, потому что в тестовом проекте нет ссылки
// System.Net.Http (менять csproj тестов бриф запрещает): типы, производные от
// HttpMessageHandler, из тестов не видны. Продакшн-код заглушку не использует.

using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PlayerTrial
{
    /// <summary>Заглушка транспорта AdvisorHttp: код ответа на GET (/health), тело ответа
    /// на POST (/v1/chat/completions), необязательный сбой отправки; последнее тело POST
    /// сохраняется и передаётся в колбэк onPostBody. Создаётся только фабрикой
    /// AdvisorHttpTestFactory: из тестового проекта типы над System.Net.Http не видны.</summary>
    internal sealed class AdvisorHttpStubHandler : HttpMessageHandler
    {
        private readonly int healthCode;
        private readonly string postBody;
        private readonly bool failOnSend;
        private readonly Action<string>? onPostBody;

        public AdvisorHttpStubHandler(int healthCode, string postBody, bool failOnSend = false, Action<string>? onPostBody = null)
        {
            this.healthCode = healthCode;
            this.postBody = postBody;
            this.failOnSend = failOnSend;
            this.onPostBody = onPostBody;
        }

        /// <summary>Тело последнего POST-запроса; POST ещё не был — null.</summary>
        internal string? LastRequestBody { get; private set; }

        /// <summary>Сколько GET-запросов (/health) ушло через заглушку.</summary>
        internal int HealthRequests { get; private set; }

        /// <summary>Создаёт AdvisorHttp на этой заглушке.</summary>
        internal AdvisorHttp CreateHttp(Action<string> debugLog)
        {
            return new AdvisorHttp(this, debugLog);
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (failOnSend)
            {
                throw new InvalidOperationException("advisor stub: сбой отправки");
            }

            if (request.Method == HttpMethod.Get)
            {
                HealthRequests++;
                return Task.FromResult(new HttpResponseMessage((HttpStatusCode)healthCode));
            }

            LastRequestBody = request.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            onPostBody?.Invoke(LastRequestBody);
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(postBody, Encoding.UTF8, "application/json"),
            };
            return Task.FromResult(response);
        }
    }
}

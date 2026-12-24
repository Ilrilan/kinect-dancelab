// T111f8sd1: HTTP-транспорт советника вынесен из AdvisorClient.cs (правило размеров файлов):
// запрос /v1/chat/completions, проверка /health и разогрев после готовности. Код перенесён
// слово в слово; порт, URL и лимиты прежние (пересмотр по живой проверке T103d1).

using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>
    /// Транспорт к llama-server (specs/player/trial-history.md, раздел 5): POST
    /// /v1/chat/completions без потока (лимит передаётся вызовом: ответы 45 секунд, разогрев
    /// 30 секунд), GET /health для проверки готовности, разогревающий запрос фоном сразу
    /// после готовности.
    /// </summary>
    internal sealed class AdvisorHttp : IDisposable
    {
        internal const int Port = 18790;
        internal static readonly string HealthUrl = "http://127.0.0.1:" + Port + "/health";
        internal static readonly string CompletionsUrl = "http://127.0.0.1:" + Port + "/v1/chat/completions";
        private static readonly TimeSpan WarmupLimit = TimeSpan.FromSeconds(30);
        private const string WarmupUserPrompt = "Разогрев. Ответь одним словом.";
        private const int WarmupMaxTokens = 8;

        private readonly HttpClient http;
        private readonly Action<string> debugLog;

        public AdvisorHttp(Action<string> debugLog)
            : this(new HttpClientHandler { UseProxy = false }, debugLog)
        {
            // Отключение Expect: 100-continue оставлено как безвредная настройка: llama-server этот
            // заголовок не нужен. Причиной зависаний POST он не был — гипотеза не подтвердилась
            // (T103d1): сервер не обрабатывал запросы, пока его вывод не перенаправлен и не сливается
            // непрерывно; перенаправление вывода в AdvisorServer.SpawnServer — настоящий фикс.
            ServicePointManager.FindServicePoint(new Uri("http://127.0.0.1:" + Port)).Expect100Continue = false;
        }

        /// <summary>Вход для тестов: подменный обработчик транспорта, без сети и без процесса.</summary>
        internal AdvisorHttp(HttpMessageHandler handler, Action<string> debugLog)
        {
            http = new HttpClient(handler);
            this.debugLog = debugLog;
        }

        /// <summary>Разогрев запускается фоном сразу после готовности сервера.</summary>
        public void SendWarmup()
        {
            _ = SendWarmupAsync();
        }

        /// <summary>Разогрев: тот же системный образец, «Разогрев. Ответь одним словом.», max_tokens 8, лимит 30 секунд; не ответил — идём дальше.</summary>
        private async Task SendWarmupAsync()
        {
            try
            {
                var text = await PostChatAsync(AdvisorPrompts.SystemPrompt, WarmupUserPrompt, WarmupMaxTokens, WarmupLimit)
                        .ConfigureAwait(false);
                debugLog("advisor: разогрев завершён (" + text.Length + " знаков)");
            }
            catch (OperationCanceledException)
            {
                debugLog("advisor: разогрев не ответил за " + (int)WarmupLimit.TotalSeconds + " секунд, идём дальше");
            }
            catch (Exception ex)
            {
                debugLog("advisor: разогрев не удался, идём дальше: " + ex.Message);
            }
        }

        /// <summary>Запрос /v1/chat/completions без потока; ответ — choices[0].message.content; лимит передаётся вызовом (ответы 45 секунд, разогрев 30).</summary>
        public async Task<string> PostChatAsync(string systemPrompt, string userPrompt, int maxTokens, TimeSpan limit)
        {
            var body = JsonSerializer.Serialize(new
            {
                messages = new object[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userPrompt },
                },
                max_tokens = maxTokens,
                temperature = 0.7,
                top_p = 0.8,
                top_k = 20,
                stream = false,
            });
            using (var content = new StringContent(body, Encoding.UTF8, "application/json"))
            using (var cts = new CancellationTokenSource(limit))
            using (var response = await http.PostAsync(CompletionsUrl, content, cts.Token).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                using (var doc = JsonDocument.Parse(json))
                {
                    return doc.RootElement.GetProperty("choices")[0]
                            .GetProperty("message").GetProperty("content").GetString() ?? "";
                }
            }
        }

        /// <summary>GET /health с кодом 200 — сервер готов; сбой, таймаут или другой код — ложь.</summary>
        public async Task<bool> HealthOkAsync(TimeSpan timeout)
        {
            try
            {
                using (var cts = new CancellationTokenSource(timeout))
                using (var response = await http.GetAsync(HealthUrl, cts.Token).ConfigureAwait(false))
                {
                    return response.StatusCode == HttpStatusCode.OK;
                }
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            try
            {
                http.Dispose();
            }
            catch
            {
                // HttpClient уже мёртв — не важно
            }
        }
    }
}

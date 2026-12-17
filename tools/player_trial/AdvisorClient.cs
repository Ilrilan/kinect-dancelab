using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Состояние локальной модели для советов (specs/player/trial-history.md, раздел 5).</summary>
    internal enum AdvisorStatus
    {
        /// <summary>Файлов модели нет, или модель сейчас остановлена.</summary>
        NotInstalled,

        /// <summary>Процесс запущен, /health ещё не ответил 200.</summary>
        Loading,

        /// <summary>Сервер готов, можно слать запросы.</summary>
        Ready,

        /// <summary>Запуск не удался или процесс умер сам; повторный Open начинает заново.</summary>
        Failed,
    }

    /// <summary>Ответ модели на запрос совета (раздел 5): текст или причина неудачи.</summary>
    internal sealed class AdvisorAnswer
    {
        public AdvisorAnswer(string text, bool ok, string reason)
        {
            Text = text ?? "";
            Ok = ok;
            Reason = reason ?? "";
        }

        /// <summary>Текст ответа модели; ответа нет — пустая строка.</summary>
        public string Text { get; }

        /// <summary>true — ответ получен, можно проверять и показывать.</summary>
        public bool Ok { get; }

        /// <summary>Почему ответа нет; ответ получен — пустая строка.</summary>
        public string Reason { get; }
    }

    /// <summary>
    /// Локальная модель для совета по тренировкам (specs/player/trial-history.md, раздел 5, S9-S10):
    /// запуск и остановка llama-server.exe на порту 18790, готовность по /health (опрос раз в
    /// полсекунды, лимит 90 секунд), разогревающий запрос сразу после готовности, запрос
    /// /v1/chat/completions с лимитом 45 секунд (пересмотрено по живой проверке T103d1:
    /// первый настоящий ответ на этой машине 33-40 секунд, лимит 30 не выполнялся).
    /// Открытие раздела — Open, закрытие — Close (выгрузка через пять минут одноразовым таймером),
    /// немедленная остановка — StopNow. Все ожидания асинхронные; исключения наружу не выходят;
    /// останавливается только свой процесс.
    /// </summary>
    internal sealed class AdvisorClient : IDisposable
    {
        private const int Port = 18790;
        private static readonly string HealthUrl = "http://127.0.0.1:" + Port + "/health";
        private static readonly string CompletionsUrl = "http://127.0.0.1:" + Port + "/v1/chat/completions";
        private static readonly TimeSpan HealthPollInterval = TimeSpan.FromMilliseconds(500);
        private static readonly TimeSpan ReadyLimit = TimeSpan.FromSeconds(90);
        private static readonly TimeSpan RequestLimit = TimeSpan.FromSeconds(45);
        private static readonly TimeSpan WarmupLimit = TimeSpan.FromSeconds(30);
        private static readonly TimeSpan UnloadDelay = TimeSpan.FromMinutes(5);
        private static readonly string ModelRelPath = Path.Combine(
                "data", "models", "qwen3-4b-instruct-2507-q4km", "Qwen_Qwen3-4B-Instruct-2507-Q4_K_M.gguf");
        private static readonly string ServerRelPath = Path.Combine("data", "models", "llama-server", "llama-server.exe");
        private const string WarmupUserPrompt = "Разогрев. Ответь одним словом.";
        private const int WarmupMaxTokens = 8;
        private const int MaxTokens = 120;

        private readonly string repoRoot;
        private readonly Action<string> debugLog;
        private readonly object sync = new object();
        private readonly HttpClient http;
        private readonly Dispatcher dispatcher;
        private readonly string modelPath;
        private readonly string serverPath;

        private Task<bool>? readinessTask;
        private Process? process;
        private bool externalProcess;
        private bool stopping;
        private DispatcherTimer? unloadTimer;
        private bool disposed;

        public AdvisorClient(string repoRoot, Action<string> debugLog)
        {
            this.repoRoot = repoRoot;
            this.debugLog = debugLog;
            dispatcher = Dispatcher.CurrentDispatcher;
            modelPath = Path.Combine(repoRoot, ModelRelPath);
            serverPath = Path.Combine(repoRoot, ServerRelPath);
            http = new HttpClient(new HttpClientHandler { UseProxy = false });
            // Отключение Expect: 100-continue оставлено как безвредная настройка: llama-server этот
            // заголовок не нужен. Причиной зависаний POST он не был — гипотеза не подтвердилась
            // (T103d1): сервер не обрабатывал запросы, пока его вывод не перенаправлен и не сливается
            // непрерывно; перенаправление ниже и есть настоящий фикс.
            ServicePointManager.FindServicePoint(new Uri("http://127.0.0.1:" + Port)).Expect100Continue = false;
            Installed = File.Exists(modelPath) && File.Exists(serverPath);
        }

        /// <summary>Модель установлена: существуют оба файла — модель и llama-server.exe.</summary>
        public bool Installed { get; }

        /// <summary>Событие смены статуса; вызывается в потоке интерфейса (Dispatcher).</summary>
        public event Action? StatusChanged;

        /// <summary>Текущее состояние модели.</summary>
        public AdvisorStatus Status { get; private set; } = AdvisorStatus.NotInstalled;

        /// <summary>
        /// Раздел «Что потренировать дальше» открыт: отменяет отложенную выгрузку; если процесс ещё
        /// не запущен — запускает llama-server и ждёт готовности. Повторный вызов ничего не ломает.
        /// </summary>
        public void Open()
        {
            if (disposed || !Installed)
            {
                return;
            }

            RunOnDispatcher(CancelUnloadTimer);
            Process? leftover;
            lock (sync)
            {
                if (Status == AdvisorStatus.Loading || Status == AdvisorStatus.Ready)
                {
                    return;
                }

                if (readinessTask != null && !readinessTask.IsCompleted)
                {
                    return;
                }

                externalProcess = false;
                stopping = false;
                leftover = process;
                process = null;
                readinessTask = StartFlowAsync();
            }

            DisposeQuietly(leftover); // мёртвый процесс прошлого запуска, если был
        }

        /// <summary>Раздел закрыт: одноразовый таймер на пять минут, по нему модель останавливается.</summary>
        public void Close()
        {
            if (disposed || !Installed)
            {
                return;
            }

            if (Status != AdvisorStatus.Loading && Status != AdvisorStatus.Ready)
            {
                return;
            }

            debugLog("advisor: раздел закрыт, выгрузка через " + (int)UnloadDelay.TotalMinutes + " минут");
            RunOnDispatcher(StartUnloadTimer);
        }

        /// <summary>Немедленная остановка модели (закрытие окна); останавливает только свой процесс.</summary>
        public void StopNow()
        {
            if (disposed)
            {
                return;
            }

            StopNowCore();
        }

        /// <summary>
        /// Запрос к модели (раздел 5): ждёт готовности, шлёт /v1/chat/completions (messages,
        /// max_tokens 120, temperature 0.7, top_p 0.8, top_k 20, без потока) с лимитом 45 секунд
        /// с момента отправки — оба значения пересмотрены по живой проверке T103d1: годные ответы
        /// укладываются в 62-97 токенов, лимит 200 позволял модели писать вдвое дольше и не
        /// укладываться в лимит времени. Любая неудача — Ok false с причиной в Reason; исключений
        /// наружу нет.
        /// </summary>
        public async Task<AdvisorAnswer> AskAsync(string systemPrompt, string userPrompt)
        {
            try
            {
                if (disposed)
                {
                    return Fail("Клиент модели закрыт.");
                }

                if (!Installed)
                {
                    return Fail("Модель не установлена.");
                }

                Task<bool> ready;
                lock (sync)
                {
                    if (Status == AdvisorStatus.Ready)
                    {
                        ready = Task.FromResult(true);
                    }
                    else if (Status == AdvisorStatus.Loading && readinessTask != null)
                    {
                        ready = readinessTask;
                    }
                    else
                    {
                        return Fail("Модель не запущена.");
                    }
                }

                if (!await ready.ConfigureAwait(false) || Status != AdvisorStatus.Ready)
                {
                    return Fail("Модель не готова (запуск не удался).");
                }

                var text = await PostChatAsync(systemPrompt, userPrompt, MaxTokens, RequestLimit).ConfigureAwait(false);
                return new AdvisorAnswer(text, true, "");
            }
            catch (OperationCanceledException)
            {
                return Fail("Модель не ответила за " + (int)RequestLimit.TotalSeconds + " секунд.");
            }
            catch (Exception ex)
            {
                return Fail("Запрос к модели не удался: " + ex.Message);
            }
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            StopNowCore();
            try
            {
                http.Dispose();
            }
            catch
            {
                // HttpClient уже мёртв — не важно
            }
        }

        /// <summary>
        /// Запуск и ожидание готовности. Сначала проверка порта: если там уже отвечает /health с
        /// кодом 200 — модель работает (чужой процесс), свой не запускается и не останавливается.
        /// Иначе запускается свой llama-server и /health опрашивается раз в полсекунды; лимит —
        /// 90 секунд, не дождались — статус Failed и свой процесс останавливается. Сразу после
        /// готовности уходит разогревающий запрос. Процесс умер сам — статус Failed.
        /// </summary>
        private async Task<bool> StartFlowAsync()
        {
            SetStatus(AdvisorStatus.Loading);
            try
            {
                if (await HealthOkAsync(TimeSpan.FromSeconds(2)).ConfigureAwait(false))
                {
                    lock (sync)
                    {
                        externalProcess = true;
                    }

                    debugLog("advisor: на порту " + Port + " уже работает llama-server, свой процесс не запускаем");
                    MarkReady();
                    return true;
                }

                if (disposed || stopping)
                {
                    return false;
                }

                var threads = Math.Max(4, Environment.ProcessorCount / 2);
                var psi = new ProcessStartInfo
                {
                    FileName = serverPath,
                    Arguments = "-m \"" + modelPath + "\" --jinja -c 2048 -t " + threads + " --port " + Port,
                    WorkingDirectory = Path.GetDirectoryName(serverPath) ?? repoRoot,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    // вывод сервера обязательно сливать: у окна нет консоли, без перенаправления
                    // у ребёнка невалидные stdout/stderr, и слот генерации вязнет в записи лога
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };

                Process? started;
                try
                {
                    started = Process.Start(psi);
                }
                catch (Exception ex)
                {
                    debugLog("advisor: запуск llama-server не удался: " + ex.Message);
                    SetStatus(AdvisorStatus.Failed);
                    return false;
                }

                if (started == null)
                {
                    debugLog("advisor: запуск llama-server не удался: Process.Start вернул null");
                    SetStatus(AdvisorStatus.Failed);
                    return false;
                }

                started.OutputDataReceived += OnServerOutput;
                started.ErrorDataReceived += OnServerOutput;
                started.BeginOutputReadLine();
                started.BeginErrorReadLine();

                lock (sync)
                {
                    if (stopping || disposed)
                    {
                        // пока запускали, модель уже остановили: гасим сразу и выходим без статуса
                        TryKill(started);
                        DisposeQuietly(started);
                        return false;
                    }

                    process = started;
                    started.EnableRaisingEvents = true;
                    started.Exited += OnProcessExited;
                }

                debugLog("advisor: llama-server запущен (pid " + SafeId(started) + ", потоков " + threads + "), жду /health");
                var deadline = DateTime.UtcNow + ReadyLimit;
                while (DateTime.UtcNow < deadline)
                {
                    await Task.Delay(HealthPollInterval).ConfigureAwait(false);
                    bool gone;
                    lock (sync)
                    {
                        gone = stopping || process != started;
                    }

                    if (gone || disposed)
                    {
                        return false; // остановкой владеет StopNow/Dispose, ничего не делаем
                    }

                    if (started.HasExited)
                    {
                        // порт мог занять чужой сервер между проверками
                        if (await HealthOkAsync(TimeSpan.FromSeconds(2)).ConfigureAwait(false))
                        {
                            lock (sync)
                            {
                                externalProcess = true;
                            }

                            debugLog("advisor: порт занят чужим llama-server, свой процесс завершился");
                            MarkReady();
                            DisposeQuietly(started);
                            return true;
                        }

                        debugLog("advisor: llama-server завершился при запуске (код " + SafeExitCode(started) + ")");
                        SetStatus(AdvisorStatus.Failed);
                        DisposeQuietly(started);
                        return false;
                    }

                    if (await HealthOkAsync(TimeSpan.FromSeconds(1)).ConfigureAwait(false))
                    {
                        debugLog("advisor: llama-server готов");
                        MarkReady();
                        return true;
                    }
                }

                debugLog("advisor: llama-server не ответил за " + (int)ReadyLimit.TotalSeconds + " секунд");
                SetStatus(AdvisorStatus.Failed);
                lock (sync)
                {
                    if (process == started)
                    {
                        process = null;
                    }
                }

                TryKill(started);
                DisposeQuietly(started);
                return false;
            }
            catch (Exception ex)
            {
                debugLog("advisor: сбой запуска модели: " + ex.Message);
                SetStatus(AdvisorStatus.Failed);
                return false;
            }
        }

        /// <summary>Разогревающий запрос сразу после готовности: впитывает первый медленный ответ; результат не показывается и не проверяется.</summary>
        private void MarkReady()
        {
            SetStatus(AdvisorStatus.Ready);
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
        private async Task<string> PostChatAsync(string systemPrompt, string userPrompt, int maxTokens, TimeSpan limit)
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
        private async Task<bool> HealthOkAsync(TimeSpan timeout)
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

        /// <summary>Слив вывода llama-server без сохранения: сотни строк лога на старте, в отладку не пишем.</summary>
        private static void OnServerOutput(object? sender, DataReceivedEventArgs e)
        {
        }

        private void OnProcessExited(object? sender, EventArgs e)
        {
            lock (sync)
            {
                if (stopping || externalProcess || process == null || !ReferenceEquals(process, sender))
                {
                    return; // остановили сами, чужой процесс или запуск уже разобрал этот выход
                }
            }

            debugLog("advisor: процесс llama-server завершился сам (pid " + SafeId((Process)sender!) + ")");
            SetStatus(AdvisorStatus.Failed);
        }

        private void StopNowCore()
        {
            RunOnDispatcher(CancelUnloadTimer);
            Process? mine;
            lock (sync)
            {
                stopping = true;
                mine = process;
                process = null;
            }

            if (mine != null)
            {
                debugLog("advisor: останавливаю свой llama-server (pid " + SafeId(mine) + ")");
                TryKill(mine);
                DisposeQuietly(mine);
            }

            SetStatus(AdvisorStatus.NotInstalled);
        }

        private void SetStatus(AdvisorStatus value)
        {
            lock (sync)
            {
                if (disposed && value != AdvisorStatus.NotInstalled)
                {
                    return;
                }

                if (Status == value)
                {
                    return;
                }

                Status = value;
            }

            debugLog("advisor: статус -> " + value);
            var handler = StatusChanged;
            if (handler == null)
            {
                return;
            }

            if (dispatcher.CheckAccess())
            {
                handler();
            }
            else
            {
                dispatcher.InvokeAsync(handler); // смена статуса из фона — в поток интерфейса
            }
        }

        private void RunOnDispatcher(Action action)
        {
            if (dispatcher.CheckAccess())
            {
                action();
            }
            else
            {
                dispatcher.InvokeAsync(action);
            }
        }

        private void StartUnloadTimer()
        {
            if (unloadTimer == null)
            {
                unloadTimer = new DispatcherTimer { Interval = UnloadDelay };
                unloadTimer.Tick += OnUnloadTimerTick;
            }

            unloadTimer.Stop(); // одноразовый таймер: повторное закрытие раздела сбрасывает отсчёт
            unloadTimer.Start();
        }

        private void CancelUnloadTimer()
        {
            if (unloadTimer != null)
            {
                unloadTimer.Stop();
            }
        }

        private void OnUnloadTimerTick(object? sender, EventArgs e)
        {
            CancelUnloadTimer(); // одноразовый
            debugLog("advisor: прошло " + (int)UnloadDelay.TotalMinutes + " минут после закрытия раздела, останавливаю модель");
            StopNowCore();
        }

        private static AdvisorAnswer Fail(string reason)
        {
            return new AdvisorAnswer("", false, reason);
        }

        private static int SafeId(Process p)
        {
            try
            {
                return p.Id;
            }
            catch
            {
                return 0;
            }
        }

        private static int SafeExitCode(Process p)
        {
            try
            {
                return p.ExitCode;
            }
            catch
            {
                return -1;
            }
        }

        private static void DisposeQuietly(Process? p)
        {
            if (p == null)
            {
                return;
            }

            try
            {
                p.Dispose();
            }
            catch
            {
                // процесс уже разобран — не важно
            }
        }

        private void TryKill(Process p)
        {
            try
            {
                if (!p.HasExited)
                {
                    p.Kill();
                }

                // teardown 2,5 ГБ mmap на загруженной машине занимает больше пяти секунд
                if (!p.WaitForExit(15000))
                {
                    debugLog("advisor: llama-server не завершился за 15 секунд после Kill");
                }
            }
            catch (Exception ex)
            {
                debugLog("advisor: остановка llama-server: " + ex.Message);
            }
        }
    }
}

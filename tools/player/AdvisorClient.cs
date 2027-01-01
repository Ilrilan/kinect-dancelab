// T111f8sd1: AdvisorClient после дробления — фасад локальной модели с прежней публичной
// поверхностью (Open, Close, StopNow, AskAsync, Dispose, Installed, Status, StatusChanged).
// Вынесено: HTTP-транспорт в AdvisorHttp, процесс llama-server в AdvisorServer, статус
// в AdvisorStatusChannel, таймер выгрузки в AdvisorUnloadTimer, операции над процессом
// в AdvisorProcessUtil, перечисление и ответ в AdvisorStatus/AdvisorAnswer.

using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace DanceLab.Player
{
    /// <summary>
    /// Локальная модель для совета по тренировкам (specs/player/history.md, раздел 5, S9-S10):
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
        private static readonly string ModelRelPath = Path.Combine(
                "data", "models", "qwen3-4b-instruct-2507-q4km", "Qwen_Qwen3-4B-Instruct-2507-Q4_K_M.gguf");
        private static readonly string ServerRelPath = Path.Combine("data", "models", "llama-server", "llama-server.exe");
        private static readonly TimeSpan RequestLimit = TimeSpan.FromSeconds(45);
        private static readonly TimeSpan UnloadDelay = TimeSpan.FromMinutes(5);
        private const int MaxTokens = 120;

        private readonly Action<string> debugLog;
        private readonly object sync = new object();
        private readonly AdvisorHttp http;
        private readonly AdvisorServer server;
        private readonly AdvisorStatusChannel status;
        private readonly AdvisorUnloadTimer unloadTimer;
        private readonly Dispatcher dispatcher;
        private readonly string modelPath;
        private readonly string serverPath;

        private Task<bool>? readinessTask;
        private bool disposed;

        public AdvisorClient(string repoRoot, Action<string> debugLog, IClock? clock = null)
        {
            this.debugLog = debugLog;
            dispatcher = Dispatcher.CurrentDispatcher;
            modelPath = Path.Combine(repoRoot, ModelRelPath);
            serverPath = Path.Combine(repoRoot, ServerRelPath);
            status = new AdvisorStatusChannel(sync, () => disposed, debugLog);
            http = new AdvisorHttp(debugLog);
            server = new AdvisorServer(repoRoot, modelPath, serverPath, sync, debugLog, http, status.Set, () => disposed);
            server.Clock = clock ?? SystemClock.Instance; // часы окна или проверки (T112s-a9)
            unloadTimer = new AdvisorUnloadTimer(UnloadDelay, debugLog, StopNowCore);
            Installed = File.Exists(modelPath) && File.Exists(serverPath);
        }

        /// <summary>Модель установлена: существуют оба файла — модель и llama-server.exe.</summary>
        public bool Installed { get; }

        /// <summary>Событие смены статуса; вызывается в потоке интерфейса (Dispatcher).</summary>
        public event Action? StatusChanged
        {
            add { status.StatusChanged += value; }
            remove { status.StatusChanged -= value; }
        }

        /// <summary>Текущее состояние модели.</summary>
        public AdvisorStatus Status => status.Status;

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

            RunOnDispatcher(unloadTimer.Cancel);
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

                server.externalProcess = false;
                server.stopping = false;
                leftover = server.process;
                server.process = null;
                readinessTask = server.StartAsync();
            }

            AdvisorProcessUtil.DisposeQuietly(leftover); // мёртвый процесс прошлого запуска, если был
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
            RunOnDispatcher(unloadTimer.Start);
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

                var text = await http.PostChatAsync(systemPrompt, userPrompt, MaxTokens, RequestLimit).ConfigureAwait(false);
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

        /// <summary>Немедленная остановка без guard по disposed: таймер выгрузки отменяется,
        /// свой процесс глушится и разбирается (бывшее тело StopNowCore), статус — NotInstalled.</summary>
        private void StopNowCore()
        {
            RunOnDispatcher(unloadTimer.Cancel);
            Process? mine;
            lock (sync)
            {
                server.stopping = true;
                mine = server.process;
                server.process = null;
            }

            if (mine != null)
            {
                debugLog("advisor: останавливаю свой llama-server (pid " + AdvisorProcessUtil.SafeId(mine) + ")");
                AdvisorProcessUtil.TryKill(mine, debugLog);
                AdvisorProcessUtil.DisposeQuietly(mine);
            }

            status.Set(AdvisorStatus.NotInstalled);
        }

        private static AdvisorAnswer Fail(string reason)
        {
            return new AdvisorAnswer("", false, reason);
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
    }
}

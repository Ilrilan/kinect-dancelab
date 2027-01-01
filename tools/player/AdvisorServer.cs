// T111f8sd1: управление процессом llama-server вынесено из AdvisorClient.cs (правило
// размеров файлов): запуск с проверкой порта, ожидание готовности по /health, остановка
// только своего процесса. Бывший StartFlowAsync разбит на StartAsync, SpawnServer,
// WaitForServerAsync и MarkForeignServer (каждый меньше 80 строк кода); код перенесён
// слово в слово, статусы передаются через setStatus, HTTP — через AdvisorHttp,
// блокировки по общему объекту sync AdvisorClient, как в исходнике.

using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace DanceLab.Player
{
    /// <summary>
    /// Запуск и остановка llama-server.exe (specs/player/history.md, раздел 5, S9-S10):
    /// сначала проверка порта — если там уже отвечает /health с кодом 200, модель работает
    /// (чужой процесс), свой не запускается и не останавливается. Иначе запускается свой
    /// llama-server и /health опрашивается раз в полсекунды; лимит — 90 секунд. Сразу после
    /// готовности уходит разогревающий запрос. Исключения наружу не выходят.
    /// </summary>
    internal sealed class AdvisorServer
    {
        private static readonly TimeSpan HealthPollInterval = TimeSpan.FromMilliseconds(500);
        private static readonly TimeSpan ReadyLimit = TimeSpan.FromSeconds(90);

        private readonly string repoRoot;
        private readonly string modelPath;
        private readonly string serverPath;
        private readonly object sync;
        private readonly Action<string> debugLog;
        private readonly AdvisorHttp http;
        private readonly Action<AdvisorStatus> setStatus;
        private readonly Func<bool> isDisposed;

        internal Process? process;
        internal bool externalProcess;
        internal bool stopping;

        public AdvisorServer(string repoRoot, string modelPath, string serverPath, object sync,
                Action<string> debugLog, AdvisorHttp http, Action<AdvisorStatus> setStatus, Func<bool> isDisposed)
        {
            this.repoRoot = repoRoot;
            this.modelPath = modelPath;
            this.serverPath = serverPath;
            this.sync = sync;
            this.debugLog = debugLog;
            this.http = http;
            this.setStatus = setStatus;
            this.isDisposed = isDisposed;
        }

        /// <summary>
        /// Запуск и ожидание готовности (бывшая StartFlowAsync). Сначала проверка порта: чужой
        /// готовый сервер — свой процесс не запускается. Процесс умер сам — статус Failed.
        /// </summary>
        internal async Task<bool> StartAsync()
        {
            setStatus(AdvisorStatus.Loading);
            try
            {
                if (await http.HealthOkAsync(TimeSpan.FromSeconds(2)).ConfigureAwait(false))
                {
                    MarkForeignServer("advisor: на порту " + AdvisorHttp.Port + " уже работает llama-server, свой процесс не запускаем");
                    return true;
                }

                if (isDisposed() || stopping)
                {
                    return false;
                }

                var started = SpawnServer();
                if (started == null)
                {
                    return false;
                }

                return await WaitForServerAsync(started).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                debugLog("advisor: сбой запуска модели: " + ex.Message);
                setStatus(AdvisorStatus.Failed);
                return false;
            }
        }

        /// <summary>На порту готов чужой llama-server: свой процесс не запускается и не останавливается.</summary>
        private void MarkForeignServer(string logMessage)
        {
            lock (sync)
            {
                externalProcess = true;
            }

            debugLog(logMessage);
            MarkReady();
        }

        /// <summary>Разогревающий запрос сразу после готовности: впитывает первый медленный ответ; результат не показывается и не проверяется.</summary>
        private void MarkReady()
        {
            setStatus(AdvisorStatus.Ready);
            http.SendWarmup();
        }

        /// <summary>Запуск своего llama-server: аргументы, слот вывода, регистрация выхода; null — запуск не удался или модель уже остановили.</summary>
        private Process? SpawnServer()
        {
            var threads = Math.Max(4, Environment.ProcessorCount / 2);
            var psi = new ProcessStartInfo
            {
                FileName = serverPath,
                Arguments = "-m \"" + modelPath + "\" --jinja -c 2048 -t " + threads + " --port " + AdvisorHttp.Port,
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
                setStatus(AdvisorStatus.Failed);
                return null;
            }

            if (started == null)
            {
                debugLog("advisor: запуск llama-server не удался: Process.Start вернул null");
                setStatus(AdvisorStatus.Failed);
                return null;
            }

            started.OutputDataReceived += AdvisorProcessUtil.OnServerOutput;
            started.ErrorDataReceived += AdvisorProcessUtil.OnServerOutput;
            started.BeginOutputReadLine();
            started.BeginErrorReadLine();

            lock (sync)
            {
                if (stopping || isDisposed())
                {
                    // пока запускали, модель уже остановили: гасим сразу и выходим без статуса
                    AdvisorProcessUtil.TryKill(started, debugLog);
                    AdvisorProcessUtil.DisposeQuietly(started);
                    return null;
                }

                process = started;
                started.EnableRaisingEvents = true;
                started.Exited += OnProcessExited;
            }

            debugLog("advisor: llama-server запущен (pid " + AdvisorProcessUtil.SafeId(started) + ", потоков " + threads + "), жду /health");
            return started;
        }

        internal IClock Clock { get; set; } = SystemClock.Instance; // часы дедлайна опроса /health (T112s-a7)

        /// <summary>Опрос /health раз в полсекунды до готовности, смерти процесса или лимита 90 секунд (бывший цикл StartFlowAsync).</summary>
        private async Task<bool> WaitForServerAsync(Process started)
        {
            var deadline = Clock.UtcNow + ReadyLimit;
            while (Clock.UtcNow < deadline)
            {
                await Task.Delay(HealthPollInterval).ConfigureAwait(false);
                bool gone;
                lock (sync)
                {
                    gone = stopping || process != started;
                }

                if (gone || isDisposed())
                {
                    return false; // остановкой владеет StopNow/Dispose, ничего не делаем
                }

                if (started.HasExited)
                {
                    // порт мог занять чужой сервер между проверками
                    if (await http.HealthOkAsync(TimeSpan.FromSeconds(2)).ConfigureAwait(false))
                    {
                        MarkForeignServer("advisor: порт занят чужим llama-server, свой процесс завершился");
                        AdvisorProcessUtil.DisposeQuietly(started);
                        return true;
                    }

                    debugLog("advisor: llama-server завершился при запуске (код " + AdvisorProcessUtil.SafeExitCode(started) + ")");
                    setStatus(AdvisorStatus.Failed);
                    AdvisorProcessUtil.DisposeQuietly(started);
                    return false;
                }

                if (await http.HealthOkAsync(TimeSpan.FromSeconds(1)).ConfigureAwait(false))
                {
                    debugLog("advisor: llama-server готов");
                    MarkReady();
                    return true;
                }
            }

            debugLog("advisor: llama-server не ответил за " + (int)ReadyLimit.TotalSeconds + " секунд");
            setStatus(AdvisorStatus.Failed);
            lock (sync)
            {
                if (process == started)
                {
                    process = null;
                }
            }

            AdvisorProcessUtil.TryKill(started, debugLog);
            AdvisorProcessUtil.DisposeQuietly(started);
            return false;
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

            debugLog("advisor: процесс llama-server завершился сам (pid " + AdvisorProcessUtil.SafeId((Process)sender!) + ")");
            setStatus(AdvisorStatus.Failed);
        }
    }
}

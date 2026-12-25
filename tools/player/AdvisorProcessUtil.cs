// T111f8sd1: безопасные операции над процессом llama-server вынесены из AdvisorClient.cs
// (правило размеров файлов): чтение Id/ExitCode мёртвого процесса, тихий Dispose, Kill
// с ожиданием, слив вывода. Код перенесён слово в слово; debugLog передаётся параметром.

using System;
using System.Diagnostics;

namespace DanceLab.Player
{
    /// <summary>Служебные операции над процессом llama-server, безопасные для мёртвых
    /// и не запущенных процессов; исключения не выходят наружу, а попадают в debugLog.</summary>
    internal static class AdvisorProcessUtil
    {
        /// <summary>Слив вывода llama-server без сохранения: сотни строк лога на старте, в отладку не пишем.</summary>
        internal static void OnServerOutput(object? sender, DataReceivedEventArgs e)
        {
        }

        internal static int SafeId(Process p)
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

        internal static int SafeExitCode(Process p)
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

        internal static void DisposeQuietly(Process? p)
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

        /// <summary>Kill с ожиданием до 15 секунд: teardown 2,5 ГБ mmap на загруженной машине занимает больше пяти секунд.</summary>
        internal static void TryKill(Process p, Action<string> debugLog)
        {
            try
            {
                if (!p.HasExited)
                {
                    p.Kill();
                }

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

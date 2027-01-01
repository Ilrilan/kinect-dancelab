// Проверка локальной модели для советов без окна (--advisor-check, T103d1, S9-S10):
// лог в data/preview/advisor-check.log, два фиксированных запроса и проверка ответов.
// Вынесено из tools/player/Program.cs слово в слово (T111f8sg6, шаг дробления
// Program.cs); корень репозитория передаётся параметром.
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Проверка локальной модели для советов (--advisor-check, T103d1, specs/player/history.md
    /// S9-S10): без окна. Создаёт AdvisorClient, открывает раздел, ждёт готовности, шлёт два
    /// фиксированных запроса, каждый ответ проверяет AdvisorPrompts.ValidateAnswer, останавливает
    /// модель. Отчёт дописывается в data/preview/advisor-check.log (UTF-8, в начале — дата и время
    /// по местному времени машины); код возврата 0, если оба ответа прошли проверку, иначе 1.
    /// </summary>
    internal static class AdvisorCheck
    {
        internal static int Run(string root, IClock? clock = null)
        {
            var logPath = Path.Combine(root, "data", "preview", "advisor-check.log");
            Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);
            var utf8 = new UTF8Encoding(false);
            var fileSync = new object();
            void Log(string line)
            {
                lock (fileSync)
                {
                    File.AppendAllText(logPath, line + Environment.NewLine, utf8);
                }
            }

            Log("=== " + LocalStamp.Text((clock ?? SystemClock.Instance).UtcNow, "yyyy-MM-dd HH:mm:ss") + " ===");
            return RunAdvisorCheckAsync(root, Log).GetAwaiter().GetResult();
        }

        private static async Task<int> RunAdvisorCheckAsync(string root, Action<string> log)
        {
            // фиксированные тексты проверки (T103d1; названия нового вида — T103d2e, по словарю
            // specs/player/labels.md, раздел 3: стиль первым, «Крамп · Танец» — полный танец
            // без названия и номера)
            const string userPrompt = "Сводка игрока: попыток 9. Стили: Локинг — средний итог 61, последний 64; " +
                    "Крамп — средний итог 55, последний 57. Сегодня танцевали: никакой танец.\n" +
                    "Варианты на следующую тренировку (порядок уже выбран):\n" +
                    "1. Локинг · базовая связка 3 — есть прогресс, стоит закрепить (последняя оценка 64 %, попыток 5).\n" +
                    "2. Крамп · Танец — стиль ещё не пробовали (ещё не танцевали).\n" +
                    "Совет: назови вариант, с которого начать, и почему; можно добавить один следующий вариант.";
            var variantNames = new[] { "Локинг · базовая связка 3", "Крамп · Танец" };
            var client = new AdvisorClient(root, msg => log("[debug] " + msg));

            if (!client.Installed)
            {
                log("модель установлена: нет");
                log("RESULT: FAIL: модель не установлена");
                client.Dispose();
                return 1;
            }

            log("модель установлена: да");
            client.Open();
            var ready = Stopwatch.StartNew();
            AdvisorStatus status;
            while (true)
            {
                status = client.Status;
                if (status != AdvisorStatus.Loading)
                {
                    break;
                }

                if (ready.Elapsed.TotalSeconds > 120)
                {
                    break; // подстраховка сверх лимита клиента (90 с)
                }

                await Task.Delay(200).ConfigureAwait(false);
            }

            ready.Stop();
            if (status != AdvisorStatus.Ready)
            {
                log("готовность: не достигнута за " + Sec(ready) + " с (статус " + status + ")");
                log("RESULT: FAIL: модель не готова");
                client.StopNow();
                client.Dispose();
                return 1;
            }

            log("готовность: " + Sec(ready) + " с");
            var allOk = true;
            for (var i = 1; i <= 2; i++)
            {
                var sw = Stopwatch.StartNew();
                var answer = await client.AskAsync(AdvisorPrompts.SystemPrompt, userPrompt).ConfigureAwait(false);
                sw.Stop();
                log("ответ " + i + ": " + Sec(sw) + " с");
                if (!answer.Ok)
                {
                    log("текст " + i + ": (ответа нет)");
                    log("проверка " + i + ": не прошла: " + answer.Reason);
                    allOk = false;
                    continue;
                }

                log("текст " + i + ": " + answer.Text);
                var check = AdvisorPrompts.ValidateAnswer(answer.Text, userPrompt, variantNames);
                if (check.Ok)
                {
                    log("проверка " + i + ": прошла");
                }
                else
                {
                    log("проверка " + i + ": не прошла: " + check.Reason);
                    allOk = false;
                }
            }

            client.StopNow();
            client.Dispose();
            log("процесс остановлен: да");
            log("RESULT: " + (allOk ? "PASS" : "FAIL"));
            return allOk ? 0 : 1;
        }

        /// <summary>Секунды из секундомера, одна десятая, инвариантно.</summary>
        internal static string Sec(Stopwatch sw)
        {
            return sw.Elapsed.TotalSeconds.ToString("0.0", CultureInfo.InvariantCulture);
        }
    }
}

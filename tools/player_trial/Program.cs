using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    internal static class Program
    {
        [STAThread]
        private static int Main()
        {
            var opts = Options.Parse(Environment.GetCommandLineArgs());

            // неверные ключи запуска (T111b, --replay): сообщение в консоль и выход с кодом 2 до открытия окна
            if (opts.ParseError != null)
            {
                Console.Error.WriteLine(opts.ParseError);
                return 2;
            }

            // печать журнала сеанса без окна (--journal-print, specs/player/trial-debug-journal.md
            // S10, T110ad1): до создания Application — окно и сенсор не стартуют
            if (opts.JournalPrint != null)
            {
                return JournalPrint.Run(RepoRoot(), opts.JournalPrint!);
            }

            // прогон кадрирования без окна (--scan, S49): до создания Application
            if (opts.Scan != null)
            {
                return RunScan(opts);
            }

            // таблица показателей по набору (--stats, S65/T64): без окна, до создания Application
            if (opts.Stats != null)
            {
                return RunStats(opts);
            }

            // проверка локальной модели для советов (--advisor-check, T103d1, S9-S10): без окна, до создания Application
            if (opts.AdvisorCheck)
            {
                return RunAdvisorCheck();
            }

            // измерение позы остановки в эталонах (--scan-stop-pose, T109l): без окна, до создания Application
            if (opts.ScanStopPose)
            {
                return StopPoseScan.Run(RepoRoot(), Console.WriteLine);
            }

            // измерение: неподвижный игрок по каталогу (--scan-still, specs/player/trial-scoring-motion.md):
            // без окна, до создания Application
            if (opts.ScanStill)
            {
                return StillScan.Run();
            }

            // печать параметров сцены из файла (--scene-check, specs/player/trial-scene.md, контракт,
            // T109s): без окна, до создания Application
            if (opts.SceneCheck)
            {
                return SceneCheck.Run(RepoRoot(), opts.SceneCheckPath);
            }

            var app = new Application();

            // тур по списку записей (--tour-set, T42): окна записей по очереди в одном процессе
            if (opts.TourSet != null)
            {
                return RunTourSet(app, opts);
            }

            // тур (S34): код возврата процесса — вердикт тура (0 PASS, 1 FAIL), если он был
            var window = new MainWindow(opts);
            var code = app.Run(window);
            return MainWindow.TourExitCode != 0 ? MainWindow.TourExitCode : code;
        }

        /// <summary>
        /// Тур по списку записей (--tour-set, T42): на каждую запись своё окно в одном процессе.
        /// Повторный app.Run(window) в WPF невозможен, поэтому схема: одно app.Run() без окна,
        /// окна показываются по очереди Show(), следующее открывается в обработчике Closed
        /// предыдущего, app.Shutdown() после последнего. Итог тура — в data/preview/tour/tour-set.log,
        /// код возврата 0, если все записи прошли (TourExitCode у каждой записи).
        /// </summary>
        private static int RunTourSet(Application app, Options opts)
        {
            var root = RepoRoot();
            var setPath = Path.IsPathRooted(opts.TourSet!) ? opts.TourSet! : Path.Combine(root, opts.TourSet!);
            var logPath = Path.Combine(root, "data", "preview", "tour", "tour-set.log");
            Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

            // журнал набора начинается заново на каждый запуск
            File.WriteAllText(logPath, string.Empty);

            if (!File.Exists(setPath))
            {
                File.WriteAllText(logPath, "RESULT: FAIL: нет файла списка " + opts.TourSet + Environment.NewLine);
                return 1;
            }

            // список записей: разбор в TrialData.ReadSet (S49)
            var seqs = TrialData.ReadSet(setPath);

            if (seqs.Count == 0)
            {
                File.AppendAllText(logPath, "RESULT: PASS" + Environment.NewLine);
                return 0;
            }

            var exit = 0;
            var next = 0;
            void RunNext()
            {
                if (next >= seqs.Count)
                {
                    File.AppendAllText(logPath, "RESULT: " + (exit == 0 ? "PASS" : "FAIL") + Environment.NewLine);
                    app.Shutdown();
                    return;
                }

                var seq = seqs[next++];
                var window = new MainWindow(opts, seq);
                window.Closed += (s, e) =>
                {
                    if (MainWindow.TourExitCode != 0)
                    {
                        exit = 1;
                        File.AppendAllText(logPath, seq + ": FAIL" + Environment.NewLine);
                    }

                    RunNext();
                };
                window.Show();
            }

            app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            RunNext();
            app.Run();
            return exit;
        }

        /// <summary>
        /// Прогон кадрирования по всей длине записей без окна (--scan, S49): с --tour-set
        /// обходит список набора, без него одну --seq; множители из --tour-zooms (умолчание 1).
        /// Сводка пишет FrameScan в <каталог>/scan.tsv и scan.log; код возврата — вердикт.
        /// </summary>
        private static int RunScan(Options opts)
        {
            var root = RepoRoot();
            var outDir = Path.IsPathRooted(opts.Scan!) ? opts.Scan! : Path.Combine(root, opts.Scan!);
            var seqs = new List<string>();
            if (opts.TourSet != null)
            {
                var setPath = Path.IsPathRooted(opts.TourSet) ? opts.TourSet : Path.Combine(root, opts.TourSet);
                try
                {
                    seqs = TrialData.ReadSet(setPath);
                }
                catch (FileNotFoundException)
                {
                    Directory.CreateDirectory(outDir);
                    File.WriteAllLines(
                            Path.Combine(outDir, "scan.log"),
                            new[] { "RESULT: FAIL: нет файла списка " + opts.TourSet });
                    return 1;
                }
            }
            else
            {
                seqs.Add(opts.Seq);
            }

            var zooms = opts.TourZooms ?? new double[] { 1.0 };
            return FrameScan.Run(root, outDir, seqs, zooms, opts.ScanWindowW, opts.ScanWindowH);
        }

        /// <summary>
        /// Таблица показателей по набору (--stats, S65/T64): записи из --tour-set (без него
        /// specs/player/trial-set.txt), эталоны из data/derived/trial, TSV в файл --stats;
        /// относительные пути — от корня репозитория.
        /// </summary>
        private static int RunStats(Options opts)
        {
            var root = RepoRoot();
            var setFile = opts.TourSet ?? "specs/player/trial-set.txt";
            var setPath = Path.IsPathRooted(setFile) ? setFile : Path.Combine(root, setFile);
            var outFile = opts.Stats!;
            var outPath = Path.IsPathRooted(outFile) ? outFile : Path.Combine(root, outFile);
            return StatsTable.Run(root, setPath, outPath);
        }

        /// <summary>
        /// Проверка локальной модели для советов (--advisor-check, T103d1, specs/player/trial-history.md
        /// S9-S10): без окна. Создаёт AdvisorClient, открывает раздел, ждёт готовности, шлёт два
        /// фиксированных запроса, каждый ответ проверяет AdvisorPrompts.ValidateAnswer, останавливает
        /// модель. Отчёт дописывается в data/preview/advisor-check.log (UTF-8, в начале — дата и время
        /// по местному времени машины); код возврата 0, если оба ответа прошли проверку, иначе 1.
        /// </summary>
        private static int RunAdvisorCheck()
        {
            var root = RepoRoot();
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

            Log("=== " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ===");
            return RunAdvisorCheckAsync(root, Log).GetAwaiter().GetResult();
        }

        private static async Task<int> RunAdvisorCheckAsync(string root, Action<string> log)
        {
            // фиксированные тексты проверки (T103d1; названия нового вида — T103d2e, по словарю
            // specs/player/trial-labels.md, раздел 3: стиль первым, «Крамп · Танец» — полный танец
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
        private static string Sec(Stopwatch sw)
        {
            return sw.Elapsed.TotalSeconds.ToString("0.0", CultureInfo.InvariantCulture);
        }

        /// <summary>Корень репозитория: ближайший предок каталога бинарника с DanceLab.sln (как MainWindow.RepoRoot).</summary>
        private static string RepoRoot()
        {
            var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "DanceLab.sln")))
            {
                dir = dir.Parent;
            }

            return dir?.FullName ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        }
    }
}

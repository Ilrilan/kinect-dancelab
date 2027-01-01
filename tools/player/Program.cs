// Точка входа игры: диспетчер режимов запуска по ключам и запуск окна.
// Консольные режимы разнесены по классам: JournalPrint, SceneCheck, StopPoseScan, StillScan
// (шаг T111f8sg3), ScanLaunch, StatsLaunch, AdvisorCheck (T111f8sg6, шаг дробления Program.cs).
using System;
using System.IO;
using System.Windows;

namespace DanceLab.Player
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

            // печать журнала сеанса без окна (--journal-print, specs/player/debug-journal.md
            // S10, T110ad1): до создания Application — окно и сенсор не стартуют
            if (opts.JournalPrint != null)
            {
                return JournalPrint.Run(RepoRoot(), opts.JournalPrint!);
            }

            // прогон кадрирования без окна (--scan, S49): до создания Application
            if (opts.Scan != null)
            {
                return ScanLaunch.Run(RepoRoot(), opts);
            }

            // таблица показателей по набору (--stats, S65/T64): без окна, до создания Application
            if (opts.Stats != null)
            {
                return StatsLaunch.Run(RepoRoot(), opts);
            }

            // проверка локальной модели для советов (--advisor-check, T103d1, S9-S10): без окна, до создания Application
            if (opts.AdvisorCheck)
            {
                return AdvisorCheck.Run(RepoRoot());
            }

            // измерение позы остановки в эталонах (--scan-stop-pose, T109l): без окна, до создания Application
            if (opts.ScanStopPose)
            {
                return StopPoseScan.Run(RepoRoot(), Console.WriteLine);
            }

            // измерение: неподвижный игрок по каталогу (--scan-still, specs/player/scoring-motion.md):
            // без окна, до создания Application
            if (opts.ScanStill)
            {
                return StillScan.Run();
            }

            // печать параметров сцены из файла (--scene-check, specs/player/scene.md, контракт,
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
            // (T112s-a5, D4: вердикт возвращает RunTourAsync, читается в ExitCode тура;
            // тура не было: 0, итого код возврата app.Run, как раньше)
            var window = new MainWindow(opts);
            var code = app.Run(window);
            var tourCode = window.opts.Tour != null ? window.shotDrivers.Tour.ExitCode : 0;
            return tourCode != 0 ? tourCode : code;
        }

        /// <summary>
        /// Тур по списку записей (--tour-set, T42): на каждую запись своё окно в одном процессе.
        /// Повторный app.Run(window) в WPF невозможен, поэтому схема: одно app.Run() без окна,
        /// окна показываются по очереди Show(), следующее открывается в обработчике Closed
        /// предыдущего, app.Shutdown() после последнего. Итог тура — в data/preview/tour/tour-set.log,
        /// код возврата 0, если все записи прошли (ExitCode тура у каждой записи).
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

            // список записей: разбор в RunData.ReadSet (S49)
            var seqs = RunData.ReadSet(setPath);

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
                    // код возврата тура записи: вердикт RunTourAsync в ExitCode тура (T112s-a5, D4)
                    if (window.shotDrivers.Tour.ExitCode != 0)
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

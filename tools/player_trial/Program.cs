using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;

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
                return RunJournalPrint(opts);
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
                return RunSceneCheck(opts);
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
        /// Печать параметров сцены из файла в консоль (--scene-check, specs/player/trial-scene.md,
        /// контракт, T109s): без окна; файл из аргумента или data/scene/scene.json от корня
        /// репозитория. Код возврата 0 — файл прочитан, 1 — файла нет (не создаётся).
        /// </summary>
        private static int RunSceneCheck(Options opts)
        {
            try
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8; // кириллица в перенаправленный вывод
            }
            catch (IOException)
            {
                // нет консольного дескриптора: вывод остаётся в кодировке по умолчанию
            }

            var root = RepoRoot();
            var raw = opts.SceneCheckPath ?? Path.Combine(root, "data", "scene", "scene.json");
            var path = Path.IsPathRooted(raw) ? raw : Path.Combine(root, raw);
            var inv = CultureInfo.InvariantCulture;
            if (!File.Exists(path))
            {
                Console.WriteLine("scene: файла нет: " + path);
                return 1;
            }

            var state = SceneStore.Load(path);
            var s = state.Current;
            Console.WriteLine("scene: " + path);
            Console.WriteLine("versions: " + state.Versions.Count.ToString(inv));
            Console.WriteLine("diagonalIn: " + s.DiagonalIn.ToString("0.0", inv));
            Console.WriteLine(s.Screen == null
                ? "screen: нет (полная настройка не сделана)"
                : "screen: центр ("
                    + s.Screen.Center.X.ToString("0.000", inv) + "; "
                    + s.Screen.Center.Y.ToString("0.000", inv) + "; "
                    + s.Screen.Center.Z.ToString("0.000", inv) + ") м, азимут "
                    + s.Screen.YawDeg.ToString("0.0", inv) + " град, наклон "
                    + s.Screen.PitchDeg.ToString("0.0", inv) + " град, стороны "
                    + s.Screen.WidthM.ToString("0.000", inv) + " x "
                    + s.Screen.HeightM.ToString("0.000", inv) + " м");
            Console.WriteLine(s.Floor == null
                ? "floor: нет (сенсор пола не дал)"
                : "floor: высота сенсора " + s.Floor.SensorHeightM.ToString("0.000", inv)
                    + " м, тангаж " + s.Floor.PitchDeg.ToString("0.0", inv)
                    + " град, крен " + s.Floor.RollDeg.ToString("0.0", inv) + " град");
            Console.WriteLine(double.IsNaN(s.FacingDeg)
                ? "facingDeg: нет (ритуал не калибровал)"
                : "facingDeg: " + s.FacingDeg.ToString("0.0", inv));
            Console.WriteLine(s.PlayerStart == null
                ? "playerStart: нет (ритуал не калибровал)"
                : "playerStart: ("
                    + s.PlayerStart.Value.X.ToString("0.000", inv) + "; "
                    + s.PlayerStart.Value.Y.ToString("0.000", inv) + "; "
                    + s.PlayerStart.Value.Z.ToString("0.000", inv) + ") м");
            Console.WriteLine(double.IsNaN(s.CheckErrorM)
                ? "checkErrorM: нет (проверки не было)"
                : "checkErrorM: " + s.CheckErrorM.ToString("0.0000", inv) + " м");
            Console.WriteLine("calibratedUtc: "
                + (s.CalibratedUtc?.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", inv) ?? "нет"));
            Console.WriteLine("checkedUtc: "
                + (s.CheckedUtc?.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", inv) ?? "нет"));
            Console.WriteLine("sensors: " + string.Join(", ", s.Sensors));
            return 0;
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

        /// <summary>
        /// Печать журнала сеанса в консоль (--journal-print, specs/player/trial-debug-journal.md
        /// S10, T110ad1): без окна и сенсора; путь из аргумента, относительный — от корня
        /// репозитория. Файла нет — сообщение и код выхода 1; есть — читаемый текст (SessionJournal.Print)
        /// и итог по необъяснённым сменам, код 0.
        /// </summary>
        private static int RunJournalPrint(Options opts)
        {
            try
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8; // кириллица в перенаправленный вывод
            }
            catch (IOException)
            {
                // нет консольного дескриптора (вывод перенаправлен): назначение кодировки бросает
                // IOException, и без явного UTF-8 stdout кириллица и «−» уходят в кодировке
                // консоли по умолчанию (T110ad4) — stdout переводится на UTF-8 напрямую
                Console.SetOut(new System.IO.StreamWriter(
                    Console.OpenStandardOutput(), new System.Text.UTF8Encoding(false)) { AutoFlush = true });
            }

            var raw = opts.JournalPrint!;
            var path = Path.IsPathRooted(raw) ? raw : Path.Combine(RepoRoot(), raw);
            if (!File.Exists(path))
            {
                Console.WriteLine("journal: файла нет: " + path);
                return 1;
            }

            Console.WriteLine(SessionJournal.Print(File.ReadAllLines(path)));
            return 0;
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

    /// <summary>Параметры командной строки пробного плеера (specs/player/trial.md Contract).</summary>
    internal sealed class Options
    {
        public const string DefaultSeq = "gLO_sBM_cAll_d14_mLO5_ch02";

        /// <summary>Экранные состояния снимков до игры (единый перечень T110y3g): MainWindow
        /// показывает их на ступени PreGame, ParseArgs валидирует --game-state по объединению
        /// с InGameShotStates — списки Program.cs и MainWindow.cs не расходятся (S57, S64/T68,
        /// S67/T71, S147/T109ld, S119/T109t1, S119/T109t2, T110y3b, T110y3a).</summary>
        internal static readonly string[] PreGameShotStates =
        {
            "login", "login-count", "login-known", "login-new", "login-timeout", "login-timeout-new",
            "login-suggest", // вопрос «Это вы?» после ритуала (S121, T110b)
            "ritual-timeout", "scene-check", "scene-check-empty", "login-remeasure",
            "library", "library-advanced", "library-full", "library-full-last", // прежняя «Библиотека»
            "main-menu", "styles", "styles-page4", "styles-edge", "gesture-point",
            "records", "records-page2", "record", "record-card", "record-card-duo",
            "camera-view", "camera-view-second", "camera-view-page2", "views", // «Ракурсы эталона» (S146)
            "profiles", "profile", "profile-edit", "profile-colours", "profile-delete",
            "history", "history-page2", "next-up",
            "measures", // «Мерки» демо-профиля (T110y3g)
            "scene-params", "scene-params-empty", "scene-setup", "scene-setup-place", "scene-setup-low", "scene-setup-done", "scene-3d",
            "settings", // экран настроек (specs/player/trial-settings.md, S7, T110ae3)
            "voice-heard", "record-duo", "login-duo", "login-duo-confirm", "login-duo-result",
            "game-duo", "game-duo-lost", "two-views-duo",
            "tutorial-point", "tutorial-nod", "tutorial-sidearm", "tutorial-foot", "tutorial-hold", "tutorial-shake", "tutorial-stop",
            "settings-methods", // страница «Способы подтверждения» настроек (S156, S157, T157)
            "preview-offer", "preview-done",
        };

        /// <summary>Игровые состояния снимков (единый перечень T110y3g): валидация --game-state
        /// вместе с PreGameShotStates; окно сразу в игру, ступень PreGame не показывается.</summary>
        internal static readonly string[] InGameShotStates =
        {
            "play", "pause", "pause-menu", "countdown", "final", "camera",
            "camera-view-pause", "stop-pose", "two-views", "two-views-no-video",
            "gesture-pause", "start-gate", "preview",
        };

        public string Seq { get; private set; } = DefaultSeq;

        /// <summary>kinect, nuitrack, nuitrack-native или nuitrack-ai (nuitrack то же, что nuitrack-ai).</summary>
        public string Tracker { get; private set; } = "kinect";

        /// <summary>Стартовый режим окна (S16): probe (проба, по умолчанию) или scene (сцена сенсора).</summary>
        public string Mode { get; private set; } = "probe";

        /// <summary>Оформление окна (S50): debug или game.</summary>
        public string Ui { get; private set; } = "debug";

        /// <summary>Состояние игрового экрана или экранов до трека на снимке --shot (S57, S64/T68, S67/T71, S147/T109ld, S119/T109t1, S119/T109t2, T110y3b, T110y3a, T110y3g): play, pause, pause-menu, countdown, final, camera, camera-view-pause, stop-pose, library*, record, record-card, camera-view, main-menu, styles, records, records-page2 (S144/T110y3a), profiles, profile, profile-edit, profile-colours, profile-delete, history, history-page2 (S147/T110y3a), next-up, measures («Мерки» демо-профиля, T110y3g), scene-params, scene-params-empty, scene-setup, scene-setup-place (S128, T110af3b), scene-3d, scene-setup-low, scene-setup-done (S126, T110ac), settings (экран «Настройки», specs/player/trial-settings.md, T110ae3), login*, login-duo*, record-duo, game-duo*, gesture-point, gesture-pause, voice-heard, tutorial-., два ракурса эталона two-views, two-views-duo, two-views-no-video (S131-S133, T109zb), экран «Ракурсы эталона» views, camera-view-second (S146, T109zc2); меню паузы pause-menu, экран положений на паузе camera-view-pause и поза остановки stop-pose — T109le (S101, S103, S148); полный перечень — Options.PreGameShotStates и Options.InGameShotStates, неизвестное значение — ошибка запуска.</summary>
        public string? GameState { get; private set; }

        /// <summary>Число игроков (specs/player/trial-duel.md, S12, T107c): 2 включает игру вдвоём
        /// с демонстрационными профилями без сенсора и без входа; 1 или без аргумента — как сегодня.</summary>
        public int Players { get; private set; } = 1;

        /// <summary>Хранилище профилей запуска из --profiles <файл> (S68/T71); относительный путь от корня репозитория; без аргумента ProfileStore.DefaultPath.</summary>
        public string? Profiles { get; private set; }

        /// <summary>Стартовый ракурс (S13): c01..c09, null — ракурс видео эталона, без видео — умолчание
        /// c01 «актёр лицом в камеру» (раздел 13, T109b).</summary>
        public string? Camera { get; private set; }

        /// <summary>Число ракурсов эталона (--views, specs/player/trial-reference-views.md, S130, T109zb):
        /// 1 или 2; null — настройка из appearance.json (AppearanceStore.Load при старте окна).
        /// Для регрессий и снимков: перекрывает файл настройки.</summary>
        public int? Views { get; private set; }

        /// <summary>Код камеры второго вида (--camera2, specs/player/trial-reference-views.md, S132, T109zb):
        /// c01..c09; null — настройка из appearance.json. Для регрессий и снимков: перекрывает файл настройки.</summary>
        public string? Camera2 { get; private set; }

        /// <summary>Стартовый зум кадра (S21): 1.0..3.0, null — умолчание слайдера 1.6.</summary>
        public double? Zoom { get; private set; }

        /// <summary>Стартовая скорость (--speed, раздел 2 specs/player/trial-sound.md, T106e):
        /// задаёт скорость до открытия записи, как выбор ступени в ряду «Скорость» карточки записи
        /// (та же величина, подсветка ступени на карточке и на игровом экране); null — как без аргумента.</summary>
        public double? Speed { get; private set; }

        public bool NoSensor { get; private set; }

        /// <summary>Путь к записи skeleton.jsonl (--replay, specs/player/trial-replay.md, раздел «Игра»,
        /// T111b): игра по записи вместо живого сенсора; null — сенсор как обычно.</summary>
        public string? Replay { get; private set; }

        /// <summary>Скорость воспроизведения записи (--replay-speed): число больше 0, по умолчанию 1.</summary>
        public double ReplaySpeed { get; private set; } = 1.0;

        /// <summary>Играть запись по кругу (--replay-loop); флаг без значения.</summary>
        public bool ReplayLoop { get; private set; }

        /// <summary>Ошибка разбора ключей запуска (T111b): текст в консоль, выход с кодом 2 до открытия окна.</summary>
        public string? ParseError { get; private set; }

        /// <summary>Полный экран при любом запуске со снимком (--fullscreen, specs/player/trial-fullscreen.md, S3); без значения.</summary>
        public bool FullScreen { get; private set; }

        /// <summary>Демо-ритуал без сенсора (--ritual-demo, S71): синтетический человек повторяет призрака-руководителя.</summary>
        public bool RitualDemo { get; private set; }

        public string? ShotPath { get; private set; }

        /// <summary>Регрессионный сценарий за один запуск окна (T23, аудит P2.13, S57): media, ui, pregame (S66, T70), music (specs/player/trial-sound.md, T91), catalog (T96) или duo (specs/player/trial-duel.md, T107c).</summary>
        public string? Regress { get; private set; }

        /// <summary>Тур (S34): каталог листов и отчётов из --tour; относительный путь — от корня репозитория.</summary>
        public string? Tour { get; private set; }

        /// <summary>Тур по списку записей (T42): файл списка из --tour-set, одна запись на окно того же процесса.</summary>
        public string? TourSet { get; private set; }

        /// <summary>Прогон по всей длине без окна (S49): каталог прогона из --scan; относительный — от корня репозитория.</summary>
        public string? Scan { get; private set; }

        /// <summary>Таблица показателей по набору без окна (S65/T64): файл TSV из --stats; относительный — от корня репозитория.</summary>
        public string? Stats { get; private set; }

        /// <summary>Проверка локальной модели для советов без окна (--advisor-check, T103d1, S9-S10).</summary>
        public bool AdvisorCheck { get; private set; }

        /// <summary>Измерение позы остановки в эталонах без окна (--scan-stop-pose, T109l).</summary>
        public bool ScanStopPose { get; private set; }

        /// <summary>Измерение: неподвижный игрок по всему каталогу (--scan-still,
        /// specs/player/trial-scoring-motion.md): без окна, лог в %TEMP%\pg_longdance\scan-still.log.</summary>
        public bool ScanStill { get; private set; }

        /// <summary>Печать параметров сцены из файла в консоль без окна (--scene-check, T109s).</summary>
        public bool SceneCheck { get; private set; }

        /// <summary>Файл сцены для --scene-check (T109s); относительный путь — от корня репозитория;
        /// без значения — data/scene/scene.json.</summary>
        public string? SceneCheckPath { get; private set; }

        /// <summary>Живая проверка модели советов в регрессии pregame (--live-advisor, T103d2b):
        /// раздел «Что потренировать дальше» делает один запрос к модели, исход — строкой журнала;
        /// без флага регрессия и снимки модель не запускают.</summary>
        public bool LiveAdvisor { get; private set; }

        /// <summary>Включить отладочную запись (--journal, specs/player/trial-debug-journal.md S9,
        /// T110ad1): и в проверочном запуске; вместе с --no-journal — ошибка запуска.</summary>
        public bool Journal { get; private set; }

        /// <summary>Выключить отладочную запись (--no-journal, specs/player/trial-debug-journal.md
        /// S9, T110ad1): и в обычном запуске; вместе с --journal — ошибка запуска.</summary>
        public bool NoJournal { get; private set; }

        /// <summary>Печать журнала сеанса без окна (--journal-print &lt;путь&gt;, S10, T110ad1);
        /// путь сохраняется как есть (относительный считается от корня репозитория); null — ключа нет.</summary>
        public string? JournalPrint { get; private set; }

        /// <summary>Окно скана в пикселях (S49) из --scan-window: ширина; умолчание — панель окна отладки.</summary>
        public double ScanWindowW { get; private set; } = 617.667;

        /// <summary>Окно скана в пикселях (S49) из --scan-window: высота.</summary>
        public double ScanWindowH { get; private set; } = 548.707;

        /// <summary>Моменты тура в секундах (S34) из --tour-times: только положительные конечные.</summary>
        public IReadOnlyList<double>? TourTimes { get; private set; }

        /// <summary>Множители «Кадр» тура (S34) из --tour-zooms: зажаты в 1..3, порядок и повторы сохранены.</summary>
        public IReadOnlyList<double>? TourZooms { get; private set; }

        public double ShotAfterSec { get; private set; } = 8;

        /// <summary>Копия Options с новой записью для очередного окна тура --tour-set (T42).</summary>
        public Options WithSeq(string seq) => new Options
        {
            Seq = seq,
            Tracker = Tracker,
            Mode = Mode,
            Ui = Ui,
            GameState = GameState,
            Camera = Camera,
            Views = Views,
            Camera2 = Camera2,
            Zoom = Zoom,
            Speed = Speed,
            NoSensor = NoSensor,
            Replay = Replay,
            ReplaySpeed = ReplaySpeed,
            ReplayLoop = ReplayLoop,
            RitualDemo = RitualDemo,
            FullScreen = FullScreen,
            ShotPath = ShotPath,
            Regress = Regress,
            Tour = Tour,
            TourTimes = TourTimes,
            TourZooms = TourZooms,
            ShotAfterSec = ShotAfterSec,
            TourSet = TourSet,
            Scan = Scan,
            Stats = Stats,
            Profiles = Profiles,
            AdvisorCheck = AdvisorCheck,
            ScanStopPose = ScanStopPose,
            ScanStill = ScanStill,
            LiveAdvisor = LiveAdvisor,
            ScanWindowW = ScanWindowW,
            ScanWindowH = ScanWindowH,
            Players = Players,
            Journal = Journal,
            NoJournal = NoJournal,
            JournalPrint = JournalPrint,
        };

        public static Options Parse(string[] args)
        {
            var o = new Options();
            string? Opt(string name)
            {
                var i = Array.IndexOf(args, name);
                return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
            }

            o.Seq = Opt("--seq") ?? DefaultSeq;
            var tracker = Opt("--tracker");
            if (tracker == "nuitrack" || tracker == "nuitrack-native" || tracker == "nuitrack-ai")
            {
                o.Tracker = tracker;
            }

            var mode = Opt("--mode");
            if (mode == "probe" || mode == "scene")
            {
                o.Mode = mode;
            }

            // --ui game|debug (S50): оформление окна; другое значение — игнор
            var ui = Opt("--ui");
            if (ui == "game" || ui == "debug")
            {
                o.Ui = ui;
            }

            // --game-state play|pause|countdown|final|camera (S57), main-menu|styles|records
            // (specs/player/trial-layout-gesture.md, контракт, T109lb), record-card|camera-view
            // (specs/player/trial-layout-gesture.md, S145-S146, T109lc: карточка записи и «Ракурс»),
            // camera-view-second — ряд второго ракурса «Ракурса», views — экран «Ракурсы эталона»
            // (trial-reference-views S146, T109zc2),
            // profiles|profile|profile-edit|profile-colours|profile-delete|history|next-up
            // (specs/player/trial-layout-gesture.md, S147, T109ld: экраны профилей), measures —
            // «Мерки» демо-профиля (T110y3g),
            // scene-params|scene-params-empty (specs/player/trial-scene.md, S119, T109t1:
            // параметры сцены с известной сценой или «Сцена не настроена»),
            // scene-setup|scene-3d (specs/player/trial-scene.md, S119, T109t2: шаг полной
            // настройки с подсвеченным углом и аксонометрия комнаты), scene-setup-place
            // (S128, T110af3b: шаг места «Сместитесь на шаг влево», «Осталось 40 см»),
            // scene-setup-low
            // (S113, T110y3b: шаг «Точность низка» после четырёх проходов со смещением),
            // scene-setup-done (S126, T110ac: шаг итога «Сцена настроена» с кнопкой «Готов»),
            // library* — записи стиля
            // (прежняя «Библиотека» разделена на «Стиль» и «Записи», S143-S144) или record (S64, S65/T68/T69),
            // library-advanced -- записи с открытой вкладкой «Продвинутые»,
            // library-full|library-full-last -- записи с открытой вкладкой «Полные»,
            // у last открыта последняя страница листания (trial-catalog S12, T98),
            // login (S58, T72a), login-count|login-known|login-new (S71, T72b),
            // login-timeout|login-timeout-new (S63, S71), ritual-timeout (trial-scene S111, T109s:
            // таймаут с подсказкой и автоперезапуском, кнопки «Повторить» нет), scene-check
            // (trial-scene S119, T109s: быстрая проверка, точка на экране), login-remeasure (S67),
            // login-duo|record-duo (trial-duel S12, T107c), login-duo-result (trial-duel раздел 5, T107c2),
            // game-duo — игровой экран вдвоём (trial-duel S12, T107e), game-duo-lost — то же с убранным
            // правым демонстрационным телом, подсказка «игрока не видно» (trial-duel S8, T107f),
            // two-views — игра с двумя ракурсами эталона и пауза, two-views-duo — то же вдвоём,
            // two-views-no-video — два ракурса у записи без видео (trial-reference-views S131-S133, T109zb),
            // start-gate — ожидание начальной позы с подсказкой (trial-dance-flow S104-S105, T109n),
            // preview-offer|preview|preview-done — предложение показа, режим показа и «Показ
            // закончен» (trial-dance-flow S106, T109o2),
            // gesture-point|gesture-pause (trial-gesture-menu S83, T76, T77): состояние
            // игрового экрана или экранов до трека на снимке --shot; перечень значений —
            // единый, Options.PreGameShotStates и Options.InGameShotStates (T110y3g);
            // неизвестное значение — ошибка ParseError: раньше молча игнорировалось и окно
            // открывалось обычным запуском с рабочим файлом профилей владельца
            var gameState = Opt("--game-state");
            if (gameState != null)
            {
                if (Array.IndexOf(PreGameShotStates, gameState) < 0
                    && Array.IndexOf(InGameShotStates, gameState) < 0)
                {
                    o.ParseError = "неизвестное состояние снимка " + gameState + "; допустимые: "
                        + string.Join(", ", PreGameShotStates)
                        + ", " + string.Join(", ", InGameShotStates);
                }
                else
                {
                    o.GameState = gameState;
                }
            }

            // --players 1|2 (trial-duel S12, T107c): 2 включает игру вдвоём с демонстрационными
            // профилями без сенсора и без входа; 1 или без аргумента — как сегодня
            if (int.TryParse(Opt("--players"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var players)
                && players >= 1 && players <= 2)
            {
                o.Players = players;
            }

            // --camera cXX (или просто номер): стартовый ракурс видео и 3D-сцены
            var camera = Opt("--camera");
            var cm = string.IsNullOrEmpty(camera) ? null : Regex.Match(camera, "c?(\\d{1,2})");
            if (cm != null && cm.Success && int.TryParse(cm.Groups[1].Value, out var camN) && camN >= 1 && camN <= 9)
            {
                o.Camera = "c" + camN.ToString("00", System.Globalization.CultureInfo.InvariantCulture);
            }

            // --views 1|2 (specs/player/trial-reference-views.md, S130, T109zb): число ракурсов эталона
            // поверх appearance.json, для регрессий и снимков; другое значение — игнор
            if (int.TryParse(Opt("--views"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var views)
                && views >= 1 && views <= 2)
            {
                o.Views = views;
            }

            // --camera2 cXX (или просто номер): камера второго вида эталона поверх appearance.json
            // (S132, T109zb), для регрессий и снимков; вне диапазона — игнор
            var camera2 = Opt("--camera2");
            var c2m = string.IsNullOrEmpty(camera2) ? null : Regex.Match(camera2, "c?(\\d{1,2})");
            if (c2m != null && c2m.Success && int.TryParse(c2m.Groups[1].Value, out var cam2N) && cam2N >= 1 && cam2N <= 9)
            {
                o.Camera2 = "c" + cam2N.ToString("00", System.Globalization.CultureInfo.InvariantCulture);
            }

            o.NoSensor = Array.IndexOf(args, "--no-sensor") >= 0;
            o.RitualDemo = Array.IndexOf(args, "--ritual-demo") >= 0; // демо-ритуал без сенсора (S71, T72b)

            // --replay <путь к skeleton.jsonl> (specs/player/trial-replay.md, раздел «Игра», T111b):
            // играть по записи вместо живого сенсора; --replay-speed и --replay-loop сопровождают его.
            // --replay без значения, скорость не число или не больше 0, --no-sensor вместе с --replay —
            // ошибка ParseError: консоль и код возврата 2 до открытия окна
            var replayAt = Array.IndexOf(args, "--replay");
            if (replayAt >= 0)
            {
                var replayPath = replayAt + 1 < args.Length ? args[replayAt + 1] : null;
                if (string.IsNullOrEmpty(replayPath))
                {
                    o.ParseError = "--replay: не указан путь к записи skeleton.jsonl";
                    return o;
                }

                var replaySpeed = 1.0;
                var replaySpeedAt = Array.IndexOf(args, "--replay-speed");
                if (replaySpeedAt >= 0)
                {
                    var speedText = replaySpeedAt + 1 < args.Length ? args[replaySpeedAt + 1] : null;
                    if (speedText == null
                        || !double.TryParse(speedText, NumberStyles.Float, CultureInfo.InvariantCulture, out replaySpeed)
                        || double.IsNaN(replaySpeed)
                        || replaySpeed <= 0)
                    {
                        o.ParseError = "--replay-speed: ожидается число больше 0, получено «" + (speedText ?? string.Empty) + "»";
                        return o;
                    }
                }

                if (o.NoSensor)
                {
                    o.ParseError = "--replay не работает вместе с --no-sensor";
                    return o;
                }

                o.Replay = replayPath;
                o.ReplaySpeed = replaySpeed;
                o.ReplayLoop = Array.IndexOf(args, "--replay-loop") >= 0;
            }

            // --fullscreen (specs/player/trial-fullscreen.md, S3): полный экран при любом запуске со снимком; без значения
            o.FullScreen = Array.IndexOf(args, "--fullscreen") >= 0;

            // --zoom число (1.0..3.0): стартовый зум кадра (S21) без слайдера; вне диапазона — игнор
            if (double.TryParse(Opt("--zoom"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var zoom) && zoom >= 1.0 && zoom <= 3.0)
            {
                o.Zoom = zoom;
            }

            // --speed число (раздел 2 specs/player/trial-sound.md, T106e): стартовая скорость
            // до открытия записи, как выбор ступени в ряду «Скорость» карточки записи; нечисловое и
            // неположительное значение — игнор (диапазон зажмёт слайдер, как у ручного выбора)
            if (double.TryParse(Opt("--speed"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var speed) && speed > 0)
            {
                o.Speed = speed;
            }

            o.ShotPath = Opt("--shot");
            if (double.TryParse(Opt("--shot-after"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var after) && after > 0)
            {
                o.ShotAfterSec = after;
            }

            // --regress media|ui|pregame|music|catalog|duo|capture (T23, S57; S66/T70; trial-sound T91; T96;
            // trial-duel T107c; trial-replay S126/T111c): сценарий за один запуск окна (лог + скриншот в
            // data/preview); media — медиа-quirks MediaElement, ui — переключение оформлений по F4, pregame —
            // ступени PreGame/Play и запуск из карточки, music — музыка записи без видео, catalog — библиотека,
            // карточка связки и ряд исполнений, duo — вход вдвоём, переключатель игроков, solo-вход,
            // capture — протокол игры по записи сенсора; для capture источник поз сама запись (--replay),
            // сенсор не выключается (NoSensor остаётся как в ключах: --replay с --no-sensor уже запрещён парой)
            var regress = Opt("--regress");
            if (regress == "media" || regress == "ui" || regress == "pregame" || regress == "music"
                || regress == "catalog" || regress == "duo" || regress == "capture")
            {
                o.Regress = regress;
                if (regress == "capture" && o.Replay == null)
                {
                    // T111c: без --replay ключ capture даёт ошибку в консоль и код выхода 2,
                    // как неправильные ключи --replay (T111b)
                    o.ParseError = "--regress capture работает только вместе с --replay <skeleton.jsonl>";
                    return o;
                }
            }

            // --tour <каталог> (S34): тур вместо --shot, каталог листов и отчётов; путь сохраняется
            // как есть (относительный считается от корня репозитория), сенсор в туре не стартует
            o.Tour = Opt("--tour");

            // --tour-set <файл> (T42): тур по списку записей; без --tour каталог тура по умолчанию
            o.TourSet = Opt("--tour-set");
            if (o.TourSet != null && o.Tour == null)
            {
                o.Tour = "data/preview/tour";
            }

            if (o.Tour != null)
            {
                o.NoSensor = true;
            }

            // --scan <каталог> (S49): прогон по всей длине без окна вместо GUI
            o.Scan = Opt("--scan");

            // --stats <файл> (S65/T64): таблица показателей по набору без окна вместо GUI
            o.Stats = Opt("--stats");

            // --advisor-check (T103d1, S9-S10): проверка локальной модели для советов без окна
            o.AdvisorCheck = Array.IndexOf(args, "--advisor-check") >= 0;

            // --scan-stop-pose (T109l): измерение позы остановки в эталонах без окна
            o.ScanStopPose = Array.IndexOf(args, "--scan-stop-pose") >= 0;

            // --scan-still (specs/player/trial-scoring-motion.md, T109x): измерение неподвижного
            // игрока по всему игровому каталогу без окна
            o.ScanStill = Array.IndexOf(args, "--scan-still") >= 0;

            // --scene-check [путь] (specs/player/trial-scene.md, контракт, T109s): печать параметров
            // сцены из файла в консоль без окна; путь относительный считается от корня репозитория,
            // без значения — data/scene/scene.json
            var sceneCheckAt = Array.IndexOf(args, "--scene-check");
            if (sceneCheckAt >= 0)
            {
                o.SceneCheck = true;
                if (sceneCheckAt + 1 < args.Length && !args[sceneCheckAt + 1].StartsWith("--", StringComparison.Ordinal))
                {
                    o.SceneCheckPath = args[sceneCheckAt + 1];
                }
            }

            // --live-advisor (T103d2b): живая проверка модели советом в регрессии pregame
            o.LiveAdvisor = Array.IndexOf(args, "--live-advisor") >= 0;

            // --journal / --no-journal (specs/player/trial-debug-journal.md, S9, T110ad1): включить
            // или выключить отладочную запись; оба вместе — ошибка запуска, как у прочих несовместимых пар
            o.Journal = Array.IndexOf(args, "--journal") >= 0;
            o.NoJournal = Array.IndexOf(args, "--no-journal") >= 0;
            if (o.Journal && o.NoJournal)
            {
                o.ParseError = "--journal не работает вместе с --no-journal";
                return o;
            }

            // --journal-print <путь> (specs/player/trial-debug-journal.md, S10, T110ad1): печать
            // журнала в консоль без окна; путь обязателен (как у --replay), относительный считается
            // от корня репозитория
            var journalPrintAt = Array.IndexOf(args, "--journal-print");
            if (journalPrintAt >= 0)
            {
                if (journalPrintAt + 1 >= args.Length || args[journalPrintAt + 1].StartsWith("--", StringComparison.Ordinal))
                {
                    o.ParseError = "--journal-print: не указан путь к журналу journal.jsonl";
                    return o;
                }

                o.JournalPrint = args[journalPrintAt + 1];
            }

            // --profiles <файл> (S68/T71): хранилище профилей запуска; путь сохраняется как есть
            // (относительный считается от корня репозитория), без аргумента — ProfileStore.DefaultPath
            o.Profiles = Opt("--profiles");

            // --scan-window <ширина>x<высота> (S49): окно скана в пикселях; по умолчанию панель окна отладки
            var scanWindow = Opt("--scan-window");
            var swm = string.IsNullOrEmpty(scanWindow)
                    ? null
                    : Regex.Match(scanWindow, @"^(\d+(?:\.\d+)?)x(\d+(?:\.\d+)?)$", RegexOptions.CultureInvariant);
            if (swm != null && swm.Success
                    && double.TryParse(swm.Groups[1].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var scanW)
                    && double.TryParse(swm.Groups[2].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var scanH)
                    && scanW > 0 && scanH > 0)
            {
                o.ScanWindowW = scanW;
                o.ScanWindowH = scanH;
            }

            // --tour-times <с,с,...> (S34): моменты в секундах, только положительные конечные
            var tourTimes = ParseDoubleList(Opt("--tour-times"));
            tourTimes.RemoveAll(v => v <= 0);
            if (tourTimes.Count > 0)
            {
                o.TourTimes = tourTimes;
            }

            // --tour-zooms <мн,мн,...> (S34): множители «Кадр», зажаты в отрезок 1..3
            var tourZooms = ParseDoubleList(Opt("--tour-zooms"));
            for (var i = 0; i < tourZooms.Count; i++)
            {
                tourZooms[i] = Math.Min(3.0, Math.Max(1.0, tourZooms[i]));
            }

            if (tourZooms.Count > 0)
            {
                o.TourZooms = tourZooms;
            }

            return o;
        }

        /// <summary>
        /// Список чисел через запятую для тура (S34) в InvariantCulture: непарсящиеся и не конечные
        /// (NaN, бесконечность) значения отбрасываются; порядок и повторы сохраняются.
        /// </summary>
        private static List<double> ParseDoubleList(string? raw)
        {
            var values = new List<double>();
            if (raw == null)
            {
                return values;
            }

            foreach (var token in raw.Split(','))
            {
                if (double.TryParse(token.Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v)
                    && !double.IsNaN(v) && !double.IsInfinity(v))
                {
                    values.Add(v);
                }
            }

            return values;
        }
    }
}

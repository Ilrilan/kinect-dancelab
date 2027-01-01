// Параметры командной строки игры: свойства ключей и копия для тура --tour-set.
// Вынесено из tools/player/Program.cs слово в слово (T111f8sg3, шаг дробления
// Program.cs); разбор ключей вынесен в OptionsParser, перечни состояний снимков и валидация
// --game-state в ShotStates, списки чисел тура в DoubleList (T111f8sg6, шаг дробления
// Options.cs); поведение разбора не менялось.
using System.Collections.Generic;

namespace DanceLab.Player
{
    /// <summary>Параметры командной строки игры (specs/player/player.md Contract).</summary>
    internal sealed class Options
    {
        public const string DefaultSeq = "gLO_sBM_cAll_d14_mLO5_ch02";

        /// <summary>Экранные состояния снимков до игры: единый перечень и валидация --game-state
        /// живут в ShotStates (T110y3g); имя сохранено на Options для MainWindow.Startup.cs
        /// (T111f8sg6).</summary>
        internal static readonly string[] PreGameShotStates = ShotStates.PreGameShotStates;

        // Разбор ключей вынесен в OptionsParser (T111f8sg6): точка входа с прежней сигнатурой.
        public static Options Parse(string[] args)
        {
            return OptionsParser.Parse(args);
        }

        public string Seq { get; internal set; } = DefaultSeq;

        /// <summary>kinect, nuitrack, nuitrack-native или nuitrack-ai (nuitrack то же, что nuitrack-ai).</summary>
        public string Tracker { get; internal set; } = "kinect";

        /// <summary>Стартовый режим окна (S16): probe (игра, по умолчанию) или scene (сцена сенсора).</summary>
        public string Mode { get; internal set; } = "probe";

        /// <summary>Оформление окна (S50): debug или game.</summary>
        public string Ui { get; internal set; } = "debug";

        /// <summary>Состояние игрового экрана или экранов до трека на снимке --shot (S57, S64/T68, S67/T71, S147/T109ld, S119/T109t1, S119/T109t2, T110y3b, T110y3a, T110y3g): play, pause, pause-menu, countdown, final, camera, camera-view-pause, stop-pose, library*, record, record-card, camera-view, main-menu, styles, records, records-page2 (S144/T110y3a), profiles, profile, profile-edit, profile-colours, profile-delete, history, history-page2 (S147/T110y3a), next-up, measures («Мерки» демо-профиля, T110y3g), scene-params, scene-params-empty, scene-setup, scene-setup-place (S128, T110af3b), scene-3d, scene-setup-low, scene-setup-done (S126, T110ac), settings (экран «Настройки», specs/player/settings.md, T110ae3), login*, login-duo*, record-duo, game-duo*, gesture-point, gesture-pause, voice-heard, tutorial-., два ракурса эталона two-views, two-views-duo, two-views-no-video (S131-S133, T109zb), экран «Ракурсы эталона» views, camera-view-second (S146, T109zc2); меню паузы pause-menu, экран положений на паузе camera-view-pause и поза остановки stop-pose — T109le (S101, S103, S148); полный перечень — ShotStates.PreGameShotStates и ShotStates.InGameShotStates, неизвестное значение — ошибка запуска.</summary>
        public string? GameState { get; internal set; }

        /// <summary>Число игроков (specs/player/duel.md, S12, T107c): 2 включает игру вдвоём
        /// с демонстрационными профилями без сенсора и без входа; 1 или без аргумента — как сегодня.</summary>
        public int Players { get; internal set; } = 1;

        /// <summary>Хранилище профилей запуска из --profiles <файл> (S68/T71); относительный путь от корня репозитория; без аргумента ProfileStore.DefaultPath.</summary>
        public string? Profiles { get; internal set; }

        /// <summary>Подмена пути демонстрационного файла настройки ракурсов (T112z-th, только для тестов):
        /// путь к appearance-demo.json вместо выбора по умолчанию; null — прежнее поведение
        /// (demo при --regress/--game-state, иначе рабочий appearance.json).</summary>
        public string? AppearanceDemoPath { get; internal set; }

        /// <summary>Стартовый ракурс (S13): c01..c09, null — ракурс видео эталона, без видео — умолчание
        /// c01 «актёр лицом в камеру» (раздел 13, T109b).</summary>
        public string? Camera { get; internal set; }

        /// <summary>Число ракурсов эталона (--views, specs/player/reference-views.md, S130, T109zb):
        /// 1 или 2; null — настройка из appearance.json (AppearanceStore.Load при старте окна).
        /// Для регрессий и снимков: перекрывает файл настройки.</summary>
        public int? Views { get; internal set; }

        /// <summary>Код камеры второго вида (--camera2, specs/player/reference-views.md, S132, T109zb):
        /// c01..c09; null — настройка из appearance.json. Для регрессий и снимков: перекрывает файл настройки.</summary>
        public string? Camera2 { get; internal set; }

        /// <summary>Стартовый зум кадра (S21): 1.0..3.0, null — умолчание слайдера 1.6.</summary>
        public double? Zoom { get; internal set; }

        /// <summary>Стартовая скорость (--speed, раздел 2 specs/player/sound.md, T106e):
        /// задаёт скорость до открытия записи, как выбор ступени в ряду «Скорость» карточки записи
        /// (та же величина, подсветка ступени на карточке и на игровом экране); null — как без аргумента.</summary>
        public double? Speed { get; internal set; }

        public bool NoSensor { get; internal set; }

        /// <summary>Путь к записи skeleton.jsonl (--replay, specs/player/replay.md, раздел «Игра»,
        /// T111b): игра по записи вместо живого сенсора; null — сенсор как обычно.</summary>
        public string? Replay { get; internal set; }

        /// <summary>Скорость воспроизведения записи (--replay-speed): число больше 0, по умолчанию 1.</summary>
        public double ReplaySpeed { get; internal set; } = 1.0;

        /// <summary>Играть запись по кругу (--replay-loop); флаг без значения.</summary>
        public bool ReplayLoop { get; internal set; }

        /// <summary>Ошибка разбора ключей запуска (T111b): текст в консоль, выход с кодом 2 до открытия окна.</summary>
        public string? ParseError { get; internal set; }

        /// <summary>Полный экран при любом запуске со снимком (--fullscreen, specs/player/fullscreen.md, S3); без значения.</summary>
        public bool FullScreen { get; internal set; }

        /// <summary>Демо-ритуал без сенсора (--ritual-demo, S71): синтетический человек повторяет призрака-руководителя.</summary>
        public bool RitualDemo { get; internal set; }

        public string? ShotPath { get; internal set; }

        /// <summary>Регрессионный сценарий за один запуск окна (T23, аудит P2.13, S57): media, ui, pregame (S66, T70), music (specs/player/sound.md, T91), catalog (T96) или duo (specs/player/duel.md, T107c).</summary>
        public string? Regress { get; internal set; }

        /// <summary>Тур (S34): каталог листов и отчётов из --tour; относительный путь — от корня репозитория.</summary>
        public string? Tour { get; internal set; }

        /// <summary>Тур по списку записей (T42): файл списка из --tour-set, одна запись на окно того же процесса.</summary>
        public string? TourSet { get; internal set; }

        /// <summary>Прогон по всей длине без окна (S49): каталог прогона из --scan; относительный — от корня репозитория.</summary>
        public string? Scan { get; internal set; }

        /// <summary>Таблица показателей по набору без окна (S65/T64): файл TSV из --stats; относительный — от корня репозитория.</summary>
        public string? Stats { get; internal set; }

        /// <summary>Проверка локальной модели для советов без окна (--advisor-check, T103d1, S9-S10).</summary>
        public bool AdvisorCheck { get; internal set; }

        /// <summary>Измерение позы остановки в эталонах без окна (--scan-stop-pose, T109l).</summary>
        public bool ScanStopPose { get; internal set; }

        /// <summary>Измерение: неподвижный игрок по всему каталогу (--scan-still,
        /// specs/player/scoring-motion.md): без окна, лог в %TEMP%\pg_longdance\scan-still.log.</summary>
        public bool ScanStill { get; internal set; }

        /// <summary>Печать параметров сцены из файла в консоль без окна (--scene-check, T109s).</summary>
        public bool SceneCheck { get; internal set; }

        /// <summary>Файл сцены для --scene-check (T109s); относительный путь — от корня репозитория;
        /// без значения — data/scene/scene.json.</summary>
        public string? SceneCheckPath { get; internal set; }

        /// <summary>Живая проверка модели советов в регрессии pregame (--live-advisor, T103d2b):
        /// раздел «Что потренировать дальше» делает один запрос к модели, исход — строкой журнала;
        /// без флага регрессия и снимки модель не запускают.</summary>
        public bool LiveAdvisor { get; internal set; }

        /// <summary>Включить отладочную запись (--journal, specs/player/debug-journal.md S9,
        /// T110ad1): и в проверочном запуске; вместе с --no-journal — ошибка запуска.</summary>
        public bool Journal { get; internal set; }

        /// <summary>Выключить отладочную запись (--no-journal, specs/player/debug-journal.md
        /// S9, T110ad1): и в обычном запуске; вместе с --journal — ошибка запуска.</summary>
        public bool NoJournal { get; internal set; }

        /// <summary>Печать журнала сеанса без окна (--journal-print &lt;путь&gt;, S10, T110ad1);
        /// путь сохраняется как есть (относительный считается от корня репозитория); null — ключа нет.</summary>
        public string? JournalPrint { get; internal set; }

        /// <summary>Окно скана в пикселях (S49) из --scan-window: ширина; умолчание — панель окна отладки.</summary>
        public double ScanWindowW { get; internal set; } = 617.667;

        /// <summary>Окно скана в пикселях (S49) из --scan-window: высота.</summary>
        public double ScanWindowH { get; internal set; } = 548.707;

        /// <summary>Моменты тура в секундах (S34) из --tour-times: только положительные конечные.</summary>
        public IReadOnlyList<double>? TourTimes { get; internal set; }

        /// <summary>Множители «Кадр» тура (S34) из --tour-zooms: зажаты в 1..3, порядок и повторы сохранены.</summary>
        public IReadOnlyList<double>? TourZooms { get; internal set; }

        public double ShotAfterSec { get; internal set; } = 8;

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
    }
}

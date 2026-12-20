using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    /// <summary>
    /// Окно пробного плеера (specs/player/trial.md): слева видео эталонного танцора со звуком (MediaElement,
    /// часы пробы = Position), справа 3D-сцена двух призраков с HUD. Кольцо кнопок камер (S13) меняет ракурс
    /// видео и камеры сцены призраков одной кнопкой (S19). Управление: Space пауза/плей (пауза — режим
    /// подгонки позы, S22: эталон застыл, живая подсветка и мгновенный процент позы), R рестарт с нуля.
    /// Финальный экран итогов трека (T20): по MediaEnded с оценкой — итоговый процент, грубые ошибки,
    /// покрытие, длительность; «Старт» = попытка, «К трекам» в библиотеку.
    /// Сторож триала (T19): nuitrack-сессия умерла (нет скелета дольше 5 с) — авто-рестарт Stop->Start,
    /// видео/оценка/эталон-призрак не останавливаются; калибровка ноги и пол сбрасываются только при
    /// смене трекера. Код-построенный UI по образцу tools/sensor_view.
    /// </summary>
    internal sealed partial class MainWindow : Window
    {
        /// <summary>Код возврата процесса тура (S34): 0 — PASS, 1 — FAIL; читает Program.Main.</summary>
        public static int TourExitCode { get; private set; }

        /// <summary>Столбцы tour.tsv (S34) ровно в порядке контракта.</summary>
        private static readonly string[] TourTsvColumns =
        {
            "seq", "source", "cam", "t", "zoom", "z", "zAutoTarget", "panX", "panY",
            "panAtLimitX", "panAtLimitY", "winW", "winH", "videoW", "videoH",
            "boxLeft", "boxTop", "boxRight", "boxBottom", "feetY", "boxCenterDx",
            "curLeft", "curTop", "curRight", "curBottom",
            "ghostLeft", "ghostTop", "ghostRight", "ghostBottom", "feetDy",
            "sceneOpaquePx", "curRootDx", "ghostRootDx",
        };

        // Статические кисти заморожены: RingIdle и Text стоят в сеттерах тёмного стиля кнопки
        // (CreateDarkButtonStyle), Style.Seal в окне на другом потоке пытается их заморозить и
        // инвалидирует элементы чужого потока — в параллельных тестах окна это гонка стилей
        // (T111f2b2); заморозка кисти не меняет показ.

        private static readonly Brush Panel = Frozen(new SolidColorBrush(Color.FromRgb(0x1b, 0x1c, 0x22)));
        private static readonly Brush Text = Frozen(new SolidColorBrush(Color.FromRgb(0xe6, 0xe6, 0xea)));
        private static readonly Brush RingIdle = Frozen(new SolidColorBrush(Color.FromRgb(0x2a, 0x2c, 0x34)));

        /// <summary>Заливка активной кнопки камеры (primary, как LeftColor в SkeletonCanvas).</summary>
        private static readonly Brush RingActive = Frozen(new SolidColorBrush(Color.FromRgb(0x42, 0xa5, 0xf5)));

        /// <summary>Тёмная подпись на выбранной (синей) кнопке камеры (S24): тёмный текст на синем.</summary>
        private static readonly Brush RingActiveText = Frozen(new SolidColorBrush(Color.FromRgb(0x10, 0x11, 0x14)));

        private Options opts; // не readonly: «Старт» из карточки меняет запись (specs/player/trial-pre-game.md, S66, T70)
        private readonly ComboBox trackerBox = new ComboBox { Width = 150, Margin = new Thickness(10, 8, 8, 8) };
        private readonly Button sensorButton = new Button { Content = "Старт сенсора", Width = 110, Margin = new Thickness(0, 8, 8, 8) };
        private readonly Button recordButton = new Button { Content = "Запись", Width = 90, Margin = new Thickness(0, 8, 8, 8) };

        // переключатель режимов одного окна (S16): «Проба» / «Сцена сенсора»
        private readonly TextBlock modeLabel = new TextBlock { Foreground = Text, Text = "Режим:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 8, 4, 8) };
        private readonly ComboBox modeBox = new ComboBox { Width = 140, Margin = new Thickness(0, 8, 8, 8) };

        // панель «Сцена сенсора» (S16): Front слева, Top справа, статистика снизу, текст без сессии
        private readonly SceneCanvas sceneFront = new SceneCanvas(false, "вид спереди (x, y)");
        private readonly SceneCanvas sceneTop = new SceneCanvas(true, "вид сверху (x, z)");
        private readonly TextBlock sceneStats = new TextBlock
        {
            Foreground = Text,
            Background = new SolidColorBrush(Color.FromRgb(0x1b, 0x1c, 0x22)),
            FontFamily = new FontFamily("Consolas"),
            FontSize = 15,
            FontWeight = FontWeights.Normal,
            LineHeight = 24,
            LineStackingStrategy = LineStackingStrategy.BlockLineHeight,
            Padding = new Thickness(14, 10, 14, 12),
            Margin = new Thickness(10, 0, 10, 10),
        };
        private readonly TextBlock sceneNoSensor = new TextBlock
        {
            Foreground = Text,
            FontSize = 22,
            Text = "сенсор не запущен",
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            IsHitTestVisible = false,
        };

        // вторая строка тулбара: управление воспроизведением (S12), отсчёт попытки (S14), ракурс (S13), скорость (S17)
        private readonly Button playButton = new Button { Content = "⏸ Пауза", Width = 100, FontSize = 20, Margin = new Thickness(10, 8, 8, 8) };
        private readonly Button restartButton = new Button { Content = "⟳ Рестарт", Width = 100, FontSize = 20, Margin = new Thickness(0, 8, 8, 8) };
        private readonly Button attemptButton = new Button { Content = "Попытка", Width = 100, FontSize = 20, Margin = new Thickness(0, 8, 8, 8) };
        private readonly TextBlock countdownLabel = new TextBlock { Foreground = Text, Text = "Отсчёт:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 8, 4, 8) };
        // S24: поле отсчёта — высота обычного поля, а не ряда тулбара
        private readonly ComboBox countdownBox = new ComboBox { Width = 70, Height = 40, FontSize = 18, VerticalAlignment = VerticalAlignment.Center, VerticalContentAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 8, 8, 8) };

        // кольцо камер (S13; ориентация T108e): кнопки ракурсов по окружности вокруг «танцора» —
        // вид сверху, камера 1 вверху (лицо), камера 5 внизу (спина), шаг 40°;
        // позиция кнопки на кольце = ракурс камеры, недоступные камеры (нет файла) не рисуются
        private const double CameraYawStepDeg = 40.0;

        /// <summary>Подсказка на стрелке танцора и её подписи (T108e, specs/player/trial-labels.md,
        /// строка «Центр кольца ракурса»); регрессии сверяют её с подсказкой элемента.</summary>
        private const string RingArrowToolTip = "Стрелка показывает, куда смотрит танцор: камера у острия видит лицо";

        /// <summary>
        /// Знак азимутов сцены: -1, подобран по данным. Реальные относительные азимуты AIST++ (setting7_1):
        /// c01 +180, c02 +135, c03 +92, c04 +42, c06 -45, c07 -89, c08 -135 — знак -1 даёт yaw = +40..+160 для
        /// c01..c04 и -40..-160 для c06..c09, совпадающие с видео (сверка формы скелета с keypoints2d; знак +1
        /// расходится по всем камерам).
        /// </summary>
        private const double CameraYawSign = -1.0;
        private readonly Canvas angleRing = new Canvas { Width = CameraRing.CanvasW, Height = CameraRing.CanvasH, Margin = new Thickness(10, 0, 14, 0), VerticalAlignment = VerticalAlignment.Center };
        private readonly List<Button> ringButtons = new List<Button>();

        /// <summary>Стрелка танцора в центре кольца (T108e): не кнопка и не цель жеста — для
        /// проверок регрессии.</summary>
        public FrameworkElement RingArrowElement => ringArrow;
        private System.Windows.Shapes.Path ringArrow = null!;
        private string? currentCamera;

        /// <summary>Выбранный игроком ракурс (c01…c09, specs/player/trial-catalog.md, раздел 13, T108b):
        /// null — не выбран. Пишут кнопки кольца игрового экрана (далее — карточка записи и голос),
        /// учитывается при загрузке записи: wanted = viewCamera ?? opts.Camera.</summary>
        private string? viewCamera;
        private readonly TextBlock speedLabel = new TextBlock { Foreground = Text, Text = "Скорость", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 8, 4, 8) };
        private readonly Slider speedSlider = new Slider { Width = 120, Minimum = 0.2, Maximum = 2.0, TickFrequency = 0.1, IsSnapToTickEnabled = true, SmallChange = 0.1, Value = 1.0, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 8, 8, 8) };
        private readonly TextBlock speedValue = new TextBlock { Foreground = Text, Text = "x1.0", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 8, 8, 8) };

        // Подпись звука в отладочной полосе рядом со значением скорости (specs/player/trial-sound.md, раздел 5,
        // T106b, S10): «Звук: подготовленный файл, 0,5×» или «Звук носителя, тон изменён»; на ступени 1
        // пустая. Отдельная от строки SetStatus (её перезаписывают сообщения); полоса bars в игре скрыта
        private readonly TextBlock soundValue = new TextBlock { Foreground = Text, Text = string.Empty, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 8, 12, 8) };

        // регулятор кадра (S21, T11): множитель поверх авто-зума видео (T12: авто-кадр по bbox танцора)
        // и зума сцены призраков; умолчание 1.0 (чистый авто-кадр); один слайдер меняет оба сразу (S19)
        private readonly TextBlock zoomLabel = new TextBlock { Foreground = Text, Text = "Кадр", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 8, 4, 8) };
        private readonly Slider zoomSlider = new Slider { Width = 120, Minimum = 1.0, Maximum = 3.0, TickFrequency = 0.1, IsSnapToTickEnabled = true, SmallChange = 0.1, Value = 1.0, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 8, 8, 8) };
        private readonly TextBlock zoomValue = new TextBlock { Foreground = Text, Text = "x1.0 × авто", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 8, 8, 8) };
        private readonly TextBlock countdownText = new TextBlock
        {
            Foreground = Text,
            Background = new SolidColorBrush(Color.FromArgb(0xb0, 0x10, 0x11, 0x14)),
            FontSize = 110,
            FontWeight = FontWeights.Bold,
            Padding = new Thickness(24),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            IsHitTestVisible = false,
            Visibility = Visibility.Collapsed,
        };
        private readonly DispatcherTimer countdownTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };

        // финальный экран итогов трека (T20, аудит P1.9): карточка по центру сцены призраков
        // (расположение как countdownText, панель шире), появляется при MediaEnded: с оценкой —
        // «Трек пройден» и итог; без оценки (lastScore null: --no-sensor, сенсор не видел танцора)
        // — карточка «Трек закончен» с подсказкой, что делать дальше (S28; specs/player/trial-labels.md,
        // раздел 5), конец трека не должен выглядеть как пауза. «Старт» = попытка (отсчёт, рестарт с нуля),
        // «К трекам» уводит в библиотеку; любой StartAttempt/RestartFromZero прячет, смена ракурса оверлей
        // сохраняет — финал можно рассматривать в другом ракурсе видео. Запись и сенсор оверлей не трогает.
        private static readonly Brush FinalCardBrush = new SolidColorBrush(Color.FromArgb(0xF0, 0x1b, 0x1c, 0x22));
        private readonly Border finalCard = new Border
        {
            Background = FinalCardBrush,
            BorderBrush = RingIdle,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(36, 26, 36, 26),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Visibility = Visibility.Collapsed,
        };
        private readonly TextBlock finalTitle = new TextBlock { Foreground = Text, Text = "Трек пройден", FontSize = 26, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 8) };
        private readonly TextBlock finalTotal = new TextBlock
        {
            Foreground = Text,
            FontSize = 72,
            FontWeight = FontWeights.Bold,
            TextAlignment = TextAlignment.Center,
            Margin = new Thickness(0, 0, 0, 12),
        };
        private readonly TextBlock finalStats = new TextBlock
        {
            Foreground = Text,
            FontSize = 18,
            TextAlignment = TextAlignment.Center,
            Margin = new Thickness(0, 0, 0, 18),
        };
        private readonly Button finalRetryButton = new Button { Content = "Старт", Width = 130, Height = 32, Margin = new Thickness(0, 0, 12, 0), Background = RingIdle, Foreground = Text };
        private readonly Button finalCloseButton = new Button { Content = "К трекам", Width = 130, Height = 32, Background = RingIdle, Foreground = Text };

        // Отладочная карточка итога игры вдвоём (trial-duel, раздел 4 «Итог», T107d): две колонки —
        // имя, титул, процент и статистика каждого игрока, длительность общая; соло показывает
        // прежний стек (finalSoloStack), шрифты и отступы те же
        private readonly StackPanel finalSoloStack = new StackPanel();
        private readonly Grid finalDuoGrid = new Grid { Visibility = Visibility.Collapsed };
        private readonly TextBlock[] finalDuoNames =
        {
            new TextBlock { Foreground = Text, FontSize = 20, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 8) },
            new TextBlock { Foreground = Text, FontSize = 20, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 8) },
        };
        private readonly TextBlock[] finalDuoTitles =
        {
            new TextBlock { Foreground = Text, FontSize = 26, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 8) },
            new TextBlock { Foreground = Text, FontSize = 26, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 8) },
        };
        private readonly TextBlock[] finalDuoBigs =
        {
            new TextBlock { Foreground = Text, FontSize = 72, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 12) },
            new TextBlock { Foreground = Text, FontSize = 72, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 12) },
        };
        private readonly TextBlock[] finalDuoStats =
        {
            new TextBlock { Foreground = Text, FontSize = 18, TextAlignment = TextAlignment.Center },
            new TextBlock { Foreground = Text, FontSize = 18, TextAlignment = TextAlignment.Center },
        };
        private readonly TextBlock finalDuoDuration = new TextBlock { Foreground = Text, FontSize = 18, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 18, 0, 0) };

        private double finalDurationSec; // длительность трека, ClockSeconds на момент MediaEnded

        // Сумма и счётчик покрытий оценённых кадров одного игрока (T20): TrialScore.Coverage —
        // покрытие последнего сравнения, не среднее, поэтому копятся по кадрам. Одиночная игра
        // держит их в soloBody, у окна прежние имена полей (T107d); игрок пары — своё в PlayerRun.
        private double coverageSum { get => soloBody.CoverageSum; set => soloBody.CoverageSum = value; }
        private int coverageCount { get => soloBody.CoverageCount; set => soloBody.CoverageCount = value; }

        private LiveRecorder? recorder;
        private readonly TextBlock status = new TextBlock { Foreground = Text, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 12, 0), MaxWidth = 640, TextTrimming = TextTrimming.CharacterEllipsis };
        private readonly ScaleTransform videoZoom = new ScaleTransform(1.0, 1.0); // зум кадра видео (S21), ведёт авто-кадр × слайдер на тике
        private readonly TranslateTransform videoPan = new TranslateTransform(); // авто-панорама видео (S21, T12), ведёт следящий кадр
        private readonly MediaElement media = new MediaElement { Stretch = Stretch.Uniform, LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close, ScrubbingEnabled = true };

        // Подготовленный звук игровых ступеней скорости (specs/player/trial-sound.md, раздел 4, T106b):
        // второй элемент воспроизведения играет файл вариантов data/derived/music-speed/<ступень>/<имя>.wav
        // всегда со скоростью 1. Свёрнутый (Collapsed) внутри videoPanel: WPF MediaElement открывает
        // файл только в визуальном дереве (прогон T106b 05:41: вне дерева MediaOpened не приходит
        // вовсе); в shell не добавляется, ничего не рисует и не меняет раскладку. Применяет и снимает
        // его один метод ApplySpeedSound (чтобы состояния не разошлись), за временем трека ведёт
        // тик окна — TrackSpeedSound
        private readonly MediaElement speedMedia = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close, ScrubbingEnabled = true, Visibility = Visibility.Collapsed };
        private string? speedSoundFile;        // открытый файл вариантов; null — подготовленный звук не активен
        private double speedSoundStep = 1.0;   // ступень, на которой открыт файл вариантов
        private bool speedSoundOpened;         // speedMedia сообщил открытие текущего файла
        private string? speedSoundFailedFile;  // цель, чьё открытие не удалось: MediaFailed или таймаут (S10);
        private double speedSoundFailedStep;   // повторное применение той же цели не предпринимается
        private string? speedSoundFailMessage; // причина последней неудачи открытия (диагностика регрессий)
        private DateTime speedSoundAppliedUtc; // момент начала открытия текущей цели (для таймаута)
        private string? speedSoundPendingSource; // файл, чьё открытие отложено до следующего тика (квирк смены носителя)
        private int speedMediaOpenedCount;     // счётчик MediaOpened speedMedia (диагностика регрессий)
        private int speedMediaFailedCount;     // счётчик MediaFailed speedMedia (диагностика регрессий)
        private int speedSoundRetries;         // переоткрытия текущей цели без события открытия
        private const double SpeedSoundOpenTimeoutSec = 3.0; // как шаг сторожа музыки
        private const int SpeedSoundOpenRetries = 5;         // как лимит сторожа музыки
        private readonly System.Diagnostics.Stopwatch restartDiagClock = new System.Diagnostics.Stopwatch(); // T106h: время от «Сначала»
        private readonly List<string> restartDiagLines = new(); // T106h: таймлайн после «Сначала», сливается в лог регрессии
        private int restartDiagRun;            // T106h: номер «Сначала» в сеансе окна
        private DateTime restartClockGuardUtc; // T106h: момент «Сначала» у музыки — окно защиты часов от скачка переоткрытия
        private DateTime restartClockStartUtc = DateTime.MinValue; // T106h: когда часы трека пошли с нуля после «Сначала»
        private int restartClockFixes;         // T106h: сколько возвратов позиции за окно (диагностика)

        /// <summary>Панель видео: видимое окно следящего кадра (высота окна для клампа и центра панорамы).</summary>
        private readonly Grid videoPanel = new Grid { Background = new SolidColorBrush(Color.FromRgb(0x0a, 0x0b, 0x0e)), Margin = new Thickness(10, 0, 5, 10), ClipToBounds = true };
        private readonly GhostCanvas ghost = new GhostCanvas { UserAtReferenceRoot = true }; // фигура игрока у корня эталона (S123, T110g)

        /// <summary>Панель сцены: призрак + HUD + оверлеи; её снимает тур (S34) вместе с HUD.</summary>
        private readonly Grid ghostPanel = new Grid { Margin = new Thickness(5, 0, 10, 10) };

        // --- Второй вид эталона (specs/player/trial-reference-views.md, S131-S133, S135, S136, T109zb):
        // окно поменьше в правом нижнем углу панели сцены — видео второй камеры (media2) или призрак
        // эталона под углом второй камеры (secondGhost); ведение за основным носителем —
        // UpdateSecondView на тике, часы трека остаются media.Position ---
        private int viewCount = 1;                // 1 или 2 ракурса эталона (S130): appearance.json, --views перекрывает

        /// <summary>Путь файла настройки вида (T109zc): обычный запуск — AppearanceStore.DefaultPath,
        /// регрессия и снимки состояний — data/preview/appearance-demo.json (рабочий файл не пишется).</summary>
        private string appearancePath;

        /// <summary>Настройка игры (specs/player/trial-settings.md, T110ae2): время удержания позы
        /// и жеста. Читается при старте, меняется экраном «Настройки» (ApplyTuning), действует
        /// сразу — потребители читают HoldSec на каждом шаге (S3).</summary>
        private TuningSettings tuning = TuningSettings.Default;

        /// <summary>Путь файла настройки (S4, S6): обычный запуск — TuningStore.DefaultPath,
        /// регрессия и снимки состояний — data/preview/tuning-demo.json (рабочий файл не пишется).</summary>
        private string tuningPath;

        /// <summary>Общие параметры позы остановки (S3): один экземпляр на трекеры обучения и
        /// танца, индикатор кольца и StopPoseSearch; HoldSec держит настройку.</summary>
        private readonly StopPoseParams stopPoseParams = new StopPoseParams();

        /// <summary>Наставник ритуала в темпе настройки (S3): один экземпляр на ритуал,
        /// пересоздаётся в ApplyTuning.</summary>
        private RitualLeader ritualLeader = new RitualLeader(TuningSettings.DefaultHoldSec);
        private string secondViewCamera = "c03";  // камера второго вида (S132): appearance.json, --camera2 перекрывает
        private bool media2Ok;                    // носитель второго вида открыл свой файл
        private int secondViewCorrections;        // счётчик исправлений позиции media2 (диагностика, S131)
        private string? currentVideoFile2;        // открытый файл второй камеры; null — режим призрака (S133)

        /// <summary>Носитель второго вида: без звука всегда (IsMuted и Volume 0), Manual, Uniform —
        /// как основной, но никогда не источник времени и не звука.</summary>
        private readonly MediaElement media2 = new MediaElement { Stretch = Stretch.Uniform, LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close, ScrubbingEnabled = true, IsMuted = true, Volume = 0 };

        /// <summary>Призрак второго вида (S133): только эталон под углом второй камеры — без пола,
        /// подписей, стрелки направления и человека.</summary>
        private readonly GhostCanvas secondGhost = new GhostCanvas { ShowFloor = false, ShowLabels = false, ShowDirectionArrow = false };

        /// <summary>Рамка окна второго вида: 2 пикселя PanelBorder, фон как у панели видео.</summary>
        private readonly Border secondViewBorder = new Border
        {
            BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
            BorderThickness = new Thickness(2),
            Background = new SolidColorBrush(Color.FromRgb(0x0a, 0x0b, 0x0e)),
        };

        /// <summary>Подпись окна второго вида («Ракурс N», словарь trial-labels.md): в игре число,
        /// в отладке код камеры плюс расхождение видов в секундах.</summary>
        private readonly TextBlock secondViewLabel = new TextBlock
        {
            Foreground = Text,
            FontSize = 12,
            Margin = new Thickness(4, 2, 0, 0),
            Padding = new Thickness(4, 1, 4, 1),
            Background = new SolidColorBrush(Color.FromArgb(0xb0, 0x10, 0x11, 0x14)),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            IsHitTestVisible = false,
        };

        /// <summary>Панель второго вида внутри ghostPanel: правый нижний угол, ширину и высоту
        /// (16:9) ведёт UpdateSecondView; сквозные жесты не ловит. Прячется при одном ракурсе (S136).</summary>
        private readonly Grid secondViewPanel = new Grid
        {
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 8, 8),
            IsHitTestVisible = false,
            Visibility = Visibility.Collapsed,
        };

        /// <summary>Игровое оформление (S50-S56): полосы HUD и слой над сценой; в отладке скрыты.</summary>
        private readonly GameChrome game = new GameChrome();

        /// <summary>Экраны до трека (specs/player/trial-pre-game.md, S64, T68): шапка и библиотека.</summary>
        private readonly PreGameChrome preGame = new PreGameChrome();
        private RitualTracker ritual; // создаётся в конструкторе в темпе настройки (T110ae2)
        private double ritualT;                                   // часы ритуала, секунды
        private double leaderT;                                   // часы призрака-руководителя, секунды
        private ProfileMatch ritualMatch = new ProfileMatch(null, 0.0);
        private BodyMeasures? ritualMeasures;
        private RitualState lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
        private bool ritualFinished;                              // Done обработан
        private bool ritualDemo;                                  // демо-человек вместо сенсора
        private bool ritualFrozen;                                // часы стоят (снимки состояний)
        private string? remeasureProfileId { get => Profiles.remeasureProfileId; set => Profiles.remeasureProfileId = value; }
        private DateTime ritualLastTickUtc = DateTime.MinValue;
        private double leaderAbsentSec;                             // человека нет, секунды (часы призрака)
        private double ritualDoneT;                                 // часы ритуала в момент завершения
        private bool ritualDemoStand;                               // демо-человек стоит неподвижно (таймаут)

        /// <summary>Верхняя граница прогона демо-ритуала в регрессиях и снимках (секунды
        /// ритуала, T110v): конец расписания руководителя, задержка демо-человека, удержание
        /// счёта, устаканивание и запас. Считается от настройки при обращении (T110ae2):
        /// смена удержания поднимает её сама; циклы с прерыванием (середина счёта,
        /// Done, таймаут) выходят раньше границы.</summary>
        private double RitualDemoLimitSec => ritualLeader.DurationSec + RitualDemo.LagSec
            + tuning.HoldSec + RitualTracker.SettleSec + 2.0;

        /// <summary>Верхняя граница прогона демо-ритуала до таймаута (секунды ритуала, T110v):
        /// TimeoutSec с запасом на перестановку часов призрака; цикл выходит по TimedOut.</summary>
        private const double RitualTimeoutLimitSec = RitualTracker.TimeoutSec + RitualTracker.GraceSec + 2.0;

        // --- Режим «Два игрока» (specs/player/trial-duel.md, раздел 4, T107c) ---

        /// <summary>Игра вдвоём (trial-duel, S1-S3, T107c): поднимается «Играть вдвоём», правый
        /// игрок живёт только здесь — хранилище профилей не меняется.</summary>
        private bool duo;

        /// <summary>Число игроков для запуска попытки (trial-duel, раздел 4): 1 или 2; по умолчанию 2 при duo.</summary>
        private int playersCount = 1;

        /// <summary>Игроки пары: индекс 0 — левое место, 1 — правое (trial-duel, раздел 4, T107c).</summary>
        private readonly PlayerRun[] duoPlayers = { new PlayerRun(), new PlayerRun() };

        /// <summary>Идентификаторы демо-людей входа вдвоём (синтетика снимков и регрессии, не сенсор).</summary>
        private const int DuoDemoLeftId = 9001;

        private const int DuoDemoRightId = 9002;

        /// <summary>Демо-вход вдвоём (состояния снимков login-duo и регрессия duo): два демо-человека по сторонам.</summary>
        private bool duoLoginDemo;

        /// <summary>Отказ на вопросе «Играем вдвоём?» (trial-duel-change, T110z1, S13): «нет»
        /// запоминается, пока в кадре двое и больше; людей меньше двух — сбрасывается, вопрос
        /// появится снова (S14).</summary>
        private bool duoConfirmDeclined;

        /// <summary>Места входа вдвоём: тела кадра раскладывает PlayerSlots (trial-duel, раздел 4).</summary>
        private PlayerSlots loginSlots = new PlayerSlots();

        /// <summary>Места игроков на попытке (trial-duel, раздел 4 «Ход попытки», T107d): экземпляр
        /// попытки, отдельный от мест входа; стороны и тела закреплены на старте попытки.</summary>
        private readonly PlayerSlots attemptSlots = new PlayerSlots();

        /// <summary>Счёт «Три счёта» входа вдвоём: экземпляр на место (trial-duel, раздел 4);
        /// создаётся в конструкторе в темпе настройки (T110ae2).</summary>
        private readonly RitualTracker[] duoRitual;

        private readonly RitualState[] duoRitualState =
        {
            new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false),
            new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false),
        };

        private readonly ProfileMatch[] duoRitualMatch =
        {
            new ProfileMatch(null, 0.0),
            new ProfileMatch(null, 0.0),
        };

        private readonly BodyMeasures?[] duoRitualMeasures = { null, null };

        private readonly bool[] duoRitualFinished = { false, false };

        /// <summary>Профили, закреплённые за местами (trial-duel, раздел 4, T107c2): узнанный
        /// сам при конце счёта, «Это я», выбранный или созданный; «Играть вдвоём» — только
        /// когда закреплены оба. null — место ещё без профиля.</summary>
        private UserProfile?[] duoSlotProfiles => Profiles.duoSlotProfiles;

        /// <summary>Место, ждущее выбор профиля на экране профилей (T107c2): 0 — левое, 1 — правое.</summary>
        private int? duoSlotChoosing { get => Profiles.duoSlotChoosing; set => Profiles.duoSlotChoosing = value; }

        /// <summary>Место, ждущее новый профиль на карточке создания (T107c2): 0 — левое, 1 — правое.</summary>
        private int? duoSlotCreating { get => Profiles.duoSlotCreating; set => Profiles.duoSlotCreating = value; }

        /// <summary>Смотрители головы мест входа вдвоём (T110aa, S18): по одному на место,
        /// кивок и покачивание читаются у тела своего места — чужой кивок место не переключает.</summary>
        private readonly HeadAnswerTracker[] duoHead = { new HeadAnswerTracker(), new HeadAnswerTracker() };

        /// <summary>Вопрос «войти одному?» в строке места (T110aa, S21): покачивание места
        /// с профилем показывает вопрос, кивок этого места входит одним, повторное покачивание
        /// снимает. Снимается при закреплении профиля места и при сбросе входа (смена режима).</summary>
        private bool[] duoSoloAsked => Profiles.duoSoloAsked;

        /// <summary>Вариант узнавания демо-входа вдвоём (снимки и регрессия, T107c2): обычный —
        /// «Аня» слева и «Гость» справа; правый без совпадения — «выберите профиль»; правый
        /// с предложением — «похоже, вы Гость». В живом входе не действует.</summary>
        private enum DuoDemoMatchKind
        {
            Normal,

            RightNoMatch,

            RightSuggest,
        }

        private DuoDemoMatchKind duoDemoMatchKind = DuoDemoMatchKind.Normal;

        /// <summary>Последние виды мест входа вдвоём (T107c2): строки и кнопки панели можно
        /// пересчитать вне тика (после закрепления профиля, смены режима).</summary>
        private SlotView[] lastDuoViews =
        {
            SlotView.Empty(PlayerSide.Left),
            SlotView.Empty(PlayerSide.Right),
        };

        private readonly Dictionary<int, ReconstructedPose> lastDuoPoses = new Dictionary<int, ReconstructedPose>();

        private double lastDuoFloor;

        private double duoLeaderAbsentSec;                          // на входе вдвоём: людей нет, секунды

        // --- Игровой экран вдвоём (trial-duel, раздел 4, S4-S6, T107e) ---

        /// <summary>Центральная область игрового экрана (была локальная переменная конструктора):
        /// сетка views, сетка трёх колонок duoViews, сцена сенсора и оверлей игры.</summary>
        private readonly Grid mainArea = new Grid();

        /// <summary>Сетка трёх колонок игрового экрана вдвоём (trial-duel, S4, T107e): зоны
        /// игроков по DuoLayout.Layout с разделителями, в центре — панели видео/сцены;
        /// вместо views при DuoAttemptOn, размеры пересчитываются на каждом тике.</summary>
        private readonly Grid duoViews = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Центральная колонка duoViews: то же, что колонка видео одиночной игры —
        /// панель сцены с призраком эталона, поверх неё панель видео, когда запись с видео.</summary>
        private readonly Grid duoCenter = new Grid();

        /// <summary>Зоны игроков (trial-duel, S5, T107e): строка «имя NN%» и холст с бледным
        /// эталоном и призраком игрока; панель заполняет свою колонку целиком (ширины колонок
        /// равны точно), поле 2 пикселя у разделителя несёт холст.</summary>
        private readonly Grid duoLeftZone = new Grid();
        private readonly Grid duoRightZone = new Grid();
        private readonly GhostCanvas zoneGhostLeft = new GhostCanvas();
        private readonly GhostCanvas zoneGhostRight = new GhostCanvas();

        // Призраки для безоконных тестов (S123, T110g): переключатель UserAtReferenceRoot включён
        // только у призрака игрового экрана; у второго вида и зон игры вдвоём выключен (T110k:
        // вид зоны центрируется по настоящему корню игрока, trial-duel T107f).
        internal GhostCanvas GameGhost => ghost;

        internal GhostCanvas SecondGameGhost => secondGhost;

        internal GhostCanvas DuoZoneGhostLeft => zoneGhostLeft;

        internal GhostCanvas DuoZoneGhostRight => zoneGhostRight;

        /// <summary>Разделители трёх частей (trial-duel, S4, T107e): линии по 2 пикселя
        /// цветом линий игрового оформления, позиции — LeftDividerX и RightDividerX DuoLayout.</summary>
        private readonly Canvas duoDividerLayer = new Canvas { IsHitTestVisible = false };
        private readonly System.Windows.Shapes.Rectangle duoLeftDivider = new System.Windows.Shapes.Rectangle
        {
            Width = DuoLayout.DividerPx,
            Fill = GameStyle.Solid(GameStyle.PanelBorder),
        };
        private readonly System.Windows.Shapes.Rectangle duoRightDivider = new System.Windows.Shapes.Rectangle
        {
            Width = DuoLayout.DividerPx,
            Fill = GameStyle.Solid(GameStyle.PanelBorder),
        };

        /// <summary>Отставание правого демонстрационного игрока, секунд (trial-duel, S12, T107e):
        /// контракт уточнён по T107d — при 0,3 с скорер почти догонял (разница 1-2 %).</summary>
        private const double DuoDemoLagSec = 2.0;

        /// <summary>Окно экспоненциального сглаживания оси середины зоны, секунд
        /// (trial-duel, S5, T107e): положение игрока по горизонтали плывёт мягко.</summary>
        private const double ZoneSmoothWindowSec = 1.0;

        /// <summary>Сглаженное положение игрока по горизонтали, м (та же ось, что у корня эталона),
        /// и признак «первый кадр игрока уже был»: до него ось середины — корень эталона.</summary>
        private readonly double[] zoneAxisM = new double[2];
        private readonly bool[] zoneAxisValid = new bool[2];
        private DateTime zoneAxisUtc = DateTime.MinValue; // момент прошлого шага сглаживания осей

        /// <summary>Сколько секунд место должно пустовать, прежде чем в зоне покажется подсказка
        /// «игрока не видно» (trial-duel, S8, T107f): чтобы не мигать на одиночных пропущенных кадрах.</summary>
        private const double DuoLostHintSec = 1.0;

        /// <summary>Тело правого демонстрационного игрока (S12, T107f): null — тело убрано (регрессия
        /// потери и состояние снимка game-duo-lost), число — идентификатор, каким оно вернулось.
        /// Меняет метод SetDuoDemoRightBody; читает AttemptBodySpots.</summary>
        private int? duoDemoRightBodyId = DuoDemoRightId;

        /// <summary>Идентификатор, с которым правое демонстрационное тело возвращается в регрессии
        /// потери (S8, T107f): сенсор мог выдать вернувшемуся человеку новый идентификатор.</summary>
        private const int DuoDemoReturnId = 9003;

        /// <summary>Поправка пола эталона (S32, T107f2): считается в LoadRecord, опускает призрак
        /// эталона на пол (SetGroundShift) и вычитается из высоты корня демонстрационных кадров
        /// игроков (DemoFrameOnFloor) — демонстрационный игрок стоит на том же полу.</summary>
        private double referenceGroundShift;

        /// <summary>Места для жестов на экранах до трека (trial-duel, S10, T107f): тела кадра идут
        /// через тот же PlayerSlots.Update на тиках меню; попытка ещё не идёт, attemptSlots не тикает.</summary>
        private readonly PlayerSlots gestureMenuSlots = new PlayerSlots();

        /// <summary>Часы мест жестов, секунды: монотонные, для EmptySinceSec мест меню.</summary>
        private double gestureMenuSec;

        /// <summary>Игрок пары (specs/player/trial-duel.md, раздел 4, T107c): сторона, профиль, имя,
        /// тело, мерки и длина ноги из профиля, время потери; личное состояние человека (калибровка,
        /// разворот взгляда, счётчик оценки, накопители покрытия, признак «попытка в ходу») — в
        /// унаследованном UserBody (T107d).</summary>
        private sealed class PlayerRun : UserBody
        {
            public PlayerSide Side;

            public string? ProfileId;

            public string Name = string.Empty;

            public int? BodyId;

            public BodyMeasures? Measures;

            public double LegM;

            /// <summary>Время трека первого пустого тика игрока (S8, T107f2): подсказка «игрока
            /// не видно» считается по нему, не по времени пустоты места EmptySinceSec — то
            /// переживает «Сначала». null — тело в кадре; обнуляется в StartDuoAttempt и при
            /// возврате тела.</summary>
            public double? LostSinceSec;

            // Результат последнего тика для зоны игрока (trial-duel, S5, T107e): сравнение из
            // StepUserBody; места нет — сравнение сбрасывается, призрак в зоне не рисуется.
            // Канонический кадр того же тика — унаследованный UserBody.LastFrame.
            public TrialComparison? LastComparison;
        }

        /// <summary>
        /// Журнал окна (specs/player/trial-labels.md, S3, раздел 5): куда уходят строки Say из кода
        /// окна; в обычном прогоне журнала нет (null — строка не пишется), регрессия pregame
        /// подставляет свой Say, и строки попадают в её лог.
        /// </summary>
        private Action<string>? saySink;

        /// <summary>Приветствие узнанного держится столько секунд часов ритуала, затем вход выполняется сам (S60).</summary>
        private const double GreetHoldSec = 2.0;

        /// <summary>Жесты (specs/player/trial-gesture-menu.md, редакция 2, S72-S77): курсор строго за рукой,
        /// выбор по ореолу, нажатие кивком, покачивание.</summary>
        private readonly GestureController gestures = new GestureController();

        // Листание у края экрана (specs/player/trial-gesture-menu.md, «Листание у края экрана»,
        // T110x; правило T110y3a): рука за краем окна держится время удержания из настроек —
        // страница переворачивается, зона начинается за краем дальше GestureTracker.PageEdgeZone
        // доли ширины. Константа зоны живёт в ядре (specs/player/trial-gesture-menu.md, блок
        // T110x), локальных копий у окна больше нет; HoldSec листалки обновляет ApplyTuning.

        /// <summary>Листание у края листаемых экранов (T110y2, S149): на экране один листаемый
        /// список — один EdgePager; Reset при входе на экран. Покой руки — LastPointing
        /// основного контроллера жестов (второго трекера нет, пункт 10 брифа).</summary>
        private readonly EdgePager edgePager; // создаётся в конструкторе с удержанием из настройки (T110ae2)

        /// <summary>Экран положений паузы был листаемым на прошлом тике (правка T110y2f):
        /// смена входа-выхода сбрасывает EdgePager, прогресс у края не переносится.</summary>
        private bool _pauseCameraList;

        /// <summary>Слой жестов поверх обеих ступеней окна (S74, S75).</summary>
        private readonly GestureOverlay gestureOverlay = new GestureOverlay();

        /// <summary>Сцена комнаты (specs/player/trial-scene.md, S110): загружена при старте окна; экран сцены ведёт курсор жеста (S115). В регрессиях и на снимках читается data/preview/scene-demo.json, иначе data/scene/scene.json.</summary>
        private SceneSettings scene = SceneSettings.Empty;

        /// <summary>Файл сцены этого запуска (S110, T109s): туда же окно пишет сцену после ритуала и проверки.</summary>
        private string scenePath = string.Empty;

        /// <summary>Азимут корпуса игрока в стойке (S111, T109s): heading канонического корня, радианы;
        /// NaN — стойки ещё не было.</summary>
        private double ritualFacingRad = double.NaN;

        /// <summary>Корень игрока в стойке (S111, T109s), м; null — стойки ещё не было.</summary>
        private DanceLab.Core.Scene.Vec3? ritualRootPos;

        /// <summary>Через сколько секунд после таймаута ритуал начинается сам (S111, на глаз).</summary>
        private const double RitualRestartSec = 1.5;

        /// <summary>Подсказка после таймаута ритуала (S111, T109s).</summary>
        private const string RitualRestartHint = "Встаньте в кадр и повторите";

        /// <summary>Точки быстрой проверки на экране (S114, T109s): левый верхний квадрант,
        /// правый нижний, центр; u — 0 левый край, v — 0 низ.</summary>
        private static readonly (double U, double V)[] SceneCheckPoints = { (0.25, 0.75), (0.75, 0.25), (0.5, 0.5) };

        /// <summary>Допуск средней ошибки быстрой проверки, м: не больше — сцена верна (S114, на глаз).</summary>
        private const double SceneCheckTolM = 0.10;

        /// <summary>Сколько секунд итог быстрой проверки стоит с результатом, потом меню
        /// открывается само (S126, T110ac).</summary>
        private const double SceneCheckDoneSec = 3.0;

        /// <summary>Быстрая проверка сцены идёт (S114, T109s).</summary>
        private bool sceneCheckActive;

        /// <summary>Номер подсвеченной точки быстрой проверки, 0..2.</summary>
        private int sceneCheckIndex;

        /// <summary>Ошибки зафиксированных точек, м (S114).</summary>
        private readonly double[] sceneCheckErrors = new double[SceneCheckPoints.Length];

        /// <summary>Часы быстрой проверки (S114, T110s3): ведут кадры трекера руки и удержания
        /// приёма — те же часы, что копят удержание.</summary>
        private double sceneCheckClock;

        /// <summary>До каких часов проверки итог простоя стоит на экране, затем меню само
        /// (S126, T110ac); итога нет — −1.</summary>
        private double sceneCheckDoneUntil = -1.0;

        /// <summary>Трекер руки быстрой проверки (S114, T110s3): тот же GestureTracker, что на
        /// шаге показов полной настройки (T110s2); даёт признак остановки и точку остановки.</summary>
        private readonly GestureTracker sceneCheckTracker = new GestureTracker();

        /// <summary>Приём показа быстрой проверки (S114, T110s3): тот же счётчик удержаний, что
        /// в полной настройке (SceneSetupShowAccept, T110s2) — время удержания из настроек,
        /// сброс при дрейфе больше 3 градусов. Порог задаёт конструктор из настройки (T110ae2).</summary>
        private readonly SceneSetupShowAccept sceneCheckAccept = new(TuningSettings.DefaultHoldSec, SceneSetupHoldDriftDeg);

        // --- Полная настройка сцены (specs/player/trial-scene.md, S112, S113, T110s2): диагональ,
        // итеративная калибровка по пяти точкам на экране: круги показов из трёх мест, поправки, предел кругов (T110af3b). ---

        /// <summary>Точки калибровки в долях игрового поля в порядке показа (S112, T110s2):
        /// центр, левая верхняя, правая верхняя, правая нижняя, левая нижняя; отступ 0,15 на глаз.</summary>
        private static readonly (double U, double V)[] SceneSetupTargets =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        /// <summary>Сдвиг направления точки остановки за удержание больше этого — удержание
        /// начинается заново, градусы (S112, на глаз). Порог удержания показа — время
        /// удержания из настроек (specs/player/trial-settings.md, S1, T110ae2); прежняя
        /// константа SceneSetupRayHoldSec удалена.</summary>
        private const double SceneSetupHoldDriftDeg = 3.0;

        /// <summary>Смещение игрока для зон мест настройки (S128, на глаз): влево и вправо —
        /// не меньше этого от центра, зона центра — не дальше разности с гистерезисом (T110af3b).</summary>
        private const double SetupPlaceShiftM = 0.40;

        /// <summary>Гистерезис зоны места (S128, на глаз): показы места принимаются, пока игрок
        /// не вышел из зоны больше чем на это (T110af3b).</summary>
        private const double SetupPlaceHysteresisM = 0.10;

        /// <summary>Сколько секунд игрок непрерывно стоит в зоне места, чтобы начались показы
        /// (S128, на глаз; T110af3b).</summary>
        private const double SetupPlaceSettleSec = 1.0;

        /// <summary>Сколько кругов настройки отводится; дальше — «Точность низка» (S113, на глаз; T110af3b).</summary>
        private const int SetupMaxRounds = 2;

        /// <summary>Задержка кива без выбранной кнопки на шаге «Точность низка» (S130, на глаз):
        /// сразу после показа игрок ещё двигается (T110af3b).</summary>
        private const double AccuracyLowNodDelaySec = 1.5;

        /// <summary>Сколько секунд держится строка «Поправка внесена…» перед вторым кругом (S113, на глаз).</summary>
        private const double SceneSetupPauseSec = 4.0;

        /// <summary>Сколько секунд шаг итога настройки ждёт кивок или кнопку «Готов»,
        /// потом меню открывается само (S126, T110ac).</summary>
        private const double SceneSetupDoneSec = 4.0;

        /// <summary>Этапы полной настройки сцены (S112, S113, T110s2; шаг места S128, T110af3b).</summary>
        private enum SceneSetupStage
        {
            Diagonal,

            Ready,

            Place,

            Points,

            Retry,

            AccuracyLow,

            Done,
        }

        /// <summary>Места круга настройки (S113, S128, T110af3b): центр — где игрок показывал
        /// первое место, лево и право — шаг в сторону от центра.</summary>
        private enum SceneSetupPlace
        {
            Center,

            Left,

            Right,
        }

        /// <summary>Полная настройка идёт (S112, T109t2).</summary>
        private bool sceneSetupActive;

        private SceneSetupStage sceneSetupStage = SceneSetupStage.Diagonal;

        /// <summary>Диагональ выбранного шага полной настройки, дюймы; до «Дальше ›» — null.</summary>
        private double? sceneSetupDiagonal;

        /// <summary>Принятые показы всех мест по порядку (S113): показы копятся, решатель идёт по всем сразу.</summary>
        private readonly List<ScreenAim> sceneSetupAims = new();

        /// <summary>Принятые показы текущего места (S113): сбрасываются, когда решатель не сошёлся.</summary>
        private readonly List<ScreenAim> sceneSetupPassAims = new();

        /// <summary>Круг настройки, 1..SetupMaxRounds (S113, T110af3b): круг — три места, центр, лево, право.</summary>
        private int sceneSetupRound = 1;

        /// <summary>Место круга, показы которого идут или в зону которого игра требует сместиться
        /// (S113, S128, T110af3b).</summary>
        private SceneSetupPlace sceneSetupPlace = SceneSetupPlace.Center;

        /// <summary>Номер подсвеченной точки места, 0..4 (S112).</summary>
        private int sceneSetupPoint;

        /// <summary>Экран, действовавший в текущем месте: начальное приближение решателя (S112).</summary>
        private ScreenPlane? sceneSetupActing;

        /// <summary>Экран прошлого решения: действует после поправки (S113).</summary>
        private ScreenPlane? sceneSetupSolved;

        /// <summary>Среднее смещение показов прошлого сошедшегося места, м (S113).</summary>
        private double sceneSetupLastMeanM = double.NaN;

        /// <summary>Центр настройки (S128, T110af3b): X и Z середины плеч игрока, среднее по
        /// принятым показам центра первого круга; не определён — NaN.</summary>
        private double sceneSetupCenterX = double.NaN;

        /// <summary>Z центра настройки (S128, T110af3b); не определён — NaN.</summary>
        private double sceneSetupCenterZ = double.NaN;

        /// <summary>Середины плеч кадров принятых показов центра первого круга (S128, T110af3b):
        /// по пяти пробам после показов считается центр; показы места сброшены — пробы тоже.</summary>
        private readonly List<(double X, double Z)> sceneSetupCenterSamples = new();

        /// <summary>Момент входа игрока в зону места на часах настройки (S128, T110af3b);
        /// игрок вне зоны — null.</summary>
        private double? sceneSetupZoneSince;

        /// <summary>Текущее смещение игрока от центра настройки, м со знаком: плюс — в сторону
        /// левой руки игрока (S128, T110af3b); человека нет или центр не определён — NaN.</summary>
        private double sceneSetupPlayerOffsetM = double.NaN;

        /// <summary>Строка состояния шага показов зовёт вернуться в зону (S128, T110af3b):
        /// игрок вернулся — строка снова «Точка N из 5».</summary>
        private bool sceneSetupZoneAsked;

        /// <summary>Момент открытия шага «Точность низка» на часах настройки (S130, T110af3b):
        /// от него ведётся задержка кива без выбранной кнопки; шага нет — NaN.</summary>
        private double sceneSetupAccuracyLowOpenedAt = double.NaN;

        /// <summary>До каких часов настройки держится строка результата перед вторым кругом;
        /// паузы нет — −1 (S113).</summary>
        private double sceneSetupPauseUntil = -1.0;

        /// <summary>До каких часов настройки шаг итога стоит на экране, затем меню само
        /// (S126, T110ac); итога нет — −1.</summary>
        private double sceneSetupDoneUntil = -1.0;

        /// <summary>Свой отслеживатель луча руки полной настройки: независим от часов слоя жестов.</summary>
        private readonly GestureTracker sceneSetupTracker = new GestureTracker();

        /// <summary>Часы полной настройки для трекера луча и удержаний, секунды.</summary>
        private double sceneSetupClock;

        /// <summary>Правило приёма показа (S112, T110s2): удержание при остановке, дрейф, сдвиг
        /// руки; порог из настройки задаёт конструктор (T110ae2).</summary>
        private readonly SceneSetupShowAccept sceneSetupAccept = new(TuningSettings.DefaultHoldSec, SceneSetupHoldDriftDeg);

        /// <summary>До каких часов настройки показывается «Принято» (S112, на глаз: 1,2 с).</summary>
        private double sceneSetupAcceptedUntil = -1.0;

        /// <summary>Отладочная строка, когда сцены нет и курсор жеста не показывается (S115).</summary>
        private const string GestureSceneMissingText = "жесты: сцена не настроена";

        /// <summary>Выключатель «плоскости нет вовсе» для отладки и регрессии (T109u, T110d): временно прячет и демо-подмену сцены.</summary>
        private bool gestureSceneSuppressed;

        /// <summary>Внутренний выключатель регрессии (S120, T110d): плоскость курсора берётся
        /// только из сцены — сохранённый экран, иначе экран по предположению, иначе null;
        /// демо-подмены нет даже без сенсора.</summary>
        private bool gesturePlaneFromScene;

        /// <summary>Тело, которое даёт позу жестов до игры (S123, T110ab): ближайший к сенсору,
        /// и игра держится его, пока оно в кадре; выбор обновляет GesturePerson.Pick.</summary>
        private int? gesturePersonId;

        /// <summary>Пустой список целей (S121, T110b): вход-вопрос подаёт его в Step — курсора
        /// и ореолов нет, кивок и покачивание считаются.</summary>
        private static readonly IReadOnlyList<GestureTarget> NoGestureTargets = new GestureTarget[0];

        private ReconstructedPose? gestureDemoPose = null;       // синтетический человек вместо сенсора (снимки, регрессия)
        private bool gesturesFrozen = false;                     // часы жестов стоят (снимки состояний)
        private PreGameScreen? gestureScreen;                    // экран прошлого тика: при смене жесты сбрасываются
        private string gestureFitsNote = string.Empty;           // последняя заметка о непомещающихся зонах (регрессия, S99)

        /// <summary>Обучение жестам (specs/player/trial-gesture-menu.md, S80-S82, T78; редакция 3, S137: шаг «Остановка танца»): шаг, часы наставника, голос.</summary>
        private bool tutorialOn { get => tutorial.tutorialOn; } // пересылка: поле переехало в TutorialFeature (T111f5b); зовёт вход
        private TutorialStep tutorialStep { get => tutorial.tutorialStep; } // пересылка: поле переехало в TutorialFeature (T111f5b); зовёт вход
        private bool tutorialFrozen { get => tutorial.tutorialFrozen; set => tutorial.tutorialFrozen = value; } // пересылка: поле переехало в TutorialFeature (T111f5b); ставят снимки
        private DateTime sceneLastTickUtc = DateTime.MinValue; // часы реального времени сцены: проверка и настройка (T109t3)

        /// <summary>Шаг «Остановка танца» обучения (S137, T109ze): трекер позы игрока; выдержка
        /// по умолчанию StopPoseParams.HoldSec (четыре секунды) — та же, что в танце, по правилу
        /// владельца о задержках на неподвижное положение 3-5 секунд (T109zg); сработал — шаг
        /// засчитан.</summary>
        private readonly StopPoseTracker tutorialStopTracker; // создаётся в конструкторе с общими параметрами (T110ae2); живёт в окне, фича получает его в конструкторе (T111f5b)

        /// <summary>Канонический кадр игрока вместо сенсора на шаге остановки (регрессия подаёт
        /// StopPoseDemo.Pose(), T109ze): его видят сцена обучения и трекер шага; null — как обычно.</summary>
        private CanonicalFrame? tutorialDemoFrame { get => tutorial.tutorialDemoFrame; set => tutorial.tutorialDemoFrame = value; } // пересылка: поле переехало в TutorialFeature (T111f5b); ставит регрессия

        /// <summary>Голосовые команды (specs/player/trial-voice-menu.md, S84-S90, T82).</summary>
        private readonly VoiceController voice;

        private bool voiceFrozen;                              // часы индикатора голоса стоят (снимок состояния)

        /// <summary>Хранилище профилей запуска (S67, T71): список и текущий профиль.</summary>
        private ProfileStoreState profiles { get => Profiles.profiles; set => Profiles.profiles = value; }

        /// <summary>Файл хранилища профилей из --profiles; относительный путь от корня репозитория (S68, T71).</summary>
        private string profilesPath { get => Profiles.profilesPath; set => Profiles.profilesPath = value; }

        /// <summary>Текущий профиль из последнего применения хранилища: смена сбрасывает калибровку (S67, T71).</summary>
        private string? appliedProfileId { get => Profiles.appliedProfileId; set => Profiles.appliedProfileId = value; }

        /// <summary>Текущая ступень окна (S66, T70): PreGame до «Старта», Play с загруженной записью.</summary>
        private Stage stage = Stage.Play;

        /// <summary>Запись открытой карточки (S66, T70): «Старт» грузит её, пусто — карточка не открыта.</summary>
        private string cardSeq = string.Empty;

        /// <summary>Запомненное исполнение связки «стиль, класс, номер → имя» на время запуска окна
        /// (specs/player/trial-catalog.md, раздел 5, T95): открытие связки из библиотеки берёт его,
        /// иначе первое.</summary>
        private readonly Dictionary<string, string> takeSelection = new Dictionary<string, string>();

        /// <summary>Корень игровой площади (S69, T68): игровой экран или экраны до трека;
        /// размеры задаёт обёртка (ApplyPlayArea), все расчёты размеров меряют shell, то есть
        /// площадь, а не окно (T109lf).</summary>
        private readonly Grid shell = new Grid();

        /// <summary>Обёртка игровой площади (T109lf, «Считалка» specs/player/trial-layout-gesture.md):
        /// контейнер площади внутри окна; Content окна. Shell лежит в ней.</summary>
        private readonly Grid playAreaHost = new Grid();

        /// <summary>Игровая площадь: отношение сторон не уже 1,65 к 1 (T109lf). Окно уже —
        /// площадь ниже, по центру по вертикали, сверху и снизу полосы цвета фона окна.</summary>
        private readonly Grid playArea = new Grid();

        /// <summary>Игровой экран — прежний корень окна (S50-S57); скрыт, пока открыты экраны до трека.</summary>
        private readonly DockPanel playRoot = new DockPanel();

        /// <summary>Каталог записей набора (S64, T68): грузится для --game-state library.</summary>
        private List<RecordEntry> catalog = new List<RecordEntry>();
        private List<RecordEntry>? gameCatalog; // каталог игры для заголовков записей мимо библиотеки (T98c): снимки --game-state, отладка

        /// <summary>Текущее оформление окна (S50): отладка или игра.</summary>
        private UiMode uiMode = UiMode.Debug;

        /// <summary>
        /// Полный экран (specs/player/trial-fullscreen.md, S2): MaxWidth и MaxHeight обычного окна
        /// из конструктора; по F11 и при выходе из полного экрана возвращаются.
        /// </summary>
        private double normalMaxWidth;
        private double normalMaxHeight;

        /// <summary>Кнопка «Игровой экран» в строке режима отладки (S50).</summary>
        private readonly Button uiButton = new Button { Content = "Игровой экран", Width = 125 };

        /// <summary>Панель управления отладки.</summary>
        private readonly StackPanel controls = new StackPanel { Orientation = Orientation.Horizontal, Background = Panel };

        /// <summary>Обе панели отладки (строка режима и управление).</summary>
        private readonly StackPanel bars = new StackPanel { Background = Panel };
        private readonly Grid views = new Grid();
        private readonly Grid sceneView = new Grid { Visibility = Visibility.Collapsed };

        // строка «поза: NN%» в HUD паузы (S22): на 6 пунктов крупнее обычных строк (базовый FontSize 15)
        private const double PoseLineFontSize = 21.0;
        private readonly TextBlock hud = new TextBlock
        {
            Foreground = Text,
            FontFamily = new FontFamily("Consolas"),
            FontSize = 15,
            IsHitTestVisible = false,
        };

        // подложка HUD сцены (S41): плотная плашка цвета фона — подписи «без сенсора»/«время»
        // читаются при любом зуме, призрак проходит под ней; в ghostPanel добавляется подложка,
        // содержимое правится по имени поля hud как раньше
        private readonly Border hudPlate = new Border
        {
            Background = new SolidColorBrush(Color.FromArgb(0xB0, 0x0A, 0x0B, 0x0E)),
            CornerRadius = new CornerRadius(4),
            Padding = new Thickness(8, 4, 8, 4),
            Margin = new Thickness(14, 14, 8, 8), // прежний (8) плюс 6 сверху и слева
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            IsHitTestVisible = false,
        };
        private readonly DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        private readonly StopwatchLike fallbackClock = new StopwatchLike();

        private CanonicalTrack? track;

        // следящий кадр (S21, T12 → T22, аудит P2.12): логика авто-кадра/панорамы и данные
        // <seq>.cams.json (камера → CamTrack: root/bbox по t) вынесены в DanceLab.View.FrameFollower;
        // окно на тике кормит его числами окна/видео/слайдера и применяет итог к трансформам
        private FrameFollower follower = new FrameFollower(new Dictionary<string, CamTrack>());

        /// <summary>Данные cams.json записи (камера → CamTrack), как у follower; тур (S34) берёт рамки cur* отсюда.</summary>
        private Dictionary<string, CamTrack> camTracks = new Dictionary<string, CamTrack>();
        // пробные пороги оценки (DeadZone 0.35, Saturation 1.0, MinCoverageBones 4): один экземпляр
        // и для скорера, и для гейта подсветки/процента позы — значения не расходятся
        private readonly TrialParams trialParams = new TrialParams();

        // Счётчик оценки и последняя оценка одного игрока (T107d): состояние живёт в soloBody,
        // у окна прежние имена полей; игрок пары держит те же поля в своём PlayerRun.
        private TrialScorer? scorer { get => soloBody.Scorer; set => soloBody.Scorer = value; }
        private TrialScore? lastScore { get => soloBody.LastScore; set => soloBody.LastScore = value; }

        /// <summary>
        /// Личное состояние одного человека (specs/player/trial-duel.md, раздел 4, T107d): разворот
        /// взгляда, калибровка длин костей и ноги, счётчик оценки, последняя оценка, накопители
        /// покрытия и личный признак «попытка в ходу». Одиночная игра держит состояние здесь (окно
        /// даёт к нему прежние имена полей), игроки пары наследуют тот же набор в PlayerRun; общее
        /// на кадр (пол floorYm и его калибровка) остаётся на окне.
        /// </summary>
        private class UserBody
        {
            public readonly HeadingUnwrapper Heading = new HeadingUnwrapper();

            // калибровка: медианы длин костей по первым секундам живого скелета, потом фиксированы
            public bool Calibrated;

            public DateTime? CalibStart;

            public long LastCalibUs = -1;

            public IReadOnlyDictionary<string, LimbLengths>? Bones;

            public double CalibLegM;

            public readonly List<double> ArmLU = new List<double>();
            public readonly List<double> ArmLL = new List<double>();
            public readonly List<double> ArmRU = new List<double>();
            public readonly List<double> ArmRL = new List<double>();
            public readonly List<double> LegLU = new List<double>();
            public readonly List<double> LegLL = new List<double>();
            public readonly List<double> LegRU = new List<double>();
            public readonly List<double> LegRL = new List<double>();

            public TrialScorer? Scorer;

            public TrialScore? LastScore;

            public double LastScoredT = double.NaN;

            public bool AttemptOpen;

            public double CoverageSum;

            public int CoverageCount;

            /// <summary>Канонический кадр последнего тика кода игрока (StepUserBody): тот же кадр,
            /// что идёт в оценку; им кормится распознавание позы остановки (trial-dance-flow.md).
            /// Места нет или кадра не было — null (сбрасывается, чтобы застывший кадр не держал позу).</summary>
            public CanonicalFrame? LastFrame;
        }

        /// <summary>Личное состояние одиночной игры (T107d): окно даёт к нему прежние имена полей.</summary>
        private readonly UserBody soloBody = new UserBody();

        /// <summary>Попытка в ходу (specs/player/trial-history.md, раздел 2, T103c): поднимается на
        /// первом оценённом кадре (где копится coverageSum); гасится после каждой записи в историю,
        /// в RestartFromZero и при загрузке записи. Состояние одного игрока — soloBody (T107d).</summary>
        private bool attemptOpen { get => soloBody.AttemptOpen; set => soloBody.AttemptOpen = value; }

        /// <summary>История попыток текущего профиля в памяти окна (trial-history, раздел 6,
        /// T103d2a): читается при первом показе экрана профиля или карточки записи (не при старте
        /// окна), держится до смены профиля и пополняется после каждой записанной попытки.</summary>
        private IReadOnlyList<TrialAttempt> history = Array.Empty<TrialAttempt>();

        /// <summary>Чей список в history: id профиля, в состояниях снимков — с префиксом демо-
        /// режима; смена профиля сбрасывает список при следующем EnsureHistory.</summary>
        private string historyOwner = string.Empty;

        /// <summary>Признак демонстрационной истории (trial-history, раздел 7, S12): в состояниях
        /// снимков history и next-up список берётся из DemoHistory.Build(), рабочий файл истории
        /// не читается и не меняется.</summary>
        private bool demoHistory;

        /// <summary>Клиент локальной модели для советов (trial-history, раздел 5, T103d2b): живёт
        /// с окном, запуск при показе экрана «Что потренировать», отложенная выгрузка при уходе
        /// с него, остановка при закрытии окна.</summary>
        private AdvisorClient? advisor;

        /// <summary>Танцы каталога для правил рекомендаций (DanceRef, trial-history, раздел 4,
        /// T103d2b): строится один раз на каталог окна; catalogSource — какой каталог строил.</summary>
        private List<DanceRef>? danceRefs;

        private List<RecordEntry>? danceRefsSource;

        /// <summary>Текущие варианты «Что потренировать дальше» (trial-history, раздел 4): пересчитываются
        /// при каждой смене истории; adviseGen растёт вместе с ними.</summary>
        private IReadOnlyList<Recommendation> recommendations = Array.Empty<Recommendation>();

        private int recommendGen;

        /// <summary>Генерация вариантов, для которой запрос к модели уже ушёл: ответ применяется
        /// только если варианты с тех пор не изменились (trial-history, раздел 5).</summary>
        private int advisorAskGen = -1;

        /// <summary>Модель запускалась хотя бы раз за прогон окна: проверка снимков в регрессии (T103d2b).</summary>
        private bool advisorEverOpened;

        /// <summary>Шаблонная фраза текущих вариантов: ею раздел отвечает на неудачу модели (S9).</summary>
        private string advisorFallback = string.Empty;

        /// <summary>Исход последнего запроса к модели; шаг --live-advisor пишет его строкой журнала (T103d2b).</summary>
        private AdvisorAskOutcome? advisorLast;

        /// <summary>Исход запроса к модели для шага живой проверки: ответ или причина, секунды,
        /// итог проверки ответа (T103d2b).</summary>
        private sealed class AdvisorAskOutcome
        {
            public bool Answered;

            public double Seconds;

            public string Text = string.Empty;

            public bool CheckOk;

            public string CheckReason = string.Empty;
        }

        private PlayerSession? session;

        // разворот направления взгляда живой позы (S39): состояние через кадры; Reset при
        // рестарте с нуля и при пропаже пользователя (новое появление — направление заново);
        // соло — разворот из soloBody, у игрока пары свой (T107d)
        private HeadingUnwrapper userHeading => soloBody.Heading;

        private AppMode mode = AppMode.Probe;
        private bool busy;
        private bool wantRunning;

        // сторож сессии Nuitrack-триала (T19, аудит P1.8): триальная лицензия убивает сессию
        // каждые 3 минуты — скелетный поток замирает, призрак пользователя стоит
        private const double TrialDeadFps = 0.5;          // поток мёртв: SkeletonFps ниже порога
        private const double TrialDeadSeconds = 5.0;      // сколько секунд поток мёртв до рестарта
        private const double TrialStartupGraceSec = 20.0; // грейс на загрузку нейросети nuitrack-ai (Elapsed)
        private const int TrialRestartLimit = 10;         // перезапусков подряд, дальше — вручную
        private DateTime? trialDeadSince;                 // с какого момента скелетный поток мёртв
        private int trialRestarts;                        // перезапуски за запуск окна, сброс ручным Стоп/Старт
        private bool trialRestarting;                     // цикл Stop->Start идёт, сторож молчит
        private bool trialRestartLimitHit;                // лимит достигнут, ждём ручного включения
        private bool paused;
        private bool mediaOk;  // в средстве воспроизведения открыт файл: видео или музыка (specs/player/trial-sound.md, раздел 2)
        private bool videoOk;  // есть видео танцора: рисование видео, размер кадра, следящий кадр (кольцо ракурсов есть и без видео, T108b)
        private int tick;

        // время трека последней оценки одного игрока (пауза и повторный кадр оценку не повторяют, T107d):
        // соло — из soloBody, игрок пары держит своё
        private double lastScoredT { get => soloBody.LastScoredT; set => soloBody.LastScoredT = value; }
        private DateTime? lastUserSeen;
        private double livePose01;   // мгновенный процент позы для HUD паузы (S22), пересчёт каждый кадр
        private bool livePoseValid;  // гейт покрытия для «поза: NN%» (T14/P0.4): ниже — «поза: —»
        private GhostLengths ghostLen = GhostLengths.FromLeg(0.8);

        // калибровка: медианы длин костей по первым секундам живого скелета, потом фиксированы
        private const double CalibrationSeconds = 5.0;

        // пол сцены (S15 + T17): валидный FloorY Kinect-кадра приоритетен, fallback — лодыжки
        // (2-й перцентиль высот, скользящее окно)
        private const int FloorSampleCap = 300;
        private const int FloorMinSamples = 30;
        private const int FloorRecalcTicks = 30; // пересчёт по лодыжкам не чаще раза в секунду (тики по 33 мс)
        private const double KinectFloorAlpha = 0.3; // сглаживание FloorY на тик (T17)
        private static readonly string[][] AnkleNames =
        {
            new[] { "AnkleLeft", "LeftAnkle", "ankle_l" },
            new[] { "AnkleRight", "RightAnkle", "ankle_r" },
        };
        private readonly List<double> floorAnkleHeights = new List<double>();
        private double ankleFloorYm;   // 2-й перцентиль лодыжек (S15)
        private bool ankleReady;
        private double floorYm;        // итоговый пол сцены: FloorY трекера или ankleFloorYm
        private FloorSource floorSource = FloorSource.Estimating;
        private long lastFloorSampleUs = -1;
        private readonly object floorYSync = new object();
        private double? rawFloorY; // FloorY последнего сырого кадра сенсора (T17)
        // Буферы и итог калибровки одного человека: соло — поля окна soloBody с прежними именами
        // (T107d), игрок пары держит свой набор в PlayerRun (наследует UserBody)
        private List<double> calArmLU => soloBody.ArmLU;
        private List<double> calArmLL => soloBody.ArmLL;
        private List<double> calArmRU => soloBody.ArmRU;
        private List<double> calArmRL => soloBody.ArmRL;
        private List<double> calLegLU => soloBody.LegLU;
        private List<double> calLegLL => soloBody.LegLL;
        private List<double> calLegRU => soloBody.LegRU;
        private List<double> calLegRL => soloBody.LegRL;
        private DateTime? calibStart { get => soloBody.CalibStart; set => soloBody.CalibStart = value; }
        private long lastCalibUs { get => soloBody.LastCalibUs; set => soloBody.LastCalibUs = value; }
        private bool calibrated { get => soloBody.Calibrated; set => soloBody.Calibrated = value; }
        private IReadOnlyDictionary<string, LimbLengths>? userBones { get => soloBody.Bones; set => soloBody.Bones = value; }
        private double userLegM { get => soloBody.CalibLegM; set => soloBody.CalibLegM = value; }

        // управление воспроизведением (S12-S14, S17, S19)
        private string? currentVideoFile;
        private string? currentMusicFile;   // музыкальный файл записи без видео (specs/player/trial-sound.md, раздел 1)
        // музыка короче движения (S4, T98c, specs/player/trial-sound.md, разделы 2-3): конец файла музыки
        // попытку не завершает — часы трека идут от точки конца файла резервными часами с текущей скоростью
        private bool musicEnded;            // конец файла музыки пришёл: часы трека идут по musicTailClock
        private double musicEndSeconds;     // позиция носителя в момент конца файла музыки
        private readonly StopwatchLike musicTailClock = new StopwatchLike(); // часы от конца файла: остановка — SetRate(0), пуск — SetRate(скорость)
        private int mediaEndedCount;        // счётчик событий конца носителя: регрессия музыки ждёт конец файла (T98c)
        private int mediaGeneration;        // счётчик загрузок записи: сторож музыки не путает записи
        private TimeSpan? pendingRestore;
        private bool pendingResume;
        private double speedFactor = 1.0;
        private int countdownRemaining;
        private bool finalShown;                              // итоговая карточка показана: жесты на паузе не читаются (S72, T77)
        private bool switchingCamera;
        private double lastVideoSeconds;

        // Поза остановки (specs/player/trial-dance-flow.md, S101-S103): распознавание каждый тик
        // идущего трека, срабатывание ставит паузу с меню паузы и отметкой отката к началу позы
        private readonly StopPoseTracker[] stopPoseTrackers; // создаётся в конструкторе с общими параметрами (T110ae2)
        private IReadOnlyList<(double FromSec, double ToSec)> stopPoseIntervals = Array.Empty<(double FromSec, double ToSec)>();
        private CanonicalFrame? stopPoseDemoFrame;  // синтетический кадр позы остановки вместо сенсора (регрессия, снимки состояний)
        private bool pauseMenuOpen;                 // меню паузы открыто (S103): открыто на любой паузе трека
        private bool stopPoseRollback;              // отметка отката: пауза пришла от позы остановки (S102)
        private double stopPoseStartClock;          // часы трека на начало позы (HoldStartTrackSec сработавшего трекера)
        private bool resumeCountdown;               // идёт отсчёт «Приготовиться» после отката, а не старт попытки
        private double stopPoseWallSec;             // реальное время тиков: удержание позы не зависит от скорости трека
        private DateTime stopPoseLastTickUtc = DateTime.MinValue;

        // Ожидание начальной позы (specs/player/trial-dance-flow.md, S104-S105): после «Старта» и
        // «Сначала» трек стоит на нуле, отсчёт начинается, когда поза игрока совпала с track.Sample(0)
        // и держалась время удержания из настроек (T110v, T110ae2) у каждого игрока
        private bool startGate;                     // идёт ожидание начальной позы (S104)
        private readonly DateTime?[] startGateReadySince = { null, null }; // с какого мгновения игрок непрерывно в позе
        private CanonicalFrame? startGateDemoFrame; // синтетический кадр игрока вместо сенсора (регрессия, снимок start-gate)
        private bool startGateSessionDemo;          // суррогат сенсорной сессии без человека в кадре: ожидание
                                                    // открывается, подсказка «Войдите в кадр целиком» (регрессия ui, T109zg)
        private bool previewMode;                   // идёт показ записи (S106, T109o2): без оценки и призрака игрока
        private string? previewOfferShownSeq;       // запись, которой предложение показа уже показывали (S106, T109o2)

        /// <summary>Режимы одного окна (S16): проба с видео и оценкой либо сцена сенсора без видео.</summary>
        private enum AppMode
        {
            Probe,
            Scene,
        }

        /// <summary>
        /// Мини-часы на случай, когда видео не нашлось: призраки всё равно двигаются по реальному времени.
        /// Прошедшее время умножается на коэффициент скорости (S17), смена коэффициента не даёт скачка.
        /// </summary>
        private sealed class StopwatchLike
        {
            private readonly System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
            private double accumulated;
            private double lastMark;
            private double rate = 1.0;

            public double TotalSeconds => accumulated + ((sw.Elapsed.TotalSeconds - lastMark) * rate);

            public void SetRate(double newRate)
            {
                var now = sw.Elapsed.TotalSeconds;
                accumulated += (now - lastMark) * rate;
                lastMark = now;
                rate = newRate;
            }

            public void Restart()
            {
                sw.Restart();
                accumulated = 0;
                lastMark = 0;
            }
        }

        // Отладочная запись сеанса (specs/player/trial-debug-journal.md, T110ad2): null — записи нет,
        // все вызовы окна через ?. (S8: игра без журнала не меняется). sessionRecorder — запись
        // скелета сеанса (S2), кадры суммируются в sessionSkeletonFrames для строки закрытия;
        // время последнего кадра живого сенсора — для строки gap (S5, одна строка на пропуск)
        private SessionJournal? journal;

        // Общий вход команд (T111f2b2, specs/player/trial-architecture.md, «Переходники: один
        // вход команд»): части создаёт конструктор; internal — поверхность проверок окна
        // (MainWindowFlowWiringTests), как GameGhost и другие гейты.
        internal readonly InputOptions inputOptions;
        internal readonly UserInput userInput;
        internal readonly FlowMachine machine;
        internal readonly FlowActions actions;
        internal readonly FlowCoordinator coordinator;
        internal readonly GestureInput gestureInput;
        internal readonly PointerInput pointerInput;
        internal readonly VoiceInput voiceInput;
        private LiveRecorder? sessionRecorder;
        private int sessionSkeletonFrames;
        private DateTime? lastSensorFrameUtc;
        private DateTime lastGapNoteUtc = DateTime.MinValue;
        // класс-обработчик кликов RegisterClassHandler копится на классе ButtonBase: в тестах окон
        // много и обработчики накапливались бы вместе с замыканием старого окна — регистрация
        // один раз на процесс (T110ad2, правка приёмки), текущее окно берётся из кнопки
        private static bool clickHandlerRegistered;

        /// <summary>Окно другой записи тура --tour-set (T42): копия Options с заменённым Seq.</summary>
        public MainWindow(Options opts, string seq) : this(opts.WithSeq(seq))
        {
        }

        public MainWindow(Options options)
        {
            opts = options;
            // отладочная запись сеанса (T110ad2, контракт «Окно»): обычный запуск пишет всегда,
            // проверочный (регрессия, снимок --shot, --game-state) — только по --journal (S9);
            // --no-journal выключает. Корень data/sessions, в проверочном запуске data/preview/sessions,
            // чтобы проверка не вытесняла сеансы владельца. Start вернул null — записи нет (S8).
            // Правило тестового хоста (правка приёмки, буква контракта): безоконные тесты создают
            // окно и не должны оставлять сеансы — журнал не включается, когда имя процесса
            // начинается с testhost или когда Application.Current нет
            var previewRun = opts.Regress != null || opts.ShotPath != null || opts.GameState != null;
            var testHost = Application.Current == null
                || System.Diagnostics.Process.GetCurrentProcess().ProcessName
                    .StartsWith("testhost", StringComparison.OrdinalIgnoreCase);
            if (!opts.NoJournal && (opts.Journal || !previewRun) && !testHost)
            {
                var sessionsRoot = previewRun
                    ? Path.Combine(RepoRoot(), "data", "preview", "sessions")
                    : Path.Combine(RepoRoot(), "data", "sessions");
                journal = SessionJournal.Start(sessionsRoot, Environment.CommandLine);
                if (journal != null)
                {
                    Console.WriteLine("отладочная запись: " + journal.SessionDir);
                    // непойманные ошибки в журнал (S6); Handled не меняется — поведение при ошибке
                    // прежнее. Application.Current нет в безоконных тестах STA — подписка только там,
                    // где приложение существует
                    var app = Application.Current;
                    if (app != null)
                    {
                        app.DispatcherUnhandledException += (s, e) => journal?.Error("dispatcher", e.Exception);
                    }

                    AppDomain.CurrentDomain.UnhandledException += (s, e) => journal?.Error("appdomain",
                        e.ExceptionObject as Exception
                            ?? new Exception(Convert.ToString(e.ExceptionObject) ?? "неизвестная ошибка"));
                    TaskScheduler.UnobservedTaskException += (s, e) => journal?.Error("task", e.Exception);
                    gestures.AttachJournal(journal); // строки курсора, головы и наведения — владельцу курсора (T111f2a)
                    RegisterJournalWatchers();
                }
            }

            // общий обработчик кликов (S4, контракт «Ввод»): смена состояний кнопкой — ввод;
            // имя кнопки — Name, иначе текст Content (строка или TextBlock), иначе тип.
            // RegisterClassHandler один раз на процесс (правка приёмки): окно журнала берётся
            // из кнопки через Window.GetWindow — иначе клики всех окон писали бы в журнал первого
            if (!clickHandlerRegistered)
            {
                clickHandlerRegistered = true;
                EventManager.RegisterClassHandler(typeof(System.Windows.Controls.Primitives.ButtonBase),
                    System.Windows.Controls.Primitives.ButtonBase.ClickEvent, new RoutedEventHandler((s, e) =>
                    {
                        if (s is System.Windows.Controls.Primitives.ButtonBase button
                            && Window.GetWindow(button) is MainWindow owner)
                        {
                            owner.journal?.Input("click", ElementLabels.Label(button));
                        }
                    }));
            }
            // настройка игры (specs/player/trial-settings.md, S4, T110ae2): tuning.json читается
            // при старте, путь как у вида; в регрессиях и снимках файл демонстрационный (S6) —
            // рабочий data/settings/tuning.json не читается и не пишется. Сначала настройка,
            // затем объекты, которым нужно удержание (S3)
            tuningPath = opts.Regress != null || opts.GameState != null
                ? Path.Combine(RepoRoot(), "data", "preview", "tuning-demo.json")
                : TuningStore.DefaultPath;
            tuning = TuningStore.Load(tuningPath);
            stopPoseParams.HoldSec = tuning.HoldSec;
            sceneSetupAccept.NeedHoldSec = tuning.HoldSec;
            sceneCheckAccept.NeedHoldSec = tuning.HoldSec;
            ritual = new RitualTracker(tuning.HoldSec);
            duoRitual = new[] { new RitualTracker(tuning.HoldSec), new RitualTracker(tuning.HoldSec) };
            tutorialStopTracker = new StopPoseTracker(stopPoseParams);
            stopPoseTrackers = new[] { new StopPoseTracker(stopPoseParams), new StopPoseTracker(stopPoseParams) };
            edgePager = new EdgePager(tuning.HoldSec, GestureTracker.PageEdgeZone);
            ritualLeader = new RitualLeader(tuning.HoldSec);
            preGame.SetTutorialHoldText("Держите " + TuningSettings.HoldWords(tuning.HoldSec)); // счёт обучения из настройки (S1, T110ae4)
            // настройка вида «Ракурсы эталона» (S130, T109za): appearance.json читается при старте,
            // путь как у профилей (AppearanceStore.DefaultPath); --views и --camera2 перекрывают файл.
            // В регрессиях и снимках состояний файл настройки демонстрационный (T109zc): рабочий
            // data/settings/appearance.json не читается и не пишется
            appearancePath = opts.Regress != null || opts.GameState != null
                ? Path.Combine(RepoRoot(), "data", "preview", "appearance-demo.json")
                : AppearanceStore.DefaultPath;
            var appearance = AppearanceStore.Load(appearancePath);
            viewCount = appearance.ViewCount;
            secondViewCamera = appearance.SecondCamera;
            if (opts.Views.HasValue)
            {
                viewCount = opts.Views.Value;
            }

            if (opts.Camera2 != null)
            {
                secondViewCamera = opts.Camera2;
            }

            Title = "DanceLab: пробный плеер (" + opts.Seq + ")";
            // окно целиком помещается в рабочую область экрана (S31): при масштабе 150% окно 1320x780 шире и выше экрана,
            // правый край уходил за экран, низ оказывался под панелью задач
            var workArea = SystemParameters.WorkArea; // DIPs, без панели задач
            Width = Math.Min(1320, workArea.Width);
            Height = Math.Min(780, workArea.Height);
            MaxWidth = Math.Max(320, workArea.Width);
            MaxHeight = Math.Max(240, workArea.Height);
            normalMaxWidth = MaxWidth; // запомнить для выхода из полного экрана (specs/player/trial-fullscreen.md, S2)
            normalMaxHeight = MaxHeight;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = new SolidColorBrush(Color.FromRgb(0x10, 0x11, 0x14));

            // S23: window-level тёмный стиль кнопки — тулбар, кольцо камер и финальная карта;
            // наведение и нажатие не белят кнопку и не прячут подпись
            Resources.Add(typeof(Button), CreateDarkButtonStyle());

            // E32: тёмные ComboBox и ComboBoxItem как умолчания окна — тулбар целиком в одной
            // тёмной теме; стилизация свойствами не перекрашивает popup (шаблон Aero2 красит
            // его системными кистями), поэтому полный шаблон из XAML-строки
            Resources.Add(typeof(ComboBox), CreateDarkComboBoxStyle());
            Resources.Add(typeof(ComboBoxItem), CreateDarkComboBoxItemStyle());

            trackerBox.Items.Add("Kinect SDK 2.0");
            trackerBox.Items.Add("Nuitrack нативный");
            trackerBox.Items.Add("Nuitrack AI");
            trackerBox.SelectedIndex = IndexOfTracker(opts.Tracker);
            trackerBox.SelectionChanged += async (s, e) => await OnTrackerChanged();
            sensorButton.Click += async (s, e) => await OnSensorButton();
            recordButton.Click += (s, e) => ToggleRecord();
            modeBox.Items.Add("Проба");
            modeBox.Items.Add("Сцена сенсора");
            modeBox.SelectedIndex = 0;
            modeBox.SelectionChanged += (s, e) => OnModeChanged();

            countdownBox.Items.Add("3");
            countdownBox.Items.Add("4");
            countdownBox.Items.Add("5");
            countdownBox.SelectedIndex = 2;
            playButton.Click += (s, e) => PlayOrResume(); // пауза позой откатывает и тут (S102)
            restartButton.Click += (s, e) => RestartFromZero(viaStartGate: true); // «Сначала» через ожидание позы (S104)
            attemptButton.Click += (s, e) => StartAttempt();
            finalRetryButton.Click += (s, e) => StartAttempt(); // «Старт» с финала (T20) = попытка
            finalCloseButton.Click += (s, e) => { HideFinalOverlay(); BackToLibrary(); }; // тот же путь, что у игрового оформления
            speedSlider.ValueChanged += (s, e) => OnSpeedChanged();
            zoomSlider.ValueChanged += (s, e) => OnZoomChanged();
            countdownTimer.Tick += (s, e) => CountdownTick();

            // стартовый множитель кадра (S21): --zoom либо умолчание слайдера 1.0 (ValueChanged на инициализатор не срабатывает)
            if (opts.Zoom.HasValue)
            {
                zoomSlider.Value = opts.Zoom.Value;
            }

            OnZoomChanged();

            // стартовая скорость (--speed, раздел 2 specs/player/trial-sound.md, T106e):
            // скорость задана до открытия записи (LoadRecord идёт позже, по Loaded), как выбор
            // ступени в ряду «Скорость» карточки записи: OnSpeedChanged ведёт speedFactor и
            // подсветку ступени на карточке и на игровом экране; запись грузится уже с ней
            if (opts.Speed.HasValue)
            {
                speedSlider.Value = opts.Speed.Value;
            }

            // стрелка танцора в центре кольца камер (S13, S24: позиции из CameraRing; T108e —
            // вместо кружка стрелка): остриё вверх, к камере 1 (CameraRing.DancerGazeDeg = 270,
            // камера у острия видит лицо); Path полным именем: Path из Shapes конфликтует с
            // System.IO; стрелка и подпись не кнопки и не цели жеста
            ringArrow = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M 7,0 L 14,8 L 8.5,8 L 8.5,20 L 5.5,20 L 5.5,8 L 0,8 Z"),
                Fill = Text,
                Width = 14,
                Height = 20,
                ToolTip = RingArrowToolTip,
                // направление стрелки берётся из CameraRing.DancerGazeDeg, чтобы стрелка
                // следовала за раскладкой: геометрия нарисована остриём вверх (на угол 270),
                // поворот добавляет разницу (сейчас DancerGazeDeg - 270 = 0)
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = new RotateTransform(CameraRing.DancerGazeDeg - 270.0),
            };
            Canvas.SetLeft(ringArrow, CameraRing.CenterX - 7);
            Canvas.SetTop(ringArrow, CameraRing.CenterY - 24);
            var dancerLabel = new TextBlock { Text = "танцор", Foreground = Text, FontSize = 10, Width = CameraRing.CanvasW, TextAlignment = TextAlignment.Center, ToolTip = RingArrowToolTip };
            Canvas.SetLeft(dancerLabel, 0);
            Canvas.SetTop(dancerLabel, CameraRing.CenterY + 2);
            angleRing.Children.Add(ringArrow);
            angleRing.Children.Add(dancerLabel);

            var bar = new DockPanel { Background = Panel, LastChildFill = false };
            DockPanel.SetDock(status, Dock.Right);
            bar.Children.Add(status);
            bar.Children.Add(modeLabel);
            bar.Children.Add(modeBox);
            uiButton.Margin = new Thickness(8, 8, 8, 8);
            uiButton.Click += (s, e) => SetUiMode(UiMode.Game);
            bar.Children.Add(uiButton);
            bar.Children.Add(trackerBox);
            bar.Children.Add(sensorButton);
            bar.Children.Add(recordButton);

            controls.Children.Add(playButton);
            controls.Children.Add(restartButton);
            controls.Children.Add(attemptButton);
            controls.Children.Add(countdownLabel);
            controls.Children.Add(countdownBox);
            controls.Children.Add(angleRing);
            controls.Children.Add(speedLabel);
            controls.Children.Add(speedSlider);
            controls.Children.Add(speedValue);
            controls.Children.Add(soundValue); // подпись звука рядом со значением скорости (T106b, S10)
            controls.Children.Add(zoomLabel);
            controls.Children.Add(zoomSlider);
            controls.Children.Add(zoomValue);
            bars.Children.Add(bar);
            bars.Children.Add(controls);

            media.MediaOpened += (s, e) =>
            {
                mediaOk = true; // носитель открыт: видео или музыка (specs/player/trial-sound.md, раздел 2)
                media.SpeedRatio = speedFactor;
                // видео без звуковой дорожки (specs/player/trial-sound.md, раздел 5): строка состояния
                // называет причину; в игре без имени файла, в отладке с именем
                if (videoOk && !media.HasAudio)
                {
                    SetStatus(uiMode == UiMode.Game
                        ? "У видео нет звуковой дорожки."
                        : "У видео нет звуковой дорожки. " + Path.GetFileName(currentVideoFile ?? string.Empty));
                }

                if (pendingRestore.HasValue)
                {
                    // переключение ракурса (S13): восстановить позицию и прежнее состояние паузы, не автоплей с нуля
                    media.Position = pendingRestore.Value;
                    pendingRestore = null;
                    switchingCamera = false; // часы призраков снова идут по позиции видео (S19)
                    var resume = pendingResume;
                    pendingResume = false;
                    paused = !resume;
                    if (resume)
                    {
                        media.Play();
                    }
                    else
                    {
                        media.Pause();
                    }
                }
                else
                {
                    // Ожидание начальной позы (S104, T109n) и экраны показа (S106, T109o2):
                    // носитель, открывшийся во время ожидания или за экраном предложения и
                    // «Показа закончен», стоит на нуле — автоплей разорвал бы ожидание и звучал
                    // бы за экраном показа (пауза после «Старта» при mediaOk=false носитель не ставит)
                    var holdAtZero = startGate
                        || (stage == Stage.PreGame
                            && (preGame.CurrentScreen == PreGameScreen.PreviewOffer
                                || preGame.CurrentScreen == PreGameScreen.PreviewDone));
                    paused = holdAtZero;
                    if (holdAtZero)
                    {
                        media.Pause();
                        media.Position = TimeSpan.Zero;
                    }
                }

                if (viewCount == 2 && media2Ok && videoOk)
                {
                    // второй вид — на время трека (S131): главный носитель мог восстановить
                    // позицию после смены ракурса (pendingRestore выше); состояние пуска и паузы общее
                    media2.Position = media.Position;
                    if (paused)
                    {
                        media2.Pause();
                    }
                    else
                    {
                        media2.Play();
                    }
                }

                RestartDiag("музыка-открыта", string.Empty);
                UpdatePlayButton();
            };
            media.MediaFailed += (s, e) =>
            {
                switchingCamera = false;
                ClosePauseCameraScreens(); // отказ носителя: экраны ракурсов не остаются поверх (S103, T109le3)
                SetStatus("Видео не открылось: " + e.ErrorException.Message);
            };
            media2.MediaOpened += (s, e) =>
            {
                media2Ok = true;
                media2.SpeedRatio = speedFactor;
                // позиция на время трека (S131): главный носитель мог уже уйти или стоять
                // на восстановленной после смены ракурса позиции
                media2.Position = media.Position;
                RestartDiag("второй-вид-открыт", "clock=" + ClockSeconds().ToString("0.000", CultureInfo.InvariantCulture)
                    + " файл=" + Path.GetFileName(currentVideoFile2 ?? string.Empty));
                if (paused)
                {
                    media2.Pause();
                }
                else
                {
                    media2.Play();
                }
            };
            media2.MediaFailed += (s, e) =>
            {
                media2Ok = false;
                SetStatus("Видео второго ракурса не открылось: " + e.ErrorException.Message);
                // S133: без нужной камеры второй вид показывает призрак эталона под углом второй камеры
                media2.Visibility = Visibility.Collapsed;
                secondGhost.Visibility = Visibility.Visible;
            };
            media.MediaEnded += (s, e) =>
            {
                mediaEndedCount++; // счётчик для регрессии музыки (T98c)
                if (!videoOk)
                {
                    // конец файла музыки попытку не завершает (S4, T98c, specs/player/trial-sound.md,
                    // раздел 3): часы трека идут дальше резервными часами от точки конца файла с текущей
                    // скоростью; итог показывает только конец движения (тик окна)
                    musicEndSeconds = media.Position.TotalSeconds;
                    musicTailClock.Restart();
                    musicTailClock.SetRate(speedFactor);
                    musicEnded = true;
                    return;
                }

                FinishPlayback(); // конец носителя: пауза и итог (T20, S28) — только у видео
            };

            // подготовленный звук (T106b): открытие ставит позицию на время трека (файл открывается
            // асинхронно, трек мог уйти), скорость файла вариантов всегда 1; неудача открытия
            // снимает подготовленный звук тем же методом ApplySpeedSound — носитель снова звучит
            speedMedia.MediaOpened += (s, e) =>
            {
                speedSoundOpened = true;
                speedSoundRetries = 0;
                speedMediaOpenedCount++;
                speedSoundFailMessage = null;
                var openedPath = speedMedia.Source?.LocalPath ?? speedMedia.Source?.ToString();
                if (speedSoundFailedFile != null && openedPath != null && speedSoundFailedFile == openedPath)
                {
                    speedSoundFailedFile = null; // открылось после отметки неудачи: цель реабилитирована
                }

                if (speedSoundFile != null)
                {
                    var expectedOpen = ClockSeconds() / speedSoundStep;
                    speedMedia.Position = TimeSpan.FromSeconds(Math.Max(0.0, expectedOpen));
                    RestartDiag("второй-открыт", "clock=" + ClockSeconds().ToString("0.000", CultureInfo.InvariantCulture)
                        + " ожидаемая=" + expectedOpen.ToString("0.000", CultureInfo.InvariantCulture)
                        + " speedStep=" + speedSoundStep.ToString("0.0", CultureInfo.InvariantCulture));
                }
            };
            speedMedia.MediaFailed += (s, e) =>
            {
                speedMediaFailedCount++;
                // файл вариантов не открылся (S10): цель помечается неудачей, тот же метод
                // ApplySpeedSound снимает подготовленный звук — носитель снова звучит
                speedSoundFailedFile = speedSoundFile;
                speedSoundFailedStep = speedSoundStep;
                speedSoundFailMessage = e.ErrorException.Message;
                SetStatus("Файл вариантов не открылся: " + e.ErrorException.Message);
                ApplySpeedSound();
            };

            // зум кадра видео (S21, T12) + следящая панорама videoPan (горизонталь и вертикаль,
            // ведётся на тике по root2d из cams.json): центр трансформа (0.5, 0.5), панорама
            // доминирует над якорем. Вылезшие края срезает панель — у Grid ClipToBounds по
            // умолчанию false, включаем явно
            media.RenderTransformOrigin = new Point(0.5, 0.5);
            var videoTransform = new TransformGroup();
            videoTransform.Children.Add(videoZoom);
            videoTransform.Children.Add(videoPan);
            media.RenderTransform = videoTransform;
            videoPanel.Children.Add(media);

            // второй элемент воспроизведения (T106b): свёрнутый сосед носителя в той же панели —
            // вне визуального дерева MediaElement файл не открывает (проверено прогоном 18.12.2026)
            videoPanel.Children.Add(speedMedia);

            ghostPanel.Children.Add(ghost);

            // второй вид эталона (S131-S133, T109zb): окно в правом нижнем углу панели сцены —
            // рамка с media2 и secondGhost друг на друге плюс подпись «Ракурс N»; до countdownText
            // и finalCard, чтобы оверлеи отсчёта и итога остались поверх
            var secondViewHost = new Grid { ClipToBounds = true };
            secondViewHost.Children.Add(secondGhost);
            secondViewHost.Children.Add(media2);
            secondViewBorder.Child = secondViewHost;
            secondViewPanel.Children.Add(secondViewBorder);
            secondViewPanel.Children.Add(secondViewLabel);
            ghostPanel.Children.Add(secondViewPanel);

            // подложка получает текст HUD здесь: инициализатор поля не может ссылаться
            // на поле экземпляра hud
            hudPlate.Child = hud;
            ghostPanel.Children.Add(hudPlate);
            ghostPanel.Children.Add(countdownText);

            // финальный экран (T20): карточка итогов в центре сцены призраков, поверх остального;
            // соло — прежний стек (finalSoloStack), вдвоём — две колонки finalDuoGrid (T107d)
            var finalButtons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
            finalButtons.Children.Add(finalRetryButton);
            finalButtons.Children.Add(finalCloseButton);
            finalSoloStack.Children.Add(finalTitle);
            finalSoloStack.Children.Add(finalTotal);
            finalSoloStack.Children.Add(finalStats);
            for (var i = 0; i < 2; i++)
            {
                finalDuoNames[i].Text = string.Empty;
                finalDuoTitles[i].Text = string.Empty;
                finalDuoBigs[i].Text = string.Empty;
                finalDuoStats[i].Text = string.Empty;
            }

            finalDuoGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            finalDuoGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (var i = 0; i < 2; i++)
            {
                var column = new StackPanel { Margin = new Thickness(28, 0, 28, 0) };
                column.Children.Add(finalDuoNames[i]);
                column.Children.Add(finalDuoTitles[i]);
                column.Children.Add(finalDuoBigs[i]);
                column.Children.Add(finalDuoStats[i]);
                Grid.SetColumn(column, i);
                finalDuoGrid.Children.Add(column);
            }

            Grid.SetRow(finalDuoGrid, 0);
            Grid.SetRow(finalDuoDuration, 1);
            Grid.SetColumnSpan(finalDuoDuration, 2);
            var finalDuoRoot = new Grid();
            finalDuoRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            finalDuoRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            finalDuoRoot.Children.Add(finalDuoGrid);
            finalDuoRoot.Children.Add(finalDuoDuration);
            var finalContent = new Grid();
            finalContent.Children.Add(finalSoloStack);
            finalContent.Children.Add(finalDuoRoot);
            var finalStack = new StackPanel();
            finalStack.Children.Add(finalContent);
            finalStack.Children.Add(finalButtons);
            finalCard.Child = finalStack;
            ghostPanel.Children.Add(finalCard);

            views.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            views.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumn(videoPanel, 0);
            Grid.SetColumn(ghostPanel, 1);
            views.Children.Add(videoPanel);
            views.Children.Add(ghostPanel);

            // панель сцены сенсора (S16): два SceneCanvas и строка статистики снизу
            sceneView.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            sceneView.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            sceneView.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            sceneView.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetColumn(sceneFront, 0);
            Grid.SetRow(sceneFront, 0);
            Grid.SetColumn(sceneTop, 1);
            Grid.SetRow(sceneTop, 0);
            Grid.SetColumnSpan(sceneStats, 2);
            Grid.SetRow(sceneStats, 1);
            Grid.SetColumnSpan(sceneNoSensor, 2);
            Grid.SetRow(sceneNoSensor, 0);
            sceneView.Children.Add(sceneFront);
            sceneView.Children.Add(sceneTop);
            sceneView.Children.Add(sceneStats);
            sceneView.Children.Add(sceneNoSensor);

            var main = mainArea;
            main.Children.Add(views);

            // игровой экран вдвоём (trial-duel, S4, T107e): три колонки DuoLayout вместо views,
            // зоны игроков слева и справа, в центре панели видео/сцены, поверх — разделители
            duoViews.Margin = views.Margin;
            main.Children.Add(duoViews);
            duoViews.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            duoViews.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            duoViews.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            duoLeftZone.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            duoLeftZone.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            Grid.SetRow(game.ZoneScoreElement(0), 0);
            duoLeftZone.Children.Add(game.ZoneScoreElement(0));
            zoneGhostLeft.ShowLabels = false;
            zoneGhostLeft.ShowFloor = false; // сетка пола, подписи и стрелка направления в зонах не рисуются
            zoneGhostLeft.ShowDirectionArrow = false;
            zoneGhostLeft.ReferenceOpacity = 0.35; // бледный призрак эталона (trial-duel, S5)
            Grid.SetRow(zoneGhostLeft, 1);
            zoneGhostLeft.Margin = new Thickness(0, 0, DuoLayout.DividerPx, 0); // контент не рисуется в полосе разделителя
            duoLeftZone.Children.Add(zoneGhostLeft);
            Grid.SetRow(game.ZoneHintElement(0), 1); // подсказка «игрока не видно» поверх холста зоны (S8, T107f)
            duoLeftZone.Children.Add(game.ZoneHintElement(0));
            Grid.SetColumn(duoLeftZone, 0);
            duoViews.Children.Add(duoLeftZone);
            Grid.SetColumn(duoCenter, 1);
            duoViews.Children.Add(duoCenter);
            duoRightZone.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            duoRightZone.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            Grid.SetRow(game.ZoneScoreElement(1), 0);
            duoRightZone.Children.Add(game.ZoneScoreElement(1));
            zoneGhostRight.ShowLabels = false;
            zoneGhostRight.ShowFloor = false;
            zoneGhostRight.ShowDirectionArrow = false;
            zoneGhostRight.ReferenceOpacity = 0.35;
            Grid.SetRow(zoneGhostRight, 1);
            zoneGhostRight.Margin = new Thickness(DuoLayout.DividerPx, 0, 0, 0);
            duoRightZone.Children.Add(zoneGhostRight);
            Grid.SetRow(game.ZoneHintElement(1), 1);
            duoRightZone.Children.Add(game.ZoneHintElement(1));
            Grid.SetColumn(duoRightZone, 2);
            duoViews.Children.Add(duoRightZone);
            Grid.SetColumnSpan(duoDividerLayer, 3);
            duoDividerLayer.Children.Add(duoLeftDivider);
            duoDividerLayer.Children.Add(duoRightDivider);
            duoViews.Children.Add(duoDividerLayer);

            main.Children.Add(sceneView);
            game.Overlay.Visibility = Visibility.Collapsed;
            main.Children.Add(game.Overlay); // слой паузы, отсчёта и результатов над сценой (S54)

            DockPanel.SetDock(bars, Dock.Top);
            playRoot.Children.Add(bars);

            // игровое оформление (S52): полосы HUD над и под сценой, в отладке скрыты
            DockPanel.SetDock(game.Top, Dock.Top);
            game.Top.Visibility = Visibility.Collapsed;
            playRoot.Children.Add(game.Top);
            DockPanel.SetDock(game.Bottom, Dock.Bottom);
            game.Bottom.Visibility = Visibility.Collapsed;
            playRoot.Children.Add(game.Bottom);
            playRoot.Children.Add(main);

            // ступени окна (specs/player/trial-pre-game.md, S69, T68): игровой экран или экраны до трека
            shell.Children.Add(playRoot);
            preGame.Root.Visibility = Visibility.Collapsed;
            shell.Children.Add(preGame.Root);
            shell.Children.Add(gestureOverlay.Root); // слой жестов поверх обеих ступеней (S74, T76)
            // обёртка игровой площади (T109lf, «Считалка» specs/player/trial-layout-gesture.md):
            // содержимое окна лежит в контейнере площади, отношение сторон не уже 1,65 к 1; на
            // узком окне площадь по центру по вертикали, сверху и снизу полосы цвета фона окна.
            // Все расчёты размеров меряют shell, то есть площадь: UpdateGridMetrics, слой жестов
            // (курсор, зоны целей, проверка «помещается в сетку»), SetWindowSize меню паузы
            playArea.VerticalAlignment = VerticalAlignment.Top; // сдвиг сверху, полосы поровну
            playAreaHost.Children.Add(playArea);
            playArea.Children.Add(shell);
            Content = playAreaHost;
            playAreaHost.SizeChanged += (s, e) => ApplyPlayArea();
            // размеры меню паузы от площади (S148, T109m5): оверлей между полосами HUD площади по
            // высоте не равен — размеры передаются так же, как PreGameChrome.UpdateGridMetrics
            shell.SizeChanged += (s, e) => game.SetWindowSize(shell.ActualWidth, shell.ActualHeight);
            preGame.DebugRequested += () => SetUiMode(UiMode.Debug);

            // Общий вход команд (T111f2b2, «Переходники: один вход команд»): окно только
            // собирает части — включатели, вход, автомат, реестр действий, координатор —
            // и источник жестов; куда ведут «да» и «нет», решает таблица переходов.
            inputOptions = new InputOptions { Mode = uiMode, Gestures = gestures.Enabled, Microphone = true }; // голос включён по умолчанию (VoiceController.Enabled): сам голос создаётся ниже, включение переносит ToggleVoice
            machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login));
            actions = new FlowActions();
            coordinator = new FlowCoordinator(machine, actions, journal, ReadFlowState);
            userInput = new UserInput(
                coordinator.Handle,
                toRun =>
                {
                    if (Dispatcher.CheckAccess())
                    {
                        toRun(); // уже в потоке интерфейса: исполняется сразу
                    }
                    else
                    {
                        Dispatcher.BeginInvoke(toRun); // событие сенсора — в поток интерфейса (К9)
                    }
                },
                inputOptions);
            RegisterFlowActions();
            gestureInput = new GestureInput(gestures, userInput, journal); // кивок и покачивание идут через общий вход: подписки окна на Shake и FreeNod сняты (T111f2b2)
            pointerInput = new PointerInput(this, userInput); // мышь по кнопкам с объявленной командой: «назад» шапки — через таблицу (T111f2c2); освобождается вместе с окном — как gestureInput, у окна нет Dispose-сайта

            preGame.TutorialRequested += OpenTutorialFromHeader; // «✋ Обучение» в шапке (S80, T78)
            preGame.TutorialSkipRequested += FinishTutorial; // «Пропустить» (S80, T78)
            preGame.TutorialSpeakerToggled += ToggleTutorialSpeaker; // кнопка звука (S81, T78)
            preGame.SceneCheckSkipped += SkipSceneCheck; // «Позже» на быстрой проверке сцены (S114, T109s)
            gestures.Activated += OnGestureActivated; // нажатия жестом: зачёт шагов обучения (S82, T78)
            voice = new VoiceController(RepoRoot()); // голосовые команды: модель, устройство, состояние (S86, T82)
            preGame.VoiceToggled += ToggleVoice; // кнопка микрофона в шапке (S90)
            voiceInput = new VoiceInput(voice, userInput, journal, LegacyVoiceCommand); // голос через общий вход: «да» — Confirm(Voice) по таблице, остальное — прежний маршрут окна (T111f2b3)
            voice.StatusChanged += OnVoiceStatusChanged; // индикатор шапки (S86)
            preGame.RecordOpened += seq => OpenRecord(ResolveTake(seq)); // из библиотеки берётся запомненное исполнение связки (T95, раздел 5)
            preGame.TakeSelected += seq => OpenRecord(seq); // выбор исполнения на карточке записи (T95, раздел 7)
            preGame.LibraryRequested += () => preGame.Show(PreGameScreen.Records); // «Назад» карточки и шапки ведут к записям стиля (S145)
            preGame.StartRequested += () => StartFromCard(); // «Старт» на карточке (S66, T70)

            // Экраны показа (S106, trial-dance-flow.md, T109o2): «Посмотреть» — режим показа,
            // «Сразу танцевать» и «Танцевать» — попытка (через ожидание начальной позы при
            // сенсоре), «К трекам» экрана «Показ закончен» — в главное меню
            preGame.PreviewWatchSelected += StartPreview;
            preGame.PreviewDanceSelected += () => { ShowPreGame(false); StartAttempt(); };
            preGame.PreviewDoneDanceSelected += () => { ShowPreGame(false); StartAttempt(); };
            preGame.PreviewDoneLibrarySelected += () => BackToLibrary();
            preGame.SpeedSelected += v => speedSlider.Value = v; // ступень скорости с карточки записи (S92, T93): тот же путь, что кнопки игрового экрана
            preGame.ViewCameraSelected += PickCardView; // выбор положения на экране «Ракурс» (S146, T109lc)
            preGame.ViewsCountSelected += SetViewsCount; // кнопки «Один ракурс»/«Два ракурса» экрана «Ракурсы эталона» (S130, S134, T109zc2)
            preGame.SecondViewSelected += PickSecondView; // положения ряда второго ракурса (S132, T109zc)

            // экран профиля и вход (S67, T71, T72); хранилище --profiles (S68)
            profilesPath = opts.Profiles == null
                ? ProfileStore.DefaultPath
                : Path.IsPathRooted(opts.Profiles) ? opts.Profiles : Path.Combine(RepoRoot(), opts.Profiles);
            preGame.ProfileOpened += () => OpenProfiles();
            preGame.ProfileClosed += CloseProfiles; // «Назад» на профиле, «Отмена» в перезаписи мерок (S67)
            preGame.LoginAccepted += () => // «Это я» на входе (S60, S61, T72b)
            {
                if (ritualMatch.Profile != null)
                {
                    EnterAs(ritualMatch.Profile, ritualMeasures);
                }
                else
                {
                    remeasureProfileId = null;
                    preGame.Show(PreGameScreen.Menu); // после входа открывается главное меню (S140)
                }
            };
            preGame.RitualRequested += id => // «Перезаписать мерки» на профиле (S67, T72b); «Повторить» на входе больше нет (trial-scene S111, T109s)
            {
                remeasureProfileId = id;
                ShowLogin();
            };
            preGame.DuoPlayRequested += EnterDuo; // «Играть вдвоём» на входе (trial-duel, раздел 4, T107c)
            preGame.DuoSoloRequested += EnterSolo; // «Войти одному» под именем места (trial-duel, раздел 4)
            preGame.DuoSlotAccepted += AcceptDuoSlot; // «Это я» места: профиль закрепляется за местом (T107c2)
            preGame.DuoSlotProfile += OpenDuoSlotProfiles; // «Выбрать профиль» места (T107c2)
            preGame.DuoSlotNewProfile += OpenDuoSlotNewProfile; // «Новый профиль» места (T107c2)
            preGame.DuoAnswerRequested += yes => ApplyDuoAnswer(null, yes); // голос «да»/«нет» на входе вдвоём: ответ без места (T110aa, S23)
            preGame.DuoJoinRequested += () => SwitchLoginMode(toDuo: true); // «Войти вдвоём» с одиночного входа (T107c2)
            preGame.DuoConfirmRequested += () => SwitchLoginMode(toDuo: true); // «Да, вдвоём» вопроса входа (trial-duel-change, T110z1)
            preGame.DuoDeclineRequested += () => // «Нет, один» вопроса входа: отказ запоминается, вопрос скрыт (T110z1, S13)
            {
                duoConfirmDeclined = true;
                preGame.SetDuoConfirmOffer(false);
            };
            preGame.SceneParamsRequested += () => // «Параметры сцены» главного меню (S116, S117, T109t1)
            {
                preGame.SetScene(scene); // таблица строится по свежей сцене
                preGame.Show(PreGameScreen.SceneParams);
            };
            preGame.SceneParamsSaveRequested += ApplySceneParamsSave; // «Сохранить» диагональ (S117, T109t1)
            preGame.SceneSetupRequested += StartSceneSetup; // «Настройка сцены» главного меню (S116, T109t2)
            preGame.Scene3dRequested += OpenScene3d; // «3D сцена» главного меню (S116, T109t2)
            preGame.SettingsRequested += () => preGame.Show(PreGameScreen.Settings); // «Настройки» главного меню (S2, T110ae2)
            preGame.SettingsHoldStepRequested += steps => ApplyTuning(tuning.StepHold(steps)); // «−»/«+» экрана настроек (S2, T110ae2)
            preGame.SceneSetupNext += GoSceneSetupNext; // «Дальше ›» диагонали (S112, T109t2)
            preGame.SceneSetupReady += GoSceneSetupReady; // «Готов» края зоны сенсора (S112, T109t2)
            preGame.SceneSetupRetry += RestartSceneSetupShow; // «Повторить показ» (S113, T110s2)
            preGame.SceneSetupRestart += RestartSceneSetup; // «Повторить настройку» (S113, T110s2)
            preGame.SceneSetupKeep += KeepSceneSetupAsIs; // «Сохранить как есть» (S113, T109t2)
            preGame.SceneSetupFinishRequested += () =>
            {
                if (sceneSetupActive && sceneSetupStage == SceneSetupStage.Done)
                {
                    FinishSceneSetup(); // кивок, голос «да» или кнопка «Готов» шага итога (S126, T110ac)
                }
            };
            preGame.PlayersCountSelected += SetPlayersCount; // «Игроки: 1 · 2» на карточке записи (trial-duel, раздел 4)
            preGame.ProfileCreated += (name, color) => CreateProfile(name, color);
            preGame.ProfileEdited += (id, name, color) => EditProfile(id, name, color);
            preGame.ProfileSelected += id => SelectProfile(id);
            preGame.ProfileDeleted += id => DeleteProfile(id);

            // локальная модель советов и раздел «Что потренировать дальше» (trial-history,
            // разделы 5-6, T103d2b); отладка клиента идёт и из фоновых потоков — в поток интерфейса
            advisor = new AdvisorClient(RepoRoot(), AdvisorDebug);
            preGame.RecommendationOpened += seq => OpenRecord(ResolveTake(seq)); // «Открыть» рекомендации: тот же путь, что выбор карточки в библиотеке
            preGame.RecommendSectionShown += AdvisorOnSectionShown;
            preGame.ScreenShown += OnPreGameScreenShown;

            // события игрового экрана зовут те же методы, что кнопки отладки (S55)
            game.PlayClick += (s, e) => PlayOrResume(); // кнопка нижней полосы: пауза позой откатывает (S102)
            game.RestartClick += (s, e) => RestartFromZero(viaStartGate: true); // «Сначала» через ожидание позы (S104)
            game.AttemptClick += (s, e) => StartAttempt();
            game.FinalRetryClick += (s, e) => FinalRetry(); // «Старт» итогов: повторить попытку (S151, T110y4)
            game.FinalCloseClick += (s, e) => FinalToTracks(); // «К трекам» финала: тот же путь в библиотеку (S66, T70)
            game.DebugClick += (s, e) => SetUiMode(UiMode.Debug);
            game.BackClick += (s, e) => BackToLibrary(); // «К трекам» (S66, T70)
            game.CameraMenuClick += (s, e) => OpenPauseCameraScreens(); // кнопка ракурса «◉» полосы: экраны положений (S55, T109le)
            game.SpeedSelected += (s, v) => speedSlider.Value = v;
            game.ZoomSelected += (s, v) => zoomSlider.Value = v;
            // Меню паузы (S103): «Продолжить» — с откатом к началу позы, если пауза пришла от неё
            // (S102); «Сначала» — рестарт с нуля (S104); «Ракурс» — экран положений, те же экраны,
            // что на карточке записи (S148, T109le); «К трекам» — в библиотеку
            game.PauseResumeClick += (s, e) => ResumeFromPause();
            game.PauseRestartClick += (s, e) => RestartFromZero(viaStartGate: true); // «Сначала» через ожидание позы (S104)
            game.PauseCameraClick += (s, e) => OpenPauseCameraScreens();
            game.PauseBackClick += (s, e) => BackToLibrary();
            game.PreviewStopClick += (s, e) => StopPreviewByButton(); // «Остановить показ» (S106, T109o2)
            // Экраны ракурсов на паузе (S146, S148, T109le): выбор положения меняет ракурс тем же
            // путём, что кнопка ракурса (время трека сохраняется, S134); второй ракурс и число
            // ракурсов — те же методы, что карточка и голос (применяются сразу и сохраняются)
            game.PauseCameraPicked += number => SwitchAngle("c" + number.ToString("00", CultureInfo.InvariantCulture));
            game.PauseSecondPicked += number =>
            {
                PickSecondView(number); // второй ракурс запоминается, сохраняется, второй вид сразу (S132, S134)
                RefreshPauseCameraScreens(); // подсветка ряда второго ракурса
            };
            game.PauseViewsCountSelected += count =>
            {
                SetViewsCount(count); // число ракурсов сразу и с сохранением (S130, S134)
                RefreshPauseCameraScreens(); // «Второй ›» и подсветка числа
            };

            if (opts.Mode == "scene")
            {
                modeBox.SelectedIndex = 1; // стартовый режим --mode scene (S16), сразу включает панель сцены
            }

            SetStatus("Загрузка...");
            PreviewKeyDown += (s, e) =>
            {
                // клавиатурный фокус-гард (specs/player/trial-pre-game.md, S100, T109a): при фокусе
                // в текстовом поле клавиша уходит полю, горячие клавиши окна молчат; Esc как раньше
                if (e.Key != Key.Escape
                    && (Keyboard.FocusedElement is System.Windows.Controls.Primitives.TextBoxBase
                        || Keyboard.FocusedElement is System.Windows.Controls.PasswordBox))
                {
                    return;
                }

                // клавиша в журнал (T110ad2, контракт «Ввод»): только те, на которые окно реагирует ниже
                if (e.Key == Key.Space || e.Key == Key.R || e.Key == Key.F4 || e.Key == Key.F11
                    || (uiMode == UiMode.Game && (e.Key == Key.G || e.Key == Key.V)))
                {
                    journal?.Input("key", e.Key.ToString());
                }

                if (e.Key == Key.Space)
                {
                    e.Handled = true;
                    PlayOrResume(); // продолжение одним путём с «Продолжить» меню (S102)
                }
                else if (e.Key == Key.R)
                {
                    e.Handled = true;
                    RestartFromZero(viaStartGate: true); // «Сначала» через ожидание позы (S104)
                }
                else if (e.Key == Key.F4)
                {
                    e.Handled = true; // оформление окна (S50): отладка и игра по кругу
                    SetUiMode(uiMode == UiMode.Game ? UiMode.Debug : UiMode.Game);
                }
                else if (e.Key == Key.F11)
                {
                    e.Handled = true; // полный экран по F11 в обе стороны, в любом оформлении и на любой ступени (specs/player/trial-fullscreen.md, S2)
                    ApplyFullScreen(!(WindowStyle == WindowStyle.None));
                }
                else if (e.Key == Key.G && uiMode == UiMode.Game)
                {
                    e.Handled = true; // жесты включены и выключены клавишей G (S79)
                    gestures.Enabled = !gestures.Enabled;
                    inputOptions.Gestures = gestures.Enabled; // включатель источника — в общий вход (T111f2b2)
                }
                else if (e.Key == Key.V && uiMode == UiMode.Game)
                {
                    e.Handled = true; // голос включается и выключается клавишей V (S90, T82)
                    ToggleVoice();
                }
            };
            timer.Tick += (s, e) => OnTick();
            timer.Start();
            Closing += (s, e) => StopNow();
            Loaded += async (s, e) => await ApplyStartup();
        }

        /// <summary>Модель советов запускается сама только в обычной игре: в состояниях снимков
        /// (--game-state) и в регрессиях раздел показывает шаблонную фразу без запуска модели
        /// (trial-history, S12, T103d2b); в регрессии pregame модель включает явный шаг
        /// --live-advisor (AdvisorOpenAndAsk напрямую).</summary>
        private bool AdvisorAutoEnabled => opts.GameState == null && opts.Regress == null;

        /// <summary>Зацепка проверок без сенсора (trial-duel-change, T110z1, S16): число людей на
        /// экране входа в демо — его ведут UpdateLoginMode и StepRitual; −1 (по умолчанию) — число
        /// людей не подменяется, демо-вход ведут состояния снимков и регрессия, как прежде.</summary>
        public int LoginDemoPeople { get; set; } = -1;

        // --- Полная настройка сцены (specs/player/trial-scene.md, S112, S113, T110s2). ---

        /// <summary>Подсказки шагов полной настройки (specs/player/trial-labels.md, «Экраны сцены»; S112, T110s2).</summary>
        private const string SceneSetupHintDiagonal = "Выберите диагональ телевизора";

        private const string SceneSetupHintReady =
            "Встаньте на своё место, лицом к телевизору. Показы делаются три раза: отсюда, затем на шаг влево и на шаг вправо.";

        private const string SceneSetupHintPoints = "Покажите рукой на точку и держите, пока не заполнится кольцо";

        private const string SceneSetupHintRetry = "Не получилось, покажите на точки ещё раз";

        /// <summary>Тексты шага места (S128, T110af3b): заголовки подсказки, строка «Стойте
        /// на месте» в зоне и строка состояния возврата в зону на шаге показов.</summary>
        private const string SceneSetupPlaceTitleLeft = "Сместитесь на шаг влево";

        private const string SceneSetupPlaceTitleRight = "Сместитесь на шаг вправо";

        private const string SceneSetupPlaceTitleCenter = "Вернитесь в центр";

        private const string SceneSetupPlaceStay = "Стойте на месте";

        private const string SceneSetupZoneReturnLeft = "Вернитесь на шаг влево";

        private const string SceneSetupZoneReturnRight = "Вернитесь на шаг вправо";

        private const string SceneSetupZoneReturnCenter = "Вернитесь в центр";

        // --- Диагностика «Сначала» (T106h): только в режиме регрессии (--regress ...), в обычной
        // игре окно ничего не печатает. Строки копятся в буфер, регрессия сливает их в свой лог. ---
        private bool RestartDiagActive => opts.Regress != null && restartDiagClock.IsRunning
            && restartDiagClock.Elapsed.TotalSeconds <= 2.0;

        // --- Поза остановки (specs/player/trial-dance-flow.md, S101-S103) ---

        // --- Ожидание начальной позы (specs/player/trial-dance-flow.md, S104-S105, T109n) ---

        /// <summary>Имена конечностей для подсказки (specs/player/trial-labels.md): плечо и
        /// предплечье одной руки, бедро и голень одной ноги — одно имя; индексы — порядок
        /// CanonicalFrame.BoneNames.</summary>
        private static readonly (string Name, int[] Bones)[] StartGateLimbs =
        {
            ("Правая рука", new[] { 1, 3 }), // uArmR, lArmR
            ("Левая рука", new[] { 0, 2 }), // uArmL, lArmL
            ("Правая нога", new[] { 5, 7 }), // thighR, shinR
            ("Левая нога", new[] { 4, 6 }), // thighL, shinL
        };

        /// <summary>Надпись, когда человека нет в кадре или его костей меньше минимума (S104, словарь).</summary>
        private const string StartGateNoPersonHint = "Войдите в кадр целиком";

        // --- Показ перед первым прохождением (specs/player/trial-dance-flow.md, S106, T109o2) ---

        // --- Подготовленный звук игровых ступеней скорости (specs/player/trial-sound.md, раздел 4,
        // S7-S12, T106b): на ступени не 1 звучит заранее подготовленный файл вариантов с тем же
        // тоном, носитель беззвучен, второй элемент воспроизведения ведётся за временем трека ---

        private string SelectedKey => trackerBox.SelectedIndex == 2 ? "nuitrack-ai" : trackerBox.SelectedIndex == 1 ? "nuitrack-native" : "kinect";

        // --replay (specs/player/trial-replay.md, раздел «Игра», T111b): секунда записи по кадрам
        // источника (первый кадр записи — минимум DeviceTimeUs; ManualTime у ReplayPoseSource на
        // настоящих часах не идёт) и троттлинг строки отладки не чаще 4 раз в секунду
        private readonly object replayClockSync = new object();
        private double replayFirstUs = double.NaN;
        private double replayLastUs = double.NaN;
        private long lastReplayDebugTicks; // DateTime.UtcNow.Ticks: 250 мс = 2 500 000 тиков

        // --regress capture (specs/player/trial-replay.md, S126, T111c): отдельный трекер жестов
        // протокола — на игру не влияет; питается позой первого человека кадра по времени записи.
        // Кадры приходят из фонового потока ReplayPoseSource, поэтому строка протокола и буфер
        // курсора копятся под captureSync, а журнал и пиксели окна отдаёт тик окна (снимок
        // плоскости — SnapshotCapturePlane, выемку событий — PumpCaptureProtocol в регрессии)
        private readonly GestureTracker captureGestures = new GestureTracker();
        private readonly object captureSync = new object();
        private readonly List<string> captureEvents = new List<string>(); // строки «<сек> nod|shake|cursor …» из потока кадров
        private readonly List<CaptureCursorSample> captureCursorBuffer = new List<CaptureCursorSample>();
        private readonly List<CursorFrameSample> captureCursorFrames = new List<CursorFrameSample>(); // честные метрики курсора, T110h5
        private readonly List<double> captureNodSecs = new List<double>();
        private readonly List<double> captureShakeSecs = new List<double>();
        private double captureCursorLastSec = -1.0; // секунда записи последней строки cursor: строка раз в 0,5 с записи
        private long captureLastFrameTicks; // DateTime.UtcNow.Ticks последнего кадра записи: конец записи — 3 секунды тишины
        private ScreenPlane? capturePlane; // снимок GestureScreenPlane с тика окна: фоновый поток WPF не трогает
        private double captureWidth;       // снимок shell.ActualWidth с тика окна
        private double captureHeight;      // снимок shell.ActualHeight с тика окна

        /// <summary>Кадр протокола курсора (T111c): секунда записи, выданные трекером азимут и угол
        /// над горизонтом в градусах, точка курсора в пикселях окна.</summary>
        internal readonly struct CaptureCursorSample
        {
            public CaptureCursorSample(double sec, double azimuthDeg, double elevationDeg, double xPx, double yPx)
            {
                Sec = sec;
                AzimuthDeg = azimuthDeg;
                ElevationDeg = elevationDeg;
                XPx = xPx;
                YPx = yPx;
            }

            public double Sec { get; }
            public double AzimuthDeg { get; }
            public double ElevationDeg { get; }
            public double XPx { get; }
            public double YPx { get; }
        }

        /// <summary>Расчёт ожиданий регрессии capture (T111c): чистые функции без окна, их проверяет
        /// tests/DanceLab.View.Tests/CaptureRegressTests.cs.</summary>
        internal static class CaptureRegression
        {
            /// <summary>Спокойный кадр: скорость центрированного среднего направления меньше 3 градусов в секунду.</summary>
            public const double CalmSpeedDegPerSec = 3.0;

            /// <summary>Кадр движения: скорость больше 20 градусов в секунду (спека trial-replay, «pointing»).</summary>
            public const double MoveSpeedDegPerSec = 20.0;

            /// <summary>Полширины окна среднего направления (±0,5 секунды).</summary>
            public const double MeanWindowHalfSec = 0.5;

            /// <summary>Шаг курсора больше этого числа пикселей считается прыжком (спокойные кадры, порог 1,0%).</summary>
            public const double StepOverPx = 10.0;

            /// <summary>Набор ожиданий регрессии capture для записи (T111c2).</summary>
            internal enum Expectations
            {
                None,
                Movements,
                Pointing
            }

            /// <summary>Выбор ожиданий по файлу записи (T111c2): маркер лежит в имени каталога записи
            /// (файл всегда skeleton.jsonl), поэтому ищем по всему пути, регистронезависимо:
            /// kinect_movements — Movements, kinect_pointing — Pointing, иначе None
            /// (спека trial-replay, «--regress capture»).</summary>
            public static Expectations ExpectationsOf(string? replayPath)
            {
                var path = replayPath ?? string.Empty;
                if (path.IndexOf("kinect_movements", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return Expectations.Movements;
                }

                if (path.IndexOf("kinect_pointing", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return Expectations.Pointing;
                }

                return Expectations.None;
            }

            /// <summary>Число событий в интервале секунд записи (границы входят).</summary>
            public static int CountEvents(IReadOnlyList<double> eventSecs, double fromSec, double toSec)
            {
                var count = 0;
                foreach (var t in eventSecs)
                {
                    if (t >= fromSec && t <= toSec)
                    {
                        count++;
                    }
                }

                return count;
            }

            /// <summary>Центрированное среднее азимутов кадров окна [fromSec, toSec]: углы разворачиваются
            /// вокруг refAzDeg, чтобы 179 и −179 не дали 0. Кадров в окне нет — NaN.</summary>
            public static double CenteredMeanAzimuthDeg(
                IReadOnlyList<CaptureCursorSample> samples, double fromSec, double toSec, double refAzDeg)
            {
                var sum = 0.0;
                var count = 0;
                foreach (var s in samples)
                {
                    if (s.Sec < fromSec || s.Sec > toSec)
                    {
                        continue;
                    }

                    sum += WrapDegrees(s.AzimuthDeg - refAzDeg);
                    count++;
                }

                return count == 0 ? double.NaN : refAzDeg + (sum / count);
            }

            /// <summary>Скорость центрированного среднего направления на каждом кадре, градусов
            /// в секунду: среднее азимутов половины окна после кадра против половины до кадра
            /// (центры половин разнесены на 0,5 секунды). В одной из половин кадров нет — NaN.</summary>
            public static double[] MeanSpeedsDegPerSec(IReadOnlyList<CaptureCursorSample> samples)
            {
                var result = new double[samples.Count];
                for (var i = 0; i < samples.Count; i++)
                {
                    var t = samples[i].Sec;
                    var before = CenteredMeanAzimuthDeg(samples, t - MeanWindowHalfSec, t, samples[i].AzimuthDeg);
                    var after = CenteredMeanAzimuthDeg(samples, t, t + MeanWindowHalfSec, samples[i].AzimuthDeg);
                    result[i] = double.IsNaN(before) || double.IsNaN(after)
                        ? double.NaN
                        : Math.Abs(after - before) / MeanWindowHalfSec;
                }

                return result;
            }

            /// <summary>Персентиль values по доле fraction (0..1) с линейной интерполяцией
            /// на отсортированной копии; пустой список — 0.</summary>
            public static double Percentile(IReadOnlyList<double> values, double fraction)
            {
                if (values.Count == 0)
                {
                    return 0.0;
                }

                var sorted = values.OrderBy(v => v).ToList();
                var pos = fraction * (sorted.Count - 1);
                var lo = (int)Math.Floor(pos);
                var hi = (int)Math.Ceiling(pos);
                return sorted[lo] + ((sorted[hi] - sorted[lo]) * (pos - lo));
            }

            /// <summary>Индекс кадра, ближайшего по времени записи к samples[anchor].Sec + offsetSec; кадров нет — −1.</summary>
            private static int SampleNear(IReadOnlyList<CaptureCursorSample> samples, int anchor, double offsetSec)
            {
                var target = samples[anchor].Sec + offsetSec;
                var best = -1;
                var bestDiff = double.MaxValue;
                for (var i = 0; i < samples.Count; i++)
                {
                    var diff = Math.Abs(samples[i].Sec - target);
                    if (diff < bestDiff)
                    {
                        bestDiff = diff;
                        best = i;
                    }
                }

                return best;
            }

            /// <summary>Угол, приведённый к интервалу (−180, 180].</summary>
            public static double WrapDegrees(double deg)
            {
                var wrapped = deg - (360.0 * Math.Floor((deg + 180.0) / 360.0));
                return wrapped > 180.0 ? wrapped - 360.0 : wrapped;
            }

            /// <summary>Числа строки «cursor:» (T111c).</summary>
            internal sealed class CursorMetrics
            {
                public int CalmCount;          // спокойных кадров
                public int MoveCount;          // кадров движения
                public int StepCount;          // шагов между спокойными кадрами
                public double ShareStepsOverPx; // доля шагов больше 10 пикселей среди спокойных
                public double StepP99Px;       // 99-й процентиль шага, пиксели
                public double SpreadP90Deg;    // размах выданного направления за 1 секунду, p90, градусы
                public double LagP90Deg;       // отставание выданного направления от среднего, p90, градусы
            }
        }

    }
}

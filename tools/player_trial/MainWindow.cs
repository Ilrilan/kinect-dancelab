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
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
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
    internal sealed class MainWindow : Window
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

        private static readonly Brush Panel = new SolidColorBrush(Color.FromRgb(0x1b, 0x1c, 0x22));
        private static readonly Brush Text = new SolidColorBrush(Color.FromRgb(0xe6, 0xe6, 0xea));
        private static readonly Brush RingIdle = new SolidColorBrush(Color.FromRgb(0x2a, 0x2c, 0x34));

        /// <summary>Заливка активной кнопки камеры (primary, как LeftColor в SkeletonCanvas).</summary>
        private static readonly Brush RingActive = new SolidColorBrush(Color.FromRgb(0x42, 0xa5, 0xf5));

        /// <summary>Тёмная подпись на выбранной (синей) кнопке камеры (S24): тёмный текст на синем.</summary>
        private static readonly Brush RingActiveText = new SolidColorBrush(Color.FromRgb(0x10, 0x11, 0x14));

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
        private readonly RitualTracker ritual = new RitualTracker();
        private double ritualT;                                   // часы ритуала, секунды
        private double leaderT;                                   // часы призрака-руководителя, секунды
        private ProfileMatch ritualMatch = new ProfileMatch(null, 0.0);
        private BodyMeasures? ritualMeasures;
        private RitualState lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
        private bool ritualFinished;                              // Done обработан
        private bool ritualDemo;                                  // демо-человек вместо сенсора
        private bool ritualFrozen;                                // часы стоят (снимки состояний)
        private string? remeasureProfileId;                       // перезапись мерок профиля; null: обычный вход
        private DateTime ritualLastTickUtc = DateTime.MinValue;
        private double leaderAbsentSec;                             // человека нет, секунды (часы призрака)
        private double ritualDoneT;                                 // часы ритуала в момент завершения
        private bool ritualDemoStand;                               // демо-человек стоит неподвижно (таймаут)

        /// <summary>Верхняя граница прогона демо-ритуала в регрессиях и снимках (секунды
        /// ритуала, T110v): конец расписания руководителя, задержка демо-человека, удержание
        /// счёта, устаканивание и запас. Считается от констант ядра: правка времён ритуала
        /// (HoldSec/TimeoutSec, T110u) поднимает её сама; циклы с прерыванием (середина счёта,
        /// Done, таймаут) выходят раньше границы.</summary>
        private const double RitualDemoLimitSec = RitualLeader.DurationSec + RitualDemo.LagSec
            + RitualTracker.HoldSec + RitualTracker.SettleSec + 2.0;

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

        /// <summary>Игрок по стороне места (trial-duel, раздел 4): тот, чья сторона совпала; до
        /// первого закрепления — по индексу (0 — левый, 1 — правый). Стороны игроков закрепляются
        /// на старте попытки (T107d), так что после неё игрок со стороной Left и есть левый.</summary>
        private PlayerRun PlayerBySide(PlayerSide side)
        {
            foreach (var run in duoPlayers)
            {
                if (run.Side == side)
                {
                    return run;
                }
            }

            return duoPlayers[side == PlayerSide.Left ? 0 : 1];
        }

        /// <summary>Идентификаторы демо-людей входа вдвоём (синтетика снимков и регрессии, не сенсор).</summary>
        private const int DuoDemoLeftId = 9001;

        private const int DuoDemoRightId = 9002;

        /// <summary>Демо-вход вдвоём (состояния снимков login-duo и регрессия duo): два демо-человека по сторонам.</summary>
        private bool duoLoginDemo;

        /// <summary>Места входа вдвоём: тела кадра раскладывает PlayerSlots (trial-duel, раздел 4).</summary>
        private PlayerSlots loginSlots = new PlayerSlots();

        /// <summary>Места игроков на попытке (trial-duel, раздел 4 «Ход попытки», T107d): экземпляр
        /// попытки, отдельный от мест входа; стороны и тела закреплены на старте попытки.</summary>
        private readonly PlayerSlots attemptSlots = new PlayerSlots();

        /// <summary>Счёт «Три счёта» входа вдвоём: экземпляр на место (trial-duel, раздел 4).</summary>
        private readonly RitualTracker[] duoRitual = { new RitualTracker(), new RitualTracker() };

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
        private readonly UserProfile?[] duoSlotProfiles = { null, null };

        /// <summary>Место, ждущее выбор профиля на экране профилей (T107c2): 0 — левое, 1 — правое.</summary>
        private int? duoSlotChoosing;

        /// <summary>Место, ждущее новый профиль на карточке создания (T107c2): 0 — левое, 1 — правое.</summary>
        private int? duoSlotCreating;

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
        // T110x): рука за краем окна держится PageHoldSec — страница переворачивается, зона
        // начинается за краем дальше PageEdgeZone доли ширины. Константы по правилу спеки; в
        // GestureTracker их ещё нет (ядро в этой задаче не меняется), окно держит свои значения.
        private const double PageHoldSec = 2.0;

        private const double PageEdgeZone = 0.03;

        /// <summary>Листание у края на экране «Стиль» (T110y1, S149): один листаемый список —
        /// один EdgePager; Reset при входе на экран.</summary>
        private readonly EdgePager stylesPager = new EdgePager(PageHoldSec, PageEdgeZone);

        /// <summary>Трекер признака покоя руки для листания (T110y1): тот же демо-позе/кадр, что
        /// тик жестов, отдельные часы — Pointing.Still последнего кадра читает EdgePager.</summary>
        private readonly GestureTracker stylesPagerTracker = new GestureTracker();

        /// <summary>Часы трекера листания (T110y1), секунды.</summary>
        private double stylesPagerSec;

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

        /// <summary>Быстрая проверка сцены идёт (S114, T109s).</summary>
        private bool sceneCheckActive;

        /// <summary>Номер подсвеченной точки быстрой проверки, 0..2.</summary>
        private int sceneCheckIndex;

        /// <summary>Ошибки зафиксированных точек, м (S114).</summary>
        private readonly double[] sceneCheckErrors = new double[SceneCheckPoints.Length];

        /// <summary>Часы быстрой проверки (S114, T110s3): ведут кадры трекера руки и удержания
        /// приёма — те же часы, что копят удержание.</summary>
        private double sceneCheckClock;

        /// <summary>Трекер руки быстрой проверки (S114, T110s3): тот же GestureTracker, что на
        /// шаге показов полной настройки (T110s2); даёт признак остановки и точку остановки.</summary>
        private readonly GestureTracker sceneCheckTracker = new GestureTracker();

        /// <summary>Приём показа быстрой проверки (S114, T110s3): тот же счётчик удержаний, что
        /// в полной настройке (SceneSetupShowAccept, T110s2) — 4 секунды остановленной руки,
        /// сброс при дрейфе больше 3 градусов.</summary>
        private readonly SceneSetupShowAccept sceneCheckAccept = new(SceneSetupRayHoldSec, SceneSetupHoldDriftDeg);

        // --- Полная настройка сцены (specs/player/trial-scene.md, S112, S113, T110s2): диагональ,
        // итеративная калибровка по пяти точкам на экране: проходы показов, поправки, предел проходов. ---

        /// <summary>Точки калибровки в долях игрового поля в порядке показа (S112, T110s2):
        /// центр, левая верхняя, правая верхняя, правая нижняя, левая нижняя; отступ 0,15 на глаз.</summary>
        private static readonly (double U, double V)[] SceneSetupTargets =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        /// <summary>Остановка луча удержана столько, прежде чем показ принят, секунды
        /// (S112, «Удержания в игре»: 4 секунды).</summary>
        private const double SceneSetupRayHoldSec = 4.0;

        /// <summary>Сдвиг направления точки остановки за удержание больше этого — удержание
        /// начинается заново, градусы (S112, на глаз).</summary>
        private const double SceneSetupHoldDriftDeg = 3.0;

        /// <summary>Столько проходов показов отводится на настройку; дальше — «Точность низка» (S113, на глаз).</summary>
        private const int SceneSetupMaxPasses = 4;

        /// <summary>Сколько секунд держится строка «Поправка внесена…» перед следующим проходом (S113, на глаз).</summary>
        private const double SceneSetupPauseSec = 4.0;

        /// <summary>Этапы полной настройки сцены (S112, S113, T110s2).</summary>
        private enum SceneSetupStage
        {
            Diagonal,

            Ready,

            Points,

            Retry,

            AccuracyLow,

            Done,
        }

        /// <summary>Полная настройка идёт (S112, T109t2).</summary>
        private bool sceneSetupActive;

        private SceneSetupStage sceneSetupStage = SceneSetupStage.Diagonal;

        /// <summary>Диагональ выбранного шага полной настройки, дюймы; до «Дальше ›» — null.</summary>
        private double? sceneSetupDiagonal;

        /// <summary>Принятые показы всех проходов по порядку (S113): показы копятся, решатель идёт по всем сразу.</summary>
        private readonly List<ScreenAim> sceneSetupAims = new();

        /// <summary>Принятые показы текущего прохода (S113): сбрасываются, когда решатель не сошёлся.</summary>
        private readonly List<ScreenAim> sceneSetupPassAims = new();

        /// <summary>Номер начатого прохода показов, 1..SceneSetupMaxPasses (S113).</summary>
        private int sceneSetupPass = 1;

        /// <summary>Сколько проходов доведено до решателя и сошлось (S113): «Сцена настроена» не раньше второго.</summary>
        private int sceneSetupPassesDone;

        /// <summary>Номер подсвеченной точки прохода, 0..4 (S112).</summary>
        private int sceneSetupPoint;

        /// <summary>Экран, действовавший в текущем проходе: начальное приближение решателя (S112).</summary>
        private ScreenPlane? sceneSetupActing;

        /// <summary>Экран прошлого решения: действует после поправки (S113).</summary>
        private ScreenPlane? sceneSetupSolved;

        /// <summary>Среднее смещение показов прошлого сошедшегося прохода, м (S113).</summary>
        private double sceneSetupLastMeanM = double.NaN;

        /// <summary>До каких часов настройки держится строка результата перед следующим проходом;
        /// паузы нет — −1 (S113).</summary>
        private double sceneSetupPauseUntil = -1.0;

        /// <summary>Свой отслеживатель луча руки полной настройки: независим от часов слоя жестов.</summary>
        private readonly GestureTracker sceneSetupTracker = new GestureTracker();

        /// <summary>Часы полной настройки для трекера луча и удержаний, секунды.</summary>
        private double sceneSetupClock;

        /// <summary>Правило приёма показа (S112, T110s2): удержание при остановке, дрейф, сдвиг руки.</summary>
        private readonly SceneSetupShowAccept sceneSetupAccept = new(SceneSetupRayHoldSec, SceneSetupHoldDriftDeg);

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

        /// <summary>Пустой список целей (S121, T110b): вход-вопрос подаёт его в Step — курсора
        /// и ореолов нет, кивок и покачивание считаются.</summary>
        private static readonly IReadOnlyList<GestureTarget> NoGestureTargets = new GestureTarget[0];

        private ReconstructedPose? gestureDemoPose = null;       // синтетический человек вместо сенсора (снимки, регрессия)
        private bool gesturesFrozen = false;                     // часы жестов стоят (снимки состояний)
        private PreGameScreen? gestureScreen;                    // экран прошлого тика: при смене жесты сбрасываются
        private string gestureFitsNote = string.Empty;           // последняя заметка о непомещающихся зонах (регрессия, S99)

        /// <summary>Обучение жестам (specs/player/trial-gesture-menu.md, S80-S82, T78; редакция 3, S137: шаг «Остановка танца»): шаг, часы наставника, голос.</summary>
        private bool tutorialOn;                               // обучение идёт (открыто потоком, а не снимком)
        private TutorialStep tutorialStep = TutorialStep.Point;
        private double tutorialT;                              // часы наставника внутри шага, секунды
        private double tutorialPointSec;                       // шаг наведения: курсор показан непрерывно столько
        private bool tutorialFrozen;                           // часы наставника стоят (снимки состояний)
        private DateTime tutorialLastTickUtc = DateTime.MinValue;
        private DateTime sceneLastTickUtc = DateTime.MinValue; // часы реального времени сцены: проверка и настройка (T109t3)
        private readonly TutorialSpeaker tutorialSpeaker = new TutorialSpeaker();

        /// <summary>Шаг «Остановка танца» обучения (S137, T109ze): трекер позы игрока; выдержка
        /// по умолчанию StopPoseParams.HoldSec (четыре секунды) — та же, что в танце, по правилу
        /// владельца о задержках на неподвижное положение 3-5 секунд (T109zg); сработал — шаг
        /// засчитан.</summary>
        private readonly StopPoseTracker tutorialStopTracker = new StopPoseTracker();

        private double tutorialStopWallSec;                    // реальное время шага остановки, секунды

        /// <summary>Канонический кадр игрока вместо сенсора на шаге остановки (регрессия подаёт
        /// StopPoseDemo.Pose(), T109ze): его видят сцена обучения и трекер шага; null — как обычно.</summary>
        private CanonicalFrame? tutorialDemoFrame;

        /// <summary>Голосовые команды (specs/player/trial-voice-menu.md, S84-S90, T82).</summary>
        private readonly VoiceController voice;

        private bool voiceFrozen;                              // часы индикатора голоса стоят (снимок состояния)

        /// <summary>Хранилище профилей запуска (S67, T71): список и текущий профиль.</summary>
        private ProfileStoreState profiles = ProfileStoreState.Empty;

        /// <summary>Файл хранилища профилей из --profiles; относительный путь от корня репозитория (S68, T71).</summary>
        private string profilesPath = string.Empty;

        /// <summary>Текущий профиль из последнего применения хранилища: смена сбрасывает калибровку (S67, T71).</summary>
        private string? appliedProfileId;

        /// <summary>Ступень окна (specs/player/trial-pre-game.md, S66, T70): экраны до трека или игровой экран/отладка.</summary>
        private enum Stage { PreGame, Play }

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
        private readonly StopPoseTracker[] stopPoseTrackers = { new StopPoseTracker(), new StopPoseTracker() };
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
        // и держалась StartGateHoldSec (4 секунды, T110v) у каждого игрока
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

        /// <summary>Окно другой записи тура --tour-set (T42): копия Options с заменённым Seq.</summary>
        public MainWindow(Options opts, string seq) : this(opts.WithSeq(seq))
        {
        }

        public MainWindow(Options options)
        {
            opts = options;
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
            gestures.Shake += OnGestureShake; // покачивание головой: «нет, назад» (S76, T76)
            gestures.FreeNod += () => AnswerHead(true); // кивок без наведённой кнопки: «да» экрана-вопроса (S121, T110b)
            preGame.TutorialRequested += OpenTutorialFromHeader; // «✋ Обучение» в шапке (S80, T78)
            preGame.TutorialSkipRequested += FinishTutorial; // «Пропустить» (S80, T78)
            preGame.TutorialSpeakerToggled += ToggleTutorialSpeaker; // кнопка звука (S81, T78)
            preGame.SceneCheckSkipped += SkipSceneCheck; // «Позже» на быстрой проверке сцены (S114, T109s)
            gestures.Activated += OnGestureActivated; // нажатия жестом: зачёт шагов обучения (S82, T78)
            voice = new VoiceController(RepoRoot()); // голосовые команды: модель, устройство, состояние (S86, T82)
            preGame.VoiceToggled += ToggleVoice; // кнопка микрофона в шапке (S90)
            voice.Command += OnVoiceCommand; // маршрутизация фраз по экранам (S87)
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
            preGame.DuoJoinRequested += () => SwitchLoginMode(toDuo: true); // «Войти вдвоём» с одиночного входа (T107c2)
            preGame.SceneParamsRequested += () => // «Параметры сцены» главного меню (S116, S117, T109t1)
            {
                preGame.SetScene(scene); // таблица строится по свежей сцене
                preGame.Show(PreGameScreen.SceneParams);
            };
            preGame.SceneParamsSaveRequested += ApplySceneParamsSave; // «Сохранить» диагональ (S117, T109t1)
            preGame.SceneSetupRequested += StartSceneSetup; // «Настройка сцены» главного меню (S116, T109t2)
            preGame.Scene3dRequested += OpenScene3d; // «3D сцена» главного меню (S116, T109t2)
            preGame.SceneSetupNext += GoSceneSetupNext; // «Дальше ›» диагонали (S112, T109t2)
            preGame.SceneSetupReady += GoSceneSetupReady; // «Готов» края зоны сенсора (S112, T109t2)
            preGame.SceneSetupRetry += RestartSceneSetupShow; // «Повторить показ» (S113, T110s2)
            preGame.SceneSetupRestart += RestartSceneSetup; // «Повторить настройку» (S113, T110s2)
            preGame.SceneSetupKeep += KeepSceneSetupAsIs; // «Сохранить как есть» (S113, T109t2)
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
            game.FinalRetryClick += (s, e) => StartAttempt();
            game.FinalCloseClick += (s, e) => { HideFinalOverlay(); BackToLibrary(); }; // «К трекам» финала: тот же путь в библиотеку (S66, T70)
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

        /// <summary>Размеры игровой площади в окне (T109lf): считает PreGameChrome.PlayArea.
        /// Окно не уже 1,65 к 1 — площадь равна окну; окно уже — площадь ниже и по центру
        /// по вертикали, сверху и снизу полосы цвета фона окна (фон окна и так заливает).</summary>
        private void ApplyPlayArea()
        {
            var (width, height, top) = PlayArea.Layout(playAreaHost.ActualWidth, playAreaHost.ActualHeight);
            playArea.Width = width;
            playArea.Height = height;
            playArea.Margin = new Thickness(0, top, 0, 0);
        }

        /// <summary>
        /// Полный экран (specs/player/trial-fullscreen.md, контракт): при истине окно без стиля,
        /// без изменения размера, развёрнутое на максимум — закрывает экран целиком; при лжи —
        /// обычное окно: рамка и заголовок, прежние MaxWidth и MaxHeight из конструктора (S2).
        /// </summary>
        private void ApplyFullScreen(bool on)
        {
            if (on)
            {
                MaxWidth = double.PositiveInfinity;
                MaxHeight = double.PositiveInfinity;
                WindowStyle = WindowStyle.None;
                ResizeMode = ResizeMode.NoResize;
                WindowState = WindowState.Maximized;
            }
            else
            {
                MaxWidth = normalMaxWidth;
                MaxHeight = normalMaxHeight;
                WindowStyle = WindowStyle.SingleBorderWindow;
                ResizeMode = ResizeMode.CanResize;
                WindowState = WindowState.Normal;
            }
        }

        /// <summary>
        /// Тёмный стиль кнопки (S23, аудит 2026-11-23): фон RingIdle и светлая подпись всегда;
        /// наведение и нажатие — светлая полупрозрачная вуаль поверх (hover Opacity 0.12,
        /// pressed 0.24), цвет фона и подпись триггеры не меняют — текст читаем под курсором.
        /// Отключённая кнопка тускнеет (bg Opacity 0.4). Шаблон построен кодом (FrameworkElementFactory),
        /// регистрируется как умолчание окна: Resources.Add(typeof(Button), ...).
        /// </summary>
        private static Style CreateDarkButtonStyle()
        {
            var style = new Style(typeof(Button));
            style.Setters.Add(new Setter(BackgroundProperty, RingIdle));
            style.Setters.Add(new Setter(ForegroundProperty, Text));
            style.Setters.Add(new Setter(BorderBrushProperty, new SolidColorBrush(Color.FromRgb(0x3a, 0x3d, 0x47))));
            style.Setters.Add(new Setter(BorderThicknessProperty, new Thickness(1)));
            style.Setters.Add(new Setter(FocusVisualStyleProperty, null));

            var grid = new FrameworkElementFactory(typeof(Grid));

            var bg = new FrameworkElementFactory(typeof(Border), "bg");
            bg.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
            bg.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
            bg.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
            bg.SetValue(Border.CornerRadiusProperty, new CornerRadius(3));
            grid.AppendChild(bg);

            var hover = new FrameworkElementFactory(typeof(Border), "hover");
            hover.SetValue(Border.BackgroundProperty, Brushes.White);
            hover.SetValue(Border.OpacityProperty, 0.0);
            hover.SetValue(Border.CornerRadiusProperty, new CornerRadius(3));
            hover.SetValue(Border.IsHitTestVisibleProperty, false);
            grid.AppendChild(hover);

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            grid.AppendChild(content);

            var template = new ControlTemplate(typeof(Button)) { VisualTree = grid };

            // S23: сеттеры с TargetName допустимы только в Template.Triggers, не в Style.Triggers
            var over = new Trigger { Property = IsMouseOverProperty, Value = true };
            over.Setters.Add(new Setter(OpacityProperty, 0.12, "hover"));
            template.Triggers.Add(over);

            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(OpacityProperty, 0.24, "hover"));
            template.Triggers.Add(pressed);

            var disabled = new Trigger { Property = IsEnabledProperty, Value = false };
            disabled.Setters.Add(new Setter(OpacityProperty, 0.4, "bg"));
            template.Triggers.Add(disabled);

            style.Setters.Add(new Setter(TemplateProperty, template));

            return style;
        }

        /// <summary>
        /// Тёмный стиль ComboBox (E32, 2026-11-23): полный шаблон по образцу Aero2 —
        /// стилизация одними свойствами не перекрашивает popup, шаблон Aero2 красит его
        /// системными кистями. XAML строится в коде (XamlReader.Parse, XAML-файлов в
        /// проекте нет). Части с x:Name обязательны — их ищет код ComboBox: templateRoot,
        /// toggleButton, contentPresenter, PART_Popup, dropDownBorder. Бокс #FF2A2C34,
        /// рамка #FF3A3D47; при наведении и открытом списке рамка #FF5FB3F8, фон не меняется;
        /// отключённый бокс Opacity 0.5. Список: dropDownBorder #FF1B1C22, радиус 4,
        /// отступ сверху 2. Регистрируется как умолчание окна: Resources.Add(typeof(ComboBox), ...).
        /// </summary>
        private static Style CreateDarkComboBoxStyle()
        {
            const string xaml = @"
<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
       TargetType='ComboBox'>
  <Setter Property='Background' Value='#FF2A2C34' />
  <Setter Property='Foreground' Value='#FFE6E6EA' />
  <Setter Property='BorderBrush' Value='#FF3A3D47' />
  <Setter Property='BorderThickness' Value='1' />
  <Setter Property='Padding' Value='8,2,4,2' />
  <Setter Property='SnapsToDevicePixels' Value='True' />
  <Setter Property='Template'>
    <Setter.Value>
      <ControlTemplate TargetType='ComboBox'>
        <Grid x:Name='templateRoot' SnapsToDevicePixels='True'>
          <Grid.ColumnDefinitions>
            <ColumnDefinition Width='*' />
            <ColumnDefinition Width='32' />
          </Grid.ColumnDefinitions>
          <ToggleButton x:Name='toggleButton' Grid.ColumnSpan='2'
                        Background='{TemplateBinding Background}'
                        BorderBrush='{TemplateBinding BorderBrush}'
                        BorderThickness='{TemplateBinding BorderThickness}'
                        Focusable='False' ClickMode='Press'
                        IsChecked='{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}'>
            <ToggleButton.Template>
              <ControlTemplate TargetType='ToggleButton'>
                <Border x:Name='border' Background='{TemplateBinding Background}'
                        BorderBrush='{TemplateBinding BorderBrush}'
                        BorderThickness='{TemplateBinding BorderThickness}'
                        CornerRadius='3' SnapsToDevicePixels='True'>
                  <Path Data='M 0 0 L 4 4 L 8 0 Z' Fill='{TemplateBinding Foreground}'
                        HorizontalAlignment='Right' VerticalAlignment='Center'
                        Margin='0,0,10,0' IsHitTestVisible='False' />
                </Border>
                <ControlTemplate.Triggers>
                  <Trigger Property='IsMouseOver' Value='True'>
                    <Setter TargetName='border' Property='BorderBrush' Value='#FF5FB3F8' />
                  </Trigger>
                  <Trigger Property='IsChecked' Value='True'>
                    <Setter TargetName='border' Property='BorderBrush' Value='#FF5FB3F8' />
                  </Trigger>
                </ControlTemplate.Triggers>
              </ControlTemplate>
            </ToggleButton.Template>
          </ToggleButton>
          <ContentPresenter x:Name='contentPresenter' Grid.Column='0'
                            Content='{TemplateBinding SelectionBoxItem}'
                            ContentTemplate='{TemplateBinding SelectionBoxItemTemplate}'
                            ContentTemplateSelector='{TemplateBinding ItemTemplateSelector}'
                            ContentStringFormat='{TemplateBinding SelectionBoxItemStringFormat}'
                            Margin='{TemplateBinding Padding}'
                            HorizontalAlignment='Left' VerticalAlignment='Center'
                            IsHitTestVisible='False' />
          <Popup x:Name='PART_Popup' AllowsTransparency='True' Focusable='False'
                 IsOpen='{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}'
                 Placement='Bottom' PopupAnimation='Fade'>
            <Border x:Name='dropDownBorder' Background='#FF1B1C22' BorderBrush='#FF3A3D47'
                    BorderThickness='1' CornerRadius='4' Margin='0,2,0,0'
                    MaxHeight='{TemplateBinding MaxDropDownHeight}'
                    MinWidth='{Binding ActualWidth, ElementName=templateRoot}'
                    SnapsToDevicePixels='True'>
              <ScrollViewer Margin='2' VerticalScrollBarVisibility='Auto'
                            HorizontalScrollBarVisibility='Auto' SnapsToDevicePixels='True'>
                <ItemsPresenter KeyboardNavigation.DirectionalNavigation='Contained' />
              </ScrollViewer>
            </Border>
          </Popup>
        </Grid>
        <ControlTemplate.Triggers>
          <Trigger Property='IsEnabled' Value='False'>
            <Setter Property='Opacity' Value='0.5' />
          </Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value>
  </Setter>
</Style>";
            return (Style)System.Windows.Markup.XamlReader.Parse(xaml);
        }

        /// <summary>
        /// Тёмный стиль ComboBoxItem (E32, 2026-11-23): пункты выпадающего списка — фон
        /// #FF1B1C22, текст #FFE6E6EA; наведение #FF2F323C, выбран — #FF42A5F5 с тёмным
        /// текстом #FF101114, отключённый — Opacity 0.5. Шаблон: Border (Background и
        /// BorderBrush от шаблона) + ContentPresenter с отступом 10,6. Вторая XAML-строка,
        /// регистрируется как умолчание окна: Resources.Add(typeof(ComboBoxItem), ...).
        /// </summary>
        private static Style CreateDarkComboBoxItemStyle()
        {
            const string xaml = @"
<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
       TargetType='ComboBoxItem'>
  <Setter Property='Background' Value='#FF1B1C22' />
  <Setter Property='Foreground' Value='#FFE6E6EA' />
  <Setter Property='SnapsToDevicePixels' Value='True' />
  <Setter Property='Template'>
    <Setter.Value>
      <ControlTemplate TargetType='ComboBoxItem'>
        <Border x:Name='bd' Background='{TemplateBinding Background}'
                BorderBrush='{TemplateBinding BorderBrush}' SnapsToDevicePixels='True'>
          <ContentPresenter Margin='10,6' HorizontalAlignment='Left' VerticalAlignment='Center' />
        </Border>
        <ControlTemplate.Triggers>
          <Trigger Property='IsMouseOver' Value='True'>
            <Setter TargetName='bd' Property='Background' Value='#FF2F323C' />
          </Trigger>
          <Trigger Property='IsSelected' Value='True'>
            <Setter TargetName='bd' Property='Background' Value='#FF42A5F5' />
            <Setter Property='Foreground' Value='#FF101114' />
          </Trigger>
          <Trigger Property='IsEnabled' Value='False'>
            <Setter Property='Opacity' Value='0.5' />
          </Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value>
  </Setter>
</Style>";
            return (Style)System.Windows.Markup.XamlReader.Parse(xaml);
        }

        /// <summary>
        /// Строка состояния (S25): длинные сообщения обрезаются многоточием (MaxWidth 640),
        /// полный текст живёт в подсказке.
        /// </summary>
        private void SetStatus(string text)
        {
            status.Text = text;
            status.ToolTip = text;
        }

        /// <summary>Карточка записи по Seq из каталога: полоса поз, ряд исполнений связки и экран
        /// карточки (specs/player/trial-pre-game.md, S65, T69; T95, разделы 5, 7). Связка — записи
        /// того же стиля, класса и номера; выбор запоминается на время запуска окна.</summary>
        private void OpenRecord(string seq)
        {
            EnsureHistory(); // история читается при первом показе карточки записи (trial-history, раздел 6)
            var entry = catalog.FirstOrDefault(e => e.Seq == seq);
            if (entry == null)
            {
                return;
            }

            cardSeq = seq; // «Старт» карточки грузит эту запись (S66, T70)
            takeSelection[TakeKey(entry)] = seq;
            preGame.SetRecord(entry);
            preGame.SetTakes(TakesOf(entry), entry);
            preGame.Show(PreGameScreen.Record);
            preGame.SetSpeed(speedFactor); // подсветка ряда «Скорость» на карточке (S92, T93)
            UpdateCardViewCamera(); // строка «Ракурс» карточки по исполнению cardSeq (раздел 13, T108c); смена исполнения (TakeSelected) идёт тем же путём
        }

        /// <summary>Исполнения связки записи (T95, раздел 5): тот же стиль, класс и номер,
        /// порядок CompareTakes — с видео сначала, затем по номеру танцора, затем по имени.
        /// Полный танец — единственное исполнение сам, а не связки того же номера
        /// (specs/player/trial-catalog.md, раздел 12, поправка первого контура T98a).</summary>
        private List<RecordEntry> TakesOf(RecordEntry entry)
        {
            if (entry.Full)
            {
                return new List<RecordEntry> { entry };
            }

            var takes = catalog.Where(e => !e.Full
                && e.GenreCode == entry.GenreCode
                && e.Advanced == entry.Advanced
                && e.TypeNo == entry.TypeNo).ToList();
            takes.Sort(PreGameChrome.CompareTakes);
            return takes;
        }

        /// <summary>Ключ связки в takeSelection (T95, раздел 9): стиль, класс, номер.</summary>
        private static string TakeKey(RecordEntry entry)
        {
            return entry.GenreCode + "|" + (entry.Full ? "full" : entry.Advanced ? "advanced" : "basic")
                + "|" + entry.TypeNo;
        }

        /// <summary>Открытие связки из библиотеки (T95, раздел 5): запомненное исполнение,
        /// если оно есть, иначе первое — Seq события RecordOpened.</summary>
        private string ResolveTake(string seq)
        {
            var entry = catalog.FirstOrDefault(e => e.Seq == seq);
            if (entry != null && takeSelection.TryGetValue(TakeKey(entry), out var remembered))
            {
                return remembered;
            }

            return seq;
        }

        /// <summary>«Старт» на карточке записи (S66): грузится запись карточки; при первом
        /// прохождении (S106, T109o2) открывается предложение показа, иначе игровой экран
        /// с отсчётом попытки.</summary>
        private void StartFromCard()
        {
            if (cardSeq.Length == 0) { return; }
            opts = opts.WithSeq(cardSeq);
            LoadRecord(opts.Seq);
            if (PreviewOfferWanted())
            {
                // Предложение показа (S106, T109o2): экран предложения вместо попытки; носитель,
                // открывшийся за экраном, ставится на нуль и стоит (ветка MediaOpened держит и
                // более позднее открытие). Предложение один раз на запись за запуск окна.
                previewOfferShownSeq = opts.Seq;
                if (mediaOk && !paused) { media.Pause(); paused = true; }
                if (viewCount == 2 && media2Ok) { media2.Pause(); }
                if (speedSoundFile != null) { speedMedia.Pause(); }
                UpdatePlayButton();
                preGame.Show(PreGameScreen.PreviewOffer);
                return;
            }

            ShowPreGame(false);
            StartAttempt();
        }

        /// <summary>Предложение показа (S106, trial-dance-flow.md, T109o2): в истории профиля нет
        /// ни строки попытки, ни показа с этой записью; предложение за запуск окна для записи
        /// показывают один раз (уход с экрана или «Сразу танцевать» его больше не открывают).
        /// Вдвоём — у обоих игроков.</summary>
        private bool PreviewOfferWanted()
        {
            if (previewOfferShownSeq == opts.Seq)
            {
                return false;
            }

            if (DuoAttemptOn())
            {
                foreach (var run in duoPlayers)
                {
                    var profileId = run.ProfileId;
                    if (string.IsNullOrEmpty(profileId)
                        || TrialHistory.HasRowWithSeq(TrialHistory.Load(HistoryPath(profileId!)), opts.Seq))
                    {
                        return false; // пусто или строка с этим seq есть: предложение не нужно
                    }
                }

                return true;
            }

            return !TrialHistory.HasRowWithSeq(history, opts.Seq);
        }

        /// <summary>Общий помощник регрессий (S106, T109o2, T109lk): у профиля запуска истории записи
        /// нет — первый «Старт» карточки открывает предложение показа вместо попытки. Помощник
        /// закрывает его кнопкой «Сразу танцевать»: попытка идёт тем же путём, что «Старт».
        /// true — экран предложения был открыт и закрыт.</summary>
        private bool DismissPreviewOffer()
        {
            shell.UpdateLayout();
            if (preGame.CurrentScreen != PreGameScreen.PreviewOffer)
            {
                return false;
            }

            var danceNow = FindButtonByText(preGame.GestureRoot!, "Сразу танцевать");
            if (danceNow == null)
            {
                return false;
            }

            danceNow.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            return true;
        }

        /// <summary>«К трекам» (S66, S140): носитель на паузу и назад в главное меню (T109lb);
        /// сенсор не трогается. Уход прерывает попытку: неоконченная пишется в историю, если
        /// протанцована треть танца (trial-history, раздел 2).</summary>
        private void BackToLibrary()
        {
            AppendAttemptsForAll(done: false, sec: ClockSeconds()); // вдвоём — по записи игроку каждому (trial-duel, T107d)
            startGate = false; // «К трекам» — выход из ожидания начальной позы (S104)
            ResetStartGateHold();
            previewMode = false; // «К трекам» закрывает и режим показа (S106, T109o2)
            game.SetPreview(false);
            SetPauseMenu(false); // уход в библиотеку закрывает меню паузы (S103)
            ClosePauseCameraScreens(); // и экраны ракурсов паузы (T109le)
            stopPoseRollback = false;
            resumeCountdown = false;
            countdownTimer.Stop(); // уход во время отсчёта «Приготовиться»: его конец не должен пустить трек в библиотеке (S102)
            if (mediaOk && !paused) { media.Pause(); paused = true; }
            if (viewCount == 2 && media2Ok) { media2.Pause(); } // уход во время игры: оба вида стоят (S131)
            if (speedSoundFile != null) { speedMedia.Pause(); } // носитель стоит — и второй стоит (T106b)
            // сторож музыки останавливается, музыка не должна заиграть после ухода с карточки записи
            mediaGeneration++;
            game.HideAllOverlays();
            UpdatePlayButton();
            preGame.Show(PreGameScreen.Menu); // «К трекам» открывает главное меню (S140, T109lb)
            ShowPreGame(true);
        }

        /// <summary>Профили открываются с того экрана, где их позвали (S67); история читается
        /// при первом показе экрана профиля (trial-history, раздел 6, T103d2a); открыт экран
        /// «Кто играет» (S147, T109ld).</summary>
        private void OpenProfiles()
        {
            preGame.SetProfiles(profiles);
            EnsureHistory();
            preGame.Show(PreGameScreen.Profiles);
        }

        /// <summary>Новый профиль становится текущим, калибровка прежнего человека сбрасывается (S67);
        /// после ритуала на входе профиль получает мерки входа первой версией (S61). Если профиль
        /// создаётся для места входа вдвоём (T107c2): профиль попадает в список хранилища и
        /// закрепляется за местом, окно возвращается на вход вдвоём (туда же ведёт «Отмена»
        /// карточки, T107c3); для правого места текущим не становится, мерки правого в
        /// хранилище не пишутся.</summary>
        private void CreateProfile(string name, string colorHex)
        {
            if (duoSlotCreating is int slot)
            {
                duoSlotCreating = null;
                preGame.SetLoginDuoCreateMode(false);
                var duoProfile = UserProfile.Create(name, colorHex, DateTime.UtcNow);
                var duoList = new List<UserProfile>(profiles.Profiles) { duoProfile };
                profiles = new ProfileStoreState(duoList, slot == 1 ? profiles.CurrentId : duoProfile.Id);
                SaveProfiles();
                preGame.SetProfiles(profiles);
                duoSlotProfiles[slot] = duoProfile;
                UpdateDuoLoginPanel();
                preGame.Show(PreGameScreen.Login);
                return;
            }

            var profile = UserProfile.Create(name, colorHex, DateTime.UtcNow);
            if (LoginMeasures() is { } login)
            {
                profile = profile.WithVersion(login);
            }

            var list = new List<UserProfile>(profiles.Profiles) { profile };
            profiles = new ProfileStoreState(list, profile.Id);
            ApplyProfiles(openLibrary: true);
        }

        private void EditProfile(string id, string name, string colorHex)
        {
            var list = profiles.Profiles.Select(p => p.Id == id ? p.WithName(name).WithColor(colorHex) : p).ToList();
            profiles = new ProfileStoreState(list, profiles.CurrentId);
            ApplyProfiles(openLibrary: false);
        }

        /// <summary>«Выбрать»: профиль становится текущим, библиотека открывается заново (S67);
        /// после ритуала на входе мерки входа дописываются версией (S61). Если профиль выбирается
        /// для места входа вдвоём (T107c2): профиль закрепляется за этим местом вместе с мерками
        /// места, окно возвращается на вход вдвоём, хранилище и другой профиль не меняются.</summary>
        private void SelectProfile(string id)
        {
            if (duoSlotChoosing is int slot)
            {
                duoSlotChoosing = null;
                var profile = profiles.Profiles.FirstOrDefault(p => p.Id == id);
                if (profile != null)
                {
                    duoSlotProfiles[slot] = profile;
                    UpdateDuoLoginPanel();
                }

                preGame.Show(PreGameScreen.Login);
                return;
            }

            var login = LoginMeasures();
            var list = new List<UserProfile>(profiles.Profiles.Count);
            foreach (var p in profiles.Profiles)
            {
                if (p.Id != id)
                {
                    list.Add(p);
                    continue;
                }

                var selected = p.WithLastUsed(DateTime.UtcNow);
                if (login is { } measures)
                {
                    selected = selected.WithVersion(measures);
                }

                list.Add(selected);
            }

            profiles = new ProfileStoreState(list, id);
            ApplyProfiles(openLibrary: true);
        }

        private void DeleteProfile(string id)
        {
            DeleteHistoryFile(id); // история принадлежит профилю и удаляется вместе с ним (trial-history, S4)
            var list = profiles.Profiles.Where(p => p.Id != id).ToList();
            profiles = new ProfileStoreState(list, profiles.CurrentId);
            ApplyProfiles(openLibrary: false);
        }

        /// <summary>Хранилище пишется, шапка и экран профиля обновляются; смена текущего профиля сбрасывает калибровку тела и открывает библиотеку (S67).</summary>
        private void ApplyProfiles(bool openLibrary)
        {
            SaveProfiles();
            preGame.SetProfiles(profiles);
            var currentChanged = profiles.CurrentId != appliedProfileId;
            appliedProfileId = profiles.CurrentId;
            if (currentChanged)
            {
                ResetBodyCalibration();
            }

            if (openLibrary)
            {
                // после входа под профилем без пройденного обучения открывается обучение, если сенсор запущен (S80)
                if (TutorialDue())
                {
                    OpenTutorial();
                }
                else
                {
                    preGame.Show(PreGameScreen.Menu); // после входа открывается главное меню (S140)
                }
            }
        }

        private void SaveProfiles()
        {
            try
            {
                ProfileStore.Save(profilesPath, profiles);
            }
            catch (Exception ex)
            {
                SetStatus("Профили не сохранены (" + profilesPath + "): " + ex.Message);
            }
        }

        /// <summary>Отладочная печать окна: в статусную строку (образец — «Профили не сохранены»)
        /// и в журнал регрессии (образец — «сходство N» через saySink).</summary>
        private void SayDebug(string line)
        {
            saySink?.Invoke(line);
            SetStatus(line);
        }

        /// <summary>Файл истории профиля (specs/player/trial-history.md, раздел 1, T103c):
        /// history/&lt;id профиля&gt;.jsonl в каталоге файла профилей.</summary>
        private string HistoryPath(string profileId) =>
            Path.Combine(Path.GetDirectoryName(profilesPath) ?? string.Empty, "history", profileId + ".jsonl");

        /// <summary>История для показа (trial-history, раздел 6, T103d2a): читается при первом
        /// показе экрана профиля или карточки записи (не при старте окна), из файла текущего
        /// профиля; в состояниях снимков с демонстрационной историей — DemoHistory.Build(),
        /// файл не читается. Смена профиля сбрасывает список: у нового владельца он читается
        /// заново. Повторный вызов с тем же владельцем список не перечитывает.</summary>
        private void EnsureHistory()
        {
            var profileId = profiles.CurrentId ?? string.Empty;
            var owner = (demoHistory ? "demo|" : string.Empty) + profileId;
            if (historyOwner == owner)
            {
                return;
            }

            historyOwner = owner;
            history = demoHistory
                ? DemoHistory.Build()
                : profileId.Length == 0 ? Array.Empty<TrialAttempt>() : TrialHistory.Load(HistoryPath(profileId));
            preGame.SetHistory(history);
            RefreshRecommendations(); // варианты «Что потренировать дальше» по новой истории (T103d2b)
        }

        /// <summary>Модель советов запускается сама только в обычной игре: в состояниях снимков
        /// (--game-state) и в регрессиях раздел показывает шаблонную фразу без запуска модели
        /// (trial-history, S12, T103d2b); в регрессии pregame модель включает явный шаг
        /// --live-advisor (AdvisorOpenAndAsk напрямую).</summary>
        private bool AdvisorAutoEnabled => opts.GameState == null && opts.Regress == null;

        /// <summary>Пересчёт вариантов «Что потренировать дальше» (trial-history, разделы 4-5,
        /// T103d2b): правила ядра по истории окна и сегодняшней местной дате; раздел получает
        /// варианты и пояснение сразу — шаблонную фразу, строку про модель под ней; текст модели
        /// придёт позже и заменит шаблонную фразу (S9).</summary>
        private void RefreshRecommendations()
        {
            EnsureDanceRefs();
            recommendations = Recommendations.Build(history, danceRefs!, DateTime.Now);
            recommendGen++;
            advisorFallback = recommendations.Count > 0
                ? AdvisorPrompts.FallbackText(recommendations, danceRefs!)
                : string.Empty;
            string? note = null;
            if (recommendations.Count > 0 && AdvisorAutoEnabled)
            {
                note = advisor == null || !advisor.Installed
                    ? "Модель не установлена: совет составлен по правилам."
                    : "Модель загружается…";
            }

            preGame.SetRecommendations(recommendations, danceRefs!);
            preGame.SetAdvice(advisorFallback, note);
        }

        /// <summary>Список танцев каталога для правил рекомендаций (trial-history, раздел 4, T103d2b):
        /// строится по записям каталога игры, порядок списка — порядок каталога, по нему правила
        /// перебирают танцы. Длительность — какая известна окну (показатели записи), название —
        /// какое показывает карточка записи.</summary>
        private void EnsureDanceRefs()
        {
            if (danceRefs != null && ReferenceEquals(danceRefsSource, catalog))
            {
                return;
            }

            var refs = new List<DanceRef>();
            foreach (var entry in catalog)
            {
                refs.Add(new DanceRef(
                    entry.Seq,
                    entry.GenreCode,
                    entry.GenreName,
                    entry.Advanced,
                    entry.Full,
                    entry.TypeNo,
                    entry.Stats?.DurationSec ?? 0.0,
                    DanceRefCardTitle(entry)));
            }

            danceRefs = refs;
            danceRefsSource = catalog;
        }

        /// <summary>Название танца, каким его показывает карточка записи (trial-history, раздел 4):
        /// у связки — название стиля, у полного танца — песня или «Танец N».</summary>
        private static string DanceRefCardTitle(RecordEntry entry)
        {
            return entry.Full
                ? (entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo)
                : entry.GenreName;
        }

        /// <summary>Танец каталога рекомендаций с заданным seq; нет — null.</summary>
        private DanceRef? FindDanceRef(string seq)
        {
            if (danceRefs == null)
            {
                return null;
            }

            foreach (var dance in danceRefs)
            {
                if (dance.Seq == seq)
                {
                    return dance;
                }
            }

            return null;
        }

        /// <summary>Отладка клиента модели (trial-history, раздел 5, T103d2b): AdvisorClient зовёт
        /// её и из фоновых потоков (запуск, ожидание готовности), поэтому в поток интерфейса.</summary>
        private void AdvisorDebug(string line)
        {
            if (Dispatcher.CheckAccess())
            {
                SayDebug(line);
            }
            else
            {
                Dispatcher.InvokeAsync(() => SayDebug(line));
            }
        }

        /// <summary>Переход между экранами до трека (trial-history, раздел 5, T103d2b): при показе
        /// экрана «Что потренировать» модель запускается, при уходе с него — отложенная выгрузка
        /// через пять минут.</summary>
        private void OnPreGameScreenShown(PreGameScreen screen)
        {
            if (sceneSetupActive && screen != PreGameScreen.SceneSetup)
            {
                AbandonSceneSetup(); // «‹ Назад» с полной настройки — выход без сохранения (S112, T109t3); шапка ведёт сама
            }

            if (sceneCheckActive && screen != PreGameScreen.SceneCheck)
            {
                sceneCheckActive = false; // уход с проверки шапкой («‹ Главное») — как «Позже», без записи (T109t4)
                preGame.SetSceneCheckOverTolerance(false); // состояние ошибки сбрасывается (T110s3)
            }

            if (screen == PreGameScreen.NextUp)
            {
                AdvisorOnSectionShown();
                return;
            }

            advisor?.Close();
        }

        /// <summary>Раздел «Что потренировать дальше» показан с вариантами (trial-history, раздел 5,
        /// T103d2b): модель запускается и спрашивается — но только в обычной игре, не в снимках
        /// и не по демонстрационной истории.</summary>
        private void AdvisorOnSectionShown()
        {
            if (!AdvisorAutoEnabled || !preGame.RecommendVisible)
            {
                return;
            }

            AdvisorOpenAndAsk();
        }

        /// <summary>Запуск модели и один запрос на текущие варианты (trial-history, раздел 5,
        /// T103d2b): повторные показы раздела не дублируют запрос — пояснение одной генерации
        /// вариантов уже посчитано или ждётся; в состояниях снимков и по демонстрационной истории
        /// модель не спрашивают (S12).</summary>
        private void AdvisorOpenAndAsk()
        {
            if (advisor == null || demoHistory || recommendations.Count == 0)
            {
                return;
            }

            advisorEverOpened = true;
            advisor.Open(); // повторный вызов безвреден: процесс не дублируется
            if (!advisor.Installed)
            {
                // запрос не посылается (T103d2c): строка «Модель не установлена: совет составлен
                // по правилам.» от RefreshRecommendations остаётся и не снимается ответом
                return;
            }

            if (advisorAskGen == recommendGen)
            {
                return;
            }

            advisorAskGen = recommendGen;
            var gen = recommendGen;
            var userPrompt = AdvisorPrompts.BuildUserPrompt(TrialHistory.Summary(history), history, recommendations, danceRefs!);
            var names = new List<string>();
            foreach (var pick in recommendations)
            {
                var dance = FindDanceRef(pick.Seq);
                names.Add(dance != null ? AdvisorPrompts.RecommendationName(dance) : pick.Seq);
            }

            var sw = System.Diagnostics.Stopwatch.StartNew();
            _ = AdvisorAskAsync(gen, userPrompt, names, sw);
        }

        /// <summary>Применение ответа модели (trial-history, разделы 5-6, T103d2b): годный ответ
        /// заменяет шаблонную фразу; неуспех — шаблонная фраза остаётся без дополнительной строки,
        /// причина отладочной печатью (S9). Результат применяется в потоке интерфейса (await
        /// захватывает контекст окна) и только если раздел ещё показан и варианты не сменились.</summary>
        private async Task AdvisorAskAsync(int gen, string userPrompt, List<string> names, System.Diagnostics.Stopwatch sw)
        {
            var answer = await advisor!.AskAsync(AdvisorPrompts.SystemPrompt, userPrompt);
            sw.Stop();
            if (gen != recommendGen || !preGame.RecommendVisible)
            {
                // варианты те же, но раздел скрыт: переспросить при следующем показе
                if (gen == recommendGen)
                {
                    advisorAskGen = -1;
                }

                advisorLast = new AdvisorAskOutcome
                {
                    Answered = false,
                    Seconds = sw.Elapsed.TotalSeconds,
                    Text = "раздел скрыт или варианты сменились",
                };
                return;
            }

            if (answer.Ok)
            {
                var check = AdvisorPrompts.ValidateAnswer(answer.Text, userPrompt, names);
                if (check.Ok)
                {
                    preGame.SetAdvice(answer.Text, null);
                    advisorLast = new AdvisorAskOutcome
                    {
                        Answered = true,
                        Seconds = sw.Elapsed.TotalSeconds,
                        Text = answer.Text,
                        CheckOk = true,
                    };
                    return;
                }

                SayDebug("Совет модели не прошёл проверку: " + check.Reason);
                preGame.SetAdvice(advisorFallback, null);
                advisorLast = new AdvisorAskOutcome
                {
                    Answered = true,
                    Seconds = sw.Elapsed.TotalSeconds,
                    Text = answer.Text,
                    CheckOk = false,
                    CheckReason = check.Reason,
                };
                return;
            }

            SayDebug("Модель не ответила: " + answer.Reason);
            preGame.SetAdvice(advisorFallback, AdvisorFailNote(answer.Reason));
            advisorLast = new AdvisorAskOutcome
            {
                Answered = false,
                Seconds = sw.Elapsed.TotalSeconds,
                Text = answer.Reason,
            };
        }

        /// <summary>Примечание под шаблонной фразой при отказе модели (T103d2c): причина «Модель
        /// не установлена.» — строка «Модель не установлена: совет составлен по правилам.»,
        /// любая другая причина — пустая строка (примечание снимается, причина в отладке).</summary>
        private static string AdvisorFailNote(string reason)
        {
            return reason == "Модель не установлена."
                ? "Модель не установлена: совет составлен по правилам."
                : string.Empty;
        }

        /// <summary>Длительность танца по тому, что окно знает о записи: время последнего кадра
        /// эталона (как на тике при конце записи); эталона нет — 0.</summary>
        private double TrackDurationSec() =>
            track != null && track.Frames.Count > 0 ? track.Frames[track.Frames.Count - 1].TSec : 0.0;

        /// <summary>Удаление профиля удаляет его историю (S4); файла нет — делать нечего. Ошибка
        /// удаление профиля не ломает — отладочная печать.</summary>
        private void DeleteHistoryFile(string profileId)
        {
            try
            {
                var path = HistoryPath(profileId);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception ex)
            {
                // служебный текст исключения — только в отладке (trial-labels, раздел 5, T103d2a)
                SayDebug(uiMode == UiMode.Game
                    ? "История профиля не удалена."
                    : "История профиля не удалена. " + ex.Message);
            }
        }

        /// <summary>Запись попытки одиночной игры (specs/player/trial-history.md, раздел 2, T103c):
        /// те же поля окна, что были — оценка, профиль и накопители soloBody (T107d).</summary>
        private void AppendAttempt(bool done, double sec)
        {
            var open = attemptOpen;
            attemptOpen = false; // вызов означает конец попытки (итог, уход, рестарт, закрытие)
            AppendAttemptCore(done, sec, profiles.CurrentId, lastScore, coverageSum, coverageCount, open);
        }

        /// <summary>Запись попытки игрока пары (trial-duel, раздел 4 «История», T107d): его профиль,
        /// его оценка (Total01, Errors) и среднее покрытие по его накопителям, его признак
        /// «попытка в ходу» и то же правило трети танца; игрок без оценки не пишется. Файл —
        /// тот же HistoryPath по идентификатору профиля игрока, названия и стиль записи те же.</summary>
        private void AppendAttempt(bool done, double sec, PlayerRun run)
        {
            var open = run.AttemptOpen;
            run.AttemptOpen = false; // вызов означает конец попытки (итог, уход, рестарт, закрытие)
            AppendAttemptCore(done, sec, run.ProfileId, run.LastScore, run.CoverageSum, run.CoverageCount, open);
        }

        /// <summary>Запись попыток в историю при конце попытки (trial-duel, T107d): вдвоём — по
        /// записи на каждого игрока, одиночная игра — одна запись, как раньше.</summary>
        private void AppendAttemptsForAll(bool done, double sec)
        {
            if (DuoAttemptOn())
            {
                AppendAttempt(done, sec, duoPlayers[0]);
                AppendAttempt(done, sec, duoPlayers[1]);
                return;
            }

            AppendAttempt(done, sec);
        }

        /// <summary>Стиль, класс, номер и название записи для строки истории (trial-history,
        /// раздел 2, T103c): из каталога, название — как показывает карточка записи; записи нет
        /// ни в одном каталоге — разбор имени seq, как в GameTrackTitle. Общий путь попыток
        /// (AppendAttemptCore) и показов (WritePreviewRow, S106, T109o2).</summary>
        private void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title)
        {
            var entry = TitleEntry(opts.Seq);
            if (entry != null)
            {
                style = entry.GenreCode;
                level = entry.Full ? "full" : entry.Advanced ? "advanced" : "basic";
                typeNo = entry.Full ? string.Empty : entry.TypeNo;
                // название — вторая строка правой колонки карточки записи, без заголовка уровня
                title = entry.Full
                    ? (entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo)
                    : entry.GenreName;
            }
            else
            {
                // записи нет ни в одном каталоге: стиль, класс и номер из имени, как в GameTrackTitle
                var parts = opts.Seq.Split('_');
                style = parts.Length > 0 ? parts[0].TrimStart('g') : string.Empty;
                level = parts.Length > 1 && parts[1] == "sFM" ? "advanced" : "basic";
                typeNo = string.Empty;
                title = string.Empty;
                if (parts.Length > 4)
                {
                    var number = Regex.Match(parts[4], @"\d+");
                    if (number.Success)
                    {
                        typeNo = number.Value;
                    }
                }
            }
        }

        /// <summary>
        /// Ядро записи попытки в историю профиля (specs/player/trial-history.md, раздел 2, T103c).
        /// Оконченная — из FinishPlayback (sec — длительность на конец), прерванная — из
        /// BackToLibrary, RestartFromZero (до сброса оценки) и StopNow (до остановки сенсора)
        /// с часами трека в момент ухода. Пишется только попытка в ходу с оценкой при выбранном
        /// профиле; прерванная — только если протанцована треть танца и больше, более ранняя
        /// остановка не пишется. Попытка без сенсора не пишется сама: без сенсора нет оценки и
        /// признак «попытка в ходу» не поднимается (отдельной проверки флага нет, чтобы шаги
        /// регрессии могли задать оценку руками). Ошибка записи (диск, права) игру не прерывает —
        /// отладочная печать. Вдвоём (T107d) вызывается по разу на каждого игрока с его данными.
        /// </summary>
        private void AppendAttemptCore(bool done, double sec, string? profileId, TrialScore? score,
            double covSum, int covCount, bool open)
        {
            if (!open)
            {
                return; // попытки в ходу нет — писать нечего
            }

            if (demoHistory)
            {
                return; // состояния снимков: демо-история в памяти, файл не читается и не меняется (S12)
            }

            if (!done && sec < TrackDurationSec() / 3.0)
            {
                return; // прервана раньше трети танца — в историю не попадает (раздел 2, S2)
            }

            if (score == null || string.IsNullOrEmpty(profileId))
            {
                return;
            }

            var historyFile = HistoryPath(profileId!); // не пусто: проверено выше
            try
            {
                CatalogHistoryFields(out var style, out var level, out var typeNo, out var title);
                var coverage = covCount > 0 ? covSum / covCount : 0.0;
                var attempt = new TrialAttempt(
                    DateTime.UtcNow, opts.Seq, style, level, typeNo, title,
                    score.Total01, score.Errors, coverage, sec, speedFactor, done);
                TrialHistory.Append(historyFile, attempt);
                // попытка дописывается и в список в памяти окна (trial-history, раздел 6):
                // карточка записи и раздел «История» видят её без перечитывания файла; список
                // чужого профиля не трогается — он будет перечитан при следующем показе
                if (historyOwner == profileId)
                {
                    var updated = new List<TrialAttempt>(history) { attempt };
                    history = updated;
                    preGame.SetHistory(history);
                    RefreshRecommendations(); // новая попытка меняет варианты (T103d2b)
                }
            }
            catch (Exception ex)
            {
                // служебный текст исключения — только в отладке (trial-labels, раздел 5, T103d2a)
                SayDebug(uiMode == UiMode.Game
                    ? "История попытки не сохранилась."
                    : "История попытки не сохранилась. " + ex.Message);
            }
        }

        /// <summary>Загрузка записи: эталон, камеры, видео (specs/player/trial-pre-game.md, S66, T70).
        /// Общий путь старта отладки и «Старта» из карточки; смена записи перезагружает эталон, видео,
        /// камеры и оценку, сенсор не трогается (S66).</summary>
        private void LoadRecord(string seq)
        {
            // сброс состояния прежней записи (S66): часы, оценка, следящий кадр и оверлеи — с чистого листа
            media.Close();
            RemoveSpeedSound(); // запись сменилась: второй элемент останавливается и закрывается (T106b)
            media2Ok = false; // носитель второго вида: источник выбирает ApplySecondViewSource ниже (T109zb)
            currentVideoFile2 = null;
            secondViewCorrections = 0;
            media2.Stop();
            media2.Close();
            media2.Source = null;
            mediaOk = false;
            videoOk = false;
            musicEnded = false; // новая запись: часы трека от носителя, а не от конца прежней музыки (S4, T98c)
            currentMusicFile = null;
            mediaGeneration++;
            track = null;
            scorer = null;
            camTracks = new Dictionary<string, CamTrack>();
            follower = new FrameFollower(camTracks);
            lastScore = null;
            lastScoredT = double.NaN;
            attemptOpen = false; // новая запись — прежняя попытка не в ходу (trial-history, раздел 2)
            coverageSum = 0;
            coverageCount = 0;
            fallbackClock.Restart();
            lastVideoSeconds = 0;
            paused = false;
            SetPauseMenu(false); // новая запись: меню паузы закрыто, отметка отката и отсчёт сброшены (S103)
            stopPoseRollback = false;
            resumeCountdown = false;
            countdownTimer.Stop(); // загрузка во время отсчёта «Приготовиться»: его конец не должен запустить трек (S102)
            ResetStopPoseTrackers();
            ghost.SetUser(null, null);
            ghost.ResetFrame();
            HideFinalOverlay();
            game.HideAllOverlays(); // меню паузы и экраны ракурсов закрыты (S103, S148, T109le)

            game.SetTrack(GameTrackTitle(seq, uiMode == UiMode.Game, TitleEntry(seq))); // форма текущего оформления (specs/player/trial-labels.md, раздел 3)
            var canonicalPath = Path.Combine(RepoRoot(), "data", "derived", "trial", seq + ".canonical.json");
            try
            {
                track = CanonicalTrack.Load(canonicalPath);
                scorer = new TrialScorer(track, trialParams);
                ghostLen = GhostLengths.FromLeg(track.LegLengthM);
                ghost.SetLengths(ghostLen);
                secondGhost.SetLengths(ghostLen); // призрак второго вида тех же пропорций (T109zb)
                // поправка высоты корня эталона (S32): в долях длины ноги — остаётся верной при калибровке костей;
                // та же поправка зонам, чтобы бледный эталон стоял на той же высоте ног, что в центре (T107e)
                var groundShift = GhostCanvas.ComputeGroundShift(track);
                referenceGroundShift = groundShift; // демонстрационным кадрам игроков (DemoFrameOnFloor, T107f2)
                ghost.SetGroundShift(groundShift);
                secondGhost.SetGroundShift(groundShift);
                zoneGhostLeft.SetGroundShift(groundShift);
                zoneGhostRight.SetGroundShift(groundShift);
            }
            catch (Exception ex)
            {
                SetStatus("Эталон не загрузился (" + canonicalPath + "): " + ex.Message);
            }

            // следящий кадр (S21, T12): пиксели корня танцора по камерам, рядом с canonical.json;
            // словарь хранится отдельно — тур (S34) берёт из него рамки cur* и длительность
            camTracks = LoadCamRoot(Path.Combine(Path.GetDirectoryName(canonicalPath)!, seq + ".cams.json"));
            follower = new FrameFollower(camTracks);

            // Интервалы эталона, где позу остановки держит сам танцор записи (контракт «Замер
            // по каталогу», trial-dance-flow.md): на них распознавание у игрока не работает
            RecomputeStopPoseIntervals();

            var videoPath = FindVideo(track?.Video);
            var wanted = viewCamera ?? opts.Camera; // выбор игрока сильнее --camera (раздел 13, T108b)
            if (videoPath != null && wanted != null)
            {
                // стартовый ракурс (--camera cXX, S13; выбор игрока, раздел 13): сразу нужный файл,
                // кольцо и сцена стартуют согласованно
                var name = Path.GetFileName(videoPath);
                var m = Regex.Match(name, "c\\d\\d");
                if (m.Success && m.Value != wanted)
                {
                    var candidate = Path.Combine(Path.GetDirectoryName(videoPath)!, name.Remove(m.Index, m.Length).Insert(m.Index, wanted));
                    if (File.Exists(candidate))
                    {
                        videoPath = candidate;
                    }
                }
            }

            string? musicPath = null;
            if (videoPath != null)
            {
                videoOk = true;
                currentVideoFile = videoPath;
                PopulateAngles(videoPath);
                media.Source = new Uri(videoPath);
                media.Play();
            }
            else
            {
                videoOk = false;
                currentCamera = wanted ?? "c01"; // ракурс записи без видео: выбор игрока, --camera или умолчание «актёр лицом в камеру» c01 (раздел 13, T108b, T109b)
                PopulateAngles(null);
                fallbackClock.Restart();
                // музыка записи без видео (specs/player/trial-sound.md, раздел 1, T91): часть имени
                // вида mXXN даёт data/aist/audio/wav/mXXN.wav от корня репозитория; файла нет —
                // музыка из строки каталога игры (specs/player/trial-catalog.md, раздел 1, токен music=);
                // и там нет — резервные часы, как раньше
                musicPath = FindMusic(seq) ?? MusicFromCatalog(seq);
                if (musicPath != null)
                {
                    media.Source = new Uri(musicPath);
                    media.Play();
                    // в игре путь не служебный (specs/player/trial-labels.md, раздел 5), в отладке с путём к музыке
                    SetStatus(uiMode == UiMode.Game
                        ? "Видео танцора недоступно: показан только призрак, музыка идёт файлом."
                        : "Видео танцора недоступно: показан только призрак, музыка идёт файлом. " + musicPath);
                }
                else
                {
                    // в игре путь и причина не служебные (specs/player/trial-labels.md, раздел 5), в отладке с путём
                    SetStatus(uiMode == UiMode.Game
                        ? "Видео танцора недоступно: показан только призрак, без музыки."
                        : "Видео " + (track?.Video ?? "?") + " не найдено в data/aist/video: призраки идут по реальным часам, без звука.");
                }
            }

            // RestartFromZero подходит для свежей записи: носитель не ставит на паузу (mediaOk ещё false,
            // ветка fallback-часов), сенсор не трогает, скорер пересоздаёт заново
            ApplySecondViewSource(); // источник второго вида новой записи: файл камеры или призрак (S132, S133)
            ApplyVideoLayout();
            RestartFromZero();
            // путь музыки и сторож — после RestartFromZero (T91b): при загрузке currentMusicFile ещё
            // null, ветка else рестарта не считает свежую запись «музыка так и не открылась»
            currentMusicFile = musicPath;
            if (musicPath != null)
            {
                _ = EnsureMusicOpenedAsync(mediaGeneration, musicPath);
            }

            ApplySpeedSound(); // подготовленный звук новой записи: имя считает уже по её музыке (T106b)
            UpdatePlayButton();
        }

        /// <summary>
        /// Раскладка игровой сцены по наличию видео (T96, specs/player/trial-catalog.md, раздел 8):
        /// есть видео — видео в колонке 0, призрак в колонке 1, обе панели видимы; нет видео — призрак
        /// занимает обе колонки views (колонка 0, протяжение 2), панель видео скрыта. Кнопка ракурса
        /// и подпись «Ракурс» видны у любой записи (T108b, раздел 13).
        /// </summary>
        private void ApplyVideoLayout()
        {
            if (videoOk)
            {
                Grid.SetColumn(videoPanel, 0);
                Grid.SetColumnSpan(videoPanel, 1);
                Grid.SetColumn(ghostPanel, 1);
                Grid.SetColumnSpan(ghostPanel, 1);
                videoPanel.Visibility = Visibility.Visible;
                ghostPanel.Visibility = Visibility.Visible;
            }
            else
            {
                Grid.SetColumn(videoPanel, 0);
                Grid.SetColumnSpan(videoPanel, 1);
                Grid.SetColumn(ghostPanel, 0);
                Grid.SetColumnSpan(ghostPanel, 2);
                videoPanel.Visibility = Visibility.Collapsed;
                ghostPanel.Visibility = Visibility.Visible;
            }

            // панель второго вида (S136): видна только при двух ракурсах, у любой записи —
            // с видео (окно носителя) и без (второй призрак); в парной игре лежит в средней
            // колонке вместе с перенесённым ghostPanel (UpdateDuoLayout)
            secondViewPanel.Visibility = viewCount == 2 ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Ведение второго вида (specs/player/trial-reference-views.md, контракт «Проба: второй вид»,
        /// S131, T109zb): на каждом тике, когда панель видна. Размер окна — 45 процентов ширины
        /// ghostPanel, высота по 16:9 (пересчитывается на каждом тике: в парной игре панель сцены
        /// переезжает в среднюю колонку). Носитель второго вида следует за основным: Play, Pause
        /// и SpeedRatio ставятся вместе с media (TogglePlay, FinishPlayback, StartAttempt, смена
        /// скорости), позиция — здесь: расхождение больше 0,1 секунды ставит media2 на позицию
        /// media и растит счётчик secondViewCorrections. Часы трека остаются media.Position —
        /// второй вид никогда не источник времени (S131). При смене главного ракурса
        /// (switchingCamera) часы держатся на месте — media2 стоит, восстановление доводит
        /// MediaOpened главного носителя.
        /// </summary>
        private void UpdateSecondView()
        {
            if (viewCount != 2 || secondViewPanel.Visibility != Visibility.Visible
                || (views.Visibility != Visibility.Visible && duoViews.Visibility != Visibility.Visible))
            {
                return; // один ракурс: панель скрыта, носитель не ведётся (S136); режим сцены: панели сцены скрыты
            }

            var w = ghostPanel.ActualWidth * 0.45;
            if (secondViewPanel.Parent == duoCenter && duoCenter.ActualHeight > 0)
            {
                // в парной игре окно второго вида не выше трети высоты средней колонки (S131, T109zg)
                w = Math.Min(w, duoCenter.ActualHeight / 3.0 * 16.0 / 9.0);
            }

            if (!double.IsNaN(w) && !double.IsInfinity(w) && w > 0)
            {
                secondViewPanel.Width = w;
                secondViewPanel.Height = w * 9.0 / 16.0; // видео 16:9 (на глаз, вариант A3 спеки)
            }

            UpdateSecondViewLabel();
            if (!videoOk || currentVideoFile2 == null || !media2Ok)
            {
                return; // режим призрака (S133) или файл ещё открывается: вести нечего
            }

            if (!mediaOk || switchingCamera)
            {
                // главный носитель переоткрывается (смена ракурса, S19): его позиция держится
                // на месте, значит второй вид стоит — пуск и позицию доводит MediaOpened media
                if (!paused)
                {
                    media2.Pause();
                }

                return;
            }

            var drift = Math.Abs((media2.Position - media.Position).TotalSeconds);
            if (drift > 0.1)
            {
                var wasPos = media2.Position.TotalSeconds;
                media2.Position = media.Position;
                secondViewCorrections++;
                RestartDiag("второй-вид-поправка", "clock=" + media.Position.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture)
                    + " была=" + wasPos.ToString("0.000", CultureInfo.InvariantCulture)
                    + " расхождение=" + drift.ToString("0.000", CultureInfo.InvariantCulture));
            }

            if (paused || musicEnded)
            {
                media2.Pause(); // носитель стоит — второй стоит (та же схема, что у TrackSpeedSound)
                return;
            }

            // носитель играет: второй играет тоже; у конца своего файла стоит (S4)
            if (!MediaQuirks.IsAtEnd(media2.Position, media2.NaturalDuration))
            {
                media2.Play();
            }
        }

        /// <summary>Подпись окна второго вида (словарь trial-labels.md): «Ракурс N» — в игре число
        /// без ведущего нуля, в отладке код камеры; в отладке плюс расхождение видов в секундах.</summary>
        private void UpdateSecondViewLabel()
        {
            var text = "Ракурс " + AngleButtonLabel(secondViewCamera);
            if (uiMode != UiMode.Game && videoOk && currentVideoFile2 != null && media2Ok && mediaOk && !switchingCamera)
            {
                text += " · " + Math.Abs((media2.Position - media.Position).TotalSeconds).ToString("0.00", CultureInfo.InvariantCulture) + " с";
            }

            secondViewLabel.Text = text;
        }

        /// <summary>
        /// Источник второго вида (S132, S133, T109zb): при одном ракурсе ничего не грузит (S136);
        /// при записи с видео ищется файл второй камеры тем же правилом, что основной — замена кода
        /// камеры в имени и поиск FindVideo; файла нет — призрак эталона под углом второй камеры.
        /// При записи без видео — всегда призрак. Вызывается при загрузке записи и при смене числа
        /// ракурсов на 2; смену второго ракурса тем же методом ведёт меню ракурса (T109zc).
        /// </summary>
        private void ApplySecondViewSource()
        {
            if (viewCount != 2)
            {
                // один ракурс (S136): второй вид скрыт, носитель второго вида не загружается
                currentVideoFile2 = null;
                media2Ok = false;
                media2.Visibility = Visibility.Collapsed;
                secondGhost.Visibility = Visibility.Collapsed;
                return;
            }

            secondViewCorrections = 0;
            secondGhost.CameraYawRad = YawRad(secondViewCamera); // угол второй камеры у обеих форм вида
            string? file2 = null;
            if (videoOk && currentVideoFile != null)
            {
                var name = Path.GetFileName(currentVideoFile);
                var m = Regex.Match(name, "c\\d\\d");
                if (m.Success)
                {
                    var name2 = name.Remove(m.Index, m.Length).Insert(m.Index, secondViewCamera);
                    var candidate = Path.Combine(Path.GetDirectoryName(currentVideoFile)!, name2);
                    if (File.Exists(candidate))
                    {
                        file2 = candidate;
                    }
                    else
                    {
                        file2 = FindVideo(name2); // то же правило поиска, что у основного файла
                    }
                }
            }

            if (file2 != null)
            {
                // новый файл второй камеры: пауза перед Close — смена носителя на лету без паузы
                // не открывает файл (квирк MediaElement, находка T106b); MediaOpened ставит
                // позицию на время трека и возвращает пуск/паузу. Пуск обязателен и на паузе
                // трека (T109li): без Play событие открытия не приходит вовсе, носитель не
                // открывается; MediaOpened сам ставит паузу, если трек стоит
                currentVideoFile2 = file2;
                media2Ok = false;
                media2.Pause();
                media2.Stop();
                media2.Close();
                media2.Source = new Uri(file2);
                media2.Play();

                media2.Visibility = Visibility.Visible;
                secondGhost.Visibility = Visibility.Collapsed;
            }
            else
            {
                currentVideoFile2 = null;
                media2Ok = false;
                media2.Stop();
                media2.Close();
                media2.Source = null;
                media2.Visibility = Visibility.Collapsed;
                secondGhost.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Число ракурсов эталона (S130, S136, T109zb): 2 показывает панель и подгружает источник
        /// второго вида, 1 прячет панель, останавливает и закрывает второй носитель. Сохранение
        /// выбора в хранилище делает меню ракурса (T109zc).
        /// </summary>
        private void SetViewCount(int count)
        {
            var next = count == 2 ? 2 : 1;
            if (next == viewCount)
            {
                ApplyVideoLayout(); // видимость панели согласована с числом ракурсов
                return;
            }

            viewCount = next;
            if (next == 1)
            {
                media2Ok = false;
                currentVideoFile2 = null;
                media2.Stop();
                media2.Close();
                media2.Source = null; // второй носитель закрыт: не загружается, пока вид один (S136)
            }
            else
            {
                ApplySecondViewSource(); // файл второй камеры или призрак текущей записи
            }

            ApplyVideoLayout();
        }

        /// <summary>
        /// Сторож открытия музыки (specs/player/trial-sound.md, T91): MediaElement на файлах без видео
        /// изредка зависает на открытии — метаданные читаются (HasAudio, NaturalDuration), события
        /// MediaOpened и MediaFailed не приходят, позиция не идёт (замер минимальным пробником
        /// 2026-12-16: около половины запусков); повторное открытие надёжно исправляет. До 5 попыток
        /// с шагом 3 с; сдаётся, если запись сменилась или носитель открылся. Видео не касается.
        /// </summary>
        private async Task EnsureMusicOpenedAsync(int generation, string musicPath)
        {
            for (var attempt = 2; attempt <= 5 && generation == mediaGeneration; attempt++)
            {
                await Task.Delay(TimeSpan.FromSeconds(3));
                if (mediaOk || generation != mediaGeneration)
                {
                    return;
                }

                media.Close();
                media.Source = new Uri(musicPath);
                media.Play();
                SetStatus(uiMode == UiMode.Game
                    ? "Музыка не открылась, открываю заново."
                    : "Музыка не открылась за 3 с (была попытка " + (attempt - 1) + "), открываю заново: " + musicPath);
            }

            // после пятого повторного открытия даём ещё 3 с; носитель не открылся и запись не сменилась —
            // сообщаем, попытка пойдёт без музыки
            await Task.Delay(TimeSpan.FromSeconds(3));
            if (mediaOk || generation != mediaGeneration)
            {
                return;
            }

            SetStatus(uiMode == UiMode.Game
                ? "Музыка не открылась. Попытка пойдёт без звука."
                : "Музыка не открылась за 15 с, пять попыток: " + musicPath);
        }

        /// <summary>Пуск: эталон, видео, сенсор (--no-sensor пропускает), затем снимок --shot.</summary>
        private async Task ApplyStartup()
        {
            // сцена комнаты (specs/player/trial-scene.md, S110, окно T109u): загружается при старте;
            // в регрессиях и на снимках файл демо-сцены data/preview/scene-demo.json, настоящий
            // data/scene/scene.json не читается; файла нет — пустое состояние (демо-подмена в отладке).
            // Путь запоминается: после ритуала и быстрой проверки сцена пишется в тот же файл (T109s)
            scenePath = opts.Regress != null || opts.GameState != null
                ? Path.Combine(RepoRoot(), "data", "preview", "scene-demo.json")
                : Path.Combine(RepoRoot(), "data", "scene", "scene.json");
            scene = SceneStore.Load(scenePath).Current;
            preGame.SetScene(scene); // таблица «Параметров сцены» строится по сцене запуска (S117, T109t1)

            // экраны до трека (specs/player/trial-pre-game.md, S66, S69, T70, T71, T72a): в игре без аргументов
            // снимков, регрессий (кроме pregame, catalog и duo) и туров окно стартует на ступени PreGame без записи
            var preGameState = opts.GameState == "login" || opts.GameState == "login-count" || opts.GameState == "login-known"
                || opts.GameState == "login-new" || opts.GameState == "login-timeout" || opts.GameState == "login-timeout-new"
                || opts.GameState == "login-suggest"
                || opts.GameState == "ritual-timeout" || opts.GameState == "scene-check" || opts.GameState == "scene-check-empty"
                || opts.GameState == "login-remeasure" || opts.GameState == "library" || opts.GameState == "library-advanced"
                || opts.GameState == "library-full" || opts.GameState == "library-full-last"
                || opts.GameState == "main-menu" || opts.GameState == "styles" || opts.GameState == "records"
                || opts.GameState == "record"
                || opts.GameState == "record-card" || opts.GameState == "camera-view"
                || opts.GameState == "camera-view-second" || opts.GameState == "views"
                || opts.GameState == "login-duo" || opts.GameState == "login-duo-result" || opts.GameState == "record-duo"
                || opts.GameState == "game-duo" || opts.GameState == "game-duo-lost"
                || opts.GameState == "two-views-duo"
                || opts.GameState == "gesture-point"
                || opts.GameState == "styles-page4" // последняя страница «Стиля» (S143, T110y1)
                || opts.GameState == "styles-edge" // первая страница «Стиля» с индикатором (S149, T110y1)
                || opts.GameState == "profile" || opts.GameState == "profiles"
                || opts.GameState == "profile-edit" || opts.GameState == "profile-colours"
                || opts.GameState == "profile-delete" || opts.GameState == "history"
                || opts.GameState == "scene-params" || opts.GameState == "scene-params-empty"
                || opts.GameState == "scene-setup" || opts.GameState == "scene-3d"
                || opts.GameState == "next-up" || opts.GameState == "voice-heard"
                || opts.GameState == "tutorial-point"
                || opts.GameState == "tutorial-nod" || opts.GameState == "tutorial-shake"
                || opts.GameState == "tutorial-stop"
                || opts.GameState == "preview-offer" || opts.GameState == "preview-done"
                ? opts.GameState
                : null;
            var playDirectly = opts.Tour != null
                || (opts.Regress != null && opts.Regress != "pregame" && opts.Regress != "catalog" && opts.Regress != "duo"
                    && opts.Regress != "capture") // регрессия capture (T111c) идёт полным путём игры: ритуал, узнавание, настройка сцены
                || (opts.GameState != null && preGameState == null);
            if ((opts.Ui == "game" || opts.Regress == "capture") && !playDirectly)
            {
                SetUiMode(UiMode.Game);
                ritualDemo = opts.RitualDemo; // демо-ритуал без сенсора (--ritual-demo, S71, T72b)
                if (opts.Regress == "pregame")
                {
                    // регрессия pregame идёт по набору регрессии, как раньше (specs/player/trial-catalog.md, раздел 4)
                    catalog = RecordCatalog.Load(Path.Combine(RepoRoot(), "specs", "player", "trial-set.txt"));
                    RecordCatalog.EnsureStats(catalog);
                }
                else
                {
                    // обычный запуск игры и снимки состояний: каталог для игры, показатели из готовой
                    // таблицы; записи без строки таблицы досчитываются при старте (S1, S6, раздел 4)
                    catalog = RecordCatalog.LoadGame(Path.Combine(RepoRoot(), "specs", "player"));
                    RecordCatalog.EnsureStats(catalog, RepoRoot(),
                        StatsTable.Load(Path.Combine(RepoRoot(), "data", "derived", "trial", "stats.tsv")));
                }
                // состояния снимков и демо берут демо-хранилище в памяти (S68): рабочий файл не читается и не пишется;
                // для login, login-count, login-new и login-timeout-new профиля «Демо» нет, для login-known, login-timeout и login-remeasure есть, но не текущий (S68, T72b);
                // без состояния — рабочий файл, как раньше; --players 2 и регрессия duo — демо-хранилище
                // (trial-duel, S12, T107c): в нём есть «Аня» и «Гость», игроки демонстрации вдвоём
                // демонстрационная история снимков (trial-history, раздел 7, T103d2a): вместо файла
                // истории — DemoHistory.Build(); в снимках модель советов не запускается (T103d2b)
                demoHistory = preGameState == "history" || preGameState == "next-up"
                    || preGameState == "game-duo" || preGameState == "game-duo-lost"
                    || preGameState == "two-views-duo"
                    || preGameState == "preview-offer" || preGameState == "preview-done"; // снимки показа: демо-история, файлы не читаются (T109o2)
                profiles = preGameState == null
                    ? opts.Regress == "duo" || opts.Players == 2
                        ? DemoProfiles.Build(withDemo: false, demoCurrent: false)
                        : ProfileStore.Load(profilesPath)
                    : preGameState == "login" || preGameState == "login-count" || preGameState == "login-new"
                        || preGameState == "login-timeout-new" || preGameState == "login-duo"
                        || preGameState == "login-duo-result" || preGameState == "game-duo"
                        || preGameState == "game-duo-lost" || preGameState == "two-views-duo"
                        ? DemoProfiles.Build(withDemo: false, demoCurrent: false)
                        : preGameState == "login-known" || preGameState == "login-timeout" || preGameState == "ritual-timeout"
                        || preGameState == "login-remeasure" || preGameState == "login-suggest"
                            ? DemoProfiles.Build(withDemo: true, demoCurrent: false)
                            : preGameState == "record-duo"
                                ? DuoDemoProfiles()
                                : DemoProfiles.Build(withDemo: true, demoCurrent: true);
                appliedProfileId = profiles.CurrentId;
                preGame.SetProfiles(profiles);
                var entry = catalog.FirstOrDefault(e => e.Seq == opts.Seq);
                preGame.SetRecords(catalog, entry?.GenreCode ?? "LO"); // открыта вкладка «Базовые» (T95, раздел 6)
                if (opts.Regress == "catalog")
                {
                    // регрессия каталога (T96, specs/player/trial-catalog.md, раздел 11): сразу записи
                    // стиля, вкладка «Базовые», как на входе обычного запуска после выбора стиля
                    preGame.Show(PreGameScreen.Records);
                }
                else if (preGameState == null)
                {
                    if (opts.Regress == "duo")
                    {
                        // регрессия duo (trial-duel, раздел 4, T107c): демо-вход вдвоём, сценарий ведёт шаги сам
                        ritualDemo = true;
                        duoLoginDemo = true;
                        ShowLogin();
                    }
                    else if (opts.Players == 2)
                    {
                        // демо вдвоём без сенсора (--players 2, S12, T107c): duo включён, игроки
                        // «Аня» и «Гость», вход пропускается — сразу библиотека
                        StartDuoDemo();
                    }
                    else
                    {
                        // обычный старт в игре (S58, T72b): вход первым экраном, библиотека после входа
                        ShowLogin();
                    }
                }
                else if (preGameState == "login")
                {
                    // экран входа, ждём человека (S58, S63, T72a): ритуал ведёт UpdateRitual по тикам окна
                    ShowLogin();
                }
                else if (preGameState == "login-count" || preGameState == "login-known" || preGameState == "login-new"
                    || preGameState == "login-timeout" || preGameState == "login-timeout-new"
                    || preGameState == "ritual-timeout" || preGameState == "login-remeasure")
                {
                    // снимки ритуала (S71): демо-человек, прогон шагом 1/30 с без задержек, потом часы стоят;
                    // в состояниях таймаута демо-человек стоит неподвижно (S63); ritual-timeout — тот же
                    // таймаут по новой логике входа (trial-scene S111, T109s): подсказка и без «Повторить»
                    ritualDemo = true; // до ShowLogin: плашки «Сенсор не подключён» нет
                    ritualDemoStand = preGameState == "login-timeout" || preGameState == "login-timeout-new"
                        || preGameState == "ritual-timeout";
                    if (preGameState == "login-remeasure")
                    {
                        // «Перезаписать мерки» на профиле «Демо» (S67): вход в режиме перезаписи
                        remeasureProfileId = profiles.Profiles.First(p => p.Name == "Демо").Id;
                    }

                    ShowLogin();
                    var step = 1.0 / 30.0;
                    // границы от констант ритуала (T110v): таймаут-состояния — до TimeoutSec,
                    // остальные — до конца расписания с задержкой и устаканиванием (приветствие
                    // и авто-вход позже границы); середину счёта ловит прерывание по Progress01,
                    // таймаут — прерывание по фазе
                    var limit = ritualDemoStand
                        ? RitualTimeoutLimitSec
                        : RitualLeader.DurationSec + RitualDemo.LagSec + RitualTracker.SettleSec;
                    for (var spent = 0.0; spent < limit; spent += step)
                    {
                        StepRitual(step);
                        if ((preGameState == "login-count" || preGameState == "login-remeasure")
                            && lastRitualState.Phase == RitualPhase.ArmsOut && lastRitualState.Progress01 >= 0.5)
                        {
                            break; // снимок на середине счёта 1 (S71)
                        }

                        if (ritualDemoStand && lastRitualState.Phase == RitualPhase.TimedOut)
                        {
                            break; // снимок после таймаута (S63)
                        }
                    }

                    ritualFrozen = true;
                }
                else if (preGameState == "scene-check")
                {
                    // снимок быстрой проверки сцены (trial-scene S119, T109s): проверка открыта,
                    // подсвечена первая точка; демо-луч наводится ниже, после ShowPreGame
                    StartSceneCheck();
                }
                else if (preGameState == "scene-check-empty")
                {
                    // снимок предложения без экрана сцены (S114, T110b): «Экран телевизора ещё
                    // не настроен», кнопки «Настроить сцену» и «Позже», ответ головой
                    scene = SceneSettings.Empty;
                    preGame.SetScene(scene);
                    preGame.Show(PreGameScreen.SceneCheck);
                    preGame.SetSceneCheckNoScreen(true);
                }
                else if (preGameState == "login-suggest")
                {
                    // вход после ритуала с вопросом «Это вы, Имя?» (S121, T110b): демо-ритуал до
                    // Done, совпадение уровня предложения — сходство между SuggestAt и KnownAt,
                    // как у демо-входа вдвоём (T107c); заморозка до приветственного входа
                    ritualDemo = true;
                    ShowLogin();
                    for (var spent = 0.0; spent < RitualDemoLimitSec; spent += 1.0 / 30.0)
                    {
                        StepRitual(1.0 / 30.0);
                        if (lastRitualState.Phase == RitualPhase.Done)
                        {
                            break; // вопрос показывается сразу после ритуала, до двух секунд приветствия
                        }
                    }

                    ritualFrozen = true;
                    var suggested = profiles.Profiles.FirstOrDefault(p => p.Name == "Демо");
                    if (suggested != null)
                    {
                        ritualMatch = new ProfileMatch(suggested, (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0);
                        preGame.SetRitual(lastRitualState, ritualMatch, string.Empty);
                    }
                }
                else if (preGameState == "record" && entry != null)
                {
                    OpenRecord(entry.Seq); // карточка записи вместе с рядом исполнений связки (T95, раздел 9)
                }
                else if (preGameState == "record-card" && entry != null)
                {
                    OpenRecord(entry.Seq); // карточка записи двумя рядами целей (S145, T109lc)
                }
                else if (preGameState == "camera-view" && entry != null)
                {
                    OpenRecord(entry.Seq); // экран «Ракурс», основной ряд с «Ракурсы ›» (S146, T109lc)
                    preGame.Show(PreGameScreen.Camera);
                }
                else if (preGameState == "camera-view-second" && entry != null)
                {
                    // экран «Ракурс» в ряду второго ракурса (S146, T109zc2): положения второго
                    // вида и «Основной ›»; число ракурсов и второй ракурс — из хранилища
                    OpenRecord(entry.Seq);
                    preGame.SetViewsState(viewCount, secondViewCamera);
                    preGame.OpenSecondRow();
                    preGame.Show(PreGameScreen.Camera);
                }
                else if (preGameState == "views" && entry != null)
                {
                    OpenRecord(entry.Seq); // экран «Ракурсы эталона» поверх открытой карточки (S146, T109zc2)
                    preGame.Show(PreGameScreen.Views);
                }
                else if (preGameState == "preview-offer" && entry != null)
                {
                    OpenRecord(entry.Seq); // карточка под предложением: «‹ Записи» ведёт на неё (S106, T109o2)
                    preGame.Show(PreGameScreen.PreviewOffer);
                }
                else if (preGameState == "preview-done" && entry != null)
                {
                    OpenRecord(entry.Seq); // карточка под экраном «Показ закончен» (S106, T109o2)
                    preGame.Show(PreGameScreen.PreviewDone);
                }
                else if (preGameState == "record-duo" && entry != null)
                {
                    // снимок карточки записи вдвоём (trial-duel, S12, T107c): duo включён, игроки
                    // «Аня» и «Гость», на карточке виден переключатель игроков
                    StartDuoDemo();
                    OpenRecord(entry.Seq);
                }
                else if ((preGameState == "game-duo" || preGameState == "game-duo-lost" || preGameState == "two-views-duo") && entry != null)
                {
                    // снимок игрового экрана вдвоём (trial-duel, S12, T107e): duo включён, игроки
                    // «Аня» и «Гость»; попытка стартует теми же шагами, что шаг 11 регрессии duo —
                    // карточка записи, LoadRecord, ShowPreGame(false), клавиша R; снимок делает
                    // ShotIfRequested через --shot-after. two-views-duo (S131, T109zb): то же с
                    // панелью второго вида в средней колонке — число ракурсов задаётся до загрузки
                    // записи, чтобы источник второго вида выбрался в LoadRecord
                    if (preGameState == "two-views-duo")
                    {
                        SetViewCount(2);
                    }

                    StartDuoDemo();
                    OpenRecord(entry.Seq);
                    LoadRecord(entry.Seq);
                    ShowPreGame(false);
                    var mediaReady = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15));
                    SendKey(Key.R);
                    if (preGameState == "game-duo-lost")
                    {
                        // вариант с подсказкой (trial-duel, S8, раздел 5, T107f): через секунду игры
                        // правое демонстрационное тело убирается; снимок через --shot-after 4 —
                        // к нему место правого пустует дольше трёх секунд, подсказка «игрока не
                        // видно» видна, процент правого замирает
                        await Task.Delay(1000);
                        SetDuoDemoRightBody(null);
                    }
                }
                else if (preGameState == "login-duo")
                {
                    // снимок входа вдвоём (trial-duel, S12, T107c): два демо-человека, прогон шагом
                    // 1/30 с без задержек до середины счёта 1, потом часы стоят
                    ritualDemo = true;
                    duoLoginDemo = true;
                    ShowLogin();
                    var step = 1.0 / 30.0;
                    for (var spent = 0.0; spent < RitualLeader.DurationSec + RitualDemo.LagSec + RitualTracker.SettleSec; spent += step)
                    {
                        StepRitualDuo(step);
                        if (duoRitualState[0].Phase == RitualPhase.ArmsOut && duoRitualState[0].Progress01 >= 0.5)
                        {
                            break; // снимок на середине счёта 1 (S71); граница от констант (T110v)
                        }
                    }

                    ritualFrozen = true;
                }
                else if (preGameState == "login-duo-result")
                {
                    // снимок результата входа вдвоём (trial-duel, раздел 5, T107c2): демо-прогон
                    // до конца счёта в варианте «правый без совпадения» — слева «Аня», справа
                    // «выберите профиль» с кнопками, потом часы стоят
                    ritualDemo = true;
                    duoLoginDemo = true;
                    duoDemoMatchKind = DuoDemoMatchKind.RightNoMatch;
                    ShowLogin();
                    var step = 1.0 / 30.0;
                    for (var spent = 0.0; spent < RitualDemoLimitSec; spent += step)
                    {
                        StepRitualDuo(step);
                        if (duoRitualFinished[0] && duoRitualFinished[1])
                        {
                            break; // оба закончили счёт; граница от констант (T110v)
                        }
                    }

                    ritualFrozen = true;
                }
                else if (preGameState == "tutorial-point" || preGameState == "tutorial-nod"
                    || preGameState == "tutorial-shake" || preGameState == "tutorial-stop")
                {
                    preGame.Show(PreGameScreen.Tutorial);
                }
                else if (preGameState == "profile" || preGameState == "history"
                    || preGameState == "next-up")
                {
                    preGame.Show(preGameState == "profile" ? PreGameScreen.Profile
                        : preGameState == "history" ? PreGameScreen.History
                        : PreGameScreen.NextUp); // экраны профилей по S147 (T109ld)
                    EnsureHistory(); // история читается при первом показе экрана профиля (trial-history, раздел 6)
                }
                else if (preGameState == "profiles" || preGameState == "profile-edit"
                    || preGameState == "profile-colours" || preGameState == "profile-delete")
                {
                    // экраны профилей по S147 (S57, T109ld): «Кто играет», «Изменить» текущего,
                    // «Цвет» и «Удалить»; история не нужна, список демо-хранилища
                    if (preGameState == "profiles")
                    {
                        preGame.Show(PreGameScreen.Profiles);
                    }
                    else
                    {
                        preGame.Show(PreGameScreen.Profile); // выбран текущий профиль (S67, T72a)
                        if (preGameState == "profile-edit")
                        {
                            preGame.OpenProfileEdit();
                        }
                        else if (preGameState == "profile-colours")
                        {
                            preGame.OpenProfileEdit();
                            preGame.OpenProfileColours();
                        }
                        else
                        {
                            preGame.OpenProfileDelete();
                        }
                    }
                }
                else
                {
                    // состояния снимков на сетке экранов (T109lb): «library*» переведены на записи
                    // стиля, «main-menu» и «styles» — свои экраны, «gesture-point» наводит на
                    // «Локинг» на экране стиля, прочие («voice-heard») — записи стиля
                    switch (preGameState)
                    {
                        case "library-advanced":
                            preGame.SetClass(true); // снимок: открыта вкладка «Продвинутые» (T95, раздел 11)
                            preGame.Show(PreGameScreen.Records);
                            break;
                        case "library-full":
                        case "library-full-last":
                            // снимок: открыта вкладка «Полные» (T98, раздел 12), у last — последняя страница
                            preGame.SetClass(false, true);
                            if (preGameState == "library-full-last")
                            {
                                preGame.ShowLastPage();
                            }

                            preGame.Show(PreGameScreen.Records);
                            break;
                        case "main-menu":
                            preGame.Show(PreGameScreen.Menu);
                            break;
                        case "scene-params":
                            // снимок параметров сцены (trial-scene S119, T109t1): у файла демо-сцены
                            // экрана может не быть — для снимка подставляется известная сцена
                            if (scene.Screen == null)
                            {
                                scene = DemoSceneParams();
                            }

                            preGame.SetScene(scene);
                            preGame.Show(PreGameScreen.SceneParams);
                            break;
                        case "scene-params-empty":
                            // снимок параметров сцены без сцены (trial-scene S119, T109t1):
                            // пустое состояние хранилища, «Сцена не настроена»
                            scene = SceneSettings.Empty;
                            preGame.SetScene(scene);
                            preGame.Show(PreGameScreen.SceneParams);
                            break;
                        case "scene-setup":
                            // снимок полной настройки (trial-scene S119, T110s2): шаг показов,
                            // подсвечена первая точка; демо-луч наводится ниже, после ShowPreGame
                            StartSceneSetup();
                            GoSceneSetupNext();
                            GoSceneSetupReady();
                            break;
                        case "scene-3d":
                            // снимок 3D сцены (trial-scene S119, T109t2): телевизор, сенсоры, пол
                            // и игрок; у файла демо-сцены экрана может не быть — подставляется
                            // известная сцена, как у «Параметров сцены»
                            if (scene.Screen == null)
                            {
                                scene = DemoSceneParams();
                            }

                            preGame.SetScene(scene);
                            preGame.Show(PreGameScreen.Scene3d);
                            break;
                        case "styles":
                        case "gesture-point":
                            preGame.Show(PreGameScreen.Styles);
                            break;
                        case "styles-page4":
                            // последняя страница «Стиля» (S143, T110y1): четыре кнопки полосы
                            preGame.Show(PreGameScreen.Styles);
                            preGame.TurnStylesPage(3);
                            break;
                        case "styles-edge":
                            // первая страница «Стиля» с индикатором листания (S149, T110y1):
                            // «›» с заполнением 0,5 ставит окно напрямую; рука за правым краем ниже
                            preGame.Show(PreGameScreen.Styles);
                            break;
                        default:
                            preGame.Show(PreGameScreen.Records);
                            break;
                    }
                }

                // game-duo и game-duo-lost уже в игре: попытка стартовала по R (T107e); карточку
                // записи поверх игры не показываем — game-duo-lost тоже игровой экран (T107f2)
                ShowPreGame(preGameState != "game-duo" && preGameState != "game-duo-lost"
                    && preGameState != "two-views-duo");
                if (preGameState == "gesture-point")
                {
                    // снимок жеста (S83, редакция 2): демо-человек ведёт руку на кнопку, потом часы жестов стоят
                    ApplyGestureShot("Локинг");
                }

                if (preGameState == "styles-edge")
                {
                    // снимок листания у края (S149, T110y1): рука демо-человека за правым краем
                    // на высоте полосы (0,856 H); индикатор «›» с заполнением 0,5 окно ставит напрямую
                    shell.UpdateLayout();
                    DriveGestures(GesturePointAt(1.06 * shell.ActualWidth, 0.856 * shell.ActualHeight), 9);
                    preGame.SetPageIndicator(true, false, 0.5, 0.0);
                    gesturesFrozen = true;
                }

                if (preGameState == "scene-check")
                {
                    // снимок быстрой проверки сцены (trial-scene S119, T109s): демо-луч на подсвеченной
                    // точке макета (макет на колонках 1-4, T109t4), потом часы жестов и проверки стоят
                    shell.UpdateLayout();
                    var checkMock = preGame.SceneCheckViewRect();
                    var (su, sv) = SceneCheckPoints[0];
                    var aimX = checkMock.IsEmpty ? su * shell.ActualWidth : checkMock.Left + (su * checkMock.Width);
                    var aimY = checkMock.IsEmpty
                        ? (1.0 - sv) * shell.ActualHeight
                        : checkMock.Top + ((1.0 - sv) * checkMock.Height);
                    DriveGestures(GesturePointAt(aimX, aimY), 9);
                    gesturesFrozen = true;
                }

                if (preGameState == "scene-setup")
                {
                    // снимок полной настройки (trial-scene S119, T110s2): рука демо-человека
                    // направлена на подсвеченную первую точку (центр игрового поля — та же
                    // система координат, что у курсора жеста), потом часы жестов стоят
                    shell.UpdateLayout();
                    var (setupU, setupV) = SceneSetupTargets[0];
                    DriveGestures(GesturePointAt(
                        setupU * shell.ActualWidth, (1.0 - setupV) * shell.ActualHeight), 9);
                    gesturesFrozen = true;
                }

                if (preGameState == "voice-heard")
                {
                    // снимок индикатора голоса (specs/player/trial-voice-menu.md, S88, T82): фраза услышана, уровень 0.4
                    voiceFrozen = true;
                    preGame.SetVoice(VoiceStatus.Listening, 0.4, "услышал: старт");
                }

                if (preGameState == "tutorial-point" || preGameState == "tutorial-nod"
                    || preGameState == "tutorial-shake" || preGameState == "tutorial-stop")
                {
                    // снимки обучения (S83, T78; T109ze): экран уже показан; наставник на 0.3 секунде показа, часы потом стоят
                    ApplyTutorialShot(preGameState);
                }

                if (opts.Regress == "pregame")
                {
                    await RunPreGameRegression();
                    return;
                }

                if (opts.Regress == "catalog")
                {
                    await RunCatalogRegression();
                    return;
                }

                if (opts.Regress == "duo")
                {
                    await RunDuoRegression();
                    return;
                }

                if (!opts.NoSensor)
                {
                    wantRunning = true;
                    await StartAsync();
                }

                if (opts.Regress == "capture")
                {
                    // --regress capture (specs/player/trial-replay.md, S126, T111c): игра идёт по записи
                    // от начала до конца, окно пишет протокол событий и итог RESULT, затем закрывается
                    await RunCaptureRegression();
                    return;
                }

                // обычный запуск игры (specs/player/trial-fullscreen.md, S1): игровое оформление без состояния
                // снимка, регрессии и снимка (тур отсечён playDirectly), или --fullscreen (S3) со снимком:
                // полный экран после первого показа экранов до трека, чтобы раскладка построилась на размер экрана
                if ((preGameState == null && opts.Regress == null && opts.ShotPath == null) || opts.FullScreen)
                {
                    ApplyFullScreen(true);
                }

                await ShotIfRequested();
                return;
            }

            if (opts.Ui == "game") { SetUiMode(UiMode.Game); } // игровое оформление, ступень Play: запись грузится сразу (S57)
            LoadRecord(opts.Seq);

            if (opts.GameState == "stop-pose")
            {
                // снимок позы остановки (S101, T109le): синтетический кадр подан с самого
                // старта окна — удержание идёт, пока играет носитель, и пауза с меню придёт
                // через HoldSec; снимок с --shot-after ~3.5 ловит последние секунды удержания
                stopPoseDemoFrame = StopPoseDemo.Pose();
            }

            if (!opts.NoSensor)
            {
                wantRunning = true;
                await StartAsync();
            }
            else if (videoOk)
            {
                SetStatus(mode == AppMode.Scene
                        ? "Сцена сенсора: сенсор не запущен, «Старт сенсора» его запускает."
                        : "Идёт проба: " + opts.Seq + ", без сенсора (--no-sensor). Space: пауза/плей, R: рестарт.");
            }

            // регрессионный сценарий (T23, S57): закрытие окна в конце сценария,
            // поэтому раньше --shot (одновременно их не задают)
            if (opts.Regress == "media")
            {
                await RunMediaRegression();
            }
            else if (opts.Regress == "ui")
            {
                await RunUiRegression();
            }
            else if (opts.Regress == "music")
            {
                await RunMusicRegression();
            }

            // тур ракурсов (S34): вместо --shot, окно закрывается в конце тура
            if (opts.Tour != null)
            {
                await RunTourAsync();
                return;
            }

            if (opts.FullScreen)
            {
                ApplyFullScreen(true); // --fullscreen (specs/player/trial-fullscreen.md, S3): полный экран и со снимком
            }

            await ShotIfRequested();
        }

        private void OnTick()
        {
            tick++;
            GuardRestartClock(); // часы трека не прыгают после «Сначала» (T106h), до всех потребителей ClockSeconds
            WatchTrialSession(); // сторож сессии nuitrack-триала (T19), работает в обоих режимах окна
            UpdateReplayDebug(); // строка отладки игры по записи (--replay, T111b), не чаще 4 раз в секунду
            SnapshotCapturePlane(); // --regress capture (T111c): плоскость экрана и размер окна для протокола
            UpdateFloor(); // пол сцены (T17): FloorY Kinect приоритетен, сглаживание 0.3 на тик
            if (tick % FloorRecalcTicks == 0)
            {
                RecalcFloor(); // пол по лодыжкам (S15, fallback): не чаще раза в секунду
            }

            TrackSpeedSound(); // подготовленный звук за часами трека (T106b): позиция, пуск и пауза
            UpdateSecondView(); // второй вид эталона за основным носителем (S131, T109zb): размер панели, позиция media2

            if (mode == AppMode.Scene)
            {
                UpdateScene();
                return;
            }

            UpdateRitual(); // ритуал входа (S58-S63): на экране входа записи нет, поэтому до проверки track
            UpdateGestures(); // тик жестов (S72-S77, T76)
            var sceneDt = SceneDt(); // реальное время между тиками, не больше 0.1 секунды (T109t3): один раз за тик
            StepSceneCheck(sceneDt); // тик быстрой проверки сцены (S114, T109s)
            StepSceneSetup(sceneDt); // тик полной настройки сцены (S112, S113, T109t2)
            UpdateScene3d(); // живые люди на 3D сцене (S118, T109t2)
            StepTutorial(TutorialDt()); // тик обучения (S80, S81, T78)
            UpdateVoice(); // голос слушает только там, где разрешено (S84, T82)
            UpdateDuoLayout(); // игровой экран вдвоём: сетка трёх колонок вместо views (trial-duel, T107e)
            if (track == null)
            {
                UpdateVideoFrame(ClockSeconds()); // следящий кадр не зависит от эталонного трека
                return;
            }

            var t = ClockSeconds();
            // конец записи без видео (specs/player/trial-sound.md, раздел 3, T91): время трека
            // достигло последнего кадра эталона — музыка на паузу и итог тем же путём, что конец
            // видео (FinishPlayback); у записи с видео конец остаётся концом видео
            if (mediaOk && !videoOk && !paused && !finalShown && track.Frames.Count > 0
                    && t >= track.Frames[track.Frames.Count - 1].TSec)
            {
                FinishPlayback();
            }

            UpdateVideoFrame(t);
            ghost.SetReference(track.Sample(t));
            if (secondGhost.Visibility == Visibility.Visible)
            {
                // призрак второго вида (S133): тот же кадр эталона, своя камера; перерисовка
                // вручную — SetFrame основного призрака его не касается
                secondGhost.SetReference(track.Sample(t));
                // запасной широкий вид по текущему размеру холста на каждом тике (S133, T109zg):
                // первый рендер холста случается до разметки окна, и кадр, посчитанный для панели
                // 0x0 (framed=true в OnRender), рисует фигуру мимо холста — панель второго вида
                // у записи без видео оставалась пустой; запасной вид без рамки танцора не
                // сглаживается, поэтому пересчёт на каждом тике даёт тот же результат, что
                // у основного призрака в ветке !videoOk (StepVideoFrame)
                secondGhost.SetFrame(false, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
                    secondGhost.ActualWidth, secondGhost.ActualHeight, 1.0);
            }
            UpdateLive(t);
            UpdateStopPoseTick(t); // поза остановки (S101): каждый тик идущего трека, кадр игрока — из UpdateLive
            UpdateStartGateTick(); // ожидание начальной позы (S104): каждый тик, кадр игрока — из UpdateLive
            if (!previewMode)
            {
                UpdateZones(t); // зоны игрового экрана вдвоём (trial-duel, S5, T107e); в показе призраков зон нет (S106, T109o2)
            }
            if (tick % 6 == 0)
            {
                UpdateHud(t);
                UpdateGameChrome(t);
            }
        }

        /// <summary>
        /// Читает <seq>.cams.json (следящий кадр, S21/T12): по камерам кадры {t, root:[u,v],
        /// bbox:[uMin,vMin,uMax,vMax]} с t в секундах. Нет файла/камеры — авто-кадр работает
        /// в fallback (база 1.6, центр кадра). Возвращает словарь камер → CamTrack (T22):
        /// разбор в TrialData.LoadCameras (S49), математика следящего кадра — в
        /// DanceLab.View.FrameFollower.
        /// </summary>
        private Dictionary<string, CamTrack> LoadCamRoot(string path)
        {
            try
            {
                var cameras = TrialData.LoadCameras(path);
                if (cameras.Count == 0)
                {
                    SetStatus("cams.json без ключа cameras: авто-кадр в fallback (" + path + ").");
                }

                return cameras;
            }
            catch (Exception ex)
            {
                SetStatus("cams.json не загрузился: авто-кадр в fallback (" + ex.Message + ").");
                return new Dictionary<string, CamTrack>();
            }
        }

        /// <summary>
        /// Один тик следящего кадра с результатом (S21, T12 → T22 → S34): авто-зум и панорама видео
        /// по bbox танцора из cams.json текущей камеры. Математика (формулы zAuto/Tx/Ty, клампы,
        /// сглаживание 0.2, окно ±0.7 с, fallback 1.6) — в DanceLab.View.FrameFollower; окно только
        /// проверяет готовность видео, кормит числами и применяет итог к трансформам. Возвращает
        /// итоговый зум, панораму и рамку танцора (тур S34 пишет их в tour.tsv); видео не готово —
        /// зум слайдера, нули и невалидная рамка.
        /// </summary>
        private (double Zoom, double PanX, double PanY, ScreenBox Box) StepVideoFrame(double t)
        {
            var sliderZoom = Math.Max(1.0, Math.Min(3.0, Math.Round(zoomSlider.Value, 1)));
            var winH = videoPanel.ActualHeight;
            if (!videoOk || !mediaOk || media.NaturalVideoWidth <= 0 ||
                    media.ActualWidth < 10 || media.ActualHeight < 10 || winH < 10)
            {
                follower.Reset(sliderZoom);
                videoPan.X = 0;
                videoPan.Y = 0;
                ghost.SetFrame(false, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, ghost.ActualWidth, ghost.ActualHeight, sliderZoom);
                return (sliderZoom, 0, 0, default(ScreenBox));
            }

            var frame = follower.Update(t, currentCamera,
                media.ActualWidth, winH,
                media.NaturalVideoWidth, media.NaturalVideoHeight, sliderZoom);
            videoZoom.ScaleX = frame.Zoom;
            videoZoom.ScaleY = frame.Zoom;
            videoPan.X = frame.PanX;
            videoPan.Y = frame.PanY;

            // кадр сцены (S26, S44, S45): рамка танцора (верх, низ, бока), линия обуви (S32), экранная
            // X корня танцора текущего кадра (S45; ближайшего кадра нет — центр рамки) и рамка текущего
            // кадра (cur*, S47) пересчитываются из пикселей панели видео в систему панели сцены,
            // дальше сцену ведёт SceneFollower целиком
            var vw = media.ActualWidth;
            var vh = winH;
            var gw = ghost.ActualWidth;
            var gh = ghost.ActualHeight;
            var kx = vw > 0 ? gw / vw : 1.0;
            var ky = vh > 0 ? gh / vh : 1.0;
            var rootX = double.IsNaN(frame.Box.RootX) ? frame.Box.CenterX * kx : frame.Box.RootX * kx;
            ghost.SetFrame(frame.Box.IsValid, frame.Box.Top * ky, frame.Box.Bottom * ky,
                    frame.Box.Left * kx, frame.Box.Right * kx, frame.Box.FeetY * ky, rootX,
                    frame.Box.CurTop * ky, frame.Box.CurBottom * ky, frame.Box.CurFeetY * ky,
                    frame.Box.CurLeft * kx, frame.Box.CurRight * kx, gw, gh, sliderZoom);
            return frame;
        }

        /// <summary>Обёртка тика (поведение не изменилось): шаг следящего кадра без использования результата.</summary>
        private void UpdateVideoFrame(double t) => _ = StepVideoFrame(t);

        /// <summary>Живой пользователь: ближайший к сенсору (минимум |z| корня), калибровка, канонизация, скоринг,
        /// краска костей с гейтом покрытия, мгновенный процент позы для паузы (S22). Сам код одного
        /// игрока — StepUserBody (T107d), общий с попыткой вдвоём; при игре вдвоём тик уходит в
        /// UpdateLiveDuo.</summary>
        private void UpdateLive(double t)
        {
            if (DuoAttemptOn())
            {
                UpdateLiveDuo(t); // ход попытки вдвоём (trial-duel, T107d)
                return;
            }

            var s = session;
            if (opts.NoSensor || s == null)
            {
                ResetUserDisplay();
                return;
            }

            if (track == null || scorer == null) { ResetUserDisplay(); return; } // ступень PreGame: записи нет (S66, T70)

            var frame = s.Latest;
            if (frame == null || frame.Users.Count == 0)
            {
                ResetUserDisplay();
                return;
            }

            var userId = NearestUserId(frame, s.TrackerId);
            if (userId < 0 || !s.TryGetUser(userId, out var pose, out var lengths))
            {
                ResetUserDisplay();
                return;
            }

            // поза человека: калибровка, пол, канонизация, оценка, покрытие, сравнение — код одного
            // игрока (T107d); соло подаёт личное состояние окна soloBody и ногу профиля; в показе
            // (S106, T109o2) оценка не ведётся — кадр нужен только позе остановки
            var comparison = StepUserBody(soloBody, t, pose, lengths, null, frame.DeviceTimeUs, ProfileLegM(),
                out var userFrame, score: !previewMode);
            if (previewMode)
            {
                ghost.SetUser(null, null); // призрак игрока в показе отключён (S106)
                return;
            }

            if (comparison == null || userFrame == null)
            {
                ResetUserDisplay();
                return;
            }

            // гейт подсветки (T14/P0.4, хвост E12): валидных костей меньше MinCoverageBones — кадр
            // без краски, призрак пользователя остаётся нейтральным
            var covered = CoverageOk(comparison);
            ghost.SetUser(userFrame, covered ? comparison.BoneDeviationRad : null);

            // мгновенный процент позы (S22): та же кривая мёртвой зоны/насыщения, что у скорера,
            // но по текущему кадру без окна истории; живёт только для отображения в HUD паузы
            livePose01 = PoseScore01(comparison.MeanDeviationRad);
            livePoseValid = covered;

            if (comparison.Coverage > 0)
            {
                lastUserSeen = DateTime.UtcNow;
            }
        }

        /// <summary>
        /// Код одного игрока (specs/player/trial-duel.md, раздел 4 «Ход попытки», T107d): калибровка
        /// длин костей, пол, канонизация, оценка, накопление покрытия и сравнение для краски. Личное
        /// для человека — в body (калибровка, буферы, разворот взгляда, счётчик, последняя оценка,
        /// накопители, «попытка в ходу»), общее на кадр — на окне (пол floorYm и его калибровка).
        /// На вход: поза человека и его длины костей, а для демонстрации без сенсора — готовый
        /// канонический кадр readyFrame вместо них; длина ноги из профиля игрока и время трека.
        /// Оценка обновляется на новый момент времени трека и не на паузе, как у одиночной игры.
        /// Возвращает сравнение последнего кадра для краски и канонический кадр для призрака;
        /// null — кадра не было.
        /// </summary>
        private TrialComparison? StepUserBody(UserBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, out CanonicalFrame? userFrame, bool score = true)
        {
            userFrame = null;
            body.LastFrame = null; // кадра в этом тике может не быть: поза остановки не держится на застывшем кадре
            if (readyFrame != null)
            {
                // демонстрация: готовый канонический кадр напрямую в код игрока, калибровка и пол не нужны
                userFrame = readyFrame;
            }
            else
            {
                if (pose == null || lengths == null || track == null)
                {
                    return null;
                }

                CollectCalibration(body, lengths, deviceTimeUs);
                CollectFloorSample(pose, deviceTimeUs); // пол общий на кадр: дедуп по времени кадра
                var legM = body.Calibrated && body.CalibLegM > 0 ? body.CalibLegM : profileLegM; // без своей калибровки — нога профиля (S61, T72b)
                userFrame = Canonicalizer.ToCanonical(pose, body.Bones, legM, floorYm, body.Heading);
            }

            body.LastFrame = userFrame; // кадр последнего тика — распознаванию позы остановки

            // скоринг по часам видео, раз на новый момент времени (пауза не копит историю);
            // score false — показ (S106, T109o2): подсчёт отключён, попытка в ходу не поднимается
            if (score && body.Scorer != null && !paused && !(Math.Abs(t - body.LastScoredT) < 1e-9))
            {
                body.LastScore = body.Scorer.Update(t, userFrame);
                body.LastScoredT = t;
                body.AttemptOpen = true;                     // попытка в ходу (trial-history, раздел 2): первый оценённый кадр
                body.CoverageSum += body.LastScore.Coverage; // среднее покрытие за трек для финала (T20):
                body.CoverageCount++;                        // TrialScore.Coverage — покрытие последнего кадра
            }

            // краска костей: сравнение на применённом сдвиге скорера; на паузе сдвиг заморожен
            // (новый поиск не делается, S22) — эталон сэмплируется на застывший момент t - shift
            var shift = body.LastScore?.ShiftSec ?? 0;
            return TrialComparer.Compare(track!.Sample(t - shift), userFrame);
        }

        /// <summary>Пользователя нет: без призрака и без процента позы в HUD паузы; разворот
        /// направления взгляда сбрасывается — при новом появлении направление начинается заново;
        /// кадр игрока сбрасывается, чтобы поза остановки не держалась на застывшем кадре.</summary>
        private void ResetUserDisplay()
        {
            ghost.SetUser(null, null);
            soloBody.LastFrame = null;
            livePose01 = 0;
            livePoseValid = false;
            userHeading.Reset();
        }

        /// <summary>Гейт покрытия (T14/P0.4): валидных костей в сравнении не меньше MinCoverageBones.</summary>
        private bool CoverageOk(TrialComparison comparison) =>
            (int)Math.Round(comparison.Coverage * CanonicalFrame.BoneCount) >= trialParams.MinCoverageBones;

        /// <summary>Кривая мёртвой зоны/насыщения скорера (TrialParams) на одном среднем отклонении:
        /// 1 - clamp((clamp(mean, 0, Saturation) - DeadZone) / (Saturation - DeadZone), 0, 1) (S22).</summary>
        private double PoseScore01(double meanDevRad)
        {
            var dead = trialParams.DeadZone;
            var sat = trialParams.Saturation;
            var span = Math.Max(sat - dead, 1e-9);
            var clamped = Math.Max(0.0, Math.Min(meanDevRad, sat));
            var x = Math.Max(0.0, Math.Min((clamped - dead) / span, 1.0));
            return 1.0 - x;
        }

        /// <summary>Смена трекера сбрасывает калибровку ноги и оценку пола (T19): длины костей и лодыжки
        /// переживают перезапуск сессии, но конвенции суставов и координат у трекеров разные. Авто-рестарт
        /// сессии триала этот сброс НЕ вызывает.</summary>
        private void ResetBodyCalibration()
        {
            calibrated = false;
            calibStart = null;
            lastCalibUs = -1;
            userBones = null;
            userLegM = 0;
            calArmLU.Clear(); calArmLL.Clear(); calArmRU.Clear(); calArmRL.Clear();
            calLegLU.Clear(); calLegLL.Clear(); calLegRU.Clear(); calLegRL.Clear();
            lock (floorYSync)
            {
                rawFloorY = null;
            }
            floorAnkleHeights.Clear();
            ankleReady = false;
            ankleFloorYm = 0;
            lastFloorSampleUs = -1;
            floorSource = FloorSource.Estimating;
            floorYm = 0;
            if (track != null)
            {
                ghostLen = GhostLengths.FromLeg(track.LegLengthM);
                ghost.SetLengths(ghostLen);
            }
        }

        /// <summary>Пока не откалибровано: копим длины костей реконструктора (раз на кадр); после CalibrationSeconds считаем медианы и фиксируем. Личное состояние человека — body (T107d).</summary>
        private void CollectCalibration(UserBody body, IReadOnlyDictionary<string, LimbLengths> lengths, long deviceTimeUs)
        {
            if (body.Calibrated || deviceTimeUs == body.LastCalibUs)
            {
                return;
            }

            body.LastCalibUs = deviceTimeUs;
            body.CalibStart ??= DateTime.UtcNow;
            if (lengths.TryGetValue("ArmLeft", out var al))
            {
                body.ArmLU.Add(al.Upper);
                body.ArmLL.Add(al.Lower);
            }

            if (lengths.TryGetValue("ArmRight", out var ar))
            {
                body.ArmRU.Add(ar.Upper);
                body.ArmRL.Add(ar.Lower);
            }

            if (lengths.TryGetValue("LegLeft", out var ll))
            {
                body.LegLU.Add(ll.Upper);
                body.LegLL.Add(ll.Lower);
            }

            if (lengths.TryGetValue("LegRight", out var lr))
            {
                body.LegRU.Add(lr.Upper);
                body.LegRL.Add(lr.Lower);
            }

            if (body.CalibStart.HasValue && (DateTime.UtcNow - body.CalibStart.Value).TotalSeconds < CalibrationSeconds)
            {
                return;
            }

            var uArm = Median(body.ArmLU, body.ArmRU);
            var lArm = Median(body.ArmLL, body.ArmRL);
            var thigh = Median(body.LegLU, body.LegRU);
            var shin = Median(body.LegLL, body.LegRL);
            if (thigh <= 0 || shin <= 0)
            {
                // вырожденное окно (ноги не выучились): собираем заново, остаёмся на длинах эталона
                body.CalibStart = DateTime.UtcNow;
                body.LastCalibUs = -1;
                body.ArmLU.Clear(); body.ArmLL.Clear(); body.ArmRU.Clear(); body.ArmRL.Clear();
                body.LegLU.Clear(); body.LegLL.Clear(); body.LegRU.Clear(); body.LegRL.Clear();
                return;
            }

            body.Calibrated = true;

            body.CalibLegM = thigh + shin;
            var dict = new Dictionary<string, LimbLengths>();
            if (uArm > 0 && lArm > 0)
            {
                dict["ArmLeft"] = new LimbLengths(uArm, lArm);
                dict["ArmRight"] = new LimbLengths(uArm, lArm);
            }

            dict["LegLeft"] = new LimbLengths(thigh, shin);
            dict["LegRight"] = new LimbLengths(thigh, shin);
            body.Bones = dict;
            if (ReferenceEquals(body, soloBody))
            {
                // соло: длины призрака следуют за калибровкой человека, как раньше; в игре вдвоём
                // центральный призрак эталона от калибровки игроков не зависит (зоны — T107e)
                ghostLen = GhostLengths.FromLeg(body.CalibLegM);
                ghostLen.UpperArm = uArm > 0 ? uArm : ghostLen.UpperArm;
                ghostLen.LowerArm = lArm > 0 ? lArm : ghostLen.LowerArm;
                ghost.SetLengths(ghostLen);
            }
        }

        /// <summary>Медиана объединения левой и правой конечности.</summary>
        private static double Median(List<double> a, List<double> b)
        {
            var all = new List<double>(a.Count + b.Count);
            all.AddRange(a);
            all.AddRange(b);
            if (all.Count == 0)
            {
                return 0;
            }

            all.Sort((x, y) => x.CompareTo(y));
            return all.Count % 2 == 1 ? all[all.Count / 2] : 0.5 * (all[(all.Count / 2) - 1] + all[all.Count / 2]);
        }

        private void UpdateHud(double t)
        {
            var inv = CultureInfo.InvariantCulture;
            var timeLine = "Время: " + TimeSpan.FromSeconds(t).ToString(@"mm\:ss", inv);
            var floorLine = FloorHudLine(inv); // S15: оценка пола или «оцениваю»
            if (opts.NoSensor || session == null)
            {
                // S30: пол здесь не оценивается — строки «пол: оцениваю» нет
                hud.Text = "без сенсора" + Environment.NewLine + timeLine;
                return;
            }

            var seen = lastUserSeen.HasValue && (DateTime.UtcNow - lastUserSeen.Value).TotalSeconds <= 1.0;
            var legLine = LegHudLine(inv, seen); // T18: статус калибровки ног, только при видимом пользователе
            var score = lastScore;
            if (!seen || score == null)
            {
                hud.Text = "не вижу" + Environment.NewLine + timeLine + Environment.NewLine + floorLine
                    + (legLine == null ? "" : Environment.NewLine + legLine);
                return;
            }

            if (paused)
            {
                // S22: пауза — режим подгонки позы. Бегущий процент заменён крупной строкой мгновенного
                // процента позы по текущему кадру (сдвиг заморожен с момента паузы); ниже гейта покрытия —
                // «поза: —». Остальные строки (итог, грубые, время, пол) остаются на замороженных значениях.
                var poseText = livePoseValid ? (livePose01 * 100).ToString("0", inv) + "%" : "—";
                hud.Inlines.Clear();
                hud.Inlines.Add(new Run("поза: " + poseText + Environment.NewLine) { FontSize = PoseLineFontSize });
                hud.Inlines.Add(new Run("Итог: " + (score.Total01 * 100).ToString("0", inv) + "%" + Environment.NewLine));
                hud.Inlines.Add(new Run("Грубые: " + score.Errors.ToString(inv) + Environment.NewLine));
                hud.Inlines.Add(new Run(timeLine + Environment.NewLine));
                hud.Inlines.Add(new Run(floorLine));
                if (legLine != null)
                {
                    hud.Inlines.Add(new Run(Environment.NewLine + legLine));
                }

                return;
            }

            hud.Text = "Бегущий: " + (score.Running01 * 100).ToString("0", inv) + "%   Итог: " + (score.Total01 * 100).ToString("0", inv) + "%" + Environment.NewLine
                + "Грубые: " + score.Errors.ToString(inv) + "   Покрытие: " + (score.Coverage * 100).ToString("0", inv) + "%" + Environment.NewLine
                + "Сдвиг: " + score.ShiftSec.ToString("0.00", inv) + " с   " + timeLine + Environment.NewLine
                + floorLine
                + (legLine == null ? "" : Environment.NewLine + legLine);
        }

        /// <summary>
        /// Игровой экран (S53, S54): время трека и оценка теми же числами, что HUD отладки; только в игровом оформлении.
        /// Длительность: NaturalDuration видео, без него последний кадр эталона. Оценка показывается, когда сенсор
        /// работает и скорер дал результат (без «не вижу», чтобы число не мигало).
        /// </summary>
        private void UpdateGameChrome(double t)
        {
            if (uiMode != UiMode.Game)
            {
                return;
            }

            double duration = 0;
            if (mediaOk && media.NaturalDuration.HasTimeSpan)
            {
                duration = media.NaturalDuration.TimeSpan.TotalSeconds;
            }
            else if (track != null && track.Frames.Count > 0)
            {
                duration = track.Frames[track.Frames.Count - 1].TSec;
            }

            game.SetTime(t, duration);
            var score = lastScore;
            game.SetScore(!opts.NoSensor && session != null && score != null,
                    score?.Running01 ?? 0, score?.Total01 ?? 0, score?.Errors ?? 0);
            game.SetPlaying(!paused);
            game.SetPaused(paused);
            game.SetSpeed(speedFactor);
            game.SetZoom(Math.Round(zoomSlider.Value, 1));
        }

        /// <summary>Статус калибровки длин ног в HUD (T18, аудит P1.7): сенсор жив и пользователь виден —
        /// пока !calibrated строка «нога: калибрую N с» (N = прошло из CalibrationSeconds по calibStart;
        /// перезапуск вырожденного окна сбрасывает calibStart — счёт снова с нуля), после —
        /// «нога: X.XX м, готово» (userLegM, фактически откалиброванная длина ноги).
        /// Без сенсора или без видимого пользователя строки нет.</summary>
        private string? LegHudLine(CultureInfo inv, bool seen)
        {
            if (opts.NoSensor || session == null || !seen)
            {
                return null;
            }

            if (!calibrated)
            {
                if (!calibStart.HasValue)
                {
                    return null;
                }

                var elapsed = (int)(DateTime.UtcNow - calibStart.Value).TotalSeconds;
                if (elapsed < 0)
                {
                    elapsed = 0;
                }

                if (elapsed > (int)CalibrationSeconds)
                {
                    elapsed = (int)CalibrationSeconds;
                }

                return "нога: калибрую " + elapsed.ToString(inv) + " с";
            }

            return "нога: " + userLegM.ToString("0.00", inv) + " м, готово";
        }

        /// <summary>Пол сцены (S15): за кадр — минимум высот валидных лодыжек ближайшего пользователя, окно до 300 значений.</summary>
        private void CollectFloorSample(ReconstructedPose pose, long deviceTimeUs)
        {
            if (deviceTimeUs == lastFloorSampleUs)
            {
                return;
            }

            lastFloorSampleUs = deviceTimeUs;
            var best = double.MaxValue;
            foreach (var aliases in AnkleNames)
            {
                ReconstructedJoint? ankle = null;
                foreach (var name in aliases)
                {
                    ankle = pose.Find(name);
                    if (ankle != null)
                    {
                        break;
                    }
                }

                if (ankle != null && ankle.Origin != JointOrigin.Invalid && ankle.Y < best)
                {
                    best = ankle.Y;
                }
            }

            if (best == double.MaxValue)
            {
                return;
            }

            if (floorAnkleHeights.Count >= FloorSampleCap)
            {
                floorAnkleHeights.RemoveAt(0);
            }

            floorAnkleHeights.Add(best);
        }

        /// <summary>Оценка пола по лодыжкам (S15, fallback T17): 2-й перцентиль окна; пока меньше 30 значений — не готово.
        /// Считается всегда: когда FloorY Kinect исчезает, fallback подхватывается без паузы.</summary>
        private void RecalcFloor()
        {
            if (floorAnkleHeights.Count < FloorMinSamples)
            {
                ankleReady = false;
                ankleFloorYm = 0;
                return;
            }

            var sorted = new List<double>(floorAnkleHeights);
            sorted.Sort();
            var idx = (int)Math.Ceiling(sorted.Count * 0.02) - 1;
            idx = Math.Max(0, Math.Min(sorted.Count - 1, idx));
            ankleFloorYm = sorted[idx];
            ankleReady = true;
        }

        /// <summary>FloorY последнего сырого кадра сенсора (поток трекера): реконструктор строит новые
        /// SkeletonFrame и поле не переносит, поэтому пол берётся с первоисточника (T17).</summary>
        private void TrackFloorY(SkeletonFrame f)
        {
            lock (floorYSync)
            {
                rawFloorY = f.FloorY;
            }
        }

        /// <summary>Итоговый пол сцены (T17): FloorY Kinect (валидный, |y| &lt; 3 м) приоритетен над лодыжками;
        /// сглаживание 0.3 на тик для стабильности HUD и призрака, первое валидное значение принимается сразу.</summary>
        private void UpdateFloor()
        {
            double? frameFloorY;
            lock (floorYSync)
            {
                frameFloorY = rawFloorY;
            }

            var wasTracker = floorSource == FloorSource.Tracker;
            floorSource = SkeletonFrame.PickFloorSource(frameFloorY, ankleReady);
            if (floorSource == FloorSource.Tracker && frameFloorY.HasValue)
            {
                floorYm = wasTracker ? floorYm + (KinectFloorAlpha * (frameFloorY.Value - floorYm)) : frameFloorY.Value;
            }
            else
            {
                floorYm = ankleFloorYm;
            }
        }

        private string FloorHudLine(CultureInfo inv)
        {
            switch (floorSource)
            {
                case FloorSource.Tracker:
                    return "пол: " + floorYm.ToString("0.00", inv) + " м (kinect)";
                case FloorSource.Ankles:
                    return "пол: " + floorYm.ToString("0.00", inv) + " м (лодыжки)";
                default:
                    return "пол: оцениваю";
            }
        }

        /// <summary>Режим «Сцена сенсора» (S16): скелеты всех людей в оба вида, статистика потока; без сессии — «сенсор не запущен».</summary>
        private void UpdateScene()
        {
            var s = session;
            var users = new List<(int id, ReconstructedPose pose)>();
            var nearest = -1;
            var rootY = double.NaN;
            if (s != null)
            {
                var frame = s.Latest;
                if (frame != null)
                {
                    nearest = NearestUserId(frame, s.TrackerId);
                    foreach (var u in frame.Users)
                    {
                        if (!s.TryGetUser(u.Id, out var pose, out _))
                        {
                            continue;
                        }

                        users.Add((u.Id, pose));
                        if (u.Id == nearest)
                        {
                            CollectFloorSample(pose, frame.DeviceTimeUs);
                            rootY = RootHeight(pose);
                        }
                    }
                }
            }

            var trackerId = s?.TrackerId ?? Topology.Kinect;
            sceneFront.TrackerId = trackerId;
            sceneTop.TrackerId = trackerId;
            sceneFront.SetUsers(users);
            sceneTop.SetUsers(users);
            sceneFront.SetFloor(floorYm, floorSource != FloorSource.Estimating);
            if (tick % 6 == 0)
            {
                var inv = CultureInfo.InvariantCulture;
                sceneStats.Text = "скелет: " + (s?.SkeletonFps ?? 0).ToString("0.0", inv) + " fps" + Environment.NewLine
                    + "людей в кадре: " + users.Count.ToString(inv) + Environment.NewLine
                    + "ближайший: " + (nearest >= 0 ? "id " + nearest.ToString(inv) : "—") + Environment.NewLine
                    + FloorHudLine(inv) + Environment.NewLine
                    + "корень ближайшего: " + (double.IsNaN(rootY) ? "—" : rootY.ToString("0.00", inv) + " м");
                sceneNoSensor.Visibility = s == null ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        /// <summary>Высота корня (таз) над нулём сенсора, м; NaN, если корень недоступен.</summary>
        private static double RootHeight(ReconstructedPose pose)
        {
            foreach (var name in new[] { "SpineBase", "Waist", "root" })
            {
                var j = pose.Find(name);
                if (j != null && j.Origin != JointOrigin.Invalid)
                {
                    return j.Y;
                }
            }

            return double.NaN;
        }

        /// <summary>Переключение режима мгновенное (S16): сессия сенсора не трогается, видео продолжает играть.</summary>
        private void OnModeChanged()
        {
            var scene = modeBox.SelectedIndex == 1;
            if (scene == (mode == AppMode.Scene))
            {
                return;
            }

            mode = scene ? AppMode.Scene : AppMode.Probe;
            views.Visibility = scene ? Visibility.Collapsed : Visibility.Visible;
            sceneView.Visibility = scene ? Visibility.Visible : Visibility.Collapsed;
            SetStatus(scene
                ? "Режим сцены сенсора: скелеты всех людей, вид спереди и сверху."
                : "Режим пробы: " + opts.Seq + ".");
        }

        /// <summary>Запись для заголовка трека (T98c): в текущем каталоге окна; нет — в каталоге игры
        /// (specs/player/game-catalog*.txt), читаемом один раз: полный танец открывают и мимо библиотеки
        /// (снимки --game-state, отладка --seq), а заголовок строится по записи каталога. Ни там, ни там —
        /// null: заголовок по имени, как раньше.</summary>
        private RecordEntry? TitleEntry(string seq)
        {
            var entry = catalog.FirstOrDefault(e => e.Seq == seq);
            if (entry != null)
            {
                return entry;
            }

            if (gameCatalog == null)
            {
                gameCatalog = RecordCatalog.LoadGame(Path.Combine(RepoRoot(), "specs", "player"));
            }

            return gameCatalog.FirstOrDefault(e => e.Seq == seq);
        }

        /// <summary>
        /// Название трека для игрового экрана (specs/player/trial-labels.md, раздел 3): у полного
        /// танца из каталога игры — «Брейк · AlphaTeam» (стиль и песня), без песни «Локинг · Танец 3»
        /// (T98c, specs/player/trial-catalog.md, раздел 12); форма оформления не важна — в отладке
        /// то же. У связок в игре «Локинг · базовая связка 5» — название стиля через
        /// RecordCatalog.GenreName по коду из имени записи (gLO…), класс «базовая связка» (sBM) или
        /// «продвинутая связка» (sFM), номер связки — цифры части mXXN (mLO5 даёт 5); чужой формат
        /// имени остаётся как есть. В отладке «LO · базовый · mLO5» по имени
        /// gLO_sBM_cAll_d14_mLO5_ch02 (S52).
        /// </summary>
        private static string GameTrackTitle(string seq, bool gameForm, RecordEntry? entry)
        {
            // полный танец, открытый из каталога: заголовок по записи, а не по имени файла (T98c)
            if (entry is { Full: true })
            {
                var dance = entry.Title.Length > 0
                    ? entry.Title
                    : "Танец " + entry.TypeNo.TrimStart('m'); // номер танца в стиле, без буквы m
                return entry.GenreName + " · " + dance;
            }

            var parts = seq.Split('_');
            if (parts.Length < 5)
            {
                return seq;
            }

            if (!gameForm)
            {
                var level = parts[1] == "sBM" ? "базовый" : "продвинутый";
                return parts[0].TrimStart('g') + " · " + level + " · " + parts[4];
            }

            // другой класс или номер без цифр — чужое имя, остаётся как есть
            if (parts[1] != "sBM" && parts[1] != "sFM")
            {
                return seq;
            }

            var number = Regex.Match(parts[4], @"\d+");
            if (!number.Success)
            {
                return seq;
            }

            return RecordCatalog.GenreName(parts[0].TrimStart('g')) + " · "
                + (parts[1] == "sBM" ? "базовая связка " : "продвинутая связка ") + number.Value;
        }

        /// <summary>Экраны ракурсов на паузе (S146, S148, T109le): окно отдаёт состояние
        /// ракурсов карточки (доступные положения, выбранное, число ракурсов, второй) и
        /// открывает экран положений — те же ряды, что на карточке записи. Зовут меню паузы
        /// («Ракурс») и кнопка ракурса «◉» нижней полосы. Экраны живут только на паузе
        /// (S103, T109le3): во время танца «◉» сначала ставит паузу с меню тем же путём,
        /// что клавиша паузы (без отката позы остановки), в ожидании начальной позы и во
        /// время отсчётов экран не открывается.</summary>
        private void OpenPauseCameraScreens()
        {
            if (uiMode != UiMode.Game || stage != Stage.Play)
            {
                return; // экраны ракурсов паузы существуют только в игре (S148)
            }

            if (startGate || countdownRemaining > 0)
            {
                return; // ожидание начальной позы (S104) и отсчёты: экраны только на паузе (S103, T109le3)
            }

            if (!paused)
            {
                TogglePlay(); // «◉» во время танца ставит паузу с меню, как клавиша паузы, без отката (S103, T109le3)
                if (!paused)
                {
                    return; // пауза не встала (носитель не открыт): экраны открываются только на паузе (S103, T109le3)
                }
            }

            game.SetPauseCameraScreens(CardViewCameras(), CameraNumber(currentCamera), viewCount, CameraNumber(secondViewCamera));
            game.OpenPauseCamera();
        }

        /// <summary>Обновить состояние экранов ракурсов паузы (T109le): подсветка, «Второй ›»,
        /// ряды после смены второго ракурса или числа ракурсов при открытом экране.</summary>
        private void RefreshPauseCameraScreens()
        {
            if (game.PauseCameraOpen || game.PauseViewsOpen)
            {
                game.SetPauseCameraScreens(CardViewCameras(), CameraNumber(currentCamera), viewCount, CameraNumber(secondViewCamera));
            }
        }

        /// <summary>Закрыть экраны ракурсов паузы (S148, T109le): возврат в меню паузы,
        /// если оно было открыто; зовут выбор положения, «нет» головой и уход из записи.</summary>
        private void ClosePauseCameraScreens()
        {
            game.ClosePauseCameraScreens();
        }

        /// <summary>Ступень окна (specs/player/trial-pre-game.md, S69, T68): экраны до трека вместо игрового экрана.</summary>
        private void ShowPreGame(bool on)
        {
            stage = on ? Stage.PreGame : Stage.Play; // ступень хранится отдельно: возврат в игру открывает её (S66, T70)
            ApplyStage();
        }

        /// <summary>Видимость ступеней по полю stage (specs/player/trial-pre-game.md, S66, T70).</summary>
        private void ApplyStage()
        {
            var pre = stage == Stage.PreGame;
            preGame.Root.Visibility = pre ? Visibility.Visible : Visibility.Collapsed;
            playRoot.Visibility = pre ? Visibility.Collapsed : Visibility.Visible;
        }

        /// <summary>Экран входа (S58, S59): ритуал начинается заново; remeasureProfileId задан: мерки допишутся в этот профиль.</summary>
        private void ShowLogin()
        {
            ritual.Reset();
            ritualT = 0;
            leaderT = 0;
            ritualFinished = false;
            ritualFrozen = false;
            ritualMatch = new ProfileMatch(null, 0.0);
            ritualMeasures = null;
            lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            ritualLastTickUtc = DateTime.MinValue;
            leaderAbsentSec = 0;
            ritualDoneT = 0;
            ResetDuoLogin(); // вход вдвоём начинается с чистого листа (trial-duel, раздел 4, T107c)
            preGame.SetRitualScene(RitualLeader.PoseAt(0), null, 0, string.Empty);
            preGame.SetRitual(lastRitualState, ritualMatch, string.Empty);
            preGame.Show(PreGameScreen.Login, remeasureProfileId);
            preGame.SetSensor(ritualDemo || session != null); // демо и живая сессия: плашки «Сенсор не подключён» нет (T72c)
        }

        /// <summary>Сброс входа вдвоём (trial-duel, раздел 4, T107c): места, счёты, узнавание
        /// мест и закреплённые профили — с чистого листа; экран возвращается в одиночный вид
        /// до первого шага вдвоём.</summary>
        private void ResetDuoLogin()
        {
            loginSlots = new PlayerSlots();
            duoRitual[0].Reset();
            duoRitual[1].Reset();
            duoRitualState[0] = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            duoRitualState[1] = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            duoRitualMatch[0] = new ProfileMatch(null, 0.0);
            duoRitualMatch[1] = new ProfileMatch(null, 0.0);
            duoRitualMeasures[0] = null;
            duoRitualMeasures[1] = null;
            duoRitualFinished[0] = false;
            duoRitualFinished[1] = false;
            duoSlotProfiles[0] = null;
            duoSlotProfiles[1] = null;
            duoSlotChoosing = null;
            duoSlotCreating = null;
            preGame.SetLoginDuoCreateMode(false);
            duoLeaderAbsentSec = 0;
            preGame.SetLoginDuo(false);
        }

        /// <summary>Тик ритуала: шаг по реальному времени (не больше 0.1 с), только на экране входа
        /// в игре; на входе вдвоём счёт ведут два экземпляра RitualTracker по местам (trial-duel).</summary>
        private void UpdateRitual()
        {
            if (ritualFrozen || uiMode != UiMode.Game || stage != Stage.PreGame || preGame.CurrentScreen != PreGameScreen.Login)
            {
                return;
            }

            var now = DateTime.UtcNow;
            var dt = ritualLastTickUtc == DateTime.MinValue ? 0.0 : Math.Min(0.1, (now - ritualLastTickUtc).TotalSeconds);
            ritualLastTickUtc = now;
            if (DuoLoginEngaged())
            {
                StepRitualDuo(dt);
            }
            else
            {
                UpdateLoginMode(dt); // смена режима входа по числу людей (trial-duel, раздел 4, T107c2)
                StepRitual(dt);
            }
        }

        /// <summary>Вход вдвоём активен (trial-duel, раздел 4, T107c, T107c2): живой вход — когда
        /// режим включён (ведут UpdateLoginMode и StepRitualDuo, аргументы запуска ни при чём);
        /// перезапись мерок всегда одиночная, демо-вход вдвоём включают состояния снимков и
        /// регрессия.</summary>
        private bool DuoLoginEngaged()
        {
            if (remeasureProfileId != null)
            {
                return false;
            }

            if (ritualDemo)
            {
                return duoLoginDemo;
            }

            return preGame.LoginDuoMode;
        }

        /// <summary>Смена режима входа по числу людей (trial-duel, раздел 4, T107c2): живой вход
        /// вдвоём предлагается всякий раз, когда в кадре два человека и больше. Счёт одного ещё
        /// не окончен — переключаемся на вход вдвоём, оба парных счёта начинаются с начала;
        /// счёт окончен — режим не меняется, у кнопок результата появляется «Войти вдвоём».
        /// Демо-вход ведут состояния снимков и регрессия.</summary>
        private void UpdateLoginMode(double dt)
        {
            if (ritualDemo)
            {
                return;
            }

            var s = session;
            var frame = s?.Latest;
            var people = frame?.Users.Count ?? 0;
            var soloDone = lastRitualState.Phase == RitualPhase.Done || lastRitualState.Phase == RitualPhase.TimedOut;
            if (people >= 2 && s != null && frame != null)
            {
                if (soloDone)
                {
                    preGame.SetDuoJoinOffer(true); // «Войти вдвоём» рядом с кнопками результата
                }
                else
                {
                    preGame.SetDuoJoinOffer(false);
                    SwitchLoginMode(toDuo: true);
                }
            }
            else
            {
                preGame.SetDuoJoinOffer(false);
            }
        }

        /// <summary>Смена режима входа (trial-duel, раздел 4, T107c2): оба счёта — одиночный и
        /// два парных — начинаются с начала, сцена и блок состояния переключаются целиком
        /// (одиночная сцена и одиночный блок против парных).</summary>
        private void SwitchLoginMode(bool toDuo)
        {
            ritual.Reset();
            ritualFinished = false;
            ritualMatch = new ProfileMatch(null, 0.0);
            ritualMeasures = null;
            lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            leaderAbsentSec = 0;
            ritualDoneT = 0;
            ritualT = 0;
            leaderT = 0;
            ResetDuoLogin(); // парные счёты и строки мест — с чистого листа
            preGame.SetLoginDuo(toDuo);
            if (!toDuo)
            {
                preGame.SetDuoJoinOffer(false);
            }
        }

        /// <summary>
        /// Тик жестов (S72-S77): в игровом оформлении на экранах до трека, где разрешены жесты, и на паузе
        /// без отсчёта попытки и без итоговой карточки; иначе слой пуст.
        /// </summary>
        private void UpdateGestures()
        {
            if (gesturesFrozen)
            {
                return; // часы жестов стоят: слой остаётся как нарисован (снимки состояний, S83)
            }

            var screen = stage == Stage.PreGame ? preGame.CurrentScreen : (PreGameScreen?)null;
            if (screen != gestureScreen)
            {
                gestureScreen = screen;
                gestures.Reset(); // при смене экрана курсор и кольцо начинаются заново
                stylesPager.Reset(); // листание у края: при входе на экран взвод и прогресс заново (S149)
                stylesPagerTracker.Reset();
                stylesPagerSec = 0.0;
            }

            var preGameRoot = stage == Stage.PreGame ? preGame.GestureRoot : null;
            var onPause = stage == Stage.Play && paused && countdownRemaining <= 0 && !finalShown;
            if (!gestures.Enabled || uiMode != UiMode.Game || (preGameRoot == null && !onPause))
            {
                // Вход после ритуала (S121, T110b): на экране-вопросе кивок и покачивание считаются
                // без курсора и целей; целей нет и в остальных случаях — жесты стоят
                if (gestures.Enabled && uiMode == UiMode.Game && stage == Stage.PreGame
                    && preGame.CurrentScreen == PreGameScreen.Login && preGame.HasHeadAnswer)
                {
                    gestures.Step(1.0 / 30.0, gestureDemoPose ?? NearestPoseForGestures(),
                        NoGestureTargets, shell.ActualWidth, shell.ActualHeight, null);
                }
                else
                {
                    gestures.Reset();
                }

                gestureOverlay.Clear(); // слой поверх остаётся пустым: курсора на вопросе нет (S121)
                return;
            }

            var targets = preGameRoot != null ? CollectGestureTargets(preGameRoot) : CollectPauseGestureTargets();
            var sceneSetupScreen = stage == Stage.PreGame && preGame.CurrentScreen == PreGameScreen.SceneSetup;
            var sceneCheckScreen = stage == Stage.PreGame && preGame.CurrentScreen == PreGameScreen.SceneCheck;
            var pointsStep = sceneSetupScreen && sceneSetupStage == SceneSetupStage.Points;
            var cursorHidden = pointsStep || sceneCheckScreen; // курсор спрятан: шаг показов настройки (S112, T110s2) и проверка сцены (S114, T110s3)
            var screenPlane = cursorHidden
                ? null // руку читает трекер настройки/проверки, кивок и покачивание работают
                : sceneSetupScreen
                    ? sceneSetupSolved ?? scene.Screen ?? GestureDemo.Scene // решённый экран приоритетен: точная поправка (T109t3)
                    : GestureScreenPlane();
            if (screenPlane == null)
            {
                // Плоскости нет — сцены нет (S115, T110b), шаг показов (S112, T110s2) или
                // проверка сцены (S114, T110s3): кивок и покачивание считаются, курсора и ореолов нет
                gestures.Step(1.0 / 30.0, gestureDemoPose ?? NearestPoseForGestures(),
                    targets, shell.ActualWidth, shell.ActualHeight, null);
                gestureOverlay.Clear();
                if (!cursorHidden && status.Text != GestureSceneMissingText)
                {
                    SetStatus(GestureSceneMissingText);
                }

                return;
            }


            gestures.Step(
                1.0 / 30.0, gestureDemoPose ?? NearestPoseForGestures(), targets,
                shell.ActualWidth, shell.ActualHeight, screenPlane);
            if (gestures.CursorVisible)
            {
                gestureOverlay.SetCursor(gestures.CursorX, gestures.CursorY); // курсор строго под рукой (S73)
                var selected = -1;
                for (var i = 0; i < targets.Count; i++)
                {
                    if (ReferenceEquals(targets[i].Element, gestures.ActiveElement))
                    {
                        selected = i;
                        break;
                    }
                }

                gestureOverlay.ShowHalos(targets, selected); // ореолы всех целей, выбранный горит ярче (S95)
            }
            else
            {
                gestureOverlay.Clear();
            }

            UpdateStylesEdgePager(screen); // листание у края на «Стиле», индикатор каждый тик (S149)

            // список экранов на переразбивку (specs/player/trial-gesture-targets.md, S99, T109g):
            // в регрессии окно пишет в строку состояния экраны, где зоны целей не помещаются;
            // сам слой работает по подрезанным зонам (контракт целей, раздел «Проба: слой жестов»)
            if (opts.Regress != null && gestures.CursorVisible && gestures.HaloBounds.Count > 0)
            {
                var zonesForFits = new Zone[gestures.HaloBounds.Count];
                for (var i = 0; i < zonesForFits.Length; i++)
                {
                    var halo = gestures.HaloBounds[i];
                    zonesForFits[i] = new Zone(halo.Left, halo.Top, halo.Width, halo.Height);
                }

                if (!ScreenFits(zonesForFits, shell.ActualHeight) && gestureFitsNote.Length == 0)
                {
                    gestureFitsNote = "Жесты: целей " + targets.Count.ToString(CultureInfo.InvariantCulture)
                        + ", зоны не помещаются: экран на переразбивку (S99)";
                    SetStatus(gestureFitsNote);
                }
                else if (ScreenFits(zonesForFits, shell.ActualHeight))
                {
                    gestureFitsNote = string.Empty;
                }
            }
        }

        /// <summary>
        /// «Экран помещается в сетку» (specs/player/trial-layout-gesture.md, S141, «Считалка»):
        /// целей не больше MaxTargets, и зоны основного поля проходят Fits. Зоны плашек шапки
        /// стоят у верхнего края и по «Считалке» тянутся только до 0,17 H — это обрезка краем
        /// окна, а не сжатие соседями, поэтому в проверку они не входят.
        /// </summary>
        private static bool ScreenFits(IReadOnlyList<Zone> zones, double height)
        {
            if (zones.Count > GestureTargetsMath.MaxTargets)
            {
                return false;
            }

            var mainField = new List<Zone>();
            foreach (var zone in zones)
            {
                if (zone.Y > 0.5)
                {
                    mainField.Add(zone); // зона у верхнего края обрезана им: шапка, не основное поле
                }
            }

            return GestureTargetsMath.Fits(mainField, height);
        }

        /// <summary>
        /// Листание у края на экране «Стиль» (specs/player/trial-layout-gesture.md, S149, T110y1):
        /// каждый тик обновления жестов подаёт EdgePager курсор в долях ширины игровой площади
        /// (курсор ограничен пределами −0,1..1,1 ширины — для зоны от 1,03 этого хватает), покой
        /// руки (Pointing.Still последнего кадра жестов) и доступность страниц; событие переворота
        /// зовёт тот же TurnStylesPage, что прежние кнопки. Индикатор ведётся каждый тик; на
        /// остальных экранах индикатор скрыт.
        /// </summary>
        private void UpdateStylesEdgePager(PreGameScreen? screen)
        {
            if (screen != PreGameScreen.Styles)
            {
                preGame.SetPageIndicator(false, false, 0.0, 0.0); // вне «Стиля» индикатор скрыт (S149)
                return;
            }

            if (!gestures.CursorVisible)
            {
                return; // указывающей руки нет: листание стоит, индикатор держит последний показ
            }

            stylesPagerSec += 1.0 / 30.0;
            var frame = stylesPagerTracker.Update(stylesPagerSec, gestureDemoPose ?? NearestPoseForGestures());
            var still = frame.Pointing.Hand != PointingHand.None && frame.Pointing.Still;
            var page = preGame.StylesPage;
            var pages = preGame.StylesPageCount;
            var pageEvent = stylesPager.Feed(
                stylesPagerSec,
                gestures.CursorX / Math.Max(1.0, shell.ActualWidth),
                still,
                page < pages - 1,
                page > 0);
            if (pageEvent == EdgePageEvent.Forward)
            {
                preGame.TurnStylesPage(1);
            }
            else if (pageEvent == EdgePageEvent.Backward)
            {
                preGame.TurnStylesPage(-1);
            }

            var nowPage = preGame.StylesPage;
            preGame.SetPageIndicator(nowPage < preGame.StylesPageCount - 1, nowPage > 0,
                stylesPager.ForwardProgress, stylesPager.BackwardProgress);
        }

        /// <summary>Зоны целей экрана (T110y1, пункт E): кнопки полосы (Tag «band-target») —
        /// GestureTargetsMath.BuildStrip, прочие — Build; группы между собой не расталкиваются,
        /// как в слое жестов, зоны полосы не сжимаются прежним зазором 0,10 H.</summary>
        private List<Zone> BuildScreenZones(List<GestureTarget> targets)
        {
            var zones = new Zone[targets.Count];
            var strip = new List<int>();
            var other = new List<int>();
            for (var i = 0; i < targets.Count; i++)
            {
                var itemBounds = targets[i].Bounds;
                zones[i] = new Zone(itemBounds.Left, itemBounds.Top, itemBounds.Width, itemBounds.Height);
                if ((targets[i].Element.Tag as string) == "band-target")
                {
                    strip.Add(i);
                }
                else
                {
                    other.Add(i);
                }
            }

            var stripBounds = new Zone[strip.Count];
            for (var i = 0; i < strip.Count; i++)
            {
                stripBounds[i] = zones[strip[i]];
            }

            var otherBounds = new Zone[other.Count];
            for (var i = 0; i < other.Count; i++)
            {
                otherBounds[i] = zones[other[i]];
            }

            var builtStrip = GestureTargetsMath.BuildStrip(stripBounds, shell.ActualWidth, shell.ActualHeight);
            var builtOther = GestureTargetsMath.Build(otherBounds, shell.ActualWidth, shell.ActualHeight);
            for (var i = 0; i < strip.Count; i++)
            {
                zones[strip[i]] = builtStrip[i];
            }

            for (var i = 0; i < other.Count; i++)
            {
                zones[other[i]] = builtOther[i];
            }

            return new List<Zone>(zones);
        }

        /// <summary>Цели жестов на паузе (S103, S148 trial-layout-gesture.md, T109le): открытый
        /// экран «Ракурсы эталона» — только его кнопки, открытый экран положений — только его
        /// кнопки; иначе открытое меню паузы — четыре главные кнопки по центру. Полосы HUD целей
        /// жеста не имеют (Tag «no-gesture» целиком): остаются видимыми и кликаются мышью и
        /// клавиатурой, жест с ними не работает.</summary>
        private List<GestureTarget> CollectPauseGestureTargets()
        {
            if (game.PauseViewsOpen)
            {
                return CollectGestureTargets(game.PauseViewsRoot);
            }

            if (game.PauseCameraOpen)
            {
                return CollectGestureTargets(game.PauseCameraRoot);
            }

            if (pauseMenuOpen)
            {
                return CollectGestureTargets(game.PauseMenuRoot);
            }

            return new List<GestureTarget>(); // без меню паузы целей жеста нет (S148)
        }

        /// <summary>
        /// Поза для жестов (trial-duel, S10, T107f): в игре вдвоём при двух и больше людях в кадре —
        /// тело левого места, если оно занято, иначе правого; места идут через PlayerSlots.Update
        /// на тиках меню (пауза попытки — attemptSlots, его каждый тик ведёт UpdateLiveDuo; экраны
        /// до трека — gestureMenuSlots). В кадре один человек — как сегодня. Без duo — как сегодня
        /// (двое в кадре: жесты стоят). Экран входа: жесты выключены (GestureRoot пуст). Нет сессии,
        /// кадра или человека: null.
        /// </summary>
        private ReconstructedPose? NearestPoseForGestures()
        {
            var s = session;
            var frame = s?.Latest;
            if (s == null || frame == null || frame.Users.Count == 0)
            {
                return null;
            }

            if (duo && frame.Users.Count >= 2)
            {
                var duoBodyId = GestureBodyIdForDuo(GestureDuoSlotViews());
                return duoBodyId != null && s.TryGetUser(duoBodyId.Value, out var duoPose, out _)
                    ? duoPose
                    : null;
            }

            if (frame.Users.Count != 1)
            {
                return null; // без duo и не один человек: жесты стоят, как сегодня
            }

            var userId = NearestUserId(frame, s.TrackerId);
            return userId >= 0 && s.TryGetUser(userId, out var pose, out _) ? pose : null;
        }

        /// <summary>Выбор тела для жестов при duo (trial-duel, S10, T107f): тело левого места, если
        /// оно занято, иначе тело правого; оба места пусты — null. Отдельная функция — её зовёт
        /// регрессия напрямую (проверка выбора позы, часть 4).</summary>
        private static int? GestureBodyIdForDuo(IReadOnlyList<SlotView> views)
        {
            if (views.Count == 0)
            {
                return null;
            }

            var left = views[0];
            if (left.IsOccupied)
            {
                return left.Id;
            }

            return views.Count > 1 && views[1].IsOccupied ? views[1].Id : null;
        }

        /// <summary>Места для выбора позы жестов при duo (S10, T107f): на паузе попытки — места
        /// attemptSlots (каждый тик ведёт UpdateLiveDuo, крепление попытки держится), на экранах
        /// до трека — тела кадра через gestureMenuSlots, тот же PlayerSlots.Update на тиках меню.</summary>
        private IReadOnlyList<SlotView> GestureDuoSlotViews()
        {
            if (stage == Stage.Play)
            {
                return attemptSlots.Slots;
            }

            var s = session!;
            var frame = s.Latest;
            gestureMenuSec += 1.0 / 30.0;
            return gestureMenuSlots.Update(frame != null ? CollectBodySpots(frame, s.TrackerId) : new List<BodySpot>(), gestureMenuSec);
        }

        /// <summary>Цели жестов видимого экрана: кнопки и элементы с прикреплённым действием, в границах окна (S74).</summary>
        private List<GestureTarget> CollectGestureTargets(DependencyObject root)
        {
            var list = new List<GestureTarget>();
            CollectGestureTargets(root, list);
            return list;
        }

        private void CollectGestureTargets(DependencyObject node, List<GestureTarget> list)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                if (child is FrameworkElement element && element.IsVisible
                    && (element.Tag as string) != "no-gesture"
                    && ((element is Button button && button.IsEnabled) || Gesture.GetAction(element) != null))
                {
                    try
                    {
                        var bounds = element.TransformToAncestor(shell).TransformBounds(new Rect(element.RenderSize));
                        if (bounds.Width > 0 && bounds.Height > 0)
                        {
                            list.Add(new GestureTarget(element, bounds));
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        // элемент ещё не в визуальном дереве корня: цели нет
                    }
                }

                if (child is Visual || child is Visual3D)
                {
                    CollectGestureTargets(child, list);
                }
            }
        }

        /// <summary>Ответ головой «да»/«нет» на экране-вопросе (specs/player/trial-scene.md, S121,
        /// T110b): в игровом оформлении на ступени PreGame при включённых жестах выполняет
        /// preGame.HeadAnswer; вернуло истину — действие было.</summary>
        private bool AnswerHead(bool yes)
        {
            if (uiMode != UiMode.Game || stage != Stage.PreGame || !gestures.Enabled)
            {
                return false;
            }

            var (yesAction, noAction) = preGame.HeadAnswer;
            var action = yes ? yesAction : noAction;
            if (action == null)
            {
                return false;
            }

            action();
            return true;
        }

        /// <summary>Покачивание головой: «нет, назад» (S76, редакция 2): открытый экран «Ракурсы
        /// эталона» ведёт на экран положений (S146), открытый экран положений закрывается в меню
        /// паузы без выбора (S148, T109le), пауза — в том числе с открытым меню паузы — продолжает
        /// танец (S76, S148), карточка записи ведёт в библиотеку, профиль закрывается, шаг
        /// «Отмена» обучения засчитывается. На экране-вопросе «нет» головой — запасное действие
        /// (S121, T110b).</summary>
        private void OnGestureShake()
        {
            if (uiMode == UiMode.Game && stage == Stage.PreGame && AnswerHead(false))
            {
                return; // «нет» экрана-вопроса выполнено (S121, T110b)
            }

            if (uiMode == UiMode.Game && stage == Stage.Play && game.PauseViewsOpen)
            {
                game.ClosePauseViewsToCamera(); // «нет» с «Ракурсов эталона» ведёт на «Ракурс» (S146)
                return;
            }

            if (uiMode == UiMode.Game && stage == Stage.Play && game.PauseCameraOpen)
            {
                ClosePauseCameraScreens(); // «нет» закрывает экран положений в меню паузы (S148)
                return;
            }

            if (uiMode == UiMode.Game && stage == Stage.Play && paused && !finalShown)
            {
                ResumeFromPause(); // покачивание продолжает танец; пауза позой — с откатом и отсчётом (S102, S76)
                return;
            }

            if (uiMode != UiMode.Game || stage != Stage.PreGame)
            {
                return;
            }

            if (preGame.CurrentScreen == PreGameScreen.Record)
            {
                preGame.Show(PreGameScreen.Records); // покачивание на карточке ведёт к записям стиля (S145)
            }
            else if (preGame.CurrentScreen == PreGameScreen.PreviewOffer
                || preGame.CurrentScreen == PreGameScreen.PreviewDone)
            {
                preGame.GoBack(); // «нет» с экранов показа ведёт на карточку записи, как «‹ Назад» (S106, T109zg)
            }
            else if (preGame.CurrentScreen == PreGameScreen.Views)
            {
                preGame.Show(PreGameScreen.Camera); // покачивание с «Ракурсов эталона» ведёт в основной ряд (S146, T109zc2)
            }
            else if (preGame.CurrentScreen == PreGameScreen.Camera)
            {
                preGame.CameraRowBack(); // покачивание: из ряда второго ракурса в основной, из основного на карточку (S146, T109zc2)
            }
            else if (preGame.CurrentScreen == PreGameScreen.Records)
            {
                preGame.Show(PreGameScreen.Styles); // покачивание на «Записях» ведёт к «Стилю» (T109lb)
            }
            else if (preGame.CurrentScreen == PreGameScreen.SceneSetup)
            {
                if (sceneSetupStage == SceneSetupStage.Ready)
                {
                    return; // на шаге готовности покачивание ничего не делает: игрок только что подошёл и поворачивает голову (S121, T110b)
                }

                AbandonSceneSetup(); // «нет» с полной настройки — выход без сохранения (S112, T109t3)
                preGame.Show(PreGameScreen.Menu); // покачивание = «‹ Назад» (S142)
            }
            else if (preGame.CurrentScreen == PreGameScreen.Styles
                || preGame.CurrentScreen == PreGameScreen.SceneParams // «нет» с параметров сцены ведёт в меню (S117, T109t1)
                || preGame.CurrentScreen == PreGameScreen.Scene3d // «нет» с 3D сцены ведёт в меню (S118, T109t2)
                || preGame.CurrentScreen == PreGameScreen.Stub)
            {
                preGame.Show(PreGameScreen.Menu); // покачивание = «‹ Назад» (S142)
            }
            else if (PreGameChrome.IsProfileScreen(preGame.CurrentScreen))
            {
                preGame.GoBack(); // покачивание = «‹ Назад» шапки (S142, S147, T109ld)
            }
            else if (preGame.CurrentScreen == PreGameScreen.Tutorial && tutorialOn && tutorialStep == TutorialStep.Shake)
            {
                NextTutorialStep(); // покачивание на шаге «Отмена»: обучение пройдено (S80, T78)
            }
        }

        /// <summary>Обучение открывается после входа: у текущего профиля оно не пройдено и сенсорная сессия запущена (S80).</summary>
        private bool TutorialDue()
        {
            return uiMode == UiMode.Game && stage == Stage.PreGame && session != null
                && profiles.Current is { TutorialDoneUtc: null };
        }

        /// <summary>Реальное время между тиками обучения, не больше 0.1 секунды (S80).</summary>
        private double TutorialDt()
        {
            var now = DateTime.UtcNow;
            var dt = tutorialLastTickUtc == DateTime.MinValue ? 0.0 : (now - tutorialLastTickUtc).TotalSeconds;
            tutorialLastTickUtc = now;
            return Math.Max(0.0, Math.Min(0.1, dt));
        }

        /// <summary>Реальное время между тиками сцены — быстрой проверки (S114) и полной настройки
        /// (S112, S113), не больше 0.1 секунды на тик (T109t3): удержания считаются в секундах
        /// настенных, а не в тиках таймера. По образцу TutorialDt; зовётся один раз за тик OnTick,
        /// часы «от прошлого вызова» дважды за тик звать нельзя.</summary>
        private double SceneDt()
        {
            var now = DateTime.UtcNow;
            var dt = sceneLastTickUtc == DateTime.MinValue ? 0.0 : (now - sceneLastTickUtc).TotalSeconds;
            sceneLastTickUtc = now;
            return Math.Max(0.0, Math.Min(0.1, dt));
        }

        /// <summary>Обучение жестам с первого шага (S80, T78): кнопка шапки открывает его с любого экрана до трека.</summary>
        private void OpenTutorial()
        {
            if (uiMode != UiMode.Game || stage != Stage.PreGame)
            {
                return;
            }

            tutorialOn = true;
            StartTutorialStep(TutorialStep.Point);
        }

        private void OpenTutorialFromHeader()
        {
            OpenTutorial();
        }

        /// <summary>Начало шага обучения (S80, S81): часы с нуля, жесты сброшены, показ наставника, пояснение голосом.</summary>
        private void StartTutorialStep(TutorialStep step)
        {
            tutorialStep = step;
            tutorialT = 0.0;
            tutorialPointSec = 0.0;
            tutorialStopTracker.Reset(); // счёт позы остановки начинается заново (S137, T109ze)
            tutorialStopWallSec = 0.0;
            gestures.Reset(); // на каждом шаге курсор и выбор начинаются заново (S80)
            preGame.Show(PreGameScreen.Tutorial);
            preGame.SetTutorialSpeaker(tutorialSpeaker.Enabled);
            ShowTutorialStep();
            if (opts.Regress == null && opts.ShotPath == null)
            {
                tutorialSpeaker.Speak(GestureLeader.Caption(step)); // в регрессиях и на снимках наставник молчит
            }
        }

        /// <summary>Показ текущего шага: наставник в момент часов шага (на шаге остановки — в позе
        /// остановки, S137, T109ze), силуэт человека и сдвиг головы наставника (S81).</summary>
        private void ShowTutorialStep()
        {
            var shift = GestureLeader.HeadShift(tutorialStep, tutorialT);
            var leader = tutorialStep == TutorialStep.Stop
                ? StopPoseDemo.Pose() // наставник стоит в позе остановки (S137, T109ze)
                : GestureLeader.PoseAt(tutorialStep, tutorialT);
            preGame.ShowTutorial(tutorialStep, leader, TutorialUserFrame(), shift.XM, shift.YM, tutorialT);
        }

        /// <summary>Силуэт человека в сцене обучения (S81): кадр ближайшего человека сессии; нет человека или сессии: null.</summary>
        private CanonicalFrame? TutorialUserFrame()
        {
            if (tutorialDemoFrame != null)
            {
                return tutorialDemoFrame; // регрессия шага остановки подаёт StopPoseDemo.Pose() (T109ze)
            }

            var pose = NearestPoseForGestures();
            if (pose == null)
            {
                return null;
            }

            try
            {
                return Canonicalizer.ToCanonical(pose, null, 0.85, floorYm);
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>Один шаг обучения: часы наставника, показ, зачёт шага наведения (S80, S81).</summary>
        private void StepTutorial(double dt)
        {
            if (!tutorialOn)
            {
                return;
            }

            // уход из обучения иначе, чем по шагам или «Пропустить»: обучение не отмечается (S80)
            if (uiMode != UiMode.Game || stage != Stage.PreGame || preGame.CurrentScreen != PreGameScreen.Tutorial)
            {
                tutorialOn = false;
                tutorialSpeaker.Stop();
                return;
            }

            if (tutorialFrozen)
            {
                return;
            }

            tutorialT += dt;
            ShowTutorialStep();
            if (tutorialStep == TutorialStep.Point)
            {
                // наведение засчитывается, когда курсор показан непрерывно секунду (S80)
                tutorialPointSec = gestures.CursorVisible ? tutorialPointSec + dt : 0.0;
                if (tutorialPointSec >= 1.0)
                {
                    NextTutorialStep();
                }
            }
            else if (tutorialStep == TutorialStep.Stop)
            {
                // «Остановка танца» (S137, T109ze): трекер позы с HoldSec по умолчанию (4 с,
                // T109zg) ведёт счёт по реальному времени на кадре игрока; сработал — шаг засчитан
                tutorialStopWallSec += dt;
                if (tutorialStopTracker.Update(tutorialStopWallSec, tutorialT, TutorialUserFrame())
                    == StopPoseState.Fired)
                {
                    NextTutorialStep();
                }
            }
        }

        /// <summary>Нажатие жестом (S82, редакция 2): кивок на учебной кнопке в шаге кивка засчитывает шаг.</summary>
        private void OnGestureActivated(FrameworkElement element)
        {
            if (!tutorialOn || !ReferenceEquals(element, preGame.TutorialPracticeButton))
            {
                return;
            }

            if (tutorialStep == TutorialStep.Nod)
            {
                NextTutorialStep();
            }
        }

        /// <summary>Шаг засчитан (S80): следующий; после четвёртого обучение закончено (редакция 3,
        /// S137-S138: шаги Point, Nod, Shake, Stop).</summary>
        private void NextTutorialStep()
        {
            if (tutorialStep == TutorialStep.Stop)
            {
                FinishTutorial();
                return;
            }

            // редакция 3 (S137, T109ze): четыре шага; покачивание на шаге «Отмена» открывает
            // шаг остановки танца. Прежний тернарник Point ? Nod : Shake возвращал шаг «Отмена»
            // на себя самого: четвёртый шаг был недостижим жестом, обучение не завершалось
            // (находка T109lk: покачивание засчитано, step остаётся Shake)
            StartTutorialStep(tutorialStep == TutorialStep.Point ? TutorialStep.Nod
                : tutorialStep == TutorialStep.Nod ? TutorialStep.Shake
                : TutorialStep.Stop);
        }

        /// <summary>Обучение пройдено или пропущено (S80): профиль запоминает, хранилище пишется,
        /// открывается главное меню (S138), за ним быстрая проверка сцены (S114, T110d).</summary>
        private void FinishTutorial()
        {
            if (!tutorialOn)
            {
                return;
            }

            tutorialOn = false;
            tutorialSpeaker.Stop();
            var current = profiles.Current;
            if (current != null && current.TutorialDoneUtc == null)
            {
                var done = current.WithTutorialDone(DateTime.UtcNow);
                profiles = new ProfileStoreState(
                    profiles.Profiles.Select(p => p.Id == done.Id ? done : p).ToList(), profiles.CurrentId);
                SaveProfiles();
                preGame.SetProfiles(profiles);
            }

            preGame.Show(PreGameScreen.Menu); // после обучения открывается главное меню (S140)
            OpenSceneCheckAfterLogin(); // быстрая проверка сцены доходит и до прошедших обучение (S114, T110d)
        }

        /// <summary>Кнопка звука обучения (S81): голос включается и выключается.</summary>
        private void ToggleTutorialSpeaker()
        {
            tutorialSpeaker.Enabled = !tutorialSpeaker.Enabled;
            if (!tutorialSpeaker.Enabled)
            {
                tutorialSpeaker.Stop();
            }

            preGame.SetTutorialSpeaker(tutorialSpeaker.Enabled);
        }

        /// <summary>Голос слушает в меню и на паузе (S84): экраны стиля, записей, карточки записи
        /// и профиля, экраны-вопросы входа и сцены («да» и «нет», S87) либо пауза без отсчёта
        /// и без итоговой карточки; индикатор показывает уровень и последнюю фразу.</summary>
        private void UpdateVoice()
        {
            if (voiceFrozen)
            {
                return; // часы индикатора стоят: снимок состояния остаётся как нарисован (S88)
            }

            var allowed = uiMode == UiMode.Game
                && (stage == Stage.PreGame
                    ? preGame.CurrentScreen == PreGameScreen.Records || preGame.CurrentScreen == PreGameScreen.Styles
                        || preGame.CurrentScreen == PreGameScreen.Record
                        || PreGameChrome.IsProfileScreen(preGame.CurrentScreen)
                        || preGame.HasHeadAnswer // экраны-вопросы: «да» и «нет» голосом (S84, S87, T110d)
                    : paused && countdownRemaining <= 0 && !finalShown);
            voice.SetAllowed(allowed);
            if (voice.Status == VoiceStatus.Listening)
            {
                preGame.SetVoice(VoiceStatus.Listening, voice.Level01, voice.LastPhrase);
            }

            // на паузе шапки нет: последняя фраза показывается пластиной под таблеткой «Пауза» (S88)
            game.ShowVoicePhrase(stage == Stage.Play && paused ? voice.LastPhrase : null);
        }

        /// <summary>Индикатор голоса в шапке (S86).</summary>
        private void OnVoiceStatusChanged(VoiceStatus status)
        {
            preGame.SetVoice(status, voice.Level01, voice.LastPhrase);
        }

        /// <summary>Клавиша V и кнопка микрофона: голос включается и выключается (S90).</summary>
        private void ToggleVoice()
        {
            voice.Enabled = !voice.Enabled;
        }

        /// <summary>Голосовая команда вызывает то же действие, что и кнопка текущего экрана (S87); чужая команда ничего не делает.</summary>
        private void OnVoiceCommand(VoiceCommand command)
        {
            if (uiMode != UiMode.Game)
            {
                return;
            }

            var records = stage == Stage.PreGame && preGame.CurrentScreen == PreGameScreen.Records;
            var record = stage == Stage.PreGame && preGame.CurrentScreen == PreGameScreen.Record;
            var profile = stage == Stage.PreGame && PreGameChrome.IsProfileScreen(preGame.CurrentScreen);
            var onPause = stage == Stage.Play && paused && countdownRemaining <= 0 && !finalShown;
            switch (command.Action)
            {
                case VoiceAction.Style when records:
                    preGame.SetGenre(command.GenreCode!); // стиль голосом открывает его записи (S143)
                    break;
                case VoiceAction.FilterBasic when records:
                    preGame.SetClass(false); // вкладка класса (T95, раздел 9)
                    break;
                case VoiceAction.FilterAdvanced when records:
                    preGame.SetClass(true);
                    break;
                case VoiceAction.FilterFull when records:
                    preGame.SetClass(false, true); // вкладка «Полные» (T98, раздел 12)
                    break;
                case VoiceAction.OpenType when records && command.TypeNumber != null:
                    var entry = preGame.RecordOfType(command.TypeNumber.Value);
                    if (entry != null)
                    {
                        OpenRecord(entry.Seq);
                    }

                    break;
                case VoiceAction.Profile when records:
                    OpenProfiles();
                    break;
                case VoiceAction.Start when record:
                    StartFromCard();
                    break;
                case VoiceAction.Back when record:
                    preGame.Show(PreGameScreen.Records); // «назад» голосом ведёт к записям стиля (S145)
                    break;
                case VoiceAction.SpeedDown when record: // скорость голосом только до запуска трека (S92, T93)
                    StepSpeedVoice(-1);
                    break;
                case VoiceAction.SpeedUp when record:
                    StepSpeedVoice(1);
                    break;
                case VoiceAction.SpeedNormal when record:
                    speedSlider.Value = 1.0;
                    break;
                case VoiceAction.ViewAngle when command.TypeNumber != null && (record || onPause): // ракурс голосом (S93, T108c)
                    VoiceViewAngle(command.TypeNumber.Value, onPause);
                    break;
                case VoiceAction.ViewsTwo when record || onPause: // «два ракурса» (S134, T109zc)
                    SetViewsCount(2);
                    RefreshPauseCameraScreens(); // открытый экран «Ракурсы эталона» паузы: «Второй ›» и подсветка (T109le)
                    break;
                case VoiceAction.ViewsOne when record || onPause: // «один ракурс» (S134, T109zc)
                    SetViewsCount(1);
                    RefreshPauseCameraScreens(); // открытый экран «Ракурсы эталона» паузы (T109le)
                    break;
                case VoiceAction.Back when profile:
                    preGame.GoBack(); // «назад» голосом ведёт, куда ведёт «‹ Назад» шапки (S142, S147)
                    break;
                case VoiceAction.Yes when stage == Stage.PreGame: // «да» голосом — как кивок (S87, S121, T110d)
                    AnswerHead(true);
                    break;
                case VoiceAction.No when stage == Stage.PreGame: // «нет» голосом — как покачивание (S87, S121, T110d)
                    AnswerHead(false);
                    break;
                case VoiceAction.Resume when onPause:
                    ResumeFromPause(); // «продолжить» — тот же путь, что кнопка меню паузы (S102, S103)
                    break;
                case VoiceAction.Restart when onPause:
                    RestartFromZero(viaStartGate: true); // «сначала» через ожидание позы (S104)
                    break;
                case VoiceAction.Start when onPause:
                    StartAttempt();
                    break;
                case VoiceAction.ToTracks when onPause:
                    BackToLibrary();
                    break;
            }
        }

        /// <summary>Скорость голосом на карточке записи (S92, T93): одна ступень среди ступеней
        /// GameChrome.SpeedSteps — direction −1 «медленнее» (ближайшая меньшая, не выше 0.5 — на месте),
        /// +1 «быстрее» (ближайшая большая, не меньше 2 — на месте). Значение идёт через speedSlider,
        /// как от кнопок игрового экрана.</summary>
        private void StepSpeedVoice(int direction)
        {
            const double tolerance = 0.01;
            var target = speedFactor;
            foreach (var (_, step) in GameChrome.SpeedSteps)
            {
                if (direction < 0
                    && step < speedFactor - tolerance
                    && (target == speedFactor || step > target))
                {
                    target = step; // ближайшая меньшая ступень
                }

                if (direction > 0
                    && step > speedFactor + tolerance
                    && (target == speedFactor || step < target))
                {
                    target = step; // ближайшая большая ступень
                }
            }

            if (Math.Abs(target - speedFactor) > tolerance)
            {
                speedSlider.Value = target;
            }
        }

        /// <summary>Звук фикстуры голоса (T82): данные chunk «data» файла WAV 16 кГц, моно, 16 бит.</summary>
        private static byte[] ReadWavPcm16(string path)
        {
            var file = File.ReadAllBytes(path);
            var offset = 12;
            while (offset + 8 <= file.Length)
            {
                var id = System.Text.Encoding.ASCII.GetString(file, offset, 4);
                var size = BitConverter.ToInt32(file, offset + 4);
                if (id == "data")
                {
                    var length = Math.Min(size, file.Length - offset - 8);
                    var pcm = new byte[length];
                    Array.Copy(file, offset + 8, pcm, 0, length);
                    return pcm;
                }

                offset += 8 + size + (size & 1);
            }

            throw new InvalidDataException("В файле нет звуковых данных: " + path);
        }

        /// <summary>Путь файла фикстуры голоса по основной фразе из manifest.json (T93);
        /// манифеста или записи нет — null.</summary>
        private static string? VoiceFixturePath(string phrase)
        {
            var manifestPath = RepoPath("data/voice-fixtures/manifest.json");
            if (!File.Exists(manifestPath))
            {
                return null;
            }

            using var manifest = JsonDocument.Parse(File.ReadAllBytes(manifestPath));
            foreach (var item in manifest.RootElement.EnumerateArray())
            {
                if (item.TryGetProperty("phrase", out var p) && p.GetString() == phrase
                    && item.TryGetProperty("file", out var file) && file.ValueKind == JsonValueKind.String)
                {
                    return RepoPath(Path.Combine("data", "voice-fixtures", file.GetString()!));
                }
            }

            return null;
        }

        /// <summary>Первая кнопка под корнем с таким текстом (строка, TextBlock или подпись из
        /// нескольких TextBlock через пробел — кнопки положений «Ракурса» двумя строками, S146,
        /// T109lm): регрессия и снимки жестов (T76).</summary>
        private static Button? FindButtonByText(DependencyObject root, string text)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is Button button && ButtonContentText(button) == text)
                {
                    return button;
                }

                if (child is Visual || child is Visual3D)
                {
                    var nested = FindButtonByText(child, text);
                    if (nested != null)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }

        /// <summary>Текст содержимого кнопки для поиска: строка, TextBlock или подпись из
        /// нескольких TextBlock через пробел (двухстрочные подписи положений «Ракурса», S146,
        /// T109lm); прочее содержимое (панели без текста, составные карточки) — пустая строка.</summary>
        private static string ButtonContentText(Button button)
        {
            return button.Content switch
            {
                string text => text,
                TextBlock block => block.Text,
                Panel panel => string.Join(" ", panel.Children.OfType<TextBlock>().Select(b => b.Text)),
                _ => string.Empty,
            };
        }

        /// <summary>Первое текстовое поле под корнем (поле имени редактора профиля, T109a).</summary>
        private static TextBox? FindTextBox(DependencyObject root)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is TextBox box)
                {
                    return box;
                }

                if (child is Visual || child is Visual3D)
                {
                    var nested = FindTextBox(child);
                    if (nested != null)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Экран сцены для курсора жеста (S115, S120): экран из загруженной сцены; живой запуск
        /// без настроенного экрана — экран по предположению (S120, T110d); в отладке без сенсора
        /// и в регрессиях, если у сцены нет экрана, — демо-сцена; null — плоскости нет, курсор
        /// жеста не показывается. gestureSceneSuppressed — выключатель «плоскости нет вовсе»
        /// для отладки и регрессии (T109u): прячет и демо-подмену. gesturePlaneFromScene —
        /// выключатель регрессии (S120, T110d): плоскость только из сцены (сохранённый экран,
        /// иначе экран по предположению), демо-подмены нет даже без сенсора.
        /// </summary>
        private ScreenPlane? GestureScreenPlane()
        {
            if (gestureSceneSuppressed)
            {
                return null;
            }

            if (!gesturePlaneFromScene && opts.NoSensor && (opts.Regress != null || opts.GameState != null))
            {
                // детерминированность (решение по T109li): в регрессиях и снимках состояний без
                // сенсора курсор жеста всегда по демо-сцене, не по файлу сцены — файл
                // data/preview/scene-demo.json пишут шаги T109s и T109t1, и его экран не должен
                // менять наведение демо-лучей в остальных шагах
                return GestureDemo.Scene;
            }

            if (scene.Screen != null)
            {
                return scene.Screen;
            }

            // Экран по предположению (S120, T110d): живой запуск после ритуала; включённый
            // gesturePlaneFromScene берёт плоскость из сцены и в регрессии без сенсора
            var assumed = scene.AssumedScreen();
            if (assumed != null && (gesturePlaneFromScene || (!opts.NoSensor && opts.Regress == null)))
            {
                return assumed;
            }

            // Плоскость только из сцены (S120, T110d): демо-подмены нет, курсора нет
            if (gesturePlaneFromScene)
            {
                return null;
            }

            return opts.NoSensor || opts.Regress != null ? GestureDemo.Scene : null;
        }

        /// <summary>Точка центра элемента в координатах окна (T76); позу наведения по ней строит GesturePointAt.</summary>
        private (double X, double Y) GestureAimAt(FrameworkElement element)
        {
            var bounds = element.TransformToAncestor(shell).TransformBounds(new Rect(element.RenderSize));
            return (bounds.Left + (bounds.Width / 2.0), bounds.Top + (bounds.Height / 2.0));
        }

        /// <summary>Демо-поза наведения на точку окна (S115): луч из плеча в точку экрана демо-сцены.</summary>
        private ReconstructedPose GesturePointAt(double x, double y)
        {
            return GestureDemo.PointAt(x, y, shell.ActualWidth, shell.ActualHeight);
        }

        /// <summary>
        /// Регрессия и снимки (S83): прогнать жесты демо-позой заданное число тиков по 1/30 секунды;
        /// после прогона демо-поза снимается, чтобы тики окна не вели жесты дальше.
        /// </summary>
        private void DriveGestures(ReconstructedPose? pose, int ticks)
        {
            gestureDemoPose = pose;
            for (var i = 0; i < ticks; i++)
            {
                UpdateGestures();
            }

            gestureDemoPose = null;
        }

        /// <summary>Демо-поза с головой, сдвинутой на dxM и dyM: кивок или покачивание, не отпуская наведения (T76).</summary>
        private static ReconstructedPose WithHeadShift(ReconstructedPose pose, double dxM, double dyM)
        {
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                joints.Add(joint.Name == "Head"
                    ? new ReconstructedJoint(joint.Name, joint.X + dxM, joint.Y + dyM, joint.Z, joint.Origin, joint.Confidence)
                    : joint);
            }

            return new ReconstructedPose(0, joints);
        }

        /// <summary>
        /// Снимок жеста (specs/player/trial-gesture-menu.md, редакция 2, S83): демо-человек наводит руку
        /// на кнопку с таким текстом: курсор под рукой, ореолы всех целей показаны, ореол кнопки выбран.
        /// Часы жестов останавливаются, чтобы слой не менялся до снимка.
        /// </summary>
        private void ApplyGestureShot(string buttonText)
        {
            var root = preGame.GestureRoot;
            shell.UpdateLayout();
            var button = root == null ? null : FindButtonByText(root, buttonText);
            if (button == null)
            {
                SetStatus("Снимок жеста: кнопка «" + buttonText + "» не найдена.");
                return;
            }

            var aim = GestureAimAt(button);
            DriveGestures(GesturePointAt(aim.X, aim.Y), 9);
            gesturesFrozen = true;
        }

        /// <summary>
        /// Снимок шага обучения (specs/player/trial-gesture-menu.md, S83, редакция 2; редакция 3,
        /// T109ze: добавлен tutorial-stop): шаг по имени состояния, наставник на 0.3 секунде
        /// показа, часы потом стоят.
        /// </summary>
        private void ApplyTutorialShot(string state)
        {
            var step = state == "tutorial-point" ? TutorialStep.Point
                : state == "tutorial-nod" ? TutorialStep.Nod
                : state == "tutorial-shake" ? TutorialStep.Shake
                : TutorialStep.Stop;
            var shift = GestureLeader.HeadShift(step, 0.3);
            // наставник шага остановки стоит в позе остановки, как в потоке обучения (S137, T109ze)
            var leader = step == TutorialStep.Stop ? StopPoseDemo.Pose() : GestureLeader.PoseAt(step, 0.3);
            preGame.Show(PreGameScreen.Tutorial);
            preGame.ShowTutorial(step, leader, null, shift.XM, shift.YM, 0.3);
            gesturesFrozen = true;
            tutorialFrozen = true;
        }

        /// <summary>Один шаг ритуала: человек из сенсора (или демо), отслеживатель, часы руководителя, узнавание,
        /// сцена и блок состояния (S58-S63).</summary>
        private void StepRitual(double dt)
        {
            ritualT += dt;
            ReconstructedPose? pose = null;
            SceneInfo? frameScene = null;
            var hint = string.Empty;
            var floor = ritualDemo ? 0.0 : floorYm;
            if (ritualDemo)
            {
                pose = ritualDemoStand ? RitualDemo.PoseAt(0.0) : RitualDemo.PoseAt(leaderT);
            }
            else
            {
                // нет сессии: причину называет сам экран (заголовок и кнопка «Выбрать профиль»), окно её не дублирует
                var s = session;
                if (s != null)
                {
                    var frame = s.Latest;
                    frameScene = frame?.Scene; // плоскость пола сенсора: ритуал калибрует по ней пол сцены (S111)
                    if (frame != null && frame.Users.Count > 0)
                    {
                        if (frame.Users.Count > 1)
                        {
                            hint = "В кадре двое, пусть останется один";
                        }
                        else
                        {
                            var userId = NearestUserId(frame, s.TrackerId);
                            if (userId >= 0 && s.TryGetUser(userId, out var live, out _))
                            {
                                pose = live;
                            }
                        }
                    }
                }
            }

            lastRitualState = ritual.Update(ritualT, pose, floor);
            CanonicalFrame? userFrame = null;
            if (pose != null)
            {
                try
                {
                    userFrame = Canonicalizer.ToCanonical(pose, null, 0.85, floor);
                }
                catch (Exception)
                {
                    userFrame = null;
                }
            }

            // стойка калибрует сцену (specs/player/trial-scene.md, S111, T109s): в фазе стойки и на
            // финише окно запоминает азимут корпуса (heading канонического корня) и корень; в профиль
            // по-прежнему пишутся только мерки
            if ((lastRitualState.Phase == RitualPhase.Settle || lastRitualState.Phase == RitualPhase.Done)
                && pose != null && userFrame != null)
            {
                ritualFacingRad = userFrame.HeadingRad;
                ritualRootPos = RitualRootPosition(pose);
            }

            // часы руководителя (S59, S63): идут, пока человек в кадре (фаза не Waiting);
            // человека нет дольше GraceSec — обнуляются, и счёт начнётся заново с появлением человека
            if (lastRitualState.Phase == RitualPhase.Waiting)
            {
                leaderAbsentSec += dt;
                if (leaderAbsentSec > RitualTracker.GraceSec)
                {
                    leaderT = 0;
                }
            }
            else
            {
                leaderAbsentSec = 0;
                leaderT += dt;
            }

            var (count, caption) = RitualLeader.StepAt(leaderT);
            preGame.SetRitualScene(RitualLeader.PoseAt(leaderT), userFrame, count, caption);
            if (lastRitualState.Phase == RitualPhase.Waiting && hint.Length == 0 && pose != null)
            {
                hint = LegsMissing(pose) ? "Отойдите на шаг назад" : "Войдите в кадр целиком";
            }

            if (lastRitualState.Phase == RitualPhase.TimedOut && hint.Length == 0)
            {
                hint = RitualRestartHint; // ритуал перезапустится сам (S111, T109s)
            }

            if ((lastRitualState.Phase == RitualPhase.Done || lastRitualState.Phase == RitualPhase.TimedOut) && !ritualFinished)
            {
                ritualFinished = true;
                ritualMeasures = lastRitualState.Measures;
                if (lastRitualState.Phase == RitualPhase.Done && remeasureProfileId != null)
                {
                    CalibrateSceneFromRitual(frameScene); // ритуал калибрует сцену и в перезаписи мерок (S111)
                    FinishRemeasure();
                    return;
                }

                if (lastRitualState.Phase == RitualPhase.Done)
                {
                    CalibrateSceneFromRitual(frameScene); // направление, точка игрока и пол — в сцену (S111, T109s)
                }

                // узнавание по меркам состояния: Done — медиана «в стороны», TimedOut — мерки стойки (S60, S63)
                ritualMatch = remeasureProfileId == null && lastRitualState.Measures is { IsValid: true } measures
                    ? ProfileMatcher.Match(measures, profiles.Profiles)
                    : new ProfileMatch(null, 0.0);
                // сходство больше не на экране (specs/player/trial-labels.md, S3, раздел 5): одна строка в журнал окна
                saySink?.Invoke("сходство " + ritualMatch.Similarity.ToString("0.00", CultureInfo.InvariantCulture));
                ritualDoneT = ritualT;
            }

            // приветствие узнанного держится GreetHoldSec, затем вход выполняется сам (S60); «Это я» — сразу
            if (ritualFinished && lastRitualState.Phase == RitualPhase.Done && remeasureProfileId == null
                && ritualMatch.Profile != null && ritualMatch.Similarity >= ProfileMatcher.KnownAt
                && ritualT - ritualDoneT >= GreetHoldSec)
            {
                EnterAs(ritualMatch.Profile, ritualMeasures);
                return;
            }

            // таймаут перезапускает ритуал сам через 1,5 секунды (specs/player/trial-scene.md, S111,
            // T109s): Reset и снова Waiting; кнопки «Повторить» на входе больше нет
            if (lastRitualState.Phase == RitualPhase.TimedOut && ritualT - ritualDoneT >= RitualRestartSec)
            {
                ritual.Reset();
                ritualFinished = false;
                ritualMeasures = null;
                ritualMatch = new ProfileMatch(null, 0.0);
                ritualFacingRad = double.NaN;
                ritualRootPos = null;
                leaderT = 0;
                leaderAbsentSec = 0;
                lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            }

            preGame.SetRitual(lastRitualState, ritualMatch, hint);
        }

        /// <summary>
        /// Один шаг входа вдвоём (specs/player/trial-duel.md, раздел 4, T107c): тела кадра собирает
        /// CollectBodySpots и раскладывает PlayerSlots; поза тела места идёт в свой RitualTracker,
        /// мерки и узнавание считаются для каждого отдельно. Часы руководителя общие, идут, пока
        /// есть хоть одно тело на местах. Строки «Слева/Справа», прогресс мест и кнопки ведёт
        /// PreGameChrome.SetRitualDuo.
        /// </summary>
        private void StepRitualDuo(double dt)
        {
            preGame.SetLoginDuo(true); // сцена и блок состояния переключаются на вход вдвоём
            ritualT += dt;
            var floor = ritualDemo ? 0.0 : floorYm;
            var spots = new List<BodySpot>();
            var poses = new Dictionary<int, ReconstructedPose>();
            if (ritualDemo)
            {
                // демо: два человека повторяют руководителя (тот же призрак), по одному на сторону
                var demoPose = ritualDemoStand ? RitualDemo.PoseAt(0.0) : RitualDemo.PoseAt(leaderT);
                spots.Add(new BodySpot(DuoDemoLeftId, -0.9, 2.5));
                spots.Add(new BodySpot(DuoDemoRightId, 0.9, 2.5));
                poses[DuoDemoLeftId] = demoPose;
                poses[DuoDemoRightId] = demoPose;
            }
            else
            {
                var s = session;
                var frame = s?.Latest;
                if (s != null && frame != null)
                {
                    spots = CollectBodySpots(frame, s.TrackerId);
                    foreach (var u in frame.Users)
                    {
                        if (s.TryGetUser(u.Id, out var live, out _))
                        {
                            poses[u.Id] = live;
                        }
                    }
                }
            }

            var views = loginSlots.Update(spots, ritualT);

            // часы руководителя: идут, пока есть хоть одно тело на местах. В живом входе тел нет
            // дольше GraceSec — вход вдвоём выключается (режим выберется по числу людей, T107c2);
            // в демо людей всегда двое, просто обнуляются часы
            if (!views[0].IsOccupied && !views[1].IsOccupied)
            {
                duoLeaderAbsentSec += dt;
                if (ritualDemo)
                {
                    if (duoLeaderAbsentSec > RitualTracker.GraceSec)
                    {
                        leaderT = 0;
                    }
                }
                else if (duoLeaderAbsentSec > RitualTracker.GraceSec)
                {
                    SwitchLoginMode(toDuo: false);
                    return;
                }
            }
            else
            {
                duoLeaderAbsentSec = 0;
                leaderT += dt;
            }

            for (var i = 0; i < 2; i++)
            {
                ReconstructedPose? pose = null;
                if (views[i].Id is int bodyId)
                {
                    poses.TryGetValue(bodyId, out pose);
                }

                duoRitualState[i] = duoRitual[i].Update(ritualT, pose, floor);
                if ((duoRitualState[i].Phase == RitualPhase.Done || duoRitualState[i].Phase == RitualPhase.TimedOut)
                    && !duoRitualFinished[i])
                {
                    duoRitualFinished[i] = true;
                    duoRitualMeasures[i] = duoRitualState[i].Measures;
                    duoRitualMatch[i] = ritualDemo
                        ? DemoDuoMatch(i)
                        : duoRitualState[i].Measures is { IsValid: true } measures
                            ? ProfileMatcher.Match(measures, profiles.Profiles)
                            : new ProfileMatch(null, 0.0);
                    if (duoRitualMatch[i].Profile != null && duoRitualMatch[i].Similarity >= ProfileMatcher.KnownAt)
                    {
                        // узнан: профиль закрепляется за местом сам, строка называет имя (T107c2)
                        duoSlotProfiles[i] = duoRitualMatch[i].Profile;
                    }

                    saySink?.Invoke("сходство " + (i == 0 ? "слева " : "справа ")
                        + duoRitualMatch[i].Similarity.ToString("0.00", CultureInfo.InvariantCulture));
                }
            }

            var (count, caption) = RitualLeader.StepAt(leaderT);
            preGame.SetRitualSceneDuo(
                RitualLeader.PoseAt(leaderT),
                SlotUserFrame(views[0], poses, floor),
                SlotUserFrame(views[1], poses, floor),
                count, caption);

            lastDuoViews = new[] { views[0], views[1] };
            lastDuoPoses.Clear();
            foreach (var pair in poses)
            {
                lastDuoPoses[pair.Key] = pair.Value;
            }

            lastDuoFloor = floor;
            UpdateDuoLoginPanel();
        }

        /// <summary>Блок состояния входа вдвоём (trial-duel, раздел 4, T107c): заголовок, пояснение,
        /// строки мест, кнопки мест по результату счёта и «Играть вдвоём» — только когда за обоими
        /// местами закреплены профили (T107c2). Пересчитывается и вне тика: после закрепления
        /// профиля, смены режима.</summary>
        private void UpdateDuoLoginPanel()
        {
            string heading;
            string note;
            if (!ritualDemo && session == null)
            {
                // без сенсора причину называет сам экран (как в одиночном входе)
                heading = "Сенсор не подключён";
                note = "Выберите профиль, чтобы смотреть треки без оценки. Для оценки подключите сенсор и запустите окно заново";
            }
            else
            {
                heading = "Вход вдвоём: повторяйте за призраком оба";
                note = string.Empty;
            }

            preGame.SetRitualDuo(heading, note,
                DuoLineText(0), duoRitualState[0].Progress01, DuoSlotButtonsFor(0),
                DuoLineText(1), duoRitualState[1].Progress01, DuoSlotButtonsFor(1),
                duoSlotProfiles[0] != null && duoSlotProfiles[1] != null);
        }

        /// <summary>Кнопки места по результату счёта (trial-duel, раздел 4, T107c2): до конца счёта
        /// кнопок нет; с закреплённым или узнанным профилем — «Войти одному»; предложение —
        /// «Это я» и «Выбрать профиль»; без узнавания — «Выбрать профиль» и «Новый профиль».</summary>
        private DuoSlotButtons DuoSlotButtonsFor(int side)
        {
            if (!duoRitualFinished[side])
            {
                return DuoSlotButtons.None;
            }

            if (duoSlotProfiles[side] != null)
            {
                return DuoSlotButtons.Solo;
            }

            var match = duoRitualMatch[side];
            if (match.Profile == null)
            {
                return DuoSlotButtons.Choose;
            }

            return match.Similarity >= ProfileMatcher.KnownAt ? DuoSlotButtons.Solo : DuoSlotButtons.Confirm;
        }

        /// <summary>Строка места входа вдвоём (trial-duel, раздел 4, T107c, T107c2): «Слева:/Справа:»,
        /// далее состояние счёта и результат узнавания — имя профиля (закреплённого или узнанного),
        /// «похоже, вы Имя» или просьба выбрать.</summary>
        private string DuoLineText(int side)
        {
            var prefix = side == 0 ? "Слева: " : "Справа: ";
            var state = duoRitualState[side];
            if (duoRitualFinished[side])
            {
                var pinned = duoSlotProfiles[side];
                if (pinned != null)
                {
                    return prefix + pinned.Name;
                }

                var match = duoRitualMatch[side];
                if (match.Profile == null)
                {
                    return prefix + "выберите профиль";
                }

                return match.Similarity >= ProfileMatcher.KnownAt
                    ? prefix + match.Profile.Name
                    : prefix + "похоже, вы " + match.Profile.Name;
            }

            var slot = lastDuoViews[side];
            ReconstructedPose? pose = null;
            if (slot.Id is int bodyId)
            {
                lastDuoPoses.TryGetValue(bodyId, out pose);
            }

            if (pose == null)
            {
                return prefix + "встаньте на место";
            }

            if (state.Phase == RitualPhase.Settle)
            {
                return prefix + (LegsMissing(pose) ? "отойдите на шаг назад" : "повторяйте за призраком");
            }

            if (state.Count > 0)
            {
                return prefix + "счёт " + state.Count.ToString(CultureInfo.InvariantCulture) + " из 3";
            }

            return prefix + "повторяйте за призраком";
        }

        /// <summary>Поза тела места в каноническом виде для силуэта сцены (T107c); тела нет — null.</summary>
        private CanonicalFrame? SlotUserFrame(SlotView slot, Dictionary<int, ReconstructedPose> poses, double floor)
        {
            if (!(slot.Id is int bodyId) || !poses.TryGetValue(bodyId, out var pose))
            {
                return null;
            }

            try
            {
                return Canonicalizer.ToCanonical(pose, null, 0.85, floor);
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Тела кадра для PlayerSlots (specs/player/trial-duel.md, раздел 4, T107c): единственное
        /// место окна со знаком горизонтали. X = -Topology.ScreenXSign(trackerId) * x корня — игра
        /// рисует вид от сенсора без зеркала, так что игрок, стоящий слева от напарника, если
        /// смотреть на экран, даёт X меньше; Z — расстояние корня от сенсора.
        /// </summary>
        private static List<BodySpot> CollectBodySpots(SkeletonFrame frame, string trackerId)
        {
            var rootJoint = Topology.Root(trackerId);
            var sign = Topology.ScreenXSign(trackerId);
            var spots = new List<BodySpot>(frame.Users.Count);
            foreach (var u in frame.Users)
            {
                foreach (var j in u.Joints)
                {
                    if (j.Name == rootJoint && !double.IsNaN(j.X) && !double.IsNaN(j.Z))
                    {
                        spots.Add(new BodySpot(u.Id, -sign * j.X, Math.Abs(j.Z)));
                        break;
                    }
                }
            }

            return spots;
        }

        /// <summary>Узнавание демо-входа вдвоём (T107c, T107c2): позы двух демо-людей одинаковы,
        /// мерки дали бы одно совпадение на обе стороны, поэтому слева принудительно «Аня»,
        /// справа — по варианту (duoDemoMatchKind): «Гость», без совпадения или предложение
        /// с сходством между SuggestAt и KnownAt; в живом входе ProfileMatcher работает как обычно.</summary>
        private ProfileMatch DemoDuoMatch(int side)
        {
            var name = side == 0 ? "Аня" : "Гость";
            UserProfile? profile = null;
            foreach (var p in profiles.Profiles)
            {
                if (p.Name == name)
                {
                    profile = p;
                    break;
                }
            }

            if (side == 0)
            {
                return profile != null ? new ProfileMatch(profile, 0.99) : new ProfileMatch(null, 0.0);
            }

            switch (duoDemoMatchKind)
            {
                case DuoDemoMatchKind.RightNoMatch:
                    return new ProfileMatch(null, 0.0);
                case DuoDemoMatchKind.RightSuggest:
                    return profile != null
                        ? new ProfileMatch(profile, (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0)
                        : new ProfileMatch(null, 0.0);
                default:
                    return profile != null ? new ProfileMatch(profile, 0.99) : new ProfileMatch(null, 0.0);
            }
        }

        /// <summary>«Играть вдвоём» (trial-duel, раздел 4, T107c, T107c2): показывается только когда
        /// за обоими местами закреплены профили; duo истина, оба PlayerRun получают профиль и
        /// мерки своего места, шапка называет обоих, мерки правого места дописываются версией
        /// в его профиль — текущим правый не становится (T107c3), левый игрок становится текущим
        /// в хранилище и входит как сегодня — библиотека открывается.</summary>
        private void EnterDuo()
        {
            // закрепления и мерки читаются до ResetDuoLogin: сброс входа их обнуляет
            var left = duoSlotProfiles[0];
            var leftMeasures = duoRitualMeasures[0];
            var right = duoSlotProfiles[1];
            var rightMeasures = duoRitualMeasures[1];
            duo = true;
            playersCount = 2;
            for (var i = 0; i < 2; i++)
            {
                var run = duoPlayers[i];
                run.Side = i == 0 ? PlayerSide.Left : PlayerSide.Right;
                run.ProfileId = duoSlotProfiles[i]?.Id;
                run.Name = duoSlotProfiles[i]?.Name ?? string.Empty;
                run.BodyId = loginSlots.Slots[i].Id;
                run.Measures = duoRitualMeasures[i];
                run.LegM = run.Measures is { IsValid: true } m && m.LegM > 0
                    ? m.LegM
                    : track?.LegLengthM ?? 0.0;
                // счёт и покрытие попытки: попытки ещё не было (заполняет ход попытки, T107d)
                run.Scorer = null;
                run.LastScore = null;
                run.CoverageSum = 0;
                run.CoverageCount = 0;
                run.LostSinceSec = null;
            }

            // мерки правого места дописываются версией в его профиль, как вход одного
            // (trial-duel, раздел 4, T107c3): без мерок его профиль не узнать в следующий раз;
            // текущим правый не становится, список профилей обновляется
            if (right != null && rightMeasures is { IsValid: true })
            {
                var updated = right.WithVersion(rightMeasures);
                var list = profiles.Profiles.Select(p => p.Id == updated.Id ? updated : p).ToList();
                profiles = new ProfileStoreState(list, profiles.CurrentId);
                SaveProfiles();
                preGame.SetProfiles(profiles);
            }

            ResetDuoLogin(); // часы и счёт входа — с чистого листа для возможного возврата на вход
            preGame.SetDuoHeader(true, DuoHeaderText());
            preGame.SetPlayersSwitch(true, playersCount);
            if (left != null)
            {
                EnterAs(left, leftMeasures); // левый игрок входит, как сегодня (S60, S61)
            }
            else
            {
                remeasureProfileId = null;
                preGame.Show(PreGameScreen.Menu); // после входа открывается главное меню (S140)
                ShowPreGame(true);
            }
        }

        /// <summary>«Войти одному» под именем места (trial-duel, раздел 4, T107c, T107c2): вход
        /// одного, как сегодня — закреплённый профиль места входит со своими мерками, без
        /// профиля окно открывает главное меню (S140).</summary>
        private void EnterSolo(PlayerSide side)
        {
            var i = side == PlayerSide.Left ? 0 : 1;
            // закрепление и мерки читаются до ResetDuoLogin: сброс входа их обнуляет
            var profile = duoSlotProfiles[i];
            var measures = duoRitualMeasures[i];
            duo = false;
            playersCount = 1;
            ResetDuoLogin();
            preGame.SetDuoHeader(false, string.Empty);
            preGame.SetPlayersSwitch(false, playersCount);
            if (profile != null)
            {
                EnterAs(profile, measures);
            }
            else
            {
                remeasureProfileId = null;
                preGame.Show(PreGameScreen.Menu); // после входа открывается главное меню (S140)
                ShowPreGame(true);
            }
        }

        /// <summary>«Это я» под строкой места (trial-duel, раздел 4, T107c2): предложенный
        /// профиль закрепляется за местом, кнопки сменяются на «Войти одному».</summary>
        private void AcceptDuoSlot(PlayerSide side)
        {
            var i = side == PlayerSide.Left ? 0 : 1;
            var match = duoRitualMatch[i];
            if (match.Profile == null)
            {
                return;
            }

            duoSlotProfiles[i] = match.Profile;
            UpdateDuoLoginPanel();
        }

        /// <summary>«Выбрать профиль» под строкой места (trial-duel, раздел 4, T107c2): экран
        /// профилей, как одноимённая кнопка одиночного входа; выбранный профиль закрепляется
        /// за этим местом (SelectProfile), «Назад» возвращает на вход вдвоём без изменений.</summary>
        private void OpenDuoSlotProfiles(PlayerSide side)
        {
            duoSlotChoosing = side == PlayerSide.Left ? 0 : 1;
            OpenProfiles();
        }

        /// <summary>«Новый профиль» под строкой места (trial-duel, раздел 4, T107c2): карточка
        /// нового профиля, как в одиночном входе; сохранённый профиль закрепляется за местом
        /// (CreateProfile), «Отмена» карточки и возврат — на вход вдвоём (T107c3).</summary>
        private void OpenDuoSlotNewProfile(PlayerSide side)
        {
            duoSlotCreating = side == PlayerSide.Left ? 0 : 1;
            preGame.SetLoginDuoCreateMode(true);
            preGame.OpenNewProfileScreen();
        }

        /// <summary>Выбор числа игроков на карточке записи (trial-duel, раздел 4, T107c): действует
        /// на запуск попытки — 2 попытка вдвоём (экран — T107d), 1 одиночная попытка, как сегодня.</summary>
        private void SetPlayersCount(int count)
        {
            playersCount = count == 2 ? 2 : 1;
            preGame.SetPlayersSwitch(duo, playersCount);
        }

        /// <summary>Текст плашки шапки для игры вдвоём (trial-duel, S2, T107c): «Аня и Михаил».</summary>
        private string DuoHeaderText()
        {
            var left = duoPlayers[0].Name;
            var right = duoPlayers[1].Name;
            if (left.Length == 0)
            {
                return right;
            }

            if (right.Length == 0)
            {
                return left;
            }

            return left + " и " + right;
        }

        /// <summary>Демонстрация вдвоём без сенсора (--players 2, trial-duel, S12, T107c): duo
        /// включён, игроки — «Аня» (слева) и «Гость» (справа) из DemoProfiles, без входа.</summary>
        private void StartDuoDemo()
        {
            duo = true;
            playersCount = 2;
            FillDemoPlayer(0, PlayerSide.Left, profiles.Profiles.FirstOrDefault(p => p.Name == "Аня"));
            FillDemoPlayer(1, PlayerSide.Right, profiles.Profiles.FirstOrDefault(p => p.Name == "Гость"));
            preGame.SetDuoHeader(true, DuoHeaderText());
            preGame.SetPlayersSwitch(true, playersCount);
            preGame.Show(PreGameScreen.Menu); // демо вдвоём стартует в главном меню (S140)
        }

        /// <summary>Заполнение демо-игрока пары из профиля (T107c): сторона, профиль, имя, мерки.</summary>
        private void FillDemoPlayer(int index, PlayerSide side, UserProfile? profile)
        {
            var run = duoPlayers[index];
            run.Side = side;
            run.ProfileId = profile?.Id;
            run.Name = profile?.Name ?? string.Empty;
            run.BodyId = null;
            run.Measures = profile?.Reference is { IsValid: true } m ? m : null;
            run.LegM = profile?.Reference is { IsValid: true } r && r.LegM > 0
                ? r.LegM
                : track?.LegLengthM ?? 0.0;
            run.Scorer = null;
            run.LastScore = null;
            run.CoverageSum = 0;
            run.CoverageCount = 0;
            run.LostSinceSec = null;
            run.LastFrame = null;
            run.LastComparison = null;
        }

        /// <summary>Попытка вдвоём в ходу (trial-duel, раздел 4, T107d): игра вдвоём и выбраны два игрока.</summary>
        private bool DuoAttemptOn() => duo && playersCount == 2;

        /// <summary>Тела кадра для попытки (trial-duel, раздел 4, T107d): сенсор — CollectBodySpots;
        /// без сенсора — демонстрационные тела: левое всегда (идентификатор DuoDemoLeftId, X минус
        /// 0,6 м, Z 2,5 м), правое (X плюс 0,6 м) — когда не убрано, с идентификатором
        /// duoDemoRightBodyId (S12, T107d; управляемость — T107f).</summary>
        private List<BodySpot> AttemptBodySpots()
        {
            var s = session;
            var frame = s?.Latest;
            if (!opts.NoSensor && s != null && frame != null)
            {
                return CollectBodySpots(frame, s.TrackerId);
            }

            var spots = new List<BodySpot> { new BodySpot(DuoDemoLeftId, -0.6, 2.5) };
            if (duoDemoRightBodyId != null)
            {
                spots.Add(new BodySpot(duoDemoRightBodyId.Value, 0.6, 2.5));
            }

            return spots;
        }

        /// <summary>Управление правым демонстрационным телом (trial-duel, S8/S12, T107f): null —
        /// тело убрано (место правого пустеет, подсказка «игрока не видно» через секунду), число —
        /// тело вернулось с этим идентификатором (прежним или новым). Для регрессии потери и
        /// состояния снимка game-duo-lost.</summary>
        private void SetDuoDemoRightBody(int? bodyId)
        {
            duoDemoRightBodyId = bodyId;
        }

        /// <summary>Кадр демонстрационного игрока на полу (trial-duel, раздел 4 «Демонстрация без
        /// сенсора», T107f2): копия кадра эталона, у корня высота минус поправка пола — призрак
        /// эталона в зоне опущен той же поправкой (SetGroundShift, S32); без неё демонстрационный
        /// игрок висел над полом на 0,156 длины ноги (замер регрессии duo на связке mLO5).
        /// Конструктор CanonicalFrame клонирует
        /// массивы — исходный кадр не меняется; высота корня в метрику не входит, оценка от
        /// поправки не меняется.</summary>
        private static CanonicalFrame DemoFrameOnFloor(CanonicalFrame frame, double groundShift)
        {
            return new CanonicalFrame(frame.TSec, frame.Bones, frame.BoneValid,
                frame.TorsoLeanRad, frame.TorsoTurnRad, frame.HeadTiltRad,
                frame.RootForward, frame.RootSide, frame.RootHeight - groundShift, frame.HeadingRad,
                frame.TorsoRollRad, frame.TorsoBasis);
        }

        /// <summary>Игрок, чьё тело стоит в данном месте (trial-duel, раздел 4 «Ход попытки», T107d):
        /// совпадение по BodyId из входа; не найден — null.</summary>
        private PlayerRun? FindPlayerByBody(int? bodyId)
        {
            if (bodyId == null)
            {
                return null;
            }

            foreach (var run in duoPlayers)
            {
                if (run.BodyId == bodyId.Value)
                {
                    return run;
                }
            }

            return null;
        }

        /// <summary>Второй игрок пары (trial-duel, T107d).</summary>
        private PlayerRun OtherPlayer(PlayerRun run) => ReferenceEquals(run, duoPlayers[0]) ? duoPlayers[1] : duoPlayers[0];

        /// <summary>
        /// Старт попытки вдвоём с нуля (trial-duel, раздел 4 «Ход попытки», T107d). Игроки
        /// закрепляются по местам: чьё тело (BodyId из входа) в этот момент в левом месте, тот
        /// на эту попытку левый; тела игроков в кадре не найдены и тел два — левым становится
        /// тело с меньшим X (левое место его уже выбрало); найдено одно тело — сторона по знаку
        /// X, второй игрок остаётся без тела. До конца попытки стороны и тела игроков не
        /// меняются. Каждому игроку новый TrialScorer с теми же параметрами, что у одиночной
        /// игры, пустая оценка, обнулённые накопители покрытия и личный признак «попытка в
        /// ходу», разворот взгляда заново — как RestartFromZero делает для одного.
        /// </summary>
        private void StartDuoAttempt()
        {
            var views = attemptSlots.Update(AttemptBodySpots(), ClockSeconds());
            var left = views[0];
            var right = views[1];

            var leftPlayer = duoPlayers[0];
            var rightPlayer = duoPlayers[1];
            var byLeft = FindPlayerByBody(left.Id);
            if (byLeft != null)
            {
                leftPlayer = byLeft;
                rightPlayer = OtherPlayer(byLeft);
            }
            else if (FindPlayerByBody(right.Id) is PlayerRun byRight)
            {
                // левое место никого не узнало, правое узнало: узнанный остаётся справа
                rightPlayer = byRight;
                leftPlayer = OtherPlayer(byRight);
            }

            leftPlayer.Side = PlayerSide.Left;
            leftPlayer.BodyId = left.Id;
            rightPlayer.Side = PlayerSide.Right;
            rightPlayer.BodyId = right.Id;

            foreach (var run in duoPlayers)
            {
                run.Scorer = track != null ? new TrialScorer(track, trialParams) : null;
                run.LastScore = null;
                run.LastScoredT = double.NaN;
                run.CoverageSum = 0;
                run.CoverageCount = 0;
                run.AttemptOpen = false;
                run.LostSinceSec = null;
                run.LastFrame = null;
                run.LastComparison = null;
                run.Heading.Reset(); // разворот взгляда заново, как userHeading.Reset() у одного
            }

            // оси середины зон — с начала попытки (T107e): до первого кадра игрока — корень эталона
            zoneAxisValid[0] = false;
            zoneAxisValid[1] = false;
            zoneAxisUtc = DateTime.MinValue;
        }

        /// <summary>
        /// Тик попытки вдвоём (trial-duel, раздел 4 «Ход попытки» и «Счёт», T107d): тела кадра
        /// (CollectBodySpots, без сенсора — демонстрационные) проходят через места попытки
        /// attemptSlots; поза занятого места (session.TryGetUser) идёт коду игрока этого места
        /// (StepUserBody), оценка обновляется на новый момент времени трека и не на паузе — как
        /// у одиночной игры. Пустое место: игрок не оценивается, призрак не рисуется; центральный
        /// холст ghost в игре вдвоём призрака пользователя не получает.
        /// </summary>
        private void UpdateLiveDuo(double t)
        {
            var s = session;
            var frame = s?.Latest;
            List<BodySpot> spots;
            long deviceTimeUs = 0;
            var demo = opts.NoSensor || s == null;
            if (demo)
            {
                spots = AttemptBodySpots();
            }
            else if (frame != null)
            {
                spots = CollectBodySpots(frame, s!.TrackerId);
                deviceTimeUs = frame.DeviceTimeUs;
            }
            else
            {
                spots = new List<BodySpot>(); // сенсор жив, кадра ещё нет: места пустеют
            }

            var views = attemptSlots.Update(spots, t);
            for (var i = 0; i < views.Count; i++)
            {
                var view = views[i];
                var run = PlayerBySide(view.Side);
                if (!view.IsOccupied)
                {
                    // пустое место: игрок не оценивается, призрак в зоне не рисуется (T107e);
                    // разворот взгляда начнётся заново при возврате тела (S8, T107f) — как
                    // ResetUserDisplay делает в одиночной игре; потеря — время трека первого
                    // пустого тика (LostSinceSec, T107f2), «Сначала» его обнуляет
                    run.LastFrame = null;
                    run.LastComparison = null;
                    run.Heading.Reset();
                    run.LostSinceSec ??= t;
                    continue;
                }

                run.LostSinceSec = null; // тело места в кадре: потеря закончилась (S8, T107f2)

                if (demo)
                {
                    // демонстрация (S12): левый — кадр эталона в текущий момент, правый — на 2 с
                    // раньше (T107e, контракт уточнён по T107d: при 0,3 с скорер почти догонял и
                    // разница процентов была 1-2 %), так что проценты игроков заметно различаются;
                    // кадр стоит на полу — из высоты корня вычтена поправка пола эталона (T107f2);
                    // готовые канонические кадры напрямую в код игрока
                    var ready = DemoFrameOnFloor(i == 0 ? track!.Sample(t) : track!.Sample(t - DuoDemoLagSec),
                        referenceGroundShift);
                    var comparison = StepUserBody(run, t, null, null, ready, 0, run.LegM, out var userFrame,
                        score: !previewMode); // в показе (S106, T109o2) оценка не ведётся
                    run.LastFrame = userFrame;         // результат тика — зоне игрока (trial-duel, S5, T107e)
                    run.LastComparison = comparison;
                }
                else if (s!.TryGetUser(view.Id!.Value, out var pose, out var lengths))
                {
                    var comparison = StepUserBody(run, t, pose, lengths, null, deviceTimeUs, run.LegM, out var userFrame,
                        score: !previewMode); // в показе (S106, T109o2) оценка не ведётся
                    run.LastFrame = userFrame;
                    run.LastComparison = comparison;
                }
                else
                {
                    run.LastFrame = null;
                    run.LastComparison = null;
                }
            }
        }

        /// <summary>
        /// Раскладка игрового экрана вдвоём (trial-duel, S4, T107e), на каждом тике окна: при
        /// DuoAttemptOn в игровой оформлении вместо сетки views показывается duoViews — три
        /// колонки по DuoLayout.Layout по фактическим размерам области, панели видео и сцены
        /// переносятся в центральную колонку (сцена продолжает вести следящий кадр и даёт зонам
        /// масштаб и пол, видео ложится поверх); иначе всё возвращается в views, как в одиночной
        /// игре. Разделители — по LeftDividerX и RightDividerX из DuoLayout.
        /// </summary>
        private void UpdateDuoLayout()
        {
            var on = DuoAttemptOn() && uiMode == UiMode.Game;
            game.SetDuoScreen(on); // плашка «Совпадение» шапки: вдвоём скрыта, проценты над зонами (S6, T107f)
            if (on)
            {
                if (videoPanel.Parent != duoCenter)
                {
                    views.Children.Remove(videoPanel);
                    views.Children.Remove(ghostPanel);
                    duoCenter.Children.Add(ghostPanel);  // сцена с призраком эталона (низ)
                    duoCenter.Children.Add(videoPanel);  // видео поверх, когда запись с видео
                }

                if (secondViewPanel.Parent != duoCenter)
                {
                    // второй вид в парной игре (S131, S132, T109zg): отдельным ребёнком средней
                    // колонки поверх панели видео — внутри ghostPanel его закрывает непрозрачное
                    // видео; отсюда второй вид виден и у записей с видео, и без
                    ghostPanel.Children.Remove(secondViewPanel);
                    duoCenter.Children.Add(secondViewPanel);
                }

                views.Visibility = Visibility.Collapsed;
                duoViews.Visibility = Visibility.Visible;
                videoPanel.Margin = new Thickness(0); // колонки вплотную, разделитель рисуется поверх
                ghostPanel.Margin = new Thickness(0);
                videoPanel.Visibility = videoOk ? Visibility.Visible : Visibility.Collapsed;
                ghostPanel.Visibility = Visibility.Visible;
            }
            else
            {
                if (videoPanel.Parent == duoCenter)
                {
                    duoCenter.Children.Remove(videoPanel);
                    duoCenter.Children.Remove(ghostPanel);
                    if (secondViewPanel.Parent == duoCenter)
                    {
                        duoCenter.Children.Remove(secondViewPanel);
                    }

                    views.Children.Add(videoPanel);
                    views.Children.Add(ghostPanel);
                }

                if (secondViewPanel.Parent != ghostPanel)
                {
                    // возврат в панель сцены на прежнее место — перед подложкой HUD и оверлеями
                    // отсчёта и итога, чтобы они остались поверх второго вида (T109zb, T109zg)
                    duoCenter.Children.Remove(secondViewPanel); // без ребенка Remove безвреден
                    ghostPanel.Children.Insert(Math.Max(0, ghostPanel.Children.IndexOf(hudPlate)), secondViewPanel);
                }

                duoViews.Visibility = Visibility.Collapsed;
                views.Visibility = Visibility.Visible;
                // поля панелей — как у игрового экрана одиночной игры (SetUiMode)
                var isGame = uiMode == UiMode.Game;
                videoPanel.Margin = new Thickness(isGame ? 0 : 10, 0, isGame ? 6 : 5, isGame ? 0 : 10);
                ghostPanel.Margin = new Thickness(isGame ? 6 : 5, 0, isGame ? 0 : 10, isGame ? 0 : 10);
                ApplyVideoLayout(); // колонки и видимость панелей по наличию видео
                game.SetZoneScore(0, string.Empty, false, 0);
                game.SetZoneScore(1, string.Empty, false, 0);
                zoneGhostLeft.SetUser(null, null);
                zoneGhostRight.SetUser(null, null);
            }

            if (duoViews.Visibility == Visibility.Visible && duoDividerLayer.ActualWidth > 0)
            {
                var rects = DuoLayout.Layout(duoViews.ActualWidth, duoViews.ActualHeight);
                Canvas.SetLeft(duoLeftDivider, rects.LeftDividerX);
                Canvas.SetLeft(duoRightDivider, rects.RightDividerX);
                duoLeftDivider.Height = duoDividerLayer.ActualHeight;
                duoRightDivider.Height = duoDividerLayer.ActualHeight;
            }
        }

        /// <summary>
        /// Зоны игрового экрана вдвоём (trial-duel, S5, T107e), на каждом тике окна. Каждой зоне:
        /// бледный призрак эталона (непрозрачность 0.35) и призрак игрока с краской отклонений, как
        /// в одиночной игре; линия пола — та же, что у центрального холста (сдвигается на сдвиг
        /// верха холста зоны). Вид статичный SetStaticView: ось середины выбирается так, чтобы
        /// сглаженный корень игрока оказался в середине зоны, масштаб — ZoneProjection.ZoneScale
        /// по высотам холстов зоны и центра (призрак целиком под строкой имени, T107f). Ось и
        /// масштаб считает слой вида (ZoneProjection.AxisCenterX, T107f). До первого кадра игрока
        /// ось середины — корень эталона (cx = zoneWidth/2).
        /// </summary>
        private void UpdateZones(double t)
        {
            if (!DuoAttemptOn() || track == null)
            {
                zoneGhostLeft.SetUser(null, null);
                zoneGhostRight.SetUser(null, null);
                game.SetZoneLost(0, false); // в одиночной игре подсказок зон нет (S8, T107f)
                game.SetZoneLost(1, false);
                return;
            }

            var reference = track.Sample(t);
            var scale = ghost.ScalePxPerM;     // масштаб и пол центрального холста (T107e)
            var floorScreenY = ghost.FloorScreenY;
            var refRoot = GhostCanvas.RootOf(reference, ghostLen);
            zoneGhostLeft.SetLengths(ghostLen); // пропорции зон — как у центрального призрака
            zoneGhostRight.SetLengths(ghostLen);
            zoneGhostLeft.SetReference(reference);
            zoneGhostRight.SetReference(reference);

            // шаг сглаживания осей по реальному времени между тиками (окно около секунды)
            var now = DateTime.UtcNow;
            var dt = zoneAxisUtc == DateTime.MinValue
                ? 0.0
                : Math.Min(0.2, (now - zoneAxisUtc).TotalSeconds);
            zoneAxisUtc = now;

            UpdateZoneSide(zoneGhostLeft, 0, PlayerSide.Left, refRoot, scale, floorScreenY, dt, t);
            UpdateZoneSide(zoneGhostRight, 1, PlayerSide.Right, refRoot, scale, floorScreenY, dt, t);
        }

        /// <summary>Тик одной зоны (T107e): сглаживание оси середины по кадру игрока, статичный
        /// вид и строка «имя NN%» над зоной; кадра игрока нет — призрак игрока не рисуется,
        /// ось замирает (до первого кадра — корень эталона). Ось и масштаб зоны — только через
        /// ZoneProjection слоя вида (trial-duel, Contract 2, T107f); масштаб — ZoneScale по
        /// высотам холстов зоны и центра, линия пола — центра со сдвигом. Тела игрока нет дольше
        /// секунды — подсказка «игрока не видно» по LostSinceSec игрока (S8, T107f2).</summary>
        private void UpdateZoneSide(GhostCanvas zoneGhost, int index, PlayerSide side,
            GhostVec refRoot, double scale, double floorScreenY, double dt, double t)
        {
            var zoneWidth = zoneGhost.ActualWidth;
            if (zoneWidth < 50 || double.IsNaN(scale) || double.IsInfinity(scale) || scale <= 0)
            {
                return; // зона ещё не разложилась или масштаб центра не готов
            }

            // линия пола зоны: та же линия, что у центра, минус сдвиг верха холста зоны
            // (строка «имя NN%» над холстом) относительно верха центрального холста
            var floor = floorScreenY;
            try
            {
                var zoneTop = zoneGhost.TranslatePoint(new Point(0, 0), mainArea).Y;
                var centerTop = ghost.TranslatePoint(new Point(0, 0), mainArea).Y;
                floor = floorScreenY - (zoneTop - centerTop);
            }
            catch (Exception)
            {
                // холсты ещё не в дереве: пол без сдвига, зона догонит на следующем тике
            }

            // масштаб зоны: масштаб центра, уменьшенный во столько раз, во сколько холст зоны
            // ниже холста центра, но не больше масштаба центра (S5, T107f)
            var zoneScale = ZoneProjection.ZoneScale(scale, zoneGhost.ActualHeight, ghost.ActualHeight);

            var run = PlayerBySide(side);
            if (run.LastFrame is CanonicalFrame frame)
            {
                var root = GhostCanvas.RootOf(frame, ghostLen);
                zoneAxisM[index] = zoneAxisValid[index]
                    ? zoneAxisM[index] + ((root.X - zoneAxisM[index]) * (1.0 - Math.Exp(-dt / ZoneSmoothWindowSec)))
                    : root.X;
                zoneAxisValid[index] = true;

                // центр зоны: корень игрока в середине — ось считает слой вида
                var frame2 = new ZoneFrame(scale, floor, zoneAxisM[index], root.Z, refRoot.X, refRoot.Z);
                var centerScreenX = ZoneProjection.AxisCenterX(frame2, zoneWidth);

                // краска отклонений с тем же гейтом покрытия, что в одиночной игре
                var deviation = run.LastComparison is TrialComparison comparison && CoverageOk(comparison)
                    ? comparison.BoneDeviationRad
                    : null;
                zoneGhost.SetUser(frame, deviation);
                zoneGhost.SetStaticView(zoneScale, floor, centerScreenX);
            }
            else
            {
                zoneGhost.SetUser(null, null);
                // ось середины: сглаженное положение игрока (замирает без тела), до первого
                // кадра — корень эталона, то есть середина зоны; глубины игрока нет — корень
                // эталона и по Z, множитель перспективы 1
                var frame2 = new ZoneFrame(scale, floor,
                    zoneAxisValid[index] ? zoneAxisM[index] : refRoot.X, refRoot.Z, refRoot.X, refRoot.Z);
                var centerScreenX = ZoneProjection.AxisCenterX(frame2, zoneWidth);
                zoneGhost.SetStaticView(zoneScale, floor, centerScreenX);
            }

            // подсказка «игрока не видно»: тело игрока отсутствует дольше секунды (S8, T107f2);
            // LostSinceSec — время трека первого пустого тика с начала попытки: время пустоты
            // места EmptySinceSec переживает «Сначала», по нему подсказка запаздывала
            game.SetZoneLost(index, run.LostSinceSec != null && (t - run.LostSinceSec.Value) > DuoLostHintSec);

            var score = run.LastScore;
            game.SetZoneScore(index, run.Name, score != null, score?.Running01 ?? 0);
        }

        /// <summary>Демо-хранилище для снимка record-duo (T107c): текущий — «Аня», левый игрок.</summary>
        private static ProfileStoreState DuoDemoProfiles()
        {
            var demo = DemoProfiles.Build(withDemo: false, demoCurrent: false);
            foreach (var p in demo.Profiles)
            {
                if (p.Name == "Аня")
                {
                    return new ProfileStoreState(demo.Profiles, p.Id);
                }
            }

            return demo;
        }

        /// <summary>Вход выполнен (S60, S61): мерки дописываются версией, профиль становится текущим, библиотека открывается.</summary>
        private void EnterAs(UserProfile profile, BodyMeasures? measures)
        {
            var updated = profile.WithLastUsed(DateTime.UtcNow);
            if (measures is { IsValid: true })
            {
                updated = updated.WithVersion(measures);
            }

            var list = profiles.Profiles.Select(p => p.Id == updated.Id ? updated : p).ToList();
            profiles = new ProfileStoreState(list, updated.Id);
            remeasureProfileId = null;
            ApplyProfiles(openLibrary: true);
            OpenSceneCheckAfterLogin(); // быстрая проверка сцены после входа (S114, T109s)
        }

        /// <summary>Перезапись мерок профиля (S67): версия дописывается, возврат на экран профиля.</summary>
        private void FinishRemeasure()
        {
            var id = remeasureProfileId;
            var measures = ritualMeasures;
            remeasureProfileId = null;
            if (id != null && measures is { IsValid: true })
            {
                var list = profiles.Profiles.Select(p => p.Id == id ? p.WithVersion(measures) : p).ToList();
                profiles = new ProfileStoreState(list, profiles.CurrentId);
                ApplyProfiles(openLibrary: false);
            }

            preGame.Show(PreGameScreen.Profile);
        }

        /// <summary>«Назад» на экране профиля и «Отмена» перезаписи мерок (S67): отмена возвращает на экран профиля
        /// без записи, «Назад» — на экран, откуда открыты профили (при выборе для места входа
        /// вдвоём — на вход вдвоём без изменений, T107c2); сюда же ведёт «Отмена» карточки
        /// создания профиля для места входа вдвоём (T107c3).</summary>
        private void CloseProfiles()
        {
            var cancelled = remeasureProfileId != null;
            remeasureProfileId = null;
            duoSlotChoosing = null;
            duoSlotCreating = null;
            preGame.SetLoginDuoCreateMode(false);
            preGame.Show(cancelled ? PreGameScreen.Profile : preGame.ProfileReturnScreen);
        }

        /// <summary>Длина ноги до собственной калибровки (S61): из текущего профиля, иначе из эталона.</summary>
        private double ProfileLegM()
        {
            var reference = profiles.Current?.Reference;
            return reference is { IsValid: true } && reference.LegM > 0 ? reference.LegM : track!.LegLengthM;
        }

        /// <summary>Мерки входа для профиля, созданного или выбранного из списка со входа после ритуала (S61); иначе null.</summary>
        private BodyMeasures? LoginMeasures()
        {
            return preGame.ProfileReturnScreen == PreGameScreen.Login && ritualFinished && ritualMeasures is { IsValid: true }
                ? ritualMeasures
                : null;
        }

        /// <summary>Голова на месте, а лодыжки нет: человек стоит слишком близко, ног не видно (S63).</summary>
        private static bool LegsMissing(ReconstructedPose pose)
        {
            var head = pose.Find("Head");
            var ankleLeft = pose.Find("AnkleLeft");
            var ankleRight = pose.Find("AnkleRight");
            return head != null && head.Origin != JointOrigin.Invalid
                && (ankleLeft == null || ankleRight == null
                    || ankleLeft.Origin == JointOrigin.Invalid || ankleRight.Origin == JointOrigin.Invalid);
        }

        /// <summary>
        /// Корень позы в системе сенсора, м (S111, T109s): SpineBase/Waist напрямую, иначе середина
        /// бёдер — как считает корень Canonicalizer; суставов корня нет — null.
        /// </summary>
        private static DanceLab.Core.Scene.Vec3? RitualRootPosition(ReconstructedPose pose)
        {
            foreach (var name in new[] { "SpineBase", "Waist", "root" })
            {
                var joint = pose.Find(name);
                if (joint is { Origin: not JointOrigin.Invalid })
                {
                    return new DanceLab.Core.Scene.Vec3(joint.X, joint.Y, joint.Z);
                }
            }

            var hipLeft = pose.Find("HipLeft") ?? pose.Find("LeftHip");
            var hipRight = pose.Find("HipRight") ?? pose.Find("RightHip");
            if (hipLeft is { Origin: not JointOrigin.Invalid } && hipRight is { Origin: not JointOrigin.Invalid })
            {
                return new DanceLab.Core.Scene.Vec3(
                    (hipLeft.X + hipRight.X) / 2.0,
                    (hipLeft.Y + hipRight.Y) / 2.0,
                    (hipLeft.Z + hipRight.Z) / 2.0);
            }

            return null;
        }

        /// <summary>
        /// Ритуал калибрует сцену (specs/player/trial-scene.md, S111, T109s): направление корпуса и
        /// точка игрока из стойки, пол — из плоскости пола сенсора в кадре, если она есть; запись в
        /// файл сцены этого запуска. В профиль по-прежнему пишутся только мерки.
        /// </summary>
        private void CalibrateSceneFromRitual(SceneInfo? frameScene)
        {
            var updated = scene;
            var changed = false;
            if (!double.IsNaN(ritualFacingRad) && ritualRootPos is { } start)
            {
                updated = updated.WithFacing(ritualFacingRad * 180.0 / Math.PI, start);
                changed = true;
            }

            var plane = frameScene?.FloorPlane;
            if (plane is { Length: 4 })
            {
                try
                {
                    updated = updated.WithFloor(DanceLab.Core.Scene.FloorGeometry.FromPlane(plane[0], plane[1], plane[2], plane[3]));
                    changed = true;
                }
                catch (ArgumentException)
                {
                    // вырожденная плоскость пола: высоту и наклоны не пишем
                }
            }

            if (!changed)
            {
                return;
            }

            scene = updated;
            SaveScene();
        }

        /// <summary>Пишет сцену в файл этого запуска (S110, T109s): прежняя версия сохраняется,
        /// новая становится текущей; неудача — строка в отладке, окно продолжает работать.</summary>
        private void SaveScene()
        {
            if (scenePath.Length == 0)
            {
                return;
            }

            try
            {
                var previous = SceneStore.Load(scenePath);
                var versions = new List<SceneSettings>(previous.Versions) { previous.Current };
                SceneStore.Save(scenePath, new SceneStoreState(scene, versions));
                preGame.SetScene(scene); // экран «Параметры сцены» показывает свежую сцену (S117, T109t1)
            }
            catch (Exception ex)
            {
                SayDebug("Сцена не сохранена (" + scenePath + "): " + ex.Message);
            }
        }

        /// <summary>«Сохранить» на параметрах сцены (S117, T109t1): выбранная ступень диагонали
        /// пишется в сцену и в хранилище; ступень не выбрана — кнопка ничего не меняет.</summary>
        private void ApplySceneParamsSave()
        {
            if (preGame.SelectedDiagonalStep is not { } diagonal)
            {
                return;
            }

            scene = scene.WithDiagonal(diagonal);
            SaveScene();
        }

        /// <summary>Известная сцена для снимка «Параметров сцены» (trial-scene S119, T109t1):
        /// демо-экран 65 дюймов из GestureDemo.Scene, пол 1,2 метра, ритуал дал направление 0 и
        /// точку (0; 0,95; 0), проверка 0,05 метра.</summary>
        private static SceneSettings DemoSceneParams()
        {
            var utc = DateTime.UtcNow;
            return SceneSettings.Empty
                .WithScreen(GestureDemo.Scene, utc)
                .WithFloor(new FloorInfo(1.2, 0.0, 0.0))
                .WithFacing(0.0, new DanceLab.Core.Scene.Vec3(0.0, 0.95, 0.0))
                .WithCheck(0.05, utc);
        }

        /// <summary>
        /// Быстрая проверка сцены открывается после входа с пройденным ритуалом (S114) и после
        /// обучения (T110d: прежде для профиля без пройденного обучения она не показывалась
        /// никогда). Экран сцены есть: проверка трёх точек (specs/player/trial-scene.md, S114,
        /// T109s). Экрана нет: проверка не идёт — предложение «Настроить сцену»/«Позже» с ответом
        /// головой (S114, S121, T110b). Если после входа открылось обучение, ни то ни другое его
        /// не перебивает. Без сенсорной сессии ни проверка, ни предложение не открываются (S114:
        /// проверка после ритуала, а ритуал есть только с сенсором; без сенсора нет и ожидания
        /// начальной позы, S105): EnterAs из регрессий и входа без сенсора ничего не открывает.
        /// </summary>
        private void OpenSceneCheckAfterLogin()
        {
            if (session == null || preGame.CurrentScreen != PreGameScreen.Menu)
            {
                return;
            }

            if (scene.Screen == null)
            {
                // Экрана сцены нет (S114, T110b): не оставлять игрока в меню — предложение настройки
                preGame.Show(PreGameScreen.SceneCheck);
                preGame.SetSceneCheckNoScreen(true);
                return;
            }

            StartSceneCheck();
        }

        /// <summary>Запуск быстрой проверки (S114, T109s): игрок стоит в точке ритуала, игра
        /// подсвечивает первую точку и ждёт показ остановленной рукой; «Позже» пропускает.</summary>
        private void StartSceneCheck()
        {
            preGame.SetSceneCheckNoScreen(false); // обычная проверка точками, не предложение (T110b)
            preGame.SetSceneCheckOverTolerance(false); // обычная проверка, не результат выше допуска (T110s3)
            sceneCheckActive = true;
            sceneCheckIndex = 0;
            sceneCheckClock = 0.0;
            sceneCheckTracker.Reset();
            sceneCheckAccept.Reset();
            preGame.SetSceneCheckHold(0.0);
            Array.Clear(sceneCheckErrors, 0, sceneCheckErrors.Length);
            preGame.Show(PreGameScreen.SceneCheck);
            UpdateSceneCheckUi();
        }

        /// <summary>
        /// Тик быстрой проверки (specs/player/trial-scene.md, S114, T110s3): курсор жеста на этом
        /// экране спрятан, руку читает трекер проверки из кадра жестов. Приём показа — тот же
        /// механизм, что на шаге показов полной настройки (T110s2): удержание копится, пока луч
        /// остановлен (Pointing.Still), SceneSetupRayHoldSec 4 секунды, сброс при дрейфе точки
        /// остановки больше SceneSetupHoldDriftDeg; вокруг точки растёт кольцо заполнения.
        /// Кружок стоит на макете в долях SceneCheckPoints; образец — положение кружка в системе
        /// координат курсора (u = x/ширина площади, v = 1 − y/высота). Ошибка точки —
        /// ScreenSolver.ResidualM по экрану, которым играл бы курсор (GestureScreenPlane()).
        /// После третьей точки средняя ошибка решает (FinishSceneCheck).
        /// </summary>
        private void StepSceneCheck(double dt)
        {
            if (gesturesFrozen || !sceneCheckActive || preGame.CurrentScreen != PreGameScreen.SceneCheck)
            {
                return;
            }

            var mock = preGame.SceneCheckViewRect();
            if (mock.IsEmpty || mock.Width <= 0 || mock.Height <= 0)
            {
                return; // макет ещё не размечен: кадры не идут, удержание не копится
            }

            sceneCheckClock += dt;
            var pose = gestureDemoPose ?? NearestPoseForGestures();
            var frame = sceneCheckTracker.Update(sceneCheckClock, pose);
            var pointing = frame.Pointing;
            var still = pointing.Hand != PointingHand.None && pointing.Still;
            var stopDir = still
                ? (pointing.StillWrist - pointing.StillShoulder).Normalized()
                : new DanceLab.Core.Scene.Vec3(0.0, 0.0, 1.0);
            var accepted = sceneCheckAccept.Feed(sceneCheckClock, still, stopDir);
            preGame.SetSceneCheckHold(sceneCheckAccept.Progress); // кольцо заполнения (S114, T110s3)
            if (!accepted)
            {
                return;
            }

            // образец: кружок на макете в долях SceneCheckPoints, в системе координат курсора
            // (та же площадь, в которой ходит курсор жеста, S114, T110s3)
            var (targetU, targetV) = SceneCheckPoints[sceneCheckIndex];
            var circleX = mock.Left + (targetU * mock.Width);
            var circleY = mock.Top + ((1.0 - targetV) * mock.Height);
            var aim = new ScreenAim(
                circleX / shell.ActualWidth,
                1.0 - (circleY / shell.ActualHeight),
                new AimRay(pointing.StillShoulder, (pointing.StillWrist - pointing.StillShoulder).Normalized()));
            var plane = GestureScreenPlane();
            sceneCheckErrors[sceneCheckIndex] = plane == null
                ? double.NaN
                : ScreenSolver.ResidualM(plane, aim);
            System.Media.SystemSounds.Asterisk.Play(); // сигнал приёма, как в полной настройке (T110s2)
            sceneCheckIndex++;
            if (sceneCheckIndex < SceneCheckPoints.Length)
            {
                UpdateSceneCheckUi();
                return;
            }

            FinishSceneCheck();
        }

        /// <summary>Итог быстрой проверки (S114, T110s3): средняя ошибка по ResidualM не больше
        /// SceneCheckTolM — сцена верна, результат пишется в файл сцены и открывается главное
        /// меню. Иначе — «точность ниже допуска», кнопки «Настроить сцену» и «Позже» с ответом
        /// головой (те же, что на варианте без экрана); запись проверки в файл не делается.</summary>
        private void FinishSceneCheck()
        {
            var mean = 0.0;
            foreach (var error in sceneCheckErrors)
            {
                mean += error;
            }

            mean /= sceneCheckErrors.Length;
            var passed = mean <= SceneCheckTolM;
            var result = "Средняя ошибка " + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см — "
                + (passed ? "сцена верна" : "точность ниже допуска");
            sceneCheckActive = false;
            if (passed)
            {
                preGame.SetSceneCheck(0, SceneCheckPoints.Length, result);
                scene = scene.WithCheck(mean, DateTime.UtcNow);
                SaveScene();
                preGame.Show(PreGameScreen.Menu);
                return;
            }

            // ошибка выше допуска (S114, T110s3): предложение полной настройки теми же
            // кнопками и ответом головой, что на варианте без экрана; перестройка экрана
            // стирает счётчик и результат — результат ставится следом
            preGame.SetSceneCheckOverTolerance(true);
            preGame.SetSceneCheck(0, SceneCheckPoints.Length, result);
        }

        /// <summary>«Позже» на быстрой проверке (S114, T109s): пропуск без записи, главное меню;
        /// состояние «ошибка выше допуска» сбрасывается (T110s3).</summary>
        private void SkipSceneCheck()
        {
            sceneCheckActive = false;
            preGame.SetSceneCheckOverTolerance(false);
            if (preGame.CurrentScreen == PreGameScreen.SceneCheck)
            {
                preGame.Show(PreGameScreen.Menu);
            }
        }

        /// <summary>Экран быстрой проверки: подсвеченная точка и счётчик «1 из 3» (S114, T109s).</summary>
        private void UpdateSceneCheckUi()
        {
            var (u, v) = SceneCheckPoints[sceneCheckIndex];
            preGame.SetSceneCheckPoint(u, v);
            preGame.SetSceneCheck(sceneCheckIndex + 1, SceneCheckPoints.Length, string.Empty);
        }

        // --- Полная настройка сцены (specs/player/trial-scene.md, S112, S113, T110s2). ---

        /// <summary>Подсказки шагов полной настройки (specs/player/trial-labels.md, «Экраны сцены»; S112, T110s2).</summary>
        private const string SceneSetupHintDiagonal = "Выберите диагональ телевизора";

        private const string SceneSetupHintReady = "Встаньте на своё место, лицом к телевизору";

        private const string SceneSetupHintPoints = "Покажите рукой на точку и держите, пока не заполнится кольцо";

        private const string SceneSetupHintRetry = "Не получилось, покажите на точки ещё раз";

        /// <summary>Полная настройка открыта с шага диагонали (S112, T109t2): прежняя ступень
        /// сцены или 65 подсвечена, цели — ступени и «Дальше ›»; выход без сохранения — «‹ Назад».
        /// Строка состояния зовёт ответить головой (S121, T110b); Show идёт до неё, иначе
        /// строку состояния сбросит перестройка экрана.</summary>
        private void StartSceneSetup()
        {
            sceneSetupActive = true;
            sceneSetupStage = SceneSetupStage.Diagonal;
            sceneSetupDiagonal = null;
            preGame.ResetSetupDiagonal(); // по умолчанию — ступень текущей сцены, не выбор прошлых входов
            sceneSetupAims.Clear();
            sceneSetupPassAims.Clear();
            sceneSetupPass = 1;
            sceneSetupPassesDone = 0;
            sceneSetupPoint = 0;
            sceneSetupActing = null;
            sceneSetupSolved = null;
            sceneSetupLastMeanM = double.NaN;
            sceneSetupPauseUntil = -1.0;
            sceneSetupAccept.Reset();
            sceneSetupAcceptedUntil = -1.0;
            // T110i2: новый заход настройки — трекер луча с нуля: унаследованная остановка
            // (Still) приняла бы первый показ, пока луч ещё едет к новой позе
            sceneSetupTracker.Reset();
            sceneSetupClock = 0.0;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Diagonal);
            preGame.SetSceneSetupHint(SceneSetupHintDiagonal);
            preGame.SetSceneSetupCounter(0, SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult(string.Empty);
            preGame.Show(PreGameScreen.SceneSetup);
            preGame.SetSceneSetupStatus("Кивните или нажмите «Дальше ›»");
        }

        /// <summary>«3D сцена» главного меню (S116, T109t2): экран строится по свежей сцене.</summary>
        private void OpenScene3d()
        {
            preGame.SetScene(scene);
            preGame.Show(PreGameScreen.Scene3d);
        }

        /// <summary>«Дальше ›» шага диагонали (S112, T109t2): выбранная ступень или ступень
        /// текущей сцены, иначе 65; подсказка встать на своё место.</summary>
        private void GoSceneSetupNext()
        {
            if (!sceneSetupActive || sceneSetupStage != SceneSetupStage.Diagonal)
            {
                return;
            }

            sceneSetupDiagonal = preGame.SelectedSetupDiagonalStep
                ?? StepOfCurrentSceneDiagonal();
            sceneSetupStage = SceneSetupStage.Ready;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready);
            preGame.SetSceneSetupHint(SceneSetupHintReady);
            preGame.SetSceneSetupCounter(0, SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupStatus("Кивните или нажмите «Готов», когда встанете");
        }

        /// <summary>Ступень, совпадающая с внесённой диагональю сцены; не совпала — 65 (S112).</summary>
        private double StepOfCurrentSceneDiagonal()
        {
            foreach (var step in new[] { 43.0, 50.0, 55.0, 65.0 })
            {
                if (Math.Abs(scene.DiagonalIn - step) < 0.05)
                {
                    return step;
                }
            }

            return SceneSettings.DefaultDiagonalIn;
        }

        /// <summary>«Готов» шага готовности (S112, T110s2): игрок встал на своё место; начинается
        /// первый проход показов по пяти точкам. Экран, действовавший в первом проходе, —
        /// сохранённый экран сцены, иначе экран по предположению (S120).</summary>
        private void GoSceneSetupReady()
        {
            if (!sceneSetupActive || sceneSetupStage != SceneSetupStage.Ready)
            {
                return;
            }

            sceneSetupAims.Clear();
            sceneSetupPassAims.Clear();
            sceneSetupPass = 1;
            sceneSetupPassesDone = 0;
            sceneSetupActing = scene.Screen ?? scene.AssumedScreen();
            BeginSceneSetupPoints();
        }

        /// <summary>Начало прохода показов с первой точки (S112, T110s2): подсветка, счётчик,
        /// приём показа с начала; шаг экрана — показы.</summary>
        private void BeginSceneSetupPoints()
        {
            sceneSetupStage = SceneSetupStage.Points;
            sceneSetupPoint = 0;
            sceneSetupAccept.Reset();
            sceneSetupPauseUntil = -1.0;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
            preGame.SetSceneSetupHint(SceneSetupHintPoints);
            preGame.SetSceneSetupResult(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            UpdateSceneSetupUi();
            SayDebug("Настройка сцены: шаг показы, проход "
                + sceneSetupPass.ToString(CultureInfo.InvariantCulture) + " из "
                + SceneSetupMaxPasses.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>Подсветка точки, счётчик и строка прохода (S112, T110s2).</summary>
        private void UpdateSceneSetupUi()
        {
            preGame.SetSceneSetupPoint(sceneSetupPoint);
            preGame.SetSceneSetupCounter(sceneSetupPoint + 1, SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine("Проход "
                + sceneSetupPass.ToString(CultureInfo.InvariantCulture) + " из "
                + SceneSetupMaxPasses.ToString(CultureInfo.InvariantCulture));
            preGame.SetSceneSetupStatus("Точка " + (sceneSetupPoint + 1).ToString(CultureInfo.InvariantCulture)
                + " из " + SceneSetupTargets.Length.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>«Повторить показ» (S113, T110s2): решатель не сошёлся — показы этого прохода
        /// уже сброшены, проход идёт заново с первой точки; действующий экран прежний.</summary>
        private void RestartSceneSetupShow()
        {
            if (!sceneSetupActive || sceneSetupStage != SceneSetupStage.Retry)
            {
                return;
            }

            SayDebug("Настройка сцены: показ прохода "
                + sceneSetupPass.ToString(CultureInfo.InvariantCulture) + " заново");
            BeginSceneSetupPoints();
        }

        /// <summary>«Повторить настройку» при низкой точности (S113, T110s2): все показы
        /// сбрасываются, настройка сначала — шаг готовности, диагональ остаётся выбранной.</summary>
        private void RestartSceneSetup()
        {
            if (!sceneSetupActive || sceneSetupStage != SceneSetupStage.AccuracyLow)
            {
                return;
            }

            sceneSetupAims.Clear();
            sceneSetupPassAims.Clear();
            sceneSetupPass = 1;
            sceneSetupPassesDone = 0;
            sceneSetupActing = null;
            sceneSetupSolved = null;
            sceneSetupLastMeanM = double.NaN;
            sceneSetupPauseUntil = -1.0;
            sceneSetupAccept.Reset();
            sceneSetupStage = SceneSetupStage.Ready;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready);
            preGame.SetSceneSetupHint(SceneSetupHintReady);
            preGame.SetSceneSetupCounter(0, SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult(string.Empty);
            preGame.SetSceneSetupStatus("Кивните или нажмите «Готов», когда встанете");
        }

        /// <summary>«Сохранить как есть» при низкой точности (S113, T110s2): последний экран и
        /// последнее среднее смещение пишутся в сцену, главное меню.</summary>
        private void KeepSceneSetupAsIs()
        {
            if (!sceneSetupActive || sceneSetupStage != SceneSetupStage.AccuracyLow || sceneSetupSolved == null)
            {
                return;
            }

            scene = scene.WithDiagonal(sceneSetupDiagonal ?? SceneSettings.DefaultDiagonalIn)
                .WithScreen(sceneSetupSolved, DateTime.UtcNow)
                .WithCheck(sceneSetupLastMeanM, DateTime.UtcNow);
            SaveScene();
            sceneSetupStage = SceneSetupStage.Done;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Done);
            FinishSceneSetup();
        }

        /// <summary>Тик полной настройки (S112, S113, T110s2): приём показов и пауза между
        /// проходами; на шагах диагонали и готовности делать нечего.</summary>
        private void StepSceneSetup(double dt)
        {
            if (gesturesFrozen || !sceneSetupActive || stage != Stage.PreGame
                || preGame.CurrentScreen != PreGameScreen.SceneSetup)
            {
                return;
            }

            sceneSetupClock += dt;
            if (sceneSetupAcceptedUntil > 0 && sceneSetupClock > sceneSetupAcceptedUntil
                && preGame.SceneSetupResultText == "Принято")
            {
                preGame.SetSceneSetupResult(string.Empty); // «Принято» гаснет (S112)
                sceneSetupAcceptedUntil = -1.0;
            }

            if (sceneSetupStage != SceneSetupStage.Points)
            {
                return;
            }

            if (sceneSetupPauseUntil > 0.0)
            {
                // «Поправка внесена…» держится SceneSetupPauseSec на часах настройки, затем
                // следующий проход с первой точки (S113)
                if (sceneSetupClock >= sceneSetupPauseUntil)
                {
                    sceneSetupPauseUntil = -1.0;
                    BeginSceneSetupPoints();
                }

                return;
            }

            StepSceneSetupPoints();
        }

        /// <summary>
        /// Тик шага показов (S112, T110s2): рука читается из кадра трекера настройки; правило
        /// приёма ведёт SceneSetupShowAccept — удержание копится, пока луч остановлен, показ
        /// принят через SceneSetupRayHoldSec с дрейфом не больше SceneSetupHoldDriftDeg, следующий
        /// показ ждёт сдвига руки. Принятый показ — ScreenAim с долями точки и лучом точки
        /// остановки; сигнал «Принято» (акцент и звук, 1,2 с); кольцо заполнения — по накоплению.
        /// Пять принятых показов — решатель прохода (SolveSceneSetup).
        /// </summary>
        private void StepSceneSetupPoints()
        {
            var pose = gestureDemoPose ?? NearestPoseForGestures();
            var frame = sceneSetupTracker.Update(sceneSetupClock, pose);
            var pointing = frame.Pointing;
            var still = pointing.Hand != PointingHand.None && pointing.Still;
            var stopDir = still
                ? (pointing.StillWrist - pointing.StillShoulder).Normalized()
                : new DanceLab.Core.Scene.Vec3(0.0, 0.0, 1.0);
            var accepted = sceneSetupAccept.Feed(sceneSetupClock, still, stopDir);
            preGame.SetSceneSetupHold(sceneSetupAccept.Progress); // кольцо заполнения (S112)
            if (!accepted)
            {
                return;
            }

            var (u, v) = SceneSetupTargets[sceneSetupPoint];
            var aim = new ScreenAim(u, v, new AimRay(
                pointing.StillShoulder, (pointing.StillWrist - pointing.StillShoulder).Normalized()));
            sceneSetupAims.Add(aim);
            sceneSetupPassAims.Add(aim);
            var wrist = pointing.StillWrist - pointing.StillShoulder;
            var az = Math.Atan2(wrist.X, -wrist.Z) * 180.0 / Math.PI;
            var el = Math.Atan2(wrist.Y, Math.Sqrt((wrist.X * wrist.X) + (wrist.Z * wrist.Z))) * 180.0 / Math.PI;
            SayDebug("Настройка сцены: проход " + sceneSetupPass.ToString(CultureInfo.InvariantCulture)
                + ", точка " + (sceneSetupPoint + 1).ToString(CultureInfo.InvariantCulture) + " из "
                + SceneSetupTargets.Length.ToString(CultureInfo.InvariantCulture) + " принята, направление "
                + az.ToString("0.0", CultureInfo.InvariantCulture) + " " + el.ToString("0.0", CultureInfo.InvariantCulture)
                + " градусов");
            preGame.SetSceneSetupResult("Принято");
            sceneSetupAcceptedUntil = sceneSetupClock + 1.2;
            System.Media.SystemSounds.Asterisk.Play();
            sceneSetupPoint++;
            if (sceneSetupPoint < SceneSetupTargets.Length)
            {
                UpdateSceneSetupUi();
                return;
            }

            SolveSceneSetup();
        }

        /// <summary>Проход завершён пятью показами (S113, T110s2): решатель по показам всех
        /// проходов с начальным приближением — экран, действовавший в этом проходе. Не сошёлся —
        /// «Не получилось…», показы этого прохода сбрасываются, экран прежний. Сошёлся — поправка
        /// внесена; со второго прохода среднее смещение в допуске — «Сцена настроена» с
        /// сохранением; иначе пауза и следующий проход, а после четвёртого — «Точность низка».</summary>
        private void SolveSceneSetup()
        {
            var diagonal = sceneSetupDiagonal ?? SceneSettings.DefaultDiagonalIn;
            var result = ScreenSolver.SolveByTargets(sceneSetupAims, diagonal, sceneSetupActing);
            SayDebug("Настройка сцены: проход " + sceneSetupPass.ToString(CultureInfo.InvariantCulture)
                + ", показов всего " + sceneSetupAims.Count.ToString(CultureInfo.InvariantCulture)
                + ", остаток " + result.MeanResidualM.ToString("0.000", CultureInfo.InvariantCulture)
                + " м, решатель " + (result.Ok ? "сошёлся" : "не сошёлся"));
            if (!result.Ok || result.Plane == null)
            {
                // показы этого прохода не считаются (S113): предыдущие проходы остаются
                sceneSetupAims.RemoveRange(sceneSetupAims.Count - sceneSetupPassAims.Count, sceneSetupPassAims.Count);
                sceneSetupPassAims.Clear();
                sceneSetupStage = SceneSetupStage.Retry;
                preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Retry);
                preGame.SetSceneSetupHint(SceneSetupHintRetry);
                preGame.SetSceneSetupCounter(0, SceneSetupTargets.Length);
                preGame.SetSceneSetupPassLine(string.Empty);
                preGame.SetSceneSetupHold(0.0);
                preGame.SetSceneSetupResult(string.Empty);
                preGame.SetSceneSetupStatus("Кивните: показать точки ещё раз\nОтклонение "
                    + (result.MeanResidualM * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см");
                return;
            }

            sceneSetupSolved = result.Plane;
            sceneSetupPassesDone++;
            var mean = 0.0;
            foreach (var aim in sceneSetupPassAims)
            {
                mean += ScreenSolver.ResidualM(result.Plane, aim);
            }

            mean /= Math.Max(1, sceneSetupPassAims.Count);
            sceneSetupLastMeanM = mean;
            sceneSetupActing = result.Plane; // поправка внесена: новый экран действует дальше (S113)
            SayDebug("Настройка сцены: проход " + sceneSetupPass.ToString(CultureInfo.InvariantCulture)
                + ", среднее смещение " + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см");
            if (sceneSetupPassesDone >= 2 && mean <= SceneCheckTolM)
            {
                scene = scene.WithDiagonal(diagonal)
                    .WithScreen(result.Plane, DateTime.UtcNow)
                    .WithCheck(mean, DateTime.UtcNow);
                SaveScene();
                preGame.SetSceneSetupResult("Сцена настроена");
                sceneSetupStage = SceneSetupStage.Done;
                preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Done);
                FinishSceneSetup();
                return;
            }

            if (sceneSetupPassesDone < SceneSetupMaxPasses)
            {
                preGame.SetSceneSetupResult("Поправка внесена. Среднее смещение "
                    + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см");
                sceneSetupPass++;
                sceneSetupPauseUntil = sceneSetupClock + SceneSetupPauseSec;
                return;
            }

            sceneSetupStage = SceneSetupStage.AccuracyLow;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.AccuracyLow);
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult("Точность низка ("
                + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см)");
            preGame.SetSceneSetupStatus("Кивните: повторить настройку\nПокачайте головой: сохранить как есть");
        }

        /// <summary>Полная настройка закончена (успех или выход): экран закрывается, главное меню.</summary>
        private void FinishSceneSetup()
        {
            sceneSetupActive = false;
            sceneSetupPauseUntil = -1.0;
            sceneSetupAccept.Reset();
            if (preGame.CurrentScreen == PreGameScreen.SceneSetup)
            {
                preGame.Show(PreGameScreen.Menu);
            }
        }

        /// <summary>Выход с полной настройки без сохранения (T109t3): флаг вниз, приём показа
        /// и пауза сброшены. Ничего не решает и в меню не ведёт — ведёт тот, кто зовёт
        /// («нет» головой; «‹ Назад» шапки — через хук OnPreGameScreenShown).</summary>
        private void AbandonSceneSetup()
        {
            sceneSetupActive = false;
            sceneSetupPauseUntil = -1.0;
            sceneSetupAccept.Reset();
        }

        /// <summary>3D сцена (S118, T109t2): живых людей из кадра холст получает на каждом тике,
        /// пока экран показан; сцена (телевизор, сенсоры, пол, игрок) уже стоит через RebuildScene3d.</summary>
        private void UpdateScene3d()
        {
            if (stage != Stage.PreGame || preGame.CurrentScreen != PreGameScreen.Scene3d)
            {
                return;
            }

            var s = session;
            var users = new List<(int id, ReconstructedPose pose)>();
            var frame = s?.Latest;
            if (s != null && frame != null)
            {
                foreach (var u in frame.Users)
                {
                    if (s.TryGetUser(u.Id, out var pose, out _))
                    {
                        users.Add((u.Id, pose));
                    }
                }
            }

            preGame.Scene3dCanvas.TrackerId = s?.TrackerId ?? Topology.Kinect;
            preGame.Scene3dCanvas.SetUsers(users);
        }

        /// <summary>
        /// Переключение оформления (S50, S51). В «Игре» скрыты панели отладки и подложка HUD, показаны полосы HUD,
        /// у панелей видео и сцены поля игрового экрана, кольцо камер перенесено в меню ракурса,
        /// подписи сцены отключены, открыта только «Проба». Заголовок трека, ракурс и подписи кольца
        /// ставятся в форму текущего оформления (specs/player/trial-labels.md, раздел 3).
        /// В «Отладке» всё возвращается. Видео, сенсор и состояние
        /// воспроизведения не трогаются; следящий кадр и кадр сцены сбрасываются под новые размеры панелей.
        /// Скругление маской не применяется: видео MediaElement аппаратное и маску не уважает.
        /// </summary>
        private void SetUiMode(UiMode ui)
        {
            if (ui == uiMode)
            {
                return;
            }

            uiMode = ui;
            var isGame = ui == UiMode.Game;
            if (!isGame)
            {
                // экраны до трека существуют только в игровом оформлении (S69, T68); ступень не меняется —
                // возврат в игру открывает ту же ступень (specs/player/trial-pre-game.md, S69, T70)
                preGame.Root.Visibility = Visibility.Collapsed;
                playRoot.Visibility = Visibility.Visible;
            }
            else
            {
                ApplyStage();
            }

            if (isGame && mode == AppMode.Scene)
            {
                modeBox.SelectedIndex = 0; // игровое оформление только в «Пробе» (S16)
            }

            var on = isGame ? Visibility.Visible : Visibility.Collapsed;
            var off = isGame ? Visibility.Collapsed : Visibility.Visible;
            bars.Visibility = off;
            game.Top.Visibility = on;
            game.UpdateBottomVisibility(isGame); // нижняя полоса по одному правилу: видна в игре без меню паузы (T110y1b)
            game.Overlay.Visibility = on;
            hudPlate.Visibility = off;
            ghost.ShowLabels = !isGame;
            views.Margin = new Thickness(isGame ? 16 : 0, isGame ? 8 : 0, isGame ? 16 : 0, isGame ? 8 : 0);
            duoViews.Margin = views.Margin; // сетка вдвоём живёт в той же области, что views (T107e)
            videoPanel.Margin = new Thickness(isGame ? 0 : 10, 0, isGame ? 6 : 5, isGame ? 0 : 10);
            ghostPanel.Margin = new Thickness(isGame ? 6 : 5, 0, isGame ? 0 : 10, isGame ? 0 : 10);
            Background = isGame ? GameStyle.StageBrush() : new SolidColorBrush(Color.FromRgb(0x10, 0x11, 0x14));
            // кольцо камер осталось в отладочном оформлении (T109le): в игре ракурс меняют
            // экраны крупных кнопок меню паузы и кнопки «◉» (S148)
            ClosePauseCameraScreens();
            if (!isGame)
            {
                game.HideAllOverlays();
            }

            game.SetTrack(GameTrackTitle(opts.Seq, isGame, TitleEntry(opts.Seq))); // заголовок и ракурс в двух формах (specs/player/trial-labels.md, раздел 3)
            game.SetCamera(currentCamera ?? "c01", isGame);
            foreach (var b in ringButtons)
            {
                b.Content = AngleButtonLabel((string)b.Tag); // подписи кольца ракурсов по оформлению
            }

            game.SetSpeed(speedFactor);
            UpdateCardViewCamera(); // подпись ракурса карточки в двух формах (specs/player/trial-labels.md, раздел 1, T108c)
            game.SetZoom(Math.Round(zoomSlider.Value, 1));
            UpdatePlayButton();
            follower?.Reset(Math.Round(zoomSlider.Value, 1));
            ghost.ResetFrame();
            SetStatus(isGame ? "Игровое оформление: F4 или шестерёнка возвращают отладку." : "Режим пробы: " + opts.Seq + ".");
        }

        // --- Диагностика «Сначала» (T106h): только в режиме регрессии (--regress ...), в обычной
        // игре окно ничего не печатает. Строки копятся в буфер, регрессия сливает их в свой лог. ---
        private bool RestartDiagActive => opts.Regress != null && restartDiagClock.IsRunning
            && restartDiagClock.Elapsed.TotalSeconds <= 2.0;

        /// <summary>Строка таймлайна после «Сначала»: время от нажатия и событие-источник.
        /// Значения передаёт вызывающий код — метод сам не читает media.Position и
        /// speedMedia.Position: лишнее чтение в паузе переоткрытия меняет гонку (T106h).</summary>
        private void RestartDiag(string who, string extra)
        {
            if (!RestartDiagActive)
            {
                return;
            }

            restartDiagLines.Add("диаг R#" + restartDiagRun.ToString(CultureInfo.InvariantCulture)
                + " dt=" + restartDiagClock.Elapsed.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture)
                + " " + who
                + (extra.Length > 0 ? " " + extra : string.Empty));
        }

        /// <summary>
        /// Мастер-часы (S1): позиция носителя — видео или музыки (specs/player/trial-sound.md, раздел 2);
        /// при переключении ракурса (S19) позиция держится на последнем значении, чтобы призраки не
        /// прыгали на ноль, пока MediaElement перезагружает файл. После конца файла музыки (S4, T98c,
        /// раздел 3) — время конца файла плюс резервные часы, пущенные в этот момент с текущей
        /// скоростью; пауза их останавливает, продолжение пускает, смена скорости действует.
        /// </summary>
        private double ClockSeconds()
        {
            if (startGate)
            {
                // Ожидание начальной позы (S104, T109zg): часы трека стоят на нуле при любом
                // носителе — видео и музыка стоят на нуле сами, резервные часы маскируются,
                // чтобы призрак не танцевал, пока игрок встаёт в позу первого движения
                return 0;
            }

            if (!mediaOk)
            {
                return fallbackClock.TotalSeconds;
            }

            if (switchingCamera)
            {
                return lastVideoSeconds;
            }

            if (musicEnded)
            {
                return musicEndSeconds + musicTailClock.TotalSeconds;
            }

            lastVideoSeconds = media.Position.TotalSeconds;
            return lastVideoSeconds;
        }

        /// <summary>Защита часов трека после «Сначала» у записи с музыкой (T106h): после
        /// переоткрытия на ступени не 1 носитель в первые доли секунды уводит позицию вперёд
        /// (скорость звукового тракта — обратная ступени, пока не применится SpeedRatio),
        /// часы прыгают к 0.5-0.8 с и все потребители времени трека — второй элемент, призрак,
        /// HUD — прыгают вместе с ними. В окне 2 с после «Сначала» позиция, опережающая линию
        /// «время с нуля часов × ступень» больше допуска 0.12 с, возвращается на линию.
        /// Отставание (мёртвое время до хода часов, ступень 2) не трогается: часы сами
        /// догоняют линию, когда носитель начинает играть. У видео путь Stop+Play стабилен —
        /// защита не нужна и не включается.</summary>
        private void GuardRestartClock()
        {
            if (!mediaOk || videoOk || switchingCamera || musicEnded)
            {
                return;
            }

            var sinceRestart = (DateTime.UtcNow - restartClockGuardUtc).TotalSeconds;
            if (sinceRestart < 0 || sinceRestart > 2.0)
            {
                return;
            }

            var pos = media.Position.TotalSeconds;
            if (restartClockStartUtc == DateTime.MinValue)
            {
                // часы ещё не пошли с нуля: запомнить момент первого хода (молчание до этого — норма)
                if (pos > 0.001)
                {
                    restartClockStartUtc = DateTime.UtcNow;
                }

                return;
            }

            var bound = (DateTime.UtcNow - restartClockStartUtc).TotalSeconds * Math.Abs(speedFactor) + 0.12;
            if (pos > bound)
            {
                var wasPos = pos;
                media.Position = TimeSpan.FromSeconds(bound - 0.12); // на линию: скачок переоткрытия
                restartClockFixes++;
                RestartDiag("защита-часов", "clock_было=" + wasPos.ToString("0.000", CultureInfo.InvariantCulture)
                    + " clock_стало=" + (bound - 0.12).ToString("0.000", CultureInfo.InvariantCulture)
                    + " от_нуля=" + (DateTime.UtcNow - restartClockStartUtc).TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture));
            }
        }

        // --- Поза остановки (specs/player/trial-dance-flow.md, S101-S103) ---

        /// <summary>
        /// Тик распознавания позы остановки (S101): пока трек идёт (не пауза, не отсчёт, не итоговая
        /// карточка), каждый тик кормит StopPoseTracker кадром игрока — тем же каноническим кадром,
        /// что идёт в оценку (UserBody.LastFrame из StepUserBody); реальное время тика копится здесь
        /// (удержание не зависит от скорости трека). В игре вдвоём по трекеру на игрока, срабатывание
        /// любого ставит паузу. На отрезках, где позу держит сам эталон (интервалы StopPoseSearch.Find,
        /// пересчитываются при загрузке записи и смене скорости, контракт «Замер по каталогу»), Update
        /// не зовётся: игрок, верно повторяющий эталон, не прерывает танец. Вне идущего трека
        /// распознавание стоит и трекеры сбрасываются: пауза, отсчёт и итог позу не держат.
        /// </summary>
        private void UpdateStopPoseTick(double t)
        {
            var now = DateTime.UtcNow;
            var dt = stopPoseLastTickUtc == DateTime.MinValue ? 0.0 : (now - stopPoseLastTickUtc).TotalSeconds;
            stopPoseLastTickUtc = now;
            stopPoseWallSec += Math.Max(0.0, Math.Min(0.1, dt)); // как TutorialDt: тик не больше 0,1 с

            if (track == null || paused || countdownRemaining > 0 || finalShown)
            {
                ResetStopPoseTrackers(); // поза ничего не делает вне идущего трека (S101)
                return;
            }

            if (InReferenceStopPose(t))
            {
                ResetStopPoseTrackers(); // позу держит сам эталон: распознавание на отрезке не работает
                return;
            }

            var demo = stopPoseDemoFrame;
            var duoAttempt = DuoAttemptOn();
            if (duoAttempt)
            {
                for (var i = 0; i < stopPoseTrackers.Length && i < duoPlayers.Length; i++)
                {
                    if (stopPoseTrackers[i].Update(stopPoseWallSec, t, demo ?? duoPlayers[i].LastFrame) == StopPoseState.Fired)
                    {
                        FireStopPose(i); // срабатывание любого игрока ставит паузу (S101)
                        return;
                    }
                }
            }
            else if (stopPoseTrackers[0].Update(stopPoseWallSec, t, demo ?? soloBody.LastFrame) == StopPoseState.Fired)
            {
                FireStopPose(0);
            }

            // Индикатор позы остановки (S107, trial-dance-flow.md, T110p): хотя бы один трекер
            // в Holding — плашка с числом секунд; в игре вдвоём число — у игрока с наибольшим
            // HeldSec. Состояние и число берутся у трекера, здесь не пересчитываются.
            var leader = stopPoseTrackers[0];
            if (duoAttempt)
            {
                for (var i = 1; i < stopPoseTrackers.Length && i < duoPlayers.Length; i++)
                {
                    if (stopPoseTrackers[i].HeldSec > leader.HeldSec)
                    {
                        leader = stopPoseTrackers[i];
                    }
                }
            }

            if (leader.State == StopPoseState.Holding)
            {
                game.SetStopPoseHold(true, GameChrome.StopPoseSecondsLeft(leader.HeldSec, new StopPoseParams().HoldSec));
            }
            else
            {
                game.SetStopPoseHold(false, 0);
            }
        }

        /// <summary>Срабатывание позы остановки (S101, S102): часы трека на начало позы запоминаются
        /// в отметку отката, трек ставится на паузу с меню паузы тем же путём, что клавиша и кнопка.</summary>
        private void FireStopPose(int playerIndex)
        {
            if (previewMode)
            {
                EndPreview(done: false, sec: ClockSeconds()); // поза остановки останавливает показ (S106, T109o2)
                return;
            }

            var tracker = stopPoseTrackers[playerIndex];
            stopPoseStartClock = double.IsNaN(tracker.HoldStartTrackSec) ? ClockSeconds() : tracker.HoldStartTrackSec;
            stopPoseRollback = true;
            ResetStopPoseTrackers(); // Fired держится до Reset: пауза уже поставлена, удержание начинается заново
            RestartDiag("поза-остановки", "clock=" + Pos() + "s начало_позы="
                + stopPoseStartClock.ToString("0.000", CultureInfo.InvariantCulture));
            TogglePlay(fromStopPose: true);
        }

        /// <summary>Сброс всех трекеров позы остановки: удержание и срабатывание начинаются заново.
        /// Индикатор позы прячется тем же сбросом: пауза, отсчёт, итоговая карточка, ожидание
        /// начальной позы, показ, срабатывание и загрузка записи зовут этот сброс (S107, T110p).</summary>
        private void ResetStopPoseTrackers()
        {
            for (var i = 0; i < stopPoseTrackers.Length; i++)
            {
                stopPoseTrackers[i].Reset();
            }

            game.SetStopPoseHold(false, 0);
        }

        /// <summary>Интервалы эталона, где позу остановки держит сам танцор записи: считаются при
        /// загрузке записи и при смене скорости (контракт «Замер по каталогу»); порог удержания
        /// масштабируется скоростью внутри Find.</summary>
        private void RecomputeStopPoseIntervals()
        {
            stopPoseIntervals = track == null
                ? Array.Empty<(double FromSec, double ToSec)>()
                : StopPoseSearch.Find(track, new StopPoseParams(), speedFactor);
        }

        /// <summary>Часы трека внутри эталонного интервала позы: распознавание на отрезке не работает.</summary>
        private bool InReferenceStopPose(double t)
        {
            for (var i = 0; i < stopPoseIntervals.Count; i++)
            {
                if (t >= stopPoseIntervals[i].FromSec && t <= stopPoseIntervals[i].ToSec)
                {
                    return true;
                }
            }

            return false;
        }

        // --- Ожидание начальной позы (specs/player/trial-dance-flow.md, S104-S105, T109n) ---

        /// <summary>Ожидание начальной позы включается, когда есть сенсорная сессия; синтетический
        /// кадр startGateDemoFrame — суррогат сенсора для регрессии и снимков (как
        /// stopPoseDemoFrame), startGateSessionDemo — суррогат сессии без человека в кадре
        /// (регрессия ui: ожидание открыто, подсказка «Войдите в кадр целиком», T109zg).</summary>
        private bool StartGateWanted() => session != null || startGateSessionDemo || startGateDemoFrame != null;

        /// <summary>Удержание «встал» начинается заново у каждого игрока.</summary>
        private void ResetStartGateHold()
        {
            for (var i = 0; i < startGateReadySince.Length; i++)
            {
                startGateReadySince[i] = null;
            }
        }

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

        /// <summary>Что не совпадает у кадра игрока с начальной позой (S105): конечности, у которых
        /// хоть одна кость отклоняется больше мёртвой зоны, не больше трёх имён, в порядке словаря.</summary>
        private List<string> StartGateMismatchedLimbs(TrialComparison comparison)
        {
            var names = new List<string>();
            foreach (var (name, bones) in StartGateLimbs)
            {
                foreach (var bone in bones)
                {
                    if (comparison.BoneDeviationRad[bone] > trialParams.DeadZone)
                    {
                        names.Add(name);
                        break;
                    }
                }

                if (names.Count >= 3)
                {
                    break;
                }
            }

            return names;
        }

        /// <summary>
        /// Тик ожидания начальной позы (S104-S105): на каждом тике окно сравнивает кадр каждого
        /// игрока (UserBody.LastFrame из UpdateLive; без сенсора — синтетический кадр
        /// startGateDemoFrame) с позой track.Sample(0). «Встал»: MeanDeviationRad не больше
        /// мёртвой зоны TrialParams.DeadZone и покрытие не меньше минимума (CoverageOk),
        /// непрерывно не меньше StartGateHoldSec (4 секунды, правило удержаний, T110v), у
        /// каждого игрока; тогда ожидание закрывается и идёт обычный отсчёт попытки (по его
        /// конце RestartFromZero пускает трек с нуля). Человека нет в кадре — надпись «Войдите
        /// в кадр целиком»; иначе — имена конечностей с отклонением больше мёртвой зоны, не
        /// больше трёх. Полосу удержания ведёт SetStartGateProgress: доля — время, которое
        /// условие держится, к StartGateHoldSec. Экран ожидания рисует GameChrome (надпись,
        /// подсказка, полоса), целей жеста он не создаёт.
        /// </summary>
        private void UpdateStartGateTick()
        {
            if (!startGate || track == null)
            {
                return;
            }

            var start = track.Sample(0);
            var now = DateTime.UtcNow;
            var demo = startGateDemoFrame;
            var hints = new List<string>();
            var allReady = true;
            if (DuoAttemptOn())
            {
                for (var i = 0; i < duoPlayers.Length; i++)
                {
                    allReady &= StartGatePlayerReady(demo ?? duoPlayers[i].LastFrame, start, now, i, duoPlayers[i].Name, hints);
                }
            }
            else
            {
                allReady = StartGatePlayerReady(demo ?? soloBody.LastFrame, start, now, 0, null, hints);
            }

            game.SetStartGateHint(string.Join(Environment.NewLine, hints));
            game.ShowStartGate(true); // надпись и подсказка живут, пока идёт ожидание
            if (!allReady)
            {
                game.SetStartGateProgress(0); // условие пропало: заполнения нет (T110v)
                return;
            }

            // условие держится у всех: отсчитываем от самого позднего начала удержания
            var heldSec = (now - startGateReadySince.Where(s => s.HasValue).Max()!.Value).TotalSeconds;
            game.SetStartGateProgress(heldSec / StartGateHoldSec); // доля удержания, предел 0..1 ставит GameChrome (T110v)
            if (heldSec >= StartGateHoldSec)
            {
                startGate = false; // условие выполнено: обычный отсчёт попытки (S104), по его конце RestartFromZero
                game.ShowStartGate(false);
                ResetStartGateHold();
                if (!mediaOk)
                {
                    fallbackClock.Restart(); // часы резерва снова с нуля: отсчёт после ожидания без скачка времени (T109zg)
                }

                RestartAttemptCountdown();
            }
        }

        /// <summary>Сколько реального времени поза должна держаться непрерывно, чтобы засчитаться
        /// (S104; правило удержаний trial-gesture-menu.md, T110v: уверенное удержание 4 секунды).</summary>
        private const double StartGateHoldSec = 4.0;

        /// <summary>Надпись, когда человека нет в кадре или его костей меньше минимума (S104, словарь).</summary>
        private const string StartGateNoPersonHint = "Войдите в кадр целиком";

        /// <summary>Состояние одного игрока в ожидании (S104-S105): сравнение с Sample(0), счёт
        /// непрерывного удержания с нуля; строка подсказки игрока идёт в hints. false — ещё не встал.
        /// Условие «встал» — только среднее и покрытие (S104); несовпадение отдельной конечности
        /// подсказкой не мешает удержанию, если среднее в мёртвой зоне.</summary>
        private bool StartGatePlayerReady(CanonicalFrame? frame, CanonicalFrame start, DateTime now,
            int index, string? name, List<string> hints)
        {
            string Prefix() => name == null ? string.Empty : name + ": ";
            if (frame == null)
            {
                startGateReadySince[index] = null;
                hints.Add(Prefix() + StartGateNoPersonHint);
                return false;
            }

            var comparison = TrialComparer.Compare(start, frame);
            if (!CoverageOk(comparison))
            {
                // валидных костей меньше минимума: игрока видно не целиком (S105)
                startGateReadySince[index] = null;
                hints.Add(Prefix() + StartGateNoPersonHint);
                return false;
            }

            var limbs = StartGateMismatchedLimbs(comparison);
            if (limbs.Count > 0)
            {
                hints.Add(Prefix() + string.Join(", ", limbs)); // подсказка костью за костью (S105)
            }

            if (comparison.MeanDeviationRad > trialParams.DeadZone)
            {
                startGateReadySince[index] = null; // условие нарушено: удержание с нуля (S104)
                return false;
            }

            startGateReadySince[index] ??= now; // непрерывное удержание: нарушение выше сбрасывает
            return true;
        }

        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Продолжение идёт одним путём с «Продолжить» меню (S102): пауза,
        /// поставленная позой остановки, — откат на момент начала позы и отсчёт «Приготовиться»
        /// (ResumeFromPause); пауза без позы — с места, без отката и без отсчёта. На финале и
        /// на конце трека прежний путь TogglePlay: Space там рестартует с нуля (T20).</summary>
        private void PlayOrResume()
        {
            if (paused && !finalShown)
            {
                ResumeFromPause();
            }
            else
            {
                TogglePlay();
            }
        }

        /// <summary>Меню паузы (S103): открыть или закрыть. Открывается на любой паузе трека;
        /// отметка отката задаётся отдельно (только у паузы позой остановки, S102). При открытии
        /// строка подсказки получает текст подсказки главного меню (S148, T110y1).</summary>
        private void SetPauseMenu(bool open)
        {
            pauseMenuOpen = open;
            if (open)
            {
                game.SetPauseMenuHint(preGame.MenuHintText); // тот же текст, что в строке главного меню (S148)
            }

            game.SetPauseMenu(open);
        }

        /// <summary>
        /// «Продолжить» в меню паузы (S102, S103): с отметкой отката — носитель ставится на момент
        /// начала позы (для видео media.Position; для музыки тем же путём, что перемотка, с
        /// закрытием окна защиты часов, specs/player/trial-sound.md, раздел 4), затем короткий
        /// отсчёт 3 секунды «Приготовиться» и продолжение; отметка снимается. Без отметки —
        /// продолжение с места паузы, как раньше.
        /// </summary>
        private void ResumeFromPause()
        {
            if (startGate)
            {
                return; // ожидание начальной позы (S104): «продолжить» не работает, трек ждёт позу
            }
            if (!paused || finalShown || countdownRemaining > 0)
            {
                return; // продолжение — только с паузы трека без отсчёта и без итога
            }

            if (!stopPoseRollback)
            {
                TogglePlay();
                return;
            }

            stopPoseRollback = false; // отметка снимается (S102)
            var target = Math.Max(0.0, stopPoseStartClock);
            if (mediaOk)
            {
                media.Position = TimeSpan.FromSeconds(target);
                if (viewCount == 2 && media2Ok)
                {
                    media2.Position = TimeSpan.FromSeconds(target); // откат действует на оба вида (S131, T109zb)
                }

                if (!videoOk)
                {
                    // пользовательская перемотка обязана закрывать окно защиты часов (trial-sound.md,
                    // раздел 4): иначе защита вернёт носитель с точки отката на линию от нуля
                    restartClockGuardUtc = DateTime.MinValue;
                }
            }

            RestartDiag("продолжить-откат", "clock=" + Pos() + "s");
            SetPauseMenu(false); // меню уходит, идёт отсчёт «Приготовиться»
            ClosePauseCameraScreens(); // экраны ракурсов паузы тоже (T109le)
            resumeCountdown = true;
            countdownRemaining = 3;
            countdownText.Text = countdownRemaining.ToString(CultureInfo.InvariantCulture);
            countdownText.Visibility = uiMode == UiMode.Game ? Visibility.Collapsed : Visibility.Visible; // в игре отсчёт рисует игровой слой
            game.ShowCountdown(countdownRemaining);
            game.ShowPrepare("Приготовиться");
            countdownTimer.Stop(); // повторное «Продолжить» во время отсчёта перезапускает отсчёт
            countdownTimer.Start();
        }

        private void TogglePlay(bool fromStopPose = false)
        {
            if (!mediaOk)
            {
                return;
            }

            if (startGate || previewMode)
            {
                return; // ожидание начальной позы (S104) и показ (S106): пуск и пауза не работают
            }

            if (paused && resumeCountdown)
            {
                return; // отсчёт «Приготовиться» не перебивается паузой-продолжением (S102): по его конце TogglePlay сам продолжит
            }

            if (paused)
            {
                stopPoseRollback = false; // продолжение без «Продолжить» с отката: отметку снимает любой пуск
                SetPauseMenu(false);
                ClosePauseCameraScreens(); // продолжение закрывает экраны ракурсов паузы (T109le)

                // конец файла музыки (S4, T98c): продолжение пускает часы трека с места конца файла;
                // сам носитель остаётся на конце — Play() с конца сразу даёт MediaEnded и сбросил бы часы.
                // Итоговый экран не трогаем: Space на итоге ведёт в ветку IsAtEnd (рестарт с нуля)
                if (musicEnded && !finalShown)
                {
                    musicTailClock.SetRate(speedFactor);
                    paused = false;
                    UpdatePlayButton();
                    return;
                }

                // после MediaEnded Play() продолжает с конца и сразу кончается: начинаем с нуля
                // (порог и сравнение с NaturalDuration — в MediaQuirks.IsAtEnd, T23)
                if (MediaQuirks.IsAtEnd(media.Position, media.NaturalDuration))
                {
                    RestartFromZero();
                    return;
                }

                media.Play();
                paused = false;
                if (viewCount == 2 && media2Ok)
                {
                    media2.Position = media.Position; // продолжение с места паузы для обоих видов (S131)
                    media2.Play();
                }

                if (speedSoundFile != null && speedSoundOpened)
                {
                    // продолжение действует на оба (T106b): второй сразу на время трека и играется
                    var expectedResume = ClockSeconds() / speedSoundStep;
                    speedMedia.Position = TimeSpan.FromSeconds(Math.Max(0.0, expectedResume));
                    RestartDiag("продолжение", "ожидаемая=" + expectedResume.ToString("0.000", CultureInfo.InvariantCulture));
                    speedMedia.Play();
                }
            }
            else
            {
                stopPoseRollback = fromStopPose; // отметка отката только у паузы позой остановки (S102)
                media.Pause();
                paused = true;
                if (viewCount == 2 && media2Ok)
                {
                    media2.Pause(); // пауза действует на оба вида (S131, T109zb)
                }

                if (speedSoundFile != null)
                {
                    speedMedia.Pause(); // пауза действует на оба (T106b)
                }

                if (musicEnded)
                {
                    musicTailClock.SetRate(0); // пауза останавливает и часы после конца файла (S4, T98c)
                }

                SetPauseMenu(true); // меню паузы открывается на любой паузе трека (S103)
                ClosePauseCameraScreens(); // постановка паузы закрывает экраны ракурсов, если были открыты (S103, T109le3: клавиша, кнопка и поза остановки при открытом экране)
            }

            UpdatePlayButton();
        }

        /// <summary>Текст кнопки плей/пауза всегда синхронен состоянию (кнопка и Space меняют одно и то же).</summary>
        private void UpdatePlayButton()
        {
            playButton.Content = paused ? "▶ Плей" : "⏸ Пауза";
            game.SetPlaying(!paused);
            game.SetPaused(paused);
        }

        /// <summary>
        /// Конец носителя (specs/player/trial-sound.md, раздел 3, T91): пауза и итоговый экран одним
        /// путём для конца видео (MediaEnded) и конца движения у музыки (тик окна). Пауза ставится
        /// явно: у музыки тик ловит конец движения раньше естественного конца файла; постановка на
        /// паузу законченного носителя (музыка короче движения, S4) ошибкой не является. У музыки,
        /// дошедшей до конца движения после конца файла, часы трека останавливаются вместе с носителем.
        /// </summary>
        private void FinishPlayback()
        {
            if (previewMode)
            {
                EndPreview(done: true, sec: ClockSeconds()); // конец носителя останавливает показ (S106, T109o2)
                return;
            }

            if (mediaOk && !paused)
            {
                media.Pause();
            }

            if (viewCount == 2 && media2Ok)
            {
                media2.Pause(); // конец: носитель стоит — второй вид на паузе (S131, T109zb)
            }

            if (speedSoundFile != null)
            {
                speedMedia.Pause(); // конец: носитель стоит — второй на паузе (T106b)
            }

            if (musicEnded)
            {
                musicTailClock.SetRate(0); // итог: часы трека стоят, как у видео на паузе (S4, T98c)
            }

            paused = true;
            finalDurationSec = ClockSeconds(); // длительность трека на конец (T20)
            AppendAttemptsForAll(done: true, sec: finalDurationSec); // оконченная попытка в историю (trial-history, раздел 2; вдвоём — по записи игроку каждому, T107d)
            ClosePauseCameraScreens(); // конец трека закрывает экраны ракурсов: итог не остаётся под ними (S103, T109le3)
            ShowFinalOverlay(); // с оценкой — итоги (T20), без оценки — карточка «Трек закончен» (S28)
            UpdatePlayButton();
        }

        /// <summary>Полный отсчёт попытки заново (S14, T109m5): число секунд из «Отсчёт», текст и
        /// кольцо с полного значения, таймер перезапускается — тики прежнего отсчёта не долетают.</summary>
        private void RestartAttemptCountdown()
        {
            var idx = countdownBox.SelectedIndex;
            countdownRemaining = idx == 0 ? 3 : idx == 1 ? 4 : 5;
            countdownText.Text = countdownRemaining.ToString(CultureInfo.InvariantCulture);
            countdownText.Visibility = uiMode == UiMode.Game ? Visibility.Collapsed : Visibility.Visible; // в игре отсчёт рисует игровой слой
            game.ShowCountdown(countdownRemaining);
            countdownTimer.Stop(); // старые тики прежнего отсчёта не долетают (T109m5)
            countdownTimer.Start();
        }

        /// <summary>Попытка (S14): пауза видео и обратный отсчёт 3-5 с поверх сцены; по нулю рестарт с нуля (скорер тоже сбрасывается).
        /// Кнопка «Старт» финального экрана (T20) идёт сюда же: оверлей прячится до отсчёта.</summary>
        private void StartAttempt()
        {
            HideFinalOverlay(); // T20: новый заход — финального экрана быть не должно
            SetPauseMenu(false); // старт попытки закрывает меню паузы (S103)
            ClosePauseCameraScreens(); // и экраны ракурсов паузы (T109le)
            stopPoseRollback = false; // попытка начнётся с нуля: отметка отката не нужна (S102)
            resumeCountdown = false; // старт попытки перебивает отсчёт «Приготовиться», если шёл
            game.ShowPrepare(null);
            if (mediaOk && !paused)
            {
                media.Pause();
                paused = true;
                UpdatePlayButton();
            }

            if (viewCount == 2 && media2Ok)
            {
                media2.Pause(); // старт попытки: носитель на паузе — оба вида стоят (S131)
            }

            if (speedSoundFile != null)
            {
                speedMedia.Pause(); // старт попытки: носитель на паузе — и второй (T106b)
            }

            if (StartGateWanted())
            {
                // Начало через ожидание начальной позы (S104, T109n): носитель на нуле и стоит,
                // отсчёт попытки начнётся после того, как поза track.Sample(0) удержана;
                // без сенсора ожидания нет — обычный отсчёт, как раньше (S105)
                RestartFromZero(viaStartGate: true);
                return;
            }

            RestartAttemptCountdown(); // повторный клик во время отсчёта перезапускает отсчёт
        }

        private void CountdownTick()
        {
            countdownRemaining--;
            if (countdownRemaining > 0)
            {
                countdownText.Text = countdownRemaining.ToString(CultureInfo.InvariantCulture);
                game.ShowCountdown(countdownRemaining);
                return;
            }

            countdownTimer.Stop();
            countdownText.Visibility = Visibility.Collapsed;
            game.ShowCountdown(null);
            if (resumeCountdown)
            {
                resumeCountdown = false;
                game.ShowPrepare(null);
                TogglePlay(); // конец отсчёта «Приготовиться»: продолжение с места отката (S102)
                return;
            }

            RestartFromZero();
        }

        // --- Показ перед первым прохождением (specs/player/trial-dance-flow.md, S106, T109o2) ---

        /// <summary>
        /// Режим показа (S106): «Посмотреть» открывает ступень Play без отсчёта и без ожидания
        /// начальной позы — носитель идёт с нуля (RestartFromZero), оценка, подсчёт и призрак
        /// игрока отключены (UpdateLive/UpdateLiveDuo с score: false), курсор жеста не
        /// показывается (трек идёт, целей нет), на игровом экране надпись «Показ» и кнопка
        /// «Остановить показ». Распознаётся только поза остановки. Конец показа — поза, кнопка
        /// или конец носителя: EndPreview с экраном «Показ закончен» и строкой истории preview.
        /// </summary>
        private void StartPreview()
        {
            HideFinalOverlay();
            SetPauseMenu(false);
            stopPoseRollback = false;
            resumeCountdown = false; // показ перебивает отсчёт «Приготовиться», если шёл
            countdownTimer.Stop();
            countdownRemaining = 0;
            countdownText.Visibility = Visibility.Collapsed;
            game.ShowCountdown(null);
            game.ShowPrepare(null);
            ResetStopPoseTrackers();
            RestartFromZero(); // носитель с нуля и играет; счётчик и оценка сброшены, «Сначала» в показе не работает
            previewMode = true;
            game.SetPreview(true);
            ShowPreGame(false);
        }

        /// <summary>Кнопка «Остановить показ» (S106): тот же конец показа, что поза остановки.</summary>
        private void StopPreviewByButton()
        {
            if (previewMode)
            {
                EndPreview(done: false, sec: ClockSeconds());
            }
        }

        /// <summary>
        /// Конец показа (S106): носитель ставится на паузу, пишется строка истории с Preview true
        /// и итогом 0 (просмотренный и прерванный показ попыткой не считаются), открывается экран
        /// «Показ закончен» — «Танцевать» начинает попытку через ожидание начальной позы,
        /// «К трекам» ведёт в главное меню.
        /// </summary>
        private void EndPreview(bool done, double sec)
        {
            previewMode = false;
            game.SetPreview(false);
            WritePreviewRows(sec, done);
            if (mediaOk && !paused)
            {
                media.Pause();
                paused = true;
            }

            if (viewCount == 2 && media2Ok)
            {
                media2.Pause(); // конец показа: носитель стоит — второй вид на паузе (S131)
            }

            if (speedSoundFile != null)
            {
                speedMedia.Pause(); // конец показа: и второй стоит (T106b)
            }

            if (musicEnded)
            {
                musicTailClock.SetRate(0); // часы после конца файла музыки останавливаются (S4, T98c)
            }

            UpdatePlayButton();
            game.HideAllOverlays();
            ShowPreGame(true);
            preGame.Show(PreGameScreen.PreviewDone);
        }

        /// <summary>Запись показа в историю (S106, T109o2): строка попытки с Preview true и
        /// итогом 0; в показатели танца и сводки она не входит (ядро T109o1), но отмечает запись
        /// показанной — предложение показа для этой записи больше не открывается. Вдвоём — по
        /// строке каждому игроку, как попытки (trial-duel, T107d). Состояния снимков с
        /// демо-историей файл не пишут.</summary>
        private void WritePreviewRows(double sec, bool done)
        {
            if (demoHistory)
            {
                return; // состояния снимков: демо-история в памяти, файл не читается и не меняется (S12)
            }

            if (DuoAttemptOn())
            {
                foreach (var run in duoPlayers)
                {
                    WritePreviewRow(run.ProfileId, sec, done);
                }

                return;
            }

            WritePreviewRow(profiles.CurrentId, sec, done);
        }

        /// <summary>Строка показа одного профиля (S106, T109o2): тот же разбор полей, что у
        /// попытки (CatalogHistoryFields), итог 0, попытка в ходу не поднимается. Ошибка записи
        /// (диск, права) игру не прерывает — отладочная печать, как у попытки.</summary>
        private void WritePreviewRow(string? profileId, double sec, bool done)
        {
            if (demoHistory || string.IsNullOrEmpty(profileId))
            {
                return;
            }

            var owner = profileId!; // не пусто: проверено выше, как в AppendAttemptCore
            try
            {
                CatalogHistoryFields(out var style, out var level, out var typeNo, out var title);
                var attempt = new TrialAttempt(
                    DateTime.UtcNow, opts.Seq, style, level, typeNo, title,
                    0.0, 0, 0.0, sec, speedFactor, done, preview: true);
                TrialHistory.Append(HistoryPath(owner), attempt);
                // строка дописывается и в список в памяти окна (trial-history, раздел 6):
                // карточка записи и предложение показа видят её без перечитывания файла
                if (historyOwner == owner)
                {
                    var updated = new List<TrialAttempt>(history) { attempt };
                    history = updated;
                    preGame.SetHistory(history);
                }
            }
            catch (Exception ex)
            {
                SayDebug(uiMode == UiMode.Game
                    ? "История показа не сохранилась."
                    : "История показа не сохранилась. " + ex.Message);
            }
        }

        /// <summary>
        /// Финальный экран (T20, аудит P1.9): с оценкой — «Трек пройден», итоговый процент (Total01,
        /// крупно), грубые ошибки, среднее покрытие за трек (TrialScore.Coverage — последний кадр,
        /// поэтому среднее копится по оценённым кадрам) и длительность (ClockSeconds на момент
        /// MediaEnded). Без оценки (lastScore null: --no-sensor, сенсор не видел танцора) — карточка
        /// «Трек закончен» с подсказкой, что делать дальше (S28): в игре «Подключите сенсор, чтобы
        /// получить оценку» и пояснение про «Старт» и «К трекам» (specs/player/trial-labels.md,
        /// раздел 5), в отладке тексты прежние.
        /// </summary>
        private void ShowFinalOverlay()
        {
            if (DuoAttemptOn())
            {
                ShowFinalOverlayDuo(); // итог вдвоём: две колонки (trial-duel, T107d)
                return;
            }

            finalSoloStack.Visibility = Visibility.Visible; // вариант вдвоём не показывать (T107d)
            finalDuoGrid.Visibility = Visibility.Collapsed;
            var score = lastScore;
            var isGame = uiMode == UiMode.Game;
            if (score == null)
            {
                finalTitle.Text = "Трек закончен";
                if (isGame)
                {
                    finalTotal.Text = "Подключите сенсор, чтобы получить оценку";
                    finalTotal.FontSize = 32; // длинное пояснение: размер итога 88 не влезает в экран
                    finalStats.Text = "«Старт» запускает попытку с отсчётом, «К трекам» ведёт в библиотеку.";
                }
                else
                {
                    finalTotal.Text = "без оценки";
                    finalTotal.FontSize = 40;
                    finalStats.Text = "Сенсор не видел танцора, итог не накоплен." + Environment.NewLine
                        + "«Старт» или Space: попытка заново.";
                }
            }
            else
            {
                finalTitle.Text = "Трек пройден";
                finalTotal.FontSize = 72;
                var inv = CultureInfo.InvariantCulture;
                finalTotal.Text = (score.Total01 * 100).ToString("0", inv) + "%";
                var coverage = coverageCount > 0 ? coverageSum / coverageCount : score.Coverage;
                finalStats.Text = "Грубые ошибки: " + score.Errors.ToString(inv) + Environment.NewLine
                    + "Покрытие: " + (coverage * 100).ToString("0", inv) + "%" + Environment.NewLine
                    + "Длительность: " + TimeSpan.FromSeconds(finalDurationSec).ToString(@"mm\:ss", inv);
            }

            finalCard.Visibility = isGame ? Visibility.Collapsed : Visibility.Visible; // в игре карточку рисует игровой слой
            if (isGame && score == null)
            {
                game.ShowFinal(finalTitle.Text, finalTotal.Text, finalStats.Text, finalTotal.FontSize);
            }
            else
            {
                game.ShowFinal(finalTitle.Text, finalTotal.Text, finalStats.Text);
            }

            finalShown = true;
        }

        /// <summary>
        /// Итог игры вдвоём (trial-duel, раздел 4 «Итог», T107d): две колонки — в каждой имя
        /// игрока, «Трек пройден» (или «Трек закончен»), итог в процентах, грубые ошибки и
        /// покрытие (среднее по накопителям игрока); у игрока без оценки «Игрока не видели»;
        /// длительность общая. Отладочная карточка показывает те же две колонки. Шрифты и
        /// отступы — те же, что у карточки итога одиночной игры.
        /// </summary>
        private void ShowFinalOverlayDuo()
        {
            var inv = CultureInfo.InvariantCulture;
            var isGame = uiMode == UiMode.Game;
            var columns = new List<GameChrome.DuoFinalColumn>(2);
            for (var i = 0; i < 2; i++)
            {
                var run = duoPlayers[i];
                var score = run.LastScore;
                var column = new GameChrome.DuoFinalColumn { Name = run.Name };
                if (score == null)
                {
                    column.Title = "Трек закончен";
                    column.Big = "Игрока не видели";
                }
                else
                {
                    column.Title = "Трек пройден";
                    column.Big = (score.Total01 * 100).ToString("0", inv) + "%";
                    var coverage = run.CoverageCount > 0 ? run.CoverageSum / run.CoverageCount : score.Coverage;
                    column.Stats = "Грубые ошибки: " + score.Errors.ToString(inv) + Environment.NewLine
                        + "Покрытие: " + (coverage * 100).ToString("0", inv) + "%";
                }

                columns.Add(column);
                // отладочная карточка — те же две колонки
                finalDuoNames[i].Text = column.Name;
                finalDuoTitles[i].Text = column.Title;
                finalDuoBigs[i].Text = column.Big;
                finalDuoStats[i].Text = column.Stats;
            }

            var duration = "Длительность: " + TimeSpan.FromSeconds(finalDurationSec).ToString(@"mm\:ss", inv);
            finalDuoDuration.Text = duration;
            finalSoloStack.Visibility = Visibility.Collapsed;
            finalDuoGrid.Visibility = Visibility.Visible;
            finalCard.Visibility = isGame ? Visibility.Collapsed : Visibility.Visible; // в игре карточку рисует игровой слой
            game.ShowFinalDuo(columns, duration);
            finalShown = true;
        }

        /// <summary>Прятать финальный экран: повтор («Старт», R, Space на конце) и «К трекам»;
        /// смена ракурса оверлей сознательно не прячет (T20, решение ПМ).</summary>
        private void HideFinalOverlay()
        {
            finalCard.Visibility = Visibility.Collapsed;
            game.ShowFinal(null, null, null);
            finalShown = false;
        }

        /// <summary>Подпись ракурса на кнопке кольца (specs/player/trial-labels.md, раздел 3): в игре число без ведущего нуля («5»), как «Ракурс 5» на верхней полосе; в отладке код («c05»).</summary>
        private string AngleButtonLabel(string cam)
        {
            if (uiMode != UiMode.Game)
            {
                return cam;
            }

            return int.TryParse(cam.TrimStart('c'), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number)
                ? number.ToString(CultureInfo.InvariantCulture)
                : cam;
        }

        /// <summary>Ракурсы (S13): кольцо кнопок c01..c09 вокруг «танцора», подпись кнопки — по оформлению.
        /// С видео — только камеры с существующим файлом; без видео (videoPath == null, T108b,
        /// specs/player/trial-catalog.md, раздел 13) — все девять положений, наличие файлов не проверяется.</summary>
        private void PopulateAngles(string? videoPath)
        {
            foreach (var b in ringButtons)
            {
                angleRing.Children.Remove(b);
            }

            ringButtons.Clear();

            if (videoPath == null)
            {
                // запись без видео: currentCamera задал вызывающий (LoadRecord: выбор игрока, --camera
                // или умолчание «актёр лицом в камеру» c01, T109b)
                currentCamera ??= "c01";
                game.SetCamera(currentCamera, uiMode == UiMode.Game);
                for (var i = 1; i <= 9; i++)
                {
                    AddRingButton("c" + i.ToString("00", CultureInfo.InvariantCulture));
                }

                ghost.CameraYawRad = YawRad(currentCamera);
                return;
            }

            var name = Path.GetFileName(videoPath);
            var dir = Path.GetDirectoryName(videoPath);
            var m = Regex.Match(name, "c\\d\\d");
            if (!m.Success || string.IsNullOrEmpty(dir))
            {
                return;
            }

            currentCamera = m.Value;
            game.SetCamera(currentCamera, uiMode == UiMode.Game);
            for (var i = 1; i <= 9; i++)
            {
                var cam = "c" + i.ToString("00", CultureInfo.InvariantCulture);
                var candidate = name.Remove(m.Index, m.Length).Insert(m.Index, cam);
                if (!File.Exists(Path.Combine(dir, candidate)))
                {
                    continue; // недоступная камера не рисуется вовсе
                }

                AddRingButton(cam);
            }

            ghost.CameraYawRad = YawRad(currentCamera);
            viewCamera = currentCamera; // выбор игрока следует за камерой открытого файла (раздел 13, T108b)
        }

        /// <summary>Кнопка ракурса на кольце: позиция = ракурс (S24), раскладка из CameraRing.Layout —
        /// вид сверху (T108e), c05 внизу (спина), кнопки не перекрываются, между соседними зазор.</summary>
        private void AddRingButton(string cam)
        {
            var (left, top) = CameraRing.Layout(int.Parse(cam.Substring(1), CultureInfo.InvariantCulture));
            var button = new Button
            {
                Content = AngleButtonLabel(cam),
                Width = CameraRing.ButtonW,
                Height = CameraRing.ButtonH,
                FontSize = 11,
                Padding = new Thickness(0),
                Tag = cam,
            };
            StyleRingButton(button, cam == currentCamera);
            Canvas.SetLeft(button, left);
            Canvas.SetTop(button, top);
            button.Click += (s, e) => SwitchAngle(cam);
            angleRing.Children.Add(button);
            ringButtons.Add(button);
        }

        /// <summary>Цвета кнопки камеры (S24): выбранная — RingActive с тёмной подписью, остальная — RingIdle со светлой.</summary>
        private static void StyleRingButton(Button button, bool selected)
        {
            button.Background = selected ? RingActive : RingIdle;
            button.Foreground = selected ? RingActiveText : Text;
        }

        /// <summary>Азимут камеры для 3D-сцены (S19): c05 = 0°, шаг 40° по номеру; знак согласован с видео на снимках E4.</summary>
        private static double YawRad(string cam)
        {
            var n = int.Parse(cam.Substring(1), CultureInfo.InvariantCulture);
            return CameraYawSign * ((n - 5) * CameraYawStepDeg) * Math.PI / 180.0;
        }

        /// <summary>
        /// Переключение ракурса (S13, S19): одна кнопка меняет видео и камеру 3D-сцены; позиция и состояние
        /// паузы сохраняются и восстанавливаются в MediaOpened, призраки идут по тем же часам без рывка.
        /// </summary>
        private void SwitchAngle(string cam)
        {
            if (string.IsNullOrEmpty(cam))
            {
                return;
            }

            if (!videoOk)
            {
                // запись без видео (T108b, specs/player/trial-catalog.md, раздел 13): меняются только
                // ракурс, подпись, подсветка кольца и азимут сцены; носитель (музыка файлом), часы,
                // скорость и попытка не трогаются
                if (cam == currentCamera)
                {
                    // замечание первого контура T108b: выбор текущего положения закрывает
                    // экраны ракурсов, как и выбор другого (S55, T109le)
                    ClosePauseCameraScreens();
                    return;
                }

                currentCamera = cam;
                viewCamera = cam;
                game.SetCamera(currentCamera, uiMode == UiMode.Game);
                ClosePauseCameraScreens(); // выбор ракурса закрывает экраны ракурсов (S55, T109le)
                ghost.CameraYawRad = YawRad(cam);
                foreach (var b in ringButtons)
                {
                    StyleRingButton(b, (string)b.Tag == cam);
                }

                return;
            }

            if (currentVideoFile == null)
            {
                return;
            }

            var name = Path.GetFileName(currentVideoFile);
            var m = Regex.Match(name, "c\\d\\d");
            if (!m.Success)
            {
                return;
            }

            if (m.Value == cam) // код открытого файла равен currentCamera (PopulateAngles)
            {
                // замечание первого контура T108b: выбор текущего положения закрывает экраны (S55, T109le)
                ClosePauseCameraScreens();
                return;
            }

            var dir = Path.GetDirectoryName(currentVideoFile);
            if (string.IsNullOrEmpty(dir))
            {
                return;
            }

            var newPath = Path.Combine(dir, name.Remove(m.Index, m.Length).Insert(m.Index, cam));
            if (!File.Exists(newPath))
            {
                return;
            }

            pendingRestore = mediaOk ? media.Position : TimeSpan.Zero;
            pendingResume = !paused;
            switchingCamera = true;
            restartClockGuardUtc = DateTime.MinValue; // смена ракурса после «Сначала» (T106h): её восстановление позиции — не скачок переоткрытия
            currentVideoFile = newPath;
            currentCamera = cam;
            viewCamera = cam; // выбор игрока следует за камерой открытого файла (раздел 13, T108b)
            game.SetCamera(currentCamera, uiMode == UiMode.Game);
            ClosePauseCameraScreens(); // выбор ракурса закрывает экраны ракурсов (S55, T109le)
            ghost.CameraYawRad = YawRad(cam); // сцена поворачивается вместе с видео
            foreach (var b in ringButtons)
            {
                StyleRingButton(b, (string)b.Tag == cam);
            }

            media.Source = new Uri(newPath);
            if (pendingResume)
            {
                media.Play();
            }

            SetStatus("Ракурс " + cam + ", позиция " + pendingRestore.Value.TotalSeconds.ToString("0.0", CultureInfo.InvariantCulture) + " с сохраняется...");
        }

        /// <summary>
        /// Доступные положения ракурса исполнения cardSeq для карточки записи (specs/player/trial-catalog.md,
        /// раздел 13, T108c): с видео — камеры с файлами, правило живёт в RecordEntry.VideoCameras
        /// (имя data/aist/video/10M/&lt;Seq с заменой cAll→c0N&gt;.mp4); записи нет или видео нет —
        /// все девять.
        /// </summary>
        private List<int> CardViewCameras()
        {
            var entry = catalog.FirstOrDefault(e => e.Seq == cardSeq);
            var withVideo = entry?.VideoCameras();
            if (withVideo == null || withVideo.Count == 0)
            {
                var cameras = new List<int>();
                for (var i = 1; i <= 9; i++)
                {
                    cameras.Add(i);
                }

                return cameras;
            }

            return new List<int>(withVideo);
        }

        /// <summary>Номер положения из кода «c0N»; чужой код — умолчание 1 «актёр лицом в камеру»
        /// (T108c, T109b).</summary>
        private static int CameraNumber(string? camera)
        {
            return camera != null && camera.Length >= 2
                && int.TryParse(camera.Substring(1), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n)
                && n >= 1 && n <= 9 ? n : 1;
        }

        /// <summary>Подпись и положения «Ракурса» карточки (раздел 13, T108c; S145, S146, T109lc):
        /// выбранный игроком ракурс вне доступных положений — показывается и запоминается
        /// умолчание c01 «актёр лицом в камеру» (T109b); зовётся при открытии карточки, смене
        /// исполнения, выборе на экране «Ракурс», голосе и смене оформления.</summary>
        private void UpdateCardViewCamera()
        {
            var available = CardViewCameras();
            var number = CameraNumber(viewCamera);
            if (!available.Contains(number))
            {
                number = 1;
                viewCamera = "c01";
            }

            preGame.SetCameraPositions(available); // экран «Ракурс» показывает положения с файлом (S146)
            preGame.SetViewCamera("c" + number.ToString("00", CultureInfo.InvariantCulture), available.Count, uiMode == UiMode.Game);
            preGame.SetViewsState(viewCount, secondViewCamera); // состояние ракурсов из хранилища (S130, T109zc)
        }

        /// <summary>Выбор положения на экране «Ракурс» (S146, T109lc): запоминает ракурс попытки;
        /// ничего не грузит — выбор сработает при «Старте» через загрузку записи. Экран закрывает
        /// сама панель.</summary>
        private void PickCardView(int number)
        {
            viewCamera = "c" + number.ToString("00", CultureInfo.InvariantCulture);
            UpdateCardViewCamera();
        }

        /// <summary>Кнопки «Один ракурс»/«Два ракурса» экрана «Ракурсы эталона» и голос
        /// «два ракурса»/«один ракурс» (S130, S134, T109zc, T109zc2): число ракурсов ведёт панель
        /// и носитель второго вида (SetViewCount), выбор сохраняется в хранилище сразу и переживает
        /// перезапуск; карточке записи и экранам «Ракурс»/«Ракурсы эталона» состояние отдаёт
        /// SetViewsState внутри UpdateCardViewCamera.</summary>
        private void SetViewsCount(int count)
        {
            SetViewCount(count);
            SaveAppearance();
            UpdateCardViewCamera();
        }

        /// <summary>Положение в ряду второго ракурса (S132, S134, T109zc): второй ракурс запоминается,
        /// сохраняется сразу и источник второго вида подменяется тем же методом, что при загрузке
        /// записи; экран «Ракурс» остаётся открытым.</summary>
        private void PickSecondView(int number)
        {
            if (number < 1 || number > 9)
            {
                return;
            }

            secondViewCamera = "c" + number.ToString("00", CultureInfo.InvariantCulture);
            SaveAppearance();
            ApplySecondViewSource(); // файл второй камеры или призрак текущей записи
            UpdateCardViewCamera();
        }

        /// <summary>Сохранение настройки ракурсов (S130, T109zc): сразу в хранилище, переживает
        /// перезапуск. Неудача записи не мешает работе — сообщается в строке состояния отладки.</summary>
        private void SaveAppearance()
        {
            try
            {
                AppearanceStore.Save(appearancePath, new AppearanceSettings(viewCount, secondViewCamera));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                SetStatus(uiMode == UiMode.Game
                    ? "Настройку ракурсов сохранить не удалось."
                    : "Настройку ракурсов сохранить не удалось: " + appearancePath + " (" + e.Message + ")");
            }
        }

        /// <summary>Ракурс голосом (S93, specs/player/trial-voice-menu.md, T108c): на карточке записи
        /// запоминает выбор и обновляет подпись (положение недоступно — без действия), на паузе
        /// переключает сразу тем же путём, что кнопка кольца (меню при этом закрывается).</summary>
        private void VoiceViewAngle(int number, bool onPause)
        {
            if (number < 1 || number > 9)
            {
                return;
            }

            var cam = "c" + number.ToString("00", CultureInfo.InvariantCulture);
            if (onPause)
            {
                SwitchAngle(cam); // недоступное положение SwitchAngle молча пропускает
                return;
            }

            var available = CardViewCameras();
            if (!available.Contains(number))
            {
                return;
            }

            viewCamera = cam;
            preGame.SetViewCamera(cam, available.Count, uiMode == UiMode.Game);
        }

        /// <summary>Скорость (S17): SpeedRatio видео и коэффициент резервных часов, действует и во время воспроизведения.</summary>
        private void OnSpeedChanged()
        {
            var v = Math.Round(speedSlider.Value, 1);
            if (v < 0.2)
            {
                v = 0.2;
            }

            if (v > 2.0)
            {
                v = 2.0;
            }

            speedFactor = v;
            speedValue.Text = "x" + v.ToString("0.0", CultureInfo.InvariantCulture);
            game.SetSpeed(v);
            preGame.SetSpeed(v); // подсветка ряда «Скорость» на карточке записи следует за любой сменой (S92, T93)
            if (mediaOk)
            {
                media.SpeedRatio = v;
                if (viewCount == 2 && media2Ok)
                {
                    media2.SpeedRatio = v; // скорость действует на оба вида сразу (S131, T109zb)
                }
            }

            fallbackClock.SetRate(v);
            if (musicEnded)
            {
                // часы после конца файла: скорость действует и на них (S4, T98c); на паузе часы стоят
                musicTailClock.SetRate(paused ? 0 : v);
            }

            restartClockGuardUtc = DateTime.MinValue; // T106h2: линия защиты часов считается с новой скоростью
                               // за всё время от нуля и ложно вернула бы позицию назад при уменьшении
                               // скорости; скачок переоткрытия живёт в первых долях секунды, поэтому
                               // окно после смены скорости не нужно
            RecomputeStopPoseIntervals(); // порог интервалов позы масштабируется скоростью (контракт «Замер по каталогу»)
            ApplySpeedSound(); // смена скорости: применить или снять подготовленный звук (T106b);
                               // при смене ступени файл вариантов открывается заново, его позиция
                               // ставится на время трека с новой ступенью в MediaOpened и тиком
        }

        /// <summary>
        /// Кадр (S21, S19, T12): слайдер — множитель поверх авто-зума; до обеих половин он доходит
        /// через тик — UpdateVideoFrame применяет его к видео и с тем же значением кормит сцену (S26).
        /// </summary>
        private void OnZoomChanged()
        {
            var v = Math.Round(zoomSlider.Value, 1);
            if (v < 1.0)
            {
                v = 1.0;
            }

            if (v > 3.0)
            {
                v = 3.0;
            }

            zoomValue.Text = "x" + v.ToString("0.0", CultureInfo.InvariantCulture) + " × авто";
            game.SetZoom(v);
            // видео-зум здесь не ставится: итог z = zAuto * слайдер применяется на тике
        }

        /// <summary>«Сначала» (значок ⟳, клавиша R, кнопка меню паузы, голос «сначала») и путь пуска
        /// по концу отсчёта попытки. Через ожидание начальной позы (S104): вызовы пользователя идут
        /// с <paramref name="viaStartGate"/> = true — при сенсорной сессии трек остаётся стоять на
        /// нуле, идёт ожидание позы track.Sample(0), отсчёт попытки начнётся после него; без сенсора
        /// ожидания нет, поведение прежнее (S105). Внутренний вызов по концу отсчёта (CountdownTick)
        /// идёт без гейта: он и есть пуск после ожидания.</summary>
        private void RestartFromZero(bool viaStartGate = false)
        {
            if (previewMode)
            {
                return; // показ (S106, T109o2): «Сначала» в режиме показа не работает
            }

            // «Сначала» во время отсчёта (T109m5): перезапускает отсчёт попытки с полного значения —
            // трек стоит на нуле, тики прежнего отсчёта не долетают, по конце отсчёта пуск с нуля
            // ровно один; до правки устаревший тик звал RestartFromZero повторно посреди танца
            var duringCountdown = countdownTimer.IsEnabled;
            // Ожидание начальной позы (S104, T109n): носитель ставится на нуль и стоит, как в ветке
            // перезапущенного отсчёта, но вместо отсчёта — ожидание позы track.Sample(0)
            var gateHere = viaStartGate && StartGateWanted();
            var stoppedAtZero = duringCountdown || gateHere;
            if (opts.Regress != null)
            {
                // T106h: старт окна диагностики «Сначала» — состояние до каких-либо изменений
                restartDiagClock.Restart();
                restartDiagRun++;
                var dinv = CultureInfo.InvariantCulture;
                restartDiagLines.Add("диаг R#" + restartDiagRun.ToString(dinv) + " нажатие clock="
                    + ClockSeconds().ToString("0.000", dinv) + " mediaOk=" + mediaOk + " videoOk=" + videoOk
                    + " paused=" + paused + " musicEnded=" + musicEnded
                    + " speedOpened=" + speedSoundOpened + " speedStep=" + speedSoundStep.ToString("0.0", dinv)
                    + " mediaRatio=" + media.SpeedRatio.ToString("0.00", dinv));
            }

            AppendAttemptsForAll(done: false, sec: ClockSeconds()); // прерванная попытка до сброса оценки (trial-history, раздел 2; вдвоём — по записи игроку каждому, T107d)
            HideFinalOverlay(); // T20: R, Space на конце, конец отсчёта попытки — финал прячет рестарт
            SetPauseMenu(false); // рестарт закрывает меню паузы (S103): паузы больше нет
            ClosePauseCameraScreens(); // и экраны ракурсов паузы (T109le)
            stopPoseRollback = false; // отметка отката живёт до «Продолжить»: рестарт её снимает
            resumeCountdown = false; // рестарт перебивает отсчёт «Приготовиться», если шёл
            game.ShowPrepare(null);
            ResetStopPoseTrackers(); // удержание позы начинается заново на новой попытке (S101)
            musicEnded = false; // рестарт с нуля снова играет музыку с начала (S4, T98c)
            ResetStartGateHold(); // удержание позы ожидания начинается заново (S104)
            startGate = gateHere; // рестарт и пуск по концу отсчёта гейт закрывают
            if (stoppedAtZero)
            {
                paused = true; // трек стоит на нуле до конца отсчёта (T109m5) или выхода из ожидания позы (T109n)
            }
            else
            {
                paused = false;
            }

            lastScore = null;
            lastScoredT = double.NaN;
            coverageSum = 0;
            coverageCount = 0;
            if (track != null)
            {
                scorer = new TrialScorer(track, trialParams);
            }

            userHeading.Reset(); // разворот взгляда живой позы (S39) начинается заново

            if (DuoAttemptOn())
            {
                // закрепление игроков по местам на попытке и их счётчики (trial-duel,
                // раздел 4 «Ход попытки», T107d); счётчики пары созданы выше по track
                StartDuoAttempt();
            }

            if (mediaOk)
            {
                if (stoppedAtZero)
                {
                    // Отсчёт перезапущен (T109m5) или началось ожидание позы (T109n): носитель
                    // на нуле и стоит, пуск одним вызовом сделает рестарт по концу отсчёта.
                    // Stop перед сбросом позиции — тот же квирк T23, что у рестарта после
                    // MediaEnded (отсчёт попытки может идти с конца)
                    media.Stop();
                    media.Position = TimeSpan.Zero;
                    if (viewCount == 2 && media2Ok)
                    {
                        media2.Stop(); // второй вид на нуле и стоит до конца отсчёта (T109zb, как media)
                        media2.Position = TimeSpan.Zero;
                    }

                    if (!videoOk)
                    {
                        // установка позиции закрывает окно защиты часов (trial-sound.md,
                        // раздел 4) — как пользовательская перемотка в ResumeFromPause
                        restartClockGuardUtc = DateTime.MinValue;
                    }
                }
                else if (videoOk)
                {
                    // Видео: Stop+Play (квирк T23: после MediaEnded рестарт требует Stop перед
                    // сбросом позиции). Переоткрытие у видео нестабильно (прогон media 06:00:
                    // носитель замирал на 0,021 с) и пере-вызывает MediaOpened, который снимает
                    // паузу гонкой с управлением; у видео Stop+Play стабилен месяцами регрессий
                    media.Stop();
                    media.Position = TimeSpan.Zero;
                    media.Play();
                    if (viewCount == 2 && media2Ok)
                    {
                        media2.Stop(); // «Сначала» действует на оба вида: тот же путь Stop+Play (S131, T109zb)
                        media2.Position = TimeSpan.Zero;
                        media2.Play();
                    }
                }
                else
                {
                    // Музыка: Stop+Play нестабилен сам по себе (прогоны T106b 05:44-05:57: носитель
                    // иногда оставался на нуле при «Сначала» с подготовленным звуком и на ступени) —
                    // надёжный путь тот же, что у сторожа музыки (T91): закрыть и открыть заново
                    var restartSource = media.Source;
                    media.Close();
                    RestartDiag("музыка-закрыта", string.Empty);
                    media.Source = restartSource;
                    media.Play();
                    // Защита часов трека (T106h): после переоткрытия на ступени не 1 носитель в
                    // первые доли секунды уводит позицию вперёд до ~ступени секунд (скорость
                    // звукового тракта — обратная ступени, пока не применится SpeedRatio).
                    // Окно защиты 2 с: позиция не должна опережать линию от нуля больше допуска.
                    restartClockGuardUtc = DateTime.UtcNow;
                    restartClockStartUtc = DateTime.MinValue;
                    restartClockFixes = 0;
                }

                if (speedSoundFile != null && speedSoundOpened)
                {
                    // «Сначала» действует на оба (T106b): второй тоже с нуля — тем же надёжным
                    // переоткрытием (Stop+Play у играющего элемента нестабилен, прогоны T106b)
                    speedMedia.Close();
                    RestartDiag("второй-закрыт", string.Empty);
                    speedSoundOpened = false;
                    speedSoundAppliedUtc = DateTime.UtcNow;
                    speedSoundPendingSource = speedSoundFile;
                }
            }
            else
            {
                if (currentMusicFile != null)
                {
                    // сторож останавливается: повторное открытие посреди попытки отбросило бы часы трека на ноль
                    mediaGeneration++;
                    SetStatus(uiMode == UiMode.Game
                        ? "Музыка не открылась. Попытка пойдёт без звука."
                        : "Музыка не открылась: " + currentMusicFile + ". Часы трека идут без музыки.");
                }

                fallbackClock.Restart();
            }

            if (gateHere)
            {
                // Отсчёт отменён: ожидание начальной позы (S104) — отсчёт попытки начнётся,
                // когда поза будет удержана (UpdateStartGateTick), тики прежнего не долетают
                countdownTimer.Stop();
                countdownRemaining = 0;
                countdownText.Visibility = Visibility.Collapsed;
                game.ShowCountdown(null);
            }
            else if (duringCountdown)
            {
                // Полный отсчёт попытки заново (T109m5): по его конце CountdownTick зовёт
                // RestartFromZero ещё раз — уже вне отсчёта, тот даёт единственный пуск с нуля
                RestartAttemptCountdown();
            }

            UpdatePlayButton();
        }

        // --- Подготовленный звук игровых ступеней скорости (specs/player/trial-sound.md, раздел 4,
        // S7-S12, T106b): на ступени не 1 звучит заранее подготовленный файл вариантов с тем же
        // тоном, носитель беззвучен, второй элемент воспроизведения ведётся за временем трека ---

        /// <summary>Применить или снять подготовленный звук — один метод на признак и все переходы,
        /// чтобы состояния не разошлись (T106b). Подготовленный звук активен, когда скорость равна
        /// игровой ступени не 1 (в пределах 0,001 против GameChrome.SpeedSteps) и файл вариантов
        /// существует: носитель беззвучен (IsMuted), speedMedia открывает файл вариантов со
        /// скоростью 1. Ступень 1 или скорость вне ступеней, файла нет, запись сменилась, второй
        /// элемент не открылся (MediaFailed или таймаут) — второй останавливается и закрывается,
        /// носитель снова звучит (S10, S12). Повторный вызов с той же целью (та же запись и та же
        /// ступень) ничего не переоткрывает, поэтому безопасен на каждом тике.</summary>
        private void ApplySpeedSound()
        {
            var step = SpeedSoundStep();
            string? file = null;
            if (step.HasValue)
            {
                var name = SpeedSoundName();
                if (name != null)
                {
                    var candidate = Path.Combine(RepoRoot(), "data", "derived", "music-speed",
                        SpeedStepDir(step.Value), name + ".wav");
                    if (File.Exists(candidate))
                    {
                        file = candidate;
                    }
                }
            }

            var applied = speedSoundFile != null && file != null
                && speedSoundFile == file
                && Math.Abs(speedSoundStep - step!.Value) <= 0.001;
            var failedTarget = file != null && speedSoundFailedFile == file
                && Math.Abs(speedSoundFailedStep - step!.Value) <= 0.001;
            if (file == null || failedTarget)
            {
                RemoveSpeedSound(); // не ступень, нет файла, запись сменилась, не открылся (S10, S12)
                return;
            }

            if (!applied)
            {
                // новая цель (запись, ступень или файл вариантов): открыть заново со скоростью 1
                // (скорость не трогаем: у нового элемента она и так 1, а установка до открытия
                // уводит загрузку в MediaFailed — найдено прогоном T106b 18.12.2026)
                speedSoundRetries = 0;
                speedSoundOpened = false;
                speedSoundAppliedUtc = DateTime.UtcNow;
                speedSoundFailMessage = null;
                speedSoundFile = file;
                speedSoundStep = step!.Value;
                // Close сейчас, Source — на следующем тике: смена носителя без паузы не открывает
                // файл (квирк MediaElement, находка T106b 18.12.2026); тик доведёт открытие
                speedMedia.Close();
                speedSoundPendingSource = file;
            }
            else if (!speedSoundOpened
                && (DateTime.UtcNow - speedSoundAppliedUtc).TotalSeconds > SpeedSoundOpenTimeoutSec)
            {
                if (speedSoundRetries < SpeedSoundOpenRetries)
                {
                    // события открытия нет — переоткрываем, как сторож музыки (T91): Close,
                    // Source следующим тиком; после лимита цель помечается неудачей
                    speedSoundRetries++;
                    speedSoundAppliedUtc = DateTime.UtcNow;
                    speedSoundFailMessage = "нет события открытия за 3 с, переоткрываю " + speedSoundRetries.ToString(CultureInfo.InvariantCulture);
                    speedMedia.Close();
                    speedSoundPendingSource = file;
                }
                else
                {
                    // открытие не случилось за таймаут и лимит: носитель звучит (S10),
                    // та же цель больше не переоткрывается, чтобы не зациклить тик
                    speedSoundFailedFile = file;
                    speedSoundFailedStep = step!.Value;
                    speedSoundFailMessage = "нет события открытия за 3 с ×" + SpeedSoundOpenRetries.ToString(CultureInfo.InvariantCulture);
                    RemoveSpeedSound();
                    return;
                }
            }

            media.IsMuted = true; // носитель беззвучен, звучит подготовленный файл (S9)
            UpdateSoundStatusLine();
        }

        /// <summary>Снять подготовленный звук (T106b, S10, S12): второй элемент останавливается
        /// и закрывается, носитель снова звучит. Идемпотентен: без активного подготовленного
        /// звука ничего не трогает.</summary>
        private void RemoveSpeedSound()
        {
            if (speedSoundFile == null && speedMedia.Source == null && !media.IsMuted)
            {
                UpdateSoundStatusLine();
                return;
            }

            speedSoundFile = null;
            speedSoundStep = 1.0;
            speedSoundOpened = false;
            speedSoundRetries = 0;
            speedSoundPendingSource = null;
            speedMedia.Stop();
            speedMedia.Close();
            speedMedia.Source = null;
            media.IsMuted = false; // носитель снова звучит
            UpdateSoundStatusLine();
        }

        /// <summary>Тик ведения подготовленного звука (T106b, S9): сначала ApplySpeedSound —
        /// признак и переходы одним методом (запись сменилась, ступень сменилась, файл исчез);
        /// дальше второй элемент следует за временем трека. Его позиция равна времени трека,
        /// делённому на ступень: файл вариантов ступени s растянут 1/s (длится srcDur/s), его
        /// позиция v содержит исходник в точке v·s, поэтому слышимый момент совпадает с треком
        /// при v = t/s; расхождение больше 0,1 секунды — позиция устанавливается. Носитель
        /// играет, а второй стоит — второй запускается; носитель стоит (пауза, конец, ветка
        /// хвоста часов после MediaEnded музыки, носитель не открылся) — второй на паузе.
        /// Программные установки позиции носителя (тур, состояния снимков) подхватываются тем
        /// же исправлением на тике.</summary>
        private void TrackSpeedSound()
        {
            // отложенное открытие (квирк смены носителя) — до ApplySpeedSound: Source ставится
            // тиком, следующим за закрытием, чтобы конвейер успел освободиться
            if (speedSoundPendingSource != null)
            {
                var pending = speedSoundPendingSource;
                speedSoundPendingSource = null;
                speedMedia.Source = new Uri(pending);
                speedMedia.Play();
                RestartDiag("тик-пуск-второго", "файл=" + Path.GetFileName(pending));
            }

            ApplySpeedSound();
            if (speedSoundFile == null || !speedSoundOpened)
            {
                return; // не активен или ещё открывается
            }

            if (!mediaOk || paused || musicEnded)
            {
                RestartDiag("тик-пауза-второго", string.Empty);
                speedMedia.Pause(); // носитель стоит — второй стоит (у хвоста часов файл уже закончился)
                return;
            }

            var expected = ClockSeconds() / speedSoundStep;
            if (Math.Abs(speedMedia.Position.TotalSeconds - expected) > 0.1)
            {
                var wasPos = speedMedia.Position.TotalSeconds;
                RestartDiag("тик-поправка", "clock=" + ClockSeconds().ToString("0.000", CultureInfo.InvariantCulture)
                    + " ожидаемая=" + expected.ToString("0.000", CultureInfo.InvariantCulture)
                    + " была=" + wasPos.ToString("0.000", CultureInfo.InvariantCulture)
                    + " станет=" + Math.Max(0.0, expected).ToString("0.000", CultureInfo.InvariantCulture));
                speedMedia.Position = TimeSpan.FromSeconds(Math.Max(0.0, expected));
            }

            // носитель играет: второй играет тоже; у конца своего файла стоит (дальше тишина, S4)
            if (!MediaQuirks.IsAtEnd(speedMedia.Position, speedMedia.NaturalDuration))
            {
                speedMedia.Play();
            }
        }

        /// <summary>Игровая ступень текущей скорости (T106b): совпадение с GameChrome.SpeedSteps
        /// в пределах 0,001; ступень 1 и скорости отладочного ползунка вне ступеней — null
        /// (подготовленный звук не активен, звук носителя с изменением тона, S10).</summary>
        private double? SpeedSoundStep()
        {
            foreach (var (_, step) in GameChrome.SpeedSteps)
            {
                if (Math.Abs(speedFactor - step) <= 0.001)
                {
                    return Math.Abs(step - 1.0) <= 0.001 ? null : step;
                }
            }

            return null;
        }

        /// <summary>Каталог ступени (T106b): имена каталогов с точкой (0.5), инвариантно к
        /// культуре и без хвостового нуля: 0.5 -> «0.5», 1.5 -> «1.5», 2 -> «2».</summary>
        private static string SpeedStepDir(double step) => step.ToString("0.##", CultureInfo.InvariantCulture);

        /// <summary>Имя файла вариантов записи (T106b, контракт 1): запись с музыкой файлом —
        /// имя файла музыки без каталога и расширения; запись с видео — имя пьесы mXXN из имени
        /// записи тем же регулярным выражением, что в FindMusic. Имени нет — null.</summary>
        private string? SpeedSoundName()
        {
            if (currentMusicFile != null)
            {
                return Path.GetFileNameWithoutExtension(currentMusicFile);
            }

            var m = Regex.Match(opts.Seq, "(?:^|_)(m[A-Z]{2}\\d)(?:_|$)");
            return m.Success ? m.Groups[1].Value : null;
        }

        /// <summary>Подпись звука в отладочной полосе (T106b, S10): «Звук: подготовленный файл,
        /// 0,5×» при активном подготовленном звуке, «Звук носителя, тон изменён» на скорости
        /// не 1 без файла, на ступени 1 подписи нет.</summary>
        private void UpdateSoundStatusLine()
        {
            string text;
            if (speedSoundFile != null)
            {
                text = "Звук: подготовленный файл, " + SpeedStepDir(speedSoundStep).Replace('.', ',') + "×";
            }
            else if (Math.Abs(speedFactor - 1.0) > 0.001)
            {
                text = "Звук носителя, тон изменён";
            }
            else
            {
                text = string.Empty; // ступень 1: подписи нет
            }

            if (soundValue.Text != text)
            {
                soundValue.Text = text;
            }
        }

        private static int NearestUserId(SkeletonFrame frame, string trackerId)
        {
            var root = Topology.Root(trackerId);
            var best = -1;
            var bestZ = double.MaxValue;
            foreach (var u in frame.Users)
            {
                foreach (var j in u.Joints)
                {
                    if (j.Name == root && Math.Abs(j.Z) < bestZ)
                    {
                        bestZ = Math.Abs(j.Z);
                        best = u.Id;
                    }
                }
            }

            return best;
        }

        /// <summary>Значения параметра --tracker: kinect, nuitrack-native, nuitrack-ai (nuitrack то же, что nuitrack-ai).</summary>
        private static int IndexOfTracker(string name) => name == "nuitrack-native" ? 1 : name == "nuitrack" || name == "nuitrack-ai" ? 2 : 0;

        private string SelectedKey => trackerBox.SelectedIndex == 2 ? "nuitrack-ai" : trackerBox.SelectedIndex == 1 ? "nuitrack-native" : "kinect";

        private async Task OnTrackerChanged()
        {
            if (busy || !wantRunning)
            {
                return;
            }

            trialRestarts = 0; // смена трекера — новый отсчёт сторожа триала (T19)
            trialRestartLimitHit = false;
            trialDeadSince = null;
            await StopAsync();
            ResetBodyCalibration(); // калибровка ноги и пол сбрасываются только при смене трекера (T19)
            await StartAsync();
        }

        private async Task OnSensorButton()
        {
            if (busy)
            {
                return;
            }

            // ручной Стоп/Старт сбрасывает сторож триала (T19): счётчик перезапусков, лимит, окно смерти
            trialRestarts = 0;
            trialRestartLimitHit = false;
            trialDeadSince = null;
            if (wantRunning)
            {
                wantRunning = false;
                await StopAsync();
            }
            else
            {
                wantRunning = true;
                await StartAsync();
            }
        }

        /// <summary>Запись сессии по кнопке (контракт trial, Integration): data/captures/&lt;время&gt;_&lt;трекер&gt;_trial_&lt;секвенция&gt;.</summary>
        private void ToggleRecord()
        {
            if (recorder == null)
            {
                var s = session;
                if (s == null)
                {
                    SetStatus("Запись невозможна: сенсор не запущен.");
                    return;
                }

                var dir = Path.Combine(RepoRoot(), "data", "captures", DateTime.Now.ToString("yyyyMMdd-HHmmss") + "_" + s.Key + "_trial_" + opts.Seq);
                recorder = LiveRecorder.Start(s.Source, dir, "trial_" + opts.Seq, s.Version, s.Key == "nuitrack-ai" ? "CNN_HPE" : null);
                recordButton.Content = "Стоп записи";
                SetStatus("Запись: " + recorder.Path);
                return;
            }

            var frames = StopRecorder();
            SetStatus("Запись остановлена: " + frames + " кадров.");
        }

        private int StopRecorder()
        {
            var r = recorder;
            recorder = null;
            recordButton.Content = "Запись";
            try
            {
                return r?.Stop() ?? 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        /// <summary>
        /// Сторож сессии Nuitrack-триала (T19): триальная лицензия убивает сессию каждые 3 минуты —
        /// скелетный поток замирает, призрак пользователя стоит. Только для nuitrack-трекеров
        /// (SelectedKey содержит «nuitrack»): сессия запущена (wantRunning && session != null) и
        /// SkeletonFps &lt; 0.5 дольше 5 с при Elapsed &gt; 20 с (грейс: нейросеть nuitrack-ai грузится
        /// несколько секунд без кадров — старт смертью не считать). Kinect не трогается. Рестарт —
        /// однократный цикл Stop-&gt;Start с паузой 1 с, не более 10 подряд (T19); калибровка ноги и пол
        /// не сбрасываются, видео/оценка/эталон-призрак продолжают жить.
        /// </summary>
        private void WatchTrialSession()
        {
            if (trialRestarting || trialRestartLimitHit || busy || !wantRunning || session == null ||
                    opts.Replay != null || // конец записи (--replay, T111b) — не смерть сенсора, без рестарта
                    SelectedKey.IndexOf("nuitrack", StringComparison.Ordinal) < 0)
            {
                trialDeadSince = null;
                return;
            }

            var s = session;
            if (s.SkeletonFps >= TrialDeadFps || s.Elapsed.TotalSeconds <= TrialStartupGraceSec)
            {
                trialDeadSince = null; // поток жив либо ещё идёт стартовый грейс
                return;
            }

            trialDeadSince ??= DateTime.UtcNow;
            if ((DateTime.UtcNow - trialDeadSince.Value).TotalSeconds < TrialDeadSeconds)
            {
                return;
            }

            trialDeadSince = null;
            trialRestarting = true;
            trialRestarts++;
            _ = RestartTrialSessionAsync(trialRestarts);
        }

        /// <summary>Авто-рестарт умершей сессии триала (T19): пауза 1 с, Stop-&gt;Start. Счётчик за запуск
        /// окна; после лимита — сенсор остановлен и статус с приглашением включить вручную (ручной
        /// Стоп/Старт сбрасывает счётчик и лимит). Калибровку ноги и пол цикл не трогает.</summary>
        private async Task RestartTrialSessionAsync(int attempt)
        {
            try
            {
                if (busy || !wantRunning)
                {
                    return;
                }

                if (attempt > TrialRestartLimit)
                {
                    trialRestartLimitHit = true;
                    wantRunning = false;
                    await StopAsync();
                    SetStatus("Nuitrack-триал: лимит перезапусков, включите сенсор вручную.");
                    return;
                }

                SetStatus("Nuitrack-триал: перезапуск сессии (" + attempt.ToString(CultureInfo.InvariantCulture) + ")");
                await Task.Delay(TimeSpan.FromSeconds(1));
                if (busy || !wantRunning)
                {
                    return; // за паузу вмешался ручной Стоп/Старт или смена трекера — не мешаем
                }
                await StopAsync();
                await StartAsync();
                if (session != null)
                {
                    SetStatus("Nuitrack-триал: перезапуск сессии (" + attempt.ToString(CultureInfo.InvariantCulture) + ") выполнен.");
                }
            }
            catch (Exception ex)
            {
                SetStatus("Nuitrack-триал: ошибка перезапуска: " + ex.Message);
            }
            finally
            {
                trialRestarting = false;
            }
        }

        // --replay (specs/player/trial-replay.md, раздел «Игра», T111b): секунда записи по кадрам
        // источника (первый кадр записи — минимум DeviceTimeUs; ManualTime у ReplayPoseSource на
        // настоящих часах не идёт) и троттлинг строки отладки не чаще 4 раз в секунду
        private readonly object replayClockSync = new object();
        private double replayFirstUs = double.NaN;
        private double replayLastUs = double.NaN;
        private long lastReplayDebugTicks; // DateTime.UtcNow.Ticks: 250 мс = 2 500 000 тиков

        private void TrackReplayFrame(SkeletonFrame frame)
        {
            lock (replayClockSync)
            {
                if (double.IsNaN(replayFirstUs) || frame.DeviceTimeUs < replayFirstUs)
                {
                    replayFirstUs = frame.DeviceTimeUs;
                }

                replayLastUs = frame.DeviceTimeUs;
            }

            if (opts.Regress == "capture")
            {
                TrackCaptureGestures(); // протокол --regress capture (T111c): кадр записи в отдельный трекер жестов
            }
        }

        /// <summary>Секунда записи по последнему пришедшему кадру (T111b, T111c):
        /// (replayLastUs − replayFirstUs) / 1e6; кадра ещё не было — 0.</summary>
        private double ReplaySec()
        {
            lock (replayClockSync)
            {
                return double.IsNaN(replayFirstUs) || double.IsNaN(replayLastUs)
                    ? 0.0
                    : (replayLastUs - replayFirstUs) / 1e6;
            }
        }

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

        /// <summary>Плоскость экрана и размер окна для расчёта курсора протокола (T111c):
        /// тик окна снимает значения на потоке окна, поток кадров читает снимок.</summary>
        private void SnapshotCapturePlane()
        {
            if (opts.Regress != "capture")
            {
                return;
            }

            capturePlane = GestureScreenPlane();
            captureWidth = shell.ActualWidth;
            captureHeight = shell.ActualHeight;
        }

        /// <summary>Кадр записи в трекер протокола (T111c, поток кадров ReplayPoseSource): кивок и
        /// покачивание — строка на каждый кадр с событием, курсор — строка раз в 0,5 секунды записи,
        /// пока рука указывает; каждый кадр с указывающей рукой идёт в буфер (секунда, азимут,
        /// угол, x, y пикселей). WPF из этого потока не трогается: пиксели по снимку плоскости.</summary>
        private void TrackCaptureGestures()
        {
            var inv = CultureInfo.InvariantCulture;
            var sec = ReplaySec();
            captureLastFrameTicks = DateTime.UtcNow.Ticks;
            var pose = NearestPoseForGestures(); // поза первого человека кадра — тот же путь, что у жестов окна
            var frame = captureGestures.Update(sec, pose);
            string? nodLine = frame.Nod ? sec.ToString("0.00", inv) + " nod" : null;
            string? shakeLine = frame.Shake ? sec.ToString("0.00", inv) + " shake" : null;
            string? cursorLine = null;
            var sample = new CaptureCursorSample(sec, double.NaN, double.NaN, double.NaN, double.NaN);
            var hasSample = false;
            // T110h5: курсор честных метрик в долях окна (честными считаются только пары,
            // где обе точки внутри экрана); нет попадания луча в плоскость — NaN
            var uFrac = double.NaN;
            var vFrac = double.NaN;
            var plane = capturePlane;
            if (frame.Pointing.Hand != PointingHand.None && plane != null && captureWidth > 0 && captureHeight > 0)
            {
                // направление луча в градусах, как их считает трекер: азимут Atan2(vX, −vZ),
                // угол над горизонтом Atan2(vY, горизонтальная длина) по выданным плечу и запястью
                var v = frame.Pointing.Wrist - frame.Pointing.Shoulder;
                var az = Math.Atan2(v.X, -v.Z) * 180.0 / Math.PI;
                var el = Math.Atan2(v.Y, Math.Sqrt((v.X * v.X) + (v.Z * v.Z))) * 180.0 / Math.PI;
                var ray = new AimRay(frame.Pointing.Shoulder, v.Normalized());
                var hit = GestureMath.ToScreen(ray, plane, captureWidth, captureHeight);
                if (hit != null)
                {
                    uFrac = hit.Value.X / captureWidth;
                    vFrac = hit.Value.Y / captureHeight;
                    sample = new CaptureCursorSample(sec, az, el, hit.Value.X, hit.Value.Y);
                    hasSample = true;
                    if (captureCursorLastSec < 0 || sec - captureCursorLastSec >= 0.5)
                    {
                        captureCursorLastSec = sec;
                        cursorLine = sec.ToString("0.00", inv) + " cursor "
                            + hit.Value.X.ToString("0.0", inv) + " " + hit.Value.Y.ToString("0.0", inv) + " "
                            + az.ToString("0.0", inv) + " " + el.ToString("0.0", inv);
                    }
                }
            }

            // T110h5: кадр честных метрик — каждый кадр протокола, включая кадры без руки и без
            // попадания луча: по ним метрики восстанавливают сбросы наведения (пара не честная)
            var frameSample = new CursorFrameSample(sec, frame.Pointing.Hand, frame.Pointing.Directed,
                frame.Pointing.Shoulder, frame.Pointing.Wrist,
                frame.Pointing.RawShoulder, frame.Pointing.RawWrist, uFrac, vFrac);

            lock (captureSync)
            {
                if (nodLine != null)
                {
                    captureEvents.Add(nodLine);
                    captureNodSecs.Add(sec);
                }

                if (shakeLine != null)
                {
                    captureEvents.Add(shakeLine);
                    captureShakeSecs.Add(sec);
                }

                if (cursorLine != null)
                {
                    captureEvents.Add(cursorLine);
                }

                if (hasSample)
                {
                    captureCursorBuffer.Add(sample);
                }

                captureCursorFrames.Add(frameSample); // честные метрики курсора (T110h5)
            }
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

            /// <summary>Числа и счётчики кадров строки «cursor:» (спека trial-replay, «pointing»):
            /// спокойные кадры — доля шагов больше 10 пикселей, 99-й процентиль шага, размах
            /// выданного направления за 1 секунду (p90); кадры движения — отставание выданного
            /// направления от центрированного среднего (p90). Пустой буфер — нули.</summary>
            public static CursorMetrics ComputeCursorMetrics(IReadOnlyList<CaptureCursorSample> samples)
            {
                var metrics = new CursorMetrics();
                var speeds = MeanSpeedsDegPerSec(samples);
                var calmSteps = new List<double>();
                var calmOver = 0;
                var spread = new List<double>();
                var lag = new List<double>();
                for (var i = 0; i < samples.Count; i++)
                {
                    var speed = speeds[i];
                    var isCalm = !double.IsNaN(speed) && speed < CalmSpeedDegPerSec;
                    var isMove = !double.IsNaN(speed) && speed > MoveSpeedDegPerSec;
                    if (isCalm)
                    {
                        metrics.CalmCount++;
                        if (i > 0)
                        {
                            var step = Math.Sqrt(
                                Math.Pow(samples[i].XPx - samples[i - 1].XPx, 2)
                                + Math.Pow(samples[i].YPx - samples[i - 1].YPx, 2));
                            calmSteps.Add(step);
                            if (step > StepOverPx)
                            {
                                calmOver++;
                            }
                        }

                        var later = SampleNear(samples, i, MeanWindowHalfSec);
                        var earlier = SampleNear(samples, i, -MeanWindowHalfSec);
                        if (later >= 0 && earlier >= 0)
                        {
                            spread.Add(Math.Abs(WrapDegrees(samples[later].AzimuthDeg - samples[earlier].AzimuthDeg)));
                        }
                    }
                    else if (isMove)
                    {
                        metrics.MoveCount++;
                        var mean = CenteredMeanAzimuthDeg(
                            samples, samples[i].Sec - MeanWindowHalfSec, samples[i].Sec + MeanWindowHalfSec,
                            samples[i].AzimuthDeg);
                        if (!double.IsNaN(mean))
                        {
                            lag.Add(Math.Abs(WrapDegrees(samples[i].AzimuthDeg - mean)));
                        }
                    }
                }

                metrics.StepCount = calmSteps.Count;
                metrics.ShareStepsOverPx = calmSteps.Count == 0 ? 0.0 : (double)calmOver / calmSteps.Count;
                metrics.StepP99Px = Percentile(calmSteps, 0.99);
                metrics.SpreadP90Deg = Percentile(spread, 0.90);
                metrics.LagP90Deg = Percentile(lag, 0.90);
                return metrics;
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

        /// <summary>Строка отладки игры по записи (T111b): «запись: &lt;имя файла&gt; · &lt;секунда&gt; с
        /// из &lt;длительность&gt; · людей в кадре: N» в статусной строке — там же, где окно показывает
        /// прочие отладочные сведения (SayDebug/SetStatus), не чаще 4 раз в секунду. Без --replay
        /// и без запущенной сессии статусную строку не трогает.</summary>
        private void UpdateReplayDebug()
        {
            var s = session;
            var nowTicks = DateTime.UtcNow.Ticks;
            if (s == null || opts.Replay == null || lastReplayDebugTicks + 2_500_000 > nowTicks)
            {
                return;
            }

            double sec = ReplaySec(); // секунда записи по последнему кадру (T111b, T111c)

            var duration = s.Source is ReplayPoseSource replay ? replay.DurationSec : 0;
            var people = s.Latest?.Users.Count ?? 0;
            var inv = CultureInfo.InvariantCulture;
            SetStatus("запись: " + Path.GetFileName(opts.Replay)
                + " · " + sec.ToString("0.0", inv) + " с из " + duration.ToString("0.0", inv)
                + " · людей в кадре: " + people.ToString(inv));
            lastReplayDebugTicks = nowTicks;
        }

        private async Task StartAsync()
        {
            busy = true;
            trackerBox.IsEnabled = false;
            sensorButton.IsEnabled = false;
            var key = SelectedKey;
            SetStatus(key == "nuitrack-ai" ? "Запускаю Nuitrack AI (загрузка нейросети, несколько секунд)..." : key == "nuitrack-native" ? "Запускаю Nuitrack нативный..." : "Запускаю Kinect SDK...");
            PlayerSession? created = null;
            string? error = null;
            await Task.Run(() =>
            {
                try
                {
                    // --replay (specs/player/trial-replay.md, раздел «Игра», T111b): источник кадров —
                    // запись, не сенсор; ошибка чтения записи показывается здесь же, как ошибка сенсора
                    created = opts.Replay != null
                        ? PlayerSession.CreateReplay(opts.Replay, opts.ReplaySpeed, opts.ReplayLoop)
                        : PlayerSession.Create(key);
                    created.Start();
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                    try
                    {
                        created?.Dispose();
                    }
                    catch (Exception)
                    {
                        // освобождение после неудачного старта, ошибка уже сохранена
                    }

                    created = null;
                }
            });
            if (error != null || created == null)
            {
                wantRunning = false;
                session = null;
                preGame.SetSensor(false); // «Перезаписать мерки» недоступна (S67, T71)
                SetStatus("Сенсор не запустился: " + (error ?? "неизвестная ошибка") + " (видео и эталон-призрак продолжают идти)");
                sensorButton.Content = "Старт сенсора";
            }
            else
            {
                session = created;
                created.Source.FrameReceived += TrackFloorY; // T17: FloorY с сырых кадров сенсора
                created.Source.FrameReceived += TrackReplayFrame; // строка отладки --replay (T111b)
                lock (replayClockSync)
                {
                    replayFirstUs = double.NaN; // новый запуск записи — секунда с первого кадра
                    replayLastUs = double.NaN;
                }
                preGame.SetSensor(true); // «Перезаписать мерки» доступна (S67, T71)
                sensorButton.Content = "Стоп сенсора";
                // S29: статус описывает текущий режим окна, а не всегда «пробу»
                SetStatus(mode == AppMode.Scene
                    ? "Сцена сенсора: трекер " + key + ". Скелеты всех людей, виды спереди и сверху."
                    : "Идёт проба: " + opts.Seq + ", трекер " + key + ".");
            }

            busy = false;
            trackerBox.IsEnabled = true;
            sensorButton.IsEnabled = true;
        }

        private async Task StopAsync()
        {
            busy = true;
            trackerBox.IsEnabled = false;
            sensorButton.IsEnabled = false;
            SetStatus("Останавливаю сенсор...");
            StopRecorder();
            var old = session;
            session = null;
            preGame.SetSensor(false); // «Перезаписать мерки» недоступна (S67, T71)
            if (old != null)
            {
                old.Source.FrameReceived -= TrackFloorY;
            }

            lock (floorYSync)
            {
                rawFloorY = null; // сенсор остановлен — пол снова от лодыжек или «оцениваю»
            }
            await Task.Run(() =>
            {
                try
                {
                    old?.Dispose();
                }
                catch (Exception)
                {
                    // сенсор уже освобождён или недоступен
                }
            });
            ghost.SetUser(null, null);
            sensorButton.Content = "Старт сенсора";
            if (!wantRunning)
            {
                SetStatus("Сенсор остановлен.");
            }

            busy = false;
            trackerBox.IsEnabled = true;
            sensorButton.IsEnabled = true;
        }

        private void StopNow()
        {
            AppendAttemptsForAll(done: false, sec: ClockSeconds()); // прерванная попытка до остановки сенсора (trial-history, раздел 2; вдвоём — по записи игроку каждому, T107d)
            timer.Stop();
            countdownTimer.Stop();
            RemoveSpeedSound(); // закрытие окна: второй элемент останавливается и закрывается (T106b)
            media2.Close(); // закрытие окна: носитель второго вида тоже закрывается (T109zb)
            StopRecorder();
            advisor?.StopNow(); // модель останавливается с окном (trial-history, раздел 5, T103d2b)
            advisor?.Dispose();
            var old = session;
            if (old != null)
            {
                old.Source.FrameReceived -= TrackFloorY;
            }

            try
            {
                old?.Dispose();
            }
            catch (Exception)
            {
                // закрытие окна
            }

            session = null;
            preGame.SetSensor(false); // окно закрыто, «Перезаписать мерки» недоступна (S67, T71)
            lock (floorYSync)
            {
                rawFloorY = null;
            }
        }

        private string? FindVideo(string? fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return null;
            }

            var root = RepoRoot();
            var direct = Path.Combine(root, "data", "aist", "video", "10M", fileName);
            if (File.Exists(direct))
            {
                return direct;
            }

            var dir = Path.Combine(root, "data", "aist", "video");
            if (Directory.Exists(dir))
            {
                foreach (var f in Directory.EnumerateFiles(dir, fileName, SearchOption.AllDirectories))
                {
                    return f;
                }
            }

            return null;
        }

        /// <summary>Музыка записи (specs/player/trial-sound.md, раздел 1, T91): часть имени записи
        /// вида mXXN (например, mLO1) даёт файл data/aist/audio/wav/mXXN.wav от корня репозитория;
        /// токена в имени или файла нет — null.</summary>
        private static string? FindMusic(string seq)
        {
            var m = Regex.Match(seq, "(?:^|_)(m[A-Z]{2}\\d)(?:_|$)");
            if (!m.Success)
            {
                return null;
            }

            var path = Path.Combine(RepoRoot(), "data", "aist", "audio", "wav", m.Groups[1].Value + ".wav");
            return File.Exists(path) ? path : null;
        }

        /// <summary>Музыка записи из строки каталога игры (specs/player/trial-catalog.md, раздел 1,
        /// токен music=): путь от корня репозитория у записи с этим именем, когда файл существует;
        /// записи нет в каталоге, токена нет или файла нет — null.</summary>
        private string? MusicFromCatalog(string seq)
        {
            var entry = catalog.FirstOrDefault(e => e.Seq == seq);
            if (entry == null || string.IsNullOrEmpty(entry.Music))
            {
                return null;
            }

            var path = Path.Combine(RepoRoot(), entry.Music);
            return File.Exists(path) ? path : null;
        }

        private static string RepoRoot()
        {
            var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "DanceLab.sln")))
            {
                dir = dir.Parent;
            }

            return dir?.FullName ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        }

        /// <summary>Визуальная приёмка: --shot файл.png [--shot-after сек], после снимка окно закрывается.</summary>
        private async Task ShotIfRequested()
        {
            var shot = opts.ShotPath;
            if (shot == null)
            {
                return;
            }

            await Task.Delay(TimeSpan.FromSeconds(opts.ShotAfterSec));
            var full = Path.IsPathRooted(shot) ? shot : Path.Combine(RepoRoot(), shot);
            ApplyGameStateForShot();
            // слой должен успеть разложиться и доиграть анимацию, иначе на снимке его нет (S57)
            await Task.Delay(TimeSpan.FromMilliseconds(600));
            SavePng(full);
            Close();
        }

        /// <summary>Состояние игрового экрана на снимке (S57, --game-state): пауза, отсчёт, карточка результатов или меню ракурса.</summary>
        private void ApplyGameStateForShot()
        {
            switch (opts.GameState)
            {
                case "pause":
                    // пауза открывает меню паузы (S103, T109le): планшет с четырьмя кнопками
                    if (mediaOk && !paused)
                    {
                        media.Pause();
                        paused = true;
                    }
                    UpdatePlayButton();
                    SetPauseMenu(true);
                    break;
                case "pause-menu":
                    // то же состояние под явным именем (S103, T109le)
                    if (mediaOk && !paused)
                    {
                        media.Pause();
                        paused = true;
                    }
                    UpdatePlayButton();
                    SetPauseMenu(true);
                    break;
                case "camera-view-pause":
                case "camera":
                    // экран положений на паузе (S148, T109le; прежнее имя camera — экран
                    // положений вместо кольца): пауза с меню и поверх — экран «Ракурс»
                    if (mediaOk && !paused)
                    {
                        media.Pause();
                        paused = true;
                    }
                    UpdatePlayButton();
                    SetPauseMenu(true);
                    OpenPauseCameraScreens();
                    break;
                case "two-views":
                case "two-views-no-video":
                    // два ракурса эталона на снимке (S131-S133, T109zb): панель показывается даже
                    // без --views 2; no-video отличается записью без файла видео — второй вид
                    // сам уходит в призрак (ApplySecondViewSource), носитель на паузе для снимка
                    SetViewCount(2);
                    if (mediaOk && !paused)
                    {
                        media.Pause();
                        paused = true;
                    }

                    UpdatePlayButton();
                    break;
                case "countdown":
                    StartAttempt();
                    countdownRemaining = 3;
                    countdownText.Text = "3";
                    game.ShowCountdown(3);
                    break;
                case "final":
                    if (mediaOk && !paused)
                    {
                        media.Pause();
                        paused = true;
                    }
                    ShowFinalOverlay();
                    break;
                case "gesture-pause":
                {
                    // снимок жеста на паузе (S83, редакция 2; T109le): курсор под рукой на
                    // «К треках» меню паузы, ореолы целей показаны, часы жестов потом стоят
                    if (mediaOk && !paused)
                    {
                        media.Pause();
                        paused = true;
                    }

                    UpdatePlayButton();
                    SetPauseMenu(true);
                    shell.UpdateLayout();
                    var tracks = FindButtonByText(game.PauseMenuRoot!, "К трекам");
                    if (tracks != null)
                    {
                        var aim = GestureAimAt(tracks);
                        DriveGestures(GesturePointAt(aim.X, aim.Y), 9);
                        gesturesFrozen = true;
                    }

                    break;
                }
                case "stop-pose":
                    // поза остановки на снимке (S101, T109le): трек идёт, синтетический кадр
                    // StopPoseDemo.Pose() уже подан при старте окна (удержание идёт с открытия
                    // носителя) — к моменту снимка до паузы остаётся мало; пауза с меню придёт
                    // через HoldSec после старта удержания
                    if (mediaOk && paused)
                    {
                        media.Play();
                        paused = false;
                    }
                    UpdatePlayButton();
                    break;
                case "start-gate":
                    // Ожидание начальной позы (S104, T109n; T109lm по снимку): суррогат сессии
                    // и кадр эталона из середины танца как кадр игрока — тот же приём, что в
                    // блоке ожидания RunUiRegression и правка T109lk: стойка StopPoseDemo
                    // проходит правило «встал» по среднему отклонению и закрывала ожидание
                    // отсчётом. Ожидание открыто, носитель на нуле и стоит, отсчёта нет,
                    // подсказку называет несовпадающие конечности на каждом тике
                    // UpdateStartGateTick
                    startGateSessionDemo = true;
                    startGateDemoFrame = track!.Sample(TrackDurationSec() * 0.5);
                    RestartFromZero(viaStartGate: true);
                    UpdateStartGateTick();
                    UpdatePlayButton();
                    break;
                case "preview":
                    // Режим показа (S106, T109o2): носитель уже играет с нуля (прямой пуск без
                    // состояния — запись грузится при старте окна), надпись «Показ» и кнопка
                    // «Остановить показ»; оценка не считается (сенсора на снимке нет)
                    previewMode = true;
                    game.SetPreview(true);
                    break;
            }

            UpdateGameChrome(ClockSeconds());
        }

        /// <summary>
        /// Тур ракурсов (S34, T35, часть 2): один запуск без сенсора обходит камеры записи с файлами,
        /// на каждый момент и множитель «Кадр» ставит видео на паузу, прокручивает сглаживание кадра
        /// с шагом тика за 3 с до момента, снимает панели видео и сцены в лист «девять ракурсов»
        /// sheet-z&lt;Z&gt;-t&lt;T&gt;.png и пишет строку числового отчёта в tour.tsv; ход тура — в tour.log.
        /// Таймер окна остановлен: кадр, призрак и HUD обновляются только командами тура.
        /// TourExitCode: 0 — PASS, 1 — FAIL; окно закрывается в конце тура.
        /// </summary>
        private async Task RunTourAsync()
        {
            var inv = CultureInfo.InvariantCulture;
            var seqDir = RepoPath(Path.Combine(opts.Tour!, opts.Seq));
            var logPath = Path.Combine(seqDir, "tour.log");
            var tsvPath = Path.Combine(seqDir, "tour.tsv");
            var log = new List<string>();
            var failures = new List<string>();

            // старый tour.log удаляется до первых записей в лог: ранние WARN этого запуска
            // не должны дописаться в файл прошлого прогона и потеряться при удалении
            if (File.Exists(logPath))
            {
                File.Delete(logPath);
            }

            // лог пишется построчно, порциями по несколько строк
            void FlushLog()
            {
                if (log.Count > 0)
                {
                    File.AppendAllLines(logPath, log);
                    log.Clear();
                }
            }

            void Say(string line)
            {
                log.Add(line);
                if (log.Count >= 4)
                {
                    FlushLog();
                }
            }

            try
            {
                if (track == null)
                {
                    // каталог записи не создаётся: своего лога у записи нет, строка провала
                    // идёт в журнал ошибок набора каталога тура
                    TourExitCode = 1;
                    File.AppendAllText(
                        RepoPath(Path.Combine(opts.Tour!, "tour-set-errors.log")),
                        opts.Seq + ": RESULT: FAIL: эталон не загрузился" + Environment.NewLine);
                    Close();
                    return;
                }

                Directory.CreateDirectory(seqDir); // каталог записи только при загрузившемся эталоне

                timer.Stop();
                if (uiMode != UiMode.Debug) { SetUiMode(UiMode.Debug); } // тур всегда работает в отладке (S57)
                media.Pause();
                paused = true;
                UpdatePlayButton();
                if (speedSoundFile != null)
                {
                    speedMedia.Pause(); // тур ставит носитель на паузу — и второй (T106b); тиков нет
                }

                var canonicalPath = Path.Combine(RepoRoot(), "data", "derived", "trial", opts.Seq + ".canonical.json");
                var source = ReadCanonicalSource(canonicalPath);

                // моменты тура: из --tour-times либо пять равномерных точек от длительности эталона
                // (последний кадр track.Frames; совсем короткая запись — минимум 0.4 с)
                var duration = track.Frames.Count > 0 ? track.Frames[track.Frames.Count - 1].TSec : 0;
                if (duration < 0.4)
                {
                    duration = 0.4;
                }

                var moments = opts.TourTimes ?? TourSchedule.Times(duration, 5);
                var zooms = opts.TourZooms ?? new double[] { 1.0, 2.0, 3.0 };
                Say("seq=" + opts.Seq + " source=" + source + " moments=" + JoinNums(moments, inv) + " zooms=" + JoinNums(zooms, inv));

                // камеры с файлами видео: имя track.Video с заменённым кодом камеры (как в SwitchAngle)
                var camFiles = new List<(string Cam, string VideoPath)>();
                var videoName = track.Video;
                if (videoName != null && Regex.IsMatch(videoName, "c\\d\\d"))
                {
                    var camMatch = Regex.Match(videoName, "c\\d\\d");
                    for (var i = 1; i <= 9; i++)
                    {
                        var cam = "c" + i.ToString("00", inv);
                        var name = videoName.Remove(camMatch.Index, camMatch.Length).Insert(camMatch.Index, cam);
                        var path = FindVideo(name);
                        if (path == null)
                        {
                            Say("WARN камера " + cam + ": нет файла видео");
                            continue;
                        }

                        camFiles.Add((cam, path));
                    }
                }
                else
                {
                    for (var i = 1; i <= 9; i++)
                    {
                        Say("WARN камера c" + i.ToString("00", inv) + ": нет файла видео");
                    }
                }

                var noVideo = camFiles.Count == 0;
                if (noVideo)
                {
                    Say("видео нет ни у одной камеры: тур без видео, сцена в запасном широком виде");
                }

                // каждый запуск тура начинает отчёт заново: заголовок tour.tsv пишется всегда,
                // tour.log удалён в начале метода, чтобы дописывание строк шло с начала
                File.WriteAllText(tsvPath, string.Join("\t", TourTsvColumns) + Environment.NewLine);

                // кадры листов по ключу (момент, множитель), собираются за весь обход камер
                var shots = new Dictionary<(double T, double Z), List<(string Cam, BitmapSource? Video, BitmapSource Scene)>>();

                foreach (var (cam, videoPath) in camFiles)
                {
                    currentCamera = cam;
                    ghost.CameraYawRad = YawRad(cam);
                    mediaOk = false;
                    media.Source = new Uri(videoPath);
                    media.Play();
                    var opened = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15));
                    if (!opened)
                    {
                        Say("FAIL камера " + cam + ": видео не открылось за 15 с");
                        failures.Add("камера " + cam + ": видео не открылось за 15 с");
                        continue;
                    }

                    media.Pause();
                    var rows = new List<string>();
                    foreach (var t in moments)
                    {
                        var waited = await SeekTourMomentAsync(t, noVideo);
                        if (waited > 750)
                        {
                            Say("кадр ждал " + waited + " мс (" + cam + ", t=" + t.ToString(inv) + ")");
                        }

                        foreach (var z in zooms)
                        {
                            rows.Add(await TourZoomStepAsync(cam, t, z, source, noVideo, shots));
                        }

                        FlushLog();
                    }

                    File.AppendAllLines(tsvPath, rows);
                    var minOpaque = MinSceneOpaquePx(rows);
                    Say("камера " + cam + ": " + moments.Count + " моментов, " + zooms.Count + " зумов, "
                        + rows.Count + " строк, sceneOpaquePx минимум " + minOpaque.ToString(inv));
                    if (minOpaque == 0)
                    {
                        failures.Add("камера " + cam + ": кадр сцены пуст");
                    }
                }

                if (noVideo)
                {
                    // режим без видео: строки по (момент, множитель) с пустым cam и пустыми столбцами рамки
                    var rows = new List<string>();
                    foreach (var t in moments)
                    {
                        var waited = await SeekTourMomentAsync(t, noVideo);
                        foreach (var z in zooms)
                        {
                            rows.Add(await TourZoomStepAsync(string.Empty, t, z, source, noVideo, shots));
                        }

                        FlushLog();
                    }

                    File.AppendAllLines(tsvPath, rows);
                    Say("без видео: " + moments.Count + " моментов, " + zooms.Count + " зумов, " + rows.Count + " строк");
                }

                FlushLog();

                // листы после обхода всех камер: сетка 3 на 3 по камерам на каждый (момент, множитель)
                foreach (var t in moments)
                {
                    foreach (var z in zooms)
                    {
                        if (shots.TryGetValue((t, z), out var cells) && cells.Count > 0)
                        {
                            SaveTourSheet(seqDir, opts.Seq, source, t, z, cells, inv);
                        }
                    }
                }

                TourExitCode = failures.Count == 0 ? 0 : 1;
                Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            }
            catch (Exception ex)
            {
                TourExitCode = 1;
                Say("RESULT: FAIL: " + ex.GetType().Name + ": " + ex.Message);
            }

            try
            {
                FlushLog();
            }
            catch (Exception)
            {
                TourExitCode = 1; // лог не записался: вердикт тура недоказуем, считаем тур проваленным
            }

            Close();
        }

        /// <summary>Перемотка тура (S34) на момент с ожиданием смены кадра видео: после перемотки
        /// тур ждёт смены кадра видео (S34, с 2026-12-14: тур run3 снял в одном ракурсе кадр
        /// предыдущего момента), снимки панели каждые 250 мс, не дольше 2000 мс, продолжать после
        /// первого отличного снимка. Возвращает, сколько миллисекунд ждали после перемотки
        /// (0 без видео). Вызывается один раз на (камера, момент); зумы момента обходятся
        /// без повторной перемотки.</summary>
        private async Task<int> SeekTourMomentAsync(double t, bool noVideo)
        {
            if (noVideo)
            {
                return 0;
            }

            var before = CaptureElement(videoPanel);
            var beforeHash = before == null ? 0 : ImageHash(before);

            var sw = System.Diagnostics.Stopwatch.StartNew();
            media.Position = TimeSpan.FromSeconds(t);
            while (sw.ElapsedMilliseconds < 2000)
            {
                await Task.Delay(250);
                var now = CaptureElement(videoPanel);
                if (now != null && ImageHash(now) != beforeHash)
                {
                    break; // кадр сменился
                }
            }

            return (int)sw.ElapsedMilliseconds;
        }

        /// <summary>Дёшевый хеш пикселей снимка для сравнения двух кадров одной панели: снимок
        /// приводится к Bgra32 (FormatConvertedBitmap, если формат другой), пиксели копируются в
        /// массив байт, FNV-1a по каждому четвёртому байту (синий канал — содержимое кадра, альфа у
        /// непрозрачного рендера постоянна и смены кадра не покажет); любое исключение даёт 0.</summary>
        private static int ImageHash(BitmapSource bmp)
        {
            try
            {
                if (bmp.Format != PixelFormats.Bgra32)
                {
                    bmp = new FormatConvertedBitmap(bmp, PixelFormats.Bgra32, null, 0);
                }

                var pixels = new byte[bmp.PixelWidth * bmp.PixelHeight * 4];
                bmp.CopyPixels(pixels, bmp.PixelWidth * 4, 0);
                unchecked
                {
                    var hash = (int)2166136261;
                    for (var i = 0; i < pixels.Length; i += 4)
                    {
                        hash = (hash ^ pixels[i]) * 16777619;
                    }

                    return hash;
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }

        /// <summary>Шаг тура на (камера, момент, множитель) после перемотки момента: множитель
        /// слайдера, прогон сглаживания (свежий FrameFollower, сброс кадра сцены, 90 тиков
        /// по 1/30 с от t−3 с), HUD и компоновка, снимки панелей видео и сцены в shots, строка отчёта.</summary>
        private async Task<string> TourZoomStepAsync(string cam, double t, double z, string source, bool noVideo,
                Dictionary<(double T, double Z), List<(string Cam, BitmapSource? Video, BitmapSource Scene)>> shots)
        {
            var inv = CultureInfo.InvariantCulture;

            zoomSlider.Value = z;

            // прогон сглаживания: свежий следящий кадр, сброс кадра сцены, тики от t−3 с до t
            follower = new FrameFollower(camTracks);
            ghost.ResetFrame();
            var last = (Zoom: 1.0, PanX: 0.0, PanY: 0.0, Box: default(ScreenBox));
            for (var k = 0; k <= 89; k++)
            {
                var tt = Math.Max(0, t - 3.0 + k / 30.0);
                last = StepVideoFrame(tt);
                ghost.SetReference(track!.Sample(tt));
            }

            UpdateHud(t);
            UpdateLayout();

            // GhostCanvas не успевает отрисоваться до снимка: ожидание диспетчера не
            // гарантирует проход отрисовки окна (WPF рендерит по своему таймеру) —
            // ждём несколько кадров отрисовки (250 мс при 60 Гц)
            ghost.InvalidateVisual();
            await Task.Delay(250);

            var videoShot = CaptureElement(videoPanel);
            var sceneShot = CaptureElement(ghostPanel)!;

            // число непрозрачных пикселей кадра сцены (альфа > 0): 0 — призрак и HUD не отрисовались
            var sceneOpaquePx = CountOpaquePixels(sceneShot);
            if (!shots.TryGetValue((t, z), out var cells))
            {
                cells = new List<(string Cam, BitmapSource? Video, BitmapSource Scene)>();
                shots[(t, z)] = cells;
            }

            if (noVideo)
            {
                // одна сцена на (момент, множитель) — в листе идёт в ячейки всех девяти камер
                for (var i = 1; i <= 9; i++)
                {
                    cells.Add(("c" + i.ToString("00", inv), null, sceneShot));
                }
            }
            else
            {
                cells.Add((cam, videoShot, sceneShot));
            }

            return BuildTourRow(cam, t, z, source, last, inv, sceneOpaquePx);
        }

        /// <summary>Строка tour.tsv (S34): числа InvariantCulture «0.###», пустое поле — значения нет.
        /// Рамка cur* — bbox текущего кадра cams.json этой камеры (без расширения по времени и без
        /// запаса обуви) тем же отображением, что строит FrameFollower; ghost* — ReferenceBounds;
        /// feetDy — низ габарита призрака минус линия ног танцора, пересчитанная в панель сцены;
        /// sceneOpaquePx — число непрозрачных пикселей кадра сцены; curRootDx — корень танцора
        /// текущего кадра cams.json тем же отображением минус половина ширины окна; ghostRootDx —
        /// проекция корня эталон-призрака (ReferenceRootX) минус половина ширины панели сцены.</summary>
        private string BuildTourRow(string cam, double t, double z, string source,
                (double Zoom, double PanX, double PanY, ScreenBox Box) step, CultureInfo inv, int sceneOpaquePx)
        {
            string Num(double v) => v.ToString("0.###", inv);

            var target = follower.LastTarget;
            var winW = media.ActualWidth;
            var winH = videoPanel.ActualHeight;
            var videoW = (double)media.NaturalVideoWidth;
            var videoH = (double)media.NaturalVideoHeight;
            var hasVideo = videoOk && mediaOk && videoW > 0 && winW > 0 && winH > 0;
            var panAtLimitX = target.MaxPanX > 0 && Math.Abs(step.PanX) >= target.MaxPanX - 0.5;
            var panAtLimitY = target.MaxPanY > 0 && Math.Abs(step.PanY) >= target.MaxPanY - 0.5;

            var boxLeft = string.Empty;
            var boxTop = string.Empty;
            var boxRight = string.Empty;
            var boxBottom = string.Empty;
            var feetY = string.Empty;
            var boxCenterDx = string.Empty;
            if (step.Box.IsValid)
            {
                boxLeft = Num(step.Box.Left);
                boxTop = Num(step.Box.Top);
                boxRight = Num(step.Box.Right);
                boxBottom = Num(step.Box.Bottom);
                feetY = Num(step.Box.FeetY);
                boxCenterDx = Num(step.Box.CenterX - (winW / 2.0));
            }

            var curLeft = string.Empty;
            var curTop = string.Empty;
            var curRight = string.Empty;
            var curBottom = string.Empty;
            var curRootDx = string.Empty;
            if (hasVideo && cam.Length > 0 && camTracks.TryGetValue(cam, out var camTrack)
                    && camTrack.TryGetBox(t, 0.0, out var cur))
            {
                var s = Math.Min(winW / videoW, winH / videoH);
                curLeft = Num((winW / 2.0) + ((cur.UMin - (videoW / 2.0)) * s * step.Zoom) + step.PanX);
                curTop = Num((winH / 2.0) + ((cur.VMin - (videoH / 2.0)) * s * step.Zoom) + step.PanY);
                curRight = Num((winW / 2.0) + ((cur.UMax - (videoW / 2.0)) * s * step.Zoom) + step.PanX);
                curBottom = Num((winH / 2.0) + ((cur.VMax - (videoH / 2.0)) * s * step.Zoom) + step.PanY);

                // корень танцора кадра ровно t: то же отображение, z — итоговый зум шага (step.Zoom)
                if (camTrack.TryGetRoot(t, out var root))
                {
                    curRootDx = Num(((root.U - (videoW / 2.0)) * s * step.Zoom) + step.PanX);
                }
            }

            var bounds = ghost.ReferenceBounds();
            var ghostLeft = string.Empty;
            var ghostTop = string.Empty;
            var ghostRight = string.Empty;
            var ghostBottom = string.Empty;
            var feetDy = string.Empty;
            if (!bounds.IsEmpty && winH > 0)
            {
                ghostLeft = Num(bounds.Left);
                ghostTop = Num(bounds.Top);
                ghostRight = Num(bounds.Right);
                ghostBottom = Num(bounds.Bottom);
                var gh = ghostPanel.ActualHeight;
                feetDy = Num(bounds.Bottom - (step.Box.FeetY * (gh / winH)));
            }

            // проекция корня эталон-призрака относительно центра панели сцены; эталона нет — NaN
            var ghostRootDx = string.Empty;
            var rootX = ghost.ReferenceRootX();
            var panelW = ghostPanel.ActualWidth;
            if (!double.IsNaN(rootX) && panelW > 0)
            {
                ghostRootDx = Num(rootX - (panelW / 2.0));
            }

            var cols = new[]
            {
                opts.Seq, source, cam, Num(t), Num(z), Num(step.Zoom), Num(target.ZAutoTarget),
                Num(step.PanX), Num(step.PanY),
                panAtLimitX ? "1" : "0", panAtLimitY ? "1" : "0",
                Num(winW), Num(winH), Num(videoW), Num(videoH),
                boxLeft, boxTop, boxRight, boxBottom, feetY, boxCenterDx,
                curLeft, curTop, curRight, curBottom,
                ghostLeft, ghostTop, ghostRight, ghostBottom, feetDy,
                sceneOpaquePx.ToString(inv),
                curRootDx, ghostRootDx,
            };
            return string.Join("\t", cols);
        }

        /// <summary>Минимум столбца sceneOpaquePx по строкам tour.tsv; нет ни одного числа — 0.
        /// Столбец ищется по имени в TourTsvColumns: он больше не последний (дальше curRootDx и
        /// ghostRootDx, S34/E54).</summary>
        private static int MinSceneOpaquePx(IEnumerable<string> rows)
        {
            var opaqueIndex = Array.IndexOf(TourTsvColumns, "sceneOpaquePx");
            var min = int.MaxValue;
            foreach (var row in rows)
            {
                var cols = row.Split('\t');
                if (cols.Length > opaqueIndex && int.TryParse(cols[opaqueIndex], out var v) && v < min)
                {
                    min = v;
                }
            }

            return min == int.MaxValue ? 0 : min;
        }

        /// <summary>Лист «девять ракурсов» sheet-z&lt;Z&gt;-t&lt;T&gt;.png (S34): фон #0A0B0E, строка-заголовок,
        /// сетка 3 на 3 по камерам, в ячейке подпись камеры и кадры видео и сцены по 300 px шириной
        /// (высота по пропорции исходника), в режиме без видео — только кадр сцены; зазоры 8 px.</summary>
        private static void SaveTourSheet(string dir, string seq, string source, double t, double z,
                List<(string Cam, BitmapSource? Video, BitmapSource Scene)> cells, CultureInfo inv)
        {
            const double FrameW = 300.0;
            const double Gap = 8.0;
            const double CaptionH = 16.0;
            const double HeaderH = 24.0;
            var columns = 3;

            double FrameH(BitmapSource bmp) => bmp.PixelWidth > 0 ? FrameW * bmp.PixelHeight / bmp.PixelWidth : FrameW * 9.0 / 16.0;

            // камеры по порядку номера слева направо и сверху вниз
            var ordered = new List<(string Cam, BitmapSource? Video, BitmapSource Scene)>(cells);
            ordered.Sort((a, b) => string.CompareOrdinal(a.Cam, b.Cam));

            // высоты строк по самой высокой ячейке строки, верха строк, итоговый размер листа
            var rowHeights = new double[columns];
            for (var i = 0; i < ordered.Count; i++)
            {
                var frameH = Math.Max(
                    ordered[i].Video == null ? 0 : FrameH(ordered[i].Video!),
                    FrameH(ordered[i].Scene));
                rowHeights[i / columns] = Math.Max(rowHeights[i / columns], CaptionH + frameH);
            }

            var rowTops = new double[columns];
            var y = HeaderH + Gap;
            for (var r = 0; r < columns; r++)
            {
                rowTops[r] = y;
                y += rowHeights[r] + Gap;
            }

            var cellW = ordered.Count > 0 && ordered[0].Video != null ? (2 * FrameW) + Gap : FrameW;
            var width = (4 * Gap) + (columns * cellW);
            var height = y;

            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0x0A, 0x0B, 0x0E)), null, new Rect(0, 0, width, height));
                var header = new FormattedText(
                    seq + "  источник " + source + "  Кадр x" + z.ToString("0.0", inv) + "  t=" + t.ToString("0.0", inv) + " с",
                    inv, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 14, Brushes.White, 1.0);
                dc.DrawText(header, new Point(Gap, 4));

                var caption = new Typeface("Segoe UI");
                for (var i = 0; i < ordered.Count; i++)
                {
                    var x0 = Gap + ((i % columns) * (cellW + Gap));
                    var y0 = rowTops[i / columns];
                    dc.DrawText(new FormattedText(ordered[i].Cam, inv, FlowDirection.LeftToRight, caption, 12, Brushes.White, 1.0),
                        new Point(x0, y0));

                    var frameY = y0 + CaptionH;
                    if (ordered[i].Video != null)
                    {
                        dc.DrawImage(ordered[i].Video, new Rect(x0, frameY, FrameW, FrameH(ordered[i].Video!)));
                        dc.DrawImage(ordered[i].Scene, new Rect(x0 + FrameW + Gap, frameY, FrameW, FrameH(ordered[i].Scene)));
                    }
                    else
                    {
                        dc.DrawImage(ordered[i].Scene, new Rect(x0, frameY, FrameW, FrameH(ordered[i].Scene)));
                    }
                }
            }

            var bmp = new RenderTargetBitmap((int)Math.Round(width), (int)Math.Round(height), 96, 96, PixelFormats.Pbgra32);
            bmp.Render(dv);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            var path = Path.Combine(dir, "sheet-z" + z.ToString("0.0", inv) + "-t" + t.ToString("0.0", inv) + ".png");
            using (var fs = File.Create(path))
            {
                enc.Save(fs);
            }
        }

        /// <summary>Снимок элемента в PNG-совместимый BitmapSource (панели тура); пустой элемент — null.
        /// Рендер через VisualBrush: RenderTargetBitmap.Render(элемент-потомок) рисует содержимое со
        /// сдвигом VisualOffset элемента внутри окна — панель сцены (вторая колонка сетки) уезжала
        /// целиком за границы снимка, кадр выходил пустым; кисть же рисует содержимое от (0, 0).</summary>
        private static BitmapSource? CaptureElement(FrameworkElement element)
        {
            var w = (int)Math.Round(element.ActualWidth);
            var h = (int)Math.Round(element.ActualHeight);
            if (w <= 0 || h <= 0)
            {
                return null;
            }

            var rect = new System.Windows.Shapes.Rectangle
            {
                Width = w,
                Height = h,
                Fill = new VisualBrush(element),
            };
            rect.Measure(new Size(w, h));
            rect.Arrange(new Rect(0, 0, w, h));

            var bmp = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(rect);
            bmp.Freeze();
            return bmp;
        }

        /// <summary>Число непрозрачных пикселей кадра (байт альфы, каждый четвёртый, больше 0); null — 0.</summary>
        private static int CountOpaquePixels(BitmapSource? bmp)
        {
            if (bmp == null)
            {
                return 0;
            }

            var pixels = new byte[bmp.PixelWidth * bmp.PixelHeight * 4];
            bmp.CopyPixels(pixels, bmp.PixelWidth * 4, 0);
            var count = 0;
            for (var i = 3; i < pixels.Length; i += 4)
            {
                if (pixels[i] > 0)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Поле source из canonical.json записи (как LoadCamRoot — JsonDocument); нет поля — пусто.</summary>
        private static string ReadCanonicalSource(string path)
        {
            try
            {
                using var stream = File.OpenRead(path);
                using var doc = JsonDocument.Parse(stream);
                return doc.RootElement.TryGetProperty("source", out var s) && s.ValueKind == JsonValueKind.String
                        ? s.GetString() ?? string.Empty
                        : string.Empty;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>Список чисел через запятую для строки tour.log (InvariantCulture, одна десятая минимум).</summary>
        private static string JoinNums(IEnumerable<double> values, CultureInfo inv)
        {
            var parts = new List<string>();
            foreach (var v in values)
            {
                parts.Add(v.ToString("0.0#", inv));
            }

            return string.Join(",", parts);
        }

        /// <summary>Рендер содержимого окна в PNG (используется --shot и --regress media).</summary>
        private void SavePng(string full)
        {
            var dir = Path.GetDirectoryName(full);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var content = (FrameworkElement)Content;
            var bmp = new RenderTargetBitmap((int)content.ActualWidth, (int)content.ActualHeight, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(content);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            using (var fs = File.Create(full))
            {
                enc.Save(fs);
            }
        }

        /// <summary>
        /// Регрессионный сценарий медиа-quirks MediaElement (T23, аудит P2.13, --regress media), один запуск
        /// окна: открытие видео и звуковая дорожка (specs/player/trial-sound.md, раздел 6, T91) → старт
        /// (R с нуля, чтобы конец трека не наступил посреди сценария) → пауза Space на 1.5 с →
        /// плей → скорость 2.0 слайдером на 1 с (два замера позиции против замера при 1.0) → обратно 1.0 →
        /// R-рестарт → конец трека (MediaEnded) → Space на конце (quirk: Play с конца — должен рестартовать
        /// с нуля, ветка TogglePlay) → 1 с → Space (пауза) → скриншот data/preview/trial-regress-media.png.
        /// Каждый шаг пишет в лог data/preview/trial-regress-media.log позицию и paused; утверждения —
        /// позиция &lt; 1 с после каждого рестарта и после Space на конце, скорость x2 по двум замерам —
        /// дают PASS/FAIL в лог и статус. Клавиши идут по реальному пути обработки окна
        /// (RaiseEvent PreviewKeyDown), слайдер — программно. Выход: exit 0, вердикт — в логе и статусе.
        /// </summary>
        private async Task RunMediaRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new List<string>();
            var failures = new List<string>();
            void Say(string line) => log.Add("[" + DateTime.Now.ToString("HH:mm:ss.fff", inv) + "] " + line);
            void Assert(bool ok, string name, string detail)
            {
                Say("ASSERT " + name + ": " + (ok ? "PASS" : "FAIL") + " (" + detail + ")");
                if (!ok)
                {
                    failures.Add(name + " (" + detail + ")");
                }
            }

            Say("regress media: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");
            try
            {
                // старт: открыть видео и рестарт с нуля — известное исходное состояние (позиция 0, идёт)
                var opened = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15));
                Assert(opened, "видео открылось", opened ? "mediaOk=True, duration=" + Dur() : "таймаут 15 с, mediaOk=False");
                Assert(media.HasAudio, "у видео есть звуковая дорожка",
                    "HasAudio=" + media.HasAudio + ", HasVideo=" + media.HasVideo);

                // два ракурса эталона (specs/player/trial-reference-views.md, S131, T109zb): при
                // --views 2 загружены оба носителя, через 2 с расхождение позиций не больше 0,1 с
                if (viewCount == 2)
                {
                    Assert(secondViewPanel.Visibility == Visibility.Visible,
                        "панель второго вида показана при --views 2", "панель=" + secondViewPanel.Visibility);
                    Assert(media2.Visibility == Visibility.Visible,
                        "носитель второго вида видим у записи с видео", "media2=" + media2.Visibility);
                    var opened2 = await WaitFor(() => media2Ok, TimeSpan.FromSeconds(15));
                    Say("шаг=второй-вид media2=" + (currentVideoFile2 ?? "нет") + " media2Ok=" + media2Ok
                        + " второй=" + secondViewCorrections.ToString(inv));
                    Assert(opened2, "второй носитель открылся", opened2
                        ? "media2Ok=True, файл=" + Path.GetFileName(currentVideoFile2 ?? string.Empty)
                        : "таймаут 15 с, media2Ok=False, source=" + media2.Source);
                    await Task.Delay(2000);
                    var driftViews = Math.Abs((media2.Position - media.Position).TotalSeconds);
                    Say("шаг=второй-вид-расхождение pos=" + media.Position.TotalSeconds.ToString("0.000", inv)
                        + " pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv)
                        + " расхождение=" + driftViews.ToString("0.000", inv)
                        + " второй=" + secondViewCorrections.ToString(inv));
                    Assert(driftViews <= 0.1, "расхождение видов не больше 0,1 с (S131)",
                        "расхождение=" + driftViews.ToString("0.000", inv) + "s (допуск 0.1), второй="
                        + secondViewCorrections.ToString(inv));
                }

                SendKey(Key.R);
                await Task.Delay(300);
                Say("шаг=старт(R) pos=" + Pos() + "s paused=" + paused + " duration=" + Dur());
                Assert(media.Position.TotalSeconds < 1.0, "после старт-R позиция<1с", "pos=" + Pos() + "s");

                // пауза Space на 1.5 с
                SendKey(Key.Space);
                await Task.Delay(200);
                var pausedBySpace = paused;
                var pos2AtPause = viewCount == 2 && media2Ok ? media2.Position.TotalSeconds : double.NaN;
                await Task.Delay(1500);
                Say("шаг=пауза(Space) pos=" + Pos() + "s paused=" + paused
                    + (double.IsNaN(pos2AtPause) ? string.Empty : " pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv)));
                Assert(pausedBySpace, "Space ставит паузу", "paused=" + pausedBySpace);
                Assert(media.Position.TotalSeconds >= 0.0 && paused, "позиция на паузе зафиксирована", "pos=" + Pos() + "s paused=" + paused);
                if (!double.IsNaN(pos2AtPause))
                {
                    Assert(paused && Math.Abs(media2.Position.TotalSeconds - pos2AtPause) < 0.02,
                        "пауза останавливает оба вида (S131)",
                        "pos2 на паузе=" + pos2AtPause.ToString("0.000", inv) + "s через 1.5с="
                        + media2.Position.TotalSeconds.ToString("0.000", inv) + "s");
                }

                // плей
                SendKey(Key.Space);
                await Task.Delay(300);
                Say("шаг=плей(Space) pos=" + Pos() + "s paused=" + paused);
                Assert(!paused, "Space снимает паузу", "paused=" + paused);

                // замер 1: прирост позиции за 1 с при скорости 1.0
                var a0 = media.Position.TotalSeconds;
                await Task.Delay(1000);
                var delta1 = media.Position.TotalSeconds - a0;
                Say("замер1 скорость=1.0 delta=" + delta1.ToString("0.000", inv) + "s");

                // скорость 2.0 (слайдер программно), замер 2 за ту же стеночную 1 с
                speedSlider.Value = 2.0;
                await Task.Delay(200);
                Say("шаг=скорость2.0 SpeedRatio=" + media.SpeedRatio.ToString("0.0", inv));
                var b0 = media.Position.TotalSeconds;
                await Task.Delay(1000);
                var delta2 = media.Position.TotalSeconds - b0;
                Assert(media.SpeedRatio == 2.0, "SpeedRatio=2.0 на лету", "SpeedRatio=" + media.SpeedRatio.ToString("0.000", inv));
                var ratio = delta1 > 0.05 ? delta2 / delta1 : double.NaN;
                Assert(!double.IsNaN(ratio) && ratio >= 1.5 && ratio <= 2.5,
                    "скорость x2 по двум замерам",
                    "delta1=" + delta1.ToString("0.000", inv) + "s delta2=" + delta2.ToString("0.000", inv) + "s ratio=" + ratio.ToString("0.00", inv));
                Say("шаг=скорость2.0-замер2 delta=" + delta2.ToString("0.000", inv) + "s ratio=" + ratio.ToString("0.00", inv));

                // обратно 1.0
                speedSlider.Value = 1.0;
                await Task.Delay(200);
                Say("шаг=скорость1.0 SpeedRatio=" + media.SpeedRatio.ToString("0.0", inv));
                Assert(media.SpeedRatio == 1.0, "скорость вернулась к 1.0", "SpeedRatio=" + media.SpeedRatio.ToString("0.000", inv));

                // R-рестарт
                SendKey(Key.R);
                await Task.Delay(300);
                Say("шаг=рестарт(R) pos=" + Pos() + "s paused=" + paused
                    + (viewCount == 2 && media2Ok ? " pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv) : string.Empty));
                Assert(media.Position.TotalSeconds < 1.0, "после R-рестарта позиция<1с", "pos=" + Pos() + "s");
                if (viewCount == 2 && media2Ok)
                {
                    Assert(!paused && media2.Position.TotalSeconds < 1.0,
                        "«Сначала» ставит оба вида на ноль (S131)",
                        "paused=" + paused + ", pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv) + "s");
                }

                // конец трека: MediaEnded ставит paused у конца
                var ended = await WaitFor(() => paused && MediaQuirks.IsAtEnd(media.Position, media.NaturalDuration), TimeSpan.FromSeconds(20));
                Say("шаг=конецТрека pos=" + Pos() + "s paused=" + paused + " duration=" + Dur());
                Assert(ended, "MediaEnded наступил", ended ? "paused=True у конца" : "таймаут 20 с, paused=" + paused + " pos=" + Pos() + "s");

                // Space на конце: quirk Play-с-конца — ветка TogglePlay должна рестартовать с нуля
                SendKey(Key.Space);
                await Task.Delay(300);
                Say("шаг=Space-на-конце pos=" + Pos() + "s paused=" + paused);
                Assert(media.Position.TotalSeconds < 1.0, "после MediaEnded+Space позиция<1с", "pos=" + Pos() + "s");

                await Task.Delay(1000);
                SendKey(Key.Space);
                await Task.Delay(200);
                Say("шаг=пауза-после-рестарта(Space) pos=" + Pos() + "s paused=" + paused);
                Assert(paused, "финальный Space ставит паузу", "paused=" + paused);

                // подготовленный звук (T106b, S9, S12): на ступени 0.5 видео беззвучно, второй
                // элемент играет 0.5/mLO5.wav и следует за временем трека; возврат на ступень 1
                // возвращает звук видео. Позиция v файла вариантов ступени s содержит исходник
                // в точке v·s (вариант растянут 1/s и играет со скоростью 1), поэтому следование —
                // это v = t/s; эквивалентная проверка S9: |v·s − t| ≤ 0,1 с. Файл готовит
                // music_speed.py (render --only mLO1,mLO5)
                var v05Media = Path.Combine(RepoRoot(), "data", "derived", "music-speed", "0.5", "mLO5.wav");
                var variantReady = File.Exists(v05Media);
                Assert(variantReady, "файл вариантов готов",
                    variantReady
                        ? "0.5/mLO5.wav на месте"
                        : "нет data/derived/music-speed/0.5/mLO5.wav; подготовка из корня репозитория: "
                          + "PYTHONIOENCODING=utf-8 tools/aist_import/.venv/Scripts/python.exe tools/aist_import/music_speed.py render --only mLO1,mLO5 --jobs 4");
                if (variantReady)
                {
                    // известное исходное состояние: рестарт с нуля на скорости 1, затем смена
                    // скорости на лету — тот же путь, что в шаге «скорость 2.0» выше
                    SendKey(Key.R);
                    await Task.Delay(300);
                    speedSlider.Value = 0.5;
                    var appliedM = await WaitFor(() => speedSoundFile == v05Media && speedSoundOpened, TimeSpan.FromSeconds(5));
                    Say("шаг=ступень0.5 файл=" + (speedSoundFile ?? "нет") + " muted=" + media.IsMuted
                        + " отказ=" + (speedSoundFailMessage ?? "нет"));
                    Assert(appliedM && speedSoundFile == v05Media, "ступень 0.5: открыт файл 0.5/mLO5.wav",
                        appliedM ? "speedSound=" + speedSoundFile : "таймаут 5 с, speedSound=" + (speedSoundFile ?? "нет")
                            + ", отказ=" + (speedSoundFailMessage ?? "нет"));
                    Assert(media.IsMuted, "ступень 0.5: видео беззвучно", "IsMuted=" + media.IsMuted);

                    await Task.Delay(700);
                    var rowM = new List<string>();
                    var driftM = double.NaN;
                    for (var i = 0; i < 10; i++)
                    {
                        await Task.Delay(100);
                        var v = speedMedia.Position.TotalSeconds;
                        var t = ClockSeconds();
                        driftM = Math.Abs(v - t / 0.5);
                        rowM.Add("v=" + v.ToString("0.000", inv) + " t=" + t.ToString("0.000", inv)
                            + " расх=" + driftM.ToString("0.000", inv));
                    }

                    Say("шаг=ступень0.5-ряд " + string.Join(" | ", rowM));
                    Assert(driftM <= 0.1, "ступень 0.5: второй следует за временем трека",
                        "расхождение v и t/0.5=" + driftM.ToString("0.000", inv) + "s (допуск 0.1)");

                    speedSlider.Value = 1.0;
                    await Task.Delay(300);
                    Say("шаг=ступень1 speedSound=" + (speedSoundFile ?? "нет") + " muted=" + media.IsMuted);
                    Assert(speedSoundFile == null && speedMedia.Source == null, "ступень 1: второй закрыт",
                        "speedSound=" + (speedSoundFile ?? "нет") + ", source="
                        + (speedMedia.Source == null ? "нет" : speedMedia.Source.ToString()));
                    Assert(!media.IsMuted, "ступень 1: звук видео вернулся", "IsMuted=" + media.IsMuted);
                }

                // один ракурс (specs/player/trial-reference-views.md, S136, T109zb): панель скрыта,
                // второй носитель закрыт и больше не ведётся; основной вид не меняется (S135)
                if (viewCount == 2)
                {
                    SetViewCount(1);
                    await Task.Delay(300);
                    Say("шаг=один-ракурс панель=" + secondViewPanel.Visibility + " media2Ok=" + media2Ok
                        + " source=" + (media2.Source == null ? "нет" : "есть") + " pos=" + Pos() + "s paused=" + paused);
                    Assert(secondViewPanel.Visibility == Visibility.Collapsed,
                        "1 ракурс: панель второго вида скрыта", "панель=" + secondViewPanel.Visibility);
                    Assert(!media2Ok && media2.Source == null,
                        "1 ракурс: второй носитель закрыт (S136)",
                        "media2Ok=" + media2Ok + ", source=" + (media2.Source == null ? "нет" : media2.Source.ToString()));
                    Assert(mediaOk && !paused, "1 ракурс: основной вид продолжает играть (S135)",
                        "mediaOk=" + mediaOk + ", paused=" + paused);
                }
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс media: PASS."
                : "Регресс media: FAIL — " + failures[0]);
            File.AppendAllLines(RepoPath("data/preview/trial-regress-media.log"), log);
            SavePng(RepoPath("data/preview/trial-regress-media.png"));
            Close();
        }

        /// <summary>
        /// Регрессионный сценарий музыки записи без видео (specs/player/trial-sound.md, раздел 6, T91,
        /// --regress music), один запуск окна: носитель открылся (событие открытия) → есть звук и нет
        /// изображения → часы трека идут от носителя (расхождение не больше 0.05 с, время растёт) →
        /// призрак идёт (кадр эталона по времени трека меняется) → пауза держит позицию 0.5 с →
        /// продолжение с того же места → скорость 0.5 замедляет (прирост 0.5 с за 1 с, допуск 0.15) →
        /// перемотка времени к концу эталона завершает запись (итог показан, музыка на паузе).
        /// Каждый шаг пишет в лог data/preview/trial-regress-music.log время трека и позицию носителя;
        /// клавиши идут по реальному пути обработки окна (RaiseEvent PreviewKeyDown), слайдер —
        /// программно. Выход: окно закрывается, вердикт — в логе и статусе.
        /// </summary>
        private async Task RunMusicRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new List<string>();
            var failures = new List<string>();
            void Say(string line) => log.Add("[" + DateTime.Now.ToString("HH:mm:ss.fff", inv) + "] " + line);
            void Assert(bool ok, string name, string detail)
            {
                Say("ASSERT " + name + ": " + (ok ? "PASS" : "FAIL") + " (" + detail + ")");
                if (!ok)
                {
                    failures.Add(name + " (" + detail + ")");
                }
            }

            string Clock() => ClockSeconds().ToString("0.000", inv);
            string Pos() => media.Position.TotalSeconds.ToString("0.000", inv);

            // метка кадра эталона в текущий момент часов трека: сумма направлений костей и корня —
            // число, меняющееся от позы к позе
            double FrameMark()
            {
                var f = track!.Sample(ClockSeconds());
                var sum = f.RootForward + f.RootSide + f.RootHeight;
                foreach (var b in f.Bones)
                {
                    sum += b;
                }

                return sum;
            }

            Say("regress music: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");
            try
            {
                if (track == null)
                {
                    throw new InvalidOperationException("эталон не загружен (track=null)");
                }

                // 1: носитель открылся (событие открытия пришло)
                var opened = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15));
                Assert(opened, "носитель открылся", opened
                    ? "mediaOk=True, duration=" + Dur()
                    : "таймаут 15 с, mediaOk=False, source=" + media.Source + ", HasAudio=" + media.HasAudio);

                // 2: есть звук и нет изображения
                Assert(media.HasAudio && !media.HasVideo, "есть звук и нет изображения",
                    "HasAudio=" + media.HasAudio + ", HasVideo=" + media.HasVideo);

                // старт с нуля — известное исходное состояние (позиция 0, идёт)
                SendKey(Key.R);
                await Task.Delay(300);
                Say("шаг=старт(R) clock=" + Clock() + "s pos=" + Pos() + "s paused=" + paused);

                // 3: часы трека идут от носителя: расхождение не больше 0.05 с, время растёт
                var clock0 = ClockSeconds();
                await Task.Delay(500);
                var clock1 = ClockSeconds();
                var pos1 = media.Position.TotalSeconds;
                Assert(clock1 > clock0 && Math.Abs(clock1 - pos1) <= 0.05, "часы трека идут от носителя",
                    "clock=" + Clock() + "s pos=" + Pos() + "s расхождение=" + Math.Abs(clock1 - pos1).ToString("0.000", inv) + "s");

                // 4: призрак идёт: кадр эталона по времени трека меняется
                var mark0 = FrameMark();
                var t0 = ClockSeconds();
                await Task.Delay(700);
                var mark1 = FrameMark();
                var t1 = ClockSeconds();
                Say("шаг=призрак кадр0 t=" + t0.ToString("0.000", inv) + "s mark=" + mark0.ToString("0.0000", inv)
                    + " | кадр1 t=" + t1.ToString("0.000", inv) + "s mark=" + mark1.ToString("0.0000", inv));
                Assert(t1 > t0 && Math.Abs(mark1 - mark0) > 0.0001, "призрак идёт: кадр эталона меняется",
                    "mark0=" + mark0.ToString("0.0000", inv) + " (t=" + t0.ToString("0.000", inv) + "s) mark1="
                    + mark1.ToString("0.0000", inv) + " (t=" + t1.ToString("0.000", inv) + "s)");

                // 5: пауза останавливает музыку: позиция не меняется за 0.5 с
                SendKey(Key.Space);
                await Task.Delay(200);
                var posAtPause = media.Position.TotalSeconds;
                await Task.Delay(500);
                Say("шаг=пауза(Space) pos=" + Pos() + "s paused=" + paused);
                Assert(paused && Math.Abs(media.Position.TotalSeconds - posAtPause) < 0.02, "пауза останавливает музыку",
                    "pos на паузе=" + posAtPause.ToString("0.000", inv) + "s через 0.5с=" + Pos() + "s");

                // 6: продолжение идёт с того же места
                SendKey(Key.Space);
                await Task.Delay(300);
                Say("шаг=плей(Space) pos=" + Pos() + "s paused=" + paused);
                Assert(!paused && media.Position.TotalSeconds >= posAtPause - 0.001, "продолжение идёт с того же места",
                    "pos=" + Pos() + "s было на паузе=" + posAtPause.ToString("0.000", inv) + "s");

                // 7: скорость 0.5 действует: за 1 с позиция носителя растёт на 0.5 с (допуск 0.15).
                // Выдержка 700 мс после ползунка: применение SpeedRatio звуковым трактом Windows
                // может запаздывать до ~0.5 с, замер начатый раньше ловит старую скорость.
                // Всю паузу (около 1.7 с) пишем позицию каждые 100 мс — ряд в лог для диагноза.
                speedSlider.Value = 0.5;
                Say("шаг=скорость0.5 SpeedRatio=" + media.SpeedRatio.ToString("0.0", inv));
                var row = new List<string>();
                double s0 = 0, s1 = 0;
                for (var i = 0; i < 17; i++)
                {
                    await Task.Delay(100);
                    var pos = media.Position.TotalSeconds;
                    row.Add(pos.ToString("0.000", inv));
                    if (i == 6)
                    {
                        s0 = pos; // точка отсчёта: 700 мс после установки ползунка
                    }

                    if (i == 16)
                    {
                        s1 = pos; // конец замера: 1000 мс после точки отсчёта
                    }
                }

                Say("шаг=скорость0.5-ряд pos=" + string.Join(" ", row));
                var delta = s1 - s0;
                Say("шаг=скорость0.5-замер delta=" + delta.ToString("0.000", inv) + "s за 1 с");
                Assert(delta >= 0.35 && delta <= 0.65, "скорость 0.5 действует",
                    "delta=" + delta.ToString("0.000", inv) + "s за 1 с (ожидалось 0.5±0.15)");
                speedSlider.Value = 1.0;
                await Task.Delay(200);

                // 8: конец движения завершает запись: перемотка времени к концу эталона —
                // итог показан и музыка на паузе (тот же путь, что конец видео, T91)
                var lastT = track.Frames[track.Frames.Count - 1].TSec;
                Say("шаг=перемотка-к-концу-эталона t=" + lastT.ToString("0.00", inv) + "s duration=" + Dur());
                media.Position = TimeSpan.FromSeconds(Math.Max(0.0, lastT - 0.5));
                var finished = await WaitFor(() => finalShown && paused, TimeSpan.FromSeconds(10));
                Say("шаг=конецДвижения clock=" + Clock() + "s pos=" + Pos() + "s paused=" + paused
                    + " finalShown=" + finalShown);
                Assert(finished, "конец движения завершает запись",
                    finished
                        ? "итог показан, paused=True, clock=" + Clock() + "s, эталон=" + lastT.ToString("0.00", inv) + "s"
                        : "таймаут 10 с, finalShown=" + finalShown + ", paused=" + paused + ", pos=" + Pos() + "s");

                // 10+: подготовленный звук игровых ступеней (specs/player/trial-sound.md, раздел 6,
                // T106b): на ступени 0.5 звучит файл вариантов 0.5/mLO1.wav, носитель
                // беззвучен и идёт со скоростью ступени, второй элемент следует за временем трека
                // (S9); пауза, продолжение и «Сначала» действуют на оба; на ступени 2 — файл
                // 2/mLO1.wav; на отладочном ползунке 0.7 и на ступени 1 второй закрыт, носитель
                // звучит. Позиция v файла вариантов ступени s содержит исходник в точке v·s
                // (вариант растянут 1/s и играет со скоростью 1), поэтому следование — это
                // v = t/s; эквивалентная проверка S9: |v·s − t| ≤ 0,1 с. Файлы готовит
                // music_speed.py (render --only mLO1,mLO5)
                var v05Path = Path.Combine(RepoRoot(), "data", "derived", "music-speed", "0.5", "mLO1.wav");
                var v2Path = Path.Combine(RepoRoot(), "data", "derived", "music-speed", "2", "mLO1.wav");
                var variantsReady = File.Exists(v05Path) && File.Exists(v2Path);
                Assert(variantsReady, "файл вариантов готов",
                    variantsReady
                        ? "0.5/mLO1.wav и 2/mLO1.wav на месте"
                        : "нет data/derived/music-speed/{0.5,2}/mLO1.wav; подготовка из корня репозитория: "
                          + "PYTHONIOENCODING=utf-8 tools/aist_import/.venv/Scripts/python.exe tools/aist_import/music_speed.py render --only mLO1,mLO5 --jobs 4");
                if (variantsReady)
                {
                    // известное исходное состояние: рестарт с нуля на скорости 1 (носитель идёт),
                    // затем смена скорости на лету — тот же путь, что в шаге «скорость 0.5» выше
                    HideFinalOverlay();
                    SendKey(Key.R);
                    await Task.Delay(300);
                    speedSlider.Value = 0.5;
                    var applied05 = await WaitFor(() => speedSoundFile == v05Path && speedSoundOpened, TimeSpan.FromSeconds(5));
                    Say("шаг=ступень0.5 файл=" + (speedSoundFile ?? "нет") + " muted=" + media.IsMuted
                        + " speedRatio=" + media.SpeedRatio.ToString("0.00", inv)
                        + " speedMediaRatio=" + speedMedia.SpeedRatio.ToString("0.00", inv)
                        + " отказ=" + (speedSoundFailMessage ?? "нет"));
                    Assert(applied05 && speedSoundFile == v05Path, "ступень 0.5: открыт файл 0.5/mLO1.wav",
                        applied05 ? "speedSound=" + speedSoundFile : "таймаут 5 с, speedSound=" + (speedSoundFile ?? "нет")
                            + ", отказ=" + (speedSoundFailMessage ?? "нет")
                            + ", openEvents=" + speedMediaOpenedCount.ToString(inv) + ", failEvents=" + speedMediaFailedCount.ToString(inv));
                    Assert(Math.Abs(media.SpeedRatio - 0.5) <= 0.001, "ступень 0.5: скорость носителя 0.5",
                        "SpeedRatio=" + media.SpeedRatio.ToString("0.000", inv));
                    Assert(media.IsMuted, "ступень 0.5: носитель беззвучен", "IsMuted=" + media.IsMuted);
                    Assert(Math.Abs(speedMedia.SpeedRatio - 1.0) <= 0.001, "ступень 0.5: второй играет со скоростью 1",
                        "SpeedRatio=" + speedMedia.SpeedRatio.ToString("0.000", inv));

                    // следование за временем трека: выдержка 0,7 с, как в шаге про скорость
                    // (применение SpeedRatio звуковым трактом запаздывает), затем ряд по 100 мс;
                    // расхождение v с t/0,5 не больше 0,1 с
                    await Task.Delay(700);
                    var row05 = new List<string>();
                    var drift05 = double.NaN;
                    for (var i = 0; i < 10; i++)
                    {
                        await Task.Delay(100);
                        var v = speedMedia.Position.TotalSeconds;
                        var t = ClockSeconds();
                        drift05 = Math.Abs(v - t / 0.5);
                        row05.Add("v=" + v.ToString("0.000", inv) + " t=" + t.ToString("0.000", inv)
                            + " расх=" + drift05.ToString("0.000", inv));
                    }

                    Say("шаг=ступень0.5-ряд " + string.Join(" | ", row05));
                    Assert(drift05 <= 0.1, "ступень 0.5: второй следует за временем трека",
                        "расхождение v и t/0.5=" + drift05.ToString("0.000", inv) + "s (допуск 0.1)");

                    // пауза: второй на паузе — позиция не растёт за 0,5 с
                    SendKey(Key.Space);
                    await Task.Delay(200);
                    var vPause05 = speedMedia.Position.TotalSeconds;
                    await Task.Delay(500);
                    Say("шаг=ступень0.5-пауза v=" + speedMedia.Position.TotalSeconds.ToString("0.000", inv) + " paused=" + paused);
                    Assert(paused && Math.Abs(speedMedia.Position.TotalSeconds - vPause05) < 0.02,
                        "ступень 0.5: пауза ставит второй элемент на паузу",
                        "v на паузе=" + vPause05.ToString("0.000", inv) + "s через 0.5с="
                        + speedMedia.Position.TotalSeconds.ToString("0.000", inv) + "s");

                    // продолжение: второй снова играет и следует за временем трека
                    SendKey(Key.Space);
                    await Task.Delay(300);
                    var vResume05 = speedMedia.Position.TotalSeconds;
                    await Task.Delay(500);
                    var vAfter05 = speedMedia.Position.TotalSeconds;
                    var tAfter05 = ClockSeconds();
                    Say("шаг=ступень0.5-плей v=" + vAfter05.ToString("0.000", inv) + " t=" + tAfter05.ToString("0.000", inv) + " paused=" + paused);
                    Assert(!paused && vAfter05 > vResume05 && Math.Abs(vAfter05 - tAfter05 / 0.5) <= 0.1,
                        "ступень 0.5: продолжение пускает второй за временем трека",
                        "v=" + vAfter05.ToString("0.000", inv) + "s было на паузе=" + vResume05.ToString("0.000", inv)
                        + "s, расхождение с t/0.5=" + Math.Abs(vAfter05 - tAfter05 / 0.5).ToString("0.000", inv) + "s");

                    // «Сначала»: второй с нуля и играет
                    void DrainDiag() // таймлайн «Сначала» (T106h): строки окна — в лог регрессии
                    {
                        foreach (var line in restartDiagLines)
                        {
                            Say(line);
                        }

                        restartDiagLines.Clear();
                    }

                    SendKey(Key.R);
                    await Task.Delay(300);
                    Say("шаг=ступень0.5-R v=" + speedMedia.Position.TotalSeconds.ToString("0.000", inv) + " paused=" + paused
                        + " clock=" + ClockSeconds().ToString("0.000", inv)
                        + " mediaPos=" + media.Position.TotalSeconds.ToString("0.000", inv)
                        + " mediaOk=" + mediaOk
                        + " mediaRatio=" + media.SpeedRatio.ToString("0.00", inv)
                        + " speedOpened=" + speedSoundOpened
                        + " speedStep=" + speedSoundStep.ToString("0.0", inv)
                        + " speedRatio=" + speedMedia.SpeedRatio.ToString("0.00", inv)
                        + " защита=" + restartClockFixes.ToString(inv)
                        + " dt=" + (opts.Regress != null ? restartDiagClock.Elapsed.TotalSeconds.ToString("0.000", inv) : "-"));
                    Assert(!paused && speedMedia.Position.TotalSeconds < 0.3, "ступень 0.5: «Сначала» возвращает второй на ноль",
                        "v=" + speedMedia.Position.TotalSeconds.ToString("0.000", inv) + "s, paused=" + paused);
                    DrainDiag();

                    // ступень 2: то же с файлом 2/mLO1.wav (файл и следование за временем трека);
                    // смена ступени на лету, без рестарта — носитель продолжает с того же места
                    speedSlider.Value = 2.0;
                    var applied2 = await WaitFor(() => speedSoundFile == v2Path && speedSoundOpened, TimeSpan.FromSeconds(5));
                    Say("шаг=ступень2 файл=" + (speedSoundFile ?? "нет") + " отказ=" + (speedSoundFailMessage ?? "нет"));
                    Assert(applied2 && speedSoundFile == v2Path, "ступень 2: открыт файл 2/mLO1.wav",
                        applied2 ? "speedSound=" + speedSoundFile : "таймаут 5 с, speedSound=" + (speedSoundFile ?? "нет")
                            + ", отказ=" + (speedSoundFailMessage ?? "нет")
                            + ", openEvents=" + speedMediaOpenedCount.ToString(inv) + ", failEvents=" + speedMediaFailedCount.ToString(inv));
                    await Task.Delay(700);
                    var row2 = new List<string>();
                    var drift2 = double.NaN;
                    for (var i = 0; i < 10; i++)
                    {
                        await Task.Delay(100);
                        var v = speedMedia.Position.TotalSeconds;
                        var t = ClockSeconds();
                        drift2 = Math.Abs(v - t / 2.0);
                        row2.Add("v=" + v.ToString("0.000", inv) + " t=" + t.ToString("0.000", inv)
                            + " расх=" + drift2.ToString("0.000", inv));
                    }

                    Say("шаг=ступень2-ряд " + string.Join(" | ", row2));
                    DrainDiag();
                    Assert(drift2 <= 0.1, "ступень 2: второй следует за временем трека",
                        "расхождение v и t/2=" + drift2.ToString("0.000", inv) + "s (допуск 0.1)");

                    // отладочный ползунок 0.7 (не ступень): второй закрыт, носитель звучит (S10)
                    speedSlider.Value = 0.7;
                    await Task.Delay(300);
                    Say("шаг=ползунок0.7 speedSound=" + (speedSoundFile ?? "нет") + " muted=" + media.IsMuted);
                    Assert(speedSoundFile == null && speedMedia.Source == null, "ползунок 0.7: второй закрыт",
                        "speedSound=" + (speedSoundFile ?? "нет") + ", source="
                        + (speedMedia.Source == null ? "нет" : speedMedia.Source.ToString()));
                    Assert(!media.IsMuted, "ползунок 0.7: носитель звучит", "IsMuted=" + media.IsMuted);

                    // ступень 1: второй закрыт, носитель звучит (S12)
                    speedSlider.Value = 1.0;
                    await Task.Delay(300);
                    Say("шаг=ступень1 speedSound=" + (speedSoundFile ?? "нет") + " muted=" + media.IsMuted);
                    Assert(speedSoundFile == null && speedMedia.Source == null, "ступень 1: второй закрыт",
                        "speedSound=" + (speedSoundFile ?? "нет") + ", source="
                        + (speedMedia.Source == null ? "нет" : speedMedia.Source.ToString()));
                    Assert(!media.IsMuted, "ступень 1: носитель звучит", "IsMuted=" + media.IsMuted);
                    DrainDiag(); // хвост двухсекундного окна «Сначала» (T106h)

                    // T106h2: смена скорости внутри окна защиты «Сначала» — линия GuardRestartClock
                    // считается с новой скоростью за всё время от нуля часов; при уменьшении скорости
                    // линия становится ниже уже набранной позиции, и защита ложно возвращает носитель
                    // назад (слышимый скачок музыки назад). R на ступени 1, через 1,0 с переход на
                    // 0.5, ещё через 0,6 с замер: часы не прыгают назад и идут со скоростью 0.5
                    SendKey(Key.R);
                    await Task.Delay(1000);
                    var t1h2 = ClockSeconds();
                    speedSlider.Value = 0.5;
                    await Task.Delay(600);
                    var t2h2 = ClockSeconds();
                    Say("шаг=ступень1-R-скорость0.5 t1=" + t1h2.ToString("0.000", inv)
                        + " t2=" + t2h2.ToString("0.000", inv)
                        + " защита=" + restartClockFixes.ToString(inv));
                    Assert(t2h2 >= t1h2 - 0.05, "часы трека не прыгают назад после смены скорости вслед за «Сначала»",
                        "t1=" + t1h2.ToString("0.000", inv) + "s, t2=" + t2h2.ToString("0.000", inv) + "s (допуск назад 0.05)");
                    Assert(t2h2 <= t1h2 + 0.5 * 0.6 + 0.3, "часы трека идут вперёд с новой скоростью",
                        "t2=" + t2h2.ToString("0.000", inv) + "s, граница=" + (t1h2 + 0.5 * 0.6 + 0.3).ToString("0.000", inv) + "s");
                    speedSlider.Value = 1.0;
                    await WaitFor(() => !media.IsMuted, TimeSpan.FromSeconds(5));
                    Say("шаг=возврат-ступень1 muted=" + media.IsMuted + " (ожидалось False)");
                }

                // 9: музыка короче движения (S4, T98c, specs/player/trial-sound.md, раздел 6, девятая
                // проверка): регрессия готовит data/preview/music-short.wav (первые 3 секунды пьесы
                // записи) и открывает носитель заново с этим файлом; после конца файла итог не показан,
                // время трека переросло длину файла и растёт, призрак идёт; итог не показан, пока время
                // трека меньше времени последнего кадра эталона; пауза остановила часы трека,
                // продолжение пустило. Один Assert на все шаги (девять проверок у регрессии);
                // проход занимает около 6 с, лимит 10 с
                var step9 = new List<string>();
                var ok9 = true;
                void Check9(bool cond, string name, string detail)
                {
                    step9.Add(name + "=" + (cond ? "да" : "НЕТ") + " (" + detail + ")");
                    if (!cond)
                    {
                        ok9 = false;
                    }
                }

                var endedBefore9 = mediaEndedCount;
                var shortPath9 = RepoPath("data/preview/music-short.wav");
                var made9 = currentMusicFile != null && TryWriteShortWav(currentMusicFile, shortPath9, 3.0);
                Check9(made9, "файл",
                    made9 ? "data/preview/music-short.wav из " + currentMusicFile
                        : "не собран, музыка=" + (currentMusicFile ?? "нет"));
                if (made9)
                {
                    Say("шаг=короткаяМузыка файл=" + shortPath9 + " размер=" + new FileInfo(shortPath9).Length.ToString(inv) + "Б");
                    // переоткрытие записи с тестовым файлом: тот же путь, что загрузка записи без видео
                    HideFinalOverlay();
                    musicEnded = false;
                    mediaOk = false; // часы трека на резерв, пока носитель не открылся
                    fallbackClock.Restart();
                    paused = false;
                    media.Source = new Uri(shortPath9);
                    media.Play();
                    var opened9 = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(5));
                    Check9(opened9, "носитель открылся",
                        opened9 ? "mediaOk=True, duration=" + Dur() : "таймаут 5 с, mediaOk=False, source=" + media.Source);
                    var ended9 = opened9 && await WaitFor(() => mediaEndedCount > endedBefore9, TimeSpan.FromSeconds(5));
                    Check9(ended9, "конец файла пришёл",
                        "mediaEnded=" + mediaEndedCount.ToString(inv) + ", было=" + endedBefore9.ToString(inv));
                    Check9(ended9 && !finalShown && musicEnded, "итога после конца файла нет",
                        "finalShown=" + finalShown + ", musicEnded=" + musicEnded);
                    // часы трека должны перерости длину файла до измерений: конец файла мог прийти
                    // раньше, чем часы дошли до 3 с (квирк чтения длительности, находка 18.12.2026:
                    // MediaEnded при часах 0,611 с), — ждём условие до 12 с и только потом
                    // измеряем рост часов и призрака; не дождались — отказ с числами
                    var grew9 = ended9 && await WaitFor(() => ClockSeconds() > 3.0, TimeSpan.FromSeconds(12));
                    Check9(grew9, "время трека переросло файл",
                        "clock=" + ClockSeconds().ToString("0.000", inv) + "s, файл=3.000s"
                        + (grew9 ? string.Empty : ": не перерос за 12 с"));
                    if (grew9)
                    {
                        var t0_9 = ClockSeconds();
                        var mark0_9 = FrameMark();
                        await Task.Delay(500);
                        var t1_9 = ClockSeconds();
                        var mark1_9 = FrameMark();
                        var lastT9 = track!.Frames[track.Frames.Count - 1].TSec;
                        Check9(t1_9 > t0_9, "время трека растёт",
                            "прирост=" + (t1_9 - t0_9).ToString("0.000", inv) + "s за 0.5с");
                        Check9(Math.Abs(mark1_9 - mark0_9) > 0.0001, "призрак идёт",
                            "mark0=" + mark0_9.ToString("0.0000", inv) + ", mark1=" + mark1_9.ToString("0.0000", inv));
                        Check9(!finalShown && t1_9 < lastT9, "итога до конца движения нет",
                            "finalShown=" + finalShown + ", clock=" + t1_9.ToString("0.000", inv)
                            + "s, эталон=" + lastT9.ToString("0.00", inv) + "s");
                        SendKey(Key.Space);
                        await Task.Delay(300);
                        var tPause9 = ClockSeconds();
                        await Task.Delay(500);
                        Check9(paused && Math.Abs(ClockSeconds() - tPause9) < 0.05, "пауза остановила часы",
                            "clock на паузе=" + tPause9.ToString("0.000", inv) + "s, через 0.5с="
                            + ClockSeconds().ToString("0.000", inv) + "s");
                        SendKey(Key.Space);
                        await Task.Delay(300);
                        Check9(!paused && ClockSeconds() > tPause9, "продолжение пустило часы",
                            "clock=" + ClockSeconds().ToString("0.000", inv) + "s, было на паузе="
                            + tPause9.ToString("0.000", inv) + "s");
                    }
                    else
                    {
                        Say("шаг=короткаяМузыка: часы трека не переросли файл за 12 с, измерения пропущены");
                    }

                    Say("шаг=короткаяМузыка-итог clock=" + Clock() + "s finalShown=" + finalShown
                        + ": " + string.Join("; ", step9));
                }

                Assert(ok9, "музыка короче движения: попытка не обрывается, часы трека идут, призрак идёт",
                    (ok9 ? "все шаги: " : "не сошлось: ") + string.Join("; ", step9));
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс music: PASS."
                : "Регресс music: FAIL — " + failures[0]);
            File.AppendAllLines(RepoPath("data/preview/trial-regress-music.log"), log);
            Close();
        }

        /// <summary>
        /// Тестовый WAV укороченной музыки (T98c, specs/player/trial-sound.md, раздел 6): из исходного
        /// файла пьесы блок RIFF «fmt » копируется целиком, из блока «data» берутся первые seconds
        /// секунд (кратно blockAlign), размеры блоков пересчитываются; прочие блоки (LIST, fact) не
        /// переносятся — для несжатого WAV достаточны fmt и data. Собрано — true; исходник не RIFF/WAVE
        /// или ошибка записи — false, тогда проверка 9 фиксирует несостоявшуюся подготовку файла.
        /// </summary>
        private static bool TryWriteShortWav(string sourcePath, string targetPath, double seconds)
        {
            try
            {
                var bytes = File.ReadAllBytes(sourcePath);
                if (bytes.Length < 12
                    || System.Text.Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF"
                    || System.Text.Encoding.ASCII.GetString(bytes, 8, 4) != "WAVE")
                {
                    return false;
                }

                byte[]? fmt = null;
                byte[]? data = null;
                var offset = 12;
                while (offset + 8 <= bytes.Length && (fmt == null || data == null))
                {
                    var id = System.Text.Encoding.ASCII.GetString(bytes, offset, 4);
                    var size = BitConverter.ToInt32(bytes, offset + 4);
                    if (size < 0 || offset + 8 + size > bytes.Length)
                    {
                        return false;
                    }

                    if (id == "fmt ")
                    {
                        fmt = new byte[size];
                        Array.Copy(bytes, offset + 8, fmt, 0, size);
                    }
                    else if (id == "data")
                    {
                        data = new byte[size];
                        Array.Copy(bytes, offset + 8, data, 0, size);
                    }

                    offset += 8 + size + (size & 1); // блоки выровнены по слову
                }

                if (fmt == null || data == null || fmt.Length < 16)
                {
                    return false;
                }

                var byteRate = BitConverter.ToInt32(fmt, 8);    // байт за секунду
                var blockAlign = BitConverter.ToInt16(fmt, 12); // один кадр всех каналов
                if (byteRate <= 0 || blockAlign <= 0)
                {
                    return false;
                }

                var take = (int)Math.Min((long)byteRate * (long)seconds, data.Length);
                take -= take % blockAlign; // не резать кадр посередине
                if (take <= 0)
                {
                    return false;
                }

                using var writer = new BinaryWriter(new FileStream(targetPath, FileMode.Create, FileAccess.Write));
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(4 + 8 + fmt.Length + (fmt.Length & 1) + 8 + take + (take & 1));
                writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
                writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
                writer.Write(fmt.Length);
                writer.Write(fmt);
                if ((fmt.Length & 1) == 1)
                {
                    writer.Write((byte)0);
                }

                writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                writer.Write(take);
                writer.Write(data, 0, take);
                if ((take & 1) == 1)
                {
                    writer.Write((byte)0);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Регрессионный сценарий переключения оформлений (--regress ui, S50-S51, S57), один запуск окна
        /// без сенсора: старт (R с нуля — известное исходное состояние) → скорость 1.5 и «Кадр» x2
        /// слайдерами → F4 включает игру: панели отладки скрыты, полосы HUD и слой показаны, кольцо
        /// камер в меню ракурса, полосы HUD вне жестов (Tag no-gesture, S148), без меню паузы целей
        /// жеста нет, при открытом меню ракурса цели — только кнопки кольца, покачивание закрывает
        /// меню (S94, T108b), HUD отладки и подписи сцены скрыты, за 1.2 с видео прошло дальше,
        /// скорость, «Кадр» и ракурс сохранены → снимок игрового оформления data/preview/trial-regress-ui.png
        /// → T109m: поза остановки (StopPoseDemo.Pose() вместо сенсора) через HoldSec ставит паузу
        /// с меню паузы из четырёх кнопок-целей жеста и отметкой отката, «Продолжить» ставит носитель
        /// на время начала позы (±0,1 с) и идёт отсчёт «Приготовиться», пауза клавишей открывает меню
        /// без отката и «Продолжить» не перематывает, покачивание в меню продолжает танец (S76),
        /// на синтетическом эталонном интервале позы распознавание не срабатывает («Замер по каталогу»)
        /// → T109le3: «◉» во время танца ставит паузу с меню и открывает экран положений (S103),
        /// экраны живут на паузе: поза остановки при открытом экране закрывает экраны и показывает
        /// меню паузы, после экранов продолжение с места паузы (S103)
        /// → T109n: блок ожидания начальной позы идёт на записи без видео и музыки
        /// (gLO_sFM_cAll_d14_mLO1_ch09, T109zg): «Старт» при суррогате сессии (startGateSessionDemo,
        /// кадра нет) открывает ожидание начальной позы (часы трека на нуле, отсчёта нет, «Войдите
        /// в кадр целиком»), стойка StopPoseDemo за 2 секунды не запускает отсчёт, даёт подсказку
        /// по конечностям и оставляет часы на нуле, кадр track.Sample(0), удержанный
        /// StartGateHoldSec (4 с, T110v; 3 секунды — ещё нет),
        /// запускает отсчёт и пуск с нуля; при --views 2 призрак второго вида показан с кадрами
        /// эталона и проецируется в панель (S133, T109zg); «Сначала» (R) открывает ожидание заново,
        /// «К трекам» выходит из ожидания, повторный «Старт» снова идёт через ожидание
        /// → F4 возвращает отладку: всё на месте (кольцо камер в панели управления на прежнем месте,
        /// 5-й ребёнок), видео идёт дальше, скорость и «Кадр» сохранены. Каждый шаг пишет в лог
        /// data/preview/trial-regress-ui.log позицию, оформление и скорость; утверждения дают PASS/FAIL
        /// в лог и статус. Клавиша F4 идёт по реальному пути обработки окна (RaiseEvent PreviewKeyDown),
        /// слайдеры — программно. Выход: окно закрывается, вердикт — в логе и статусе.
        /// </summary>
        private async Task RunUiRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new List<string>();
            var failures = new List<string>();
            void Say(string line) => log.Add("[" + DateTime.Now.ToString("HH:mm:ss.fff", inv) + "] " + line);
            void Assert(bool ok, string name, string detail)
            {
                Say("ASSERT " + name + ": " + (ok ? "PASS" : "FAIL") + " (" + detail + ")");
                if (!ok)
                {
                    failures.Add(name + " (" + detail + ")");
                }
            }

            // HoldSec (4 секунды реального времени) должен уложиться до конца видео: при ступени 1.5
            // видео 7 с кончается через 4,7 с, распознавание на конце трека сбрасывается (S101) и
            // пауза приходит от конца записи, а не от позы (находка T109li). Перед каждой позой:
            // ступень 1.0 и носитель на targetSec дают запас не меньше 4,5 с; после срабатывания
            // ступень 1.5 возвращают (шаги после позы рассчитаны на неё). Проверки индикатора идут
            // отдельным эпизодом со своей взлётной полосой: записи не хватает на проверки и
            // срабатывание вместе
            async Task StopPoseRunwayAsync(string label, double targetSec)
            {
                speedSlider.Value = 1.0;
                media.Position = TimeSpan.FromSeconds(targetSec);
                var rewound = await WaitFor(() => ClockSeconds() <= targetSec + 0.3, TimeSpan.FromSeconds(3));
                Assert(rewound, "носитель на " + targetSec.ToString("0.00", inv) + " с перед " + label,
                    "clock=" + ClockSeconds().ToString("0.000", inv) + "s, paused=" + paused);
            }

            Say("regress ui: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");
            // сценарий написан из отладки (первое F4 включает игру): оформление старта от --ui сбрасывается
            if (uiMode != UiMode.Debug)
            {
                SetUiMode(UiMode.Debug);
            }

            try
            {
                // старт: открыть видео и рестарт с нуля — известное исходное состояние (позиция 0, идёт)
                var opened = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15));
                Assert(opened, "видео открылось", opened ? "mediaOk=True, duration=" + Dur() : "таймаут 15 с, mediaOk=False");
                if (viewCount == 2)
                {
                    // два ракурса (T109zb): носитель второго вида открыт до шагов отката и отсчёта
                    var openedUi2 = await WaitFor(() => media2Ok, TimeSpan.FromSeconds(15));
                    Assert(openedUi2, "второй носитель открылся (--views 2)", openedUi2
                        ? "media2Ok=True, файл=" + Path.GetFileName(currentVideoFile2 ?? string.Empty)
                        : "таймаут 15 с, media2Ok=False, source=" + media2.Source);
                }

                SendKey(Key.R);
                await Task.Delay(300);
                Say("шаг=старт(R) pos=" + Pos() + "s paused=" + paused
                    + (viewCount == 2 && media2Ok ? " pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv) : string.Empty));
                Assert(media.Position.TotalSeconds < 1.0, "после старт-R позиция<1с", "pos=" + Pos() + "s");

                // скорость 1.5 и «Кадр» x2 слайдерами
                speedSlider.Value = 1.5;
                zoomSlider.Value = 2.0;
                await Task.Delay(300);
                Say("шаг=скорость1.5-кадр2.0 speedFactor=" + speedFactor.ToString("0.0", inv)
                    + " zoom=" + Math.Round(zoomSlider.Value, 1).ToString("0.0", inv));
                Assert(speedFactor == 1.5, "скорость 1.5 задана слайдером", "speedFactor=" + speedFactor.ToString("0.0", inv));
                Assert(Math.Round(zoomSlider.Value, 1) == 2.0, "«Кадр» 2.0 задан слайдером", "zoom=" + Math.Round(zoomSlider.Value, 1).ToString("0.0", inv));

                // F4 включает игру (по реальному пути обработки окна)
                var cam = currentCamera;
                var p0 = media.Position.TotalSeconds;
                SendKey(Key.F4);
                await Task.Delay(300);
                Say("шаг=F4-игра uiMode=" + uiMode + " pos=" + Pos() + "s paused=" + paused);
                Assert(uiMode == UiMode.Game, "F4 включает игру", "uiMode=" + uiMode);
                Assert(bars.Visibility == Visibility.Collapsed, "панели отладки скрыты", "bars=" + bars.Visibility);
                Assert(game.Top.Visibility == Visibility.Visible, "полоса HUD сверху показана", "Top=" + game.Top.Visibility);
                Assert(game.Bottom.Visibility == Visibility.Visible, "полоса HUD снизу показана", "Bottom=" + game.Bottom.Visibility);
                Assert(game.Overlay.Visibility == Visibility.Visible, "слой оверлеев показан", "Overlay=" + game.Overlay.Visibility);
                Assert(angleRing.Parent == controls,
                    "кольцо камер осталось в панели отладки (T109le: в игре — экраны крупных кнопок)",
                    "parent=" + (angleRing.Parent?.GetType().Name ?? "null"));

                // Полосы HUD вне жестов (S148 trial-layout-gesture.md, T109m): цели паузы — только
                // кнопки меню паузы и открытых экранов ракурсов; у записи регрессии все девять
                // файлов камер есть (data/aist/video/10M, gLO_sBM_d14_mLO5_ch01)
                Assert((game.Top.Tag as string) == "no-gesture",
                    "верхняя полоса HUD помечена no-gesture",
                    "tag=" + (game.Top.Tag ?? "null"));
                Assert((game.Bottom.Tag as string) == "no-gesture",
                    "нижняя полоса HUD помечена no-gesture",
                    "tag=" + (game.Bottom.Tag ?? "null"));
                Assert((game.CameraButtonElement.Tag as string) == "no-gesture",
                    "кнопка ракурса в полосе — не цель жеста",
                    "tag=" + (game.CameraButtonElement.Tag ?? "null"));
                var playingTargets = CollectPauseGestureTargets();
                Assert(playingTargets.Count == 0,
                    "без меню паузы целей жеста нет (трек идёт)",
                    "целей=" + playingTargets.Count.ToString(inv));

                // T109le/T109le3: «◉» нижней полосы во время танца ставит паузу с меню и открывает
                // экран положений тем же путём, что «Ракурс» меню паузы (S103) — крупные кнопки вместо
                // прежнего кольца (S148); при открытом экране цели жеста — только его кнопки
                var camBeforeScreens = currentCamera;
                ((Button)game.CameraButtonElement).RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // тот же путь, что клик мышью
                shell.UpdateLayout();
                Assert(paused && pauseMenuOpen && game.PauseCameraOpen && !game.PauseViewsOpen
                        && game.PauseMenuRoot.Visibility == Visibility.Collapsed,
                    "«◉» во время танца поставил паузу с меню и открыл экран положений",
                    "paused=" + paused + ", menu=" + pauseMenuOpen
                    + ", camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen
                    + ", Root=" + game.PauseMenuRoot.Visibility);
                var pauseCamTargets = CollectPauseGestureTargets();
                Assert(pauseCamTargets.Count == 10 && pauseCamTargets.All(t => t.Element is Button),
                    "цели экрана положений — девять положений и «Ракурсы ›» (граница двенадцать)",
                    "целей=" + pauseCamTargets.Count.ToString(inv));
                Assert(FindButtonByText(game.PauseCameraRoot!, "Ракурсы ›") != null
                        && game.PauseCameraCornerButton != null
                        && FindButtonByText(game.PauseCameraRoot!, "Ракурсы ›") == game.PauseCameraCornerButton,
                    "пятая колонка ряда 2 экрана положений — «Ракурсы ›»",
                    "corner=" + (game.PauseCameraCornerButton != null));

                // выбор положения тем же путём, что кнопка ракурса: экран закрывается, ракурс
                // меняется с сохранением времени трека (S146, S148); положение берём не текущее
                var camBefore = camBeforeScreens ?? "c01";
                var pickNumber = camBefore == "c03" ? 5 : 3;
                var pickButton = FindButtonByText(game.PauseCameraRoot!, pickNumber == 3 ? "3 Справа" : "5 Сзади");
                Assert(pickButton != null, "кнопка положения на экране найдена",
                    "положение=" + pickNumber.ToString(inv) + ", кнопка=" + (pickButton != null));
                pickButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(300);
                Assert(!game.PauseCameraOpen && !game.PauseViewsOpen,
                    "выбор положения закрыл экран положений",
                    "camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen);
                Assert(currentCamera == "c" + pickNumber.ToString("00", inv),
                    "выбор положения сменил ракурс тем же путём, что кнопка ракурса",
                    "cam=" + (currentCamera ?? "null") + ", было=" + camBefore);
                SwitchAngle(camBefore); // прежний ракурс для шагов ниже (позиция сохраняется)
                await Task.Delay(300);

                // «Ракурсы ›» открывает экран «Ракурсы эталона» (S146): при открытом экране цели
                // жеста — только его кнопки, ровно 2 при одном ракурсе, ровно 3 при двух
                OpenPauseCameraScreens();
                shell.UpdateLayout();
                var cornerViews = FindButtonByText(game.PauseCameraRoot!, "Ракурсы ›");
                cornerViews!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(game.PauseViewsOpen && !game.PauseCameraOpen,
                    "«Ракурсы ›» открыл экран «Ракурсы эталона»",
                    "views=" + game.PauseViewsOpen + ", camera=" + game.PauseCameraOpen);
                var viewsTargets = CollectPauseGestureTargets();
                var expectedViewsButtons = viewCount == 2 ? 3 : 2; // «Второй ›» только при двух ракурсах (S146)
                Assert(viewsTargets.Count == expectedViewsButtons
                        && FindButtonByText(game.PauseViewsRoot!, "Один ракурс") != null
                        && FindButtonByText(game.PauseViewsRoot!, "Два ракурса") != null,
                    "экран «Ракурсы эталона»: кнопки числа ракурсов (ровно 2 при одном ракурсе, ровно 3 при двух)",
                    "целей=" + viewsTargets.Count.ToString(inv)
                    + ", ожидалось=" + expectedViewsButtons.ToString(inv));

                // выбор числа ракурсов применяется сразу: панель второго вида показывается или
                // прячется (S130, S134); настройка сохраняется — этот путь проверяет раздел голоса
                // ниже, здесь экран и возврат
                var viewsBefore = viewCount;
                var flipViewsButton = FindButtonByText(game.PauseViewsRoot!, viewsBefore == 2 ? "Один ракурс" : "Два ракурса");
                flipViewsButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(300);
                Assert(viewCount != viewsBefore
                        && secondViewPanel.Visibility == (viewCount == 2 ? Visibility.Visible : Visibility.Collapsed),
                    "число ракурсов с экрана «Ракурсы эталона» применяется сразу",
                    "viewCount=" + viewCount.ToString(inv) + ", было=" + viewsBefore.ToString(inv)
                    + ", панель=" + secondViewPanel.Visibility);
                if (viewCount == 2)
                {
                    var openedFlip2 = await WaitFor(() => media2Ok, TimeSpan.FromSeconds(15));
                    Assert(openedFlip2, "второй носитель открылся после «Два ракурса»", "media2Ok=" + media2Ok);
                }

                var restoreViewsButton = FindButtonByText(game.PauseViewsRoot!, viewsBefore == 2 ? "Два ракурса" : "Один ракурс");
                restoreViewsButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(300);
                Assert(viewCount == viewsBefore, "число видов возвращено к исходному",
                    "viewCount=" + viewCount.ToString(inv) + ", было=" + viewsBefore.ToString(inv));
                if (viewsBefore == 2)
                {
                    var openedRestore2 = await WaitFor(() => media2Ok, TimeSpan.FromSeconds(15));
                    Assert(openedRestore2, "второй носитель открылся после возврата числа видов", "media2Ok=" + media2Ok);
                }

                // «нет» головой: с «Ракурсов эталона» — на «Ракурс» (S146), с экрана положений —
                // закрытие в прежнее состояние (S148)
                OnGestureShake();
                Assert(game.PauseCameraOpen && !game.PauseViewsOpen,
                    "«нет» с «Ракурсов эталона» ведёт на экран положений (S146)",
                    "camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen);
                OnGestureShake();
                Assert(!game.PauseCameraOpen && !game.PauseViewsOpen,
                    "«нет» закрывает экран положений",
                    "camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen);
                // T109le3: экраны открывались на паузе — продолжаем танец, дальнейшие шаги
                // рассчитаны на идущий трек (S103: продолжение убирает меню и экраны)
                SendKey(Key.Space); // продолжение с места паузы, пауза от «◉» без отката (S102)
                await Task.Delay(300);
                Assert(!paused && !pauseMenuOpen && !game.PauseCameraOpen && !game.PauseViewsOpen,
                    "после экранов продолжение с места паузы убрало меню и экраны",
                    "paused=" + paused + ", menu=" + pauseMenuOpen
                    + ", camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen);
                Assert(hudPlate.Visibility == Visibility.Collapsed, "HUD отладки скрыт", "hudPlate=" + hudPlate.Visibility);
                Assert(ghost.ShowLabels == false, "подписи сцены скрыты", "ShowLabels=" + ghost.ShowLabels);
                Assert(!paused, "видео не на паузе", "paused=" + paused);

                // за 1.2 с видео прошло дальше, скорость, «Кадр» и ракурс сохранены
                await Task.Delay(1200);
                var delta0 = media.Position.TotalSeconds - p0;
                Say("шаг=игра-1.2с delta=" + delta0.ToString("0.000", inv) + "s speedFactor=" + speedFactor.ToString("0.0", inv));
                Assert(delta0 >= 0.5 && delta0 <= 5.0, "видео прошло дальше за 1.2 с", "delta=" + delta0.ToString("0.000", inv) + "s");
                Assert(speedFactor == 1.5, "скорость 1.5 сохранена в игре", "speedFactor=" + speedFactor.ToString("0.0", inv));
                Assert(Math.Round(zoomSlider.Value, 1) == 2.0, "«Кадр» 2.0 сохранён в игре", "zoom=" + Math.Round(zoomSlider.Value, 1).ToString("0.0", inv));
                Assert(media.SpeedRatio == 1.5, "SpeedRatio=1.5 в игре", "SpeedRatio=" + media.SpeedRatio.ToString("0.000", inv));
                Assert(currentCamera == cam, "ракурс сохранён", "cam=" + (currentCamera ?? "null") + ", было " + (cam ?? "null"));

                // снимок игрового оформления
                SavePng(RepoPath("data/preview/trial-regress-ui.png"));

                // T109le3: при открытом экране положений поза остановки ставит паузу с меню
                // и закрывает экраны (S103): экран открыт поверх идущего трека — состояние
                // дефекта второго контура T109le, постановка паузы обязана его убрать
                await StopPoseRunwayAsync("позой при открытом экране", 0.0);
                game.OpenPauseCamera(); // хром-состояние дефекта: экран при идущем треке
                shell.UpdateLayout();
                Assert(game.PauseCameraOpen && !game.PauseViewsOpen && !paused,
                    "экран положений открыт при идущем треке (состояние дефекта T109le)",
                    "camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen
                    + ", paused=" + paused);
                stopPoseDemoFrame = StopPoseDemo.Pose();
                var poseScreensFired = await WaitFor(() => paused && stopPoseRollback, TimeSpan.FromSeconds(10));
                speedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
                Assert(poseScreensFired, "поза остановки при открытом экране ставит паузу с откатом",
                    "paused=" + paused + ", откат=" + stopPoseRollback);
                Assert(!game.PauseCameraOpen && !game.PauseViewsOpen,
                    "поза остановки при открытом экране закрыла экраны ракурсов (S103)",
                    "camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen);
                Assert(pauseMenuOpen && game.PauseMenuRoot.Visibility == Visibility.Visible,
                    "поза остановки при открытом экране оставила меню паузы видимым",
                    "menu=" + pauseMenuOpen + ", Root=" + game.PauseMenuRoot.Visibility);
                stopPoseDemoFrame = null;
                SendKey(Key.Space); // продолжение с откатом — тот же путь, что «Продолжить» (S102)
                await Task.Delay(300);
                Assert(resumeCountdown && countdownRemaining > 0,
                    "после позы при открытом экране идёт отсчёт «Приготовиться»",
                    "осталось=" + countdownRemaining.ToString(inv) + "s");
                var poseScreensResumed = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(poseScreensResumed, "после отсчёта трек продолжился (поза при открытом экране)",
                    "paused=" + paused);

                // T110p: индикатор позы остановки — отдельный эпизод со своей взлётной полосой,
                // проверки не должны съедать запись у срабатывания ниже (блок T109m)
                await StopPoseRunwayAsync("индикатором позы остановки", 0.0);
                var stopClock0 = ClockSeconds();
                Assert(stopPoseIntervals.Count == 0,
                    "у записи регрессии нет эталонных интервалов позы (T109l)",
                    "интервалов=" + stopPoseIntervals.Count.ToString(inv) + ", clock=" + stopClock0.ToString("0.000", inv));
                stopPoseDemoFrame = StopPoseDemo.Pose();
                // T110p: во время удержания индикатор виден, число — оставшиеся секунды
                // (округление вверх); два момента удержания — числа разные и убывают
                var holdAt1 = await WaitFor(() => stopPoseTrackers[0].HeldSec >= 1.0, TimeSpan.FromSeconds(3));
                Assert(holdAt1 && game.StopPoseHoldVisible && game.StopPoseHoldSeconds == 3,
                    "во время удержания (после 1 с) индикатор виден, осталось 3 с",
                    "виден=" + game.StopPoseHoldVisible + ", осталось=" + game.StopPoseHoldSeconds.ToString(inv)
                    + ", держится=" + stopPoseTrackers[0].HeldSec.ToString("0.00", inv) + "s");
                var holdAt2 = await WaitFor(() => stopPoseTrackers[0].HeldSec >= 2.0, TimeSpan.FromSeconds(3));
                Assert(holdAt2 && game.StopPoseHoldVisible && game.StopPoseHoldSeconds == 2
                        && game.StopPoseHoldSeconds < 3,
                    "во время удержания (после 2 с) осталось 2 с — число убывает",
                    "виден=" + game.StopPoseHoldVisible + ", осталось=" + game.StopPoseHoldSeconds.ToString(inv)
                    + ", держится=" + stopPoseTrackers[0].HeldSec.ToString("0.00", inv) + "s");
                // T110p: рука ушла (кадр не в позе) — индикатор скрыт, танец продолжается
                stopPoseDemoFrame = null;
                var armAwayHidden = await WaitFor(() => !game.StopPoseHoldVisible, TimeSpan.FromSeconds(2));
                Assert(armAwayHidden && !paused, "рука ушла — индикатор скрыт",
                    "виден=" + game.StopPoseHoldVisible + ", paused=" + paused
                    + ", держится=" + stopPoseTrackers[0].HeldSec.ToString("0.00", inv) + "s");
                // за весь эпизод удержания поза не сработала (HoldSec не истекли)
                Assert(!stopPoseRollback, "за эпизод индикатора поза остановки не сработала",
                    "откат=" + stopPoseRollback + ", paused=" + paused);

                // T109m: поза остановки ведёт в паузу с меню паузы и откатом (S101-S103):
                // синтетический кадр StopPoseDemo.Pose() вместо сенсора
                await StopPoseRunwayAsync("позой остановки", 0.0);
                stopPoseDemoFrame = StopPoseDemo.Pose();
                var stopFired = await WaitFor(() => paused && stopPoseRollback, TimeSpan.FromSeconds(10));
                speedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
                Assert(stopFired, "поза остановки через HoldSec ставит паузу с откатом",
                    "paused=" + paused + ", откат=" + stopPoseRollback
                    + ", начало=" + stopPoseStartClock.ToString("0.000", inv));
                Assert(pauseMenuOpen && game.PauseMenuRoot.Visibility == Visibility.Visible,
                    "меню паузы открыто", "pauseMenuOpen=" + pauseMenuOpen
                    + ", Root=" + game.PauseMenuRoot.Visibility);
                Assert(!game.StopPoseHoldVisible,
                    "после срабатывания позы (пауза с меню) индикатор скрыт",
                    "виден=" + game.StopPoseHoldVisible + ", paused=" + paused);
                shell.UpdateLayout();
                var pauseMenuTargets = CollectPauseGestureTargets();
                Assert(pauseMenuTargets.Count == 4 && pauseMenuTargets.All(t => t.Element is Button),
                    "в меню паузы четыре кнопки-цели жеста",
                    "целей=" + pauseMenuTargets.Count.ToString(inv));
                Assert(FindButtonByText(game.PauseMenuRoot!, "Продолжить") != null
                    && FindButtonByText(game.PauseMenuRoot!, "Сначала") != null
                    && FindButtonByText(game.PauseMenuRoot!, "Ракурс") != null
                    && FindButtonByText(game.PauseMenuRoot!, "К трекам") != null,
                    "кнопки меню паузы: Продолжить, Сначала, Ракурс, К трекам",
                    "тексты сверены по словарю (trial-labels.md)");
                Assert(Math.Abs(stopPoseStartClock - stopClock0) <= 0.5,
                    "отметка отката — часы трека на начало позы",
                    "начало=" + stopPoseStartClock.ToString("0.000", inv) + ", старт=" + stopClock0.ToString("0.000", inv));

                // T109le: «Ракурс» меню паузы на паузе открывает экран положений (S148): планшет
                // меню спрятан, цели жеста — только кнопки экрана; «нет» закрывает экран в меню
                // паузы, танец остаётся на паузе
                var menuCameraButton = FindButtonByText(game.PauseMenuRoot!, "Ракурс");
                menuCameraButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // тот же путь, что клик мышью
                shell.UpdateLayout();
                Assert(game.PauseCameraOpen && !game.PauseViewsOpen
                        && game.PauseMenuRoot.Visibility == Visibility.Collapsed,
                    "«Ракурс» меню паузы открыл экран положений поверх паузы",
                    "camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen
                    + ", Root=" + game.PauseMenuRoot.Visibility);
                var pauseCamMenuTargets = CollectPauseGestureTargets();
                Assert(pauseCamMenuTargets.Count <= 12 && pauseCamMenuTargets.All(t => t.Element is Button),
                    "на экране положений целей жеста не больше двенадцати и только его кнопки",
                    "целей=" + pauseCamMenuTargets.Count.ToString(inv));
                Assert(!menuCameraButton.IsVisible,
                    "кнопка «Ракурс» меню паузы вне целей открытого экрана",
                    "видимость=" + menuCameraButton.Visibility + ", IsVisible=" + menuCameraButton.IsVisible);
                OnGestureShake();
                Assert(!game.PauseCameraOpen && pauseMenuOpen
                        && game.PauseMenuRoot.Visibility == Visibility.Visible && paused,
                    "«нет» закрывает экран положений в меню паузы, танец на паузе (S148)",
                    "camera=" + game.PauseCameraOpen + ", menu=" + pauseMenuOpen
                    + ", Root=" + game.PauseMenuRoot.Visibility + ", paused=" + paused);
                shell.UpdateLayout();
                var menuTargetsBack = CollectPauseGestureTargets();
                Assert(menuTargetsBack.Count == 4,
                    "после закрытия экрана цели паузы — снова четыре кнопки меню",
                    "целей=" + menuTargetsBack.Count.ToString(inv));

                // «Продолжить» с отметкой: носитель на время начала позы, отсчёт «Приготовиться» (S102)
                var stopResumeButton = FindButtonByText(game.PauseMenuRoot!, "Продолжить");
                stopResumeButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // тот же путь, что клик мышью
                await Task.Delay(300);
                Say("шаг=продолжить-откат pos=" + Pos() + "s отметка=" + stopPoseStartClock.ToString("0.000", inv)
                    + " отсчёт=" + countdownRemaining.ToString(inv) + "s");
                Assert(Math.Abs(media.Position.TotalSeconds - stopPoseStartClock) <= 0.1,
                    "«Продолжить» ставит носитель на время начала позы",
                    "pos=" + Pos() + "s, отметка=" + stopPoseStartClock.ToString("0.000", inv));
                if (viewCount == 2 && media2Ok)
                {
                    // откат носителя действует на оба вида (S131, T109zb): media2 тоже на момент позы
                    Assert(Math.Abs(media2.Position.TotalSeconds - stopPoseStartClock) <= 0.1,
                        "«Продолжить» откатывает оба вида на момент начала позы",
                        "pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv)
                        + "s, отметка=" + stopPoseStartClock.ToString("0.000", inv));
                }
                Assert(resumeCountdown && countdownRemaining > 0,
                    "после отката идёт отсчёт «Приготовиться»",
                    "осталось=" + countdownRemaining.ToString(inv)
                    + "s, надпись=" + game.PrepareTextElement.Visibility);
                Assert(!game.StopPoseHoldVisible,
                    "в «Продолжить» после отката (отсчёт «Приготовиться») индикатор скрыт",
                    "виден=" + game.StopPoseHoldVisible + ", пригот=" + resumeCountdown);
                Assert(game.PauseMenuRoot.Visibility == Visibility.Collapsed,
                    "меню паузы закрыто на время отсчёта", "Root=" + game.PauseMenuRoot.Visibility);
                var stopResumed = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(stopResumed, "после отсчёта «Приготовиться» трек продолжился", "paused=" + paused);
                Assert(!stopPoseRollback, "отметка отката снята после продолжения", "откат=" + stopPoseRollback);
                stopPoseDemoFrame = null;

                // Покачивание головой после паузы позой идёт тем же путём (S102): откат на
                // момент начала позы и отсчёт «Приготовиться»
                await StopPoseRunwayAsync("повторной позой остановки", 0.0);
                stopPoseDemoFrame = StopPoseDemo.Pose();
                var shakePoseFired = await WaitFor(() => paused && stopPoseRollback, TimeSpan.FromSeconds(10));
                speedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
                Assert(shakePoseFired, "поза остановки снова ставит паузу с откатом",
                    "paused=" + paused + ", откат=" + stopPoseRollback
                    + ", начало=" + stopPoseStartClock.ToString("0.000", inv));
                var shakePoseClock = stopPoseStartClock;
                OnGestureShake(); // продолжение покачиванием — тот же путь, что «Продолжить» (S102)
                await Task.Delay(300);
                Assert(Math.Abs(media.Position.TotalSeconds - shakePoseClock) <= 0.1,
                    "покачивание после паузы позой откатывает носитель на момент начала позы",
                    "pos=" + Pos() + "s, начало=" + shakePoseClock.ToString("0.000", inv));
                Assert(resumeCountdown && countdownRemaining > 0,
                    "покачивание после паузы позой даёт отсчёт «Приготовиться»",
                    "осталось=" + countdownRemaining.ToString(inv) + "s");
                stopPoseDemoFrame = null;
                var shakeResumed = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(shakeResumed, "после отсчёта трек продолжился после покачивания", "paused=" + paused);

                // Клавиша продолжения после паузы позой делает то же (S102)
                await StopPoseRunwayAsync("позой перед клавишей", 0.0);
                stopPoseDemoFrame = StopPoseDemo.Pose();
                var keyPoseFired = await WaitFor(() => paused && stopPoseRollback, TimeSpan.FromSeconds(10));
                speedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
                Assert(keyPoseFired, "поза остановки ставит паузу с откатом перед клавишей",
                    "paused=" + paused + ", откат=" + stopPoseRollback
                    + ", начало=" + stopPoseStartClock.ToString("0.000", inv));
                var keyPoseClock = stopPoseStartClock;
                SendKey(Key.Space); // клавиша продолжения — тот же путь, что «Продолжить» (S102)
                await Task.Delay(300);
                Assert(Math.Abs(media.Position.TotalSeconds - keyPoseClock) <= 0.1,
                    "клавиша продолжения после паузы позой откатывает носитель на момент начала позы",
                    "pos=" + Pos() + "s, начало=" + keyPoseClock.ToString("0.000", inv));
                Assert(resumeCountdown && countdownRemaining > 0,
                    "клавиша продолжения после паузы позой даёт отсчёт «Приготовиться»",
                    "осталось=" + countdownRemaining.ToString(inv) + "s");
                stopPoseDemoFrame = null;
                var keyResumed = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(keyResumed, "после отсчёта трек продолжился после клавиши", "paused=" + paused);

                // Пауза клавишей без позы: то же меню паузы, но без отметки отката (S103).
                // Точку паузы читаем ПОСЛЕ паузы (T109li): чтение позиции у играющего носителя
                // сразу после продолжения отдаёт устаревший ноль, на паузе позиция достоверна
                SendKey(Key.Space);
                await Task.Delay(300);
                Assert(paused && pauseMenuOpen && !stopPoseRollback,
                    "пауза клавишей открывает меню без отметки отката",
                    "paused=" + paused + ", menu=" + pauseMenuOpen + ", откат=" + stopPoseRollback);
                var posBeforeKeyPause = media.Position.TotalSeconds;
                // T110p3: между чтениями позиции меряем реально прошедшее стенное время. Задержка
                // Task.Delay(50) не ограничивает фактический интервал: очередь диспетчера добавляет
                // ~0,2 с, при скорости 1.5 носитель уходит на 0,3 с и фиксированный допуск 0,2 ловил
                // бы не перемотку, а дрейф (прогон 2026-12-19: интервал 0,234 с, носитель +0,333 с).
                var plainResumeClock = System.Diagnostics.Stopwatch.StartNew();
                var plainResumeButton = FindButtonByText(game.PauseMenuRoot!, "Продолжить");
                plainResumeButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(50);
                var plainResumeElapsed = plainResumeClock.Elapsed.TotalSeconds;
                // до клика трек стоит на паузе: ожидаемая позиция = позиция паузы + время после
                // пуска, умноженное на скорость; откат к началу позы (0.000) даёт отклонение в
                // величину всей позиции и проверка его ловит
                var plainResumeExpected = posBeforeKeyPause
                    + Math.Max(0.0, plainResumeElapsed - 0.01) * speedFactor; // 0,01 с — чтение позиции и клик до пуска
                Assert(Math.Abs(media.Position.TotalSeconds - plainResumeExpected) <= 0.15,
                    "«Продолжить» без отметки не перематывает",
                    "pos=" + Pos() + "s, было=" + posBeforeKeyPause.ToString("0.000", inv)
                    + ", ждали=" + plainResumeExpected.ToString("0.000", inv)
                    + ", прошло=" + plainResumeElapsed.ToString("0.000", inv) + "s");
                var plainResumed = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(plainResumed, "продолжение без отката идёт с места паузы", "paused=" + paused);

                // Покачивание головой в меню паузы продолжает танец (S76, S148)
                SendKey(Key.Space);
                await Task.Delay(300);
                Assert(paused && pauseMenuOpen, "меню паузы снова открыто",
                    "paused=" + paused + ", menu=" + pauseMenuOpen);
                OnGestureShake();
                Assert(!paused && !pauseMenuOpen, "покачивание в меню паузы продолжает танец (S76)",
                    "paused=" + paused + ", menu=" + pauseMenuOpen);

                // Голос числа ракурсов на паузе (S134, T109zc): «один ракурс» и «два ракурса» идут
                // тем же путём OnVoiceCommand, что кнопки экрана «Ракурсы эталона» на карточке;
                // настройка сохраняется сразу (в регрессиях демонстрационный файл
                // data/preview/appearance-demo.json, рабочий appearance.json не пишется), панель и
                // носитель второго вида закрываются и открываются (S131, S136)
                var viewsCountBeforeUi = viewCount;
                SendKey(Key.Space);
                await Task.Delay(300);
                Assert(paused && pauseMenuOpen, "пауза перед голосом числа ракурсов",
                    "paused=" + paused + ", menu=" + pauseMenuOpen);
                OnVoiceCommand(new VoiceCommand("один ракурс", 1.0, 0.0, VoiceAction.ViewsOne, null, null));
                await Task.Delay(300);
                var voiceOneSaved = AppearanceStore.Load(appearancePath);
                Assert(viewCount == 1 && voiceOneSaved.ViewCount == 1
                    && secondViewPanel.Visibility == Visibility.Collapsed
                    && currentVideoFile2 == null && media2.Source == null,
                    "голос «один ракурс» на паузе прячет второй вид (S136) и сохраняет настройку",
                    "viewCount=" + viewCount.ToString(inv) + ", файл=" + voiceOneSaved.ViewCount.ToString(inv)
                    + ", панель=" + secondViewPanel.Visibility
                    + ", source=" + (media2.Source == null ? "нет" : "есть"));
                OnVoiceCommand(new VoiceCommand("два ракурса", 1.0, 0.0, VoiceAction.ViewsTwo, null, null));
                await Task.Delay(300);
                var voiceTwoSaved = AppearanceStore.Load(appearancePath);
                var voiceTwoOpened = await WaitFor(() => viewCount == 2 && media2Ok, TimeSpan.FromSeconds(15));
                Assert(viewCount == 2 && voiceTwoSaved.ViewCount == 2
                    && secondViewPanel.Visibility == Visibility.Visible && voiceTwoOpened,
                    "голос «два ракурса» на паузе показывает второй вид с носителем (S131) и сохраняет настройку",
                    "viewCount=" + viewCount.ToString(inv) + ", файл=" + voiceTwoSaved.ViewCount.ToString(inv)
                    + ", панель=" + secondViewPanel.Visibility + ", media2Ok=" + media2Ok);
                if (viewsCountBeforeUi == 1)
                {
                    SetViewsCount(1); // шаги ниже рассчитаны на исходное число видов
                    await Task.Delay(300);
                }

                Assert(viewCount == viewsCountBeforeUi, "число видов возвращено к исходному",
                    "viewCount=" + viewCount.ToString(inv) + ", было=" + viewsCountBeforeUi.ToString(inv));
                // демонстрационный файл настройки оставляем с одним ракурсом: известное исходное
                // состояние для следующих регрессий (pregame и catalog идут без --views и читают файл)
                AppearanceStore.Save(appearancePath, new AppearanceSettings(1, secondViewCamera));
                SendKey(Key.Space); // продолжить после проверки: трек идёт, как до раздела
                var voiceResumed = await WaitFor(() => !paused && !pauseMenuOpen, TimeSpan.FromSeconds(8));
                Assert(voiceResumed, "после голоса числа ракурсов танец продолжился",
                    "paused=" + paused + ", menu=" + pauseMenuOpen);

                // Эталонный интервал позы (контракт «Замер по каталогу», trial-dance-flow.md): на
                // отрезке, где позу держит сам эталон, распознавание не срабатывает. Интервалы записи
                // подменяются синтетическим (у записи регрессии их нет — T109l) вокруг текущих часов.
                // Задержка 5,5 с требует идущего носителя: ступень 1.0 и носитель с нуля дают 7 с
                // (при 1.5 видео кончается через 4,7 с и пауза приходит от конца записи, находка T109li);
                // интервалы задаются ПОСЛЕ смены скорости: смена скорости пересчитывает интервалы записи
                await StopPoseRunwayAsync("эталонным интервалом позы", 0.0);
                stopPoseIntervals = new List<(double FromSec, double ToSec)> { (0.0, ClockSeconds() + 30.0) };
                stopPoseDemoFrame = StopPoseDemo.Pose();
                await Task.Delay(5500); // дольше HoldSec (4 с реального времени)
                Say("шаг=эталонный-интервал clock=" + Pos() + "s paused=" + paused);
                Assert(!paused && !pauseMenuOpen,
                    "на эталонном интервале позы распознавание не срабатывает",
                    "paused=" + paused + ", menu=" + pauseMenuOpen + ", clock=" + Pos() + "s");
                stopPoseDemoFrame = null;
                ResetStopPoseTrackers();
                speedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
                RecomputeStopPoseIntervals(); // вернуть интервалы записи
                Assert(stopPoseIntervals.Count == 0,
                    "интервалы записи восстановлены",
                    "интервалов=" + stopPoseIntervals.Count.ToString(inv));

                // T109m5: «Сначала» (R) во время отсчёта «Приготовиться» перезапускает отсчёт
                // попытки: трек стоит на нуле, идёт полный отсчёт 3-2-1 (ступень «Отсчёт» — 3),
                // по конце — пуск с нуля ровно один; тики прежнего отсчёта не долетают, попытка
                // в истории дописывается одной строкой. Профиль и оценка временные — как в
                // шаге 9 pregame (T103c): без сенсора попытку в ходу поднимает только регрессия
                var savedProfilesPathUi = profilesPath;
                var savedProfilesUi = profiles;
                var savedAppliedProfileIdUi = appliedProfileId;
                var uiHistoryDir = Path.Combine(Path.GetTempPath(), "player_trial_regress_ui_history");
                var uiProfilesPath = Path.Combine(uiHistoryDir, "profiles.json");
                if (Directory.Exists(uiHistoryDir))
                {
                    Directory.Delete(uiHistoryDir, true);
                }

                var uiProfile = UserProfile.Create("ИсторияUi", "#7FD3FF", DateTime.UtcNow);
                ProfileStore.Save(uiProfilesPath, new ProfileStoreState(new List<UserProfile> { uiProfile }, uiProfile.Id));
                profilesPath = uiProfilesPath;
                profiles = ProfileStore.Load(uiProfilesPath);
                appliedProfileId = profiles.CurrentId;
                preGame.SetProfiles(profiles);
                var uiHistoryPath = Path.Combine(uiHistoryDir, "history", profiles.CurrentId + ".jsonl");
                countdownBox.SelectedIndex = 0; // полный отсчёт попытки 3-2-1
                // попытка с трети танка плюс 0,1 (T109li): прерванная пишется только с трети танца
                // (trial-history, раздел 2), а с половины при 1.5 у HoldSec нет запаса до конца видео;
                // на ступени 1.0 от трети поза срабатывает к 6,4 с — до конца записи 7 с
                await StopPoseRunwayAsync("R в отсчёте", TrackDurationSec() / 3.0 + 0.1);
                attemptOpen = true;
                lastScore = new TrialScore(0.75, 0.72, 3, 0.8, 0.0); // оценка задана руками (--no-sensor)
                coverageSum = 24.0;
                coverageCount = 30;
                stopPoseDemoFrame = StopPoseDemo.Pose();
                var uiPoseFired = await WaitFor(() => paused && stopPoseRollback, TimeSpan.FromSeconds(10));
                speedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
                Assert(uiPoseFired, "поза остановки ставит паузу с откатом перед R в отсчёте",
                    "paused=" + paused + ", откат=" + stopPoseRollback);
                var uiPoseClock = stopPoseStartClock;
                var resumeButtonUi = FindButtonByText(game.PauseMenuRoot!, "Продолжить");
                resumeButtonUi!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // отсчёт «Приготовиться»
                await Task.Delay(300);
                Assert(resumeCountdown && countdownRemaining > 0,
                    "идёт отсчёт «Приготовиться» перед R",
                    "осталось=" + countdownRemaining.ToString(inv) + ", пригот=" + resumeCountdown);
                SendKey(Key.R); // «Сначала» во время отсчёта «Приготовиться» (T109m5)
                stopPoseDemoFrame = null;
                await Task.Delay(300);
                Assert(!resumeCountdown && countdownRemaining == 3,
                    "R во время отсчёта «Приготовиться» даёт отсчёт попытки с трёх",
                    "осталось=" + countdownRemaining.ToString(inv) + ", пригот=" + resumeCountdown);
                Assert(game.PrepareTextElement.Visibility == Visibility.Collapsed,
                    "надпись «Приготовиться» снята после R",
                    "видимость=" + game.PrepareTextElement.Visibility);
                Assert(paused && media.Position.TotalSeconds <= 0.5,
                    "трек стоит на нуле во время перезапущенного отсчёта",
                    "paused=" + paused + ", pos=" + Pos() + "s");
                if (viewCount == 2 && media2Ok)
                {
                    // «Сначала» во время отсчёта ведёт оба носителя (T109zb): второй тоже на нуле и стоит
                    Assert(paused && media2.Position.TotalSeconds <= 0.5,
                        "второй вид стоит на нуле во время перезапущенного отсчёта",
                        "paused=" + paused + ", pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv) + "s");
                }

                var uiRestarted = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(uiRestarted, "после перезапущенного отсчёта попытка стартовала", "paused=" + paused);
                Assert(media.Position.TotalSeconds < 1.0, "попытка стартовала с нуля", "pos=" + Pos() + "s");
                if (viewCount == 2 && media2Ok)
                {
                    Assert(media2.Position.TotalSeconds < 1.0,
                        "после отсчёта оба вида стартовали с нуля",
                        "pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv) + "s");
                }
                await Task.Delay(1500);
                var uiPosAfterStart = media.Position.TotalSeconds;
                Assert(uiPosAfterStart > 0.5,
                    "повторного рестарта нет: носитель ушёл с нуля за 1,5 с",
                    "pos=" + uiPosAfterStart.ToString("0.000", inv));
                var uiHistoryLines = TrialHistory.Load(uiHistoryPath).Count;
                Assert(uiHistoryLines == 1,
                    "в истории одна новая попытка (устаревший тик не дописал вторую)",
                    "строк=" + uiHistoryLines.ToString(inv)
                    + ", clock прерванной=" + uiPoseClock.ToString("0.000", inv));

                // T109m5: R во время отсчёта попытки перезапускает отсчёт с трёх
                var startButtonUi = FindButtonByText(game.Bottom, "Старт");
                Assert(startButtonUi != null, "кнопка «Старт» попытки в нижней полосе найдена",
                    "кнопка=" + (startButtonUi != null));
                startButtonUi!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // отсчёт попытки (S14)
                await Task.Delay(300);
                Assert(paused && countdownRemaining == 3 && !resumeCountdown,
                    "«Старт» дал отсчёт попытки с трёх",
                    "paused=" + paused + ", осталось=" + countdownRemaining.ToString(inv));
                SendKey(Key.R); // «Сначала» во время отсчёта попытки (T109m5)
                await Task.Delay(300);
                Assert(countdownRemaining == 3 && !resumeCountdown,
                    "R во время отсчёта попытки перезапускает отсчёт с трёх",
                    "осталось=" + countdownRemaining.ToString(inv) + ", пригот=" + resumeCountdown);
                var uiRestarted2 = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(uiRestarted2, "после R в отсчёте попытки попытка стартовала с нуля", "paused=" + paused);
                await Task.Delay(1500);
                Assert(media.Position.TotalSeconds > 0.5,
                    "после R в отсчёте попытки повторного рестарта нет",
                    "pos=" + Pos() + "s");
                Assert(TrialHistory.Load(uiHistoryPath).Count == 1,
                    "история не дополнена рестартом в отсчёте попытки",
                    "строк=" + TrialHistory.Load(uiHistoryPath).Count.ToString(inv));
                profilesPath = savedProfilesPathUi; // восстановление профиля и ступени «Отсчёт»
                profiles = savedProfilesUi;
                appliedProfileId = savedAppliedProfileIdUi;
                preGame.SetProfiles(profiles);
                countdownBox.SelectedIndex = 2;

                // T109n: ожидание начальной позы (S104, S105): «Старт» при сенсорной сессии
                // открывает ожидание вместо отсчёта; кадр, равный track.Sample(0), удержанный
                // StartGateHoldSec (4 с, T110v), запускает отсчёт, а за 3 секунды — ещё нет;
                // стойка не-начальной позы за 2 секунды не запускает; «К трекам» выходит
                // из ожидания. Сенсора в регрессии нет: суррогат сессии и кадр игрока —
                // startGateDemoFrame, как stopPoseDemoFrame у позы остановки.
                // Блок идёт на записи без видео и музыки (T109zg): носитель — резервные часы,
                // тот случай, где ожидание раньше позволяло часам идти и призраку танцевать;
                // дальше по сценарию запись opts.Seq открывается заново (блок показа)
                LoadRecord("gLO_sFM_cAll_d14_mLO1_ch09");
                await Task.Delay(300);
                Assert(!videoOk, "запись блока ожидания без видео",
                    "videoOk=" + videoOk + ", mediaOk=" + mediaOk);
                countdownBox.SelectedIndex = 0; // полный отсчёт попытки 3-2-1 после выхода из ожидания
                var gateStartButton = FindButtonByText(game.Bottom, "Старт");
                Assert(gateStartButton != null, "кнопка «Старт» найдена перед ожиданием позы",
                    "кнопка=" + (gateStartButton != null));
                startGateSessionDemo = true; // суррогат сессии: ожидание открывается без сенсора (T109zg)
                startGateDemoFrame = null; // человека в кадре нет: StartGateWanted держит суррогат сессии
                                           // (основание ожидания), подсказку «Войдите в кадр целиком» ставит тик;
                                           // фикстура «не начальной позы» ниже — кадр эталона из середины
                                           // танца (T109lk), стойка StopPoseDemo в мёртвой зоне не годится
                gateStartButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(300);
                Assert(startGate && paused && media.Position.TotalSeconds <= 0.5,
                    "«Старт» при суррогате сессии открывает ожидание начальной позы",
                    "gate=" + startGate + ", paused=" + paused + ", pos=" + Pos() + "s");
                Assert(!game.StopPoseHoldVisible,
                    "в ожидании начальной позы индикатор скрыт",
                    "виден=" + game.StopPoseHoldVisible + ", gate=" + startGate);
                Assert(game.StartGateRoot.Visibility == Visibility.Visible,
                    "экран ожидания начальной позы показан", "Root=" + game.StartGateRoot.Visibility);
                startGateDemoFrame = null; // человека в кадре нет: подсказку ставит тик ожидания
                await Task.Delay(300);
                Assert(game.StartGateHintText == "Войдите в кадр целиком",
                    "без человека в кадре подсказка «Войдите в кадр целиком»",
                    "подсказка=" + game.StartGateHintText);
                Assert(countdownRemaining == 0,
                    "отсчёт во время ожидания не идёт", "осталось=" + countdownRemaining.ToString(inv));

                // поза из середины танца — не начальная: среднее отклонение больше мёртвой зоны,
                // за 2 секунды отсчёт не запускается. Стойка StopPoseDemo не годится: её среднее
                // в мёртвой зоне, правило «встал» (S104: среднее и покрытие) честно закрывает
                // ожидание отсчётом, несовпадение подсказкой отдельной конечности не мешает
                // (находка T109lk: gate=False, осталось=2 на прогоне 03:03)
                startGateDemoFrame = track!.Sample(TrackDurationSec() * 0.5);
                await Task.Delay(2000);
                Assert(startGate && countdownRemaining == 0,
                    "поза не в начальной стойке за 2 секунды не запускает отсчёт",
                    "gate=" + startGate + ", осталось=" + countdownRemaining.ToString(inv));
                Assert(game.StartGateHintText.Length > 0 && game.StartGateHintText != "Войдите в кадр целиком",
                    "подсказка ожидания называет несовпадающие конечности",
                    "подсказка=" + game.StartGateHintText);
                Assert(ClockSeconds() == 0,
                    "часы трека в ожидании стоят на нуле при носителе-резерве (S104, T109zg)",
                    "clock=" + ClockSeconds().ToString("0.000", inv) + ", gate=" + startGate);
                if (viewCount == 2)
                {
                    // призрак второго вида у записи без видео (S133, T109zg): показан, кадры
                    // эталона на месте, проекция внутри холста — раньше кадр замерал на запасном
                    // виде, посчитанном для панели 0x0 первого рендера, и рисовал мимо холста
                    shell.UpdateLayout();
                    Assert(secondGhost.Visibility == Visibility.Visible
                            && secondViewPanel.Visibility == Visibility.Visible
                            && track != null && track.Frames.Count > 0,
                        "без видео при двух ракурсах призрак второго вида показан с кадрами эталона",
                        "призрак=" + secondGhost.Visibility + ", панель=" + secondViewPanel.Visibility
                        + ", кадров=" + (track?.Frames.Count ?? 0).ToString(inv));
                    var secondBounds = secondGhost.ReferenceBounds();
                    Assert(!secondBounds.IsEmpty && secondBounds.Left >= -2.0 && secondBounds.Top >= -2.0
                            && secondBounds.Right <= secondGhost.ActualWidth + 2.0
                            && secondBounds.Bottom <= secondGhost.ActualHeight + 2.0,
                        "призрак второго вида проецируется в панель, а не мимо холста",
                        "bounds=" + secondBounds.ToString(inv) + ", холст="
                        + secondGhost.ActualWidth.ToString("0", inv)
                        + "x" + secondGhost.ActualHeight.ToString("0", inv));
                }

                // кадр, равный track.Sample(0): три секунды — ещё нет (меньше StartGateHoldSec,
                // T110v), удержанный StartGateHoldSec — обычный отсчёт попытки. Удержание идёт
                // по настоящим часам: предел ожидания не меньше 8 секунд (правило T110v)
                startGateDemoFrame = track!.Sample(0);
                await Task.Delay(3000);
                Assert(startGate && countdownRemaining == 0,
                    "кадр Sample(0) за 3 секунды (меньше StartGateHoldSec) отсчёт не запускает",
                    "gate=" + startGate + ", осталось=" + countdownRemaining.ToString(inv));
                var gateCountdown = await WaitFor(() => countdownRemaining > 0, TimeSpan.FromSeconds(8));
                Assert(gateCountdown && !startGate,
                    "кадр Sample(0), удержанный StartGateHoldSec (4 с), запускает отсчёт",
                    "осталось=" + countdownRemaining.ToString(inv) + ", gate=" + startGate);
                Assert(game.StartGateRoot.Visibility == Visibility.Collapsed,
                    "экран ожидания закрыт с началом отсчёта", "Root=" + game.StartGateRoot.Visibility);
                var gateStarted = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(gateStarted && media.Position.TotalSeconds < 1.0,
                    "после отсчёта попытка стартовала с нуля", "paused=" + paused + ", pos=" + Pos() + "s");

                // «Сначала» (R) посреди танца открывает ожидание заново: носитель на нуле,
                // отсчёта нет (S104: ожидание и отсчёт идут с начала)
                startGateDemoFrame = StopPoseDemo.Pose();
                SendKey(Key.R);
                await Task.Delay(300);
                Assert(startGate && paused && media.Position.TotalSeconds <= 0.5 && countdownRemaining == 0,
                    "«Сначала» посреди танца открывает ожидание начальной позы",
                    "gate=" + startGate + ", paused=" + paused + ", pos=" + Pos()
                    + "s, осталось=" + countdownRemaining.ToString(inv));

                // «К трекам» (кнопка шапки) — выход из ожидания (S104)
                var gateTracksButton = FindButtonByText(game.Top, "К трекам");
                Assert(gateTracksButton != null, "кнопка «К трекам» в шапке найдена",
                    "кнопка=" + (gateTracksButton != null));
                gateTracksButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(300);
                Assert(!startGate && stage == Stage.PreGame && game.StartGateRoot.Visibility == Visibility.Collapsed,
                    "«К трекам» выходит из ожидания начальной позы",
                    "gate=" + startGate + ", stage=" + stage + ", Root=" + game.StartGateRoot.Visibility);

                // возврат в игру тем же путём, что карточка записи: «Старт» → ожидание → отсчёт → пуск
                ShowPreGame(false);
                startGateDemoFrame = track!.Sample(0);
                gateStartButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var gateCountdown2 = await WaitFor(() => countdownRemaining > 0, TimeSpan.FromSeconds(8)); // удержание StartGateHoldSec (T110v)
                Assert(gateCountdown2 && !startGate,
                    "после «К трекам» «Старт» снова идёт через ожидание",
                    "осталось=" + countdownRemaining.ToString(inv) + ", gate=" + startGate);
                var gateStarted2 = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(gateStarted2 && media.Position.TotalSeconds < 1.0,
                    "повторный пуск после ожидания идёт с нуля", "paused=" + paused + ", pos=" + Pos() + "s");
                startGateDemoFrame = null; // суррогат сессии снят: дальше ожидания нет
                startGateSessionDemo = false;
                Assert(!startGate, "ожидание закрыто после пуска", "gate=" + startGate);
                countdownBox.SelectedIndex = 2; // ступень «Отсчёт» возвращена

                // T109o2: предложение показа и режим показа (S106, trial-dance-flow.md): временный
                // профиль с пустой историей — первый «Старт» карточки открывает предложение;
                // «Посмотреть» играет носитель без оценки; показ останавливают кнопка и поза
                // остановки; «Показ закончен»: «Танцевать» без сенсора даёт отсчёт; показ записан
                // строкой с preview и итогом 0; повторный «Старт» предложения не открывает
                countdownBox.SelectedIndex = 0; // полный отсчёт попытки 3-2-1 после «Танцевать»
                var savedProfilesPathO2 = profilesPath;
                var savedProfilesO2 = profiles;
                var savedAppliedProfileIdO2 = appliedProfileId;
                var previewHistoryDir = Path.Combine(Path.GetTempPath(), "player_trial_regress_preview_history");
                var previewProfilesPath = Path.Combine(previewHistoryDir, "profiles.json");
                if (Directory.Exists(previewHistoryDir))
                {
                    Directory.Delete(previewHistoryDir, true);
                }

                var previewProfile = UserProfile.Create("ПоказUi", "#7FD3FF", DateTime.UtcNow);
                ProfileStore.Save(previewProfilesPath, new ProfileStoreState(new List<UserProfile> { previewProfile }, previewProfile.Id));
                profilesPath = previewProfilesPath;
                profiles = ProfileStore.Load(previewProfilesPath);
                appliedProfileId = profiles.CurrentId;
                preGame.SetProfiles(profiles);
                historyOwner = string.Empty; // EnsureHistory при показе карточки читает историю нового профиля
                previewOfferShownSeq = null; // предложение ещё не показывали (поля окна от прежних шагов)
                if (catalog.Count == 0)
                {
                    // регрессия ui идёт без --ui game: каталог игры при старте окна не загружался,
                    // OpenRecord по пустому каталогу молча не открывает карточку (находка T109lk)
                    catalog = RecordCatalog.LoadGame(Path.Combine(RepoRoot(), "specs", "player"));
                }
                var previewHistoryPath = Path.Combine(previewHistoryDir, "history", profiles.CurrentId + ".jsonl");
                try
                {
                    BackToLibrary(); // из игры на экраны до трека: главное меню (прерванной попытки нет — скоринга не было)
                    OpenRecord(opts.Seq);
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.Record, "карточка записи открыта для показа",
                        "screen=" + preGame.CurrentScreen);
                    var offerStartButton = FindButtonByText(preGame.GestureRoot!, "Старт");
                    Assert(offerStartButton != null, "«Старт» карточки найден перед предложением показа",
                        "кнопка=" + (offerStartButton != null));
                    if (offerStartButton != null) // без кнопки сценарий падал NullReferenceException (T109lk)
                    {
                        offerStartButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    }
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.PreviewOffer && preGame.PreviewOfferRoot != null,
                        "первый «Старт» карточки открывает предложение показа",
                        "screen=" + preGame.CurrentScreen + ", Root=" + (preGame.PreviewOfferRoot != null));
                    Assert(FindButtonByText(preGame.GestureRoot!, "Посмотреть") != null
                            && FindButtonByText(preGame.GestureRoot!, "Сразу танцевать") != null,
                        "ряд 2 предложения: «Посмотреть» и «Сразу танцевать»",
                        "screen=" + preGame.CurrentScreen);
                    Assert(preGame.HeaderText == "Показ", "шапка предложения называет экран",
                        "header=" + preGame.HeaderText);

                    // покачивание головы («нет») с предложения ведёт на карточку записи, как
                    // «‹ Назад» (S106, T109zg); уход с экрана закрывает предложение за запуск
                    // окна — для «Посмотреть» ниже предложение открывают повторным «Стартом»
                    OnGestureShake();
                    Assert(preGame.CurrentScreen == PreGameScreen.Record && stage == Stage.PreGame,
                        "покачивание на предложении ведёт на карточку записи",
                        "screen=" + preGame.CurrentScreen + ", stage=" + stage);
                    previewOfferShownSeq = null;
                    var offerStartButtonAgain = FindButtonByText(preGame.GestureRoot!, "Старт");
                    Assert(offerStartButtonAgain != null, "«Старт» карточки найден после возврата с предложения",
                        "кнопка=" + (offerStartButtonAgain != null));
                    offerStartButtonAgain!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.PreviewOffer,
                        "повторный «Старт» после покачивания снова открывает предложение",
                        "screen=" + preGame.CurrentScreen);

                    // «Посмотреть»: ступень Play в режиме показа — носитель с нуля, надпись и кнопка
                    var watchButton = FindButtonByText(preGame.GestureRoot!, "Посмотреть");
                    Assert(watchButton != null, "кнопка «Посмотреть» найдена на предложении",
                        "кнопка=" + (watchButton != null));
                    watchButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    var previewPlaying = await WaitFor(() => stage == Stage.Play && previewMode && !paused, TimeSpan.FromSeconds(8));
                    Assert(previewPlaying, "«Посмотреть» открыл режим показа: носитель идёт",
                        "stage=" + stage + ", показ=" + previewMode + ", paused=" + paused);
                    Assert(game.PreviewRoot.Visibility == Visibility.Visible, "надпись «Показ» показана",
                        "Root=" + game.PreviewRoot.Visibility);
                    var previewStopButton = FindButtonByText(game.Bottom, "Остановить показ");
                    Assert(previewStopButton != null, "кнопка «Остановить показ» в нижней полосе HUD",
                        "кнопка=" + (previewStopButton != null));
                    Assert(lastScore == null, "оценка в показе не считается", "score=" + (lastScore != null));
                    await Task.Delay(1200);
                    Assert(!paused && media.Position.TotalSeconds > 0.5,
                        "показ идёт с нуля и уходит с нуля", "paused=" + paused + ", pos=" + Pos() + "s");

                    // кнопка «Остановить показ» — конец показа
                    previewStopButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(!previewMode && preGame.CurrentScreen == PreGameScreen.PreviewDone && stage == Stage.PreGame,
                        "кнопка остановила показ: открыт экран «Показ закончен»",
                        "показ=" + previewMode + ", screen=" + preGame.CurrentScreen + ", stage=" + stage);
                    Assert(game.PreviewRoot.Visibility == Visibility.Collapsed, "надпись «Показ» скрыта после конца показа",
                        "Root=" + game.PreviewRoot.Visibility);
                    Assert(FindButtonByText(preGame.GestureRoot!, "Танцевать") != null
                            && FindButtonByText(preGame.GestureRoot!, "К трекам") != null,
                        "ряд 2 «Показа закончен»: «Танцевать» и «К трекам»",
                        "screen=" + preGame.CurrentScreen);
                    var previewRows = TrialHistory.Load(previewHistoryPath);
                    Assert(previewRows.Count == 1 && previewRows[0].Preview && previewRows[0].Total01 == 0.0,
                        "показ записан строкой preview с итогом 0",
                        "строк=" + previewRows.Count + (previewRows.Count > 0
                            ? ", preview=" + previewRows[0].Preview
                                + ", total=" + previewRows[0].Total01.ToString("0.###", inv)
                            : string.Empty));

                    // «Танцевать» с «Показа закончен»: без сенсора — сразу отсчёт попытки (S106)
                    var danceNowButton = FindButtonByText(preGame.GestureRoot!, "Танцевать");
                    Assert(danceNowButton != null, "кнопка «Танцевать» найдена на «Показе закончен»",
                        "кнопка=" + (danceNowButton != null));
                    danceNowButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(stage == Stage.Play && countdownRemaining > 0 && !previewMode,
                        "«Танцевать» начал попытку с отсчётом (без сенсора ожидания нет)",
                        "stage=" + stage + ", осталось=" + countdownRemaining.ToString(inv)
                        + ", показ=" + previewMode);
                    var attemptStarted = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                    Assert(attemptStarted && media.Position.TotalSeconds < 1.0,
                        "попытка после «Танцевать» стартовала с нуля", "paused=" + paused + ", pos=" + Pos() + "s");

                    // уход до трети танца строки попытки не пишет: история только с показом
                    BackToLibrary();
                    Assert(TrialHistory.Load(previewHistoryPath).Count == 1,
                        "прерванная до трети попытка строки не добавила",
                        "строк=" + TrialHistory.Load(previewHistoryPath).Count);

                    // повторный «Старт» предложения не открывает (строка с preview в истории)
                    OpenRecord(opts.Seq);
                    var repeatStartButton = FindButtonByText(preGame.GestureRoot!, "Старт");
                    Assert(repeatStartButton != null, "«Старт» карточки найден для повтора",
                        "кнопка=" + (repeatStartButton != null));
                    repeatStartButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    await Task.Delay(300);
                    Assert(preGame.CurrentScreen != PreGameScreen.PreviewOffer && stage == Stage.Play && countdownRemaining > 0,
                        "повторный «Старт» предложения не открывает",
                        "screen=" + preGame.CurrentScreen + ", осталось=" + countdownRemaining.ToString(inv));

                    // поза остановки останавливает показ: фикстура — файл истории временного
                    // профиля очищается и отметка предложения снимается, показ доступен снова
                    File.Delete(previewHistoryPath);
                    historyOwner = string.Empty;
                    previewOfferShownSeq = null;
                    BackToLibrary();
                    OpenRecord(opts.Seq);
                    shell.UpdateLayout();
                    var offerStartButton2 = FindButtonByText(preGame.GestureRoot!, "Старт");
                    Assert(offerStartButton2 != null, "«Старт» карточки найден перед вторым показом",
                        "кнопка=" + (offerStartButton2 != null));
                    offerStartButton2!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.PreviewOffer,
                        "после очистки фикстуры предложение снова открыто", "screen=" + preGame.CurrentScreen);
                    FindButtonByText(preGame.GestureRoot!, "Посмотреть")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    var previewPlaying2 = await WaitFor(() => stage == Stage.Play && previewMode && !paused, TimeSpan.FromSeconds(8));
                    Assert(previewPlaying2, "второй показ пошёл", "stage=" + stage + ", paused=" + paused);
                    stopPoseDemoFrame = StopPoseDemo.Pose();
                    var poseEndedPreview = await WaitFor(() => !previewMode && preGame.CurrentScreen == PreGameScreen.PreviewDone,
                        TimeSpan.FromSeconds(12)); // HoldSec позы 4 с (S101)
                    Assert(poseEndedPreview, "поза остановки остановила показ: «Показ закончен»",
                        "показ=" + previewMode + ", screen=" + preGame.CurrentScreen);
                    stopPoseDemoFrame = null;
                    var previewRows2 = TrialHistory.Load(previewHistoryPath);
                    Assert(previewRows2.Count == 1 && previewRows2[0].Preview,
                        "показ, остановленный позой, записан строкой preview",
                        "строк=" + previewRows2.Count);

                    // «К трекам» с «Показа закончен» ведёт в главное меню
                    FindButtonByText(preGame.GestureRoot!, "К трекам")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(preGame.CurrentScreen == PreGameScreen.Menu && stage == Stage.PreGame,
                        "«К трекам» с «Показа закончен» ведёт в главное меню",
                        "screen=" + preGame.CurrentScreen + ", stage=" + stage);
                    Assert(TrialHistory.Load(previewHistoryPath).Count == 1,
                        "уход с «Показа закончен» новых строк не пишет",
                        "строк=" + TrialHistory.Load(previewHistoryPath).Count);
                }
                finally
                {
                    profilesPath = savedProfilesPathO2;
                    profiles = savedProfilesO2;
                    appliedProfileId = savedAppliedProfileIdO2;
                    preGame.SetProfiles(profiles);
                    historyOwner = string.Empty;
                    countdownBox.SelectedIndex = 2; // ступень «Отсчёт» возвращена
                    if (mediaOk && paused)
                    {
                        TogglePlay(); // блок ушёл с паузой («К трекам» и концы показа): вернуть игру для шага F4
                    }
                }

                // F4 возвращает отладку
                var p1 = media.Position.TotalSeconds;
                SendKey(Key.F4);
                await Task.Delay(300);
                Say("шаг=F4-отладка uiMode=" + uiMode + " pos=" + Pos() + "s paused=" + paused);
                Assert(uiMode == UiMode.Debug, "F4 возвращает отладку", "uiMode=" + uiMode);
                Assert(bars.Visibility == Visibility.Visible, "панели отладки показаны", "bars=" + bars.Visibility);
                Assert(game.Top.Visibility == Visibility.Collapsed, "полоса HUD сверху скрыта", "Top=" + game.Top.Visibility);
                Assert(game.Bottom.Visibility == Visibility.Collapsed, "полоса HUD снизу скрыта", "Bottom=" + game.Bottom.Visibility);
                Assert(game.Overlay.Visibility == Visibility.Collapsed, "слой оверлеев скрыт", "Overlay=" + game.Overlay.Visibility);
                Assert(angleRing.Parent == controls,
                    "кольцо камер в панели управления отладки (T109le: из игры не уходит)",
                    "parent=" + (angleRing.Parent?.GetType().Name ?? "null"));
                Assert(hudPlate.Visibility == Visibility.Visible, "HUD отладки показан", "hudPlate=" + hudPlate.Visibility);
                Assert(ghost.ShowLabels == true, "подписи сцены показаны", "ShowLabels=" + ghost.ShowLabels);
                Assert(!paused, "видео не на паузе", "paused=" + paused);

                // видео идёт дальше, скорость и «Кадр» сохранены
                await Task.Delay(1000);
                Say("шаг=отладка-1с pos=" + Pos() + "s speedFactor=" + speedFactor.ToString("0.0", inv));
                Assert(media.Position.TotalSeconds > p1, "видео идёт дальше после возврата", "pos=" + Pos() + "s, p1=" + p1.ToString("0.000", inv));
                Assert(speedFactor == 1.5, "скорость 1.5 сохранена в отладке", "speedFactor=" + speedFactor.ToString("0.0", inv));
                Assert(Math.Round(zoomSlider.Value, 1) == 2.0, "«Кадр» 2.0 сохранён в отладке", "zoom=" + Math.Round(zoomSlider.Value, 1).ToString("0.0", inv));
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс ui: PASS."
                : "Регресс ui: FAIL — " + failures[0]);
            File.AppendAllLines(RepoPath("data/preview/trial-regress-ui.log"), log);
            Close();
        }

        /// <summary>
        /// Регрессия игры по записи сенсора (--regress capture, specs/player/trial-replay.md,
        /// S126, T111c, один запуск окна, только вместе с --replay): игра идёт по записи от
        /// начала до конца — ритуал входа, узнавание, ответы головой, курсор жеста, настройка
        /// сцены, танец; окно пишет протокол data/preview/trial-regress-capture.log по строке на
        /// событие «&lt;секунда записи&gt; &lt;событие&gt; &lt;подробности&gt;»: фазы ритуала и
        /// результат узнавания (имя, сходство), смены экранов до игры и стадия окна, шаги и
        /// принятые точки настройки сцены (проход, точка, направление луча, среднее смещение),
        /// срабатывание и начало удержания позы остановки
        /// танца, кивок и покачивание на каждом кадре события, курсор жеста раз в 0,5 секунды
        /// записи (пиксели окна, азимут и угол луча в градусах), конец записи. События жестов и
        /// курсора считает отдельный трекер жестов окна (captureGestures), который на игру не
        /// влияет. Проверки ожиданий по имени файла записи: «movements» — кивки в 26,3–47,0 с
        /// не меньше 5 и в 0–26,2 с ни одного, покачивания в 47,0–81,9 с не меньше 8 и в
        /// 0–47,0 с ни одного, кивков в 47,0–100 с ни одного (повороты головы не кивок, T110m2);
        /// удержания позы остановки (82,30–86,67; 89,84–93,47; 96,44–99,97 с)
        /// идут в протокол без утверждений; «pointing» — честные метрики курсора строкой «cursor:»
        /// (T110h5, градусы выданного луча, шаги и размах только по честным парам: непрерывное
        /// наведение без сброса фильтров, обе точки курсора внутри экрана): 99-й процентиль шага
        /// в спокойных кадрах не больше 2,4 градуса, доля шагов больше 0,36 градуса не больше 36%,
        /// размах выданного направления за 1 секунду (p90) не больше 2,5 градуса, отставание
        /// выданного направления от сырого луча при скорости сырого луча больше 20 град/с (p90)
        /// не больше 5,0 градуса;
        /// любой другой файл — только «запись прочитана до конца» (последняя секунда не меньше
        /// длительности − 0,5). Конец записи: 3 секунды без нового кадра и неизменная секунда
        /// записи, либо --replay-loop и прошла длительность записи. Итог — последней строкой
        /// RESULT; код выхода 0 и при неудаче. Хранилище профилей — демонстрационное, тот же
        /// путь настройки, что у регрессии pregame. Лог перезаписывается целиком по ходу прогона:
        /// падение окна не теряет протокол.
        /// </summary>
        private async Task RunCaptureRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new List<string>();
            var failures = new List<string>();
            var logPath = RepoPath("data/preview/trial-regress-capture.log");
            void Say(string line) => log.Add("[" + DateTime.Now.ToString("HH:mm:ss.fff", inv) + "] " + line);
            void Assert(bool ok, string name, string detail)
            {
                Say("ASSERT " + name + ": " + (ok ? "PASS" : "FAIL") + " (" + detail + ")");
                if (!ok)
                {
                    failures.Add(name + " (" + detail + ")");
                }
            }

            void Flush() => File.WriteAllLines(logPath, log); // перезапись целиком: протокол переживёт падение окна
            string S(double sec) => sec.ToString("0.00", inv);

            Say("regress capture: старт (seq=" + opts.Seq + ", replay=" + Path.GetFileName(opts.Replay ?? string.Empty)
                + ", скорость=" + opts.ReplaySpeed.ToString("0.0#", inv) + ", loop=" + opts.ReplayLoop.ToString(inv) + ")");

            // демонстрационное хранилище профилей — тот же путь настройки, что у регрессии pregame
            // (T111c): рабочий файл профилей не используется, узнавание по записи идёт против демо-хранилища
            profilesPath = Path.Combine(RepoRoot(), "data", "preview", "pre-game", "profiles-regress.json");
            if (File.Exists(profilesPath))
            {
                File.Delete(profilesPath);
            }

            profiles = DemoProfiles.Build(withDemo: true, demoCurrent: false);
            appliedProfileId = profiles.CurrentId;
            preGame.SetProfiles(profiles);
            saySink = line => Say(line); // строки SayDebug («сходство N», «угол N принят…») идут в протокол (T111c)

            var s = session;
            var duration = s?.Source is ReplayPoseSource replay ? replay.DurationSec : 0.0;
            if (s == null)
            {
                // старт записи не удался: окно уже показало «Сенсор не запустился…» (StartAsync) —
                // в протокол честный FAIL и закрытие, как у остальных регрессий
                Assert(false, "запись открылась", "сессия не запустилась, причина в статусе окна");
            }
            else
            {
                Say("запись открыта: длительность " + duration.ToString("0.0", inv) + " с, скорость "
                    + opts.ReplaySpeed.ToString("0.0#", inv) + (opts.ReplayLoop ? ", по кругу" : string.Empty));

                // события окна между тиками: фазы ритуала, узнавание, экраны, стадия, настройка
                // сцены, поза остановки; события трекера протокола вынимаются из captureEvents
                var lastPhase = lastRitualState.Phase;
                var matchKey = string.Empty;
                var lastScreen = preGame.CurrentScreen;
                var lastStage = stage;
                var lastSetup = string.Empty;
                var stopHoldingSeen = false;
                var stopFiredSeen = false;
                void Pump()
                {
                    var sec = ReplaySec();
                    var phase = lastRitualState.Phase;
                    if (phase != lastPhase)
                    {
                        lastPhase = phase;
                        Say(S(sec) + " ritual " + phase);
                        if (phase == RitualPhase.Waiting)
                        {
                            matchKey = string.Empty; // новый заход ритуала: результат узнавания ждём заново
                        }
                    }

                    if ((phase == RitualPhase.Done || phase == RitualPhase.TimedOut) && matchKey.Length == 0)
                    {
                        matchKey = phase + "|" + ritualMatch.Similarity.ToString("0.000", inv);
                        Say(S(sec) + " match " + (ritualMatch.Profile != null ? ritualMatch.Profile.Name : "нет")
                            + " " + ritualMatch.Similarity.ToString("0.000", inv));
                    }

                    if (preGame.CurrentScreen != lastScreen)
                    {
                        lastScreen = preGame.CurrentScreen;
                        Say(S(sec) + " screen " + lastScreen);
                    }

                    if (stage != lastStage)
                    {
                        lastStage = stage;
                        Say(S(sec) + " stage " + lastStage);
                    }

                    var setupText = preGame.SceneSetupResultText;
                    if (setupText.Length > 0 && setupText != lastSetup)
                    {
                        lastSetup = setupText;
                        Say(S(sec) + " setup " + setupText); // «Принято», «Сцена настроена», «Точность низка (N см)»
                    }

                    var stopState = stopPoseTrackers[0].State;
                    if (stopState == StopPoseState.Holding && !stopHoldingSeen)
                    {
                        stopHoldingSeen = true;
                        Say(S(sec) + " stoppose начало удержания");
                    }

                    if (stopState == StopPoseState.Fired && !stopFiredSeen)
                    {
                        stopFiredSeen = true;
                        Say(S(sec) + " stoppose сработала");
                    }

                    if (stopState == StopPoseState.None)
                    {
                        stopHoldingSeen = false;
                        stopFiredSeen = false;
                    }

                    lock (captureSync)
                    {
                        foreach (var line in captureEvents)
                        {
                            Say(line);
                        }

                        captureEvents.Clear();
                    }

                    Flush();
                }

                try
                {
                    // конец записи (T111c): без loop — 3 секунды без нового кадра и неизменная
                    // секунда записи; с loop — прошла длительность записи в пересчёте на скорость
                    var startedUtc = DateTime.UtcNow;
                    var lastSeenSec = -1.0;
                    var ended = false;
                    var endSec = 0.0;
                    var endNote = string.Empty;
                    while (!ended)
                    {
                        await Task.Delay(100);
                        Pump();
                        var sec = ReplaySec();
                        if (opts.ReplayLoop)
                        {
                            var wallPlayed = (DateTime.UtcNow - startedUtc).TotalSeconds;
                            if (duration > 0 && wallPlayed >= duration / Math.Max(0.01, opts.ReplaySpeed))
                            {
                                ended = true;
                                endSec = sec;
                                endNote = "loop: прошло " + duration.ToString("0.0", inv) + " с записи";
                            }
                        }
                        else if (captureLastFrameTicks != 0)
                        {
                            var idleSec = (DateTime.UtcNow.Ticks - captureLastFrameTicks) / 1e7;
                            if (lastSeenSec >= 0 && idleSec >= 3.0 && sec == lastSeenSec)
                            {
                                ended = true;
                                endSec = sec;
                                endNote = "3 секунды без нового кадра";
                            }

                            lastSeenSec = sec;
                        }

                        if (!ended && (DateTime.UtcNow - startedUtc).TotalSeconds > Math.Max(180.0, duration + 180.0))
                        {
                            ended = true; // страховка от вечного ожидания: итог решит «запись прочитана до конца»
                            endSec = sec;
                            endNote = "таймаут ожидания конца записи";
                        }
                    }

                    Say(S(endSec) + " end" + (endNote.Length > 0 ? " (" + endNote + ")" : string.Empty));

                    // запись прочитана до конца — единственное общее утверждение (S126)
                    var finalSec = ReplaySec();
                    var readToEnd = opts.ReplayLoop || finalSec >= duration - 0.5;
                    Assert(readToEnd, "запись прочитана до конца",
                        "сек=" + finalSec.ToString("0.00", inv) + " длительность=" + duration.ToString("0.0", inv)
                        + (opts.ReplayLoop ? " loop" : string.Empty));

                    List<double> nodSecs;
                    List<double> shakeSecs;
                    List<CaptureCursorSample> buffer;
                    List<CursorFrameSample> frames;
                    lock (captureSync)
                    {
                        nodSecs = new List<double>(captureNodSecs);
                        shakeSecs = new List<double>(captureShakeSecs);
                        buffer = new List<CaptureCursorSample>(captureCursorBuffer);
                        frames = new List<CursorFrameSample>(captureCursorFrames); // честные метрики (T110h5)
                    }

                    Say("кадров протокола: кивков=" + nodSecs.Count.ToString(inv)
                        + " покачиваний=" + shakeSecs.Count.ToString(inv)
                        + " кадров курсора=" + buffer.Count.ToString(inv));
                    var expectations = CaptureRegression.ExpectationsOf(opts.Replay);
                    var expectationsName = expectations switch
                    {
                        CaptureRegression.Expectations.Movements => "movements",
                        CaptureRegression.Expectations.Pointing => "pointing",
                        _ => "None"
                    };
                    Say("ожидания: " + expectationsName + " по пути " + (opts.Replay ?? string.Empty));
                    if (expectations == CaptureRegression.Expectations.Movements)
                    {
                        // ожидания по записи владельца «movements» (спека trial-replay, T110m, T110n)
                        Assert(CaptureRegression.CountEvents(nodSecs, 26.3, 47.0) >= 5,
                            "кивков в 26,3–47,0 с не меньше 5",
                            "найдено=" + CaptureRegression.CountEvents(nodSecs, 26.3, 47.0).ToString(inv));
                        Assert(CaptureRegression.CountEvents(nodSecs, 0.0, 26.2) == 0,
                            "кивков в 0–26,2 с нет",
                            "найдено=" + CaptureRegression.CountEvents(nodSecs, 0.0, 26.2).ToString(inv));
                        Assert(CaptureRegression.CountEvents(shakeSecs, 47.0, 81.9) >= 8,
                            "покачиваний в 47,0–81,9 с не меньше 8",
                            "найдено=" + CaptureRegression.CountEvents(shakeSecs, 47.0, 81.9).ToString(inv));
                        Assert(CaptureRegression.CountEvents(shakeSecs, 0.0, 47.0) == 0,
                            "покачиваний в 0–47,0 с нет",
                            "найдено=" + CaptureRegression.CountEvents(shakeSecs, 0.0, 47.0).ToString(inv));
                        // пятая проверка (T111c3): кивков в 47,0–100 с ни одного —
                        // повороты головы не кивок (спека trial-replay, T110m2)
                        var nodsTailSecs = nodSecs.Where(t => t >= 47.0 && t <= 100.0).ToList();
                        Assert(nodsTailSecs.Count == 0,
                            "кивков в 47,0–100 с ни одного (повороты не кивок)",
                            "кивков=" + nodsTailSecs.Count.ToString(inv)
                            + (nodsTailSecs.Count > 0
                                ? "; секунды: "
                                  + string.Join("; ", nodsTailSecs.Select(t => t.ToString("0.00", inv)))
                                : string.Empty));
                        Say("stoppose ожидания записи: 82,30–86,67; 89,84–93,47; 96,44–99,97 с (без утверждений)");
                    }
                    else if (expectations == CaptureRegression.Expectations.Pointing)
                    {
                        // спокойный курсор по записи владельца «pointing» (спека trial-replay, T111c;
                        // честные метрики в градусах — T110h5): шаг и размах по выданному направлению,
                        // только по честным парам (непрерывное наведение без сброса фильтров,
                        // обе точки курсора внутри экрана); отставание — от сырого луча в движении
                        var metrics = new CursorMetrics(frames);
                        Say(metrics.LogLine());
                        Assert(metrics.StepP99Deg <= 2.4,
                            "99-й процентиль шага в спокойных кадрах не больше 2,4 градуса",
                            metrics.StepP99Deg.ToString("0.000", inv) + " град");
                        Assert(metrics.ShareStepsOverDeg <= 0.36,
                            "доля шагов больше 0,36 градуса не больше 36%",
                            (metrics.ShareStepsOverDeg * 100.0).ToString("0.00", inv) + "%");
                        Assert(metrics.SpreadP90Deg <= 2.5,
                            "размах выданного направления за 1 секунду (p90) не больше 2,5 градуса",
                            metrics.SpreadP90Deg.ToString("0.000", inv) + " град");
                        Assert(metrics.RawLagP90Deg <= 5.0,
                            "отставание выданного направления от сырого луча (p90) не больше 5,0 градуса",
                            metrics.RawLagP90Deg.ToString("0.000", inv) + " град");
                    }
                    else
                    {
                        Say("файл записи без ожиданий: проверяется только чтение до конца");
                    }
                }
                catch (Exception ex)
                {
                    Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                    failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
                }
            }

            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс capture: PASS."
                : "Регресс capture: FAIL — " + failures[0]);
            saySink = null;
            Flush();
            Close();
        }

        /// <summary>Регрессия ступеней и запуска из карточки (specs/player/trial-pre-game.md, S66, S69, T70):
        /// старт на PreGame без записи, «Старт» карточки открывает Play с записью, «К трекам» возвращает
        /// с видео на паузе и без перезапуска сенсора, отладка открывается с той же записью.</summary>
        private async Task RunPreGameRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new List<string>();
            var failures = new List<string>();
            void Say(string line) => log.Add("[" + DateTime.Now.ToString("HH:mm:ss.fff", inv) + "] " + line);
            void Assert(bool ok, string name, string detail)
            {
                Say("ASSERT " + name + ": " + (ok ? "PASS" : "FAIL") + " (" + detail + ")");
                if (!ok)
                {
                    failures.Add(name + " (" + detail + ")");
                }
            }

            saySink = line => Say(line); // строки ритуала («сходство N») идут в лог регрессии (specs/player/trial-labels.md, S3)
            string Tr() => track == null ? "null" : "загружен";

            // файл сцены запуска — известное исходное состояние (T109li): прежние прогоны T109t1
            // оставляют в нём экран и пол, а шаг ритуала ниже проверяет, что демо-прогон пол из
            // кадра не пишет. Курсору жеста это не мешает: в регрессии без сенсора он всегда по
            // демо-сцене (GestureScreenPlane), а шаги T109s и T109t1 дают файлу своё сами
            scene = SceneSettings.Empty;
            preGame.SetScene(scene);
            SceneStore.Save(scenePath, new SceneStoreState(scene, new List<SceneSettings>()));

            // точка наведения внутри зоны элемента: центр кнопки, сдвинутый к свободному краю его зоны.
            // На плотных экранах зоны соседей подрезаны зазором, и центр кнопки может остаться в чужой
            // зоне (S99); дамп зон пишется в лог регрессии (список экранов на переразбивку, T109g)
            (double X, double Y) ZoneAim(List<GestureTarget> targets, FrameworkElement element, string label)
            {
                var zones = BuildScreenZones(targets); // полоса — BuildStrip, прочие — Build (T110y1)
                var index = targets.FindIndex(t => ReferenceEquals(t.Element, element));
                var zone = index >= 0 ? zones[index] : default(Zone);
                var marginX = Math.Min(15.0, zone.Width / 4.0);
                var marginY = Math.Min(15.0, zone.Height / 4.0);
                var offsetX = (zone.Right - zone.CenterX >= zone.CenterX - zone.X ? 1.0 : -1.0) * 30.0;
                var offsetY = (zone.Bottom - zone.CenterY >= zone.CenterY - zone.Y ? 1.0 : -1.0) * 20.0;
                var x = Math.Max(zone.X + marginX, Math.Min(zone.Right - marginX, zone.CenterX + offsetX));
                var y = Math.Max(zone.Y + marginY, Math.Min(zone.Bottom - marginY, zone.CenterY + offsetY));
                Say("шаг=" + label + " целей=" + targets.Count.ToString(inv)
                    + " Fits=" + GestureTargetsMath.Fits(zones, shell.ActualHeight)
                    + " зоны=" + string.Join(";", zones.Select((z, i) => i + ":" + z.Width.ToString("0", inv) + "x" + z.Height.ToString("0", inv)))
                    + (index >= 0 ? " зона-цели=" + zone.Width.ToString("0", inv) + "x" + zone.Height.ToString("0", inv) : " цели-нет-в-списке"));
                return (x, y);
            }

            // проверка «экран помещается в сетку» (specs/player/trial-layout-gesture.md, S141):
            // цели видимого экрана собираются, зоны строятся, ScreenFits обязан быть истинным;
            // assert: false — экран ещё перестраивается другой задачей (T109lc, T109ld), тогда
            // цели и зоны идут в лог без утверждения, для списка экранов на переразбивку (T109g)
            void AssertScreenFits(string label, bool assert = true)
            {
                shell.UpdateLayout();
                if (preGame.GestureRoot == null)
                {
                    Say("шаг=сетка-" + label + " целей=0 Fits=нет-корня");
                    if (assert)
                    {
                        Assert(false, "экран «" + label + "» помещается в сетку", "корня жестов нет");
                    }

                    return;
                }

                var screenTargets = CollectGestureTargets(preGame.GestureRoot);
                var screenZones = BuildScreenZones(screenTargets); // полоса — BuildStrip, прочие — Build (T110y1)
                var fits = ScreenFits(screenZones, shell.ActualHeight);
                Say("шаг=сетка-" + label + " целей=" + screenTargets.Count.ToString(inv)
                    + " Fits=" + fits.ToString(inv)
                    + " зоны=" + string.Join(";", screenZones.Select((z, i) => i + ":" + z.Width.ToString("0", inv) + "x" + z.Height.ToString("0", inv))));
                if (assert)
                {
                    Assert(fits, "экран «" + label + "» помещается в сетку",
                        "целей=" + screenTargets.Count.ToString(inv));
                }
            }

            // T109o2 (S106, trial-dance-flow.md): у профиля запуска истории этой записи нет —
            // первый «Старт» карточки открывает предложение показа; «Сразу танцевать» начинает
            // попытку тем же путём, что «Старт» (без сенсора — сразу отсчёт). Помечает, что
            // предложение было показано: дальше по сценарию его больше не видно (отметка
            // показа за запуск окна)
            bool previewOfferSeen = false;
            bool HandlePreviewOffer(string step)
            {
                shell.UpdateLayout();
                if (preGame.CurrentScreen != PreGameScreen.PreviewOffer)
                {
                    return false;
                }

                previewOfferSeen = true;
                Assert(preGame.PreviewOfferRoot != null, "экран предложения показа показан («" + step + "»)",
                    "Root=" + (preGame.PreviewOfferRoot != null));
                Assert(FindButtonByText(preGame.GestureRoot!, "Посмотреть") != null
                        && FindButtonByText(preGame.GestureRoot!, "Сразу танцевать") != null,
                    "ряд 2 предложения: «Посмотреть» и «Сразу танцевать» («" + step + "»)",
                    "screen=" + preGame.CurrentScreen);
                AssertScreenFits("предложение показа");
                var danceNow = FindButtonByText(preGame.GestureRoot!, "Сразу танцевать");
                Assert(danceNow != null, "кнопка «Сразу танцевать» найдена («" + step + "»)",
                    "кнопка=" + (danceNow != null));
                danceNow!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Say("шаг=" + step + " предложение-показа: «Сразу танцевать», stage=" + stage);
                return true;
            }

            // подсветка вкладки класса на «Записях»: выбранный фон акцента (S144)
            bool TabSelected(string title)
            {
                var button = FindButtonByText(preGame.Root, title);
                return button != null && button.Background is SolidColorBrush brush && brush.Color == GameStyle.AccentColor;
            }

            Say("regress pregame: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");

            // хранилище для сценария временное (S71, T72b): файл в data/preview, рабочий файл профилей не трогается;
            // демо-хранилище в памяти: «Демо» есть, текущего нет — вход на ритуале делает его текущим
            profilesPath = Path.Combine(RepoRoot(), "data", "preview", "pre-game", "profiles-regress.json");
            if (File.Exists(profilesPath))
            {
                File.Delete(profilesPath);
            }

            profiles = DemoProfiles.Build(withDemo: true, demoCurrent: false);
            appliedProfileId = profiles.CurrentId;
            preGame.SetProfiles(profiles);
            try
            {
                // 1: старт на экранах до трека без записи
                await Task.Delay(1000);
                Say("шаг=старт stage=" + stage + " track=" + Tr() + " cardSeq=" + (cardSeq.Length == 0 ? "пусто" : cardSeq));
                Assert(stage == Stage.PreGame, "старт на ступени PreGame", "stage=" + stage);
                Assert(preGame.Root.Visibility == Visibility.Visible, "экраны до трека видны", "Root=" + preGame.Root.Visibility);
                Assert(playRoot.Visibility == Visibility.Collapsed, "игровой экран скрыт", "playRoot=" + playRoot.Visibility);
                Assert(track == null, "запись не загружена", "track=" + Tr());

                // 1b-0: тик окна ведёт ритуал (S58): на экране входа записи нет, один OnTick продвигает часы ритуала
                ritualDemo = true;
                ritualLastTickUtc = DateTime.UtcNow.AddMilliseconds(-40.0);
                OnTick();
                Assert(ritualT > 0.03, "тик окна ведёт ритуал на экране входа без записи",
                    "ritualT=" + ritualT.ToString("0.000", inv));

                // 1b-1: человека нет — призрак стоит и не считает (S59, S63): две секунды без человека
                ritualDemo = false;
                ShowLogin();
                for (var spent = 0.0; spent < 2.0; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                }

                Assert(lastRitualState.Phase == RitualPhase.Waiting && leaderT == 0.0, "без человека призрак не считает",
                    "phase=" + lastRitualState.Phase + ", leaderT=" + leaderT.ToString("0.00", inv));

                // 1b: демо проходит ритуал и узнаётся (S59-S63): прогон до Done шагом 1/30 с без
                // задержек, граница от констант ритуала (T110v); счёт призрака начинается с
                // появлением человека: выход из стойки на секунде часов призрака
                ritualDemo = true;
                ShowLogin();
                var leftSettleAt = -1.0;
                for (var spent = 0.0; spent < RitualDemoLimitSec; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                    if (leftSettleAt < 0 && lastRitualState.Phase == RitualPhase.ArmsOut)
                    {
                        leftSettleAt = leaderT;
                    }

                    if (lastRitualState.Phase == RitualPhase.Done)
                    {
                        break; // дальше часы ведёт блок приветствия (1c)
                    }
                }

                Say("шаг=ритуал phase=" + lastRitualState.Phase + " count=" + lastRitualState.Count
                    + " match=" + (ritualMatch.Profile != null ? ritualMatch.Profile.Name : "null")
                    + " similarity=" + ritualMatch.Similarity.ToString("0.000", inv)
                    + " versions=" + (profiles.Current != null ? profiles.Current.Versions.Count.ToString(inv) : "нет")
                    + " leaderT-стойка=" + leftSettleAt.ToString("0.00", inv));
                Assert(lastRitualState.Phase == RitualPhase.Done, "демо проходит ритуал до Done", "phase=" + lastRitualState.Phase);
                Assert(lastRitualState.Count == 3, "ритуал считает три счёта", "count=" + lastRitualState.Count);
                Assert(ritualMatch.Profile != null && ritualMatch.Profile.Name == "Демо",
                    "узнан профиль «Демо»", "match=" + (ritualMatch.Profile != null ? ritualMatch.Profile.Name : "null"));
                Assert(ritualMatch.Similarity >= ProfileMatcher.KnownAt, "сходство не ниже порога узнавания",
                    "similarity=" + ritualMatch.Similarity.ToString("0.000", inv) + ", KnownAt=" + ProfileMatcher.KnownAt.ToString("0.00", inv));
                Assert(leftSettleAt >= 0.9 && leftSettleAt <= 1.1, "счёт призрака начинается с появлением человека",
                    "leaderT на выходе из стойки=" + leftSettleAt.ToString("0.00", inv));

                // 1c: вход выполняется сам по приветствию (S60, S61): ещё до 2.1 секунды — профиль текущий,
                // мерки дописаны версией, главное меню открыто, хранилище сохранено
                for (var spent = 0.0; spent < 2.1 && preGame.CurrentScreen == PreGameScreen.Login; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                }

                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "вход выполнен сам по приветствию: открыто главное меню",
                    "screen=" + preGame.CurrentScreen);
                Assert(profiles.Current != null && profiles.Current.Name == "Демо", "«Демо» стал текущим профилем",
                    "current=" + (profiles.Current != null ? profiles.Current.Name : "null"));
                Assert(profiles.Current != null && profiles.Current.Versions.Count == 2, "мерки дописаны версией (versions=2)",
                    "versions=" + (profiles.Current != null ? profiles.Current.Versions.Count.ToString(inv) : "нет"));
                Assert(File.Exists(profilesPath), "хранилище сохранено во временный файл", "path=" + profilesPath);
                ritualDemo = false;

                // 1c-сцена (specs/player/trial-scene.md, S111, T109s): ритуал сохранил направление и
                // точку игрока в файл сцены этого запуска (в регрессии data/preview/scene-demo.json);
                // в демо-позе корень (0; 0,95; 0), корпус лицом +Z — азимут 0; пола в демо-кадре нет
                var savedScene = SceneStore.Load(scenePath).Current;
                Assert(File.Exists(scenePath), "файл сцены сохранён после ритуала", "path=" + scenePath);
                Assert(!double.IsNaN(savedScene.FacingDeg) && Math.Abs(savedScene.FacingDeg) < 1.0,
                    "ритуал сохранил направление корпуса в сцене",
                    "facingDeg=" + savedScene.FacingDeg.ToString("0.0", inv));
                Assert(savedScene.PlayerStart != null
                    && Math.Abs(savedScene.PlayerStart.Value.X) < 0.05
                    && Math.Abs(savedScene.PlayerStart.Value.Y - 0.95) < 0.05
                    && Math.Abs(savedScene.PlayerStart.Value.Z) < 0.05,
                    "ритуал сохранил точку игрока в сцене",
                    "playerStart=" + (savedScene.PlayerStart == null
                        ? "нет"
                        : "(" + savedScene.PlayerStart.Value.X.ToString("0.00", inv) + "; "
                            + savedScene.PlayerStart.Value.Y.ToString("0.00", inv) + "; "
                            + savedScene.PlayerStart.Value.Z.ToString("0.00", inv) + ")"));
                Assert(savedScene.Floor == null, "в демо-прогоне пол из кадра не пишется",
                    "floor=" + (savedScene.Floor == null ? "нет" : "есть"));

                // 1c-проверка (specs/player/trial-scene.md, S114, T109s): быстрая проверка на демо-лучах
                // проходит три точки (левый верхний квадрант, правый нижний, центр) и пишет среднюю
                // ошибку в сцену; после успеха открыто главное меню. Сцены в регрессии нет — проверка
                // идёт по демо-сцене, как и курсор жеста (S115)
                StartSceneCheck();
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.SceneCheck, "быстрая проверка открыта",
                    "screen=" + preGame.CurrentScreen);
                Assert(preGame.SceneCheckCounterText == "1 из 3", "счётчик показывает «1 из 3»",
                    "counter=" + preGame.SceneCheckCounterText);

                // раскладка проверки в сетке жестов (S114, T109t4): целей три (шапка и «Позже»),
                // «Позже» стоит в ряду 2 размером в ячейку, макет занимает колонки 1-4 от ряда 1
                // до ряда 2 наибольшим прямоугольником 16:9
                var checkTargets = CollectGestureTargets(preGame.GestureRoot!);
                Assert(checkTargets.Count == 3, "на быстрой проверке целей жеста три: шапка и «Позже»",
                    "целей=" + checkTargets.Count.ToString(inv));
                var checkLater = preGame.SceneCheckLaterButton;
                Assert(checkLater != null, "кнопка «Позже» быстрой проверки найдена",
                    "screen=" + preGame.CurrentScreen);
                var laterBounds = checkLater != null
                    ? checkLater.TransformToAncestor(shell).TransformBounds(new Rect(checkLater.RenderSize))
                    : Rect.Empty;
                // колонки с боковыми полями ряда («Считалка», слияние T109t4 и T109lm): колонка
                // (W − 2m − 4·0,10H)/5, левый край колонки 1 = m, m = RowSideMargin(W, H, 5)
                var checkGap = 0.10 * shell.ActualHeight;
                var checkMargin = PreGameChrome.RowSideMargin(shell.ActualWidth, shell.ActualHeight, 5);
                var checkColumn = (shell.ActualWidth - (2 * checkMargin) - (4 * checkGap)) / 5.0;
                Assert(laterBounds.Height > 0
                        && Math.Abs(laterBounds.Top - (0.62 * shell.ActualHeight)) < 1.0
                        && Math.Abs(laterBounds.Height - (0.25 * shell.ActualHeight)) < 1.0
                        && Math.Abs(laterBounds.Width - checkColumn) < 1.0,
                    "«Позже» на проверке стоит в ряду 2 размером в ячейку",
                    "кнопка=" + laterBounds.Width.ToString("0", inv) + "x" + laterBounds.Height.ToString("0", inv)
                    + " на " + laterBounds.Top.ToString("0", inv)
                    + ", ячейка=" + checkColumn.ToString("0", inv) + "x" + (0.25 * shell.ActualHeight).ToString("0", inv)
                    + " (поле " + checkMargin.ToString("0", inv) + ")");
                var checkMock = preGame.SceneCheckViewRect();
                var checkRegionWidth = (4 * checkColumn) + (3 * checkGap);
                // холст внутри акцентной рамки 2 px с каждой стороны (как в тесте раскладки,
                // T109t4): прямоугольник макета на 4 px меньше расчётного 16:9
                var checkMockHeight = Math.Min(0.60 * shell.ActualHeight, checkRegionWidth * 9.0 / 16.0) - 4.0;
                Assert(!checkMock.IsEmpty
                        && Math.Abs(checkMock.Height - checkMockHeight) < 1.0
                        && Math.Abs(checkMock.Width / checkMock.Height - (16.0 / 9.0)) < 0.01
                        && checkMock.Left >= checkMargin - 1.0 && checkMock.Right <= checkMargin + checkRegionWidth + 1.0
                        && Math.Abs((checkMock.Left + checkMock.Right) / 2.0 - (checkMargin + (checkRegionWidth / 2.0))) < 1.0
                        && Math.Abs((checkMock.Top + checkMock.Bottom) / 2.0 - (0.57 * shell.ActualHeight)) < 1.0,
                    "макет проверки занимает колонки 1-4 от ряда 1 до ряда 2",
                    "макет=" + checkMock.Left.ToString("0", inv) + "," + checkMock.Top.ToString("0", inv)
                    + " " + checkMock.Width.ToString("0", inv) + "x" + checkMock.Height.ToString("0", inv)
                    + ", область=" + checkRegionWidth.ToString("0", inv) + "x" + (0.60 * shell.ActualHeight).ToString("0", inv)
                    + " (поле " + checkMargin.ToString("0", inv) + ")");
                // Показ одной точки проверки: offsetXpx — горизонтальный сдвиг демо-луча в
                // пикселях окна. Остановка луча наступает через StillHoldSec 0,3 с после смены
                // позы (плюс разгон сглаживания), приём — ещё через SceneSetupRayHoldSec 4 с:
                // 220 тиков (7,3 с) на точку покрывают запасом. UpdateGestures идёт рядом с
                // тиком проверки: на проверке он подаёт пустую плоскость (курсор спрятан) —
                // его проверка (в) ниже. Часы проверки — те же, что копят удержание (S114).
                void CheckDrivePoint(int index, double offsetXpx)
                {
                    var (pointU, pointV) = SceneCheckPoints[index];
                    var circleX = checkMock.Left + (pointU * checkMock.Width);
                    var circleY = checkMock.Top + ((1.0 - pointV) * checkMock.Height);
                    gestureDemoPose = GestureDemo.PointAt(
                        circleX + offsetXpx, circleY, shell.ActualWidth, shell.ActualHeight);
                    for (var ticks = 0; ticks < 220 && sceneCheckIndex == index && sceneCheckActive; ticks++)
                    {
                        UpdateGestures();
                        StepSceneCheck(1.0 / 30.0);
                    }

                    gestureDemoPose = null;
                    StepSceneCheck(1.0 / 30.0); // рука убрана: Still падает, следующий показ ждёт сдвига
                }

                // (а) точные демо-лучи в пиксель кружка: луч из плеча в точку демо-сцены,
                // соответствующую долям кружка в системе координат курсора (GestureMath.FromScreen,
                // как в PointAt); плоскость проверки в регрессии — демо-сцена (GestureScreenPlane),
                // поэтому средняя ошибка близка к нулю
                for (var i = 0; i < SceneCheckPoints.Length && sceneCheckActive; i++)
                {
                    CheckDrivePoint(i, 0.0);
                    Assert(sceneCheckIndex == i + 1,
                        "точка " + (i + 1).ToString(inv) + " принята удержанием остановленной руки",
                        "index=" + sceneCheckIndex.ToString(inv)
                        + ", ошибка=" + sceneCheckErrors[i].ToString("0.0000", inv) + " м");
                }

                Assert(!sceneCheckActive, "быстрая проверка закончилась после трёх точек", "active=" + sceneCheckActive);
                Assert(preGame.SceneCheckResultText.Contains("сцена верна"),
                    "результат проверки называет среднюю ошибку и вердикт",
                    "result=" + preGame.SceneCheckResultText);
                Assert(!double.IsNaN(scene.CheckErrorM) && scene.CheckErrorM <= SceneCheckTolM,
                    "быстрая проверка пишет среднюю ошибку не больше допуска",
                    "checkErrorM=" + scene.CheckErrorM.ToString("0.0000", inv)
                    + ", допуск=" + SceneCheckTolM.ToString("0.00", inv));
                var checkSavedScene = SceneStore.Load(scenePath).Current;
                Assert(!double.IsNaN(checkSavedScene.CheckErrorM) && checkSavedScene.CheckErrorM <= SceneCheckTolM,
                    "средняя ошибка записана в файл сцены не больше допуска",
                    "checkErrorM=" + checkSavedScene.CheckErrorM.ToString("0.0000", inv)
                    + ", допуск=" + SceneCheckTolM.ToString("0.00", inv));
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "после пройденной проверки открыто главное меню", "screen=" + preGame.CurrentScreen);

                // (в) во время проверки курсор жеста не показывается: окно подаёт пустую
                // плоскость экрана, кивок и покачивание при этом работают (S114, T110s3)
                StartSceneCheck();
                shell.UpdateLayout();
                checkMock = preGame.SceneCheckViewRect();
                CheckDrivePoint(0, 0.0);
                Assert(!gestures.CursorVisible,
                    "во время проверки курсор жеста не показывается (S114, T110s3)",
                    "курсор=" + gestures.CursorVisible);

                // (б) лучи со сдвигом 150 пикселей: средняя ошибка выше SceneCheckTolM —
                // «точность ниже допуска», кнопки «Настроить сцену» и «Позже» с ответом
                // головой, запись проверки в файл сцены не делается
                StartSceneCheck();
                shell.UpdateLayout();
                var checkErrorBeforeFail = SceneStore.Load(scenePath).Current.CheckErrorM;
                for (var i = 0; i < SceneCheckPoints.Length && sceneCheckActive; i++)
                {
                    CheckDrivePoint(i, 150.0);
                    Assert(sceneCheckIndex == i + 1,
                        "сдвинутый луч тоже принимается: точка " + (i + 1).ToString(inv),
                        "index=" + sceneCheckIndex.ToString(inv)
                        + ", ошибка=" + sceneCheckErrors[i].ToString("0.0000", inv) + " м");
                }

                var checkMeanFail = 0.0;
                foreach (var error in sceneCheckErrors)
                {
                    checkMeanFail += error;
                }

                checkMeanFail /= sceneCheckErrors.Length;
                Assert(!sceneCheckActive && preGame.CurrentScreen == PreGameScreen.SceneCheck
                        && preGame.SceneCheckOverTolerance && preGame.SceneCheckSetupButton != null
                        && FindButtonByText(preGame.Root, "Настроить сцену") != null
                        && FindButtonByText(preGame.Root, "Позже") != null
                        && preGame.HeadAnswer.Yes != null && preGame.HeadAnswer.No != null,
                    "лучи со сдвигом 150 пикселей дают «точность ниже допуска» с кнопками «Настроить сцену» и «Позже»",
                    "active=" + sceneCheckActive + ", screen=" + preGame.CurrentScreen
                    + ", overTolerance=" + preGame.SceneCheckOverTolerance
                    + ", среднее=" + checkMeanFail.ToString("0.0000", inv) + " м, результат=«"
                    + preGame.SceneCheckResultText + "»");
                Assert(checkMeanFail > SceneCheckTolM
                        && preGame.SceneCheckResultText.Contains("точность ниже допуска"),
                    "средняя ошибка сдвинутых лучей выше допуска и названа в результате",
                    "среднее=" + checkMeanFail.ToString("0.0000", inv)
                    + ", допуск=" + SceneCheckTolM.ToString("0.00", inv)
                    + ", result=" + preGame.SceneCheckResultText);
                Assert(SceneStore.Load(scenePath).Current.CheckErrorM.Equals(checkErrorBeforeFail),
                    "при ошибке выше допуска проверка в файл сцены не пишется",
                    "checkErrorM=" + SceneStore.Load(scenePath).Current.CheckErrorM.ToString("0.0000", inv)
                    + ", было=" + checkErrorBeforeFail.ToString("0.0000", inv));

                // покачивание на экране ошибки ведёт в главное меню (S121, T110s3). Пауза
                // стойкой перед покачиванием гасит кулдаун приёмов (CooldownSec 0,8 с = 24 тика)
                DriveGestures(GestureDemo.Stance(), 26);
                DriveGestures(GestureDemo.Shake(0.10), 9);
                DriveGestures(GestureDemo.Shake(-0.10), 9);
                Assert(preGame.CurrentScreen == PreGameScreen.Menu && !sceneCheckActive,
                    "покачивание на экране ошибки ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);

                // кивок на экране ошибки открывает полную настройку (S121, T110s3): проверка
                // со сдвинутыми лучами заново, затем стойка и кивок
                StartSceneCheck();
                shell.UpdateLayout();
                for (var i = 0; i < SceneCheckPoints.Length && sceneCheckActive; i++)
                {
                    CheckDrivePoint(i, 150.0);
                }

                Assert(preGame.SceneCheckOverTolerance,
                    "повторная проверка со сдвинутыми лучами снова на экране ошибки",
                    "overTolerance=" + preGame.SceneCheckOverTolerance
                    + ", screen=" + preGame.CurrentScreen);
                gestures.Reset();
                DriveGestures(GestureDemo.Stance(), 26);
                DriveGestures(GestureDemo.Nod(-0.10), 15);
                Assert(preGame.CurrentScreen == PreGameScreen.SceneSetup,
                    "кивок на экране ошибки открывает полную настройку",
                    "screen=" + preGame.CurrentScreen);
                preGame.GoBack(); // настройка без сохранения — к главному меню
                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "выход с настройки ведёт в меню",
                    "screen=" + preGame.CurrentScreen);

                // (г) показ не принят, пока рука двигалась первые 3 секунды; после остановки
                // принят через 4 секунды часов проверки (те же часы, что копят удержание)
                StartSceneCheck();
                shell.UpdateLayout();
                var (chkMoveU, chkMoveV) = SceneCheckPoints[0];
                var chkMoveX = checkMock.Left + (chkMoveU * checkMock.Width);
                var chkMoveY = checkMock.Top + ((1.0 - chkMoveV) * checkMock.Height);
                // 3 секунды движения: треугольный ход туда-обратно, размах 250 px, период 0,6 с —
                // скорость хода по модулю постоянная, 500 px за 0,3 с ≈ 23 град/с на плоскости
                // демо-сцены (1 градус ≈ 73 px), выше порога покоя StillSpeedDegPerSec 12 град/с;
                // дрожь и медленный синус (80 px, 1 с ≈ 7 град/с) этим порогом считаются покоем
                for (var ticks = 0; ticks < 90; ticks++)
                {
                    var chkMoveT = ticks / 30.0;
                    // tri(t) = 4·|frac(t/T + 0,25) − 0,5| − 1: значения от −1 до 1, ход линейный,
                    // скорость по модулю постоянная (T = 0,6 с)
                    var chkMoveTri = 4.0 * Math.Abs(chkMoveT / 0.6 + 0.25 - Math.Floor(chkMoveT / 0.6 + 0.25)) - 1.0;
                    gestureDemoPose = GestureDemo.PointAt(
                        chkMoveX + (250.0 * chkMoveTri), chkMoveY,
                        shell.ActualWidth, shell.ActualHeight);
                    StepSceneCheck(1.0 / 30.0);
                }

                Assert(sceneCheckIndex == 0,
                    "показ не принят, пока рука двигалась первые 3 секунды",
                    "index=" + sceneCheckIndex.ToString(inv));
                gestureDemoPose = GestureDemo.PointAt(chkMoveX, chkMoveY, shell.ActualWidth, shell.ActualHeight);
                var chkTicksToAccept = 0;
                for (var ticks = 0; ticks < 220 && sceneCheckIndex == 0 && sceneCheckActive; ticks++)
                {
                    chkTicksToAccept = ticks;
                    StepSceneCheck(1.0 / 30.0);
                }

                gestureDemoPose = null;
                Assert(sceneCheckIndex == 1 && chkTicksToAccept >= 120,
                    "после остановки показ принят не раньше 4 секунд часов проверки",
                    "index=" + sceneCheckIndex.ToString(inv)
                    + ", тиков до приёма=" + chkTicksToAccept.ToString(inv));
                sceneCheckActive = false; // проверка (г) не прогоняется до конца: аккуратный сброс
                preGame.Show(PreGameScreen.Menu);

                // 1c-позже (specs/player/trial-scene.md, S114, T109s): «Позже» пропускает проверку
                // без записи результата
                var checkErrorBeforeLater = scene.CheckErrorM;
                StartSceneCheck();
                shell.UpdateLayout();
                var later = FindButtonByText(preGame.Root, "Позже");
                Assert(later != null, "кнопка «Позже» на быстрой проверке найдена",
                    "screen=" + preGame.CurrentScreen);
                later!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(!sceneCheckActive && preGame.CurrentScreen == PreGameScreen.Menu,
                    "«Позже» пропускает проверку: открыто главное меню", "screen=" + preGame.CurrentScreen);
                Assert(scene.CheckErrorM.Equals(checkErrorBeforeLater),
                    "«Позже» не пишет результат проверки",
                    "checkErrorM=" + scene.CheckErrorM.ToString("0.0000", inv));

                // 1c-без-экрана (specs/player/trial-scene.md, S114, S121, T110b): сцены нет —
                // после входа показывается предложение «Настроить сцену»/«Позже», ответ дают
                // головой. Живого входа с сессией в регрессии нет (без сенсора EnterAs ничего
                // не открывает): вызов с пустой сценой остаётся в меню, экран и ответ головой
                // проверяют теми же командами, что зовёт окно
                scene = SceneSettings.Empty;
                SaveScene();
                preGame.SetScene(scene);
                preGame.Show(PreGameScreen.Menu);
                OpenSceneCheckAfterLogin();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "без сенсорной сессии предложение проверки после входа не открывается (S114)",
                    "screen=" + preGame.CurrentScreen);
                preGame.Show(PreGameScreen.SceneCheck);
                preGame.SetSceneCheckNoScreen(true);
                shell.UpdateLayout();
                AssertScreenFits("проверка без сцены");
                Assert(preGame.SceneCheckNoScreen && preGame.SceneCheckSetupButton != null
                        && FindButtonByText(preGame.Root, "Настроить сцену") != null
                        && FindButtonByText(preGame.Root, "Позже") != null,
                    "без экрана сцены после входа открывается экран проверки с кнопками «Настроить сцену» и «Позже»",
                    "noScreen=" + preGame.SceneCheckNoScreen + ", screen=" + preGame.CurrentScreen);
                Assert(preGame.SceneCheckCounterText.Length == 0 && preGame.SceneCheckResultText.Length == 0,
                    "в предложении без экрана счётчик и результат пусты",
                    "counter=«" + preGame.SceneCheckCounterText + "», result=«" + preGame.SceneCheckResultText + "»");
                Assert(preGame.HeadAnswer.Yes != null && preGame.HeadAnswer.No != null,
                    "предложение без экрана ждёт ответ головой (S121)",
                    "yes=" + (preGame.HeadAnswer.Yes != null) + ", no=" + (preGame.HeadAnswer.No != null));

                // кивок на проверке без сцены открывает настройку (S121, T110b); плоскости нет,
                // как в живом входе без экрана, — демо-подмену прячет gestureSceneSuppressed
                gestureSceneSuppressed = true;
                gestures.Reset();
                var noScreenSteps = gestures.StepCount;
                DriveGestures(GestureDemo.Stance(), 30); // стойка: часы трекера идут, жеста нет
                DriveGestures(WithHeadShift(GestureDemo.Stance(), 0.0, -0.10), 3);
                Assert(preGame.CurrentScreen == PreGameScreen.SceneSetup && gestures.StepCount > noScreenSteps
                        && !gestures.CursorVisible,
                    "кивок на экране проверки без сцены открывает настройку",
                    "screen=" + preGame.CurrentScreen
                    + ", StepCount+" + (gestures.StepCount - noScreenSteps).ToString(inv)
                    + ", курсор=" + gestures.CursorVisible);
                gestureSceneSuppressed = false;

                // покачивание на проверке без сцены ведёт в главное меню (S121, T110b).
                // Пауза стойкой гасит кулдаун кивка предыдущей проверки (S77, CooldownSec
                // 0,8 с = 24 тика): Show вернул тот же SceneCheck, на котором трекер видел
                // последний тик, автосброса на смене экрана нет, и все 18 тиков покачивания
                // падают в кулдаун — второй уход стороны глотается, а взвод не возвращается,
                // пока поза держит сдвиг (0,10 больше BaselineFreezeM 0,03). Стойка к тому же
                // ставит базу головы в центр, если между блоками прошло больше GraceSec 0,5 с
                // пустых кадров и трекер сбросился (база встала бы в сдвинутую голову позы)
                preGame.Show(PreGameScreen.SceneCheck);
                preGame.SetSceneCheckNoScreen(true);
                shell.UpdateLayout();
                DriveGestures(GestureDemo.Stance(), 26);
                DriveGestures(GestureDemo.Shake(0.10), 9);
                DriveGestures(GestureDemo.Shake(-0.10), 9);
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "покачивание на экране проверки без сцены ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);

                // голос «да» и «нет» на экране-вопросе делает то же, что кивок и покачивание
                // (specs/player/trial-voice-menu.md, S84, S87, T110d): тот же путь OnVoiceCommand,
                // что у ракурсов на паузе; AnswerHead сам различает экраны-вопросы
                preGame.Show(PreGameScreen.SceneCheck);
                preGame.SetSceneCheckNoScreen(true);
                shell.UpdateLayout();
                OnVoiceCommand(new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));
                Assert(preGame.CurrentScreen == PreGameScreen.SceneSetup,
                    "голос «да» на экране-вопросе делает то же, что кивок (S87)",
                    "screen=" + preGame.CurrentScreen);
                preGame.Show(PreGameScreen.SceneCheck);
                preGame.SetSceneCheckNoScreen(true);
                shell.UpdateLayout();
                OnVoiceCommand(new VoiceCommand("нет", 1.0, 0.0, VoiceAction.No, null, null));
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "голос «нет» на экране-вопросе делает то же, что покачивание (S87)",
                    "screen=" + preGame.CurrentScreen);

                // экран по предположению (specs/player/trial-scene.md, S120, T110d): без
                // настроенного экрана, но с данными ритуала плоскость курсора равна
                // scene.AssumedScreen(); включённый gesturePlaneFromScene отключает и демо-подмену,
                // поэтому проверка работает и в регрессии без сенсора
                scene = new SceneSettings(SceneSettings.DefaultDiagonalIn, null,
                    new FloorInfo(1.2, 0.0, 0.0), 0.0,
                    new DanceLab.Core.Scene.Vec3(0.0, 0.95, 0.0), double.NaN, null, null);
                gesturePlaneFromScene = true;
                var assumedPlane = GestureScreenPlane();
                var expectedAssumed = scene.AssumedScreen();
                Assert(assumedPlane != null && expectedAssumed != null,
                    "без экрана и с данными ритуала плоскость курсора есть (S120)",
                    "plane=" + (assumedPlane != null) + ", assumed=" + (expectedAssumed != null));
                var assumedCenterError = assumedPlane == null || expectedAssumed == null
                    ? double.MaxValue
                    : Math.Sqrt(Math.Pow(assumedPlane.Center.X - expectedAssumed.Center.X, 2.0)
                        + Math.Pow(assumedPlane.Center.Y - expectedAssumed.Center.Y, 2.0)
                        + Math.Pow(assumedPlane.Center.Z - expectedAssumed.Center.Z, 2.0));
                var assumedYawSame = assumedPlane != null && expectedAssumed != null
                    && assumedPlane.YawDeg.Equals(expectedAssumed.YawDeg);
                var assumedPitchSame = assumedPlane != null && expectedAssumed != null
                    && assumedPlane.PitchDeg.Equals(expectedAssumed.PitchDeg);
                Assert(assumedCenterError <= 1e-6 && assumedYawSame && assumedPitchSame,
                    "плоскость курсора равна экрану по предположению: центр до 1e-6, азимут и наклон те же (S120)",
                    "центр=" + assumedCenterError.ToString("0.00e0", inv)
                    + ", yaw=" + assumedYawSame + ", pitch=" + assumedPitchSame);

                // после «Позже» курсор показывается (S114, T110d): экран без сохранённого экрана,
                // но с данными ритуала — курсор идёт по экрану по предположению
                gestures.Reset();
                preGame.Show(PreGameScreen.Menu);
                shell.UpdateLayout();
                var assumedSteps = gestures.StepCount;
                // 9 тиков, а не 6: рука считается указывающей после HoldOnSec 0,25 с = 8 тиков
                // (trial-gesture-menu.md, строка 198), 6 тиков = 0,2 с — курсор не успевает
                // появиться; 9 тиков — та же длина, что в проверках наведения выше
                DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 9);
                Assert(gestures.CursorVisible && gestures.StepCount > assumedSteps,
                    "после «Позже» курсор идёт по экрану по предположению (S114, S120)",
                    "курсор=" + gestures.CursorVisible
                    + ", StepCount+" + (gestures.StepCount - assumedSteps).ToString(inv));

                // без направления корпуса плоскость курсора равна null (S120): сцена пустая,
                // демо-подмены при gesturePlaneFromScene нет
                scene = SceneSettings.Empty;
                Assert(GestureScreenPlane() == null,
                    "без направления корпуса плоскость курсора равна null (S120)",
                    "plane=" + (GestureScreenPlane() != null));
                gesturePlaneFromScene = false;

                // 1c-параметры (specs/player/trial-scene.md, S116, S117, T109t1): главное меню
                // предлагает пять кнопок-целей; «Параметры сцены» открывает экран параметров;
                // таблица показывает величины из файла с известными числами; выбор ступени
                // подсвечивается, «Сохранить» пишет диагональ в файл сцены; «‹ Назад» — в меню
                AssertScreenFits("главное меню");
                var menuTargets = CollectGestureTargets(preGame.GestureRoot!);
                foreach (var title in new[] { "Танцевать", "Обучение", "Настройка сцены", "Параметры сцены", "3D сцена" })
                {
                    Assert(menuTargets.Any(t => t.Element is Button menuButton
                            && menuButton.Content is TextBlock menuLabel && menuLabel.Text == title),
                        "в главном меню пять кнопок-целей", "цели не содержат «" + title + "»");
                }

                // файл с известными числами (S117, T109t1): в регрессии это data/preview/scene-demo.json,
                // как у быстрой проверки; известная сцена — демо-экран 65 дюймов, пол 1,2 метра,
                // направление 0, точка игрока (0; 0,95; 0), проверка 0,05 метра
                scene = SceneSettings.Empty
                    .WithScreen(GestureDemo.Scene, DateTime.UtcNow)
                    .WithFloor(new FloorInfo(1.2, 0.0, 0.0))
                    .WithFacing(0.0, new DanceLab.Core.Scene.Vec3(0.0, 0.95, 0.0))
                    .WithCheck(0.05, DateTime.UtcNow);
                SaveScene();
                preGame.SetScene(scene);
                var paramsButton = FindButtonByText(preGame.Root, "Параметры сцены");
                Assert(paramsButton != null, "кнопка «Параметры сцены» главного меню найдена",
                    "screen=" + preGame.CurrentScreen);
                paramsButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.SceneParams,
                    "кнопка «Параметры сцены» открывает экран параметров",
                    "screen=" + preGame.CurrentScreen);
                shell.UpdateLayout();
                AssertScreenFits("параметры сцены");
                Assert(preGame.SceneParamsText.Contains("65") && preGame.SceneParamsText.Contains("1.44")
                        && preGame.SceneParamsText.Contains("0.81") && preGame.SceneParamsText.Contains("1.20")
                        && preGame.SceneParamsText.Contains("0.95")
                        && preGame.SceneParamsText.Contains("измерено") && preGame.SceneParamsText.Contains("внесено"),
                    "параметры сцены показывают величины из файла",
                    "таблица=" + preGame.SceneParamsText);
                Assert(preGame.SceneParamsText.Contains("Дистанция до экрана")
                        && preGame.SceneParamsText.Contains("2.50")
                        && preGame.SceneParamsText.Contains("Средняя ошибка проверки")
                        && preGame.SceneParamsText.Contains("5.0 см"),
                    "таблица показывает дистанцию до экрана и ошибку последней проверки (S117, T109t2)",
                    "таблица=" + preGame.SceneParamsText);
                Assert(preGame.DiagonalButtonTitles.SequenceEqual(new[] { "43", "50", "55", "65" }),
                    "ряд 2 называет ступени диагонали",
                    "ступени=" + string.Join(",", preGame.DiagonalButtonTitles));
                Assert(preGame.SelectedDiagonalButtonTitle == "65",
                    "ступень текущей диагонали подсвечена",
                    "подсвечена=" + (preGame.SelectedDiagonalButtonTitle ?? "нет"));
                var step50 = FindButtonByText(preGame.Root, "50");
                Assert(step50 != null, "кнопка ступени «50» найдена", "screen=" + preGame.CurrentScreen);
                step50!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.SelectedDiagonalButtonTitle == "50",
                    "выбор ступени переносит подсветку",
                    "подсвечена=" + (preGame.SelectedDiagonalButtonTitle ?? "нет"));
                Assert(Math.Abs(SceneStore.Load(scenePath).Current.DiagonalIn - 65.0) < 1e-9,
                    "выбор ступени сам файл сцены не пишет",
                    "diagonalIn=" + SceneStore.Load(scenePath).Current.DiagonalIn.ToString("0.0", inv));
                var saveDiagonal = FindButtonByText(preGame.Root, "Сохранить");
                Assert(saveDiagonal != null, "кнопка «Сохранить» на параметрах сцены найдена",
                    "screen=" + preGame.CurrentScreen);
                saveDiagonal!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(Math.Abs(SceneStore.Load(scenePath).Current.DiagonalIn - 50.0) < 1e-9,
                    "«Сохранить» пишет диагональ в файл сцены",
                    "diagonalIn=" + SceneStore.Load(scenePath).Current.DiagonalIn.ToString("0.0", inv));
                Assert(preGame.SelectedDiagonalButtonTitle == "50",
                    "после сохранения подсвечена сохранённая ступень",
                    "подсвечена=" + (preGame.SelectedDiagonalButtonTitle ?? "нет"));
                preGame.GoBack();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "«‹ Назад» с параметров сцены ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);

                // 1c-пусто (specs/player/trial-scene.md, S117, T109t1, T109t4): сцены нет —
                // «Сцена не настроена» в ряду 1 и кнопка «Настроить сцену» в ряду 2, открывающая
                // полную настройку тем же событием, что пункт главного меню; ступеней и
                // «Сохранить» нет (целей три: шапка и «Настроить сцену»)
                scene = SceneSettings.Empty;
                preGame.SetScene(scene);
                preGame.Show(PreGameScreen.SceneParams);
                shell.UpdateLayout();
                AssertScreenFits("параметры сцены без сцены");
                Assert(preGame.SceneParamsText == "Сцена не настроена",
                    "без сцены таблица называет «Сцена не настроена»",
                    "таблица=" + preGame.SceneParamsText);
                Assert(preGame.DiagonalButtonTitles.Count == 0 && FindButtonByText(preGame.Root, "Сохранить") == null,
                    "без сцены ступеней диагонали и «Сохранить» нет",
                    "ступеней=" + preGame.DiagonalButtonTitles.Count.ToString(inv));
                Assert(CollectGestureTargets(preGame.GestureRoot!).Count == 3,
                    "на «Параметрах сцены» без сцены целей три: шапка и «Настроить сцену»",
                    "целей=" + CollectGestureTargets(preGame.GestureRoot!).Count.ToString(inv));
                var setupFromEmpty = FindButtonByText(preGame.Root, "Настроить сцену");
                Assert(setupFromEmpty != null, "без сцены на «Параметрах сцены» есть кнопка «Настроить сцену»",
                    "screen=" + preGame.CurrentScreen);
                setupFromEmpty!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.SceneSetup,
                    "«Настроить сцену» открывает полную настройку (та же, что пункт меню)",
                    "screen=" + preGame.CurrentScreen);
                preGame.GoBack();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "«‹ Главное» возвращает из полной настройки в главное меню",
                    "screen=" + preGame.CurrentScreen);
                preGame.SetScene(scene = SceneStore.Load(scenePath).Current);
                preGame.Show(PreGameScreen.Menu); // продолжение регрессии — из главного меню

                // 1c-настройка (specs/player/trial-scene.md, S112, S113, T110s2): «Настройка сцены»
                // главного меню открывает полную настройку, не заглушку; итеративная калибровка
                // по пяти точкам: точные демо-лучи — после первого прохода настройка не завершена,
                // после второго «Сцена настроена», экран в файле с ошибкой центра меньше 0,05 м
                // и средней ошибкой меньше 0,02 м
                AssertScreenFits("главное меню");
                var setupButton = FindButtonByText(preGame.Root, "Настройка сцены");
                Assert(setupButton != null, "кнопка «Настройка сцены» главного меню найдена",
                    "screen=" + preGame.CurrentScreen);
                setupButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.SceneSetup,
                    "«Настройка сцены» открывает полную настройку, не заглушку",
                    "screen=" + preGame.CurrentScreen);
                shell.UpdateLayout();
                AssertScreenFits("полная настройка: диагональ");
                Assert(preGame.HeaderText == "Настройка сцены", "заголовок экрана — «Настройка сцены»",
                    "header=" + preGame.HeaderText);
                Assert(preGame.SceneSetupHintText == SceneSetupHintDiagonal,
                    "шаг диагонали показывает подсказку",
                    "hint=" + (preGame.SceneSetupHintText.Length == 0 ? "пусто" : "«" + preGame.SceneSetupHintText + "»"));
                Assert(preGame.SelectedSetupDiagonalStep == 50.0,
                    "по умолчанию подсвечена ступень текущей диагонали сцены (50 записана «Сохранить» параметров)",
                    "выбрана=" + (preGame.SelectedSetupDiagonalStep?.ToString("0", inv) ?? "нет"));
                var setupStep65 = FindButtonByText(preGame.Root, "65");
                Assert(setupStep65 != null, "кнопка ступени «65» найдена", "screen=" + preGame.CurrentScreen);
                setupStep65!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.SelectedSetupDiagonalStep == 65.0,
                    "выбор ступени диагонали переносит подсветку",
                    "выбрана=" + (preGame.SelectedSetupDiagonalStep?.ToString("0", inv) ?? "нет"));
                // ступень 65: демо-лучи целятся в точки демо-сцены (65″, GestureDemo.Scene), решателю
                // нужна та же диагональ
                var setupNext = FindButtonByText(preGame.Root, "Дальше ›");
                Assert(setupNext != null, "кнопка «Дальше ›» шага диагонали найдена", "screen=" + preGame.CurrentScreen);
                setupNext!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready
                        && preGame.SceneSetupHintText == SceneSetupHintReady,
                    "«Дальше ›» открывает шаг готовности",
                    "hint=" + preGame.SceneSetupHintText);
                var setupReady = FindButtonByText(preGame.Root, "Готов");
                Assert(setupReady != null, "кнопка «Готов» шага готовности найдена", "screen=" + preGame.CurrentScreen);

                // покачивание на шаге готовности ничего не делает (S121, T110b): игрок
                // только что подошёл и поворачивает голову; экран и шаг не меняются
                DriveGestures(GestureDemo.Shake(0.10), 9);
                DriveGestures(GestureDemo.Shake(-0.10), 9);
                Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready
                        && preGame.CurrentScreen == PreGameScreen.SceneSetup,
                    "покачивание на шаге готовности ничего не делает",
                    "step=" + preGame.SetupStep + ", screen=" + preGame.CurrentScreen);

                // кивок на шаге готовности нажимает «Готов» (S121, T110b): цели под
                // курсором нет, ответ головой решает окно. Игрок стоит с опущенными
                // руками (стойка, PointingHand.None): T110i3 кивок доходит до FreeNod
                // и при живой плоскости экрана. Пауза стойкой перед кивком гасит
                // кулдаун покачивания выше (CooldownSec 0,8 с = 24 тика, покачивание
                // зовётся на 10-м тике): без неё порог кива на первом кадре позы не
                // остывший, сигнал глотается и до конца удержания позы не повторяется
                // (база головы заморожена: 0,10 больше BaselineFreezeM 0,03)
                var readySteps = gestures.StepCount;
                DriveGestures(GestureDemo.Stance(), 26);
                DriveGestures(GestureDemo.Nod(-0.10), 15);
                Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Points
                        && preGame.SceneSetupCounterText == "1 из 5"
                        && preGame.SceneSetupPassLineText == "Проход 1 из 4"
                        && gestures.StepCount > readySteps,
                    "кивок на шаге готовности нажимает «Готов»: шаг показов с первой точки, первый проход",
                    "step=" + preGame.SetupStep
                    + ", счётчик=" + preGame.SceneSetupCounterText
                    + ", проход=" + preGame.SceneSetupPassLineText
                    + ", StepCount+" + (gestures.StepCount - readySteps).ToString(inv));

                // Показ одного прохода: пять точек SceneSetupTargets, offsetXpx — горизонтальный
                // сдвиг демо-луча в пикселях окна. Остановка луча наступает через StillHoldSec
                // 0,3 с после смены позы (плюс разгон сглаживания), приём — ещё через
                // SceneSetupRayHoldSec 4 с: 180 тиков (6 с) на точку покрывают запасом.
                // UpdateGestures идёт рядом с тиком настройки: на шаге показов он подаёт пустую
                // плоскость (курсор спрятан) — его проверка (г) ниже.
                void SetupDrivePass(double offsetXpx)
                {
                    for (var i = 0; i < SceneSetupTargets.Length; i++)
                    {
                        var (targetU, targetV) = SceneSetupTargets[i];
                        var aimsBefore = sceneSetupPassAims.Count;
                        gestureDemoPose = GestureDemo.PointAt(
                            (targetU * shell.ActualWidth) + offsetXpx,
                            (1.0 - targetV) * shell.ActualHeight,
                            shell.ActualWidth, shell.ActualHeight);
                        for (var ticks = 0; ticks < 180 && sceneSetupPassAims.Count == aimsBefore; ticks++)
                        {
                            UpdateGestures();
                            StepSceneSetup(1.0 / 30.0);
                        }

                        gestureDemoPose = null;
                        StepSceneSetup(1.0 / 30.0); // рука убрана: Still падает, следующий показ ждёт сдвига
                        Assert(sceneSetupPassAims.Count == aimsBefore + 1,
                            "точка " + (i + 1).ToString(inv) + " из 5 прохода "
                                + sceneSetupPass.ToString(inv) + " принята по точке остановки",
                            "показов прохода=" + sceneSetupPassAims.Count.ToString(inv)
                            + ", всего=" + sceneSetupAims.Count.ToString(inv));
                    }
                }

                // Пауза «Поправка внесена…» (SceneSetupPauseSec 4 с на часах настройки): тики до конца.
                void SetupWaitPause()
                {
                    for (var ticks = 0; ticks < 150 && sceneSetupPauseUntil > 0.0; ticks++)
                    {
                        StepSceneSetup(1.0 / 30.0);
                    }

                    Assert(sceneSetupPauseUntil < 0.0 && sceneSetupStage == SceneSetupStage.Points,
                        "пауза между проходами кончилась, начался следующий проход",
                        "pauseUntil=" + sceneSetupPauseUntil.ToString("0.00", inv)
                        + ", stage=" + sceneSetupStage);
                }

                // Вход в шаг показов повторного захода: диагональ — текущая ступень сцены,
                // «Дальше ›» и кивок «Готов» (кнопка найдена, ответ головой решает окно, S121).
                void SetupEnterPoints()
                {
                    StartSceneSetup();
                    var next = FindButtonByText(preGame.Root, "Дальше ›");
                    Assert(next != null, "«Дальше ›» повторного входа найдена", "screen=" + preGame.CurrentScreen);
                    next!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready,
                        "повторный вход открыт с шага готовности", "step=" + preGame.SetupStep);
                    DriveGestures(GestureDemo.Stance(), 26);
                    DriveGestures(GestureDemo.Nod(-0.10), 15);
                    Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Points,
                        "кивок открыл шаг показов повторного входа", "step=" + preGame.SetupStep);
                }

                // (а) точные демо-лучи: первый проход не завершает настройку (нужно не меньше
                // двух, S113), пауза, второй проход — «Сцена настроена» с сохранением в файл
                SetupDrivePass(0.0);
                Assert(sceneSetupActive && sceneSetupPassesDone == 1
                        && preGame.SceneSetupResultText.StartsWith("Поправка внесена", StringComparison.Ordinal)
                        && preGame.CurrentScreen == PreGameScreen.SceneSetup,
                    "после первого прохода настройка не завершена",
                    "active=" + sceneSetupActive + ", пройдено=" + sceneSetupPassesDone.ToString(inv)
                    + ", result=«" + preGame.SceneSetupResultText + "»");
                Assert(!gestures.CursorVisible,
                    "во время показов курсор жеста не показывается (S112, T110s2)",
                    "курсор=" + gestures.CursorVisible);
                SetupWaitPause();
                SetupDrivePass(0.0);
                Assert(!sceneSetupActive && preGame.CurrentScreen == PreGameScreen.Menu,
                    "после второго прохода «Сцена настроена»: открыто главное меню",
                    "screen=" + preGame.CurrentScreen + ", пройдено=" + sceneSetupPassesDone.ToString(inv));
                Assert(preGame.SceneSetupResultText == "Сцена настроена",
                    "итог полной настройки — «Сцена настроена»",
                    "result=«" + preGame.SceneSetupResultText + "»");
                var demoCenter = GestureDemo.Scene.Center;
                var setupSavedScene = SceneStore.Load(scenePath).Current;
                var savedCenterError = setupSavedScene.Screen == null ? double.MaxValue : Math.Sqrt(
                    Math.Pow(setupSavedScene.Screen.Center.X - demoCenter.X, 2)
                    + Math.Pow(setupSavedScene.Screen.Center.Y - demoCenter.Y, 2)
                    + Math.Pow(setupSavedScene.Screen.Center.Z - demoCenter.Z, 2));
                Assert(setupSavedScene.Screen != null && savedCenterError < 0.05,
                    "сцена в файле с ошибкой центра меньше 0,05 метра относительно экрана демо-сцены",
                    "ошибка центра=" + savedCenterError.ToString("0.0000", inv) + " м");
                Assert(Math.Abs(setupSavedScene.DiagonalIn - 65.0) < 1e-9,
                    "выбранная диагональ записана в сцену",
                    "diagonalIn=" + setupSavedScene.DiagonalIn.ToString("0.0", inv));
                Assert(!double.IsNaN(setupSavedScene.CheckErrorM) && setupSavedScene.CheckErrorM < 0.02,
                    "сцена в файле со средней ошибкой меньше 0,02 метра",
                    "checkErrorM=" + setupSavedScene.CheckErrorM.ToString("0.0000", inv) + " м");

                // (б) первый проход со смещением 60 пикселей вправо, второй точно: после первого
                // не завершено, после второго завершено со средней ошибкой от 0,02 до 0,05 м
                // и ошибкой центра меньше 0,05 м
                SetupEnterPoints();
                SetupDrivePass(60.0);
                Assert(sceneSetupActive && sceneSetupPassesDone == 1,
                    "проход со сдвинутым лучом не завершает настройку",
                    "active=" + sceneSetupActive + ", пройдено=" + sceneSetupPassesDone.ToString(inv));
                SetupWaitPause();
                SetupDrivePass(0.0);
                Assert(!sceneSetupActive && preGame.CurrentScreen == PreGameScreen.Menu
                        && sceneSetupLastMeanM >= 0.02 && sceneSetupLastMeanM <= 0.05,
                    "второй проход точных лучей после сдвинутого: среднее смещение от 0,02 до 0,05 метра",
                    "среднее=" + sceneSetupLastMeanM.ToString("0.0000", inv) + " м"
                    + ", screen=" + preGame.CurrentScreen);
                var offsetSavedScene = SceneStore.Load(scenePath).Current;
                var offsetCenterError = offsetSavedScene.Screen == null ? double.MaxValue : Math.Sqrt(
                    Math.Pow(offsetSavedScene.Screen.Center.X - demoCenter.X, 2)
                    + Math.Pow(offsetSavedScene.Screen.Center.Y - demoCenter.Y, 2)
                    + Math.Pow(offsetSavedScene.Screen.Center.Z - demoCenter.Z, 2));
                Assert(offsetSavedScene.Screen != null && offsetCenterError < 0.05,
                    "после сдвинутого прохода ошибка центра в файле меньше 0,05 метра",
                    "ошибка центра=" + offsetCenterError.ToString("0.0000", inv) + " м");

                // (в) четыре прохода с чередующимся смещением 20 сантиметров экрана (вправо,
                // влево, вправо, влево): после четвёртого открыт шаг «Точность низка»; ответ
                // головой на нём жив (кивок «Повторить настройку», покачивание «Сохранить как
                // есть» — правила S121 покрывают безоконные тесты GestureHeadTests)
                var setupShiftPx = 0.20 / GestureDemo.Scene.WidthM * shell.ActualWidth;
                SetupEnterPoints();
                for (var pass = 0; pass < SceneSetupMaxPasses; pass++)
                {
                    SetupDrivePass(pass % 2 == 0 ? setupShiftPx : -setupShiftPx);
                    if (pass < SceneSetupMaxPasses - 1)
                    {
                        Assert(sceneSetupActive && sceneSetupStage == SceneSetupStage.Points
                                && sceneSetupPauseUntil > 0.0,
                            "проход " + (pass + 1).ToString(inv) + " не завершил настройку: пауза перед следующим",
                            "active=" + sceneSetupActive + ", stage=" + sceneSetupStage
                            + ", pauseUntil=" + sceneSetupPauseUntil.ToString("0.00", inv));
                        SetupWaitPause();
                    }
                }

                Assert(sceneSetupStage == SceneSetupStage.AccuracyLow
                        && preGame.SetupStep == PreGameChrome.SceneSetupStep.AccuracyLow
                        && preGame.SceneSetupResultText.StartsWith("Точность низка", StringComparison.Ordinal)
                        && preGame.HeadAnswer.Yes != null && preGame.HeadAnswer.No != null,
                    "после четвёртого прохода открыт шаг «Точность низка» с ответом головой",
                    "stage=" + sceneSetupStage + ", result=«" + preGame.SceneSetupResultText + "»"
                    + ", yes=" + (preGame.HeadAnswer.Yes != null) + ", no=" + (preGame.HeadAnswer.No != null));

                // голос «нет» на «Точность низка» (S84, S87, S121, T110c): то же, что покачивание, —
                // «Сохранить как есть» (S121: кивок «Повторить настройку», покачивание «Сохранить
                // как есть»): сцена сохранена с последним средним смещением, главное меню.
                // Нет модели или фикстуры: шаг голоса пропущен с записью в журнал, как прежние
                // голосовые шаги, и «‹ Назад» выходит в меню без сохранения
                var accuracyNetFixture = VoiceFixturePath("нет");
                if (voice.ModelPresent && accuracyNetFixture != null && File.Exists(accuracyNetFixture))
                {
                    var net = ReadWavPcm16(accuracyNetFixture);
                    voice.FeedFixture(net, net.Length); // команда придёт в поток окна через очередь диспетчера
                    var kept = await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Menu && !sceneSetupActive,
                        TimeSpan.FromSeconds(3));
                    var keptScene = SceneStore.Load(scenePath).Current;
                    Assert(kept && !double.IsNaN(keptScene.CheckErrorM) && keptScene.CheckErrorM > 0.02,
                        "голос «нет» на «Точность низка» сохраняет сцену как есть и ведёт в главное меню",
                        "screen=" + preGame.CurrentScreen + ", active=" + sceneSetupActive
                        + ", checkErrorM=" + keptScene.CheckErrorM.ToString("0.0000", inv) + " м");
                }
                else
                {
                    Say("шаг=голос-нет-точность пропущен: нет модели или фикстуры");
                    preGame.GoBack(); // выход с настройки без сохранения
                    Assert(preGame.CurrentScreen == PreGameScreen.Menu && !sceneSetupActive,
                        "из «Точность низка» выходят в главное меню без сохранения",
                        "screen=" + preGame.CurrentScreen);
                }

                // (д) показ не принят, пока рука двигалась первые 3 секунды; после остановки
                // принят через 4 секунды часов настройки (те же часы, что вели удержание)
                SetupEnterPoints();
                var (moveU, moveV) = SceneSetupTargets[0];
                var moveX = moveU * shell.ActualWidth;
                var moveY = (1.0 - moveV) * shell.ActualHeight;
                // 3 секунды движения: треугольный ход туда-обратно, размах 250 px, период 0,6 с —
                // скорость хода по модулю постоянная, 500 px за 0,3 с ≈ 23 град/с на плоскости
                // демо-сцены (1 градус ≈ 73 px), выше порога покоя StillSpeedDegPerSec 12 град/с;
                // дрожь и медленный синус (80 px, 1 с ≈ 7 град/с) этим порогом считаются покоем
                for (var ticks = 0; ticks < 90; ticks++)
                {
                    var moveT = ticks / 30.0;
                    // tri(t) = 4·|frac(t/T + 0,25) − 0,5| − 1: значения от −1 до 1, ход линейный,
                    // скорость по модулю постоянная (T = 0,6 с)
                    var moveTri = 4.0 * Math.Abs(moveT / 0.6 + 0.25 - Math.Floor(moveT / 0.6 + 0.25)) - 1.0;
                    gestureDemoPose = GestureDemo.PointAt(
                        moveX + (250.0 * moveTri), moveY,
                        shell.ActualWidth, shell.ActualHeight);
                    StepSceneSetup(1.0 / 30.0);
                }

                Assert(sceneSetupAims.Count == 0,
                    "показ не принят, пока рука двигалась первые 3 секунды",
                    "показов=" + sceneSetupAims.Count.ToString(inv));
                gestureDemoPose = GestureDemo.PointAt(moveX, moveY, shell.ActualWidth, shell.ActualHeight);
                var moveAims = sceneSetupAims.Count;
                var ticksToAccept = 0;
                for (var ticks = 0; ticks < 200 && sceneSetupAims.Count == moveAims; ticks++)
                {
                    ticksToAccept = ticks;
                    StepSceneSetup(1.0 / 30.0);
                }

                gestureDemoPose = null;
                Assert(sceneSetupAims.Count == moveAims + 1 && ticksToAccept >= 120,
                    "после остановки показ принят не раньше 4 секунд часов настройки",
                    "показов=" + sceneSetupAims.Count.ToString(inv)
                    + ", тиков до приёма=" + ticksToAccept.ToString(inv));
                preGame.GoBack();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu && !sceneSetupActive,
                    "выход с настройки после проверки приёма ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);

                // голос «да» на шаге готовности полной настройки (S84, S87, S121, T110c):
                // фикстура «да» без микрофона нажимает «Готов» — открывается шаг показов
                // с первой точки и первого прохода, как от кивка. Нет модели или фикстуры:
                // шаг пропущен с записью в журнал, как прежние голосовые шаги
                var readyDaFixture = VoiceFixturePath("да");
                if (voice.ModelPresent && readyDaFixture != null && File.Exists(readyDaFixture))
                {
                    StartSceneSetup();
                    var daNext = FindButtonByText(preGame.Root, "Дальше ›");
                    Assert(daNext != null, "«Дальше ›» шага диагонали для голоса «да» найдена",
                        "screen=" + preGame.CurrentScreen);
                    daNext!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready,
                        "вход для голоса «да» открыт шаг готовности", "step=" + preGame.SetupStep);
                    var da = ReadWavPcm16(readyDaFixture);
                    voice.FeedFixture(da, da.Length); // команда придёт в поток окна через очередь диспетчера
                    var voiceReady = await WaitFor(
                        () => preGame.SetupStep == PreGameChrome.SceneSetupStep.Points, TimeSpan.FromSeconds(3));
                    Assert(voiceReady && preGame.SceneSetupCounterText == "1 из 5"
                            && preGame.SceneSetupPassLineText == "Проход 1 из 4",
                        "голос «да» на шаге готовности нажимает «Готов»: шаг показов открыт",
                        "step=" + preGame.SetupStep
                        + ", счётчик=" + preGame.SceneSetupCounterText
                        + ", проход=" + preGame.SceneSetupPassLineText);
                    preGame.GoBack();
                    Assert(preGame.CurrentScreen == PreGameScreen.Menu && !sceneSetupActive,
                        "после голоса «да» выход с настройки ведёт в главное меню",
                        "screen=" + preGame.CurrentScreen + ", active=" + sceneSetupActive);
                }
                else
                {
                    Say("шаг=голос-да-готовность пропущен: нет модели или фикстуры");
                }

                // кивок без наведённой кнопки в главном меню ничего не нажимает (S76, S121, T110b):
                // курсора и выбора нет, вопрос на меню не задан
                var menuNodSteps = gestures.StepCount;
                DriveGestures(GestureDemo.Stance(), 30); // стойка: часы трекера идут, жеста нет
                DriveGestures(WithHeadShift(GestureDemo.Stance(), 0.0, -0.10), 3);
                Assert(preGame.CurrentScreen == PreGameScreen.Menu && !gestures.HasTarget
                        && !gestures.CursorVisible,
                    "на главном меню кивок без наведённой кнопки ничего не нажимает",
                    "screen=" + preGame.CurrentScreen + ", target=" + gestures.HasTarget
                    + ", курсор=" + gestures.CursorVisible
                    + ", StepCount+" + (gestures.StepCount - menuNodSteps).ToString(inv));

                // 1c-назад (S112, T109t2): «‹ Назад» полной настройки ведёт в главное меню
                // без сохранения — файл сцены и число версий не меняются; показ за 20 тиков
                // (0,67 с — меньше остановки 0,3 с и удержания 4 с) не принимается
                var sceneBeforeBack = SceneStore.Load(scenePath);
                StartSceneSetup();
                var backNext = FindButtonByText(preGame.Root, "Дальше ›");
                Assert(backNext != null, "«Дальше ›» повторного входа найдена", "screen=" + preGame.CurrentScreen);
                backNext!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var backReady = FindButtonByText(preGame.Root, "Готов");
                Assert(backReady != null, "«Готов» повторного входа найдена", "screen=" + preGame.CurrentScreen);
                backReady!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                gestureDemoPose = GesturePointAt(shell.ActualWidth * 0.1, shell.ActualHeight * 0.1);
                for (var ticks = 0; ticks < 20; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0);
                }

                gestureDemoPose = null;
                Assert(sceneSetupAims.Count == 0, "показ без удержания 4 секунды не принят",
                    "показов=" + sceneSetupAims.Count.ToString(inv));
                preGame.GoBack();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "«‹ Назад» полной настройки ведёт в главное меню", "screen=" + preGame.CurrentScreen);
                var sceneAfterBack = SceneStore.Load(scenePath);
                Assert(sceneAfterBack.Versions.Count == sceneBeforeBack.Versions.Count
                        && Math.Abs(sceneAfterBack.Current.DiagonalIn - sceneBeforeBack.Current.DiagonalIn) < 1e-9,
                    "«‹ Назад» полной настройки не пишет сцену",
                    "версий было=" + sceneBeforeBack.Versions.Count.ToString(inv)
                    + ", стало=" + sceneAfterBack.Versions.Count.ToString(inv));

                // 1c-3d (specs/player/trial-scene.md, S118, T109t2): «3D сцена» главного меню
                // открывает аксонометрию, не заглушку; с сценой рисуются телевизор, сенсор, пол
                // и игрок; без сцены — только пол и скелеты с подписью «Сцена не настроена»
                var scene3dButton = FindButtonByText(preGame.Root, "3D сцена");
                Assert(scene3dButton != null, "кнопка «3D сцена» главного меню найдена",
                    "screen=" + preGame.CurrentScreen);
                scene3dButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Scene3d,
                    "«3D сцена» открывает аксонометрию, не заглушку", "screen=" + preGame.CurrentScreen);
                shell.UpdateLayout();
                AssertScreenFits("3D сцена");
                // целей ровно две (шапка: «‹ Главное» и плашка профиля), кнопки главного меню
                // чужими целями не остались (дефект критика T109t5d)
                var scene3dTargets = CollectGestureTargets(preGame.GestureRoot!);
                Assert(scene3dTargets.Count == 2,
                    "на «3D сцене» целей две: шапка «‹ Главное» и плашка профиля",
                    "целей=" + scene3dTargets.Count.ToString(inv));
                var scene3dMenuLeftovers = scene3dTargets
                    .Select(t => t.Element as Button)
                    .Where(b => b != null && b.Content is TextBlock menuLabel
                        && (menuLabel.Text == "Танцевать" || menuLabel.Text == "Обучение"
                            || menuLabel.Text == "Настройка сцены" || menuLabel.Text == "Параметры сцены"))
                    .Select(b => b!.Content is TextBlock label ? label.Text : string.Empty)
                    .Distinct()
                    .ToList();
                Assert(scene3dMenuLeftovers.Count == 0,
                    "кнопок главного меню среди целей «3D сцены» нет",
                    "чужих целей=" + scene3dMenuLeftovers.Count.ToString(inv)
                    + (scene3dMenuLeftovers.Count > 0 ? ": " + string.Join(", ", scene3dMenuLeftovers) : string.Empty));
                var scene3dSummary = preGame.Scene3dCanvas.AxonSummary();
                Assert(scene3dSummary.Screen && scene3dSummary.Sensors && scene3dSummary.Floor
                        && scene3dSummary.Player && scene3dSummary.Shapes >= 20,
                    "3D сцена рисует экран, сенсор, пол и игрока",
                    "фигур=" + scene3dSummary.Shapes.ToString(inv)
                    + ", экран=" + scene3dSummary.Screen
                    + ", сенсор=" + scene3dSummary.Sensors
                    + ", пол=" + scene3dSummary.Floor
                    + ", игрок=" + scene3dSummary.Player);
                Assert(Math.Abs(preGame.Scene3dCanvas.AxonViewYawDegrees() - 32.0) < 1e-9,
                    "вид аксонометрии стоит на начальном азимуте",
                    "yaw=" + preGame.Scene3dCanvas.AxonViewYawDegrees().ToString("0.0", inv));
                preGame.Scene3dCanvas.RotateAxon(20.0, -8.0);
                Assert(Math.Abs(preGame.Scene3dCanvas.AxonViewYawDegrees() - 52.0) < 1e-9
                        && Math.Abs(preGame.Scene3dCanvas.AxonViewPitchDegrees() - 14.0) < 1e-9,
                    "вид аксонометрии вращается",
                    "yaw=" + preGame.Scene3dCanvas.AxonViewYawDegrees().ToString("0.0", inv)
                    + ", pitch=" + preGame.Scene3dCanvas.AxonViewPitchDegrees().ToString("0.0", inv));
                preGame.Scene3dCanvas.RotateAxon(-20.0, 8.0);
                preGame.GoBack();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "«‹ Назад» с 3D сцены ведёт в главное меню", "screen=" + preGame.CurrentScreen);
                preGame.SetScene(SceneSettings.Empty);
                preGame.Show(PreGameScreen.Scene3d);
                shell.UpdateLayout();
                var scene3dEmpty = preGame.Scene3dCanvas.AxonSummary();
                Assert(!scene3dEmpty.Screen && !scene3dEmpty.Player && scene3dEmpty.Shapes > 0,
                    "без сцены 3D рисует только пол и скелеты",
                    "фигур=" + scene3dEmpty.Shapes.ToString(inv)
                    + ", экран=" + scene3dEmpty.Screen + ", игрок=" + scene3dEmpty.Player);
                Assert(preGame.Scene3dCaptionVisibility == Visibility.Visible,
                    "без сцены подпись «Сцена не настроена» видна",
                    "caption=" + preGame.Scene3dCaptionVisibility);
                preGame.SetScene(scene = SceneStore.Load(scenePath).Current);
                preGame.Show(PreGameScreen.Menu); // продолжение регрессии — из главного меню

                // 1d: человек стоит и не поднимает руки: таймаут, узнавание по стойке (S63)
                ritualDemo = true;
                ritualDemoStand = true;
                ShowLogin();
                for (var spent = 0.0; spent < RitualTimeoutLimitSec && lastRitualState.Phase != RitualPhase.TimedOut; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                }

                Assert(lastRitualState.Phase == RitualPhase.TimedOut, "стояние без движения кончается таймаутом",
                    "phase=" + lastRitualState.Phase);
                Assert(ritualMatch.Profile != null && ritualMatch.Profile.Name == "Демо", "после таймаута человек узнаётся по стойке",
                    "match=" + (ritualMatch.Profile != null ? ritualMatch.Profile.Name : "null")
                    + ", similarity=" + ritualMatch.Similarity.ToString("0.000", inv));
                Assert(preGame.CurrentScreen == PreGameScreen.Login, "после таймаута окно ждёт человека на входе",
                    "screen=" + preGame.CurrentScreen);

                // 1d-повтор (specs/player/trial-scene.md, S111, T109s): кнопки «Повторить» нет,
                // подсказка «Встаньте в кадр и повторите», через 1,5 секунды ритуал начинается сам
                Assert(FindButtonByText(preGame.Root, "Повторить") == null,
                    "кнопки «Повторить» на входе после таймаута нет", "screen=" + preGame.CurrentScreen);
                Assert(preGame.LoginNoteText == "Встаньте в кадр и повторите",
                    "после таймаута подсказка «Встаньте в кадр и повторите»",
                    "note=" + (preGame.LoginNoteText.Length == 0 ? "пусто" : "«" + preGame.LoginNoteText + "»"));
                var restarted = false;
                for (var spent = 0.0; spent < 2.0 && lastRitualState.Phase == RitualPhase.TimedOut; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                    if (lastRitualState.Phase == RitualPhase.Waiting)
                    {
                        restarted = true;
                    }
                }

                Assert(restarted && lastRitualState.Phase == RitualPhase.Waiting,
                    "таймаут перезапускает ритуал сам за 1,5 секунды",
                    "phase=" + lastRitualState.Phase + ", restarted=" + restarted);

                // 1d-жесты: на входе жесты не читаются (trial-gesture-menu S72, T76): Step не вызывается
                var gestureSteps = gestures.StepCount;
                DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 5);
                Assert(gestures.StepCount == gestureSteps && !gestures.CursorVisible, "на входе жесты не читаются",
                    "StepCount+" + (gestures.StepCount - gestureSteps).ToString(inv) + ", cursor=" + gestures.CursorVisible);
                ritualDemoStand = false;

                // 1d-кивок (S121, T110b): на входе после ритуала кивок без курсора выполняет
                // «Это я»: целей и плоскости на входе нет, Step идёт с пустым списком целей,
                // ответ головой решает окно
                ritualDemo = true;
                ShowLogin();
                for (var spent = 0.0; spent < RitualDemoLimitSec && lastRitualState.Phase != RitualPhase.Done; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                }

                Assert(lastRitualState.Phase == RitualPhase.Done && preGame.HasHeadAnswer,
                    "после ритуала на входе ждёт ответ головой (S121)",
                    "phase=" + lastRitualState.Phase + ", hasHeadAnswer=" + preGame.HasHeadAnswer);
                var loginNodSteps = gestures.StepCount;
                DriveGestures(GestureDemo.Stance(), 30); // стойка: часы трекера идут, жеста нет
                Assert(gestures.StepCount > loginNodSteps && !gestures.CursorVisible,
                    "на входе-вопросе тики жестов идут без курсора",
                    "StepCount+" + (gestures.StepCount - loginNodSteps).ToString(inv)
                    + ", курсор=" + gestures.CursorVisible);
                DriveGestures(WithHeadShift(GestureDemo.Stance(), 0.0, -0.10), 3);
                Assert(!gestures.CursorVisible && preGame.CurrentScreen == PreGameScreen.Menu,
                    "на входе после ритуала кивок без курсора выполняет «Это я»",
                    "screen=" + preGame.CurrentScreen + ", курсор=" + gestures.CursorVisible);
                ritualDemo = false;

                // 1e: после ритуала без совпадения профиль выбран или создан из списка со входа: мерки входа дописаны (S61)
                profiles = DemoProfiles.Build(withDemo: false, demoCurrent: false);
                appliedProfileId = null;
                preGame.SetProfiles(profiles);
                ShowLogin();
                ritualDemo = true;
                for (var spent = 0.0; spent < RitualDemoLimitSec; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                    if (ritualFinished)
                    {
                        break; // Done: дальше ведут следующие шаги (граница от констант, T110v)
                    }
                }

                Assert(ritualFinished && ritualMatch.Similarity < ProfileMatcher.SuggestAt, "без совпадения профиль не предложен",
                    "similarity=" + ritualMatch.Similarity.ToString("0.000", inv));
                Assert(preGame.LoginNoteText == "Создайте профиль или выберите из списка",
                    "вход без совпадения зовёт создать или выбрать профиль",
                    "note=" + (preGame.LoginNoteText.Length == 0 ? "пусто" : "«" + preGame.LoginNoteText + "»"));
                preGame.Show(PreGameScreen.Profile); // «Выбрать профиль»: экран профиля открыт с входа
                var anya = profiles.Profiles.First(p => p.Name == "Аня");
                SelectProfile(anya.Id);
                Assert(profiles.Current != null && profiles.Current.Name == "Аня" && profiles.Current.Versions.Count == 2,
                    "выбор профиля со входа дописывает мерки версией",
                    "current=" + (profiles.Current != null ? profiles.Current.Name : "null")
                    + ", versions=" + (profiles.Current != null ? profiles.Current.Versions.Count.ToString(inv) : "нет"));

                ShowLogin();
                ritualDemo = true;
                for (var spent = 0.0; spent < RitualDemoLimitSec; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                    if (ritualFinished)
                    {
                        break; // Done: дальше ведут следующие шаги (граница от констант, T110v)
                    }
                }

                preGame.Show(PreGameScreen.Profile);
                CreateProfile("Тест", "#7FD3FF");
                Assert(profiles.Current != null && profiles.Current.Name == "Тест" && profiles.Current.Versions.Count == 1,
                    "новый профиль со входа получает мерки первой версией",
                    "current=" + (profiles.Current != null ? profiles.Current.Name : "null")
                    + ", versions=" + (profiles.Current != null ? profiles.Current.Versions.Count.ToString(inv) : "нет"));
                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "после создания профиля открыто главное меню",
                    "screen=" + preGame.CurrentScreen);
                ritualDemo = false;

                // 1f: перезапись мерок с экрана профиля (S67): профили открыты с главного меню; после ритуала версия
                // дописана, текущий профиль прежний, возврат на экран профиля; «Отмена» без записи; «Назад» — в меню
                preGame.Show(PreGameScreen.Profile);
                var anyaBefore = profiles.Profiles.First(p => p.Name == "Аня");
                var versionsBefore = anyaBefore.Versions.Count;
                remeasureProfileId = anyaBefore.Id; // как «Перезаписать мерки» (RitualRequested)
                ShowLogin();
                Assert(preGame.CurrentScreen == PreGameScreen.Login, "перезапись мерок открывает экран входа",
                    "screen=" + preGame.CurrentScreen);
                ritualDemo = true;
                for (var spent = 0.0; spent < RitualDemoLimitSec && preGame.CurrentScreen == PreGameScreen.Login; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                }

                Assert(preGame.CurrentScreen == PreGameScreen.Profile, "после ритуала перезапись возвращает на экран профиля",
                    "screen=" + preGame.CurrentScreen);
                var anyaAfter = profiles.Profiles.First(p => p.Name == "Аня");
                Assert(anyaAfter.Versions.Count == versionsBefore + 1, "перезапись дописывает версию мерок",
                    "было=" + versionsBefore.ToString(inv) + ", стало=" + anyaAfter.Versions.Count.ToString(inv));
                Assert(profiles.Current != null && profiles.Current.Name == "Тест", "перезапись не меняет текущий профиль",
                    "current=" + (profiles.Current != null ? profiles.Current.Name : "null"));

                remeasureProfileId = anyaAfter.Id;
                ShowLogin();
                CloseProfiles(); // «Отмена» на входе
                Assert(remeasureProfileId == null && preGame.CurrentScreen == PreGameScreen.Profile,
                    "отмена перезаписи возвращает на экран профиля", "screen=" + preGame.CurrentScreen);
                Assert(profiles.Profiles.First(p => p.Name == "Аня").Versions.Count == versionsBefore + 1,
                    "отмена перезаписи не пишет мерок",
                    "versions=" + profiles.Profiles.First(p => p.Name == "Аня").Versions.Count.ToString(inv));
                CloseProfiles(); // «Назад»
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "после перезаписи «Назад» возвращает туда, откуда открыты профили", "screen=" + preGame.CurrentScreen);
                ritualDemo = false;

                // 1f-фокус: клавиатурный фокус-гард на экране «Изменить» (specs/player/trial-layout-gesture.md,
                // S147, T109ld; specs/player/trial-pre-game.md, S100): при фокусе в поле имени буквы
                // и пробел доходят до поля, окно не переключает голос и не дёргает носитель и паузу (T109a)
                preGame.Show(PreGameScreen.Profile);
                shell.UpdateLayout();
                var editTile = preGame.GestureRoot == null ? null : FindButtonByText(preGame.GestureRoot, "Изменить");
                Assert(editTile != null, "кнопка «Изменить» на «Профиле» найдена",
                    "screen=" + preGame.CurrentScreen);
                editTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.ProfileEdit,
                    "«Изменить» открывает экран правки", "screen=" + preGame.CurrentScreen);
                var nameBox = preGame.GestureRoot == null ? null : FindTextBox(preGame.GestureRoot);
                Assert(nameBox != null, "поле имени на «Изменить» найдено в строке состояния",
                    "screen=" + preGame.CurrentScreen);
                Assert(nameBox != null && nameBox.Focus() && ReferenceEquals(Keyboard.FocusedElement, nameBox),
                    "фокус клавиатуры в поле имени",
                    "focused=" + (Keyboard.FocusedElement?.GetType().Name ?? "нет"));
                // T109lg: поле имени предзаполнено именем выбранного профиля (S147), каретка после
                // программного фокуса стоит в начале текста, символы вставляются перед именем;
                // проверка читает длину до клавиши и ждёт прибавление одного символа, горячие
                // клавиши молчат (S100, T109a)
                var nameLength0 = nameBox!.Text.Length;
                var voiceBeforeKey = voice.Enabled;
                SendKey(Key.V);
                Assert(nameBox.Text.Length == nameLength0 + 1 && voice.Enabled == voiceBeforeKey,
                    "в поле имени клавиша V вводит символ и не переключает микрофон",
                    "длина было=" + nameLength0.ToString(inv) + ", стало=" + nameBox.Text.Length.ToString(inv)
                    + ", голос было=" + voiceBeforeKey + ", стало=" + voice.Enabled);
                var positionBeforeKey = media.Position.TotalSeconds;
                var nameLength1 = nameBox.Text.Length;
                SendKey(Key.R);
                Assert(nameBox.Text.Length == nameLength1 + 1 && media.Position.TotalSeconds == positionBeforeKey,
                    "в поле имени клавиша R вводит символ и не перезапускает носитель",
                    "длина было=" + nameLength1.ToString(inv) + ", стало=" + nameBox.Text.Length.ToString(inv)
                    + ", позиция было=" + positionBeforeKey.ToString("0.000", inv)
                    + ", стало=" + media.Position.TotalSeconds.ToString("0.000", inv));
                var pausedBeforeKey = paused;
                var nameLength2 = nameBox.Text.Length;
                SendKey(Key.Space);
                Assert(nameBox.Text.Length == nameLength2 + 1 && paused == pausedBeforeKey,
                    "в поле имени пробел вводится и не ставит паузу",
                    "длина было=" + nameLength2.ToString(inv) + ", стало=" + nameBox.Text.Length.ToString(inv)
                    + ", пауза было=" + pausedBeforeKey + ", стало=" + paused);

                // «Цвет ›» открывает экран шести пятен; выбор пятна подсвечен и возвращает на «Изменить» (S147)
                var colourTile = FindButtonByText(preGame.GestureRoot!, "Цвет ›");
                Assert(colourTile != null, "кнопка «Цвет ›» на «Изменить» найдена",
                    "screen=" + preGame.CurrentScreen);
                colourTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.ProfileColours,
                    "«Цвет ›» открывает экран цвета", "screen=" + preGame.CurrentScreen);
                AssertScreenFits("цвет");
                var colourSpot = FindButtonByText(preGame.GestureRoot!, "Выбран");
                Assert(colourSpot != null, "выбранный цвет подсвечен словом «Выбран»",
                    "screen=" + preGame.CurrentScreen);
                colourSpot!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.ProfileEdit,
                    "выбор цвета возвращает на «Изменить»", "screen=" + preGame.CurrentScreen);
                var editorCancel = preGame.ProfileCancelButtonElement as Button;
                Assert(editorCancel != null, "кнопка «Отмена» на «Изменить» найдена",
                    "screen=" + preGame.CurrentScreen);
                editorCancel!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Profile, "«Отмена» возвращает на «Профиль»",
                    "screen=" + preGame.CurrentScreen);
                var hubBackButton = FindButtonByText(preGame.GestureRoot!, "‹ Кто играет");
                Assert(hubBackButton != null, "«‹ Кто играет» шапки найдена на «Профиле»",
                    "screen=" + preGame.CurrentScreen);
                hubBackButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Profiles,
                    "«‹ Кто играет» ведёт на «Кто играет»", "screen=" + preGame.CurrentScreen);
                CloseProfiles(); // «‹ Главное»: экран возврата — главное меню — 1new ждёт главное меню
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "после редактора «Назад» возвращает в главное меню", "screen=" + preGame.CurrentScreen);

                // 1new: путь по новому дереву (specs/player/trial-layout-gesture.md, S140, S141,
                // редакция 3, T110y1): главное меню → стиль с полосой и листанием у края → записи
                // с вкладками и листанием → карточка записи → назад по шапке; на каждом экране
                // проверка «экран помещается в сетку»
                AssertScreenFits("главное меню");
                var menuBandTargets = CollectGestureTargets(preGame.GestureRoot!);
                // целей меню: одна плашка профиля в шапке («‹ Назад» в шапке меню нет, S142)
                // и пять кнопок полосы (бриф ждёт 7 — по коду 6, расхождение записано в отчёт)
                Assert(menuBandTargets.Count == 6, "целей главного меню шесть: плашка профиля и пять кнопок полосы",
                    "целей=" + menuBandTargets.Count.ToString(inv));
                var danceMenuButton = FindButtonByText(preGame.GestureRoot!, "Танцевать");
                Assert(danceMenuButton != null, "кнопка «Танцевать» найдена в главном меню",
                    "screen=" + preGame.CurrentScreen);
                danceMenuButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Styles && preGame.HeaderText == "Стиль",
                    "«Танцевать» открывает экран стиля", "screen=" + preGame.CurrentScreen + ", header=" + preGame.HeaderText);
                AssertScreenFits("стиль");
                var stylesTargets = CollectGestureTargets(preGame.GestureRoot!);
                Assert(stylesTargets.Count == 7, "целей «Стиля» семь: две в шапке и пять в полосе",
                    "целей=" + stylesTargets.Count.ToString(inv));
                Assert(preGame.StylesPage == 0 && preGame.StylesPageCount == 4
                        && preGame.StyleButtonTitles.Count == 5 && preGame.SelectedStyleButtonTitle == null,
                    "первая страница стиля показывает пять стилей из четырёх страниц, текущий стиль на ней не стоит",
                    "страница=" + preGame.StylesPage.ToString(inv)
                    + ", страниц=" + preGame.StylesPageCount.ToString(inv)
                    + ", стилей=" + preGame.StyleButtonTitles.Count.ToString(inv)
                    + ", выбран=" + (preGame.SelectedStyleButtonTitle ?? "нет"));

                // листание у края (S149, редакция 3): рука демо-человека за правым краем на высоте
                // полосы, неподвижно не меньше 2,5 секунды — вторая страница; край полосы 0,856 H
                var bandCenterY = 0.856 * shell.ActualHeight;
                DriveGestures(GesturePointAt(1.06 * shell.ActualWidth, bandCenterY), 90); // 3 секунды у края
                Assert(preGame.StylesPage == 1 && preGame.StyleButtonTitles.Count == 5,
                    "рука за правым краем 3 секунды переворачивает на вторую страницу",
                    "страница=" + preGame.StylesPage.ToString(inv)
                    + ", стилей=" + preGame.StyleButtonTitles.Count.ToString(inv));
                // рука вернулась в окно (взвод листания), затем за левый край — первая страница
                DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 15);
                DriveGestures(GesturePointAt(-0.06 * shell.ActualWidth, bandCenterY), 90);
                Assert(preGame.StylesPage == 0 && preGame.StyleButtonTitles.Count == 5,
                    "рука за левым краем возвращает на первую страницу",
                    "страница=" + preGame.StylesPage.ToString(inv));
                // на первой странице листание назад не действует: рука за левым краем 3 секунды
                DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 15);
                DriveGestures(GesturePointAt(-0.06 * shell.ActualWidth, bandCenterY), 90);
                Assert(preGame.StylesPage == 0, "на первой странице рука за левым краем страницу не меняет",
                    "страница=" + preGame.StylesPage.ToString(inv));
                // на последней странице листание вперёд не действует: рука за правым краем 3 секунды
                preGame.TurnStylesPage(3); // четвёртая страница (S143): 5, 5, 5, 4
                shell.UpdateLayout();
                Assert(preGame.StylesPage == 3 && preGame.StyleButtonTitles.Count == 4,
                    "на последней странице стиля четыре кнопки",
                    "страница=" + preGame.StylesPage.ToString(inv)
                    + ", стилей=" + preGame.StyleButtonTitles.Count.ToString(inv));
                DriveGestures(GesturePointAt(1.06 * shell.ActualWidth, bandCenterY), 90);
                Assert(preGame.StylesPage == 3, "на последней странице рука за правым краем страницу не меняет",
                    "страница=" + preGame.StylesPage.ToString(inv));
                preGame.TurnStylesPage(-3); // первая страница для шагов ниже
                shell.UpdateLayout();

                // «Локинг» открывает записи: вкладка с записями, карточки в ряду (S143, S144);
                // «Локинг» стоит на второй странице (пять стилей на странице, редакция 3)
                preGame.TurnStylesPage(1);
                shell.UpdateLayout();
                // в наборе регрессии у «Локинг» три базовые связки, «Полных» нет: вкладки «Базовые 3»
                // и «Продвинутые 3», одна страница, листания нет (S144)
                var lockStyleButton = FindButtonByText(preGame.GestureRoot!, "Локинг");
                Assert(lockStyleButton != null, "кнопка «Локинг» найдена на экране стиля",
                    "screen=" + preGame.CurrentScreen);
                lockStyleButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Records && preGame.HeaderText == "Записи: Локинг"
                        && TabSelected("Базовые 3") && preGame.CardTitles.Count == 3
                        && preGame.PageNextButton == null && preGame.PagePrevButton == null,
                    "«Локинг» открывает записи: вкладка «Базовые 3», три карточки, одной странице листания нет",
                    "screen=" + preGame.CurrentScreen + ", header=" + preGame.HeaderText
                    + ", базовые=" + TabSelected("Базовые 3").ToString(inv)
                    + ", карточек=" + preGame.CardTitles.Count.ToString(inv));
                AssertScreenFits("записи");

                // карточка записи (S145, T109lc): связка 5 набора регрессии; два ряда целей,
                // сведения в строке состояния, «Назад» стала шапкой «‹ Записи»
                var comboCard = FindCardByTitle(preGame.Root, "Связка 5");
                Assert(comboCard != null, "карточка «Связка 5» найдена на «Записях»",
                    "карточек=" + preGame.CardTitles.Count.ToString(inv));
                var firstTakeOfCombo5 = preGame.RecordOfType(5);
                (Gesture.GetAction(comboCard!) as Action)?.Invoke(); // тот же путь, что клик мышью и жест
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Record && cardSeq == (firstTakeOfCombo5?.Seq ?? string.Empty),
                    "карточка «Связка 5» открыта с записи первого исполнения",
                    "screen=" + preGame.CurrentScreen + ", cardSeq=" + cardSeq);
                AssertScreenFits("карточка записи");
                Say("шаг=карточка-состояние текст=" + preGame.RecordStatusText
                    + " исполнений=" + preGame.TakesCount.ToString(inv));
                Assert(preGame.RecordStatusText.Contains("Связка 5") && preGame.RecordStatusText.Contains("Сложность"),
                    "строка состояния карточки называет запись и сложность",
                    "текст=" + preGame.RecordStatusText);
                Assert(FindButtonByText(preGame.GestureRoot!, "Ракурс ›") != null
                        && FindButtonByText(preGame.GestureRoot!, "Старт") != null
                        && FindButtonByText(preGame.GestureRoot!, "0,5×") != null,
                    "ряд 1 несёт ступени скорости и «Ракурс ›», «Старт» на карточке",
                    "screen=" + preGame.CurrentScreen);
                Assert((preGame.TakesCount > 1) == (preGame.TakePrevButton != null && preGame.TakeNextButton != null)
                        && preGame.PlayersOneButton != null && preGame.PlayersOneButton.Visibility == Visibility.Collapsed
                        && preGame.PlayersTwoButton != null && preGame.PlayersTwoButton.Visibility == Visibility.Collapsed,
                    "кнопки исполнений только при больше одного исполнения, «Один»/«Вдвоём» вне duo скрыты",
                    "исполнений=" + preGame.TakesCount.ToString(inv)
                    + ", ‹=" + (preGame.TakePrevButton != null).ToString(inv)
                    + ", ›=" + (preGame.TakeNextButton != null).ToString(inv)
                    + ", один=" + (preGame.PlayersOneButton?.Visibility.ToString() ?? "нет")
                    + ", двое=" + (preGame.PlayersTwoButton?.Visibility.ToString() ?? "нет"));
                var cardBackButton = FindButtonByText(preGame.GestureRoot!, "‹ Записи");
                Assert(cardBackButton != null, "«‹ Записи» шапки найдена на карточке", "screen=" + preGame.CurrentScreen);
                cardBackButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Records, "«‹ Записи» ведёт к записям стиля",
                    "screen=" + preGame.CurrentScreen);

                // «‹ Стили» шапки ведёт к стилю, «‹ Главное» шапки ведёт в главное меню (S142)
                var headerStylesButton = FindButtonByText(preGame.GestureRoot!, "‹ Стили");
                Assert(headerStylesButton != null, "«‹ Стили» шапки найдена на «Записях»", "screen=" + preGame.CurrentScreen);
                headerStylesButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Styles, "«‹ Стили» шапки ведёт к стилю",
                    "screen=" + preGame.CurrentScreen);
                var headerMenuButton = FindButtonByText(preGame.GestureRoot!, "‹ Главное");
                Assert(headerMenuButton != null, "«‹ Главное» шапки найдена на «Стиле»", "screen=" + preGame.CurrentScreen);
                headerMenuButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "«‹ Главное» шапки ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);

                // «нет» головой: записи → стиль → главное меню (S142)
                preGame.SetGenre("LO");
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Records,
                    "записи «Локинг» открыты для проверки покачивания", "screen=" + preGame.CurrentScreen);
                OnGestureShake();
                Assert(preGame.CurrentScreen == PreGameScreen.Styles, "покачивание на «Записях» ведёт к «Стилю»",
                    "screen=" + preGame.CurrentScreen);
                OnGestureShake();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "покачивание на «Стиле» ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);

                // «Кто играет» и «Профиль» (S147, T109ld): карточки игроков, текущий отмечен,
                // выбор открывает «Профиль», «Танцевать» делает игрока текущим и открывает меню
                OpenProfiles();
                AssertScreenFits("кто играет");
                Assert(preGame.ProfileCardNames.Count == profiles.Profiles.Count,
                    "карточки игроков показаны все", "карточек=" + preGame.ProfileCardNames.Count.ToString(inv)
                    + ", профилей=" + profiles.Profiles.Count.ToString(inv));
                Assert(preGame.MarkedProfileCard == profiles.Current?.Name,
                    "текущий игрок отмечен", "отмечен=" + (preGame.MarkedProfileCard ?? "нет")
                    + ", текущий=" + (profiles.Current?.Name ?? "нет"));
                var anyaCard = preGame.ProfileCardButton("Аня");
                Assert(anyaCard != null, "карточка «Аня» найдена на «Кто играет»",
                    "screen=" + preGame.CurrentScreen);
                (Gesture.GetAction(anyaCard!) as Action)?.Invoke(); // тот же путь, что клик мышью и жест
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Profile && preGame.ProfileStatusText.Contains("Аня"),
                    "выбор карточки открывает «Профиль» со сводкой игрока",
                    "screen=" + preGame.CurrentScreen + ", сводка=" + preGame.ProfileStatusText);
                AssertScreenFits("профиль");
                var danceTile = FindButtonByText(preGame.GestureRoot!, "Танцевать");
                Assert(danceTile != null, "кнопка «Танцевать» на «Профиле» найдена",
                    "screen=" + preGame.CurrentScreen);
                danceTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(profiles.Current != null && profiles.Current.Name == "Аня"
                        && preGame.CurrentScreen == PreGameScreen.Menu,
                    "«Танцевать» делает игрока текущим и открывает главное меню",
                    "current=" + (profiles.Current?.Name ?? "нет") + ", screen=" + preGame.CurrentScreen);

                // 1g: жесты на экране стиля (trial-gesture-menu, редакция 2, S73-S75, S95): ореолы всех
                // целей показаны, курсор идёт строго за рукой, цель выбирается по ореолу; 2 секунды
                // курсора на цели не нажимают её, кивок нажимает по переднему фронту сигнала, отдельный
                // кивок через секунду нажимает ту же цель снова (листание); опущенная рука прячет курсор.
                // Все цели теперь в сетке: Fits истинно, у каждой цели своя зона (S141, T109lb)
                preGame.Show(PreGameScreen.Styles);
                preGame.TurnStylesPage(1); // «Локинг» на второй странице (пять стилей на странице, редакция 3)
                shell.UpdateLayout();
                var locButton = FindButtonByText(preGame.GestureRoot!, "Локинг");
                Assert(locButton != null, "кнопка «Локинг» найдена для жеста", "screen=" + preGame.CurrentScreen);
                var gestureActivations = new List<FrameworkElement>();
                gestures.Activated += element => gestureActivations.Add(element); // счёт нажатий кивком (1g, 3, 5)

                // 1g-без-сцены (specs/player/trial-scene.md, S115, T109u): сцены нет и демо-подмены нет —
                // Step не вызывается, курсор не показывается, отладочная строка знает причину.
                // Экран стиля уже показан выше; повторный Show пересобирает цели и отвязывает
                // найденную «Локинг» от дерева (T109li: после него ZoneAim давал точку (0;0), а
                // GestureAimAt бросал «элемент Visual не является предком»)
                gestureSceneSuppressed = true;
                gestures.Reset();
                var noSceneSteps = gestures.StepCount;
                DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 6);
                Assert(gestures.StepCount > noSceneSteps && !gestures.CursorVisible && !gestures.HasTarget,
                    "без сцены курсор жеста не показывается, а Step считает кивок и покачивание (S115, T110b)",
                    "StepCount+" + (gestures.StepCount - noSceneSteps).ToString(inv)
                    + ", cursor=" + gestures.CursorVisible + ", target=" + gestures.HasTarget);
                Assert(status.Text == GestureSceneMissingText, "без сцены отладочная строка называет причину",
                    "status=" + status.Text);
                gestureSceneSuppressed = false;

                var libTargets = CollectGestureTargets(preGame.GestureRoot!);
                var aimPoint = ZoneAim(libTargets, locButton!, "жесты-стиль");
                var aimPointing = GesturePointAt(aimPoint.X, aimPoint.Y);
                DriveGestures(aimPointing, 10);
                var visibleHalos = gestureOverlay.Root.Children.OfType<System.Windows.Shapes.Rectangle>()
                    .Count(rectangle => rectangle.Visibility == Visibility.Visible);
                Assert(visibleHalos == libTargets.Count && gestures.HaloBounds.Count == libTargets.Count,
                    "на стиле показаны ореолы всех целей",
                    "прямоугольников=" + visibleHalos.ToString(inv)
                    + ", целей=" + libTargets.Count.ToString(inv)
                    + ", зон=" + gestures.HaloBounds.Count.ToString(inv)
                    + ", курсор=" + gestures.CursorVisible);
                Assert(ReferenceEquals(gestures.ActiveElement, locButton) && gestures.HasTarget,
                    "наведение выбирает «Локинг» по его ореолу",
                    "hasTarget=" + gestures.HasTarget
                    + ", курсор=" + gestures.CursorVisible
                    + ", x=" + gestures.CursorX.ToString("0.0", inv)
                    + ", y=" + gestures.CursorY.ToString("0.0", inv));
                var cursorFromAim = Math.Sqrt(Math.Pow(gestures.CursorX - aimPoint.X, 2.0) + Math.Pow(gestures.CursorY - aimPoint.Y, 2.0));
                Assert(cursorFromAim <= 3.0, "курсор стоит под рукой, а не в центре кнопки",
                    "от-точки-наведения=" + cursorFromAim.ToString("0.0", inv));

                // 1g-луч (specs/player/trial-scene.md, S115, T109u): с демо-сценой курсор идёт по лучу
                // руки. Спокойный курсор (T110h, T110h3: One Euro 0,3 Гц, заморозка 0,3 градуса)
                // сходится к новой цели не мгновенно, поэтому проверка разделена на две: геометрия
                // «луч → пиксели окна» — первый кадр наведения выдаёт сырой луч, равный поданному,
                // и установившийся спокойный курсор — с допуском в градусах.
                const double FirstFrameTolerancePx = 3.0; // первый кадр: луч ещё сырой
                const double CalmCursorTolerancePx = 41.0; // 1,0 градус при 41 пикселе на градус
                const double PxPerDegree = 41.0;
                var locBounds = locButton!.TransformToAncestor(shell).TransformBounds(new Rect(locButton.RenderSize));
                var locCenter = GestureAimAt(locButton!);
                var locPointing = GesturePointAt(locCenter.X, locCenter.Y);
                // Перед наведением — стойка с опущенными руками дольше HoldOffSec (0,4 с): трекер
                // теряет указывающую руку и сбрасывает ступени успокоения (T110h3), поэтому первый
                // кадр нового наведения выдаёт сырой луч, равный поданному.
                DriveGestures(GestureDemo.Stance(), 15); // 0,5 с: дольше HoldOffSec 0,4 с
                gestureDemoPose = locPointing;
                var firstFrameFromCenter = -1.0;
                var stopFromCenter = -1.0;
                var cursorArrivedTick = -1;
                for (var tick = 0; tick < 90 && cursorArrivedTick < 0; tick++) // 90 тиков по 1/30 с = 3 с
                {
                    UpdateGestures();
                    if (!gestures.CursorVisible)
                    {
                        continue;
                    }

                    var fromCenter = Math.Sqrt(Math.Pow(gestures.CursorX - locCenter.X, 2.0)
                        + Math.Pow(gestures.CursorY - locCenter.Y, 2.0));
                    if (firstFrameFromCenter < 0.0)
                    {
                        firstFrameFromCenter = fromCenter; // первый видимый кадр: луч ещё сырой
                    }

                    stopFromCenter = fromCenter;
                    if (fromCenter <= CalmCursorTolerancePx)
                    {
                        cursorArrivedTick = tick;
                    }
                }

                gestureDemoPose = null;
                var cursorArrivedSec = cursorArrivedTick < 0 ? -1.0 : (cursorArrivedTick + 1) / 30.0;
                Assert(gestures.CursorVisible && firstFrameFromCenter >= 0.0
                        && firstFrameFromCenter <= FirstFrameTolerancePx,
                    "наведение на «Локинг» по лучу: первый кадр даёт курсор в её центре с погрешностью не больше 3 пикселей",
                    "от-центра=" + (firstFrameFromCenter < 0.0
                        ? "нет"
                        : firstFrameFromCenter.ToString("0.0", inv))
                    + ", курсор=" + gestures.CursorVisible
                    + ", центр=" + locCenter.X.ToString("0.0", inv) + "x" + locCenter.Y.ToString("0.0", inv));
                Assert(gestures.CursorVisible && stopFromCenter >= 0.0 && stopFromCenter <= CalmCursorTolerancePx
                        && locBounds.Contains(gestures.CursorX, gestures.CursorY),
                    "наведение на «Локинг» по лучу: спокойный курсор останавливается не дальше 1,0 градуса (41 пиксель) от центра кнопки и внутри кнопки",
                    "от-центра=" + (stopFromCenter < 0.0
                        ? "нет"
                        : stopFromCenter.ToString("0.0", inv) + " пикселя ("
                            + (stopFromCenter / PxPerDegree).ToString("0.00", inv) + " градуса)")
                    + ", дошёл-за=" + (cursorArrivedSec < 0.0
                        ? "нет"
                        : cursorArrivedSec.ToString("0.00", inv) + " с")
                    + ", кнопка=" + locBounds.Left.ToString("0", inv) + "x" + locBounds.Top.ToString("0", inv)
                        + " " + locBounds.Width.ToString("0", inv) + "x" + locBounds.Height.ToString("0", inv)
                    + ", курсор=" + gestures.CursorVisible);

                DriveGestures(aimPointing, 60); // две секунды курсора на цели
                Assert(gestureActivations.Count == 0 && preGame.CurrentScreen == PreGameScreen.Styles,
                    "курсор держится на кнопке 2 секунды: кнопка не нажата",
                    "нажатий=" + gestureActivations.Count.ToString(inv) + ", screen=" + preGame.CurrentScreen);
                DriveGestures(WithHeadShift(aimPointing, 0.0, -0.10), 3); // поза кивка три кадра подряд
                Assert(gestureActivations.Count == 1 && ReferenceEquals(gestureActivations[0], locButton)
                        && preGame.CurrentScreen == PreGameScreen.Records && preGame.CurrentGenre == "LO",
                    "один кивок при выбранном ореоле нажимает цель один раз: открыт выбранный стиль",
                    "нажатий=" + gestureActivations.Count.ToString(inv) + ", screen=" + preGame.CurrentScreen
                    + ", genre=" + preGame.CurrentGenre);

                // второй кивок на той же цели через секунду: «‹ Стили» возвращает, кнопка пересоздана
                var backStylesButton = FindButtonByText(preGame.GestureRoot!, "‹ Стили");
                Assert(backStylesButton != null, "«‹ Стили» шапки найдена для возврата", "screen=" + preGame.CurrentScreen);
                backStylesButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Styles, "«‹ Стили» вернула на экран стиля",
                    "screen=" + preGame.CurrentScreen);
                preGame.TurnStylesPage(1); // «Локинг» на второй странице (редакция 3)
                shell.UpdateLayout();
                var sameStyleButton = FindButtonByText(preGame.GestureRoot!, "Локинг");
                Assert(sameStyleButton != null, "нажатая цель найдена на стиле после пересборки", "кнопка=Локинг");
                DriveGestures(aimPointing, 30); // секунда на той же цели: пауза трекера прошла, курсор не выходил из ореола
                DriveGestures(WithHeadShift(aimPointing, 0.0, -0.10), 3);
                Assert(gestureActivations.Count == 2 && ReferenceEquals(gestureActivations[1], sameStyleButton)
                        && preGame.CurrentScreen == PreGameScreen.Records,
                    "второй кивок на той же цели через секунду нажимает её снова",
                    "нажатий=" + gestureActivations.Count.ToString(inv) + ", screen=" + preGame.CurrentScreen);

                // листание стилей кивком по кнопкам «‹»/«›» заменено листанием у края (S149,
                // редакция 3): шаги — в блоке 1new выше. Сброс на первую страницу для остальных шагов.
                preGame.Show(PreGameScreen.Styles);
                shell.UpdateLayout();

                // 1g-вне-ореолов: точка вне всех зон: выбранного элемента нет, кивок ничего не нажимает (S75)
                var targetsAfterPaging = CollectGestureTargets(preGame.GestureRoot!);
                var builtZones = BuildScreenZones(targetsAfterPaging); // полоса — BuildStrip (T110y1)
                var freeX = -1.0;
                var freeY = -1.0;
                for (var gy = 20.0; gy < shell.ActualHeight && freeX < 0.0; gy += 40.0)
                {
                    for (var gx = 20.0; gx < shell.ActualWidth && freeX < 0.0; gx += 40.0)
                    {
                        if (GestureTargetsMath.Pick(builtZones, gx, gy) < 0)
                        {
                            freeX = gx;
                            freeY = gy;
                        }
                    }
                }

                Assert(freeX >= 0.0, "вне ореолов есть точка для проверки кивка без выбора",
                    "окно=" + shell.ActualWidth.ToString("0", inv) + "x" + shell.ActualHeight.ToString("0", inv));
                var freePointing = GesturePointAt(freeX, freeY);
                DriveGestures(freePointing, 10);
                Assert(gestures.CursorVisible && !gestures.HasTarget,
                    "курсор вне ореолов: выбранного элемента нет", "hasTarget=" + gestures.HasTarget);
                var activationsBeforeFreeNod = gestureActivations.Count;
                DriveGestures(WithHeadShift(freePointing, 0.0, -0.10), 1);
                Assert(gestureActivations.Count == activationsBeforeFreeNod
                        && preGame.CurrentScreen == PreGameScreen.Styles,
                    "кивок без выбранного элемента ничего не нажимает",
                    "нажатий=" + gestureActivations.Count.ToString(inv)
                    + ", было=" + activationsBeforeFreeNod.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen);

                preGame.SetGenre("LO"); // записи «Локинг» для шагов голоса и карточки (S143)
                shell.UpdateLayout();
                DriveGestures(GestureDemo.Stance(), 20);
                Assert(!gestures.CursorVisible && !gestures.HasTarget, "опущенная рука прячет курсор",
                    "cursor=" + gestures.CursorVisible + ", target=" + gestures.HasTarget);

                // 1g-обучение: четыре шага подряд жестами демо-человека (trial-gesture-menu S80, S82,
                // редакция 3, S137-S138): Point, Nod, Shake, Stop; на каждом шаге учебный курсор
                // (на Point и Nod) и текст своего шага; после обучения профиль помнит, что оно
                // пройдено, отметка записана, открыто главное меню
                Assert(profiles.Current != null && profiles.Current.TutorialDoneUtc == null, "до обучения оно не пройдено",
                    "profile=" + (profiles.Current != null ? profiles.Current.Name : "нет"));
                OpenTutorial();
                Assert(preGame.CurrentScreen == PreGameScreen.Tutorial && preGame.CurrentTutorialStep == TutorialStep.Point,
                    "обучение открыто с шага наведения", "screen=" + preGame.CurrentScreen + ", step=" + preGame.CurrentTutorialStep);
                AssertScreenFits("обучение");
                Assert(preGame.HeaderText == "Обучение", "шапка обучения называет экран", "header=" + preGame.HeaderText);
                Assert(preGame.TutorialCursorVisibility == Visibility.Visible
                        && preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Point),
                    "шаг наведения: учебный курсор показан и текст своего шага",
                    "курсор=" + preGame.TutorialCursorVisibility + ", заголовок=" + preGame.TutorialTitleText);
                for (var i = 0; i < 40; i++)
                {
                    DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 1); // рука поднята: курсор показан дольше секунды
                    StepTutorial(1.0 / 30.0);
                }

                Assert(preGame.CurrentTutorialStep == TutorialStep.Nod, "наведение засчитано: открыт шаг кивка",
                    "step=" + preGame.CurrentTutorialStep);
                Assert(preGame.TutorialCursorVisibility == Visibility.Visible
                        && preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Nod),
                    "шаг кивка: учебный курсор показан и текст своего шага",
                    "курсор=" + preGame.TutorialCursorVisibility + ", заголовок=" + preGame.TutorialTitleText);
                shell.UpdateLayout();
                // учебная кнопка — цель жеста ряда 2 (раскладка «Обучение», T109ze): найдена в корне
                // жестов и стоит в полосе ряда 2 (0,62-0,87 высоты окна)
                var practiceRowButton = FindButtonByText(preGame.GestureRoot!, "Нажмите жестом");
                Assert(practiceRowButton != null && ReferenceEquals(practiceRowButton, preGame.TutorialPracticeButton),
                    "учебная кнопка «Нажмите жестом» найдена в корне жестов",
                    "кнопка=" + (practiceRowButton != null ? "есть" : "нет"));
                var practiceRowBounds = practiceRowButton!.TransformToAncestor(shell)
                    .TransformBounds(new Rect(practiceRowButton.RenderSize));
                var practiceRowCenterY = (practiceRowBounds.Top + practiceRowBounds.Bottom) / 2.0;
                Assert(practiceRowCenterY >= 0.62 * shell.ActualHeight && practiceRowCenterY <= 0.87 * shell.ActualHeight,
                    "учебная кнопка «Нажмите жестом» стоит в ряду 2",
                    "центр=" + practiceRowCenterY.ToString("0", inv)
                    + ", полоса=" + (0.62 * shell.ActualHeight).ToString("0", inv) + "-"
                    + (0.87 * shell.ActualHeight).ToString("0", inv));
                var practiceAim = GestureAimAt(preGame.TutorialPracticeButton);
                var practicePointing = GesturePointAt(practiceAim.X, practiceAim.Y);
                DriveGestures(practicePointing, 12); // после смены шага курсор появляется заново на учебной кнопке
                Say("шаг=обучение-кивок курсор=" + gestures.CursorVisible + ", цель=" + gestures.HasTarget
                    + ", кнопка=" + (ReferenceEquals(gestures.ActiveElement, preGame.TutorialPracticeButton) ? "учебная" : "другая"));
                DriveGestures(WithHeadShift(practicePointing, 0.0, -0.10), 1); // кивок одним тиком: голова сразу возвращена
                Assert(preGame.CurrentTutorialStep == TutorialStep.Shake, "кивок на учебной кнопке засчитан: открыт шаг покачивания",
                    "step=" + preGame.CurrentTutorialStep);
                Assert(preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Shake),
                    "шаг покачивания: текст своего шага", "заголовок=" + preGame.TutorialTitleText);
                DriveGestures(GestureDemo.Stance(), 3);
                DriveGestures(GestureDemo.Shake(0.10), 5);
                DriveGestures(GestureDemo.Shake(-0.10), 15);
                Assert(preGame.CurrentTutorialStep == TutorialStep.Stop, "покачивание засчитано: открыт шаг остановки танца",
                    "step=" + preGame.CurrentTutorialStep);
                Assert(preGame.TutorialCursorVisibility == Visibility.Collapsed
                        && preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Stop)
                        && preGame.TutorialHoldText == "Держите 4 секунды"
                        && preGame.TutorialHoldVisibility == Visibility.Visible,
                    "шаг остановки: наставник в позе, счёт времени «Держите 4 секунды», курсора нет",
                    "курсор=" + preGame.TutorialCursorVisibility + ", заголовок=" + preGame.TutorialTitleText
                    + ", счёт=" + preGame.TutorialHoldText + ", виден=" + preGame.TutorialHoldVisibility);
                AssertScreenFits("обучение-остановка");

                // четвёртый шаг (S137, T109ze): в трекер обучения подаётся StopPoseDemo.Pose();
                // HoldSec по умолчанию StopPoseParams.HoldSec (4 секунды, как в танце — T109zg):
                // шаг засчитан, обучение пройдено
                tutorialDemoFrame = StopPoseDemo.Pose();
                for (var i = 0; i < 150 && preGame.CurrentScreen == PreGameScreen.Tutorial; i++)
                {
                    StepTutorial(1.0 / 30.0); // 150 тиков по 1/30 с: 5 с удержания против 4 нужных
                }

                tutorialDemoFrame = null;
                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "поза остановки держится четыре секунды: обучение пройдено, открыто главное меню",
                    "screen=" + preGame.CurrentScreen);
                Assert(profiles.Current != null && profiles.Current.TutorialDoneUtc != null, "после обучения профиль помнит, что оно пройдено",
                    "profile=" + (profiles.Current != null ? profiles.Current.Name : "нет"));
                Say("шаг=обучение-остановка экран=" + preGame.CurrentScreen);

                var savedProfiles = ProfileStore.Load(profilesPath);
                Assert(savedProfiles.Current != null && savedProfiles.Current.TutorialDoneUtc != null,
                    "отметка обучения записана в хранилище", "path=" + profilesPath);

                // «Пропустить» отмечает обучение; выход иначе обучение не отмечает (S80)
                SelectProfile(profiles.Profiles.First(p => p.Name == "Аня").Id);
                OpenTutorial();
                var skipButton = FindButtonByText(preGame.GestureRoot!, "Пропустить");
                Assert(skipButton != null, "кнопка «Пропустить» найдена", "screen=" + preGame.CurrentScreen);
                skipButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Menu && profiles.Current != null
                    && profiles.Current.Name == "Аня" && profiles.Current.TutorialDoneUtc != null,
                    "«Пропустить» отмечает обучение и открывает главное меню",
                    "screen=" + preGame.CurrentScreen + ", profile=" + (profiles.Current != null ? profiles.Current.Name : "нет"));

                SelectProfile(profiles.Profiles.First(p => p.Name == "Гость").Id);
                OpenTutorial();
                BackToLibrary(); // уход из обучения без «Пропустить»
                StepTutorial(1.0 / 30.0);
                Assert(preGame.CurrentScreen == PreGameScreen.Menu && profiles.Current != null
                    && profiles.Current.Name == "Гость" && profiles.Current.TutorialDoneUtc == null,
                    "выход из обучения иначе обучение не отмечает",
                    "screen=" + preGame.CurrentScreen + ", profile=" + (profiles.Current != null ? profiles.Current.Name : "нет"));

                // 1g-голос: основная фраза «связка пять» из звуковой фикстуры, без микрофона, открывает карточку
                // записи выбранного стиля со связкой 5 (trial-labels T87, T82); имя файла — из manifest.json.
                // Голос слушает на «Записях», поэтому перед фикстурой открываются записи «Локинг».
                // Нет модели, фикстуры или записи в манифесте: шаг пропущен
                preGame.SetGenre("LO");
                var voiceFixture = VoiceFixturePath("связка пять");
                if (voice.ModelPresent && voiceFixture != null && File.Exists(voiceFixture))
                {
                    var pcm = ReadWavPcm16(voiceFixture);
                    voice.FeedFixture(pcm, pcm.Length); // команда придёт в поток окна через очередь диспетчера
                    var heard = await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(3));
                    Assert(heard && cardSeq == opts.Seq,
                        "фраза «связка пять» открывает карточку записи связки 5",
                        "screen=" + preGame.CurrentScreen + ", cardSeq=" + cardSeq + ", genre=" + preGame.CurrentGenre);
                }
                else
                {
                    Say("шаг=голос пропущен: нет модели или фикстуры (" + (voiceFixture ?? "нет в манифесте") + ")");
                }

                // 1g-скорость: голос меняет скорость на карточке записи (S92, T93): «быстрее» 1.5 с
                // подсвеченной кнопкой 1.5×, «медленнее» 1.0, ещё «медленнее» 0.5, «обычная скорость» 1.0.
                // Нет модели или фикстур: шаг пропущен; карточку открывает сценарий (S145, T109lc)
                if (preGame.CurrentScreen != PreGameScreen.Record)
                {
                    OpenRecord(opts.Seq);
                    shell.UpdateLayout();
                }

                var fasterFixture = VoiceFixturePath("быстрее");
                var slowerFixture = VoiceFixturePath("медленнее");
                var normalFixture = VoiceFixturePath("обычная скорость");
                if (voice.ModelPresent && preGame.CurrentScreen == PreGameScreen.Record
                    && fasterFixture != null && File.Exists(fasterFixture)
                    && slowerFixture != null && File.Exists(slowerFixture)
                    && normalFixture != null && File.Exists(normalFixture))
                {
                    var faster = ReadWavPcm16(fasterFixture);
                    voice.FeedFixture(faster, faster.Length);
                    var spedUp = await WaitFor(() => Math.Abs(speedFactor - 1.5) <= 0.01, TimeSpan.FromSeconds(3));
                    shell.UpdateLayout();
                    var upButton = FindButtonByText(preGame.GestureRoot!, "1,5×");
                    Assert(spedUp && upButton != null
                            && upButton.Background is SolidColorBrush upBg && upBg.Color == GameStyle.AccentColor,
                        "«быстрее» даёт скорость 1.5 и подсвечивает 1.5×",
                        "speedFactor=" + speedFactor.ToString("0.0", inv)
                        + ", кнопка=" + (upButton == null
                            ? "нет"
                            : upButton.Background is SolidColorBrush b ? b.Color.ToString() : "не акцент"));

                    var slower = ReadWavPcm16(slowerFixture);
                    voice.FeedFixture(slower, slower.Length);
                    var slowedToNormal = await WaitFor(() => Math.Abs(speedFactor - 1.0) <= 0.01, TimeSpan.FromSeconds(3));
                    Assert(slowedToNormal, "«медленнее» даёт 1.0", "speedFactor=" + speedFactor.ToString("0.0", inv));

                    voice.FeedFixture(slower, slower.Length);
                    var slowedToHalf = await WaitFor(() => Math.Abs(speedFactor - 0.5) <= 0.01, TimeSpan.FromSeconds(3));
                    Assert(slowedToHalf, "ещё «медленнее» даёт 0.5", "speedFactor=" + speedFactor.ToString("0.0", inv));

                    var normal = ReadWavPcm16(normalFixture);
                    voice.FeedFixture(normal, normal.Length);
                    var backToNormal = await WaitFor(() => Math.Abs(speedFactor - 1.0) <= 0.01, TimeSpan.FromSeconds(3));
                    Assert(backToNormal, "«обычная скорость» возвращает 1.0", "speedFactor=" + speedFactor.ToString("0.0", inv));
                }
                else
                {
                    Say("шаг=скорость-голосом пропущен: нет модели, фикстур или карточки записи");
                }

                // 1g-ракурс: карточка записи и экран «Ракурс» (S145, S146, T109lc; соответствие
                // голоса T108e): строка состояния показывает положение, «Ракурс ›» открывает экран
                // положений (девять кнопок или меньше, только положения с файлом, выбранное
                // подсвечено), выбор закрывает экран и запоминает ракурс, «нет» головой ведёт на
                // карточку, голос «ракурс сзади» ставит положение 5 (спина), «ракурс спереди» —
                // 1 (лицо), «Старт» открывает файл камеры 1, повторная карточка помнит выбор.
                // Карточки нет (не открылась от «связка пять») — шаг пропущен; нет фикстур
                // «ракурс сзади»/«ракурс спереди» — пропущены голос и «Старт» после него, ракурс
                // остаётся на выбранном с экрана положении
                if (preGame.CurrentScreen == PreGameScreen.Record)
                {
                    string CardStatus() => preGame.RecordStatusText;
                    static string PositionButtonLabel(int position, CultureInfo labelInv) => position switch
                    {
                        1 => "1 Спереди",
                        3 => "3 Справа",
                        5 => "5 Сзади",
                        7 => "7 Слева",
                        _ => position.ToString("0", labelInv),
                    };

                    shell.UpdateLayout();
                    Say("шаг=ракурс статус=" + CardStatus());
                    Assert(CardStatus().Contains("Ракурс 1"),
                        "строка состояния карточки показывает умолчание 1 «актёр лицом в камеру»",
                        "текст=" + CardStatus());

                    // ряды карточки (S145): ступени скорости в ряду 1, «Старт» всегда в последней колонке
                    var speedStepButton = FindButtonByText(preGame.GestureRoot!, "1×");
                    Assert(speedStepButton != null && speedStepButton.Background is SolidColorBrush speedBrush
                            && speedBrush.Color == GameStyle.AccentColor,
                        "ступень «1×» ряда скорости подсвечена",
                        "кнопка=" + (speedStepButton == null ? "нет"
                            : speedStepButton.Background is SolidColorBrush b ? b.Color.ToString() : "не акцент"));

                    var cameraOpen = FindButtonByText(preGame.GestureRoot!, "Ракурс ›");
                    Assert(cameraOpen != null, "кнопка «Ракурс ›» найдена на карточке",
                        "screen=" + preGame.CurrentScreen);
                    cameraOpen!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.Camera && preGame.HeaderText == "Ракурс",
                        "«Ракурс ›» открывает экран положений",
                        "screen=" + preGame.CurrentScreen + ", header=" + preGame.HeaderText);
                    AssertScreenFits("экран ракурса");
                    Assert(preGame.CameraButtonCount <= 9
                            && preGame.CameraButtonCount == preGame.CameraPositions.Count,
                        "на «Ракурсе» показаны только положения с файлом, девять или меньше",
                        "кнопок=" + preGame.CameraButtonCount.ToString(inv)
                        + ", положений=" + preGame.CameraPositions.Count.ToString(inv));
                    var selectedCameraButton = FindButtonByText(preGame.GestureRoot!, "1 Спереди");
                    Assert(selectedCameraButton != null && selectedCameraButton.Background is SolidColorBrush selectedBrush
                            && selectedBrush.Color == GameStyle.AccentColor,
                        "на «Ракурсе» выбранное положение подсвечено",
                        "кнопка=" + (selectedCameraButton == null ? "нет"
                            : selectedCameraButton.Background is SolidColorBrush sb ? sb.Color.ToString() : "не акцент"));

                    // выбор закрывает экран и запоминает ракурс (S146): первое положение кроме
                    // выбранного (с файлом); его нет — возврат по покачиванию
                    var otherPosition = preGame.CameraPositions.FirstOrDefault(p => p != 1);
                    var otherButton = otherPosition > 0
                        ? FindButtonByText(preGame.GestureRoot!, PositionButtonLabel(otherPosition, inv))
                        : null;
                    if (otherButton != null)
                    {
                        otherButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        shell.UpdateLayout();
                        Assert(preGame.CurrentScreen == PreGameScreen.Record
                                && viewCamera == "c" + otherPosition.ToString("00", inv)
                                && CardStatus().Contains("Ракурс " + otherPosition.ToString("0", inv)),
                            "выбор положения закрывает экран «Ракурс» и запоминает ракурс",
                            "screen=" + preGame.CurrentScreen + ", camera=" + viewCamera
                            + ", статус=" + CardStatus());

                        // «нет» головой с «Ракурса» ведёт на карточку записи (S146)
                        cameraOpen = FindButtonByText(preGame.GestureRoot!, "Ракурс ›");
                        cameraOpen!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        Assert(preGame.CurrentScreen == PreGameScreen.Camera, "«Ракурс ›» снова открыла экран положений",
                            "screen=" + preGame.CurrentScreen);
                        OnGestureShake();
                        Assert(preGame.CurrentScreen == PreGameScreen.Record,
                            "покачивание с «Ракурса» ведёт на карточку записи", "screen=" + preGame.CurrentScreen);
                    }
                    else
                    {
                        Say("шаг=ракурс-выбор пропущен: доступно только одно положение");
                        OnGestureShake();
                        Assert(preGame.CurrentScreen == PreGameScreen.Record,
                            "покачивание с «Ракурса» ведёт на карточку записи", "screen=" + preGame.CurrentScreen);
                    }

                    var viewBackFixture = VoiceFixturePath("ракурс сзади");
                    var viewFrontFixture = VoiceFixturePath("ракурс спереди");
                    if (voice.ModelPresent && viewBackFixture != null && File.Exists(viewBackFixture)
                        && viewFrontFixture != null && File.Exists(viewFrontFixture))
                    {
                        var viewBack = ReadWavPcm16(viewBackFixture);
                        voice.FeedFixture(viewBack, viewBack.Length);
                        var voicedBack = await WaitFor(() => CardStatus().Contains("Ракурс 5"), TimeSpan.FromSeconds(3));
                        Assert(voicedBack, "«ракурс сзади» голосом ставит положение 5 (спина)", "текст=" + CardStatus());

                        var viewFront = ReadWavPcm16(viewFrontFixture);
                        voice.FeedFixture(viewFront, viewFront.Length);
                        var voicedFront = await WaitFor(() => CardStatus().Contains("Ракурс 1"), TimeSpan.FromSeconds(3));
                        Assert(voicedFront, "«ракурс спереди» голосом ставит положение 1 (лицо)", "текст=" + CardStatus());

                        var viewStart = FindButtonByText(preGame.GestureRoot!, "Старт");
                        Assert(viewStart != null, "кнопка «Старт» найдена для проверки ракурса",
                            "screen=" + preGame.CurrentScreen);
                        viewStart!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        HandlePreviewOffer("старт-ракурс"); // первый «Старт» запуска открывает предложение показа (S106, T109o2)
                        var viewOpened = await WaitFor(() => mediaOk && videoOk, TimeSpan.FromSeconds(6));
                        Assert(viewOpened && stage == Stage.Play, "«Старт» с карточки открывает игру после выбора ракурса",
                            "opened=" + viewOpened + ", stage=" + stage);
                        Say("шаг=старт-ракурс camera=" + currentCamera
                            + " файл=" + Path.GetFileName(currentVideoFile ?? string.Empty)
                            + " подпись=" + ((TextBlock)game.CameraTextElement).Text);
                        Assert(currentCamera == "c01", "открыта камера положения 1", "camera=" + (currentCamera ?? "нет"));
                        Assert(((TextBlock)game.CameraTextElement).Text == "Ракурс 1",
                            "подпись ракурса на игровом экране — положение 1",
                            "текст=" + ((TextBlock)game.CameraTextElement).Text);
                        Assert(currentVideoFile != null && currentVideoFile.Contains("c01"),
                            "открыт файл видео камеры 1", "файл=" + Path.GetFileName(currentVideoFile ?? "нет"));

                        BackToLibrary();
                        OpenRecord(opts.Seq);
                        Assert(preGame.CurrentScreen == PreGameScreen.Record && CardStatus().Contains("Ракурс 1"),
                            "повторная карточка записи помнит выбранное положение",
                            "screen=" + preGame.CurrentScreen + ", текст=" + CardStatus());

                        // «ракурс спереди» вернул ракурс к умолчанию 1 «актёр лицом в камеру» (T109b):
                        // дальнейшие шаги грузят файл камеры 1, как до выбора ракурса
                        Assert(CardStatus().Contains("Ракурс 1"), "ракурс на положении по умолчанию после выбора голосом",
                            "текст=" + CardStatus());
                    }
                    else
                    {
                        Say("шаг=ракурс-голосом пропущен: нет модели или фикстуры");
                    }
                }
                else
                {
                    Say("шаг=ракурс пропущен: нет карточки записи");
                }

                // 2: карточка записи запоминает seq
                var sessionBefore = session;
                OpenRecord(opts.Seq);
                Say("шаг=карточка cardSeq=" + cardSeq);
                Assert(cardSeq == opts.Seq, "карточка запомнила запись", "cardSeq=" + cardSeq + ", seq=" + opts.Seq);

                // 2b: покачивание головой на карточке записи: к записям стиля (S145, trial-gesture-menu S76)
                DriveGestures(GestureDemo.Stance(), 3);
                DriveGestures(GestureDemo.Shake(0.10), 5);
                DriveGestures(GestureDemo.Shake(-0.10), 15);
                Assert(preGame.CurrentScreen == PreGameScreen.Records,
                    "покачивание на карточке записи возвращает к записям стиля", "screen=" + preGame.CurrentScreen);

                OpenRecord(opts.Seq);
                Assert(preGame.CurrentScreen == PreGameScreen.Record && cardSeq == opts.Seq, "карточка записи открыта снова",
                    "screen=" + preGame.CurrentScreen + ", cardSeq=" + cardSeq);

                // 3: кивок на «Старт» при выбранном ореоле нажимает кнопку: грузится запись и открывается
                // игровой экран (S75, редакция 2); без кивка наведение кнопку не нажимает
                shell.UpdateLayout();
                var startButton = FindButtonByText(preGame.GestureRoot!, "Старт");
                Assert(startButton != null, "кнопка «Старт» найдена для жеста", "screen=" + preGame.CurrentScreen);
                var startAimPoint = ZoneAim(CollectGestureTargets(preGame.GestureRoot!), startButton!, "жесты-карточка");
                var startPointing = GesturePointAt(startAimPoint.X, startAimPoint.Y);
                DriveGestures(startPointing, 10);
                gestureActivations.Clear();
                Assert(ReferenceEquals(gestures.ActiveElement, startButton) && gestures.HasTarget
                        && gestureActivations.Count == 0,
                    "наведение на «Старт» выбирает кнопку и не нажимает её",
                    "hasTarget=" + gestures.HasTarget + ", нажатий=" + gestureActivations.Count.ToString(inv));
                DriveGestures(WithHeadShift(startPointing, 0.0, -0.10), 3);
                previewOfferSeen |= HandlePreviewOffer("первый-старт"); // предложение показа у первого «Старта» запуска (S106, T109o2)
                Assert(previewOfferSeen, "первый «Старт» карточки открыл предложение показа",
                    "экран=" + preGame.CurrentScreen);
                Assert(stage == Stage.Play, "кивок на «Старт» открывает игровой экран",
                    "stage=" + stage + ", screen=" + preGame.CurrentScreen);
                var opened = await WaitFor(() => mediaOk && videoOk, TimeSpan.FromSeconds(6));
                Say("шаг=старт-из-карточки stage=" + stage + " mediaOk=" + mediaOk + " videoOk=" + videoOk
                    + " seq=" + opts.Seq + " track=" + Tr());
                Assert(opened, "видео открылось", "mediaOk=" + mediaOk + ", videoOk=" + videoOk);
                Assert(stage == Stage.Play, "ступень Play после «Старта»", "stage=" + stage);
                Assert(opts.Seq == cardSeq, "загружена запись карточки", "seq=" + opts.Seq + ", cardSeq=" + cardSeq);
                Assert(track != null, "эталон загружен", "track=" + Tr());
                Assert(playRoot.Visibility == Visibility.Visible, "игровой экран показан", "playRoot=" + playRoot.Visibility);
                Assert(preGame.Root.Visibility == Visibility.Collapsed, "экраны до трека скрыты", "Root=" + preGame.Root.Visibility);

                // 4: снимок игрового экрана с записью
                SavePng(RepoPath("data/preview/trial-regress-pregame.png"));

                // 4b: во время отсчёта попытки и трека жесты не читаются (S72)
                var playSteps = gestures.StepCount;
                DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 5);
                Assert(gestures.StepCount == playSteps, "во время отсчёта попытки и трека жесты не читаются",
                    "paused=" + paused + ", countdown=" + countdownRemaining + ", StepCount+" + (gestures.StepCount - playSteps).ToString(inv));

                // 5: на паузе удержание руки на «К трекам» ведёт назад к библиотеке (S72, S74-S75, T77), сенсор не перезапускается
                // отсчёт попытки закончился: на паузе жесты читаются (S72)
                await WaitFor(() => countdownRemaining <= 0, TimeSpan.FromSeconds(8));
                if (mediaOk && !paused)
                {
                    media.Pause();
                    paused = true;
                    UpdatePlayButton();
                }

                // 5b: на паузе команды скорости не действуют (S92): «быстрее» скорость не меняет,
                // остаётся 1.0; нет модели или фикстуры — шаг пропущен
                var pauseFaster = VoiceFixturePath("быстрее");
                if (voice.ModelPresent && pauseFaster != null && File.Exists(pauseFaster))
                {
                    var pcm = ReadWavPcm16(pauseFaster);
                    voice.FeedFixture(pcm, pcm.Length);
                    await Task.Delay(1500); // команда пришла бы через очередь диспетчера
                    Say("шаг=пауза-скорость speedFactor=" + speedFactor.ToString("0.0", inv));
                    Assert(Math.Abs(speedFactor - 1.0) <= 0.01, "на паузе «быстрее» скорость не меняет",
                        "speedFactor=" + speedFactor.ToString("0.0", inv));
                }
                else
                {
                    Say("шаг=пауза-скорость пропущен: нет модели или фикстуры");
                }

                // 5a: покачивание на паузе без открытого меню ракурса продолжает танец (S76, редакция 2)
                DriveGestures(GestureDemo.Stance(), 3);
                DriveGestures(GestureDemo.Shake(0.10), 5);
                DriveGestures(GestureDemo.Shake(-0.10), 15);
                Assert(!paused, "покачивание на паузе продолжает танец",
                    "paused=" + paused + ", countdown=" + countdownRemaining);
                if (mediaOk && !paused)
                {
                    media.Pause();
                    paused = true;
                    UpdatePlayButton();
                }

                // 5c: кивок на «К трекам» меню паузы при выбранном ореоле возвращает к экранам до
                // трека (S72, редакция 2; S103, S148 trial-layout-gesture.md): пауза клавишей
                // открывает меню паузы, его кнопки — цели жеста, полосы HUD целей не имеют
                shell.UpdateLayout();
                if (mediaOk && paused)
                {
                    TogglePlay(); // снять прямую паузу шага 5a: продолжение с места
                }

                await Task.Delay(200);
                SendKey(Key.Space); // пауза клавишей: меню паузы открыто (S103)
                await Task.Delay(300);
                Assert(paused && pauseMenuOpen, "меню паузы открыто для жеста",
                    "paused=" + paused + ", menu=" + pauseMenuOpen);
                var tracksButton = FindButtonByText(game.PauseMenuRoot!, "К трекам");
                Assert(tracksButton != null, "кнопка «К трекам» меню паузы найдена для жеста",
                    "paused=" + paused + ", countdown=" + countdownRemaining);
                var tracksAimPoint = ZoneAim(CollectPauseGestureTargets(), tracksButton!, "жесты-пауза");
                var tracksPointing = GesturePointAt(tracksAimPoint.X, tracksAimPoint.Y);
                DriveGestures(tracksPointing, 10);
                Assert(ReferenceEquals(gestures.ActiveElement, tracksButton) && gestures.HasTarget,
                    "на паузе наведение выбирает «К трекам»",
                    "target=" + gestures.HasTarget);
                DriveGestures(WithHeadShift(tracksPointing, 0.0, -0.10), 3);
                Assert(stage == Stage.PreGame, "кивок на «К трекам» возвращает к экранам до трека", "stage=" + stage);
                Say("шаг=к-трекам stage=" + stage + " paused=" + paused + " session=" + (ReferenceEquals(session, sessionBefore) ? "тот же" : "другой"));
                Assert(stage == Stage.PreGame, "возврат на ступень PreGame", "stage=" + stage);
                Assert(paused, "видео на паузе", "paused=" + paused);
                Assert(preGame.Root.Visibility == Visibility.Visible, "экраны до трека видны", "Root=" + preGame.Root.Visibility);
                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "«К трекам» открыло главное меню (S140)",
                    "screen=" + preGame.CurrentScreen);
                Assert(ReferenceEquals(session, sessionBefore), "сенсор не перезапускается",
                    "session=" + (ReferenceEquals(session, sessionBefore) ? "тот же" : "другой"));

                // 6: F4 — отладка с загруженной записью
                SetUiMode(UiMode.Debug);
                Say("шаг=отладка uiMode=" + uiMode + " playRoot=" + playRoot.Visibility + " track=" + Tr());
                Assert(uiMode == UiMode.Debug, "отладка включена", "uiMode=" + uiMode);
                Assert(playRoot.Visibility == Visibility.Visible, "игровой корень показан в отладке", "playRoot=" + playRoot.Visibility);
                Assert(preGame.Root.Visibility == Visibility.Collapsed, "экраны до трека скрыты в отладке", "Root=" + preGame.Root.Visibility);
                Assert(track != null, "запись осталась загруженной", "track=" + Tr());
                Assert(opts.Seq == cardSeq, "запись та же", "seq=" + opts.Seq + ", cardSeq=" + cardSeq);

                // 7: возврат в игру попадает на ту же ступень
                SetUiMode(UiMode.Game);
                Say("шаг=возврат-в-игру stage=" + stage + " Root=" + preGame.Root.Visibility);
                Assert(stage == Stage.PreGame, "возврат в игру на ступень PreGame", "stage=" + stage);
                Assert(preGame.Root.Visibility == Visibility.Visible, "экраны до трека видны", "Root=" + preGame.Root.Visibility);

                // 8: F11 переключает полный экран и обычное окно в обе стороны
                // (specs/player/trial-fullscreen.md, S2): стиль, изменение размера и состояние окна,
                // после второго F11 ширина содержимого как до переключения
                shell.UpdateLayout();
                var contentWidthBefore = shell.ActualWidth;
                SendKey(Key.F11);
                shell.UpdateLayout();
                Assert(WindowStyle == WindowStyle.None && ResizeMode == ResizeMode.NoResize
                        && WindowState == WindowState.Maximized,
                    "F11 включает полный экран",
                    "style=" + WindowStyle + ", resize=" + ResizeMode + ", state=" + WindowState);
                SendKey(Key.F11);
                shell.UpdateLayout();
                Assert(WindowStyle == WindowStyle.SingleBorderWindow && ResizeMode == ResizeMode.CanResize
                        && WindowState == WindowState.Normal && Math.Abs(shell.ActualWidth - contentWidthBefore) <= 1.0,
                    "повторный F11 возвращает обычное окно той же ширины",
                    "style=" + WindowStyle + ", resize=" + ResizeMode + ", state=" + WindowState
                    + ", ширина " + shell.ActualWidth.ToString("0.0", inv)
                    + " против " + contentWidthBefore.ToString("0.0", inv));

                // 9: история попыток (specs/player/trial-history.md, раздел 2, T103c): профиль и история —
                // во временном каталоге, рабочий profiles.json и его история не читаются и не меняются.
                // Оценка задана руками (--no-sensor: скоринга нет), часы попытки — позиция носителя.
                var savedProfilesPath = profilesPath;
                var savedProfilesState = profiles;
                var savedAppliedProfileId = appliedProfileId;
                var historyDir = Path.Combine(Path.GetTempPath(), "player_trial_regress_history");
                var historyProfilesPath = Path.Combine(historyDir, "profiles.json");
                bool HasText(DependencyObject rootObject, string needle)
                {
                    var children = VisualTreeHelper.GetChildrenCount(rootObject);
                    for (var i = 0; i < children; i++)
                    {
                        var child = VisualTreeHelper.GetChild(rootObject, i);
                        if (child is TextBlock text && text.Text.Contains(needle))
                        {
                            return true;
                        }

                        if ((child is Visual || child is Visual3D) && HasText(child, needle))
                        {
                            return true;
                        }
                    }

                    return false;
                }

                int CountText(DependencyObject rootObject, string needle)
                {
                    var count = 0;
                    var children = VisualTreeHelper.GetChildrenCount(rootObject);
                    for (var i = 0; i < children; i++)
                    {
                        var child = VisualTreeHelper.GetChild(rootObject, i);
                        if (child is TextBlock text && text.Text.Contains(needle))
                        {
                            count++;
                        }

                        if (child is Visual || child is Visual3D)
                        {
                            count += CountText(child, needle);
                        }
                    }

                    return count;
                }

                try
                {
                    if (Directory.Exists(historyDir))
                    {
                        Directory.Delete(historyDir, true);
                    }

                    var historyProfile = UserProfile.Create("История", "#7FD3FF", DateTime.UtcNow);
                    ProfileStore.Save(historyProfilesPath,
                        new ProfileStoreState(new List<UserProfile> { historyProfile }, historyProfile.Id));
                    profilesPath = historyProfilesPath;
                    profiles = ProfileStore.Load(historyProfilesPath);
                    appliedProfileId = profiles.CurrentId;
                    preGame.SetProfiles(profiles);
                    var historyPath = Path.Combine(historyDir, "history", profiles.CurrentId + ".jsonl");
                    Say("шаг=история path=" + historyPath);
                    Assert(profiles.CurrentId != null, "временный профиль истории создан", "path=" + historyProfilesPath);

                    // 9a: оконченная попытка: финиш тем же путём, что конец трека, одна строка done=true
                    attemptOpen = true;
                    lastScore = new TrialScore(0.75, 0.72, 3, 0.8, 0.0);
                    coverageSum = 24.0;
                    coverageCount = 30;
                    if (mediaOk && !paused)
                    {
                        media.Pause();
                        paused = true;
                        UpdatePlayButton();
                    }

                    FinishPlayback();
                    var finished = TrialHistory.Load(historyPath);
                    Say("шаг=история-финиш строк=" + finished.Count + (finished.Count > 0
                        ? " done=" + finished[0].Done
                            + " total=" + finished[0].Total01.ToString("0.###", inv)
                            + " errors=" + finished[0].Errors
                            + " speed=" + finished[0].Speed.ToString("0.###", inv)
                        : string.Empty));
                    Assert(finished.Count == 1 && finished[0].Done && finished[0].Seq == opts.Seq
                            && Math.Abs(finished[0].Total01 - 0.72) < 1e-9 && finished[0].Errors == 3
                            && Math.Abs(finished[0].Speed - speedFactor) < 1e-9,
                        "оконченная попытка записана одной строкой",
                        "строк=" + finished.Count + (finished.Count > 0
                            ? ", done=" + finished[0].Done
                                + ", total=" + finished[0].Total01.ToString("0.###", inv)
                                + ", errors=" + finished[0].Errors
                                + ", speed=" + finished[0].Speed.ToString("0.###", inv)
                                + " против " + speedFactor.ToString("0.###", inv)
                            : string.Empty));
                    Assert(finished.Count == 1 && Math.Abs(finished[0].Coverage01 - 0.8) < 1e-9,
                        "покрытие попытки — среднее за трек",
                        "coverage=" + (finished.Count > 0 ? finished[0].Coverage01.ToString("0.###", inv) : "?"));

                    // 9b: рестарт после оконченной строки не добавляет: запись погасила attemptOpen
                    RestartFromZero();
                    Assert(TrialHistory.Load(historyPath).Count == 1, "рестарт после записи строки не добавляет",
                        "строк=" + TrialHistory.Load(historyPath).Count);

                    // 9c: уход в библиотеку до трети танца строки не даёт
                    if (mediaOk && !paused)
                    {
                        media.Pause();
                        paused = true;
                        UpdatePlayButton();
                    }

                    attemptOpen = true;
                    lastScore = new TrialScore(0.75, 0.72, 3, 0.8, 0.0);
                    coverageSum = 24.0;
                    coverageCount = 30;
                    media.Position = TimeSpan.Zero;
                    var clockBeforeExit = ClockSeconds();
                    var danceSec = TrackDurationSec();
                    Say("шаг=история-выход clock=" + clockBeforeExit.ToString("0.00", inv)
                        + " танец=" + danceSec.ToString("0.00", inv)
                        + " треть=" + (danceSec / 3.0).ToString("0.00", inv));
                    BackToLibrary();
                    Assert(TrialHistory.Load(historyPath).Count == 1, "выход до трети танца строки не даёт",
                        "clock=" + clockBeforeExit.ToString("0.00", inv)
                        + ", строк=" + TrialHistory.Load(historyPath).Count);

                    // 9d: уход в библиотеку не меньше трети — строка done=false, sec не меньше трети
                    attemptOpen = true;
                    lastScore = new TrialScore(0.75, 0.72, 3, 0.8, 0.0);
                    coverageSum = 24.0;
                    coverageCount = 30;
                    media.Position = TimeSpan.FromSeconds(danceSec / 2.0);
                    var seeked = await WaitFor(() => ClockSeconds() >= danceSec / 3.0, TimeSpan.FromSeconds(3));
                    Assert(seeked, "носитель перемотан дальше трети танца",
                        "clock=" + ClockSeconds().ToString("0.00", inv)
                        + ", треть=" + (danceSec / 3.0).ToString("0.00", inv));
                    BackToLibrary();
                    var interrupted = TrialHistory.Load(historyPath);
                    Assert(interrupted.Count == 2 && !interrupted[1].Done && interrupted[1].Sec >= danceSec / 3.0 - 0.001,
                        "прерванная после трети записана неоконченной",
                        "строк=" + interrupted.Count + (interrupted.Count > 1
                            ? ", done=" + interrupted[1].Done
                                + ", sec=" + interrupted[1].Sec.ToString("0.00", inv)
                                + ", треть=" + (danceSec / 3.0).ToString("0.00", inv)
                            : string.Empty));

                    // 9f: карточка записи (S145, T109lg) после записанных попыток: строка состояния
                    // называет запись и сложность, «Ракурс ›» ряда 1 и «Старт» ряда 2 на месте;
                    // строка попыток с карточки убрана по S145, попытки читает экран «История» (S147)
                    EnsureHistory(); // история читается при первом показе карточки записи
                    Assert(history.Count == 2, "история профиля прочитана при первом показе карточки",
                        "строк=" + history.Count);
                    OpenRecord(opts.Seq);
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.Record
                        && preGame.RecordStatusText.Contains("Связка 5")
                        && preGame.RecordStatusText.Contains("Сложность")
                        && FindButtonByText(preGame.GestureRoot!, "Ракурс ›") != null
                        && FindButtonByText(preGame.GestureRoot!, "Старт") != null,
                        "карточка записи после попыток открыта: строка состояния называет запись и сложность, «Ракурс ›» и «Старт» на месте",
                        "screen=" + preGame.CurrentScreen + ", состояние=" + preGame.RecordStatusText);

                    // 9g: экран «История» (S147, T109ld): строки-карточки попыток, строк столько же,
                    // сколько попыток; «История» открывается плиткой «Профиля»; по дороге проверяется
                    // «Мерки»: таблица мерок, целей нет, кроме шапки
                    preGame.Show(PreGameScreen.Profile);
                    shell.UpdateLayout();
                    AssertScreenFits("профиль");
                    var measuresTile = FindButtonByText(preGame.GestureRoot!, "Мерки");
                    Assert(measuresTile != null, "кнопка «Мерки» на «Профиле» найдена",
                        "screen=" + preGame.CurrentScreen);
                    measuresTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.Measures,
                        "«Мерки» открывает таблицу мерок", "screen=" + preGame.CurrentScreen);
                    AssertScreenFits("мерки");
                    // целей нет, кроме шапки (S147): живой путь «Профиль» — «Мерки» чистит ряды
                    // (дефект критика T109ld2: плитки «Профиля» оставались целями жеста);
                    // профиль сценария носит имя «История», как плитка ряда 2, поэтому среди
                    // двух целей имя плашки носит ровно одна цель шапки (ProfilePlateText)
                    var measuresTargets = CollectGestureTargets(preGame.GestureRoot!);
                    Assert(measuresTargets.Count == 2
                            && FindButtonByText(preGame.GestureRoot!, "Танцевать") == null
                            && FindButtonByText(preGame.GestureRoot!, "Изменить") == null
                            && FindButtonByText(preGame.GestureRoot!, "Удалить") == null
                            && FindButtonByText(preGame.GestureRoot!, "Что потренировать") == null
                            && measuresTargets.Count(t => t.Element is Button plateButton
                                && ButtonContentText(plateButton) == preGame.ProfilePlateText) == 1,
                        "на «Мерках» целей жеста две шапки, плиток «Профиля» среди них нет",
                        "целей=" + measuresTargets.Count.ToString(inv)
                        + ", плашка=" + preGame.ProfilePlateText
                        + ", screen=" + preGame.CurrentScreen);
                    var measuresBack = FindButtonByText(preGame.GestureRoot!, "‹ Профиль");
                    Assert(measuresBack != null, "«‹ Профиль» шапки найдена на «Мерках»",
                        "screen=" + preGame.CurrentScreen);
                    measuresBack!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(preGame.CurrentScreen == PreGameScreen.Profile,
                        "«‹ Профиль» возвращается на «Профиль»", "screen=" + preGame.CurrentScreen);
                    var historyTile = FindButtonByText(preGame.GestureRoot!, "История");
                    Assert(historyTile != null, "кнопка «История» на «Профиле» найдена",
                        "screen=" + preGame.CurrentScreen);
                    historyTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.History,
                        "«История» открывает список попыток", "экран=" + preGame.CurrentScreen);
                    AssertScreenFits("история");
                    Assert(CountText(preGame.GestureRoot!, "Локинг · базовая связка 5 ·") == 2,
                        "в списке истории строк столько же, сколько попыток",
                        "строк=" + CountText(preGame.GestureRoot!, "Локинг · базовая связка 5 ·") + " из 2");
                    // стиль первым в названии строки (trial-labels, раздел 3, T103d2e):
                    // между временем и ступенью стоит название стиля (« · Локинг · базовая связка 5 · »)
                    Assert(CountText(preGame.GestureRoot!, " · Локинг · базовая связка 5 · ") == 2,
                        "в строке списка стиль стоит первым в названии",
                        "строк=" + CountText(preGame.GestureRoot!, " · Локинг · базовая связка 5 · ") + " из 2");

                    // 9h: попытка другой связки дополняет файл и список в памяти, экран «История»
                    // дополняется строкой; строка-карточка открывает карточку записи попытки (S147)
                    var savedSeq9 = opts.Seq;
                    opts = opts.WithSeq("gLO_sBM_cAll_d13_mLO2_ch01"); // базовая связка 2 есть в наборе регрессии
                    attemptOpen = true;
                    lastScore = new TrialScore(0.75, 0.66, 2, 0.8, 0.0);
                    coverageSum = 24.0;
                    coverageCount = 30;
                    AppendAttempt(done: true, sec: 60.0);
                    opts = opts.WithSeq(savedSeq9);
                    Assert(TrialHistory.Load(historyPath).Count == 3 && history.Count == 3,
                        "третья попытка дописана в файл и в список в памяти",
                        "файл=" + TrialHistory.Load(historyPath).Count + ", память=" + history.Count);
                    shell.UpdateLayout();
                    Assert(CountText(preGame.GestureRoot!, "Локинг · базовая связка 2 ·") == 1
                            && CountText(preGame.GestureRoot!, "Локинг · базовая связка 5 ·") == 2,
                        "экран «История» дополнился строкой новой попытки",
                        "св5=" + CountText(preGame.GestureRoot!, "Локинг · базовая связка 5 ·")
                        + ", св2=" + CountText(preGame.GestureRoot!, "Локинг · базовая связка 2 ·"));
                    // новые попытки сверху (S5, T103d2b): первая строка — самая свежая попытка
                    Assert(preGame.HistoryRowTexts.Count > 0
                            && preGame.HistoryRowTexts[0].IndexOf("Локинг · базовая связка 2", StringComparison.Ordinal) >= 0,
                        "первая строка истории — самая свежая попытка",
                        "первая=" + (preGame.HistoryRowTexts.Count > 0 ? preGame.HistoryRowTexts[0] : "нет"));
                    var combo5RowIndex = -1;
                    for (var i = 0; i < preGame.HistoryRowTexts.Count; i++)
                    {
                        if (preGame.HistoryRowTexts[i].IndexOf("Локинг · базовая связка 5", StringComparison.Ordinal) >= 0)
                        {
                            combo5RowIndex = i;
                            break;
                        }
                    }

                    Assert(combo5RowIndex >= 0 && combo5RowIndex < preGame.HistoryRowButtons.Count,
                        "строка-карточка связки 5 найдена на «Истории»",
                        "строк=" + preGame.HistoryRowTexts.Count.ToString(inv));
                    preGame.HistoryRowButtons[combo5RowIndex].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.Record && cardSeq == opts.Seq,
                        "строка-карточка истории открывает карточку записи",
                        "экран=" + preGame.CurrentScreen + ", cardSeq=" + cardSeq);
                    preGame.Show(PreGameScreen.History); // назад к списку попыток
                    shell.UpdateLayout();

                    // 9i: демонстрационная история (S12, T103d2a): файл истории не читается и не
                    // меняется; файл временного хранилища — вместо рабочего, регрессия рабочий
                    // файл истории не трогает
                    var historyBytes9 = File.ReadAllBytes(historyPath);
                    var historyModified9 = File.GetLastWriteTimeUtc(historyPath);
                    demoHistory = true;
                    historyOwner = string.Empty; // смена признака — список перечитывается
                    EnsureHistory();
                    Assert(history.Count >= 20, "демонстрационная история построена", "попыток=" + history.Count);
                    var demoHasBr = false;
                    var demoNotToday = true;
                    foreach (var demoAttempt in history)
                    {
                        demoHasBr |= demoAttempt.Style == "BR";
                        demoNotToday &= demoAttempt.T.ToLocalTime().Date != DateTime.Now.Date;
                    }

                    Assert(demoHasBr && demoNotToday, "демонстрационная история — другой список, без сегодняшних попыток",
                        "брейк=" + demoHasBr + ", не сегодня=" + demoNotToday);
                    Assert(File.ReadAllBytes(historyPath).SequenceEqual(historyBytes9)
                            && File.GetLastWriteTimeUtc(historyPath) == historyModified9,
                        "демонстрационная история не читает и не меняет файл истории",
                        "файл=" + historyPath);
                    shell.UpdateLayout(); // строки-карточки демо-истории применяются раскладкой
                    Assert(HasText(preGame.GestureRoot!, "Брейк · продвинутая связка 3"),
                        "экран «История» показывает демонстрационные попытки", "экран=" + preGame.CurrentScreen);

                    // 9k: экран «Что потренировать» по демонстрационной истории (trial-history,
                    // разделы 4 и 6, T103d2b; S147, T109ld): строк столько, сколько дали правила
                    // (не больше трёх), в строках названия вариантов, причины и числа; строка-карточка
                    // первого варианта открывает карточку записи; в состоянии снимка клиент модели
                    // не запускался
                    preGame.Show(PreGameScreen.Profile);
                    shell.UpdateLayout();
                    var nextUpTile = FindButtonByText(preGame.GestureRoot!, "Что потренировать");
                    Assert(nextUpTile != null, "кнопка «Что потренировать» на «Профиле» найдена",
                        "screen=" + preGame.CurrentScreen);
                    nextUpTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.NextUp,
                        "«Что потренировать» открывает список вариантов", "экран=" + preGame.CurrentScreen);
                    AssertScreenFits("что потренировать");
                    var expectedPicks = Recommendations.Build(history, danceRefs!, DateTime.Now);
                    Assert(preGame.RecommendRowTexts.Count == expectedPicks.Count
                            && expectedPicks.Count > 0 && expectedPicks.Count <= 3,
                        "раздел «Что потренировать дальше» показывает столько строк, сколько дали правила",
                        "строк=" + preGame.RecommendRowTexts.Count + ", правилами=" + expectedPicks.Count);
                    var recommendRowsOk = true;
                    var recommendStyleFirst = true;
                    var recommendDetail = string.Empty;
                    foreach (var pick in expectedPicks)
                    {
                        var pickDance = FindDanceRef(pick.Seq);
                        var pickTitle = pickDance != null ? PreGameChrome.DanceRefTitle(pickDance) : pick.Seq;
                        var pickReason = Recommendations.RecommendationReasonText(pick.Reason);
                        var pickNumbers = pick.Attempts > 0 && !double.IsNaN(pick.LastTotal01)
                            ? "Последняя оценка " + (pick.LastTotal01 * 100.0).ToString("0", inv) + " %, попыток "
                                + pick.Attempts.ToString("0", inv)
                            : "ещё не танцевали";
                        var rowText = preGame.RecommendRowTexts.FirstOrDefault(t =>
                            t.StartsWith(pickTitle + ":", StringComparison.Ordinal));
                        var rowOk = rowText != null
                            && rowText.IndexOf(pickReason, StringComparison.Ordinal) >= 0
                            && rowText.IndexOf(pickNumbers, StringComparison.Ordinal) >= 0;
                        // стиль первым в названии (trial-labels, раздел 3, T103d2e):
                        // строка начинается с названия стиля и « · »
                        recommendStyleFirst &= pickDance == null || (rowText != null
                            && rowText.StartsWith(pickDance.GenreName + " · ", StringComparison.Ordinal));
                        recommendRowsOk &= rowOk;
                        recommendDetail += (rowOk ? "+" : "-") + pickTitle + "; ";
                    }

                    Assert(recommendRowsOk, "в строках рекомендаций есть названия, причины и числа", recommendDetail);
                    Assert(recommendStyleFirst, "в строках рекомендаций название начинается со стиля", recommendDetail);
                    Assert(preGame.HeaderText == "Что потренировать",
                        "заголовок шапки называет экран", "header=" + preGame.HeaderText);
                    Assert(advisor == null || (advisor.Status == AdvisorStatus.NotInstalled && !advisorEverOpened),
                        "в состоянии снимка клиент модели не запускался",
                        "статус=" + advisor?.Status.ToString() + ", запусков=" + advisorEverOpened);

                    // примечание по причине отказа модели (trial-history, раздел 5, T103d2c):
                    // «Модель не установлена.» оставляет строку «Модель не установлена: совет
                    // составлен по правилам.», любая другая причина снимает примечание
                    Assert(AdvisorFailNote("Модель не установлена.") == "Модель не установлена: совет составлен по правилам."
                            && AdvisorFailNote("Готовность не достигнута.") == string.Empty,
                        "примечание по причине отказа: не установлена остаётся, прочая снимается",
                        "не установлена=«" + AdvisorFailNote("Модель не установлена.") + "», прочая=«"
                            + AdvisorFailNote("Готовность не достигнута.") + "»");
                    var firstPickSeq = expectedPicks[0].Seq;
                    shell.UpdateLayout();
                    Assert(preGame.NextUpRowButtons.Count > 0,
                        "строка-карточка первого варианта найдена", "строк=" + preGame.NextUpRowButtons.Count.ToString(inv));
                    preGame.NextUpRowButtons[0].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(preGame.CurrentScreen == PreGameScreen.Record && cardSeq == firstPickSeq,
                        "строка-карточка варианта открывает карточку записи",
                        "экран=" + preGame.CurrentScreen + ", cardSeq=" + cardSeq + ", вариант=" + firstPickSeq);
                    preGame.Show(PreGameScreen.NextUp); // назад к вариантам

                    demoHistory = false;
                    historyOwner = string.Empty;
                    EnsureHistory();
                    Assert(history.Count == 3, "после снимка история снова читается из файла",
                        "строк=" + history.Count);

                    // 9l: пустая история — профиль временного хранилища без попыток. Правила ядра
                    // (trial-history, раздел 4, правило 5) при пустой истории дают «стиль ещё не
                    // пробовали» по непробованным стилям каталога — раздел показывает их с числами
                    // «ещё не танцевали». Строка «Пока нечего посоветовать» по спеке видна только
                    // когда вариантов нет — проверяется отдельной сборкой раздела без вариантов.
                    // (Ожидание брифа «при пустой истории — "Пока нечего посоветовать"» с правилом 5
                    // ядра расходится; ядро по брифу не меняется — записано в отчёт.)
                    var savedProfilesL = profiles;
                    var savedAppliedL = appliedProfileId;
                    var emptyProfile = UserProfile.Create("Пустой", "#FFC24A", DateTime.UtcNow);
                    profiles = new ProfileStoreState(new List<UserProfile> { emptyProfile }, emptyProfile.Id);
                    appliedProfileId = emptyProfile.Id;
                    preGame.SetProfiles(profiles);
                    historyOwner = string.Empty; // новый владелец — история перечитывается
                    EnsureHistory();
                    var emptyPicks = Recommendations.Build(history, danceRefs!, DateTime.Now);
                    Assert(history.Count == 0 && preGame.RecommendRowTexts.Count == emptyPicks.Count,
                        "при пустой истории строк рекомендаций столько, сколько дали правила",
                        "попыток=" + history.Count + ", строк=" + preGame.RecommendRowTexts.Count
                        + ", правилами=" + emptyPicks.Count);
                    Assert(emptyPicks.Count > 0 && emptyPicks.All(p => p.Reason == RecommendationReason.NewStyle),
                        "при пустой истории правила дают только «стиль ещё не пробовали»",
                        "вариантов=" + emptyPicks.Count
                        + ", причины=" + string.Join(",", emptyPicks.Select(p => p.Reason.ToString())));
                    Assert(preGame.RecommendRowTexts.All(t => t.IndexOf("ещё не танцевали", StringComparison.Ordinal) >= 0),
                        "у вариантов пустой истории вместо чисел «ещё не танцевали»",
                        "строк=" + preGame.RecommendRowTexts.Count);

                    // вариантов нет: «Пока нечего посоветовать: станцуйте любой танец», кнопок нет
                    preGame.SetRecommendations(new Recommendation[0], danceRefs!);
                    preGame.SetAdvice(string.Empty, null);
                    shell.UpdateLayout();
                    Assert(preGame.RecommendRowTexts.Count == 0
                            && HasText(preGame.GestureRoot!, "Пока нечего посоветовать: станцуйте любой танец"),
                        "без вариантов раздел пишет «Пока нечего посоветовать»",
                        "строк=" + preGame.RecommendRowTexts.Count);
                    Assert(CountText(preGame.GestureRoot!, "Открыть") == 0,
                        "без вариантов кнопок «Открыть» нет", "кнопок=" + CountText(preGame.GestureRoot!, "Открыть"));

                    profiles = savedProfilesL;
                    appliedProfileId = savedAppliedL;
                    preGame.SetProfiles(profiles);
                    historyOwner = string.Empty;
                    EnsureHistory();
                    Assert(history.Count == 3 && preGame.RecommendRowTexts.Count > 0,
                        "после пустого профиля история и варианты временного хранилища вернулись",
                        "строк=" + history.Count + ", вариантов=" + preGame.RecommendRowTexts.Count);

                    // 10: живая проверка модели (--live-advisor, trial-history, разделы 5 и 8, T103d2b):
                    // раздел показан по истории временного хранилища, один запрос к модели, исход до
                    // 150 секунд строкой журнала. Не уложилась в лимит или ответ не прошёл проверку —
                    // это результат замера, в вердикт регрессии он не входит; без флага шаг пропущен
                    if (opts.LiveAdvisor)
                    {
                        preGame.Show(PreGameScreen.NextUp); // варианты показаны на «Что потренировать» (S147, T109ld)
                        shell.UpdateLayout();
                        advisorLast = null;
                        AdvisorOpenAndAsk(); // один запрос на текущие варианты (раздел 5)
                        var liveAnswered = await WaitFor(() => advisorLast != null, TimeSpan.FromSeconds(150));
                        var outcome = advisorLast;
                        var outcomeText = outcome == null
                            ? "нет исхода"
                            : outcome.Text.Replace("\r", " ").Replace("\n", " ");
                        if (outcomeText.Length > 300)
                        {
                            outcomeText = outcomeText.Substring(0, 300);
                        }

                        string advisorLine;
                        if (outcome == null)
                        {
                            advisorLine = "нет исхода";
                        }
                        else
                        {
                            var checkText = outcome.Answered
                                ? outcome.CheckOk ? "прошла" : "не прошла: " + outcome.CheckReason
                                : "не проводилась";
                            advisorLine = (outcome.Answered ? "ответ" : "нет ответа")
                                + " " + outcome.Seconds.ToString("0.0", inv) + " с"
                                + " «" + outcomeText + "»"
                                + " проверка: " + checkText;
                        }

                        Say("ADVISOR: " + advisorLine);
                        Assert(liveAnswered && outcome != null, "модель дала исход до 150 секунд",
                            "исход=" + (outcome != null ? "есть" : "нет"));
                    }

                    // 9e: подтверждение удаления говорит про историю; удаление профиля удаляет файл истории
                    preGame.Show(PreGameScreen.Profile);
                    shell.UpdateLayout();
                    var detailsDelete = preGame.GestureRoot == null ? null : FindButtonByText(preGame.GestureRoot, "Удалить");
                    Assert(detailsDelete != null, "кнопка «Удалить» на экране профиля найдена",
                        "screen=" + preGame.CurrentScreen);
                    detailsDelete!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.ProfileDelete,
                        "«Удалить» открывает подтверждение удаления", "screen=" + preGame.CurrentScreen);
                    AssertScreenFits("удалить");
                    Assert(HasText(preGame.GestureRoot!, "История попыток профиля будет удалена."),
                        "подтверждение удаления говорит про историю попыток", "screen=" + preGame.CurrentScreen);
                    Assert(File.Exists(historyPath), "файл истории есть перед удалением профиля", "path=" + historyPath);
                    var confirmDelete = preGame.GestureRoot == null ? null : FindButtonByText(preGame.GestureRoot, "Удалить");
                    Assert(confirmDelete != null, "кнопка «Удалить» подтверждения найдена",
                        "screen=" + preGame.CurrentScreen);
                    confirmDelete!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(!File.Exists(historyPath), "удаление профиля удаляет файл истории",
                        "файл=" + (File.Exists(historyPath) ? "остался" : "удалён"));
                }
                finally
                {
                    profilesPath = savedProfilesPath;
                    profiles = savedProfilesState;
                    appliedProfileId = savedAppliedProfileId;
                    preGame.SetProfiles(profiles);
                    try
                    {
                        Directory.Delete(historyDir, true);
                    }
                    catch (Exception)
                    {
                        // временный каталог уже удалён или занят носителем
                    }
                }
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс pregame: PASS."
                : "Регресс pregame: FAIL — " + failures[0]);
            saySink = null;
            File.AppendAllLines(RepoPath("data/preview/trial-regress-pregame.log"), log);
            Close();
        }

        /// <summary>
        /// Регрессионный сценарий входа вдвоём (specs/player/trial-duel.md, раздел 4, T107c,
        /// T107c2, --regress duo, один запуск окна): окно стартует на демо-входе вдвоём (без
        /// сенсора) — до конца счёта у строк мест кнопок нет; после двух завершённых счётов
        /// «Играть вдвоём» входит в библиотеку с duo и двумя именами в шапке; переключатель
        /// игроков меняет playersCount; «Войти одному» входит одним; одиночный демо-вход
        /// пустых строк и duo ложного не даёт; правый без совпадения — «выберите профиль»,
        /// «Выбрать профиль» и «Новый профиль», созданный профиль закрепляется за местом;
        /// правый с предложением — «Это я» открывает «Играть вдвоём»; «Выбрать профиль» с
        /// «Назад» возвращает на вход вдвоём с сохранёнными строками, выбор «Гость» закрепляет
        /// его за правым местом; рамка сцены входа вдвоём целиком внутри колонки сцены.
        /// Попытка вдвоём: счётчики с нуля, стороны по местам, оценки через 6 секунд
        /// различаются не меньше чем на 3 п.п.; игровой экран на три части (T107e): ширины
        /// колонок DuoLayout равны и в сумме дают ширину области, над зонами имена и
        /// различающиеся проценты; итог двумя колонками; история двух профилей; в одиночной
        /// попытке боковых зон нет; на записи без видео (gLO_sFM_cAll_d14_mLO1_ch09) обе зоны
        /// на месте, в центре призрак эталона.
        /// Хранилище профилей сценария — во временном каталоге. Каждый шаг пишет в лог
        /// data/preview/trial-regress-duo.log; вердикт — в последней строке RESULT и статусе.
        /// </summary>
        private async Task RunDuoRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new List<string>();
            var failures = new List<string>();
            void Say(string line) => log.Add("[" + DateTime.Now.ToString("HH:mm:ss.fff", inv) + "] " + line);
            void Assert(bool ok, string name, string detail)
            {
                Say("ASSERT " + name + ": " + (ok ? "PASS" : "FAIL") + " (" + detail + ")");
                if (!ok)
                {
                    failures.Add(name + " (" + detail + ")");
                }
            }

            bool HasText(DependencyObject rootObject, string needle) // по образцу регрессии pregame
            {
                var children = VisualTreeHelper.GetChildrenCount(rootObject);
                for (var i = 0; i < children; i++)
                {
                    var child = VisualTreeHelper.GetChild(rootObject, i);
                    if (child is TextBlock text && text.Text.Contains(needle))
                    {
                        return true;
                    }

                    if ((child is Visual || child is Visual3D) && HasText(child, needle))
                    {
                        return true;
                    }
                }

                return false;
            }

            Say("regress duo: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ", players="
                + opts.Players.ToString(inv) + ")");

            // хранилище для сценария — во временном каталоге (T107c2): входы сценария пишут
            // SaveProfiles, рабочий файл профилей и data/preview не трогаются
            profilesPath = Path.Combine(Path.GetTempPath(), "player_trial_regress_duo", "profiles.json");
            Directory.CreateDirectory(Path.GetDirectoryName(profilesPath)!);
            if (File.Exists(profilesPath))
            {
                File.Delete(profilesPath);
            }

            profiles = DemoProfiles.Build(withDemo: false, demoCurrent: false);
            appliedProfileId = profiles.CurrentId;
            preGame.SetProfiles(profiles);
            try
            {
                var step = 1.0 / 30.0;

                // 1: на входе вдвоём видны обе строки «Слева:» и «Справа:», у строк мест кнопок
                // нет, рамка сцены входа вдвоём внутри колонки сцены (S1, T107c2)
                await Task.Delay(1000);
                for (var spent = 0.0; spent < 2.0; spent += step)
                {
                    StepRitualDuo(step);
                }

                shell.UpdateLayout();
                Say("шаг=вход left=" + preGame.LoginDuoLeftLine + " right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoLeftLine.StartsWith("Слева:", StringComparison.Ordinal),
                    "на входе видна строка «Слева:»", "left=" + preGame.LoginDuoLeftLine);
                Assert(preGame.LoginDuoRightLine.StartsWith("Справа:", StringComparison.Ordinal),
                    "на входе видна строка «Справа:»", "right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoPlayButton == null
                        && preGame.LoginDuoSideButton(0, "Войти одному") == null
                        && preGame.LoginDuoSideButton(1, "Войти одному") == null
                        && preGame.LoginDuoSideButton(0, "Это я") == null
                        && preGame.LoginDuoSideButton(1, "Это я") == null
                        && preGame.LoginDuoSideButton(0, "Выбрать профиль") == null
                        && preGame.LoginDuoSideButton(1, "Выбрать профиль") == null
                        && preGame.LoginDuoSideButton(0, "Новый профиль") == null
                        && preGame.LoginDuoSideButton(1, "Новый профиль") == null,
                    "до конца счёта у строк мест кнопок нет",
                    "left=" + preGame.LoginDuoLeftLine + ", right=" + preGame.LoginDuoRightLine);
                var frameBounds = preGame.LoginDuoSceneFrameBounds;
                Assert(!frameBounds.IsEmpty && frameBounds.Left >= -0.5
                        && frameBounds.Right <= preGame.LoginSceneColumnWidth + 0.5,
                    "рамка сцены входа вдвоём внутри колонки сцены",
                    "frame=" + frameBounds.ToString(inv) + ", columnWidth="
                    + preGame.LoginSceneColumnWidth.ToString("0.0", inv));

                // 2: демо-люди заканчивают счёт — появляется «Играть вдвоём» (S1);
                // граница от констант ритуала (T110v)
                var playVisible = false;
                for (var spent = 0.0; spent < RitualDemoLimitSec && !playVisible; spent += step)
                {
                    StepRitualDuo(step);
                    playVisible = preGame.LoginDuoPlayButton != null;
                }

                Say("шаг=счёт left=" + preGame.LoginDuoLeftLine + " right=" + preGame.LoginDuoRightLine
                    + " play=" + (playVisible ? "видна" : "нет"));
                Assert(playVisible, "после двух завершённых счётов видна кнопка «Играть вдвоём»",
                    "left=" + preGame.LoginDuoLeftLine + ", right=" + preGame.LoginDuoRightLine);

                // 3: «Играть вдвоём» входит в библиотеку с duo и двумя именами в шапке (S2);
                // у «Гость» до входа одна версия мерок (T107c3)
                var guestVersionsBefore = profiles.Profiles.First(p => p.Name == "Гость").Versions.Count;
                preGame.LoginDuoPlayButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Say("шаг=играть-вдвоём duo=" + duo + " screen=" + preGame.CurrentScreen
                    + " plate=" + preGame.ProfilePlateText
                    + " left=" + duoPlayers[0].Name + " right=" + duoPlayers[1].Name
                    + " current=" + (profiles.Current != null ? profiles.Current.Name : "нет"));
                Assert(duo && playersCount == 2 && preGame.CurrentScreen == PreGameScreen.Menu
                        && stage == Stage.PreGame,
                    "«Играть вдвоём» вошёл в главное меню с duo и playersCount 2",
                    "duo=" + duo + ", playersCount=" + playersCount.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen + ", stage=" + stage);
                Assert(duoPlayers[0].Name == "Аня" && duoPlayers[1].Name == "Гость"
                        && duoPlayers[0].Side == PlayerSide.Left && duoPlayers[1].Side == PlayerSide.Right
                        && duoPlayers[0].ProfileId != null && duoPlayers[1].ProfileId != null
                        && duoPlayers[0].Measures != null && duoPlayers[1].Measures != null,
                    "оба PlayerRun заполнены: Аня слева, Гость справа, с профилями и меркками",
                    "left=" + duoPlayers[0].Name + "/" + duoPlayers[0].Side
                    + ", right=" + duoPlayers[1].Name + "/" + duoPlayers[1].Side);
                Assert(profiles.Current != null && profiles.Current.Name == "Аня",
                    "левый игрок стал текущим в хранилище",
                    "current=" + (profiles.Current != null ? profiles.Current.Name : "нет"));
                Assert(preGame.ProfilePlateText == "Аня и Гость",
                    "шапка называет обоих", "plate=" + preGame.ProfilePlateText);
                var guestAfter = profiles.Profiles.First(p => p.Name == "Гость");
                Assert(guestAfter.Versions.Count == guestVersionsBefore + 1,
                    "мерки правого места дописались версией в «Гость»",
                    "версий у «Гость»=" + guestAfter.Versions.Count.ToString(inv)
                    + " (до: " + guestVersionsBefore.ToString(inv) + ")");

                // 4: карточка записи: цели «Один»/«Вдвоём» видны при duo и меняют playersCount (S3;
                // S145, T109lc)
                OpenRecord(opts.Seq);
                shell.UpdateLayout();
                Say("шаг=карточка один=" + (preGame.PlayersOneButton?.Visibility.ToString() ?? "нет")
                    + ", двое=" + (preGame.PlayersTwoButton?.Visibility.ToString() ?? "нет")
                    + ", screen=" + preGame.CurrentScreen);
                Assert(preGame.PlayersOneButton != null && preGame.PlayersOneButton.Visibility == Visibility.Visible
                        && preGame.PlayersTwoButton != null && preGame.PlayersTwoButton.Visibility == Visibility.Visible,
                    "при duo на карточке видны цели «Один» и «Вдвоём»",
                    "кнопка1=" + (preGame.PlayersOneButton?.Visibility.ToString() ?? "нет")
                    + ", кнопка2=" + (preGame.PlayersTwoButton?.Visibility.ToString() ?? "нет")
                    + ", screen=" + preGame.CurrentScreen);
                preGame.PlayersOneButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(playersCount == 1, "«Один» ставит playersCount 1", "playersCount=" + playersCount.ToString(inv));
                preGame.PlayersTwoButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(playersCount == 2, "«Вдвоём» возвращает playersCount 2", "playersCount=" + playersCount.ToString(inv));

                // 4a: карточка при duo умещается в сетку и несёт «Ракурс ›» (S145, T109lc); проверка
                // ширины ряда 240 ушла с прежним рядом «Игроки и ракурс» (раздел 13, T108c)
                shell.UpdateLayout();
                Say("шаг=карточка-ракурс кнопка=" + (preGame.RecordCameraButton != null ? "есть" : "нет"));
                Assert(preGame.RecordCameraButton != null && preGame.RecordCameraButton.Visibility == Visibility.Visible,
                    "на карточке при duo есть кнопка «Ракурс ›»",
                    "кнопка=" + (preGame.RecordCameraButton != null ? preGame.RecordCameraButton.Visibility.ToString() : "нет"));

                // 5: «Войти одному» — одиночный вход, целей «Один»/«Вдвоём» на карточке нет (S11;
                // содержание trial-duel остаётся: переключатель виден только при duo, S145, T109lc)
                ShowLogin();
                for (var spent = 0.0; spent < 1.0; spent += step)
                {
                    StepRitualDuo(step);
                }

                shell.UpdateLayout();
                preGame.LoginDuoLeftSoloButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Say("шаг=войти-одному duo=" + duo + " screen=" + preGame.CurrentScreen);
                Assert(!duo && playersCount == 1 && preGame.CurrentScreen == PreGameScreen.Menu,
                    "«Войти одному» вошёл одним: duo ложно, главное меню открыто",
                    "duo=" + duo + ", playersCount=" + playersCount.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen);
                OpenRecord(opts.Seq);
                shell.UpdateLayout();
                Assert(preGame.PlayersOneButton != null && preGame.PlayersOneButton.Visibility == Visibility.Collapsed
                        && preGame.PlayersTwoButton != null && preGame.PlayersTwoButton.Visibility == Visibility.Collapsed,
                    "после входа одного целей «Один»/«Вдвоём» на карточке нет",
                    "кнопка1=" + (preGame.PlayersOneButton?.Visibility.ToString() ?? "нет")
                    + ", кнопка2=" + (preGame.PlayersTwoButton?.Visibility.ToString() ?? "нет"));

                // 6: одиночный демо-вход (ritualDemo без duoLoginDemo): строки «Слева» пустые,
                // duo ложно, вход ведёт одиночный путь (S11, T107c2)
                duoLoginDemo = false;
                SwitchLoginMode(toDuo: false);
                ritualLastTickUtc = DateTime.UtcNow.AddMilliseconds(-40.0);
                UpdateRitual(); // как тик окна: демо без вдвоём — вход ведёт одиночный путь
                Say("шаг=демо-вход-один left=" + preGame.LoginDuoLeftLine + " duo=" + duo
                    + " duoMode=" + preGame.LoginDuoMode);
                Assert(!duo && !preGame.LoginDuoMode && preGame.LoginDuoLeftLine.Length == 0,
                    "одиночный демо-вход даёт пустые строки «Слева» и duo ложно",
                    "left=" + preGame.LoginDuoLeftLine + ", duo=" + duo
                    + ", duoMode=" + preGame.LoginDuoMode);
                duoLoginDemo = true;

                // 7: правый без совпадения (T107c2): строка «выберите профиль», у правого кнопки
                // «Выбрать профиль» и «Новый профиль», у левого «Войти одному», «Играть вдвоём» нет
                duoDemoMatchKind = DuoDemoMatchKind.RightNoMatch;
                ShowLogin();
                var bothFinished = false;
                for (var spent = 0.0; spent < RitualDemoLimitSec && !bothFinished; spent += step)
                {
                    StepRitualDuo(step);
                    bothFinished = duoRitualFinished[0] && duoRitualFinished[1];
                }

                shell.UpdateLayout();
                Say("шаг=правый-без-совпадения left=" + preGame.LoginDuoLeftLine + " right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoRightLine.StartsWith("Справа: выберите профиль", StringComparison.Ordinal),
                    "правый без совпадения: строка начинается с «Справа: выберите профиль»",
                    "right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoSideButton(1, "Выбрать профиль") != null
                        && preGame.LoginDuoSideButton(1, "Новый профиль") != null,
                    "у правого места есть «Выбрать профиль» и «Новый профиль»",
                    "right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoSideButton(0, "Войти одному") != null,
                    "у левого места есть «Войти одному»", "left=" + preGame.LoginDuoLeftLine);
                Assert(preGame.LoginDuoPlayButton == null,
                    "«Играть вдвоём» без профиля правого места нет",
                    "right=" + preGame.LoginDuoRightLine);

                // 8: «Новый профиль» правого: «Отмена» карточки возвращает на вход вдвоём без
                // изменений (T107c3), повторное открытие и «Сохранить» — профиль в списке
                // хранилища, текущим не стал, место получает профиль, «Играть вдвоём» появилась (T107c2)
                preGame.LoginDuoSideButton(1, "Новый профиль")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Say("шаг=новый-профиля screen=" + preGame.CurrentScreen);
                Assert(preGame.CurrentScreen == PreGameScreen.ProfileEdit,
                    "«Новый профиль» правого открыл экран «Изменить»", "screen=" + preGame.CurrentScreen);
                var rightLineBeforeCard = preGame.LoginDuoRightLine;
                (preGame.ProfileCancelButtonElement as Button)?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Say("шаг=отмена-карточки screen=" + preGame.CurrentScreen + " duoMode=" + preGame.LoginDuoMode
                    + " right=" + preGame.LoginDuoRightLine);
                Assert(preGame.CurrentScreen == PreGameScreen.Login && preGame.LoginDuoMode
                        && preGame.LoginDuoRightLine == rightLineBeforeCard,
                    "«Отмена» карточки создания вернула на вход вдвоём без изменений",
                    "screen=" + preGame.CurrentScreen + ", duoMode=" + preGame.LoginDuoMode
                    + ", right=" + preGame.LoginDuoRightLine + " (до: " + rightLineBeforeCard + ")");
                preGame.LoginDuoSideButton(1, "Новый профиль")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.ProfileEdit,
                    "повторное «Новый профиль» снова открыло «Изменить»", "screen=" + preGame.CurrentScreen);
                CreateProfile("Тест", "#7FD3FF"); // как «Сохранить» карточки (образец — регрессия pregame)
                shell.UpdateLayout();
                Say("шаг=создан-тест current=" + (profiles.Current != null ? profiles.Current.Name : "нет")
                    + " right=" + preGame.LoginDuoRightLine
                    + " play=" + (preGame.LoginDuoPlayButton != null ? "видна" : "нет"));
                Assert(profiles.Profiles.Any(p => p.Name == "Тест")
                        && profiles.Current != null && profiles.Current.Name == "Аня",
                    "«Новый профиль» правого попал в список, текущим не стал",
                    "тест=" + (profiles.Profiles.Any(p => p.Name == "Тест") ? "есть" : "нет")
                    + ", current=" + (profiles.Current != null ? profiles.Current.Name : "нет"));
                Assert(preGame.CurrentScreen == PreGameScreen.Login && preGame.LoginDuoMode,
                    "«Новый профиль» правого вернул на вход вдвоём",
                    "screen=" + preGame.CurrentScreen + ", duoMode=" + preGame.LoginDuoMode);
                Assert(preGame.LoginDuoRightLine == "Справа: Тест",
                    "созданный профиль закрепился за правым местом",
                    "right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoPlayButton != null,
                    "после закрепления профиля правого «Играть вдвоём» появилась",
                    "right=" + preGame.LoginDuoRightLine);

                // 9: правый с предложением (T107c2): строка «похоже, вы …», есть «Это я»,
                // после нажатия «Играть вдвоём» появилась
                duoDemoMatchKind = DuoDemoMatchKind.RightSuggest;
                ShowLogin();
                bothFinished = false;
                for (var spent = 0.0; spent < RitualDemoLimitSec && !bothFinished; spent += step)
                {
                    StepRitualDuo(step);
                    bothFinished = duoRitualFinished[0] && duoRitualFinished[1];
                }

                shell.UpdateLayout();
                Say("шаг=правый-с-предложением right=" + preGame.LoginDuoRightLine
                    + " play=" + (preGame.LoginDuoPlayButton != null ? "видна" : "нет"));
                Assert(preGame.LoginDuoRightLine.StartsWith("Справа: похоже, вы", StringComparison.Ordinal),
                    "правый с предложением: строка начинается с «Справа: похоже, вы»",
                    "right=" + preGame.LoginDuoRightLine);
                var me = preGame.LoginDuoSideButton(1, "Это я");
                Assert(me != null, "у правого места есть «Это я»", "right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoPlayButton == null,
                    "до «Это я» кнопки «Играть вдвоём» нет", "right=" + preGame.LoginDuoRightLine);
                me?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.LoginDuoPlayButton != null,
                    "после «Это я» кнопка «Играть вдвоём» появилась",
                    "right=" + preGame.LoginDuoRightLine);

                // 10: «Выбрать профиль» правого (T107c2): «Назад» с экрана профилей возвращает
                // на вход вдвоём с сохранёнными строками; выбор «Гость» закрепляет его за правым местом
                duoDemoMatchKind = DuoDemoMatchKind.RightNoMatch;
                ShowLogin();
                bothFinished = false;
                for (var spent = 0.0; spent < RitualDemoLimitSec && !bothFinished; spent += step)
                {
                    StepRitualDuo(step);
                    bothFinished = duoRitualFinished[0] && duoRitualFinished[1];
                }

                shell.UpdateLayout();
                preGame.LoginDuoSideButton(1, "Выбрать профиль")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Profiles,
                    "«Выбрать профиль» правого открыл «Кто играет»", "screen=" + preGame.CurrentScreen);
                var rightLineBefore = preGame.LoginDuoRightLine;
                var profilesBack = FindButtonByText(preGame.GestureRoot!, "‹ Назад"); // шапка, экран возврата вход
                Assert(profilesBack != null, "«‹ Назад» шапки найдена на «Кто играет»",
                    "screen=" + preGame.CurrentScreen);
                profilesBack!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Say("шаг=назад screen=" + preGame.CurrentScreen + " right=" + preGame.LoginDuoRightLine);
                Assert(preGame.CurrentScreen == PreGameScreen.Login && preGame.LoginDuoMode
                        && preGame.LoginDuoRightLine == rightLineBefore,
                    "«Назад» с экрана профилей вернул на вход вдвоём с сохранёнными строками",
                    "screen=" + preGame.CurrentScreen + ", duoMode=" + preGame.LoginDuoMode
                    + ", right=" + preGame.LoginDuoRightLine + " (до: " + rightLineBefore + ")");
                preGame.LoginDuoSideButton(1, "Выбрать профиль")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                SelectProfile(profiles.Profiles.First(p => p.Name == "Гость").Id); // как клик «Выбрать» (образец — pregame)
                shell.UpdateLayout();
                Say("шаг=выбран-гость right=" + preGame.LoginDuoRightLine
                    + " play=" + (preGame.LoginDuoPlayButton != null ? "видна" : "нет"));
                Assert(preGame.LoginDuoRightLine == "Справа: Гость",
                    "выбранный «Гость» закрепился за правым местом",
                    "right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoPlayButton != null,
                    "с профилями обоих мест «Играть вдвоём» появилась",
                    "right=" + preGame.LoginDuoRightLine);

                // 11: попытка вдвоём в игре без сенсора (trial-duel, раздел 4, T107d, часть 2):
                // «Играть вдвоём» — библиотека, карточка записи, «Старт» — игра; попытка с нуля
                // клавишей R, по образцу регрессий music и ui
                preGame.LoginDuoPlayButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Say("шаг=игра-вдвоём-вход duo=" + duo + " screen=" + preGame.CurrentScreen
                    + " stage=" + stage);
                Assert(duo && playersCount == 2 && preGame.CurrentScreen == PreGameScreen.Menu,
                    "«Играть вдвоём» открыл главное меню перед попыткой",
                    "duo=" + duo + ", playersCount=" + playersCount.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen);
                OpenRecord(opts.Seq);
                var cardShown = await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                Assert(cardShown, "карточка записи открыта перед попыткой", "screen=" + preGame.CurrentScreen);
                // в игру — теми же шагами, что делает «Старт» карточки (StartFromCard: LoadRecord +
                // ShowPreGame(false)), но без отсчёта: в демо носитель к «Старту» ещё не открыт,
                // счёт шёл бы во время отсчёта, и «Сначала» в его конце записала бы прерванную
                // попытку; попытка стартует клавишей R, по образцу регрессий music и ui
                LoadRecord(opts.Seq);
                ShowPreGame(false);
                var mediaReady = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15));
                Say("шаг=игра stage=" + stage + " track=" + (track != null ? "загружен" : "нет")
                    + " mediaOk=" + mediaOk + " videoOk=" + videoOk);
                Assert(stage == Stage.Play && track != null && mediaReady,
                    "запись загружена, игра открыта",
                    "stage=" + stage + ", track=" + (track != null ? "загружен" : "нет")
                    + ", mediaOk=" + mediaOk + ", videoOk=" + videoOk);

                // попытка с нуля: R рестартует носитель и заново закрепляет игроков, счётчики пустые;
                // проверки идут сразу после клавиши — демо-счёт начинается с первого же тика
                SendKey(Key.R);
                Assert(ClockSeconds() < 1.0, "после старт-R время трека меньше секунды",
                    "clock=" + ClockSeconds().ToString("0.000", inv));
                Assert(duoPlayers[0].Scorer != null && duoPlayers[1].Scorer != null
                        && duoPlayers[0].LastScore == null && duoPlayers[1].LastScore == null
                        && duoPlayers[0].CoverageCount == 0 && duoPlayers[1].CoverageCount == 0
                        && !duoPlayers[0].AttemptOpen && !duoPlayers[1].AttemptOpen,
                    "попытка стартует с нуля: счётчики игроков новые, оценки и накопители пустые",
                    "scorers=" + (duoPlayers[0].Scorer != null).ToString(inv) + "/" + (duoPlayers[1].Scorer != null).ToString(inv)
                    + ", coverage=" + duoPlayers[0].CoverageCount.ToString(inv) + "/" + duoPlayers[1].CoverageCount.ToString(inv)
                    + ", open=" + duoPlayers[0].AttemptOpen + "/" + duoPlayers[1].AttemptOpen);
                Assert(duoPlayers[0].Side == PlayerSide.Left && duoPlayers[1].Side == PlayerSide.Right
                        && duoPlayers[0].BodyId == DuoDemoLeftId && duoPlayers[1].BodyId == DuoDemoRightId
                        && attemptSlots.Slots[0].Id == DuoDemoLeftId && attemptSlots.Slots[1].Id == DuoDemoRightId,
                    "стороны закреплены: Аня слева, Гость справа",
                    "left=" + duoPlayers[0].Side + "/тело " + duoPlayers[0].BodyId
                    + ", right=" + duoPlayers[1].Side + "/тело " + duoPlayers[1].BodyId
                    + ", места=" + attemptSlots.Slots[0].Id?.ToString(inv) + "/" + attemptSlots.Slots[1].Id?.ToString(inv));
                await Task.Delay(300);
                Say("шаг=старт(R) clock=" + ClockSeconds().ToString("0.000", inv)
                    + " left=" + duoPlayers[0].Name + "@" + duoPlayers[0].Side + "/тело " + duoPlayers[0].BodyId
                    + " right=" + duoPlayers[1].Name + "@" + duoPlayers[1].Side + "/тело " + duoPlayers[1].BodyId);

                // 6 секунд игры: у обоих есть оценка, итоги различаются не меньше чем на 3
                // процентных пункта (правый — эталон на 2 с раньше, T107e: сдвиг скорера с окном
                // 0.35 с отставание не догоняет)
                await Task.Delay(6000);
                var leftScore = duoPlayers[0].LastScore;
                var rightScore = duoPlayers[1].LastScore;
                Say("шаг=6-секунд left=" + (leftScore != null ? (leftScore.Total01 * 100).ToString("0.0", inv) + "%" : "нет")
                    + " right=" + (rightScore != null ? (rightScore.Total01 * 100).ToString("0.0", inv) + "%" : "нет")
                    + " clock=" + ClockSeconds().ToString("0.00", inv));
                Assert(leftScore != null && rightScore != null,
                    "через 6 секунд игры у обоих игроков есть оценка",
                    "left=" + (leftScore != null).ToString(inv) + ", right=" + (rightScore != null).ToString(inv));
                Assert(leftScore != null && rightScore != null
                        && Math.Abs(leftScore.Total01 - rightScore.Total01) >= 0.03,
                    "оценки игроков различаются не меньше чем на 3 процентных пункта",
                    "left=" + (leftScore != null ? (leftScore.Total01 * 100).ToString("0.0", inv) : "нет")
                    + "%, right=" + (rightScore != null ? (rightScore.Total01 * 100).ToString("0.0", inv) : "нет") + "%");

                // часть 3, игровой экран на три части, попытка ещё идёт (trial-duel, S4-S6, T107e):
                // duoViews вместо views, ширины колонок DuoLayout, метки зон с именами и процентами
                shell.UpdateLayout();
                var leftWidth = duoLeftZone.ActualWidth;
                var centerWidth = duoCenter.ActualWidth;
                var rightWidth = duoRightZone.ActualWidth;
                var areaWidth = duoViews.ActualWidth;
                Say("шаг=три-колонки duoViews=" + duoViews.Visibility + " left=" + leftWidth.ToString("0.0", inv)
                    + " center=" + centerWidth.ToString("0.0", inv) + " right=" + rightWidth.ToString("0.0", inv)
                    + " area=" + areaWidth.ToString("0.0", inv)
                    + " метки=" + game.ZoneScoreLine(0) + " / " + game.ZoneScoreLine(1));
                Assert(duoViews.Visibility == Visibility.Visible && views.Visibility == Visibility.Collapsed
                        && areaWidth > 100,
                    "на игровом экране вдвоём сетка трёх колонок вместо views",
                    "duoViews=" + duoViews.Visibility + ", views=" + views.Visibility
                    + ", area=" + areaWidth.ToString("0.0", inv));
                Assert(Math.Abs(leftWidth - centerWidth) <= 1.0 && Math.Abs(centerWidth - rightWidth) <= 1.0
                        && Math.Abs((leftWidth + centerWidth + rightWidth) - areaWidth) <= 1.0,
                    "ширины трёх частей равны в пределах 1 пикселя и в сумме дают ширину области",
                    "left=" + leftWidth.ToString("0.0", inv) + ", center=" + centerWidth.ToString("0.0", inv)
                    + ", right=" + rightWidth.ToString("0.0", inv)
                    + ", area=" + areaWidth.ToString("0.0", inv));
                if (viewCount == 2)
                {
                    // второй вид в парной игре (S131, T109zb): панель лежит в средней колонке
                    // поверх сцены, ширина — 45 процентов ширины средней колонки
                    shell.UpdateLayout();
                    Assert(ghostPanel.Parent == duoCenter && secondViewPanel.Visibility == Visibility.Visible,
                        "в парной игре панель второго вида в средней колонке",
                        "родитель-сцены=" + (ghostPanel.Parent == duoCenter ? "duoCenter" : "views")
                        + ", панель=" + secondViewPanel.Visibility);
                    var expectedPanelW = duoCenter.ActualWidth * 0.45;
                    Assert(Math.Abs(secondViewPanel.Width - expectedPanelW) <= 1.0,
                        "ширина панели второго вида — 45% ширины средней колонки",
                        "ширина=" + secondViewPanel.Width.ToString("0.0", inv)
                        + ", ожидалась=" + expectedPanelW.ToString("0.0", inv));
                    // панель второго вида поверх видео (S131, S132, T109zg): отдельный ребёнок
                    // средней колонки, по порядку наложения выше панели видео и видима; не выше
                    // трети высоты колонки, в правом нижнем углу — призраков игроков боковых
                    // зон не закрывает
                    Assert(secondViewPanel.Parent == duoCenter
                            && duoCenter.Children.IndexOf(secondViewPanel) > duoCenter.Children.IndexOf(videoPanel)
                            && secondViewPanel.Visibility == Visibility.Visible,
                        "в парной игре панель второго вида в средней колонке поверх панели видео",
                        "родитель=" + (secondViewPanel.Parent == duoCenter
                            ? "duoCenter"
                            : secondViewPanel.Parent?.GetType().Name ?? "null")
                        + ", порядок=" + duoCenter.Children.IndexOf(secondViewPanel).ToString(inv) + ">"
                        + duoCenter.Children.IndexOf(videoPanel).ToString(inv)
                        + ", панель=" + secondViewPanel.Visibility);
                    Assert(secondViewPanel.Height <= duoCenter.ActualHeight / 3.0 + 1.0,
                        "панель второго вида не выше трети высоты средней колонки",
                        "высота=" + secondViewPanel.Height.ToString("0.0", inv) + ", треть="
                        + (duoCenter.ActualHeight / 3.0).ToString("0.0", inv));
                    Say("шаг=второй-вид-вдуо панель=" + secondViewPanel.Visibility
                        + " ширина=" + secondViewPanel.Width.ToString("0.0", inv)
                        + " центр=" + duoCenter.ActualWidth.ToString("0.0", inv)
                        + " media2Ok=" + media2Ok + " второй=" + secondViewCorrections.ToString(inv));
                }
                var leftPct = Math.Round((duoPlayers[0].LastScore?.Running01 ?? 0) * 100);
                var rightPct = Math.Round((duoPlayers[1].LastScore?.Running01 ?? 0) * 100);
                Assert(game.ZoneScoreLine(0).Contains("Аня")
                        && Regex.IsMatch(game.ZoneScoreLine(0), @"\d+%")
                        && game.ZoneScoreLine(1).Contains("Гость")
                        && Regex.IsMatch(game.ZoneScoreLine(1), @"\d+%")
                        && Math.Abs(leftPct - rightPct) >= 3,
                    "над зонами имена и проценты, различаются не меньше чем на 3 процентных пункта",
                    "left=" + game.ZoneScoreLine(0) + ", right=" + game.ZoneScoreLine(1)
                    + ", пункты=" + Math.Abs(leftPct - rightPct).ToString("0", inv));

                // часть 4, T107f: плашка «Совпадение» шапки скрыта вдвоём, верх призрака эталона
                // в зоне не срезан краем холста и отстоит от верха не меньше чем на 4 пикселя
                // (запись с видео)
                var videoZoneLeftBounds = zoneGhostLeft.ReferenceBounds();
                var videoZoneRightBounds = zoneGhostRight.ReferenceBounds();
                Say("шаг=плашка-и-масштаб plate=" + game.ScorePlateElement.Visibility
                    + " верх-л=" + (videoZoneLeftBounds.IsEmpty ? "нет" : videoZoneLeftBounds.Top.ToString("0.0", inv))
                    + " верх-п=" + (videoZoneRightBounds.IsEmpty ? "нет" : videoZoneRightBounds.Top.ToString("0.0", inv))
                    + " высота-зоны=" + zoneGhostLeft.ActualHeight.ToString("0.0", inv));
                Assert(game.ScorePlateElement.Visibility == Visibility.Collapsed,
                    "в игре вдвоём плашка «Совпадение» шапки скрыта",
                    "plate=" + game.ScorePlateElement.Visibility);
                Assert(!videoZoneLeftBounds.IsEmpty && !videoZoneRightBounds.IsEmpty
                        && videoZoneLeftBounds.Top >= 4 && videoZoneRightBounds.Top >= 4,
                    "верх призрака эталона в зоне ниже верха холста не меньше чем на 4 пикселя (с видео)",
                    "left=" + (videoZoneLeftBounds.IsEmpty ? "нет" : videoZoneLeftBounds.Top.ToString("0.0", inv))
                    + ", right=" + (videoZoneRightBounds.IsEmpty ? "нет" : videoZoneRightBounds.Top.ToString("0.0", inv)));

                // итог вдвоём: конец движения тем же путём, что у регрессии music (перемотка к
                // последнему кадру эталона — MediaEnded — FinishPlayback)
                var lastT = track!.Frames[track.Frames.Count - 1].TSec;
                media.Position = TimeSpan.FromSeconds(Math.Max(0.0, lastT - 0.5));
                var finished = await WaitFor(() => finalShown, TimeSpan.FromSeconds(10));
                Say("шаг=итог finalShown=" + finalShown + " clock=" + ClockSeconds().ToString("0.00", inv)
                    + " эталон=" + lastT.ToString("0.00", inv));
                Assert(finished, "конец движения показывает итог вдвоём",
                    "finalShown=" + finalShown + ", clock=" + ClockSeconds().ToString("0.00", inv)
                    + ", эталон=" + lastT.ToString("0.00", inv));
                var leftTotal = (duoPlayers[0].LastScore!.Total01 * 100).ToString("0", inv) + "%";
                var rightTotal = (duoPlayers[1].LastScore!.Total01 * 100).ToString("0", inv) + "%";
                Say("шаг=итог-колонки left=" + leftTotal + " (" + game.DuoColumnName(0) + ") right="
                    + rightTotal + " (" + game.DuoColumnName(1) + ")");
                Assert(!string.Equals(leftTotal, rightTotal, StringComparison.Ordinal)
                        && game.DuoColumnName(0) == "Аня" && game.DuoColumnName(1) == "Гость"
                        && game.DuoColumnBig(0) == leftTotal && game.DuoColumnBig(1) == rightTotal,
                    "карточка итога содержит два имени и два различающихся итога",
                    "left=" + game.DuoColumnName(0) + " " + game.DuoColumnBig(0)
                    + ", right=" + game.DuoColumnName(1) + " " + game.DuoColumnBig(1));
                Assert(HasText(game.Overlay, "Аня") && HasText(game.Overlay, "Гость")
                        && HasText(game.Overlay, leftTotal) && HasText(game.Overlay, rightTotal),
                    "колонки итога показаны в оверлее",
                    "Аня=" + HasText(game.Overlay, "Аня").ToString(inv)
                    + ", Гость=" + HasText(game.Overlay, "Гость").ToString(inv)
                    + ", left=" + HasText(game.Overlay, leftTotal).ToString(inv)
                    + ", right=" + HasText(game.Overlay, rightTotal).ToString(inv));
                Assert(HasText(finalCard, "Аня") && HasText(finalCard, leftTotal)
                        && HasText(finalCard, rightTotal),
                    "отладочная карточка показывает те же две колонки",
                    "Аня=" + HasText(finalCard, "Аня").ToString(inv)
                    + ", left=" + HasText(finalCard, leftTotal).ToString(inv)
                    + ", right=" + HasText(finalCard, rightTotal).ToString(inv));

                // выход в главное меню тем же путём, что кнопка «К трекам» финальной карточки (S140)
                FindButtonByText(game.Overlay, "К трекам")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var backInMenu = await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Menu && stage == Stage.PreGame, TimeSpan.FromSeconds(3));
                Say("шаг=к-трекам screen=" + preGame.CurrentScreen + " stage=" + stage);
                Assert(backInMenu, "выход в главное меню тем же путём, что кнопка «К трекам»",
                    "screen=" + preGame.CurrentScreen + ", stage=" + stage);

                // история временного хранилища: два файла <id>.jsonl, по одной записи, профили разные
                // (запись mLO5 длится 7 секунд — оконченная попытка пишется без правила трети)
                var duoHistoryDir = Path.Combine(Path.GetDirectoryName(profilesPath)!, "history");
                var leftId = duoPlayers[0].ProfileId;
                var rightId = duoPlayers[1].ProfileId;
                var leftFile = Path.Combine(duoHistoryDir, leftId + ".jsonl");
                var rightFile = Path.Combine(duoHistoryDir, rightId + ".jsonl");
                var leftLines = File.Exists(leftFile) ? File.ReadAllLines(leftFile) : Array.Empty<string>();
                var rightLines = File.Exists(rightFile) ? File.ReadAllLines(rightFile) : Array.Empty<string>();
                Say("шаг=история left=" + (File.Exists(leftFile) ? leftLines.Length.ToString(inv) : "нет")
                    + " right=" + (File.Exists(rightFile) ? rightLines.Length.ToString(inv) : "нет")
                    + " id-л=" + leftId + " id-п=" + rightId);
                Assert(leftId != rightId && File.Exists(leftFile) && File.Exists(rightFile)
                        && leftLines.Length == 1 && rightLines.Length == 1,
                    "в истории два файла профилей с одной записью каждый",
                    "id разные=" + (leftId != rightId).ToString(inv)
                    + ", left=" + (File.Exists(leftFile) ? leftLines.Length.ToString(inv) : "нет")
                    + ", right=" + (File.Exists(rightFile) ? rightLines.Length.ToString(inv) : "нет"));
                Assert(leftId == profiles.Profiles.First(p => p.Name == "Аня").Id
                        && rightId == profiles.Profiles.First(p => p.Name == "Гость").Id,
                    "файлы истории названы идентификаторами профилей игроков",
                    "left=Аня? " + (leftId == profiles.Profiles.First(p => p.Name == "Аня").Id).ToString(inv)
                    + ", right=Гость? " + (rightId == profiles.Profiles.First(p => p.Name == "Гость").Id).ToString(inv));

                // 12: одиночная попытка при playersCount 1 (S11, T107d): два счётчика не заводятся,
                // история не растёт — запись одна, у каждого профиля своя
                OpenRecord(opts.Seq);
                await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                preGame.PlayersOneButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Say("шаг=игроки-1 playersCount=" + playersCount.ToString(inv));
                Assert(playersCount == 1, "переключатель «Один» ставит playersCount 1",
                    "playersCount=" + playersCount.ToString(inv));
                var leftScorerBefore = duoPlayers[0].Scorer;
                var rightScorerBefore = duoPlayers[1].Scorer;
                var leftLastBefore = duoPlayers[0].LastScore;
                var rightLastBefore = duoPlayers[1].LastScore;
                LoadRecord(opts.Seq); // в игру теми же шагами, что «Старт» карточки, без отсчёта (см. шаг 11)
                ShowPreGame(false);
                var inGameSolo = await WaitFor(() => stage == Stage.Play && track != null, TimeSpan.FromSeconds(12));
                SendKey(Key.R);
                await Task.Delay(2000);
                shell.UpdateLayout();
                Say("шаг=соло-попытка stage=" + stage + " clock=" + ClockSeconds().ToString("0.00", inv)
                    + " leftScorer=" + ReferenceEquals(duoPlayers[0].Scorer, leftScorerBefore).ToString(inv)
                    + " rightScorer=" + ReferenceEquals(duoPlayers[1].Scorer, rightScorerBefore).ToString(inv)
                    + " duoViews=" + duoViews.Visibility);
                Assert(inGameSolo && ReferenceEquals(duoPlayers[0].Scorer, leftScorerBefore)
                        && ReferenceEquals(duoPlayers[1].Scorer, rightScorerBefore)
                        && ReferenceEquals(duoPlayers[0].LastScore, leftLastBefore)
                        && ReferenceEquals(duoPlayers[1].LastScore, rightLastBefore),
                    "в одиночной попытке два счётчика не заводятся",
                    "stage=" + stage
                    + ", счётчики=" + ReferenceEquals(duoPlayers[0].Scorer, leftScorerBefore).ToString(inv)
                    + "/" + ReferenceEquals(duoPlayers[1].Scorer, rightScorerBefore).ToString(inv)
                    + ", оценки=" + ReferenceEquals(duoPlayers[0].LastScore, leftLastBefore).ToString(inv)
                    + "/" + ReferenceEquals(duoPlayers[1].LastScore, rightLastBefore).ToString(inv));
                Assert(duoViews.Visibility == Visibility.Collapsed && views.Visibility == Visibility.Visible,
                    "в одиночной игре боковых зон нет: views вместо сетки трёх колонок",
                    "duoViews=" + duoViews.Visibility + ", views=" + views.Visibility);
                Assert(game.ScorePlateElement.Visibility == Visibility.Visible,
                    "в одиночной попытке плашка «Совпадение» шапки видна",
                    "plate=" + game.ScorePlateElement.Visibility);
                BackToLibrary(); // тот же путь, что «К трекам»
                var leftLinesSolo = File.Exists(leftFile) ? File.ReadAllLines(leftFile) : Array.Empty<string>();
                var rightLinesSolo = File.Exists(rightFile) ? File.ReadAllLines(rightFile) : Array.Empty<string>();
                Say("шаг=соло-история open=" + attemptOpen + " left=" + leftLinesSolo.Length
                    + " right=" + rightLinesSolo.Length + " screen=" + preGame.CurrentScreen);
                Assert(!attemptOpen && leftLinesSolo.Length == 1 && rightLinesSolo.Length == 1,
                    "история при одиночной попытке не растёт: запись одна — у каждого профиля",
                    "attemptOpen=" + attemptOpen + ", left=" + leftLinesSolo.Length.ToString(inv)
                    + ", right=" + rightLinesSolo.Length.ToString(inv));

                // 13: игровая попытка вдвоём на записи без видео (trial-duel, S4-S5, T107e):
                // в центре призрак эталона без призрака пользователя, обе зоны на месте.
                // Видимую проверку центра делает снимок game-duo-no-video.png (раздел 5 спеки).
                // Запись без видео — gLO_sFM_cAll_d14_mLO1_ch09 («Танцор 14 · без видео»,
                // так же её использует регрессия каталога); у mLO1_ch01 из брифа видеофайл
                // есть в data/aist/video/10M, она запись С видео
                OpenRecord(opts.Seq);
                await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                preGame.PlayersTwoButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                const string noVideoSeq = "gLO_sFM_cAll_d14_mLO1_ch09";
                LoadRecord(noVideoSeq);
                ShowPreGame(false);
                var noVideoReady = await WaitFor(() => stage == Stage.Play && track != null, TimeSpan.FromSeconds(12));
                SendKey(Key.R);
                await Task.Delay(2000);
                shell.UpdateLayout();
                var noVideoBounds = ghost.ReferenceBounds();
                Say("шаг=без-видео videoOk=" + videoOk + " duoViews=" + duoViews.Visibility
                    + " videoPanel=" + videoPanel.Visibility + " ghostPanel=" + ghostPanel.Visibility
                    + " эталон=" + (!noVideoBounds.IsEmpty).ToString(inv)
                    + " метки=" + game.ZoneScoreLine(0) + " / " + game.ZoneScoreLine(1));
                Assert(noVideoReady && !videoOk,
                    "запись без видео загружена", "videoOk=" + videoOk + ", stage=" + stage);
                Assert(!noVideoBounds.IsEmpty,
                    "в центре призрак эталона", "bounds=" + noVideoBounds.ToString(inv));
                Assert(duoViews.Visibility == Visibility.Visible
                        && duoLeftZone.Visibility == Visibility.Visible
                        && duoRightZone.Visibility == Visibility.Visible
                        && ghostPanel.Visibility == Visibility.Visible
                        && videoPanel.Visibility == Visibility.Collapsed,
                    "обе зоны на месте, в центре сцена с эталоном вместо видео",
                    "duoViews=" + duoViews.Visibility
                    + ", зоны=" + duoLeftZone.Visibility + "/" + duoRightZone.Visibility
                    + ", центр=" + ghostPanel.Visibility + "/" + videoPanel.Visibility);
                if (viewCount == 2)
                {
                    // второй вид у записи без видео (S133, T109zb): второй призрак под углом
                    // второй камеры, носитель второго вида не открывается
                    Assert(secondViewPanel.Visibility == Visibility.Visible
                            && media2.Visibility == Visibility.Collapsed
                            && secondGhost.Visibility == Visibility.Visible
                            && !media2Ok && currentVideoFile2 == null,
                        "у записи без видео второй вид — призрак второй камеры",
                        "панель=" + secondViewPanel.Visibility + ", media2=" + media2.Visibility
                        + ", призрак=" + secondGhost.Visibility + ", media2Ok=" + media2Ok);
                    Assert(Math.Abs(secondGhost.CameraYawRad - YawRad(secondViewCamera)) < 1e-9,
                        "второй призрак повёрнут на камеру второго вида",
                        "yaw=" + secondGhost.CameraYawRad.ToString("0.000", inv)
                        + ", ожидался=" + YawRad(secondViewCamera).ToString("0.000", inv)
                        + ", камера=" + secondViewCamera);
                }
                Assert(game.ZoneScoreLine(0).Contains("Аня")
                        && game.ZoneScoreLine(1).Contains("Гость"),
                    "метки зон называют игроков", "left=" + game.ZoneScoreLine(0)
                    + ", right=" + game.ZoneScoreLine(1));

                // ракурсы без видео в игре вдвоём (T108b, specs/player/trial-catalog.md, раздел 13):
                // кнопка ракурса видна, выбор положения 1 поворачивает центральный эталон,
                // зоны игроков остаются фронтальными
                Assert(game.CameraButtonElement.Visibility == Visibility.Visible,
                    "кнопка ракурса видна у записи без видео", "кнопка=" + game.CameraButtonElement.Visibility);
                var zoneLeftYawBefore = zoneGhostLeft.CameraYawRad;
                var zoneRightYawBefore = zoneGhostRight.CameraYawRad;
                SwitchAngle("c01");
                shell.UpdateLayout();
                Say("шаг=ракурс-без-видео yaw=" + ghost.CameraYawRad.ToString("0.000", inv)
                    + " подпись=" + ((TextBlock)game.CameraTextElement).Text
                    + " зоны=" + zoneGhostLeft.CameraYawRad.ToString("0.000", inv)
                    + "/" + zoneGhostRight.CameraYawRad.ToString("0.000", inv));
                Assert(ghost.CameraYawRad == YawRad("c01"),
                    "выбор положения 1 поворачивает центральный эталон",
                    "yaw=" + ghost.CameraYawRad.ToString("0.000", inv) + " против " + YawRad("c01").ToString("0.000", inv));
                Assert(zoneGhostLeft.CameraYawRad == zoneLeftYawBefore && zoneGhostRight.CameraYawRad == zoneRightYawBefore,
                    "зоны игроков остались фронтальными",
                    "left=" + zoneGhostLeft.CameraYawRad.ToString("0.000", inv) + " против " + zoneLeftYawBefore.ToString("0.000", inv)
                    + ", right=" + zoneGhostRight.CameraYawRad.ToString("0.000", inv) + " против " + zoneRightYawBefore.ToString("0.000", inv));

                // часть 4, T107f: верх призрака эталона в зоне — и на записи без видео
                var noVideoZoneLeftBounds = zoneGhostLeft.ReferenceBounds();
                var noVideoZoneRightBounds = zoneGhostRight.ReferenceBounds();
                Say("шаг=масштаб-без-видео верх-л=" + (noVideoZoneLeftBounds.IsEmpty ? "нет" : noVideoZoneLeftBounds.Top.ToString("0.0", inv))
                    + " верх-п=" + (noVideoZoneRightBounds.IsEmpty ? "нет" : noVideoZoneRightBounds.Top.ToString("0.0", inv))
                    + " высота-зоны=" + zoneGhostLeft.ActualHeight.ToString("0.0", inv));
                Assert(!noVideoZoneLeftBounds.IsEmpty && !noVideoZoneRightBounds.IsEmpty
                        && noVideoZoneLeftBounds.Top >= 4 && noVideoZoneRightBounds.Top >= 4,
                    "верх призрака эталона в зоне ниже верха холста не меньше чем на 4 пикселя (без видео)",
                    "left=" + (noVideoZoneLeftBounds.IsEmpty ? "нет" : noVideoZoneLeftBounds.Top.ToString("0.0", inv))
                    + ", right=" + (noVideoZoneRightBounds.IsEmpty ? "нет" : noVideoZoneRightBounds.Top.ToString("0.0", inv)));

                // T109le: поза остановки игрока в игре вдвоём (S101, S103): синтетический кадр
                // StopPoseDemo.Pose() в трекеры игроков — срабатывание любого ставит паузу
                // с меню паузы; продолжение тем же путём, что и одному
                Assert(mediaOk, "у записи без видео открыт носитель (музыка) для паузы позой",
                    "mediaOk=" + mediaOk + ", media=" + (media.Source != null ? "есть" : "нет"));
                Say("шаг=дуо-поза интервалов=" + stopPoseIntervals.Count.ToString(inv));
                speedSlider.Value = 1.0;
                media.Position = TimeSpan.Zero;
                var duoRewound = await WaitFor(() => ClockSeconds() <= 0.3, TimeSpan.FromSeconds(3));
                Assert(duoRewound, "носитель duo на нуле перед позой остановки",
                    "clock=" + ClockSeconds().ToString("0.000", inv) + "s, paused=" + paused);
                var duoStopClock = ClockSeconds();
                stopPoseDemoFrame = StopPoseDemo.Pose();
                var duoStopFired = await WaitFor(() => paused && stopPoseRollback && pauseMenuOpen, TimeSpan.FromSeconds(10));
                Assert(duoStopFired, "поза остановки игрока вдвоём ставит паузу с меню паузы",
                    "paused=" + paused + ", откат=" + stopPoseRollback + ", menu=" + pauseMenuOpen
                    + ", интервалов=" + stopPoseIntervals.Count.ToString(inv));
                Assert(Math.Abs(stopPoseStartClock - duoStopClock) <= 0.5,
                    "отметка отката duo — часы трека на начало позы",
                    "начало=" + stopPoseStartClock.ToString("0.000", inv) + ", старт=" + duoStopClock.ToString("0.000", inv));
                shell.UpdateLayout();
                var duoMenuTargets = CollectPauseGestureTargets();
                Assert(duoMenuTargets.Count == 4 && duoMenuTargets.All(t => t.Element is Button),
                    "в меню паузы вдвоём четыре кнопки-цели жеста",
                    "целей=" + duoMenuTargets.Count.ToString(inv));
                var duoResumeButton = FindButtonByText(game.PauseMenuRoot!, "Продолжить");
                duoResumeButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // откат к началу позы (S102)
                stopPoseDemoFrame = null;
                await Task.Delay(300);
                var duoResumed = await WaitFor(() => !paused && !pauseMenuOpen, TimeSpan.FromSeconds(8));
                Assert(duoResumed, "после «Продолжить» попытка вдвоём продолжилась",
                    "paused=" + paused + ", menu=" + pauseMenuOpen);

                // 14: выбор позы для жестов при duo (S10, T107f) — функция выбора напрямую:
                // левое место занято — тело левого, левое пустое — тело правого, оба пусты — null
                var viewsBothOccupied = new[]
                {
                    new SlotView(PlayerSide.Left, 11, -0.6, 2.5, null),
                    new SlotView(PlayerSide.Right, 12, 0.6, 2.5, null),
                };
                var viewsLeftEmpty = new[]
                {
                    SlotView.Empty(PlayerSide.Left),
                    new SlotView(PlayerSide.Right, 12, 0.6, 2.5, null),
                };
                var viewsBothEmpty = new[]
                {
                    SlotView.Empty(PlayerSide.Left),
                    SlotView.Empty(PlayerSide.Right),
                };
                Say("шаг=жесты-выбор оба=" + GestureBodyIdForDuo(viewsBothOccupied)?.ToString(inv)
                    + " лев-пуст=" + GestureBodyIdForDuo(viewsLeftEmpty)?.ToString(inv)
                    + " оба-пуст=" + (GestureBodyIdForDuo(viewsBothEmpty)?.ToString(inv) ?? "null"));
                Assert(GestureBodyIdForDuo(viewsBothOccupied) == 11
                        && GestureBodyIdForDuo(viewsLeftEmpty) == 12
                        && GestureBodyIdForDuo(viewsBothEmpty) == null,
                    "выбор позы жестов при duo: левое место занято — поза левого, левое пустое — поза правого",
                    "оба=" + GestureBodyIdForDuo(viewsBothOccupied)?.ToString(inv)
                    + ", лев-пуст=" + GestureBodyIdForDuo(viewsLeftEmpty)?.ToString(inv)
                    + ", оба-пуст=" + (GestureBodyIdForDuo(viewsBothEmpty)?.ToString(inv) ?? "null"));

                // демонстрационный кадр на полу (S12, T107f2): DemoFrameOnFloor опускает высоту
                // корня на поправку, остальные поля те же, исходный кадр не изменён (клон массивов)
                var floorBones = new double[CanonicalFrame.BoneCount * 3];
                for (var b = 0; b < floorBones.Length; b++)
                {
                    floorBones[b] = 0.01 * b - 0.12;
                }

                var floorValid = new bool[CanonicalFrame.BoneCount];
                floorValid[2] = true;
                var floorFrame = new CanonicalFrame(1.25, floorBones, floorValid,
                    0.1, 0.2, 0.3, -0.4, 0.5, 0.9, 0.7, 0.05, new double[] { 1, 0, 0, 0, 1, 0, 0, 0, 1 });
                var onFloor = DemoFrameOnFloor(floorFrame, 0.4);
                var onFloorBonesSame = onFloor.Bones.SequenceEqual(floorFrame.Bones)
                    && onFloor.BoneValid.SequenceEqual(floorFrame.BoneValid);
                onFloor.Bones[0] += 5; // правка копии не должна задеть исходный кадр
                Say("шаг=демо-пол корень=" + onFloor.RootHeight.ToString("0.000", inv)
                    + " исходник=" + floorFrame.RootHeight.ToString("0.000", inv)
                    + " кости-те-же=" + onFloorBonesSame.ToString(inv)
                    + " исходник-цел=" + (floorFrame.Bones[0] == floorBones[0]).ToString(inv));
                Assert(Math.Abs(onFloor.RootHeight - (floorFrame.RootHeight - 0.4)) < 1e-9
                        && onFloor.TSec == floorFrame.TSec
                        && onFloor.RootForward == floorFrame.RootForward
                        && onFloor.RootSide == floorFrame.RootSide
                        && onFloor.HeadingRad == floorFrame.HeadingRad
                        && onFloor.TorsoLeanRad == floorFrame.TorsoLeanRad
                        && onFloorBonesSame
                        && floorFrame.Bones[0] == floorBones[0],
                    "DemoFrameOnFloor: высота корня минус поправка, остальные поля те же, исходный кадр не изменён",
                    "корень=" + onFloor.RootHeight.ToString("0.000", inv)
                    + ", исходник=" + floorFrame.RootHeight.ToString("0.000", inv)
                    + ", кости-те-же=" + onFloorBonesSame.ToString(inv)
                    + ", исходник-цел=" + (floorFrame.Bones[0] == floorBones[0]).ToString(inv));

                // 15: потеря и возврат игрока (S8, T107f, часть 4): новая попытка вдвоём, оба
                // с оценкой, правое демонстрационное тело убирается — сразу подсказки нет,
                // через полторы секунды подсказка видна, процент и накопитель правого заморожены,
                // накопитель левого растёт; возврат с новым идентификатором — подсказка скрыта,
                // оценка правого обновляется, попытка продолжается (попытка не началась заново)
                OpenRecord(opts.Seq);
                await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                preGame.PlayersTwoButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                LoadRecord(opts.Seq); // в игру теми же шагами, что «Старт» карточки, без отсчёта (см. шаг 11)
                ShowPreGame(false);
                var lossReady = await WaitFor(() => stage == Stage.Play && track != null, TimeSpan.FromSeconds(12));
                SendKey(Key.R);
                await Task.Delay(2500); // оба игрока с оценкой
                var lossPrepared = duoPlayers[0].LastScore != null && duoPlayers[1].LastScore != null;
                // поправка пола на демонстрационном кадре (T107f2): поза левого игрока — эталон
                // в текущий момент, его кадр — тот же кадр с корнем минус referenceGroundShift;
                // замер на начале шага потери, когда оба игрока уже с оценкой
                var floorShiftMeasured = track!.Sample(duoPlayers[0].LastScoredT).RootHeight
                    - duoPlayers[0].LastFrame!.RootHeight;
                Say("шаг=поправка-пола поле=" + referenceGroundShift.ToString("0.000000", inv)
                    + " замер=" + floorShiftMeasured.ToString("0.000000", inv)
                    + " t=" + duoPlayers[0].LastScoredT.ToString("0.00", inv));
                Assert(Math.Abs(floorShiftMeasured - referenceGroundShift) < 1e-6,
                    "демонстрационный кадр игрока на полу: высота корня меньше эталона на поправку пола",
                    "замер=" + floorShiftMeasured.ToString("0.000000", inv)
                    + ", поле=" + referenceGroundShift.ToString("0.000000", inv));
                var rightScoreFrozen = duoPlayers[1].LastScore;
                var rightCovFrozen = duoPlayers[1].CoverageCount;
                var leftCovBeforeLoss = duoPlayers[0].CoverageCount;
                SetDuoDemoRightBody(null); // правое тело убрано (S8, T107f)
                await Task.Delay(300); // сразу после пропажи: меньше секунды
                shell.UpdateLayout();
                Say("шаг=потеря-сразу stage=" + stage + " clock=" + ClockSeconds().ToString("0.00", inv)
                    + " готов=" + lossReady + "/" + lossPrepared
                    + " подсказка-п=" + game.ZoneHintElement(1).Visibility
                    + " метка-п=" + game.ZoneScoreLine(1));
                Assert(lossReady && lossPrepared,
                    "перед потерей у обоих игроков есть оценка",
                    "готов=" + lossReady + ", оценки=" + lossPrepared);
                Assert(game.ZoneHintElement(1).Visibility == Visibility.Collapsed,
                    "сразу после пропажи подсказки правого нет",
                    "подсказка=" + game.ZoneHintElement(1).Visibility);
                await Task.Delay(1500); // место правого пустеет дольше секунды
                shell.UpdateLayout();
                Say("шаг=потеря-через-1.5с clock=" + ClockSeconds().ToString("0.00", inv)
                    + " подсказка-п=" + game.ZoneHintElement(1).Visibility
                    + " метка-п=" + game.ZoneScoreLine(1)
                    + " покрытие=" + duoPlayers[0].CoverageCount.ToString(inv) + "/" + duoPlayers[1].CoverageCount.ToString(inv));
                Assert(game.ZoneHintElement(1).Visibility == Visibility.Visible,
                    "через полторы секунды пустого места подсказка правого видна",
                    "подсказка=" + game.ZoneHintElement(1).Visibility);
                Assert(ReferenceEquals(duoPlayers[1].LastScore, rightScoreFrozen)
                        && duoPlayers[1].CoverageCount == rightCovFrozen,
                    "процент правого замирает, накопитель покрытия правого не растёт",
                    "оценка та же=" + ReferenceEquals(duoPlayers[1].LastScore, rightScoreFrozen).ToString(inv)
                    + ", покрытие-п=" + duoPlayers[1].CoverageCount.ToString(inv)
                    + " (до: " + rightCovFrozen.ToString(inv) + ")");
                Assert(duoPlayers[0].CoverageCount > leftCovBeforeLoss,
                    "накопитель покрытия левого растёт",
                    "покрытие-л=" + duoPlayers[0].CoverageCount.ToString(inv)
                    + " (до потери: " + leftCovBeforeLoss.ToString(inv) + ")");
                SetDuoDemoRightBody(DuoDemoReturnId); // возврат с новым идентификатором (S8, T107f)
                var leftCovAtReturn = duoPlayers[0].CoverageCount;
                var clockAtReturn = ClockSeconds();
                await Task.Delay(1000);
                shell.UpdateLayout();
                Say("шаг=возврат clock=" + ClockSeconds().ToString("0.00", inv)
                    + " подсказка-п=" + game.ZoneHintElement(1).Visibility
                    + " метка-п=" + game.ZoneScoreLine(1)
                    + " тело-п=" + attemptSlots.Slots[1].Id?.ToString(inv)
                    + " покрытие=" + duoPlayers[0].CoverageCount.ToString(inv) + "/" + duoPlayers[1].CoverageCount.ToString(inv));
                Assert(game.ZoneHintElement(1).Visibility == Visibility.Collapsed
                        && attemptSlots.Slots[1].Id == DuoDemoReturnId,
                    "после возврата тела с новым идентификатором подсказка скрыта, место держит новое тело",
                    "подсказка=" + game.ZoneHintElement(1).Visibility
                    + ", тело=" + attemptSlots.Slots[1].Id?.ToString(inv));
                Assert(!ReferenceEquals(duoPlayers[1].LastScore, rightScoreFrozen)
                        && duoPlayers[1].CoverageCount > rightCovFrozen,
                    "оценка правого снова обновляется, покрытие растёт",
                    "оценка новая=" + (!ReferenceEquals(duoPlayers[1].LastScore, rightScoreFrozen)).ToString(inv)
                    + ", покрытие-п=" + duoPlayers[1].CoverageCount.ToString(inv)
                    + " (до потери: " + rightCovFrozen.ToString(inv) + ")");
                Assert(duoPlayers[0].CoverageCount > leftCovAtReturn && ClockSeconds() > clockAtReturn,
                    "попытка не началась заново: накопитель левого не обнулился, время трека не сбросилось",
                    "покрытие-л=" + duoPlayers[0].CoverageCount.ToString(inv)
                    + " (на возврате: " + leftCovAtReturn.ToString(inv) + ")"
                    + ", clock=" + ClockSeconds().ToString("0.00", inv)
                    + " (на возврате: " + clockAtReturn.ToString("0.00", inv) + ")");

                // 16: «Сначала» при отсутствующем игроке (S8, T107f2): StartDuoAttempt обнуляет
                // LostSinceSec, поэтому сразу после перезапуска подсказки нет, через полторы
                // секунды она видна; время пустоты места EmptySinceSec переживает «Сначала» —
                // по нему подсказка горела бы сразу или не успевала за короткий трек.
                // Часы трека после R идут с нуля, запись 7 с — проверки успевают
                SendKey(Key.R); // попытка с начала
                SetDuoDemoRightBody(null); // правый игрок отсутствует с самого начала попытки
                await Task.Delay(300); // сразу после «Сначала»: потери меньше секунды
                shell.UpdateLayout();
                Say("шаг=сначала-сразу clock=" + ClockSeconds().ToString("0.00", inv)
                    + " подсказка-п=" + game.ZoneHintElement(1).Visibility
                    + " потеря-п=" + (duoPlayers[1].LostSinceSec?.ToString("0.00", inv) ?? "null"));
                Assert(game.ZoneHintElement(1).Visibility == Visibility.Collapsed,
                    "сразу после «Сначала» при отсутствующем игроке подсказка правого скрыта",
                    "подсказка=" + game.ZoneHintElement(1).Visibility
                    + ", потеря-п=" + (duoPlayers[1].LostSinceSec?.ToString("0.00", inv) ?? "null"));
                await Task.Delay(1500); // потеря правого игрока дольше секунды
                shell.UpdateLayout();
                Say("шаг=сначала-через-1.5с clock=" + ClockSeconds().ToString("0.00", inv)
                    + " подсказка-п=" + game.ZoneHintElement(1).Visibility
                    + " потеря-п=" + (duoPlayers[1].LostSinceSec?.ToString("0.00", inv) ?? "null"));
                Assert(game.ZoneHintElement(1).Visibility == Visibility.Visible,
                    "через полторы секунды после «Сначала» подсказка правого видна",
                    "подсказка=" + game.ZoneHintElement(1).Visibility
                    + ", потеря-п=" + (duoPlayers[1].LostSinceSec?.ToString("0.00", inv) ?? "null"));
                SetDuoDemoRightBody(DuoDemoRightId); // демонстрация возвращается к исходным телам
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс duo: PASS."
                : "Регресс duo: FAIL — " + failures[0]);
            File.AppendAllLines(RepoPath("data/preview/trial-regress-duo.log"), log);
            Close();
        }

        /// <summary>
        /// Регрессионный сценарий каталога (specs/player/trial-catalog.md, разделы 8-11, T96,
        /// --regress catalog), один запуск окна: окно стартует сразу на библиотеке, вкладка «Базовые»
        /// (сетка из шести карточек, колонка стилей, шапка), вкладка «Продвинутые», карточка «Связка 1»
        /// с рядом из трёх исполнений, смена исполнения на запись без видео (раскладка сцены без
        /// видео, кнопка и подпись ракурса видны, кольцо из девяти положений, выбор положения 1
        /// поворачивает сцену — T108b), запуск, запись с видео (раскладка в две колонки, ракурсы
        /// видны), карточка связки по строке таблицы показателей, голос («связка N» и вкладки класса).
        /// Каждый шаг пишет в лог data/preview/trial-regress-catalog.log; клики идут по реальным
        /// событиям кнопок и карточек, звук — FeedFixture по manifest.json. Выход: окно закрывается,
        /// вердикт — в логе и статусе.
        /// </summary>
        /// <summary>Путь регрессии к записям стиля по новому дереву (S140, T109lb): из главного меню
        /// «Танцевать» открывает стиль, кнопка стиля (с листанием «›», если стиль не на первой
        /// странице) открывает его записи.</summary>
        private void OpenStyleFromMenu(string genreName)
        {
            if (preGame.CurrentScreen != PreGameScreen.Menu)
            {
                preGame.Show(PreGameScreen.Menu);
            }

            shell.UpdateLayout();
            FindButtonByText(preGame.Root, "Танцевать")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            shell.UpdateLayout();
            var styleButton = FindButtonByText(preGame.Root, genreName);
            // листание страницами по пять (редакция 3): стиль ищем по страницам, пока не найдём
            while (styleButton == null && preGame.StylesPage + 1 < preGame.StylesPageCount)
            {
                preGame.TurnStylesPage(1);
                shell.UpdateLayout();
                styleButton = FindButtonByText(preGame.Root, genreName);
            }

            styleButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            shell.UpdateLayout();
        }

        private async Task RunCatalogRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new List<string>();
            var failures = new List<string>();
            void Say(string line) => log.Add("[" + DateTime.Now.ToString("HH:mm:ss.fff", inv) + "] " + line);
            void Assert(bool ok, string name, string detail)
            {
                Say("ASSERT " + name + ": " + (ok ? "PASS" : "FAIL") + " (" + detail + ")");
                if (!ok)
                {
                    failures.Add(name + " (" + detail + ")");
                }
            }

            string Tr() => track == null ? "null" : "загружен";
            Say("regress catalog: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");

            // длительность и звёзды записи из таблицы показателей, текстом (T96, раздел 10);
            // записи со строкой нет — прочерки
            string DurationFromStatsTable(string seq)
            {
                foreach (var line in File.ReadAllLines(RepoPath("data/derived/trial/stats.tsv")))
                {
                    var parts = line.Split('\t');
                    if (parts.Length > 10 && parts[0] == seq
                        && double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out var sec))
                    {
                        var total = (int)Math.Round(sec);
                        return total / 60 + ":" + (total % 60).ToString("00", inv);
                    }
                }

                return "—";
            }

            string StarsFromStatsTable(string seq)
            {
                foreach (var line in File.ReadAllLines(RepoPath("data/derived/trial/stats.tsv")))
                {
                    var parts = line.Split('\t');
                    if (parts.Length > 10 && parts[0] == seq)
                    {
                        return parts[10];
                    }
                }

                return "—";
            }

            string DurationSecFromStatsTable(string seq)
            {
                foreach (var line in File.ReadAllLines(RepoPath("data/derived/trial/stats.tsv")))
                {
                    var parts = line.Split('\t');
                    if (parts.Length > 10 && parts[0] == seq)
                    {
                        return parts[5];
                    }
                }

                return "—";
            }

            // клик по карточке библиотеки по её реальному пути: рамка карточки ловит MouseLeftButtonDown (T96)
            void OpenCard(Border? card)
            {
                card?.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
                {
                    RoutedEvent = UIElement.MouseLeftButtonDownEvent,
                });
            }

            bool IsSelected(Button? button) => button != null
                && button.Background is SolidColorBrush brush && brush.Color == GameStyle.AccentColor;

            // первая кнопка с текстом на таком начале: вкладка «Полные N» — число танцев своё
            // у каждого стиля, по точному тексту вкладку не найти (T101d)
            Button? FindButtonStartingWith(DependencyObject root, string prefix)
            {
                var count = VisualTreeHelper.GetChildrenCount(root);
                for (var i = 0; i < count; i++)
                {
                    var child = VisualTreeHelper.GetChild(root, i);
                    if (child is Button button)
                    {
                        var text = button.Content as string ?? (button.Content as TextBlock)?.Text;
                        if (text != null && text.StartsWith(prefix, StringComparison.Ordinal))
                        {
                            return button;
                        }
                    }

                    if (child is Visual || child is Visual3D)
                    {
                        var nested = FindButtonStartingWith(child, prefix);
                        if (nested != null)
                        {
                            return nested;
                        }
                    }
                }

                return null;
            }

            try
            {
                // 1: на входе открыты записи «Локинг»: вкладка «Базовые 6» и пять карточек в ряду
                // (T96, раздел 11; S144, T109lb)
                await Task.Delay(1000);
                shell.UpdateLayout();
                Say("шаг=старт screen=" + preGame.CurrentScreen + " genre=" + preGame.CurrentGenre
                    + " карточек=" + CountCardTitles(preGame.Root));
                Assert(preGame.CurrentScreen == PreGameScreen.Records
                    && IsSelected(FindButtonByText(preGame.Root, "Базовые 6"))
                    && !IsSelected(FindButtonByText(preGame.Root, "Продвинутые 6"))
                    && CountCardTitles(preGame.Root) == 5,
                    "на входе открыта вкладка «Базовые 6» с пятью карточками в ряду",
                    "screen=" + preGame.CurrentScreen + ", карточек=" + CountCardTitles(preGame.Root)
                    + ", базовые=" + IsSelected(FindButtonByText(preGame.Root, "Базовые 6"))
                    + ", продвинутые=" + IsSelected(FindButtonByText(preGame.Root, "Продвинутые 6")));

                // 2: «экран помещается в сетку» (S141, T109lb): целей одиннадцать (шапка 2, вкладки 3,
                // листание 1: «‹» на первой странице выключена, карточки 5), Fits истинно
                var recordTargets = CollectGestureTargets(preGame.GestureRoot!);
                var recordBounds = new Zone[recordTargets.Count];
                for (var i = 0; i < recordTargets.Count; i++)
                {
                    var targetBounds = recordTargets[i].Bounds;
                    recordBounds[i] = new Zone(targetBounds.Left, targetBounds.Top, targetBounds.Width, targetBounds.Height);
                }

                var recordZones = GestureTargetsMath.Build(recordBounds, shell.ActualWidth, shell.ActualHeight);
                Say("шаг=сетка-записи целей=" + recordTargets.Count.ToString(inv)
                    + " Fits=" + ScreenFits(recordZones, shell.ActualHeight).ToString(inv)
                    + " зоны=" + string.Join(";", recordZones.Select((z, i) => i + ":" + z.Width.ToString("0", inv) + "x" + z.Height.ToString("0", inv))));
                Assert(recordTargets.Count == 11 && ScreenFits(recordZones, shell.ActualHeight),
                    "на записях одиннадцать целей (шапка, вкладки, листание, карточки) и экран помещается в сетку",
                    "целей=" + recordTargets.Count.ToString(inv)
                    + ", Fits=" + ScreenFits(recordZones, shell.ActualHeight).ToString(inv));

                // 3: шапка записей «Записи: Локинг» (S142)
                Say("шаг=шапка text=" + preGame.HeaderText);
                Assert(preGame.HeaderText == "Записи: Локинг",
                    "шапка показывает «Записи: Локинг»", "text=" + preGame.HeaderText);

                // 4: вкладка «Продвинутые» открывается с шестью карточками: пять на первой странице (S144)
                FindButtonByText(preGame.Root, "Продвинутые 6")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                Say("шаг=продвинутые карточек=" + CountCardTitles(preGame.Root)
                    + " продвинутые=" + IsSelected(FindButtonByText(preGame.Root, "Продвинутые 6"))
                    + " страница=" + preGame.PageText);
                Assert(IsSelected(FindButtonByText(preGame.Root, "Продвинутые 6"))
                    && CountCardTitles(preGame.Root) == 5
                    && preGame.PageText == "Страница 1 из 2",
                    "вкладка «Продвинутые» открывается с пятью карточками первой страницы",
                    "карточек=" + CountCardTitles(preGame.Root)
                    + ", продвинутые=" + IsSelected(FindButtonByText(preGame.Root, "Продвинутые 6"))
                    + ", страница=" + preGame.PageText);

                // 5: карточка «Связка 1» продвинутой вкладки (S145, T109lc): три исполнения в порядке
                // CompareTakes, кнопки «‹»/«›» в ряду 2, на первом «‹» выключена, карточка показывает
                // первое (танцор 15, есть видео), строка состояния называет исполнение
                OpenCard(FindCardByTitle(preGame.Root, "Связка 1"));
                await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                shell.UpdateLayout();
                Say("шаг=карточка cardSeq=" + cardSeq + " исполнений=" + preGame.TakesCount.ToString(inv)
                    + " состояние=" + preGame.RecordStatusText);
                Assert(preGame.CurrentScreen == PreGameScreen.Record
                    && cardSeq == "gLO_sFM_cAll_d15_mLO1_ch16"
                    && preGame.TakesCount == 3
                    && preGame.TakePrevButton != null && preGame.TakeNextButton != null
                    && !preGame.TakePrevButton.IsEnabled && preGame.TakeNextButton.IsEnabled
                    && preGame.RecordStatusText.Contains("Танцор 15"),
                    "карточка «Связка 1» с тремя исполнениями, показан танцор 15, «‹» на первом выключена",
                    "screen=" + preGame.CurrentScreen + ", cardSeq=" + cardSeq
                    + ", исполнений=" + preGame.TakesCount.ToString(inv)
                    + ", ‹ вкл=" + (preGame.TakePrevButton?.IsEnabled.ToString(inv) ?? "нет")
                    + ", › вкл=" + (preGame.TakeNextButton?.IsEnabled.ToString(inv) ?? "нет")
                    + ", состояние=" + preGame.RecordStatusText);

                // 6: шаги «›» по исполнениям меняют запись карточки в порядке CompareTakes
                // (танцор 15, 13, 14), выбранное исполнение в строке состояния, на последнем «›» выключена
                preGame.TakeNextButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                var afterFirstStep = preGame.CurrentScreen == PreGameScreen.Record
                    && cardSeq == "gLO_sFM_cAll_d13_mLO1_ch02"
                    && preGame.RecordStatusText.Contains("Танцор 13");
                preGame.TakeNextButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                Say("шаг=исполнение-14 cardSeq=" + cardSeq + " состояние=" + preGame.RecordStatusText
                    + " ‹ вкл=" + (preGame.TakePrevButton?.IsEnabled.ToString(inv) ?? "нет")
                    + " › вкл=" + (preGame.TakeNextButton?.IsEnabled.ToString(inv) ?? "нет"));
                Assert(afterFirstStep
                    && cardSeq == "gLO_sFM_cAll_d14_mLO1_ch09"
                    && preGame.RecordStatusText.Contains("Танцор 14")
                    && preGame.TakePrevButton != null && preGame.TakePrevButton.IsEnabled
                    && preGame.TakeNextButton != null && !preGame.TakeNextButton.IsEnabled,
                    "шаги «›» идут по исполнениям связки, на последнем «›» выключена",
                    "после первого ›: cardSeq=gLO_sFM_cAll_d13_mLO1_ch02 (" + afterFirstStep.ToString(inv) + ")"
                    + ", теперь cardSeq=" + cardSeq
                    + ", состояние=" + preGame.RecordStatusText);

                // 6b: экран «Ракурс» и отдельный экран «Ракурсы эталона» (S130, S134, S146, T109zc2):
                // «Ракурсы ›» пятой колонки ряда 2 открывает экран числа видов, выбор «Один
                // ракурс»/«Два ракурса» сохраняется в файл настройки сразу (в регрессиях файл
                // демонстрационный data/preview/appearance-demo.json, рабочий appearance.json
                // не пишется); «Второй ›» ведёт в ряд второго ракурса, выбор положения второго вида
                // экран не закрывает, «Основной ›» возвращает основной ряд, «нет» головой из ряда
                // второго ракурса ведёт в основной, из основного — на карточку записи (S146)
                FindButtonByText(preGame.Root, "Ракурс ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                var viewsOpenButton = FindButtonByText(preGame.Root, "Ракурсы ›");
                Say("шаг=ракурс-ряд screen=" + preGame.CurrentScreen
                    + " положений=" + preGame.CameraButtonCount.ToString(inv)
                    + " ракурсы=" + (viewsOpenButton != null)
                    + " состояние=" + preGame.RecordStatusText);
                Assert(preGame.CurrentScreen == PreGameScreen.Camera
                    && preGame.CameraButtonCount == 9
                    && viewsOpenButton != null
                    && preGame.HeaderText == "Ракурс",
                    "на «Ракурсе» основной ряд: девять положений и кнопка «Ракурсы ›» ряда 2",
                    "screen=" + preGame.CurrentScreen + ", положений=" + preGame.CameraButtonCount.ToString(inv)
                    + ", ракурсы=" + (viewsOpenButton != null) + ", заголовок=" + preGame.HeaderText);

                viewsOpenButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                if (viewCount != 1)
                {
                    // прежний запуск (например, ui с --views 2) мог оставить в демо-файле два ракурса:
                    // «Один ракурс» возвращает известное исходное состояние
                    FindButtonByText(preGame.Root, "Один ракурс")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    await Task.Delay(200);
                    shell.UpdateLayout();
                }

                // выбор перестраивает экран (подсветка числа видов), кнопки ищутся заново
                var viewsOneButton = FindButtonByText(preGame.Root, "Один ракурс");
                var viewsTwoButton = FindButtonByText(preGame.Root, "Два ракурса");
                Say("шаг=ракурсы-эталона screen=" + preGame.CurrentScreen
                    + " заголовок=" + preGame.HeaderText
                    + " один=" + (viewsOneButton != null) + "/" + IsSelected(viewsOneButton)
                    + " два=" + (viewsTwoButton != null) + "/" + IsSelected(viewsTwoButton));
                Assert(preGame.CurrentScreen == PreGameScreen.Views
                    && preGame.HeaderText == "Ракурсы эталона"
                    && viewsOneButton != null && viewsTwoButton != null
                    && IsSelected(viewsOneButton) && !IsSelected(viewsTwoButton)
                    && FindButtonByText(preGame.Root, "Второй ›") == null,
                    "«Ракурсы ›» открывает экран «Ракурсы эталона»: один ракурс выбран, «Второй ›» скрыта",
                    "screen=" + preGame.CurrentScreen + ", заголовок=" + preGame.HeaderText
                    + ", один=" + (viewsOneButton != null) + "/" + IsSelected(viewsOneButton)
                    + ", два=" + (viewsTwoButton != null) + "/" + IsSelected(viewsTwoButton));

                FindButtonByText(preGame.Root, "Два ракурса")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                var savedViews = AppearanceStore.Load(appearancePath);
                viewsOneButton = FindButtonByText(preGame.Root, "Один ракурс"); // экран перестроен
                viewsTwoButton = FindButtonByText(preGame.Root, "Два ракурса");
                var secondOpenButton = FindButtonByText(preGame.Root, "Второй ›");
                Say("шаг=два-ракурса viewCount=" + viewCount.ToString(inv)
                    + " файл=" + savedViews.ViewCount.ToString(inv) + "/" + savedViews.SecondCamera
                    + " второй=" + (secondOpenButton != null));
                Assert(preGame.CurrentScreen == PreGameScreen.Views
                    && viewCount == 2 && savedViews.ViewCount == 2
                    && savedViews.SecondCamera == secondViewCamera
                    && secondOpenButton != null
                    && IsSelected(viewsTwoButton) && !IsSelected(viewsOneButton),
                    "«Два ракурса» включает два вида, настройка сразу в файле, экран остаётся, видна «Второй ›»",
                    "screen=" + preGame.CurrentScreen + ", viewCount=" + viewCount.ToString(inv)
                    + ", файл=" + savedViews.ViewCount.ToString(inv) + "/" + savedViews.SecondCamera
                    + ", второй=" + secondViewCamera + ", кнопка=" + (secondOpenButton != null));

                secondOpenButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Camera
                    && preGame.CameraButtonCount == 9
                    && FindButtonByText(preGame.Root, "Основной ›") != null,
                    "«Второй ›» открывает ряд второго ракурса: девять положений и «Основной ›»",
                    "screen=" + preGame.CurrentScreen + ", положений=" + preGame.CameraButtonCount.ToString(inv));

                FindButtonByText(preGame.Root, "7 Слева")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                savedViews = AppearanceStore.Load(appearancePath);
                Assert(preGame.CurrentScreen == PreGameScreen.Camera
                    && secondViewCamera == "c07" && savedViews.SecondCamera == "c07" && savedViews.ViewCount == 2,
                    "положение второго вида сохранено в файл настройки сразу, экран не закрыт",
                    "screen=" + preGame.CurrentScreen + ", второй=" + secondViewCamera
                    + ", файл=" + savedViews.ViewCount.ToString(inv) + "/" + savedViews.SecondCamera);

                FindButtonByText(preGame.Root, "Основной ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Camera
                    && viewCount == 2 && FindButtonByText(preGame.Root, "Ракурсы ›") != null
                    && preGame.CameraButtonCount == 9,
                    "«Основной ›» возвращает основной ряд с кнопкой «Ракурсы ›»",
                    "screen=" + preGame.CurrentScreen + ", viewCount=" + viewCount.ToString(inv)
                    + ", положений=" + preGame.CameraButtonCount.ToString(inv));

                // «нет» головой из ряда второго ракурса ведёт в основной ряд (S146, T109zc2):
                // снова «Ракурсы ›» → «Второй ›», покачивание возвращает основной ряд, экран открыт
                FindButtonByText(preGame.Root, "Ракурсы ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                FindButtonByText(preGame.Root, "Второй ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                OnGestureShake();
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Camera
                    && FindButtonByText(preGame.Root, "Ракурсы ›") != null
                    && FindButtonByText(preGame.Root, "Основной ›") == null,
                    "покачивание из ряда второго ракурса ведёт в основной ряд, экран не закрыт",
                    "screen=" + preGame.CurrentScreen
                    + ", ракурсы=" + (FindButtonByText(preGame.Root, "Ракурсы ›") != null)
                    + ", основной=" + (FindButtonByText(preGame.Root, "Основной ›") != null));

                FindButtonByText(preGame.Root, "Ракурсы ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                FindButtonByText(preGame.Root, "Один ракурс")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                savedViews = AppearanceStore.Load(appearancePath);
                Assert(viewCount == 1 && savedViews.ViewCount == 1
                    && preGame.CurrentScreen == PreGameScreen.Views,
                    "«Один ракурс» возвращает один ракурс, настройка сразу в файле, экран остаётся",
                    "viewCount=" + viewCount.ToString(inv) + ", файл=" + savedViews.ViewCount.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen);

                OnGestureShake();
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Camera
                    && FindButtonByText(preGame.Root, "Ракурсы ›") != null,
                    "покачивание с «Ракурсов эталона» ведёт в основной ряд «Ракурса»",
                    "screen=" + preGame.CurrentScreen);

                FindButtonByText(preGame.Root, "1 Спереди")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                Assert(preGame.CurrentScreen == PreGameScreen.Record,
                    "выбор положения закрыл экран «Ракурс» на карточку записи (S146)",
                    "screen=" + preGame.CurrentScreen);

                // 7: «Старт» запускает выбранное исполнение — запись танцора 14 на ступени Play.
                // T109o2 (S106): если в истории профиля запуска этой записи нет, «Старт» сначала
                // открывает предложение показа — «Сразу танцевать» продолжает сценарий той же попыткой
                FindButtonByText(preGame.Root, "Старт")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                if (preGame.CurrentScreen == PreGameScreen.PreviewOffer)
                {
                    Assert(preGame.PreviewOfferRoot != null
                            && FindButtonByText(preGame.Root, "Посмотреть") != null
                            && FindButtonByText(preGame.Root, "Сразу танцевать") != null,
                        "первый «Старт» карточки открыл предложение показа (S106)",
                        "экран=" + preGame.CurrentScreen);
                    FindButtonByText(preGame.Root, "Сразу танцевать")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Say("шаг=предложение-показа: «Сразу танцевать»");
                }

                Say("шаг=старт stage=" + stage + " seq=" + opts.Seq + " cardSeq=" + cardSeq + " track=" + Tr());
                Assert(stage == Stage.Play && opts.Seq == "gLO_sFM_cAll_d14_mLO1_ch09"
                    && cardSeq == "gLO_sFM_cAll_d14_mLO1_ch09" && track != null,
                    "«Старт» запускает выбранное исполнение",
                    "stage=" + stage + ", seq=" + opts.Seq + ", cardSeq=" + cardSeq + ", track=" + Tr());

                // 8: запись без видео — призрак на всю ширину, панель видео скрыта, кнопка и подпись
                // ракурса видны, кольцо из девяти положений (T108b, specs/player/trial-catalog.md,
                // раздел 13); выбор положения 1 поворачивает сцену и не трогает носитель
                shell.UpdateLayout();
                var sourceBefore8 = media.Source;
                var musicFileBefore8 = currentMusicFile;
                Say("шаг=без-видео videoPanel=" + videoPanel.Visibility + " ghost="
                    + Grid.GetColumn(ghostPanel) + "+" + Grid.GetColumnSpan(ghostPanel)
                    + " кнопка-ракурса=" + game.CameraButtonElement.Visibility
                    + " текст-ракурса=" + game.CameraTextElement.Visibility
                    + " кольцо=" + ringButtons.Count
                    + " подпись=" + ((TextBlock)game.CameraTextElement).Text);
                Assert(Grid.GetColumn(ghostPanel) == 0 && Grid.GetColumnSpan(ghostPanel) == 2
                    && ghostPanel.Visibility == Visibility.Visible
                    && videoPanel.Visibility == Visibility.Collapsed
                    && game.CameraButtonElement.Visibility == Visibility.Visible
                    && game.CameraTextElement.Visibility == Visibility.Visible
                    && ((TextBlock)game.CameraTextElement).Text == "Ракурс 1"
                    && ringButtons.Count == 9,
                    "у записи без видео призрак занимает обе колонки, видео скрыто, кнопка и подпись ракурса видны («Ракурс 1», умолчание «актёр лицом в камеру»), кольцо из девяти положений",
                    "ghost=" + Grid.GetColumn(ghostPanel) + "+" + Grid.GetColumnSpan(ghostPanel)
                    + ", videoPanel=" + videoPanel.Visibility
                    + ", кнопка=" + game.CameraButtonElement.Visibility
                    + ", текст=" + ((TextBlock)game.CameraTextElement).Text
                    + ", кольцо=" + ringButtons.Count);

                // стрелка танцора в центре кольца и ориентация кольца (T108e, specs/player/
                // trial-labels.md): стрелка — не кнопка, подсказка — строка из словаря меток;
                // кольцо — вид сверху: камера 3 правее центра (правый бок), 7 левее (левый бок),
                // 1 выше центра (лицо), 5 ниже (спина)
                var ringArrow = RingArrowElement;
                Assert(ringArrow is System.Windows.Shapes.Path && ringArrow is not Button,
                    "в кольце есть стрелка танцора, и она не кнопка", "тип=" + ringArrow.GetType().Name);
                Assert(ringArrow.ToolTip as string == RingArrowToolTip,
                    "подсказка стрелки равна строке из словаря меток", "подсказка=" + (ringArrow.ToolTip as string ?? "нет"));
                // угол 0 — буквальное число: CameraRing.DancerGazeDeg = 270, геометрия нарисована
                // остриём вверх (на 270), поворот добавляет разницу DancerGazeDeg - 270 = 0
                var arrowRotation = ringArrow.RenderTransform as RotateTransform;
                Assert(arrowRotation is not null && Math.Abs(arrowRotation.Angle - 0.0) < 1e-9,
                    "стрелка направлена по константе взгляда танцора (0 градусов: остриё вверх)",
                    "трансформация=" + ringArrow.RenderTransform.GetType().Name
                    + ", угол=" + arrowRotation?.Angle.ToString("0.0", inv));
                Button RingButton(string tag) => ringButtons.First(b => (string)b.Tag == tag);
                double CenterXOf(Button button) => Canvas.GetLeft(button) + button.Width / 2;
                double CenterYOf(Button button) => Canvas.GetTop(button) + button.Height / 2;
                Assert(CenterXOf(RingButton("c03")) > CameraRing.CenterX + 1e-9,
                    "камера 3 правее центра кольца (правый бок)",
                    "центрX=" + CenterXOf(RingButton("c03")).ToString("0.0", inv) + ", центр=" + CameraRing.CenterX.ToString("0.0", inv));
                Assert(CenterXOf(RingButton("c07")) < CameraRing.CenterX - 1e-9,
                    "камера 7 левее центра кольца (левый бок)",
                    "центрX=" + CenterXOf(RingButton("c07")).ToString("0.0", inv) + ", центр=" + CameraRing.CenterX.ToString("0.0", inv));
                Assert(CenterYOf(RingButton("c01")) < CameraRing.CenterY - 1e-9,
                    "камера 1 выше центра кольца (лицо)",
                    "центрY=" + CenterYOf(RingButton("c01")).ToString("0.0", inv) + ", центр=" + CameraRing.CenterY.ToString("0.0", inv));
                Assert(CenterYOf(RingButton("c05")) > CameraRing.CenterY + 1e-9,
                    "камера 5 ниже центра кольца (спина)",
                    "центрY=" + CenterYOf(RingButton("c05")).ToString("0.0", inv) + ", центр=" + CameraRing.CenterY.ToString("0.0", inv));
                SwitchAngle("c01");
                shell.UpdateLayout();
                Say("шаг=без-видео-ракурс1 yaw=" + ghost.CameraYawRad.ToString("0.000", inv)
                    + " подпись=" + ((TextBlock)game.CameraTextElement).Text
                    + " source=" + (media.Source == sourceBefore8).ToString(inv)
                    + " музыка=" + (currentMusicFile == musicFileBefore8).ToString(inv)
                    + " videoPanel=" + videoPanel.Visibility);
                Assert(ghost.CameraYawRad == YawRad("c01")
                    && ((TextBlock)game.CameraTextElement).Text == "Ракурс 1"
                    && videoPanel.Visibility == Visibility.Collapsed
                    && media.Source == sourceBefore8
                    && currentMusicFile == musicFileBefore8,
                    "выбор положения 1 поворачивает сцену, подпись «Ракурс 1», видео по-прежнему скрыто, источник и путь музыки не изменились",
                    "yaw=" + ghost.CameraYawRad.ToString("0.000", inv) + " против " + YawRad("c01").ToString("0.000", inv)
                    + ", текст=" + ((TextBlock)game.CameraTextElement).Text
                    + ", videoPanel=" + videoPanel.Visibility
                    + ", source=" + (media.Source == sourceBefore8).ToString(inv)
                    + ", музыка=" + (currentMusicFile == musicFileBefore8).ToString(inv));

                // 9: запись с видео (танцор 15) через листание исполнений (S145, T109lg): карточка
                // двумя рядами кнопок, строка состояния называет запись и сложность, «Ракурс ›»
                // на месте; прежний смысл проверки: запись с видео открывается, файл нужной камеры
                // подставляется, панель видео и ракурсы на игровом экране видны
                BackToLibrary(); // «К трекам» открывает главное меню (S140)
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "«К трекам» открыло главное меню",
                    "screen=" + preGame.CurrentScreen);
                OpenStyleFromMenu("Локинг");
                OpenCard(FindCardByTitle(preGame.Root, "Связка 1")); // запомненное исполнение — танцор 14
                await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                shell.UpdateLayout();
                preGame.TakePrevButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // танцор 14 → 13
                await Task.Delay(200);
                preGame.TakePrevButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // танцор 13 → 15
                await Task.Delay(200);
                shell.UpdateLayout();
                var cardWithVideo = preGame.CurrentScreen == PreGameScreen.Record
                    && cardSeq == "gLO_sFM_cAll_d15_mLO1_ch16"
                    && preGame.RecordStatusText.Contains("Связка 1")
                    && preGame.RecordStatusText.Contains("Сложность")
                    && preGame.RecordStatusText.Contains("Танцор 15")
                    && FindButtonByText(preGame.Root, "1×") != null
                    && FindButtonByText(preGame.Root, "Ракурс ›") != null
                    && FindButtonByText(preGame.Root, "Старт") != null;
                Say("шаг=с-видео-карточка cardSeq=" + cardSeq + " состояние=" + preGame.RecordStatusText
                    + " карточка=" + cardWithVideo.ToString(inv));
                FindButtonByText(preGame.Root, "Старт")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var offerShown9 = DismissPreviewOffer(); // первый «Старт» записи без строк истории открывает предложение показа (S106, T109o2)
                var opened15 = await WaitFor(() => mediaOk && videoOk, TimeSpan.FromSeconds(6));
                shell.UpdateLayout();
                Say("шаг=с-видео предложение=" + offerShown9.ToString(inv)
                    + " opened=" + opened15 + " mediaOk=" + mediaOk + " videoOk=" + videoOk
                    + " cardSeq=" + cardSeq + " videoPanel=" + videoPanel.Visibility + "@" + Grid.GetColumn(videoPanel)
                    + " ghost=" + Grid.GetColumn(ghostPanel) + " кнопка=" + game.CameraButtonElement.Visibility);
                Assert(cardWithVideo && opened15 && cardSeq == "gLO_sFM_cAll_d15_mLO1_ch16" && stage == Stage.Play
                    && Grid.GetColumn(videoPanel) == 0 && videoPanel.Visibility == Visibility.Visible
                    && Grid.GetColumn(ghostPanel) == 1 && ghostPanel.Visibility == Visibility.Visible
                    && game.CameraButtonElement.Visibility == Visibility.Visible
                    && game.CameraTextElement.Visibility == Visibility.Visible,
                    "запись с видео с карточки по S145 (два ряда кнопок, строка состояния называет запись и сложность, «Ракурс ›» на месте): файл нужной камеры подставлен, панель видео и ракурсы видны",
                    "карточка=" + cardWithVideo.ToString(inv) + ", opened=" + opened15 + ", cardSeq=" + cardSeq
                    + ", videoPanel=" + videoPanel.Visibility + "@" + Grid.GetColumn(videoPanel)
                    + ", ghost=" + Grid.GetColumn(ghostPanel) + ", кнопка=" + game.CameraButtonElement.Visibility
                    + ", текст=" + game.CameraTextElement.Visibility);

                // 10: карточка «Связка 1» показывает длительность и звёзды первой записи (танцор 15)
                // по строке таблицы показателей
                BackToLibrary();
                shell.UpdateLayout();
                OpenStyleFromMenu("Локинг"); // вход в стиль открывает вкладку, где есть записи (S144)
                FindButtonByText(preGame.Root, "Продвинутые 6")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                var cardTitle10 = FindTextBlockByText(preGame.Root, "Связка 1");
                var cardColumn10 = cardTitle10?.Parent as StackPanel;
                var cardDuration10 = cardColumn10 != null && cardColumn10.Children.Count > 2
                    ? ((TextBlock)cardColumn10.Children[1]).Text : null;
                var cardStarsBlock10 = cardColumn10 != null && cardColumn10.Children.Count > 2
                    ? cardColumn10.Children[2] as TextBlock : null;
                var statsDuration15 = DurationSecFromStatsTable("gLO_sFM_cAll_d15_mLO1_ch16");
                var statsStars15 = StarsFromStatsTable("gLO_sFM_cAll_d15_mLO1_ch16");
                // звёзды собраны Inlines (Run): свойство Text у такого TextBlock пустое, число
                // заполненных звёзд — по Run с «★» (T96)
                static int StarCount(TextBlock? block)
                {
                    if (block == null)
                    {
                        return -1;
                    }

                    var filled = 0;
                    foreach (var inline in block.Inlines)
                    {
                        if (inline is Run run && run.Text == "★")
                        {
                            filled++;
                        }
                    }

                    return filled;
                }

                var cardStars10 = StarCount(cardStarsBlock10);
                Say("шаг=карточка-показатели длительность=" + (cardDuration10 ?? "нет")
                    + " звёзды=" + cardStars10.ToString(inv)
                    + " таблица: длительность=" + statsDuration15 + ", звёзды=" + statsStars15);
                Assert(cardDuration10 != null && cardStars10 >= 0
                    && cardDuration10 == DurationFromStatsTable("gLO_sFM_cAll_d15_mLO1_ch16")
                    && statsStars15 != "—" && cardStars10.ToString(inv) == statsStars15,
                    "карточка связки показывает длительность и звёзды первой записи из таблицы",
                    "карточка=" + (cardDuration10 ?? "нет") + "/" + cardStars10.ToString(inv)
                    + ", таблица=" + statsDuration15 + "/" + statsStars15);

                // 11: голос: «связка N» открывает карточку связки открытой вкладки, «базовые» и
                // «продвинутые» переключают вкладку (фикстуры из manifest.json по фразе)
                var linkFixture = VoiceFixturePath("связка три");
                var basicFixture = VoiceFixturePath("базовые");
                var advancedFixture = VoiceFixturePath("продвинутые");
                var cardOpened11 = false;
                var switchedBasic11 = false;
                var switchedAdvanced11 = false;
                if (voice.ModelPresent && linkFixture != null && File.Exists(linkFixture))
                {
                    var pcm = ReadWavPcm16(linkFixture);
                    voice.FeedFixture(pcm, pcm.Length); // команда придёт в поток окна через очередь диспетчера
                    cardOpened11 = await WaitFor(() =>
                        preGame.CurrentScreen == PreGameScreen.Record && EntryTypeNo(cardSeq) == "3",
                        TimeSpan.FromSeconds(3));
                }

                BackToLibrary();
                OpenStyleFromMenu("Локинг"); // голос «базовые»/«продвинутые» слушает на записях стиля
                if (voice.ModelPresent && basicFixture != null && File.Exists(basicFixture))
                {
                    var pcm = ReadWavPcm16(basicFixture);
                    voice.FeedFixture(pcm, pcm.Length);
                    switchedBasic11 = await WaitFor(() => IsSelected(FindButtonByText(preGame.Root, "Базовые 6")),
                        TimeSpan.FromSeconds(3));
                }

                if (voice.ModelPresent && advancedFixture != null && File.Exists(advancedFixture))
                {
                    var pcm = ReadWavPcm16(advancedFixture);
                    voice.FeedFixture(pcm, pcm.Length);
                    switchedAdvanced11 = await WaitFor(() => IsSelected(FindButtonByText(preGame.Root, "Продвинутые 6")),
                        TimeSpan.FromSeconds(3));
                }

                Say("шаг=голос cardOpened=" + cardOpened11 + " cardSeq=" + cardSeq
                    + " базовые=" + switchedBasic11 + " продвинутые=" + switchedAdvanced11
                    + " model=" + voice.ModelPresent);
                Assert(cardOpened11 && switchedBasic11 && switchedAdvanced11,
                    "голос: «связка три» открывает карточку, «базовые»/«продвинутые» переключают вкладку",
                    "cardOpened=" + cardOpened11 + ", cardSeq=" + cardSeq
                    + ", базовые=" + switchedBasic11 + ", продвинутые=" + switchedAdvanced11);

                // 12: вкладка «Полные» (T98, раздел 12; S144): карточки танцев с названиями, пять
                // на первой странице из двух
                FindButtonByText(preGame.Root, "Полные 9")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                var fullCards = preGame.CardTitles;
                Say("шаг=полные карточек=" + fullCards.Count + ": " + string.Join(", ", fullCards)
                    + " страница=" + preGame.PageText
                    + " полные=" + IsSelected(FindButtonStartingWith(preGame.Root, "Полные ")).ToString(inv));
                Assert(preGame.CurrentScreen == PreGameScreen.Records
                    && IsSelected(FindButtonStartingWith(preGame.Root, "Полные "))
                    && fullCards.Count == 5
                    && fullCards.All(t => t.Length > 0 && t != "-" && t != "—")
                    && preGame.PageText == "Страница 1 из 2",
                    "вкладка «Полные»: пять карточек танцев первой страницы из двух",
                    "карточек=" + fullCards.Count + ", страница=" + preGame.PageText
                    + ", полные=" + IsSelected(FindButtonStartingWith(preGame.Root, "Полные ")).ToString(inv));

                // 13: листание «›»/«‹» (T98, раздел 12; S144): вторая страница — четыре карточки
                // и «Страница 2 из 2», выключенная кнопка приглушена: непрозрачность 0,4 у выключенной,
                // 1,0 у включённой (поправка первого контура T98a)
                preGame.PageNextButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                var lastCards13 = preGame.CardTitles.Count;
                var lastText13 = preGame.PageText;
                var nextOff13 = preGame.PageNextButton != null && !preGame.PageNextButton.IsEnabled
                    && preGame.PageNextButton.Opacity <= 0.5;
                var prevOn13 = preGame.PagePrevButton != null && preGame.PagePrevButton.IsEnabled
                    && Math.Abs(preGame.PagePrevButton.Opacity - 1.0) < 0.01;
                Say("шаг=страница-2 карточек=" + lastCards13 + " страница=" + lastText13
                    + " ›: вкл=" + (preGame.PageNextButton?.IsEnabled.ToString(inv) ?? "нет")
                    + ", непрозр=" + preGame.PageNextButton?.Opacity.ToString("0.0", inv)
                    + " ‹: вкл=" + (preGame.PagePrevButton?.IsEnabled.ToString(inv) ?? "нет")
                    + ", непрозр=" + preGame.PagePrevButton?.Opacity.ToString("0.0", inv));
                preGame.PagePrevButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                var firstBack13 = preGame.CardTitles.Count == 5 && preGame.PageText == "Страница 1 из 2"
                    && preGame.PagePrevButton != null && !preGame.PagePrevButton.IsEnabled
                    && preGame.PagePrevButton.Opacity <= 0.5
                    && preGame.PageNextButton != null && preGame.PageNextButton.IsEnabled
                    && Math.Abs(preGame.PageNextButton.Opacity - 1.0) < 0.01;
                Say("шаг=страница-1 карточек=" + preGame.CardTitles.Count + " страница=" + preGame.PageText
                    + " ‹: вкл=" + (preGame.PagePrevButton?.IsEnabled.ToString(inv) ?? "нет")
                    + ", непрозр=" + preGame.PagePrevButton?.Opacity.ToString("0.0", inv)
                    + " ›: вкл=" + (preGame.PageNextButton?.IsEnabled.ToString(inv) ?? "нет")
                    + ", непрозр=" + preGame.PageNextButton?.Opacity.ToString("0.0", inv));
                Assert(lastCards13 == 4 && lastText13 == "Страница 2 из 2" && nextOff13 && prevOn13 && firstBack13,
                    "листание: страницы меняют набор карточек, крайняя кнопка выключена и приглушена",
                    "страница-2: карточек=" + lastCards13 + ", " + lastText13
                    + ", ›-выкл=" + nextOff13 + ", ‹-вкл=" + prevOn13
                    + ", страница-1: карточек=" + preGame.CardTitles.Count + ", " + preGame.PageText
                    + ", ‹-выкл-приглушена=" + (preGame.PagePrevButton != null && !preGame.PagePrevButton.IsEnabled
                        && preGame.PagePrevButton.Opacity <= 0.5));

                // 14: музыка из токена music= (T98, раздел 12, S10): карточка танца без ряда исполнений
                // (поправка первого контура T98a), «Старт» грузит запись с музыкой 052.wav и без видео
                BackToLibrary();
                shell.UpdateLayout();
                OpenStyleFromMenu("Брейк");
                FindButtonStartingWith(preGame.Root, "Полные ")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                var breakCards14 = preGame.CardTitles;
                var breakTitle14 = breakCards14.Count > 0 ? breakCards14[0] : null;
                OpenCard(breakTitle14 == null ? null : FindCardByTitle(preGame.Root, breakTitle14));
                var recordOpened14 = await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                shell.UpdateLayout();
                var takesHidden14 = preGame.TakesCount <= 1 && preGame.TakePrevButton == null && preGame.TakeNextButton == null;
                var breakCardSeq14 = cardSeq;
                FindButtonByText(preGame.Root, "Старт")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var offerShown14 = DismissPreviewOffer(); // первый «Старт» танца без строк истории открывает предложение показа (S106, T109o2)
                var loaded14 = await WaitFor(() => track != null && currentMusicFile != null, TimeSpan.FromSeconds(6));
                shell.UpdateLayout();
                var expectedMusic14 = RepoPath("data/finedance/extracted/finedance/music_wav/052.wav");
                Say("шаг=музыка-токен предложение=" + offerShown14.ToString(inv)
                    + " карточка=" + breakTitle14 + " cardSeq=" + breakCardSeq14
                    + " исполнений=" + preGame.TakesCount.ToString(inv) + " loaded=" + loaded14
                    + " музыка=" + currentMusicFile + " videoOk=" + videoOk + " stage=" + stage);
                Assert(recordOpened14 && takesHidden14 && breakCardSeq14 == "fd052"
                    && loaded14 && stage == Stage.Play && cardSeq == "fd052"
                    && currentMusicFile == expectedMusic14 && !videoOk,
                    "музыка полного танца берётся из токена music=, кнопок исполнений у танца нет",
                    "карточка=" + breakTitle14 + ", cardSeq=" + breakCardSeq14
                    + ", исполнений=" + preGame.TakesCount.ToString(inv) + ", loaded=" + loaded14
                    + ", музыка=" + currentMusicFile + ", ожидание=" + expectedMusic14
                    + ", videoOk=" + videoOk + ", stage=" + stage);

                // 16: заголовок игрового экрана полного танца (T98c, раздел 12): после «Старта» проверки
                // 14 (третья проверка ступени 2, T98) в шапке «Брейк · AlphaTeam» — стиль и песня, а не
                // имя записи fd052 (specs/player/trial-labels.md, раздел 3); проверка идёт сразу за 14,
                // пока игра показывает fd052
                shell.UpdateLayout();
                var trackTitle16 = (game.TrackTextElement as TextBlock)?.Text;
                Say("шаг=заголовок-полного title=" + trackTitle16 + " cardSeq=" + cardSeq + " stage=" + stage);
                Assert(stage == Stage.Play && cardSeq == "fd052" && trackTitle16 == "Брейк · AlphaTeam",
                    "заголовок игрового экрана полного танца «Брейк · AlphaTeam»",
                    "title=" + trackTitle16 + ", cardSeq=" + cardSeq + ", stage=" + stage);

                // 15: полный танец открывается на карточке записи не дольше двух секунд (T98, раздел 12, S10):
                // первый танец «Китайского классического» (fd021), эталон до клика ещё не читался
                BackToLibrary();
                shell.UpdateLayout();
                OpenStyleFromMenu("Китайский классический");
                await Task.Delay(200);
                shell.UpdateLayout();
                var ccTitle15 = preGame.CardTitles.Count > 0 ? preGame.CardTitles[0] : null;
                var ccCard15 = ccTitle15 == null ? null : FindCardByTitle(preGame.Root, ccTitle15);
                var openedAt15 = DateTime.UtcNow;
                OpenCard(ccCard15);
                var opened15full = await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                var openSec15 = (DateTime.UtcNow - openedAt15).TotalSeconds;
                shell.UpdateLayout();
                Say("шаг=открытие-полного карточка=" + ccTitle15 + " cardSeq=" + cardSeq
                    + " opened=" + opened15full + " секунд=" + openSec15.ToString("0.00", inv));
                Assert(opened15full && ccCard15 != null && cardSeq == "fd021" && openSec15 <= 2.0,
                    "полный танец открывается на карточке записи не дольше двух секунд",
                    "карточка=" + ccTitle15 + ", cardSeq=" + cardSeq
                    + ", opened=" + opened15full + ", секунд=" + openSec15.ToString("0.00", inv));

                // 17: танец Motorica с подобранной музыкой (T101d, specs/studio/music-pick.md, раздел 5):
                // первый по порядку каталога танец с music=data/motorica/music_pick/: вкладка «Полные»,
                // его стиль, листание «›» до его карточки (если страниц несколько), клик по карточке
                // и «Старт»: музыка открывает файл токена, файл есть, заголовок игрового экрана
                // «<стиль> · <название трека>», видео нет; танцев с подбором в каталоге нет —
                // проверка пропускается с записью в журнал
                var pick17 = catalog.FirstOrDefault(e => e.Music.StartsWith("data/motorica/music_pick/", StringComparison.Ordinal));
                if (pick17 == null)
                {
                    Say("шаг=подобранная-музыка: танцев с music=data/motorica/music_pick/ в каталоге нет — проверка пропущена");
                }
                else
                {
                    var pickTitle17 = pick17.Title.Length > 0 ? pick17.Title : "Танец " + pick17.TypeNo;
                    var expectedMusic17 = RepoPath(pick17.Music);
                    BackToLibrary();
                    shell.UpdateLayout();
                    OpenStyleFromMenu(pick17.GenreName); // вход в стиль сам откроет вкладку, где есть записи
                    await Task.Delay(200);
                    shell.UpdateLayout();
                    var pickCard17 = FindCardByTitle(preGame.Root, pickTitle17);
                    var turned17 = 0;
                    while (pickCard17 == null && preGame.PageNextButton != null && preGame.PageNextButton.IsEnabled)
                    {
                        preGame.PageNextButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        await Task.Delay(200);
                        shell.UpdateLayout();
                        turned17++;
                        pickCard17 = FindCardByTitle(preGame.Root, pickTitle17);
                    }

                    Say("шаг=подобранная-музыка запись=" + pick17.Seq + " стиль=" + pick17.GenreName
                        + " карточка=" + pickTitle17 + " страница=" + preGame.PageText
                        + " листаний=" + turned17.ToString(inv) + " карточка-найдена=" + (pickCard17 != null));
                    OpenCard(pickCard17);
                    var opened17 = await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                    shell.UpdateLayout();
                    var pickCardSeq17 = cardSeq;
                    FindButtonByText(preGame.Root, "Старт")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    var offerShown17 = DismissPreviewOffer(); // первый «Старт» танца без строк истории открывает предложение показа (S106, T109o2)
                    var loaded17 = await WaitFor(() => track != null && currentMusicFile != null, TimeSpan.FromSeconds(6));
                    shell.UpdateLayout();
                    var trackTitle17 = (game.TrackTextElement as TextBlock)?.Text;
                    Say("шаг=подобранная-музыка-старт предложение=" + offerShown17.ToString(inv)
                        + " cardSeq=" + cardSeq + " opened=" + opened17
                        + " loaded=" + loaded17 + " музыка=" + currentMusicFile + " ожидание=" + expectedMusic17
                        + " файл-есть=" + (currentMusicFile != null && File.Exists(currentMusicFile))
                        + " заголовок=" + trackTitle17 + " videoOk=" + videoOk + " stage=" + stage);
                    Assert(opened17 && pickCardSeq17 == pick17.Seq && cardSeq == pick17.Seq
                        && loaded17 && stage == Stage.Play
                        && currentMusicFile != null && currentMusicFile == expectedMusic17
                        && File.Exists(currentMusicFile) && !videoOk
                        && trackTitle17 == pick17.GenreName + " · " + pickTitle17,
                        "танец Motorica с подобранной музыкой открывает файл токена, заголовок «стиль · трек»",
                        "запись=" + pick17.Seq + ", стиль=" + pick17.GenreName + ", карточка=" + pickTitle17
                        + ", страница=" + preGame.PageText + ", листаний=" + turned17.ToString(inv)
                        + ", opened=" + opened17 + ", cardSeq=" + cardSeq + ", loaded=" + loaded17
                        + ", stage=" + stage + ", музыка=" + currentMusicFile + ", ожидание=" + expectedMusic17
                        + ", файл-есть=" + (currentMusicFile != null && File.Exists(currentMusicFile))
                        + ", заголовок=" + trackTitle17 + ", videoOk=" + videoOk);
                }
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс catalog: PASS."
                : "Регресс catalog: FAIL — " + failures[0]);
            File.AppendAllLines(RepoPath("data/preview/trial-regress-catalog.log"), log);
            Close();
        }

        /// <summary>Связка (номер типа) записи по Seq из каталога; записи нет — прочерк (T96).</summary>
        private string EntryTypeNo(string seq)
        {
            return catalog.FirstOrDefault(e => e.Seq == seq)?.TypeNo ?? "—";
        }

        /// <summary>Заголовки карточек библиотеки «Связка N» под корнем: по числу карточек в сетке (T96).</summary>
        private static int CountCardTitles(DependencyObject root)
        {
            var count = 0;
            var children = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < children; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is TextBlock block && block.Text.StartsWith("Связка ", StringComparison.Ordinal))
                {
                    count++;
                }

                if (child is Visual || child is Visual3D)
                {
                    count += CountCardTitles(child);
                }
            }

            return count;
        }

        /// <summary>Первый TextBlock с таким текстом под корнем — регрессия каталога (T96).</summary>
        private static TextBlock? FindTextBlockByText(DependencyObject root, string text)
        {
            var children = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < children; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is TextBlock block && block.Text == text)
                {
                    return block;
                }

                if (child is Visual || child is Visual3D)
                {
                    var nested = FindTextBlockByText(child, text);
                    if (nested != null)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }

        /// <summary>Карточка связки библиотеки по заголовку: рамка карточки — первый Border над заголовком (T96).</summary>
        private static Border? FindCardByTitle(DependencyObject root, string title)
        {
            var titleBlock = FindTextBlockByText(root, title);
            var node = titleBlock == null ? null : VisualTreeHelper.GetParent(titleBlock);
            while (node != null && node is not Border)
            {
                node = VisualTreeHelper.GetParent(node);
            }

            return node as Border;
        }

        /// <summary>Ожидание условия с таймаутом (опрос раз в 100 мс); возвращает итоговую проверку.</summary>
        private static async Task<bool> WaitFor(Func<bool> condition, TimeSpan timeout)
        {
            var until = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < until)
            {
                if (condition())
                {
                    return true;
                }

                await Task.Delay(100);
            }

            return condition();
        }

        /// <summary>
        /// Клавиша по реальному пути ввода (T109a): PreviewKeyDown окну (обработчик Space/R и гард
        /// текстового поля), если не обработана — KeyDown и TextInput на фокусе, буква доходит
        /// до текстового поля. Обработанная окном клавиша дальше не идёт, как в настоящем вводе.
        /// </summary>
        private void SendKey(Key key)
        {
            var preview = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(this), 0, key)
            {
                RoutedEvent = Keyboard.PreviewKeyDownEvent,
            };
            RaiseEvent(preview);
            if (preview.Handled)
            {
                return;
            }

            var target = Keyboard.FocusedElement as IInputElement;
            if (target == null || (key != Key.Space && key != Key.V && key != Key.R))
            {
                return;
            }

            var source = PresentationSource.FromVisual(this);
            var down = new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, key)
            {
                RoutedEvent = Keyboard.KeyDownEvent,
            };
            target.RaiseEvent(down);
            if (down.Handled)
            {
                return;
            }

            var text = key == Key.Space ? " " : key == Key.V ? "v" : "r";
            target.RaiseEvent(new TextCompositionEventArgs(Keyboard.PrimaryDevice,
                new TextComposition(InputManager.Current, target, text))
            {
                RoutedEvent = TextCompositionManager.TextInputEvent,
            });
        }

        /// <summary>Позиция видео в секундах для лога.</summary>
        private string Pos() => media.Position.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture);

        /// <summary>Длительность трека (NaturalDuration) для лога; без TimeSpan — «нет».</summary>
        private string Dur() => media.NaturalDuration.HasTimeSpan
            ? media.NaturalDuration.TimeSpan.TotalSeconds.ToString("0.00", CultureInfo.InvariantCulture)
            : "нет";

        /// <summary>Путь внутри репозитория с созданием каталога (лог и скриншот регресса).</summary>
        private static string RepoPath(string rel)
        {
            var full = Path.IsPathRooted(rel) ? rel : Path.Combine(RepoRoot(), rel);
            var dir = Path.GetDirectoryName(full);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            return full;
        }
    }
}

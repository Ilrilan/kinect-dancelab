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

namespace DanceLab.Player
{
    /// <summary>
    /// Окно игры (specs/player/player.md): слева видео эталонного танцора со звуком (MediaElement,
    /// часы игры = Position), справа 3D-сцена двух призраков с HUD. Кольцо кнопок камер (S13) меняет ракурс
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
        // отладочная панель (B7b) — подвид DebugPanelView (T111f8vw4): элементы отладочного
        // оформления построены у подвида, окно держит переходники с прежними именами, типами
        // и доступностью; обработчики событий, читающие состояние окна, подписаны в окне
        internal readonly DebugPanelView debugPanel = null!; // internal: читатели напрямую (T111f8mw7)
        // панель «Сцена сенсора» (S16) — подвид SensorPanelView (T111f8vw1)
        internal readonly SensorPanelView sensorPanel = null!; // internal: читатели напрямую (T111f8mw7)

        // кольцо камер (S13; ориентация T108e): кнопки ракурсов по окружности вокруг «танцора» —
        // вид сверху, камера 1 вверху (лицо), камера 5 внизу (спина), шаг 40°;
        // позиция кнопки на кольце = ракурс камеры, недоступные камеры (нет файла) не рисуются

        internal readonly Canvas angleRing = new Canvas { Width = CameraRing.CanvasW, Height = CameraRing.CanvasH, Margin = new Thickness(10, 0, 14, 0), VerticalAlignment = VerticalAlignment.Center }; // internal: Regression/UiGameScreensRegression (T111f8sr)
        internal readonly List<Button> ringButtons = new List<Button>(); // internal: Regression/CatalogBrowseRegression (К16-cat1)

        internal readonly CameraRingView cameraRing = null!; // internal: читатели напрямую (T111f8mw7)

        /// <summary>Выбранный игроком ракурс (c01…c09, specs/player/catalog.md, раздел 13, T108b):
        /// null — не выбран. Пишут кнопки кольца игрового экрана (далее — карточка записи и голос),
        /// учитывается при загрузке записи: wanted = viewCamera ?? opts.Camera.</summary>
        internal string? viewCamera; // internal: Regression/PreGameVoiceSpeedAngleRegression (К16-j)

        internal readonly DispatcherTimer countdownTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) }; // internal: WindowChromeSetup (T111f8mw3); таймер отсчёта у лестницы снимков (Shots/GameScreenShots.cs, T112z-e2-d)

        // финальный экран итогов трека (T20, аудит P1.9) — подвид FinalScreenView (T111f8vw1):
        // карточка по центру сцены призраков; «Старт» = попытка, «К трекам» уводит в библиотеку
        internal readonly FinalScreenView final = null!; // internal: читатели напрямую (T111f8mw7)

        internal readonly ScaleTransform videoZoom = new ScaleTransform(1.0, 1.0); // internal: WindowViewParts (T111f8mw2); зум кадра видео (S21), ведёт авто-кадр × слайдер на тике
        internal readonly TranslateTransform videoPan = new TranslateTransform(); // internal: WindowViewParts (T111f8mw2); авто-панорама видео (S21, T12), ведёт следящий кадр
        internal readonly MediaElement media = new MediaElement { Stretch = Stretch.Uniform, LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close, ScrubbingEnabled = true }; // internal: Regression/CatalogBrowseRegression (К16-cat1)

        // Подготовленный звук игровых ступеней скорости (specs/player/sound.md, раздел 4, T106b):
        // второй элемент воспроизведения играет файл вариантов data/derived/music-speed/<ступень>/<имя>.wav
        // всегда со скоростью 1. Свёрнутый (Collapsed) внутри videoPanel: WPF MediaElement открывает
        // файл только в визуальном дереве (прогон T106b 05:41: вне дерева MediaOpened не приходит
        // вовсе); в shell не добавляется, ничего не рисует и не меняет раскладку. Применяет и снимает
        // его один метод ApplySpeedSound (чтобы состояния не разошлись), за временем трека ведёт
        // тик окна — TrackSpeedSound
        internal readonly MediaElement speedMedia = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close, ScrubbingEnabled = true, Visibility = Visibility.Collapsed }; // internal: Regression/MusicStageHalfRegression.cs, MusicSpeedGuardRegression.cs (T111f8sr)
        // --- Состояние носителей (правило 10, T111f8y): хранит CarrierState, прежде это были поля окна.
        // Держатель создаётся вместе с окном: флаги пишут обработчики носителей и читает тик, в том числе
        // когда фича попытки ещё не создана. Читатели обращаются к держателю напрямую (T111f8mw5). ---
        internal readonly CarrierState carrierState = new CarrierState(new StopwatchLike()); // часы снаружи (T112s-b6-a, D5); internal: читатели держателя (T111f8mw5)
        // --- Состояние настроек окна (T111f8mw6): хранит WindowSettingsState, прежде это были поля окна.
        // Читатели обращаются к держателю напрямую. ---
        internal readonly WindowSettingsState settingsState = new WindowSettingsState(); // internal: читатели держателя (T111f8mw6)
        internal readonly WindowRitualState ritualState = new WindowRitualState(); // internal: читатели держателя (T111f8mw8)
        internal readonly WindowLoginState windowLoginState = new WindowLoginState(); // internal: читатели держателя (T111f8mw8)
        internal readonly SceneSetupState sceneSetupState = new SceneSetupState(); // internal: читатели держателя (T111f8mw9)
        // обработчики событий носителей (T111f8ce1): тела уехали в Features/CarrierEvents.cs,
        // поверхность ICarrierEventsHost окна ведёт переходник CarrierWindowHost.cs (T111f8mw4)
        internal readonly CarrierEvents carrierEvents = null!; // internal: WindowChromeSetup (T111f8mw3)
        // --- Состояние рестарта (правило 10, T111f8ab): хранит RestartState, прежде это были поля окна.
        // Держатель создаётся вместе с окном: защита часов читается в начале каждого тика, в том числе
        // когда фича попытки ещё не создана. Читатели обращаются к держателю напрямую (T111f8mw5). ---
        internal readonly RestartState restartState = new RestartState(new StopwatchLike()); // часы снаружи (T112s-b6-a, D5); internal: читатели держателя (T111f8mw5)

        // --- Второй вид эталона (specs/player/reference-views.md, S131-S133, S135, S136, T109zb,
        // T109ze-a): окно поменьше в правом нижнем углу панели сцены из двух частей — видео второй
        // камеры (media2) над второй сценой с призраком эталона и человеком (secondGhost); ведение
        // за основным носителем — UpdateSecondView на тике, часы трека остаются media.Position ---
        internal int secondViewCorrections;        // счётчик исправлений позиции media2 (диагностика, S131) // internal: Regression/DuoPlayStartRegression (T111f8sr)

        /// <summary>Носитель второго вида: без звука всегда (IsMuted и Volume 0), Manual, Uniform —
        /// как основной, но никогда не источник времени и не звука.</summary>
        internal readonly MediaElement media2 = new MediaElement { Stretch = Stretch.Uniform, LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close, ScrubbingEnabled = true, IsMuted = true, Volume = 0 }; // internal: Regression/UiStartRegression (T111f8sr)

        /// <summary>Вторая сцена второго вида (S133, S135, T109ze-a): призрак эталона и человек
        /// под углом второй камеры — без пола и подписей; холст со своим углом, человек приходит
        /// тем же каналом, что в основной сцене (SetGhostUser кормит оба холста).</summary>
        internal readonly GhostCanvas secondGhost = new GhostCanvas { ShowFloor = false, ShowLabels = false, ShowDirectionArrow = false, UserAtReferenceRoot = true }; // internal: Regression/UiStartGateRegression.cs, Regression/DuoNoVideoRegression (T111f8sr)

        /// <summary>Слои игроков второй сцены парной игры (S6, T109ze-b): левый и правый игрок
        /// под углом второй камеры поверх secondGhost — без пола, подписей и стрелки, без своего
        /// эталона (ReferenceOpacity 0); кадры приходят там же, где кормятся боковые зоны,
        /// настройки показа — вместе с secondGhost.</summary>
        internal readonly GhostCanvas secondUserLeft = new GhostCanvas { ShowFloor = false, ShowLabels = false, ShowDirectionArrow = false, UserAtReferenceRoot = true, ReferenceOpacity = 0 }; // internal: Regression/DuoPlayStartRegression, Regression/DuoNoVideoRegression (T109ze-b)
        internal readonly GhostCanvas secondUserRight = new GhostCanvas { ShowFloor = false, ShowLabels = false, ShowDirectionArrow = false, UserAtReferenceRoot = true, ReferenceOpacity = 0 }; // internal: Regression/DuoPlayStartRegression, Regression/DuoNoVideoRegression (T109ze-b)
        private readonly GhostCanvas[] secondSceneCanvases; // вторая сцена списком: один массив на все тики, присваивает конструктор (S6, T109ze-b2)

        /// <summary>Рамка окна второго вида: 2 пикселя PanelBorder, фон как у панели видео.</summary>
        internal readonly Border secondViewBorder = new Border // internal: WindowViewParts (T111f8mw2)
        {
            BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
            BorderThickness = new Thickness(2),
            Background = new SolidColorBrush(Color.FromRgb(0x0a, 0x0b, 0x0e)),
        };

        /// <summary>Подпись окна второго вида («Ракурс N», словарь labels.md): в игре число,
        /// в отладке код камеры плюс расхождение видов в секундах.</summary>
        internal readonly TextBlock secondViewLabel = new TextBlock // internal: WindowViewParts (T111f8mw2)
        {
            Foreground = WindowBrushes.Text,
            FontSize = 12,
            Margin = new Thickness(4, 2, 0, 0),
            Padding = new Thickness(4, 1, 4, 1),
            Background = new SolidColorBrush(Color.FromArgb(0xb0, 0x10, 0x11, 0x14)),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            IsHitTestVisible = false,
        };

        // --- Игровой экран вдвоём (duel, раздел 4, S4-S6, T107e) ---

        /// <summary>Центральная область игрового экрана (была локальная переменная конструктора):
        /// сетка views, сетка трёх колонок duoViews, сцена сенсора и оверлей игры.</summary>
        internal readonly Grid mainArea = new Grid(); // internal: WindowViewParts (T111f8mw2)

        /// <summary>Игровой экран вдвоём (duel, S4, T107e) — подвид (T111f8vw2): сетка
        /// duoViews, зоны игроков, призраки зон и разделители; построение у подвида.</summary>
        internal readonly DuoScreenView duoScreen = null!; // internal: читатели напрямую (T111f8mw7)

        // Призраки для безоконных тестов (S123, T110g): переключатель UserAtReferenceRoot включён
        // у призрака игрового экрана, у зон игры вдвоём (T110k) и у второй сцены второго вида
        // (T109ze-a): во всех трёх призрак игрока стоит у корня эталона и сдвинут только своим
        // перемещением (S123, duel T107f).

        /// <summary>Поправка пола эталона (S32, T107f2): считается в LoadRecord, опускает призрак
        /// эталона на пол (SetGroundShift) и вычитается из высоты корня демонстрационных кадров
        /// игроков (DemoFrameOnFloor) — демонстрационный игрок стоит на том же полу.</summary>
        internal double referenceGroundShift; // internal: Regression/DuoPlayerLossRegression (T111f8sr)

        /// <summary>Приём показа быстрой проверки (S114, T110s3): тот же счётчик удержаний, что
        /// в полной настройке (SceneSetupShowAccept, T110s2) — время удержания из настроек,
        /// сброс при дрейфе больше 3 градусов. Порог задаёт конструктор из настройки (T110ae2).</summary>
        internal readonly SceneSetupShowAccept sceneCheckAccept; // internal: WindowSettingsLoader (T111f8mw3); создаёт конструктор из параметра сборки (T112s-b6-b)

        /// <summary>Выключатель «плоскости нет вовсе» для отладки и регрессии (T109u, T110d): временно прячет и демо-подмену сцены.</summary>
        internal bool gestureSceneSuppressed; // internal: Regression/PreGameStyleGesturesRegression (К16-j)

        /// <summary>Тело, которое даёт позу жестов до игры (S131, T131b1): человек игрока от
        /// PlayerPicker.PlayerId; поле каждый тик пишет UpdatePlayerPicker.</summary>
        internal int? gesturePersonId; // internal: InputWindowHost (T111f8in4)

        /// <summary>Шаг «Остановка танца» обучения (S137, T109ze): трекер позы игрока; выдержка
        /// по умолчанию StopPoseParams.HoldSec (четыре секунды) — та же, что в танце, по правилу
        /// владельца о задержках на неподвижное положение 3-5 секунд (T109zg); сработал — шаг
        /// засчитан.</summary>
        private readonly StopPoseTracker tutorialStopTracker; // создаётся в конструкторе с общими параметрами (T110ae2); живёт в окне, фича получает его в конструкторе (T111f5b)

        internal bool voiceFrozen;                              // часы индикатора голоса стоят (снимок состояния); internal: ShotBeams (T111f8st1)

        /// <summary>Запись открытой карточки (S66, T70): «Старт» грузит её, пусто — карточка не открыта.</summary>
        internal string cardSeq = string.Empty; // internal: Regression/PreGamePlaybackRegression, PreGameDemoHistoryRegression (T111f8sr)

        /// <summary>Игровое оформление (S52) — подвид (T111f8vw2): корень игрового экрана,
        /// обёртка игровой площади и сборка ступеней окна; построение у подвида.</summary>
        internal readonly HudShellView hudShell = null!; // internal: WindowViewParts (T111f8mw2)

        // подложка HUD сцены (S41): плотная плашка цвета фона — подписи «без сенсора»/«время»
        // читаются при любом зуме, призрак проходит под ней; в ghostPanel добавляется подложка,
        // содержимое правится по имени поля hud как раньше
        internal readonly Border hudPlate = new Border // internal: Regression/UiGameScreensRegression (T111f8sr)
        {
            Background = new SolidColorBrush(Color.FromArgb(0xB0, 0x0A, 0x0B, 0x0E)),
            CornerRadius = new CornerRadius(4),
            Padding = new Thickness(8, 4, 8, 4),
            Margin = new Thickness(14, 14, 8, 8), // прежний (8) плюс 6 сверху и слева
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            IsHitTestVisible = false,
        };
        internal readonly DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };

        // следящий кадр (S21, T12 → T22, аудит P2.12): логика авто-кадра/панорамы и данные
        // <seq>.cams.json (камера → CamTrack: root/bbox по t) вынесены в DanceLab.View.FrameFollower;
        // окно на тике кормит его числами окна/видео/слайдера и применяет итог к трансформам
        internal FrameFollower follower = new FrameFollower(new Dictionary<string, CamTrack>());

        /// <summary>Личное состояние одиночной игры (T107d): окно даёт к нему прежние имена полей.</summary>
        internal readonly UserBody soloBody = new UserBody(); // internal: читатели напрямую (T111f8mw7)


        /// <summary>Клиент локальной модели для советов (history, раздел 5, T103d2b): живёт
        /// с окном, запуск при показе экрана «Что потренировать», отложенная выгрузка при уходе
        /// с него, остановка при закрытии окна.</summary>
        internal AdvisorClient? advisor; // internal: Regression/PreGameDemoHistoryRegression (T111f8sr)

        internal AppMode mode = AppMode.Probe; // internal: WindowStartup (T111f8st4)
        // пол сцены (S15 + T17): валидный FloorY Kinect-кадра приоритетен, fallback — лодыжки
        // (2-й перцентиль высот, скользящее окно)
        private const int FloorRecalcTicks = 30; // пересчёт по лодыжкам не чаще раза в секунду (тики по 33 мс)
        /// <summary>Измеренная сенсором высота пола прямо под камерой, м (S133); NaN — плоскости пола
        /// ещё не было. Служит разницей для сдвига запасного пола и показом «рядом» на параметрах сцены.</summary>
        private double measuredFloorHeightM = double.NaN;

        // управление воспроизведением (S12-S14, S17, S19)
        // Поза остановки (specs/player/dance-flow.md, S101-S103): распознавание каждый тик
        // идущего трека, срабатывание ставит паузу с меню паузы и отметкой отката к началу позы
        internal readonly StopPoseTracker[] stopPoseTrackers; // internal: Regression/CaptureRunRegression (T111f8sr) // создаётся в конструкторе с общими параметрами (T110ae2)
        internal CanonicalFrame? stopPoseDemoFrame;  // синтетический кадр позы остановки вместо сенсора (регрессия, снимки состояний) // internal: Regression/UiStopPosePauseRegression, UiPauseContinueRegression (T111f8sr)

        // Ожидание начальной позы (specs/player/dance-flow.md, S104-S105): после «Старта» и
        // «Сначала» трек стоит на нуле, отсчёт начинается, когда поза игрока совпала с track.Sample(0)
        // и держалась время удержания из настроек (T110v, T110ae2) у каждого игрока
        internal CanonicalFrame? startGateDemoFrame; // internal: Regression/UiStartGateRegression.cs (T111f8sr) // синтетический кадр игрока вместо сенсора (регрессия, снимок start-gate)
        internal bool startGateSessionDemo; // internal: Regression/UiStartGateRegression.cs (T111f8sr)          // суррогат сенсорной сессии без человека в кадре: ожидание
        // Отладочная запись сеанса (specs/player/debug-journal.md, T110ad2): null — записи нет,
        // все вызовы окна через ?. (S8: игра без журнала не меняется). sessionRecorder — запись
        // скелета сеанса (S2), кадры суммируются в sessionSkeletonFrames для строки закрытия;
        // время последнего кадра живого сенсора — для строки gap (S5, одна строка на пропуск)
        internal SessionJournal? journal; // internal: Regression/PreGamePlaybackRegression (T111f8sr)

        // Общий вход команд (T111f2b2, specs/player/architecture.md, «Переходники: один
        // вход команд»): части создаёт конструктор; internal — поверхность проверок окна
        // (MainWindowFlowWiringTests), как GameGhost и другие гейты.
        internal readonly InputOptions inputOptions;
        internal readonly UserInput userInput;
        internal readonly FlowMachine machine;
        internal readonly FlowActions actions;
        internal readonly FlowGuards guards; // реестр условий строк (specs/player/architecture-change.md): фичи регистрируют условия по именам из PlayerFlow.Guards, как действия в actions
        internal readonly PreGameStepReaders stepReaders; // реестр читателей шага экрана до игры (T111f4b): линза берёт шаг из данных фич и вида
        internal readonly FlowCoordinator coordinator;
        internal readonly PointerInput pointerInput;
        internal readonly VoiceInput voiceInput;
        internal readonly KeyboardInput keyboardInput; // Space и R на ступени Play идут через общий вход (T111f3b1); internal: WindowKeys (T111f8mw1)
        private int sessionSkeletonFrames;

        /// <summary>Окно другой записи тура --tour-set (T42): копия Options с заменённым Seq.</summary>
        public MainWindow(Options opts, string seq) : this(opts.WithSeq(seq))
        {
        }

        public MainWindow(Options options, double sceneCheckHoldSec = TuningSettings.DefaultHoldSec)
        {
            opts = options;
            sceneCheckAccept = new(sceneCheckHoldSec, SceneSetupState.SceneSetupHoldDriftDeg); // приём показа быстрой проверки собирается при сборке окна (T112s-b6-b); до загрузки файла — умолчание
            sessionRecord.Clock = Clock; // запись кнопкой «Запись» живёт на часах окна (T112s-a9)
            sensorSession = new SensorSessionController(this, Clock); // вид панелей (ISensorSessionView, T112s-c8a) и сторож триала — на часах окна (T112s-a9)
            solver.Clock = Clock; // решатель настройки сцены живёт на часах окна (T112s-a9)
            tracker.Clock = Clock; // трекер ритуала живёт на часах окна (T112s-a9)
            ghost.AnchorClock = Clock; // фигура игрока живёт на часах окна (T112s-a9)
            secondGhost.AnchorClock = Clock; // вторая сцена: те же часы (T112s-a9)
            secondUserLeft.AnchorClock = Clock; // слой игрока слева второй сцены: те же часы (T112s-a9)
            secondUserRight.AnchorClock = Clock; // слой игрока справа второй сцены: те же часы (T112s-a9)
            secondSceneCanvases = new[] { secondGhost, secondUserLeft, secondUserRight }; // вторая сцена списком: один массив на все тики (S6, T109ze-b2)
            WindowJournal.Start(this);

            WindowJournal.RegisterClickHandler();
            // настройка запуска (T111f8mw3): tuning.json и объекты, которым нужно удержание, —
            // WindowSettingsLoader.ApplyTuning; поля readonly (duoRitual, tutorialStopTracker,
            // stopPoseTrackers, edgePager) присваивает конструктор, значения строит Make*
            WindowSettingsLoader.ApplyTuning(this);
            windowLoginState.DuoRitual = WindowSettingsLoader.MakeDuoRitual(this);
            tutorialStopTracker = WindowSettingsLoader.MakeTutorialStopTracker(this);
            stopPoseTrackers = WindowSettingsLoader.MakeStopPoseTrackers(this);
            edgePager = WindowSettingsLoader.MakeEdgePager(this);
            // настройка вида «Ракурсы эталона» (T111f8mw3): appearance.json и перекрытие
            // --camera2 — WindowSettingsLoader.ApplyAppearance; число ракурсов и перекрытие
            // --views — ApplyViewCount ниже, после построения частей окна (T112a8-b2)
            var appearance = WindowSettingsLoader.ApplyAppearance(this);

            // оформление окна (T111f8mw3): размер, рабочая область, границы полного экрана, фон,
            // отладочная панель с подписками, кольцо камер и кнопка игрового экрана —
            // WindowChromeSetup; readonly-поля
            // (debugPanel, cameraRing) присваивает конструктор, значения строит Make*
            WindowChromeSetup.ApplyWindowChrome(this);
            debugPanel = WindowChromeSetup.MakeDebugPanel(this);
            WindowChromeSetup.SubscribeDebugPanel(this);
            cameraRing = WindowChromeSetup.MakeCameraRing(this);
            WindowChromeSetup.SubscribeUiButton(this);

            // события носителей и их подписки (T111f8mw3) — WindowChromeSetup; поле carrierEvents
            // readonly, присваивает конструктор
            carrierEvents = WindowChromeSetup.MakeCarrierEvents(this);
            WindowChromeSetup.SubscribeCarriers(this);

            // сборка вида (T111f8mw2): трансформы видео, speedMedia, призрак, второй вид,
            // подложка HUD и табло отсчёта — WindowViewParts.BuildVideo; readonly-поля
            // итогового экрана, панели сенсора, экрана вдвоём и игрового оформления
            // присваивает конструктор, значения строит Make*
            WindowViewParts.BuildVideo(this);
            final = WindowViewParts.MakeFinal(this); // финальный экран (T20): карточка итогов в центре сцены призраков и сборка views — подвид FinalScreenView (T111f8vw1)
            sensorPanel = WindowViewParts.MakeSensorPanel(this); // панель сцены сенсора (S16) и подложка mainArea — подвид SensorPanelView (T111f8vw1)
            duoScreen = WindowViewParts.MakeDuoScreen(this); // игровой экран вдвоём (duel, S4, T107e) — подвид DuoScreenView (T111f8vw2)
            duoScreen.ZoneGhostLeft.AnchorClock = Clock; // холст зоны слева живёт на часах окна (T112s-a9)
            duoScreen.ZoneGhostRight.AnchorClock = Clock; // холст зоны справа: те же часы (T112s-a9)
            WindowViewParts.BuildMainArea(this);
            hudShell = WindowViewParts.MakeHudShell(this); // игровое оформление (S52) и ступени окна — подвид HudShellView (T111f8vw2)
            game.UseAngleRingElements(angleRing, ringButtons, ghost); // элементы кольца и призрак передаются хрому один раз (T112s-c8a, образец UseAttemptElements)
            settingsFeature.UsePlayAreaView(hudShell); // площадка передаётся фиче сразу после создания оболочки (T112s-c8a, ревью)
            preGame.UseGameRoot(hudShell.PlayRoot); // корень игры передаётся хрому один раз (T112s-c8a, образец UseAttemptElements)
            WindowViewParts.FinishBuild(this);

            // Общий вход команд (T111f2b2, «Переходники: один вход команд»): части собирает
            // WindowCommandInput (T111f8mw2) — включатели, вход, автомат, реестры действий
            // и условий, координатор; куда ведут «да» и «нет», решает таблица переходов.
            // Readonly-поля присваивает конструктор, значения строит Make*
            inputOptions = WindowCommandInput.MakeInputOptions(this);
            machine = WindowCommandInput.MakeMachine(this);
            actions = WindowCommandInput.MakeActions(this);
            guards = WindowCommandInput.MakeGuards(this);
            stepReaders = WindowCommandInput.MakeStepReaders(this);
            coordinator = WindowCommandInput.MakeCoordinator(this);
            userInput = WindowCommandInput.MakeUserInput(this);
            attemptFlow = WindowCommandInput.MakeAttemptFlow(this); // события попытки (T111f3b4+T111f3c1a): автомат и координатор созданы выше; до RegisterFlowActions и до первого обращения фичи
            preGameFlow = WindowCommandInput.MakePreGameFlow(this); // события до игры (T111f4): вход команд создан выше; фичам поверхность передадут задачи семейств (T111f4c-j)
            WindowCommandInput.WireFlows(this);
            gestureInput = WindowCommandInput.MakeGestureInput(this);
            pointerInput = WindowCommandInput.MakePointerInput(this);
            keyboardInput = WindowCommandInput.MakeKeyboardInput(this);
            WindowCommandInput.WireActions(this);
            voice = WindowCommandInput.MakeVoice(this);
            preGame.VoiceToggled += ToggleVoice; // кнопка микрофона в шапке (S90)
            voiceInput = WindowCommandInput.MakeVoiceInput(this);
            WindowCommandInput.WireVoiceHandlers(this);
            WindowCommandInput.WireProfiles(this);

            // число ракурсов пишется здесь, после построения частей окна: метод состояния вида
            // строит медиа-часть окна (T112a8-b2); до подписок и запуска таймера
            WindowSettingsLoader.ApplyViewCount(this, appearance);

            // подписки игрового экрана и финала, стартовый режим --mode scene и строка
            // состояния — WindowViewParts.SubscribeScreens (T111f8mw2)
            WindowViewParts.SubscribeScreens(this);
            WindowChromeSetup.ApplyStartValues(this); // стартовые значения скорости и кадра (T111f12d): части окна и вход команд собраны
            PreviewKeyDown += (s, e) => WindowKeys.OnPreviewKeyDown(this, e);
            timer.Tick += (s, e) => OnTick();
            timer.Start();
            Closing += (s, e) => StopNow();
            Loaded += async (s, e) => await ApplyStartup();
        }

        // --- Диагностика «Сначала» (T106h): только в режиме регрессии (--regress ...), в обычной
        // игре окно ничего не печатает. Строки копятся в буфер, регрессия сливает их в свой лог.
        // При поставленном флаге DiagForced часы не смотрятся (T112w-d2). ---
        private bool RestartDiagActive => opts.Regress != null && (restartState.DiagForced
            || (restartState.DiagClock.IsRunning && restartState.DiagClock.Elapsed.TotalSeconds <= 2.0));
    }
}


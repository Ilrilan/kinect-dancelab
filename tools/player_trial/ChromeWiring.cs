// T111f8sl38b: сборка подвидов игрового экрана и слоя наложений — настоящий тип ChromeWiring
// вместо тела конструктора GameChrome (правило спеки specs/player/trial-architecture.md,
// раздел «Виды»: разрезание класса на файлы-частицы (partial) способом не считается).
// Тело конструктора и BuildOverlay перенесены из GameChrome.cs слово в слово; порядок
// создания подвидов и порядок детей в слое наложений прежние, строка в строку.
// Скрытие индикатора позы и правило нижней полосы приходят делегатами от окна;
// состояние паузы и запрос меню подвиды держат сами (T111f8gc1).
// Спека: specs/player/trial.md, раздел «Игровой экран (S50-S57)».

using System;
using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>
    /// Сборка игрового экрана (S52-S55): создаёт подвиды полос HUD, слоя наложений,
    /// меню паузы и экранов ракурсов, строит Top, Bottom и Overlay. Логики воспроизведения
    /// нет; скрытие индикатора позы и правило нижней полосы приходят делегатами.
    /// </summary>
    internal sealed class ChromeWiring
    {
        /// <summary>Верхняя полоса HUD (S52) — подвид TopBand (T111f8m): название трека,
        /// надпись ракурса, плашка «Совпадение», «К трекам» и отладка.</summary>
        private readonly TopBand topBand = null!;

        /// <summary>Нижняя полоса HUD (S52) — подвид BottomBand (T111f8m): плей/рестарт,
        /// «Старт», «Остановить показ», скорость, кнопка ракурса; внутри — ProgressTrack
        /// и ZoomControl.</summary>
        private readonly BottomBand bottomBand = null!;

        /// <summary>Дорожка времени (T111f8m) — подвид нижней полосы: время и заполнение.</summary>
        private readonly ProgressTrack progressTrack = null!;

        /// <summary>Ползунок кадра (T111f8m) — подвид нижней полосы: ползунок и значение.</summary>
        private readonly ZoomControl zoomControl = null!;

        /// <summary>Показ итоговой карточки и полосы итогов (S55, S151, T110y4) — подвид
        /// FinalResultsView (T111f8sl34): построение FinalCard и FinalBand, показ и скрытие,
        /// флаг итогов у подвида.</summary>
        private readonly FinalResultsView finalOverlay = null!;

        /// <summary>Ожидание начальной позы (S104) — подвид StartGate (T111f8sl16):
        /// построение, раскладка и доля удержания у подвида; открытие ведёт вид.</summary>
        private readonly StartGate startGate = null!;

        /// <summary>Таблетка «Пауза» (S54) — подвид PausePillView (T111f8sl24): построение
        /// и правило видимости у подвида; состояние и соседние элементы вид передаёт
        /// функциями.</summary>
        private readonly PausePillView pausePill = null!;

        /// <summary>Отсчёт и «Приготовиться» (S54, S102) — подвид CountdownView (T111f8sl24):
        /// построение, анимация и показ у подвида.</summary>
        private readonly CountdownView countdown = null!;

        /// <summary>Надпись «Показ» (S106, T109o2) — подвид PreviewPillView (T111f8sl24).</summary>
        private readonly PreviewPillView previewPill = null!;

        /// <summary>Плашка голосовой фразы (S88, T82) — подвид VoicePhrasePill (T111f8sl34):
        /// построение и показ у подвида; место в оверлее ведёт вид.</summary>
        private readonly VoicePhrasePill voicePill = null!;

        /// <summary>Индикатор позы остановки (S107, T110p) — подвид StopPoseHoldView
        /// (T111f8sl24): построение и текст секунд у подвида; видимость и флаги ведёт вид.</summary>
        private readonly StopPoseHoldView stopPose = null!;

        /// <summary>Строки «имя NN%» над зонами и подсказки «игрока не видно» (trial-duel,
        /// S5-S8, T107e, T107f) — подвид DuelZoneViews (T111f8sl34): построение, заполнение
        /// и показ у подвида; размещение элементов в панелях зон ведёт окно.</summary>
        private readonly DuelZoneViews zoneViews = null!;

        /// <summary>Экраны ракурсов на паузе (S148, T109le) — подвид PauseCameraScreens
        /// (T111f8j): элементы, состояние и операции экранов «Ракурс» и «Ракурсы эталона»
        /// живут в отдельном классе; связь — три действия (скрыть планшет меню паузы,
        /// вернуть меню по запрошенному состоянию, обновить таблетку) и восемь событий.</summary>
        private readonly PauseCameraScreens screens = null!;

        /// <summary>Меню паузы (S103, S148) — подвид PauseMenuBand (T111f8sl16): построение
        /// и раскладка у подвида; открытие ведёт вид.</summary>
        private readonly PauseMenuBand pauseMenu = null!;

        /// <summary>Верхняя полоса HUD (S52).</summary>
        public FrameworkElement Top { get; }

        /// <summary>Нижняя полоса HUD (S52).</summary>
        public FrameworkElement Bottom { get; }

        /// <summary>Слой поверх сцены (S54-S55): пауза, отсчёт, карточка результатов, меню ракурса.</summary>
        public FrameworkElement Overlay { get; }

        /// <summary>Корень плашки индикатора позы остановки (S107, T110p) — элемент слоя Overlay.</summary>
        public FrameworkElement StopPoseRoot { get; private set; } = null!;

        /// <summary>Панель меню паузы (S103, S148): корень целей жестов на паузе — элемент слоя Overlay.</summary>
        public Panel PauseMenuRoot { get; private set; } = null!;

        /// <summary>Нижняя полоса HUD показывает игровой UI (правило видимости T110y1b).</summary>
        public bool GameUiShown => bottomBand.GameUiShown;

        /// <summary>Подвиды для переходников окна: прежние поля GameChrome (T111f8sl38b).</summary>
        public TopBand TopBand => topBand;
        public BottomBand BottomBand => bottomBand;
        public ProgressTrack ProgressTrack => progressTrack;
        public ZoomControl ZoomControl => zoomControl;
        public FinalResultsView FinalOverlay => finalOverlay;
        public StartGate StartGate => startGate;
        public PausePillView PausePill => pausePill;
        public CountdownView Countdown => countdown;
        public PreviewPillView PreviewPill => previewPill;
        public VoicePhrasePill VoicePill => voicePill;
        public StopPoseHoldView StopPose => stopPose;
        public DuelZoneViews ZoneViews => zoneViews;
        public PauseCameraScreens Screens => screens;
        public PauseMenuBand PauseMenu => pauseMenu;

        /// <summary>Сборка подвидов игрового экрана (T111f8sl38b): тело конструктора
        /// GameChrome перенесено слово в слово, обращения к состоянию вида заменены
        /// делегатами; состояние паузы и запрос меню читаются у подвидов (T111f8gc1).</summary>
        public ChromeWiring(string countdownFillColor, Action hideStopPose, Action updatePausePill,
            Action updateBottomVisibility)
        {
            // Карточка результатов и полоса итогов — подвид FinalResultsView (T111f8sl34):
            // построение, показ и флаг итогов у подвида; связь — три действия вида: скрыть
            // индикатор позы остановки (итог поверх индикатора, S107, T110p), обновить
            // таблетку «Пауза», правило нижней полосы HUD (T110y1b).
            finalOverlay = new FinalResultsView(
                hideStopPose: hideStopPose,
                updatePausePill: updatePausePill,
                updateBottomVisibility: updateBottomVisibility);
            pauseMenu = new PauseMenuBand();
            startGate = new StartGate();

            // Строки зон и подсказки «игрока не видно» — подвид DuelZoneViews (T111f8sl34):
            // построение и заполнение у подвида; размещение в панелях зон ведёт окно.
            zoneViews = new DuelZoneViews();

            // Экраны ракурсов паузы — подвид PauseCameraScreens (T111f8j): связь — три
            // действия (скрыть планшет меню паузы, вернуть меню по запрошенному состоянию,
            // обновить таблетку «Пауза»); события затемнений поднимает окно (T111f8sl38b).
            screens = new PauseCameraScreens(
                hidePauseMenu: () => pauseMenu.Root.Visibility = Visibility.Collapsed,
                restorePauseMenu: () => pauseMenu.Root.Visibility = pauseMenu.MenuRequested ? Visibility.Visible : Visibility.Collapsed,
                updatePill: updatePausePill);

            // Верхняя полоса — подвид TopBand (T111f8m): построение и сеттеры у подвида;
            // «К трекам» объявляет команду сама (T111f5d2p), отладка остаётся событием окна.
            topBand = new TopBand();
            Top = topBand.Build();

            // Дорожка времени и ползунок кадра — подвиды нижней полосы (T111f8m); нижняя
            // полоса читает у подвидов состояние меню паузы и итогов для правила видимости;
            // её кнопки объявляют команды сами (T111f5d2p), скорость остаётся событием окна.
            progressTrack = new ProgressTrack();
            zoomControl = new ZoomControl();
            bottomBand = new BottomBand(progressTrack, zoomControl,
                () => pauseMenu.MenuRequested, () => finalOverlay.Shown);
            Bottom = bottomBand.Build();

            // Плашка паузы, отсчёт и «Приготовиться», плашка показа, плашка голосовой фразы,
            // индикатор позы остановки — подвиды (T111f8sl24, T111f8sl34): построение и
            // правило видимости у подвида.
            pausePill = new PausePillView(
                () => countdown.Root.Visibility,
                () => finalOverlay.Card.Visibility,
                () => pauseMenu.Root.Visibility,
                () => screens.CameraOpen,
                () => screens.ViewsOpen,
                () => startGate.Root.Visibility);
            countdown = new CountdownView(countdownFillColor, updatePausePill);
            previewPill = new PreviewPillView();
            voicePill = new VoicePhrasePill();
            stopPose = new StopPoseHoldView(countdownFillColor);
            Overlay = BuildOverlay();
        }

        /// <summary>Слой Overlay: таблетка паузы, отсчёт, карточка результатов, меню ракурса (S54-S55).</summary>
        private FrameworkElement BuildOverlay()
        {
            var overlay = new Grid();

            // Таблетка «Пауза» вверху по центру — подвид PausePillView (T111f8sl24):
            // построение и правило видимости у подвида; клики сквозь неё не нужны.
            overlay.Children.Add(pausePill.Root);

            // Надпись «Показ» (S106, trial-dance-flow.md, T109o2) — подвид PreviewPillView
            // (T111f8sl24): таблетка на месте таблетки «Пауза»; показывается только в режиме
            // показа (SetPreview).
            overlay.Children.Add(previewPill.Root);

            // последняя голосовая фраза на паузе (specs/player/trial-voice-menu.md, S88, T82) —
            // подвид VoicePhrasePill (T111f8sl34): пластина под таблеткой «Пауза».
            overlay.Children.Add(voicePill.Root);

            // Отсчёт и надпись «Приготовиться» — подвид CountdownView (T111f8sl24):
            // кольцо 260 с цифрой и надпись под кольцом построены у подвида.
            overlay.Children.Add(countdown.Root);
            overlay.Children.Add(countdown.PrepareText);

            // Индикатор позы остановки (S107, trial-dance-flow.md, T110p) — подвид
            // StopPoseHoldView (T111f8sl24): плашка 220 на 140 по центру игрового экрана
            // построена у подвида; кликов не ловит, без анимации; показывает и прячет
            // SetStopPoseHold.
            StopPoseRoot = stopPose.Root;
            overlay.Children.Add(stopPose.Root);

            // Карточка результатов — подвид FinalResultsView (T111f8sl34): построение
            // карточки FinalCard у подвида.
            overlay.Children.Add(finalOverlay.Card);

            // Полоса итоговой карточки — подвид FinalResultsView (T111f8sl34): построение
            // полосы FinalBand у подвида. Панель добавлена до меню паузы: экран положений поверх.
            overlay.Children.Add(finalOverlay.BandRoot);

            // Меню паузы — подвид PauseMenuBand (T111f8sl16): построение у подвида.
            // Панель добавлена до меню ракурса: экран положений поверх.
            pauseMenu.Build();
            PauseMenuRoot = pauseMenu.Root;
            overlay.Children.Add(PauseMenuRoot);

            // Ожидание начальной позы — подвид StartGate (T111f8sl16): построение у подвида.
            // Добавлено до меню ракурса: экран положений поверх.
            overlay.Children.Add(startGate.Build());

            // Экраны ракурсов на паузе (S146, S148, T109le) — подвид PauseCameraScreens
            // (T111f8j): построение в классе подвида, сюда — только добавление в слой.
            // Порядок важен: экраны добавлены последними, поверх меню паузы.
            screens.Attach(overlay);

            return overlay;
        }
    }
}

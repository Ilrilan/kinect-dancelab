// T58a+T58b: игровое оформление окна пробного плеера — GameStyle и GameChrome.
// Верхняя и нижняя полосы HUD и слой Overlay: пауза, отсчёт, карточка результатов,
// меню ракурса. Кодом, без XAML.
// Спека: specs/player/trial.md, раздел «Игровой экран (S50-S57)».

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    /// <summary>
    /// Игровой HUD (S52-S55): верхняя полоса (трек, ракурс, оценка, отладка), нижняя полоса
    /// (плей/рестарт/старт, таймер с дорожкой, скорость, «Кадр», ракурс) и слой Overlay
    /// (пауза, отсчёт, карточка результатов, меню ракурса).
    /// Только элементы и стиль; логики воспроизведения нет.
    /// </summary>
    internal sealed partial class GameChrome
    {
        /// <summary>Ступени скорости «0,5×», «1×», «1,5×», «2×» (specs/player/trial-labels.md, раздел 1,
        /// запятая как десятичный разделитель — решение 18.12.2026, T109le):
        /// один источник текстов и значений для кнопок игрового экрана и ряда «Скорость» на карточке записи (T93).</summary>
        public static (string Text, double Speed)[] SpeedSteps { get; } = new[]
        {
            ("0,5×", 0.5),
            ("1×", 1.0),
            ("1,5×", 1.5),
            ("2×", 2.0),
        };

        private const string CountdownFillColor = "#B30B0C10";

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

        // Кольцо отсчёта — подвид CountdownView (T111f8sl24); поле оставлено виду: его читает
        // частица GameChrome.NoButton.cs (правило кнопки «Нет»).
        private Grid _countdown = null!;
        private Border _finalCard = null!;

        /// <summary>Карточка результатов (S55) — подвид FinalCard (T111f8sl16): построение
        /// и заполнение вариантов одиночной игры и вдвоём у подвида; показ ведёт вид.</summary>
        private readonly FinalCard finalCard = null!;

        /// <summary>Полоса итогов (S151, T110y4) — подвид FinalBand (T111f8sl16):
        /// построение и раскладка от игровой площади у подвида; видимость ведёт вид.</summary>
        private readonly FinalBand finalBand = null!;

        /// <summary>Меню паузы (S103, S148) — подвид PauseMenuBand (T111f8sl16): построение
        /// и раскладка у подвида; открытие ведёт вид.</summary>
        private readonly PauseMenuBand pauseMenu = null!;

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

        /// <summary>Индикатор позы остановки (S107, T110p) — подвид StopPoseHoldView
        /// (T111f8sl24): построение и текст секунд у подвида; видимость и флаги ведёт вид.</summary>
        private readonly StopPoseHoldView stopPose = null!;

        /// <summary>Итоговая карточка показана (S151, T110y4): нижняя полоса HUD скрыта
        /// правилом UpdateBottomVisibility, полоса итогов видна.</summary>
        private bool _finalShown;

        /// <summary>Строки «имя NN%» над зонами игрового экрана вдвоём (trial-duel, S5-S6,
        /// T107e): имя цветом текста, процент цветом и начертанием процента шапки;
        /// той же строкой, деталей («итог», «ошибки») нет; без оценки — прочерк.</summary>
        private readonly TextBlock[] _zoneScores = new TextBlock[2];

        /// <summary>Подсказки «игрока не видно» в зонах (trial-duel, S8, T107f).</summary>
        private readonly Border[] _zoneHints = new Border[2];

        // Состояние паузы: читают правило таблетки (подвид через функцию) и частица
        // GameChrome.NoButton.cs.
        private bool _pausePaused;
        private Border _voicePill = null!;
        private TextBlock _voicePillText = null!;

        /// <summary>Размер окна для расчёта меню паузы (S148, T109m5): окно передаёт по своему
        /// SizeChanged, как PreGameChrome.UpdateGridMetrics, — оверлей лежит между полосами HUD
        /// и по высоте окну не равен (592 из 780 при высоте окна 780).</summary>
        private double _windowWidth;
        private double _windowHeight;

        /// <summary>Экраны ракурсов на паузе (S148, T109le) — подвид PauseCameraScreens
        /// (T111f8j): элементы, состояние и операции экранов «Ракурс» и «Ракурсы эталона»
        /// живут в отдельном классе; связь — три действия (скрыть планшет меню паузы,
        /// вернуть меню по запрошенному состоянию, обновить таблетку) и восемь событий.</summary>
        private readonly PauseCameraScreens screens = null!;

        /// <summary>Меню паузы открыто (SetPauseMenu): экран положений прячет его планшет,
        /// закрытие экрана возвращает.</summary>
        private bool _pauseMenuRequested;

        /// <summary>Верхняя полоса HUD (S52).</summary>
        public FrameworkElement Top { get; }

        /// <summary>Нижняя полоса HUD (S52).</summary>
        public FrameworkElement Bottom { get; }

        /// <summary>Слой поверх сцены (S54-S55): пауза, отсчёт, карточка результатов, меню ракурса.</summary>
        public FrameworkElement Overlay { get; }

        /// <summary>Корень экрана положений на паузе (S148, T109le): цели жестов при открытом
        /// экране — только его кнопки (подвид `PauseCameraScreens`, T111f8j).</summary>
        public Panel PauseCameraRoot => screens.CameraRoot;

        /// <summary>Корень экрана «Ракурсы эталона» на паузе (S134, S146, T109le)
        /// (подвид `PauseCameraScreens`, T111f8j).</summary>
        public Panel PauseViewsRoot => screens.ViewsRoot;

        /// <summary>Экран положений на паузе открыт (S148, T109le) — для проверок регрессии
        /// и «нет» головой (подвид `PauseCameraScreens`, T111f8j).</summary>
        public bool PauseCameraOpen => screens.CameraOpen;

        /// <summary>Экран «Ракурсы эталона» на паузе открыт (S134, T109le)
        /// (подвид `PauseCameraScreens`, T111f8j).</summary>
        public bool PauseViewsOpen => screens.ViewsOpen;

        /// <summary>Угловая кнопка текущей страницы экрана положений («Ракурсы ›»/«Основной ›»,
        /// S146) — для проверок регрессии; на страницах без угла — null (правка T110y2f)
        /// (подвид `PauseCameraScreens`, T111f8j).</summary>
        public FrameworkElement? PauseCameraCornerButton => screens.CornerButton;

        /// <summary>Индикатор листания показан на паузе (S149, правка T110y2f) — для безоконных
        /// проверок раскладки (подвид `PauseCameraScreens`, T111f8j).</summary>
        internal bool PausePageIndicatorVisible => screens.IndicatorVisible;

        /// <summary>Контур кольца «›» индикатора паузы — для безоконных проверок раскладки
        /// (подвид `PauseCameraScreens`, T111f8j).</summary>
        internal FrameworkElement PausePageRingForwardElement => screens.RingForwardElement;

        /// <summary>Стрелка «›» индикатора паузы — для безоконных проверок раскладки
        /// (подвид `PauseCameraScreens`, T111f8j).</summary>
        internal FrameworkElement PausePageArrowForwardElement => screens.ArrowForwardElement;

        /// <summary>Панель меню паузы (S103, S148): корень целей жестов на паузе — кнопки меню;
        /// полосы HUD целей жеста не имеют (их Tag «no-gesture» целиком).</summary>
        public Panel PauseMenuRoot { get; private set; } = null!;

        /// <summary>Корень полосы итоговой карточки (S151, T110y4): строка подсказки и полоса
        /// «Старт»/«К трекам» внизу — цели жестов на итогах, как у меню паузы.</summary>
        public Panel FinalBandRoot { get; private set; } = null!;

        /// <summary>Итоговая карточка показана (S151, T110y4) — для проверок регрессии.</summary>
        public bool FinalShown => _finalShown;

        /// <summary>Кнопка ракурса «◉» нижней полосы — для проверок регрессии (T96).</summary>
        public FrameworkElement CameraButtonElement => bottomBand.CameraButtonElement;

        /// <summary>Надпись «Приготовиться» под кольцом отсчёта — для проверок регрессии (T109m).</summary>
        public FrameworkElement PrepareTextElement => countdown.PrepareText;

        /// <summary>Индикатор позы остановки показан (S107, T110p) — для тестов и регрессии.</summary>
        public bool StopPoseHoldVisible { get; private set; }

        /// <summary>Число секунд на индикаторе позы остановки (S107, T110p) — для тестов и регрессии.</summary>
        public int StopPoseHoldSeconds { get; private set; }

        /// <summary>Корень плашки индикатора позы остановки (S107, T110p) — для тестов.</summary>
        public FrameworkElement StopPoseHoldRoot { get; private set; } = null!;

        /// <summary>Текст «Ракурс —» верхней полосы — для проверок регрессии (T96).</summary>
        public FrameworkElement CameraTextElement => topBand.CameraTextElement;

        /// <summary>Текст названия трека верхней полосы — для проверок регрессии (T98c).</summary>
        public FrameworkElement TrackTextElement => topBand.TrackTextElement;

        public event EventHandler? DebugClick;

        /// <summary>Экраны ракурсов паузы: щелчок по затемнению экрана положений (S148) —
        /// PauseScreensCloseClick, по затемнению «Ракурсов эталона» (S146) — PauseViewsCloseClick
        /// (подвид `PauseCameraScreens`, T111f8j). Это не кнопки: PointerInput их не видит,
        /// команду подаёт подписка окна (T111f3b3). Прочие кнопки игрового экрана объявляют
        /// команды сами (T111f5d2p): мышь и жест ведёт таблица переходов; событиями остаются
        /// отладка (DebugClick, не команда таблицы), скорость и кадр (ползунки).</summary>
        public event EventHandler? PauseScreensCloseClick, PauseViewsCloseClick;

        public event EventHandler<double>? SpeedSelected, ZoomSelected;

        public GameChrome()
        {
            // Блоки оверлея — подвиды (T111f8sl16): построение и раскладка у подвида.
            finalCard = new FinalCard();
            finalBand = new FinalBand();
            pauseMenu = new PauseMenuBand();
            startGate = new StartGate();

            for (var i = 0; i < _zoneScores.Length; i++)
            {
                _zoneScores[i] = new TextBlock
                {
                    FontSize = 20,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                SetZoneScore(i, string.Empty, false, 0);
                _zoneHints[i] = MakeZoneHint();
            }

            // Экраны ракурсов паузы — подвид PauseCameraScreens (T111f8j): связь — три
            // действия (скрыть планшет меню паузы, вернуть меню по запрошенному состоянию,
            // обновить таблетку «Пауза») и два события затемнений, которые вид поднимает
            // окну; кнопки экранов объявляют команды сами (T111f5d2p).
            screens = new PauseCameraScreens(
                hidePauseMenu: () => pauseMenu.Root.Visibility = Visibility.Collapsed,
                restorePauseMenu: () => pauseMenu.Root.Visibility = _pauseMenuRequested ? Visibility.Visible : Visibility.Collapsed,
                updatePill: UpdatePausePill);
            screens.PauseScreensCloseClick += (sender, e) => PauseScreensCloseClick?.Invoke(this, EventArgs.Empty);
            screens.PauseViewsCloseClick += (sender, e) => PauseViewsCloseClick?.Invoke(this, EventArgs.Empty);

            // Верхняя полоса — подвид TopBand (T111f8m): построение и сеттеры у подвида;
            // «К трекам» объявляет команду сама (T111f5d2p), отладка остаётся событием.
            topBand = new TopBand();
            topBand.DebugClick += (sender, e) => DebugClick?.Invoke(this, EventArgs.Empty);
            Top = topBand.Build();
            AttachNoButton((Grid)Top); // «Нет» на паузе и итогах (S155, T155b) — кнопка и её раскладка в GameChrome.NoButton.cs

            // Дорожка времени и ползунок кадра — подвиды нижней полосы (T111f8m); нижняя
            // полоса читает у вида состояние меню паузы и итогов для правила видимости;
            // её кнопки объявляют команды сами (T111f5d2p), скорость остаётся событием.
            progressTrack = new ProgressTrack();
            zoomControl = new ZoomControl();
            zoomControl.ZoomSelected += (sender, e) => ZoomSelected?.Invoke(this, e);
            bottomBand = new BottomBand(progressTrack, zoomControl,
                () => _pauseMenuRequested, () => _finalShown);
            bottomBand.SpeedSelected += (sender, e) => SpeedSelected?.Invoke(this, e);
            Bottom = bottomBand.Build();

            // Плашка паузы, отсчёт и «Приготовиться», плашка показа, индикатор позы
            // остановки — подвиды (T111f8sl24): построение и правило видимости у подвида.
            pausePill = new PausePillView(
                () => _pausePaused,
                () => _countdown.Visibility,
                () => _finalCard.Visibility,
                () => pauseMenu.Root.Visibility,
                () => screens.CameraOpen,
                () => screens.ViewsOpen,
                () => startGate.Root.Visibility);
            countdown = new CountdownView(CountdownFillColor, UpdatePausePill);
            _countdown = countdown.Root;
            previewPill = new PreviewPillView();
            stopPose = new StopPoseHoldView(CountdownFillColor);
            Overlay = BuildOverlay();
        }

        /// <summary>Подсказка «игрока не видно» в зоне (trial-duel, S8, T107f): таблетка того же
        /// стиля, что «Пауза» в оверлее; размещается в панели зоны окном, по умолчанию скрыта.</summary>
        private static Border MakeZoneHint()
        {
            var hint = GameStyle.MakePlate();
            hint.Padding = new Thickness(14, 6, 14, 6);
            hint.HorizontalAlignment = HorizontalAlignment.Center;
            hint.VerticalAlignment = VerticalAlignment.Bottom;
            hint.Margin = new Thickness(0, 0, 0, 12);
            hint.IsHitTestVisible = false;
            hint.Child = GameStyle.MakeText("игрока не видно", 15, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            hint.Visibility = Visibility.Collapsed;
            return hint;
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

            // последняя голосовая фраза на паузе (specs/player/trial-voice-menu.md, S88, T82): пластина под таблеткой «Пауза»
            _voicePillText = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));
            _voicePill = GameStyle.MakePlate();
            _voicePill.Padding = new Thickness(12, 4, 12, 4);
            _voicePill.HorizontalAlignment = HorizontalAlignment.Center;
            _voicePill.VerticalAlignment = VerticalAlignment.Top;
            _voicePill.Margin = new Thickness(0, 60, 0, 0);
            _voicePill.IsHitTestVisible = false;
            _voicePill.Child = _voicePillText;
            _voicePill.Visibility = Visibility.Collapsed;
            overlay.Children.Add(_voicePill);

            // Отсчёт и надпись «Приготовиться» — подвид CountdownView (T111f8sl24):
            // кольцо 260 с цифрой и надпись под кольцом построены у подвида.
            overlay.Children.Add(countdown.Root);
            overlay.Children.Add(countdown.PrepareText);

            // Индикатор позы остановки (S107, trial-dance-flow.md, T110p) — подвид
            // StopPoseHoldView (T111f8sl24): плашка 220 на 140 по центру игрового экрана
            // построена у подвида; кликов не ловит, без анимации; показывает и прячет
            // SetStopPoseHold.
            StopPoseHoldRoot = stopPose.Root;
            overlay.Children.Add(stopPose.Root);

            // Карточка результатов — подвид FinalCard (T111f8sl16): построение у подвида.
            _finalCard = finalCard.Build();
            overlay.Children.Add(_finalCard);

            // Полоса итоговой карточки — подвид FinalBand (T111f8sl16): построение у подвида.
            // Панель добавлена до меню паузы: экран положений поверх.
            FinalBandRoot = finalBand.Build();
            overlay.Children.Add(FinalBandRoot);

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

        /// <summary>Название трека: «LO · базовый · mLO5».</summary>
        public void SetTrack(string title)
            => topBand.SetTrack(title);

        /// <summary>Ракурс (specs/player/trial-labels.md, раздел 3): в игре «Ракурс 5», в отладке «Ракурс c05».</summary>
        public void SetCamera(string camera, bool gameForm)
            => topBand.SetCamera(camera, gameForm);

        /// <summary>Время «m:ss / m:ss» и заполнение дорожки; duration ≤ 0 → «--:--».</summary>
        public void SetTime(double tSec, double durationSec)
            => progressTrack.SetTime(tSec, durationSec);

        /// <summary>Оценка: число «NN%» и подстрока «итог N% · ошибки E» или прочерк.</summary>
        public void SetScore(bool hasScore, double running01, double total01, int errors)
            => topBand.SetScore(hasScore, running01, total01, errors);

        /// <summary>Строка «имя NN%» над зоной игрового экрана вдвоём (trial-duel, S5-S6, T107e):
        /// имя цветом текста, бегущий процент цветом и начертанием процента шапки, одной строкой;
        /// без оценки — прочерк. Деталей («итог», «ошибки») у строки зоны нет.</summary>
        public void SetZoneScore(int index, string name, bool hasScore, double running01)
        {
            var percent = hasScore
                ? Math.Round(running01 * 100).ToString(CultureInfo.InvariantCulture) + "%"
                : "—";
            var block = _zoneScores[index];
            block.Inlines.Clear();
            block.Inlines.Add(new Run(name)
            {
                Foreground = GameStyle.Solid(GameStyle.TextColor),
                FontWeight = FontWeights.SemiBold,
            });
            block.Inlines.Add(new Run(" " + percent)
            {
                Foreground = GameStyle.Solid(GameStyle.ScoreColor),
                FontWeight = FontWeights.Bold,
            });
        }

        /// <summary>Текст строки зоны «имя NN%» — для проверок регрессии (T107e).</summary>
        public string ZoneScoreLine(int index) => _zoneScores[index].Text;

        /// <summary>Элемент строки зоны для размещения над холстом зоны (T107e).</summary>
        public FrameworkElement ZoneScoreElement(int index) => _zoneScores[index];

        /// <summary>Игра вдвоём на экране (trial-duel, S6, T107f): плашка «Совпадение» шапки
        /// скрыта — проценты только над зонами; в одиночной игре и на экранах до трека видна.
        /// Зовёт раскладка duo (UpdateDuoLayout) вместе с переключением сетки.</summary>
        public void SetDuoScreen(bool duoOn)
            => topBand.SetDuoScreen(duoOn);

        /// <summary>Режим показа (S106, trial-dance-flow.md, T109o2): надпись «Показ» и кнопка
        /// «Остановить показ» показаны, плашка «Совпадение» скрыта — оценка в показе не
        /// считается; вместе с вдвоём (SetDuoScreen) через UpdateScorePlate.</summary>
        public void SetPreview(bool on)
        {
            topBand.SetPreview(on); // плашка «Совпадение» — подвид (T111f8m)
            previewPill.SetVisible(on);
            bottomBand.SetPreviewStopVisible(on);
        }

        /// <summary>Плашка «Совпадение» шапки — для проверок регрессии (T107f).</summary>
        public FrameworkElement ScorePlateElement => topBand.ScorePlateElement;

        /// <summary>Подсказка зоны «игрока не видно» (trial-duel, S8, T107f): показывается,
        /// когда тела места нет дольше секунды, убирается при возврате тела.</summary>
        public void SetZoneLost(int index, bool lost)
        {
            _zoneHints[index].Visibility = lost ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Элемент подсказки зоны для размещения в панели зоны (T107f).</summary>
        public FrameworkElement ZoneHintElement(int index) => _zoneHints[index];

        /// <summary>Глиф play-кнопки: «⏸» при воспроизведении, иначе «▶»; подсказка меняется вместе с глифом.</summary>
        public void SetPlaying(bool playing)
            => bottomBand.SetPlaying(playing);

        /// <summary>Отметить выбранный сегмент скорости (допуск 0.01).</summary>
        public void SetSpeed(double speed)
            => bottomBand.SetSpeed(speed);

        /// <summary>Задать «Кадр» слайдером и подписью, не вызывая ZoomSelected.</summary>
        public void SetZoom(double zoom)
            => zoomControl.SetZoom(zoom);

        /// <summary>Таблетка «Пауза» (S54): видна только при паузе без отсчёта и без карточки результатов.</summary>
        public void SetPaused(bool paused)
        {
            _pausePaused = paused;
            UpdatePausePill();
        }

        /// <summary>Таблетка «Пауза» (S54): правило видимости ведёт подвид PausePillView
        /// (T111f8sl24); после него обновляется кнопка «Нет» (S155, T155b).</summary>
        private void UpdatePausePill()
        {
            pausePill.Update();
            UpdateNoButton(); // «Нет» на паузе и итогах (S155, T155b) — видимость ведёт частица GameChrome.NoButton.cs
        }

        /// <summary>Меню паузы (S103, S148): открыть или закрыть; открывается на любой паузе
        /// трека — позой остановки, клавишей или кнопкой. Запрошенное состояние помнится:
        /// экран положений прячет планшет меню, закрытие экрана возвращает (T109le). При
        /// открытии нижняя полоса HUD скрыта, при закрытии возвращается; верхняя видна
        /// (S148, редакция 3, T110y1). Повторный вызов с тем же состоянием нижнюю полосу HUD
        /// не трогает (правка первого контура T110y1b): окно зовёт SetPauseMenu(false) вне
        /// паузы при каждом обновлении игры и не должен возвращать полосу, скрытую отладкой.</summary>
        public void SetPauseMenu(bool open)
        {
            var changed = _pauseMenuRequested != open;
            _pauseMenuRequested = open;
            pauseMenu.Root.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            if (changed)
            {
                // нижняя полоса HUD меняется только при смене состояния меню (правка первого
                // контура T110y1b): окно зовёт SetPauseMenu(false) вне паузы при каждом
                // обновлении игры и не должен возвращать полосу, скрытую отладкой
                UpdateBottomVisibility(bottomBand.GameUiShown);
            }

            UpdatePausePill();
        }

        /// <summary>Видимость нижней полосы HUD одним правилом (правка первого контура
        /// T110y1b): полоса видна, когда игровое оформление показано, меню паузы закрыто
        /// и итоговая карточка не показана (S151, T110y4). Окно зовёт метод при смене
        /// оформления (F4), при открытии и закрытии меню паузы и при показе и уходе с
        /// итогов; прежде полоса ставилась прямым присваиванием в SetPauseMenu и после
        /// возврата в отладку снова становилась видимой.</summary>
        public void UpdateBottomVisibility(bool gameUiShown)
            => bottomBand.UpdateBottomVisibility(gameUiShown);

        /// <summary>Текст строки подсказки меню паузы (S148, редакция 3, T110y1): окно ставит
        /// его при открытии меню — тот же, что в строке подсказки главного меню.</summary>
        public void SetPauseMenuHint(string text)
        {
            pauseMenu.Hint.Text = text ?? string.Empty;
        }

        /// <summary>Надпись «Приготовиться» под кольцом отсчёта (S102): пусто или null — скрыта.
        /// Пересылка подвиду CountdownView (T111f8sl24).</summary>
        public void ShowPrepare(string? text)
            => countdown.ShowPrepare(text);

        /// <summary>Ожидание начальной позы (S104): открыть или закрыть; закрывает и таблетку
        /// «Пауза» — у ожидания своя надпись по центру.</summary>
        public void ShowStartGate(bool open)
        {
            startGate.Root.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            UpdatePausePill();
        }

        /// <summary>Подсказка ожидания начальной позы (S105): что не совпадает, костью за костью;
        /// пусто — строка скрыта, остаётся надпись «Встаньте, как призрак».</summary>
        public void SetStartGateHint(string hint)
        {
            startGate.Hint.Text = hint ?? string.Empty;
        }

        /// <summary>Полоса удержания начальной позы (S104, T110v): fraction01 — время удержания
        /// в долях времени удержания из настроек (T110ae2); доля ограничена от 0 до 1, при 0
        /// заполнения не видно. Полоса скрыта вместе с экраном ожидания (ShowStartGate(false));
        /// на паузе и в игре ожидание закрыто — полосы нет.</summary>
        public void SetStartGateProgress(double fraction01)
        {
            startGate.SetProgress(fraction01);
        }

        /// <summary>Корень ожидания начальной позы — для проверок регрессии и снимков (T109n).</summary>
        public FrameworkElement StartGateRoot => startGate.Root;

        /// <summary>Текст подсказки ожидания — для проверок регрессии (T109n).</summary>
        public string StartGateHintText => startGate.Hint.Text;

        /// <summary>Полоса удержания и её заполнение — для проверок регрессии и безоконных
        /// тестов (T110v): размеры и видимость измеряют по этим элементам.</summary>
        public FrameworkElement StartGateProgressRoot => startGate.ProgressRoot;
        public FrameworkElement StartGateProgressFill => startGate.ProgressFill;

        /// <summary>Доля заполнения полосы удержания (0..1, доли столбцов сетки) — для
        /// проверок (T110v).</summary>
        public double StartGateProgressFraction => startGate.FillColumn.Width.Value;

        /// <summary>Надпись «Показ» — для проверок регрессии и снимков (T109o2).</summary>
        public FrameworkElement PreviewRoot => previewPill.Root;

        /// <summary>Кнопка «Остановить показ» нижней полосы — для проверок регрессии (T109o2).</summary>
        public FrameworkElement PreviewStopButtonElement => bottomBand.PreviewStopButtonElement;

        /// <summary>Размер окна для расчёта меню паузы (S148, T109m5) и экранов ракурсов
        /// паузы (T109le): тот же путь, что PreGameChrome.UpdateGridMetrics — окно сообщает
        /// свои размеры по SizeChanged. Оверлей меню лежит между полосами HUD и по высоте
        /// окну не равен, поэтому мерить кнопки по нему нельзя (дефект T109m-critic п.13).</summary>
        public void SetWindowSize(double width, double height)
        {
            _windowWidth = width;
            _windowHeight = height;
            pauseMenu.Layout(width, height); // размеры и раскладку ведёт подвид (T111f8sl16)
            finalBand.Layout(width, height);
            screens.Layout(width, height); // размеры и раскладку ведёт подвид (T111f8j)
            startGate.Layout(width, height);
        }

        /// <summary>Последняя голосовая фраза на паузе (S88, T82): пусто или null: пластина скрыта.</summary>
        public void ShowVoicePhrase(string? phrase)
        {
            _voicePillText.Text = phrase ?? string.Empty;
            _voicePill.Visibility = phrase != null && phrase.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Секунды до паузы на индикаторе позы остановки (S107, trial-dance-flow.md,
        /// T110p): holdSec − heldSec с округлением вверх, минимум 1. Нечисловой аргумент или
        /// не положительный holdSec дают 1. Пересылка подвиду StopPoseHoldView (T111f8sl24).</summary>
        public static int StopPoseSecondsLeft(double heldSec, double holdSec)
            => StopPoseHoldView.SecondsLeft(heldSec, holdSec);

        /// <summary>Индикатор позы остановки (S107, T110p): visible — плашка с силуэтом и числом
        /// секунд по центру игрового экрана, иначе скрыта; без анимации. Зовёт окно каждый тик
        /// распознавания позы; пауза, отсчёт попытки, «Приготовиться», итоговая карточка,
        /// ожидание начальной позы и показ зовут с visible=false. Флаги остаются свойствами
        /// вида, текст и видимость ведёт подвид (T111f8sl24).</summary>
        public void SetStopPoseHold(bool visible, int secondsLeft)
        {
            StopPoseHoldVisible = visible;
            StopPoseHoldSeconds = secondsLeft;
            stopPose.SetVisible(visible, secondsLeft);
        }

        /// <summary>
        /// Отсчёт (S54): null или меньше 1 — скрыт; иначе цифра видна, при смене числа —
        /// анимация масштаба 0.7 → 1.0 за 200 мс. Пересылка подвиду CountdownView
        /// (T111f8sl24).
        /// </summary>
        public void ShowCountdown(int? seconds)
            => countdown.ShowCountdown(seconds);

        /// <summary>Карточка результатов (S55): title null — скрыта; иначе заголовок, число и статистика;
        /// bigFontSize — размер крупного текста (по умолчанию 88, длинное пояснение — меньше).
        /// С итогами показывается и прячется полоса внизу (S151, T110y4); видимость нижней
        /// полосы HUD ведёт UpdateBottomVisibility.</summary>
        public void ShowFinal(string? title, string? bigText, string? stats, double bigFontSize = 88)
        {
            SetStopPoseHold(false, 0); // итоговая карточка поверх индикатора позы (S107, T110p)
            if (title is null)
            {
                _finalCard.Visibility = Visibility.Collapsed;
                SetFinalBandVisible(false);
                UpdatePausePill();
                return;
            }

            finalCard.SetSingle(title, bigText, stats, bigFontSize);
            _finalCard.Visibility = Visibility.Visible;
            SetFinalBandVisible(true);
            UpdatePausePill();
        }

        /// <summary>Полоса итогов показана или скрыта (S151, T110y4): флаг помнит состояние
        /// для правила видимости нижней полосы HUD (UpdateBottomVisibility, T110y1b).</summary>
        private void SetFinalBandVisible(bool visible)
        {
            _finalShown = visible;
            FinalBandRoot.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
            UpdateBottomVisibility(bottomBand.GameUiShown);
        }

        /// <summary>Колонка итога одного игрока в игре вдвоём (trial-duel, раздел 4 «Итог», T107d).</summary>
        public sealed class DuoFinalColumn
        {
            public string Name = string.Empty;

            public string Title = string.Empty;

            public string Big = string.Empty;

            public string Stats = string.Empty;
        }

        /// <summary>Имя игрока в колонке итога вдвоём — для проверок регрессии (T107d).</summary>
        public string DuoColumnName(int index) => finalCard.ColumnName(index);

        /// <summary>Итог игрока в колонке («NN%») — для проверок регрессии (T107d).</summary>
        public string DuoColumnBig(int index) => finalCard.ColumnBig(index);

        /// <summary>Карточка результатов игры вдвоём (trial-duel, раздел 4 «Итог», T107d): две колонки —
        /// имя игрока, «Трек пройден»/«Трек закончен», итог и статистика каждого, длительность общая;
        /// шрифты и отступы — те же, что у карточки одиночной игры. С итогами показывается полоса
        /// внизу (S151, T110y4).</summary>
        public void ShowFinalDuo(IReadOnlyList<DuoFinalColumn> columns, string duration)
        {
            SetStopPoseHold(false, 0); // итоговая карточка поверх индикатора позы (S107, T110p)
            finalCard.SetDuo(columns, duration);
            _finalCard.Visibility = Visibility.Visible;
            SetFinalBandVisible(true);
            UpdatePausePill();
        }

        /// <summary>
        /// Состояние экранов ракурсов паузы (S146, S148, T109le): окно отдаёт доступные
        /// положения, выбранное положение, число ракурсов и второй ракурс — экраны
        /// перестраиваются. Зовёт окно при открытии и после каждой смены (выбор положения,
        /// второй ракурс, число ракурсов, голос). Пересылка подвиду
        /// `PauseCameraScreens` (T111f8j).
        /// </summary>
        public void SetPauseCameraScreens(IReadOnlyList<int> positions, int currentCamera, int viewCount, int secondCamera)
            => screens.SetState(positions, currentCamera, viewCount, secondCamera);

        /// <summary>Открыть экран положений на паузе (S148, T109le): основной ряд, планшет
        /// меню паузы спрятан — цели жестов только у кнопок экрана. Пересылка подвиду
        /// `PauseCameraScreens` (T111f8j).</summary>
        public void OpenPauseCamera()
            => screens.Open();

        /// <summary>Закрыть экраны ракурсов паузы (S148, T109le): возврат в меню паузы, если
        /// оно было открыто; зовут окно («нет» головой, продолжение, уход из записи) и
        /// затемнение экрана по клику. Пересылка подвиду `PauseCameraScreens` (T111f8j).</summary>
        public void ClosePauseCameraScreens()
            => screens.Close();

        /// <summary>С экрана «Ракурсы эталона» на экран положений (S146, T109le): ряд
        /// второго ракурса не трогается — как «‹ Назад» и «нет» головой на карточке.
        /// Пересылка подвиду `PauseCameraScreens` (T111f8j).</summary>
        public void ClosePauseViewsToCamera()
            => screens.CloseViewsToCamera();

        /// <summary>Число страниц экрана положений паузы (S146, T110y2): положения и «Ракурсы ›»
        /// страницами по пять. Пересылка подвиду `PauseCameraScreens` (T111f8j).</summary>
        public int PauseCameraPagesCount()
            => screens.PagesCount();

        /// <summary>Листание экрана положений паузы (S146, T110y2): шаг −1 или +1, за границей —
        /// ничего; событие переворота от листания у края (S149). Пересылка подвиду
        /// `PauseCameraScreens` (T111f8j).</summary>
        public void TurnPauseCameraPage(int delta)
            => screens.TurnPage(delta);

        /// <summary>Страница экрана положений паузы с нуля (T110y2) — для проверок регрессии.
        /// Пересылка подвиду `PauseCameraScreens` (T111f8j).</summary>
        public int PauseCameraPage => screens.Page;

        /// <summary>Индикатор листания экрана положений паузы (S149, T110y2): «›» есть следующая
        /// страница, «‹» — предыдущая; прогресс колец ведёт окно. Зовёт каждый тик листания и
        /// UpdatePauseIndicatorPresence; полной раскладки полосы не делает (правка T110y2f:
        /// тик жестов идёт 30 раз в секунду). Пересылка подвиду `PauseCameraScreens` (T111f8j).</summary>
        public void SetPausePageIndicator(bool showForward, bool showBackward, double forwardProgress, double backwardProgress)
            => screens.SetPageIndicator(showForward, showBackward, forwardProgress, backwardProgress);

        /// <summary>Операция вида: «Ракурсы ›» (S146) — экран «Ракурсы эталона» поверх
        /// (T111f3b3: зовёт тонкий метод фичи попытки через IAttemptView). Пересылка подвиду
        /// `PauseCameraScreens` (T111f8j).</summary>
        public void OpenPauseViews()
            => screens.OpenViews();

        /// <summary>Операция вида: «Второй ›» (S146) — ряд второго ракурса (T111f3b3).
        /// Пересылка подвиду `PauseCameraScreens` (T111f8j).</summary>
        public void OpenPauseSecondRow()
            => screens.OpenSecondRow();

        /// <summary>Операция вида: «Основной ›» (S146) — возврат в основной ряд (T111f3b3).
        /// Пересылка подвиду `PauseCameraScreens` (T111f8j).</summary>
        public void OpenPauseMainRow()
            => screens.OpenMainRow();

        /// <summary>Скрыть все оверлеи: пауза снята, отсчёт скрыт, карточка скрыта, меню паузы,
        /// экраны ракурсов паузы и ожидание начальной позы закрыты, режим показа выключен.</summary>
        public void HideAllOverlays()
        {
            SetPaused(false);
            ShowCountdown(null);
            ShowPrepare(null);
            ShowFinal(null, null, null);
            SetStopPoseHold(false, 0); // индикатор позы не остаётся над меню паузы и итогом (S107, T110p)
            SetPauseMenu(false);
            ShowStartGate(false);
            ClosePauseCameraScreens();
            SetPreview(false);
        }
    }
}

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
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    /// <summary>Режим оформления окна пробного плеера (S50): «Отладка» и «Игра».</summary>
    internal enum UiMode
    {
        Debug,
        Game,
    }

    /// <summary>Игровая палитра и фабрики элементов HUD (таблица стиля в specs/player/trial.md).</summary>
    internal static class GameStyle
    {
        /// <summary>Радиус скругления панелей.</summary>
        public const double Radius = 14.0;

        internal static readonly Color StageCenter = Color.FromRgb(0x1B, 0x1E, 0x28);
        internal static readonly Color StageEdge = Color.FromRgb(0x0B, 0x0C, 0x10);
        internal static readonly Color PanelColor = Color.FromArgb(0xE6, 0x16, 0x18, 0x1F);
        internal static readonly Color PanelBorder = Color.FromArgb(0x40, 0xFF, 0xFF, 0xFF);
        internal static readonly Color TextColor = Color.FromRgb(0xF2, 0xF3, 0xF5);
        internal static readonly Color DimColor = Color.FromRgb(0x9A, 0xA0, 0xAA);
        internal static readonly Color AccentColor = Color.FromRgb(0x7F, 0xD3, 0xFF);
        internal static readonly Color AccentTextColor = Color.FromRgb(0x0B, 0x0C, 0x10);
        internal static readonly Color ScoreColor = Color.FromRgb(0xFF, 0xC2, 0x4A);
        internal static readonly Color TrackColor = Color.FromRgb(0x2A, 0x2C, 0x34);
        internal static readonly Color ButtonColor = Color.FromArgb(0xE6, 0x2A, 0x2C, 0x34);
        internal static readonly Color ButtonHover = Color.FromRgb(0x3A, 0x3D, 0x47);
        internal static readonly Color ButtonPressed = Color.FromRgb(0x4A, 0x4D, 0x57);
        internal static readonly Color AccentHover = Color.FromRgb(0xA5, 0xE1, 0xFF);
        internal static readonly Color AccentPressed = Color.FromRgb(0x5F, 0xB8, 0xE6);

        /// <summary>Замороженная одноцветная кисть (как в GhostCanvas).</summary>
        internal static SolidColorBrush Solid(Color color)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }

        /// <summary>Фон сцены: радиальный градиент от #1B1E28 (центр 0.5, 0.42) к #0B0C10.</summary>
        public static Brush StageBrush()
        {
            var brush = new RadialGradientBrush(StageCenter, StageEdge)
            {
                Center = new Point(0.5, 0.42),
                GradientOrigin = new Point(0.5, 0.42),
                RadiusX = 1.0,
                RadiusY = 1.0,
            };
            brush.Freeze();
            return brush;
        }

        /// <summary>Полупрозрачная скруглённая панель с рамкой 1px #40FFFFFF.</summary>
        public static Border MakePlate()
        {
            return new Border
            {
                Background = Solid(PanelColor),
                BorderBrush = Solid(PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(Radius),
            };
        }

        /// <summary>Текст заданного размера и цвета.</summary>
        public static TextBlock MakeText(string text, double size, Brush brush, bool semiBold = false)
        {
            var block = new TextBlock
            {
                Text = text,
                FontSize = size,
                Foreground = brush,
            };
            if (semiBold)
            {
                block.FontWeight = FontWeights.SemiBold;
            }

            return block;
        }

        /// <summary>Круглая кнопка с глифом; TextBlock глифа лежит в Tag, чтобы менять текст снаружи.</summary>
        public static Button MakeRoundButton(string glyph, double size = 48.0)
        {
            var glyphText = new TextBlock
            {
                Text = glyph,
                FontSize = size * 0.42,
                Foreground = Solid(TextColor),
            };

            var border = new FrameworkElementFactory(typeof(Border), "border");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(size / 2.0));
            border.SetValue(Border.BackgroundProperty, Solid(ButtonColor));
            border.SetValue(Border.BorderBrushProperty, Solid(PanelBorder));
            border.SetValue(Border.BorderThicknessProperty, new Thickness(1));

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);

            var template = new ControlTemplate(typeof(Button)) { VisualTree = border };

            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, Solid(ButtonHover), "border"));
            hover.Setters.Add(new Setter(Border.BorderBrushProperty, Solid(AccentColor), "border"));
            template.Triggers.Add(hover);

            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, Solid(ButtonPressed), "border"));
            template.Triggers.Add(pressed);

            var disabled = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
            disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.4));
            template.Triggers.Add(disabled);

            return new Button
            {
                Width = size,
                Height = size,
                Content = glyphText,
                Tag = glyphText,
                Cursor = Cursors.Hand,
                Template = template,
            };
        }

        /// <summary>Главная кнопка «Старт»: высота 44, радиус 22, фон акцента.</summary>
        public static Button MakePrimaryButton(string text, double width)
        {
            var labelText = new TextBlock
            {
                Text = text,
                FontSize = 18,
                FontWeight = FontWeights.SemiBold,
                Foreground = Solid(AccentTextColor),
            };

            var border = new FrameworkElementFactory(typeof(Border), "border");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(22.0));
            border.SetValue(Border.BackgroundProperty, Solid(AccentColor));

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);

            var template = new ControlTemplate(typeof(Button)) { VisualTree = border };

            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, Solid(AccentHover), "border"));
            template.Triggers.Add(hover);

            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, Solid(AccentPressed), "border"));
            template.Triggers.Add(pressed);

            // выключенная кнопка прозрачна, как круглые: «Выбрать» у текущего профиля, «Сохранить» при пустом имени
            var disabled = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
            disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.4));
            template.Triggers.Add(disabled);

            return new Button
            {
                Width = width,
                Height = 44,
                Content = labelText,
                Cursor = Cursors.Hand,
                Template = template,
            };
        }

        /// <summary>Вторичная кнопка (например, «К трекам»): высота 44, радиус 22, фон ButtonColor.</summary>
        public static Button MakeSecondaryButton(string text, double width)
        {
            var labelText = new TextBlock
            {
                Text = text,
                FontSize = 18,
                FontWeight = FontWeights.SemiBold,
                Foreground = Solid(TextColor),
            };

            var border = new FrameworkElementFactory(typeof(Border), "border");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(22.0));
            border.SetValue(Border.BackgroundProperty, Solid(ButtonColor));
            border.SetValue(Border.BorderBrushProperty, Solid(PanelBorder));
            border.SetValue(Border.BorderThicknessProperty, new Thickness(1));

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);

            var template = new ControlTemplate(typeof(Button)) { VisualTree = border };

            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, Solid(ButtonHover), "border"));
            template.Triggers.Add(hover);

            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, Solid(ButtonPressed), "border"));
            template.Triggers.Add(pressed);

            // выключенная кнопка прозрачна (например, «Перезаписать мерки» без сенсора)
            var disabled = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
            disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.4));
            template.Triggers.Add(disabled);

            return new Button
            {
                Width = width,
                Height = 44,
                Content = labelText,
                Cursor = Cursors.Hand,
                Template = template,
            };
        }

        /// <summary>Сегментная кнопка скорости: 44 на 32, радиус 6; фон задаёт SetSegmentSelected.</summary>
        public static Button MakeSegmentButton(string text)
        {
            var labelText = new TextBlock
            {
                Text = text,
                FontSize = 13,
            };

            var border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(6.0));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Border.BackgroundProperty));

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);

            return new Button
            {
                Width = 44,
                Height = 32,
                Content = labelText,
                Cursor = Cursors.Hand,
                Template = new ControlTemplate(typeof(Button)) { VisualTree = border },
            };
        }

        /// <summary>Отметить сегмент выбранным (фон акцента, текст тёмный) или снять выделение.</summary>
        public static void SetSegmentSelected(Button button, bool selected)
        {
            button.Background = Solid(selected ? AccentColor : TrackColor);
            if (button.Content is TextBlock label)
            {
                label.Foreground = Solid(selected ? AccentTextColor : TextColor);
            }
        }
    }

    /// <summary>
    /// Игровой HUD (S52-S55): верхняя полоса (трек, ракурс, оценка, отладка), нижняя полоса
    /// (плей/рестарт/старт, таймер с дорожкой, скорость, «Кадр», ракурс) и слой Overlay
    /// (пауза, отсчёт, карточка результатов, меню ракурса).
    /// Только элементы и стиль; логики воспроизведения нет.
    /// </summary>
    internal sealed class GameChrome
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

        private const string NoTimeText = "--:--";
        private const string MenuDimColor = "#990B0C10";
        private const string CountdownFillColor = "#B30B0C10";

        private TextBlock _title = null!;
        private TextBlock _camera = null!;
        private Button _cameraButton = null!;
        private TextBlock _scoreValue = null!;
        private TextBlock _scoreDetail = null!;
        private Button _playButton = null!;
        private TextBlock _timeText = null!;
        private Border _progressTrack = null!;
        private Border _progressFill = null!;
        private readonly List<(Button Button, double Speed)> _speedSegments = new List<(Button, double)>();
        private Slider _zoomSlider = null!;
        private TextBlock _zoomValue = null!;
        private Border _pausePill = null!;
        private Grid _countdown = null!;
        private TextBlock _countdownText = null!;
        private int? _countdownShown;
        private Border _finalCard = null!;
        private TextBlock _finalTitle = null!;
        private TextBlock _finalBig = null!;
        private TextBlock _finalStats = null!;
        private StackPanel _finalSingleStack = null!;
        private Grid _finalDuoRoot = null!;
        private readonly TextBlock[] _duoNames = new TextBlock[2];
        private readonly TextBlock[] _duoTitles = new TextBlock[2];
        private readonly TextBlock[] _duoBigs = new TextBlock[2];
        private readonly TextBlock[] _duoStats = new TextBlock[2];
        private TextBlock _duoDuration = null!;

        /// <summary>Итоговая карточка показана (S151, T110y4): нижняя полоса HUD скрыта
        /// правилом UpdateBottomVisibility, полоса итогов видна.</summary>
        private bool _finalShown;

        /// <summary>Строка подсказки полосы итогов (S151, T110y4): текст словаря жестов на
        /// итогах — без слов про покачивание, на итогах оно ничего не делает; шрифт ведёт
        /// UpdateFinalBandLayout.</summary>
        private TextBlock _finalHint = null!;

        /// <summary>Полоса кнопок итогов (S151, T110y4): слоты ведёт UpdateFinalBandLayout
        /// по StripMath.Slots(2, W, H, false).</summary>
        private Grid _finalBand = null!;

        /// <summary>Кнопки полосы итогов в порядке «Старт», «К трекам» (S151, T110y4).</summary>
        private readonly Button[] _finalBandButtons = new Button[2];

        /// <summary>Строки «имя NN%» над зонами игрового экрана вдвоём (trial-duel, S5-S6,
        /// T107e): имя цветом текста, процент цветом и начертанием процента шапки;
        /// той же строкой, деталей («итог», «ошибки») нет; без оценки — прочерк.</summary>
        private readonly TextBlock[] _zoneScores = new TextBlock[2];

        /// <summary>Плашка «Совпадение» шапки (S6): в игре вдвоём скрыта — проценты только
        /// над зонами (trial-duel, S6, T107f); в одиночной игре и на экранах до трека видна.</summary>
        private Border _scorePlate = null!;

        /// <summary>Подсказки «игрока не видно» в зонах (trial-duel, S8, T107f).</summary>
        private readonly Border[] _zoneHints = new Border[2];

        private double _progressFraction;
        private bool _zoomUpdateGuard;
        private bool _pausePaused;
        private Border _voicePill = null!;
        private TextBlock _voicePillText = null!;

        /// <summary>Меню паузы (S103, trial-dance-flow.md; раскладка S148 trial-layout-gesture.md):
        /// планшет с заголовком «Пауза» и четырьмя главными кнопками в ряд по центру.</summary>
        private Grid _pauseMenu = null!;

        /// <summary>Размер окна для расчёта меню паузы (S148, T109m5): окно передаёт по своему
        /// SizeChanged, как PreGameChrome.UpdateGridMetrics, — оверлей лежит между полосами HUD
        /// и по высоте окну не равен (592 из 780 при высоте окна 780).</summary>
        private double _windowWidth;
        private double _windowHeight;

        /// <summary>Кнопки меню паузы в порядке «Продолжить», «Сначала», «Ракурс», «К трекам»;
        /// размеры ведёт UpdatePauseMenuLayout по слотам StripMath (S148, редакция 3, T110y1).</summary>
        private readonly Button[] _pauseMenuButtons = new Button[4];

        /// <summary>Строка подсказки меню паузы (S148, редакция 3, T110y1): текст ставит окно
        /// при открытии меню — тот же, что в строке подсказки главного меню.</summary>
        private TextBlock _pauseMenuHint = null!;

        /// <summary>Полоса кнопок меню паузы (S148, редакция 3, T110y1): слоты ведёт
        /// UpdatePauseMenuLayout.</summary>
        private Grid _pauseMenuBand = null!;

        // --- Экраны ракурсов на паузе (S148, T109le): те же экраны, что на карточке записи ---
        // «Ракурс» (ряды положений через общий CameraRowsBuilder) и «Ракурсы эталона»
        // (число ракурсов). Строит GameChrome по состоянию, которое передаёт окно
        // (SetPauseCameraScreens); действия выбора уходят окну событиями.

        /// <summary>Корень экрана положений на паузе (затемнение и планшет с рядами).</summary>
        private Grid _pauseCameraMenu = null!;

        /// <summary>Корень экрана «Ракурсы эталона» на паузе.</summary>
        private Grid _pauseViewsMenu = null!;

        /// <summary>Подложка экрана положений паузы (T110y2): заголовок, полоса, индикатор.</summary>
        private Grid _pauseCameraHost = null!;

        /// <summary>Подложка экрана «Ракурсы эталона» паузы (T110y2).</summary>
        private Grid _pauseViewsHost = null!;

        /// <summary>Полосы кнопок экранов паузы (T110y2): слоты StripMath.Slots, размеры ведёт
        /// UpdatePauseCameraLayout.</summary>
        private Grid _pauseCameraBand = null!;
        private Grid _pauseViewsBand = null!;

        /// <summary>Кнопки полос экранов паузы в порядке слотов (T110y2).</summary>
        private readonly List<Button> _pauseCameraBandButtons = new List<Button>();
        private readonly List<Button> _pauseViewsBandButtons = new List<Button>();

        /// <summary>Индикаторы листания экранов паузы (S149, T110y2): тот же вид, что у экранов
        /// до трека; у «Ракурсов эталона» листания нет.</summary>
        private PausePageIndicator _pausePageIndicatorCamera = null!;
        private PausePageIndicator _pausePageIndicatorViews = null!;

        /// <summary>Страница экрана положений паузы (S146, T110y2): положения страницами по
        /// пять, первая при входе (OpenPauseCamera).</summary>
        private int _pauseCameraPage;

        /// <summary>Листаемая ли полоса экрана положений (страниц больше одной): поля 0,113 H.</summary>
        private bool _pauseCameraPaged;

        /// <summary>Последний показ индикатора экрана положений (S149): ставит окно
        /// SetPausePageIndicator каждый тик листания у края.</summary>
        private bool _pauseIndicatorForward;
        private bool _pauseIndicatorBackward;
        private double _pauseIndicatorForwardProgress;
        private double _pauseIndicatorBackwardProgress;

        /// <summary>Состояние экранов ракурсов паузы: доступные положения, выбранное, число
        /// ракурсов, второй ракурс, ряд второго ракурса открыт.</summary>
        private List<int> _pauseCameraPositions = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        private int _pauseCameraCurrent = 1;
        private int _pauseViewCount = 1;
        private int _pauseSecondCamera = 3;
        private bool _pauseSecondRowOpen;

        /// <summary>Ряды экранов паузы всегда из пяти колонок (T109lf, как на карточке записи);
        /// флаг: ряды уже построены по переданным положениям (до первого размера окна).</summary>
        private bool _pauseRowsBuilt;

        /// <summary>Меню паузы открыто (SetPauseMenu): экран положений прячет его планшет,
        /// закрытие экрана возвращает.</summary>
        private bool _pauseMenuRequested;

        /// <summary>Игровое оформление показано (правка первого контура T110y1b): последнее
        /// значение, переданное окном в UpdateBottomVisibility; нижняя полоса HUD видна только
        /// при нём и закрытом меню паузы. По умолчанию игра показана — как до правки.</summary>
        private bool _bottomGameUi = true;

        /// <summary>Кнопка пятой колонки ряда 2 экрана положений («Ракурсы ›»/«Основной ›») —
        /// для проверок регрессии.</summary>
        private Button? _pauseCameraCorner;

        /// <summary>Ожидание начальной позы (S104, trial-dance-flow.md): планшет по центру с
        /// надписью «Встаньте, как призрак» и подсказкой по костям; кнопок нет — выход только
        /// «К трекам» (кнопка шапки, голос), целей жеста не создаёт.</summary>
        private Grid _startGate = null!;
        private TextBlock _startGateHint = null!;

        /// <summary>Заголовок «Встаньте, как призрак» (S104): шрифт ведёт
        /// UpdateStartGateLayout — 0,04 высоты площади (T109t5).</summary>
        private TextBlock _startGateTitle = null!;

        /// <summary>Планшет ожидания начальной позы: минимальная ширина — половина ширины
        /// площади (S104, T109t5), ведёт UpdateStartGateLayout.</summary>
        private FrameworkElement _startGatePlate = null!;

        /// <summary>Полоса удержания начальной позы (S104, T110v): тусклый фон с заполнением
        /// цвета акцента под надписью и подсказкой; ширину с текстовый блок даёт растяжение
        /// в столбце планшета, высоту ведёт UpdateStartGateLayout (0,012 высоты площади),
        /// долю заполнения — SetStartGateProgress. Живёт внутри _startGate: ShowStartGate(false)
        /// прячет её вместе с экраном ожидания.</summary>
        private Grid _startGateProgress = null!;
        private ColumnDefinition _startGateFillColumn = null!;
        private ColumnDefinition _startGateTrackColumn = null!;
        private Border _startGateFill = null!;

        /// <summary>Режим показа (S106, trial-dance-flow.md, T109o2): надпись «Показ» вверху
        /// по центру — носитель идёт без оценки, подсчёта, призрака игрока и курсора жеста;
        /// показ останавливают поза остановки и кнопка «Остановить показ».</summary>
        private Border _previewPill = null!;

        /// <summary>Кнопка «Остановить показ» (S106, T109o2) в нижней полосе: мышь и клавиатура,
        /// без цели жеста — полосы HUD вне жестов (S148 trial-layout-gesture.md).</summary>
        private Button _previewStopButton = null!;

        /// <summary>Идёт режим показа (S106, T109o2): ведёт надпись, кнопку и плашку «Совпадение».</summary>
        private bool _previewOn;

        /// <summary>Игровой экран вдвоём (trial-duel, S6, T107f): плашка «Совпадение» скрыта.</summary>
        private bool _duoScreen;

        /// <summary>Надпись «Приготовиться» под кольцом отсчёта: короткий отсчёт после отката (S102).</summary>
        private TextBlock _prepareText = null!;

        /// <summary>Индикатор позы остановки (S107, trial-dance-flow.md, T110p): плашка по центру
        /// игрового экрана — силуэт с рукой вбок и число секунд до паузы. Показывает и прячет
        /// SetStopPoseHold; без анимации.</summary>
        private Grid _stopPoseHold = null!;

        /// <summary>Число секунд на индикаторе позы остановки (S107, T110p), шрифт цифры отсчёта.</summary>
        private TextBlock _stopPoseHoldSeconds = null!;

        /// <summary>Верхняя полоса HUD (S52).</summary>
        public FrameworkElement Top { get; }

        /// <summary>Нижняя полоса HUD (S52).</summary>
        public FrameworkElement Bottom { get; }

        /// <summary>Слой поверх сцены (S54-S55): пауза, отсчёт, карточка результатов, меню ракурса.</summary>
        public FrameworkElement Overlay { get; }

        /// <summary>Корень экрана положений на паузе (S148, T109le): цели жестов при открытом
        /// экране — только его кнопки.</summary>
        public Panel PauseCameraRoot => _pauseCameraMenu;

        /// <summary>Корень экрана «Ракурсы эталона» на паузе (S134, S146, T109le).</summary>
        public Panel PauseViewsRoot => _pauseViewsMenu;

        /// <summary>Экран положений на паузе открыт (S148, T109le) — для проверок регрессии
        /// и «нет» головой.</summary>
        public bool PauseCameraOpen => _pauseCameraMenu.Visibility == Visibility.Visible;

        /// <summary>Экран «Ракурсы эталона» на паузе открыт (S134, T109le).</summary>
        public bool PauseViewsOpen => _pauseViewsMenu.Visibility == Visibility.Visible;

        /// <summary>Кнопка пятой колонки ряда 2 экрана положений («Ракурсы ›»/«Основной ›») —
        /// для проверок регрессии (T109le).</summary>
        public FrameworkElement? PauseCameraCornerButton => _pauseCameraCorner;

        /// <summary>Панель меню паузы (S103, S148): корень целей жестов на паузе — кнопки меню;
        /// полосы HUD целей жеста не имеют (их Tag «no-gesture» целиком).</summary>
        public Panel PauseMenuRoot { get; private set; } = null!;

        /// <summary>Корень полосы итоговой карточки (S151, T110y4): строка подсказки и полоса
        /// «Старт»/«К трекам» внизу — цели жестов на итогах, как у меню паузы.</summary>
        public Panel FinalBandRoot { get; private set; } = null!;

        /// <summary>Итоговая карточка показана (S151, T110y4) — для проверок регрессии.</summary>
        public bool FinalShown => _finalShown;

        /// <summary>Кнопка ракурса «◉» нижней полосы — для проверок регрессии (T96).</summary>
        public FrameworkElement CameraButtonElement => _cameraButton;

        /// <summary>Надпись «Приготовиться» под кольцом отсчёта — для проверок регрессии (T109m).</summary>
        public FrameworkElement PrepareTextElement => _prepareText;

        /// <summary>Индикатор позы остановки показан (S107, T110p) — для тестов и регрессии.</summary>
        public bool StopPoseHoldVisible { get; private set; }

        /// <summary>Число секунд на индикаторе позы остановки (S107, T110p) — для тестов и регрессии.</summary>
        public int StopPoseHoldSeconds { get; private set; }

        /// <summary>Корень плашки индикатора позы остановки (S107, T110p) — для тестов.</summary>
        public FrameworkElement StopPoseHoldRoot { get; private set; } = null!;

        /// <summary>Текст «Ракурс —» верхней полосы — для проверок регрессии (T96).</summary>
        public FrameworkElement CameraTextElement => _camera;

        /// <summary>Текст названия трека верхней полосы — для проверок регрессии (T98c).</summary>
        public FrameworkElement TrackTextElement => _title;

        public event EventHandler? PlayClick, RestartClick, AttemptClick, CameraMenuClick, DebugClick;

        /// <summary>Кнопка «К трекам» в шапке (specs/player/trial-pre-game.md, S66, T70): назад к библиотеке.</summary>
        public event EventHandler? BackClick;

        /// <summary>Кнопки меню паузы (S103): «Продолжить» (с откатом к началу позы, если пауза
        /// пришла от неё), «Сначала», «Ракурс», «К трекам». Проводку ведёт окно.</summary>
        public event EventHandler? PauseResumeClick, PauseRestartClick, PauseCameraClick, PauseBackClick;

        /// <summary>Выбор положения основного ракурса на экране паузы (S146, S148, T109le):
        /// экран уже закрыт в меню паузы, окно меняет ракурс с сохранением времени трека.</summary>
        public event Action<int>? PauseCameraPicked;

        /// <summary>Выбор положения второго ракурса на экране паузы (S132, S146, T109le):
        /// экран остаётся открытым, окно запоминает и показывает второй вид.</summary>
        public event Action<int>? PauseSecondPicked;

        /// <summary>Число ракурсов на экране «Ракурсы эталона» паузы (S130, S134, T109le):
        /// окно применяет сразу (панель второго вида) и сохраняет.</summary>
        public event Action<int>? PauseViewsCountSelected;

        public event EventHandler? FinalRetryClick, FinalCloseClick;

        /// <summary>Кнопка «Остановить показ» (S106, trial-dance-flow.md, T109o2): конец показа,
        /// как поза остановки. Проводку ведёт окно.</summary>
        public event EventHandler? PreviewStopClick;

        public event EventHandler<double>? SpeedSelected, ZoomSelected;

        public GameChrome()
        {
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

            Top = BuildTop();
            Bottom = BuildBottom();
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

        /// <summary>Силуэт человека для индикатора позы остановки (S107, trial-dance-flow.md,
        /// T110p): 72 на 96, светлый, нарисован геометрией кодом, без картинок — голова (круг),
        /// торс, две ноги, левая рука вдоль тела, правая рука поднята вбок под 60 градусов от
        /// вертикали (как поза StopPoseDemo).</summary>
        private static Canvas MakeStopPoseIcon()
        {
            var ink = GameStyle.Solid(GameStyle.TextColor);
            var canvas = new Canvas { Width = 72, Height = 96 };

            void Bone(double x1, double y1, double x2, double y2, double thickness)
            {
                canvas.Children.Add(new Line
                {
                    X1 = x1,
                    Y1 = y1,
                    X2 = x2,
                    Y2 = y2,
                    Stroke = ink,
                    StrokeThickness = thickness,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round,
                });
            }

            // голова: круг радиуса 8 с центром (36, 14)
            var head = new Ellipse { Width = 16, Height = 16, Fill = ink };
            Canvas.SetLeft(head, 28);
            Canvas.SetTop(head, 6);
            canvas.Children.Add(head);
            // торс: от плеч (36, 26) до таза (36, 56)
            Bone(36, 26, 36, 56, 8);
            // левая рука вдоль тела: от плеча (34, 30) к кисти (28, 56)
            Bone(34, 30, 28, 56, 6);
            // правая рука вбок под 60 градусов от вертикали: из плеча (38, 30), длина 26 —
            // вбок 22,5 (26·sin 60°), вверх 13 (26·cos 60°); конец (60,5, 17)
            Bone(38, 30, 60.5, 17, 6);
            // ноги от таза (36, 56): левая к ступне (28, 90), правая к (44, 90)
            Bone(36, 56, 28, 90, 6);
            Bone(36, 56, 44, 90, 6);
            return canvas;
        }

        private FrameworkElement BuildTop()
        {
            var top = new Grid
            {
                Height = 64,
                Margin = new Thickness(16, 12, 16, 6),
            };
            // Полосы HUD вне жестов (S148 trial-layout-gesture.md, trial-dance-flow.md): остаются
            // видимыми и кликаются мышью и клавиатурой, целей жеста в них нет — жест на паузе
            // работает только с кнопками меню паузы.
            top.Tag = "no-gesture";
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Слева: название трека и ракурс.
            _title = GameStyle.MakeText("—", 18, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            _camera = GameStyle.MakeText("Ракурс —", 13, GameStyle.Solid(GameStyle.DimColor));
            var titleStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            titleStack.Children.Add(_title);
            titleStack.Children.Add(_camera);
            var titlePlate = GameStyle.MakePlate();
            titlePlate.Padding = new Thickness(16, 8, 16, 8);
            titlePlate.Child = titleStack;
            Grid.SetColumn(titlePlate, 0);
            top.Children.Add(titlePlate);

            // Справа: панель оценки (горизонтальная: подписи слева, число справа) и кнопка отладки.
            _scoreValue = GameStyle.MakeText("—", 44, GameStyle.Solid(GameStyle.ScoreColor));
            _scoreValue.FontWeight = FontWeights.Bold;
            _scoreValue.VerticalAlignment = VerticalAlignment.Center;
            _scoreValue.Margin = new Thickness(16, 0, 0, 0);
            _scoreValue.MinWidth = 96;
            _scoreValue.TextAlignment = TextAlignment.Right;
            _scoreDetail = GameStyle.MakeText("нужен сенсор", 13, GameStyle.Solid(GameStyle.DimColor));

            var scoreLabels = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            scoreLabels.Children.Add(GameStyle.MakeText("Совпадение", 12, GameStyle.Solid(GameStyle.DimColor)));
            scoreLabels.Children.Add(_scoreDetail);

            var scoreGrid = new Grid();
            scoreGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            scoreGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumn(scoreLabels, 0);
            Grid.SetColumn(_scoreValue, 1);
            scoreGrid.Children.Add(scoreLabels);
            scoreGrid.Children.Add(_scoreValue);

            var scorePlate = GameStyle.MakePlate();
            scorePlate.Padding = new Thickness(16, 8, 16, 8);
            scorePlate.VerticalAlignment = VerticalAlignment.Center;
            scorePlate.Child = scoreGrid;
            _scorePlate = scorePlate;

            var debugButton = GameStyle.MakeRoundButton("⚙", 40);
            debugButton.ToolTip = "Отладка (F4)";
            debugButton.Margin = new Thickness(8, 0, 0, 0);
            debugButton.VerticalAlignment = VerticalAlignment.Center;
            debugButton.Click += (sender, e) => DebugClick?.Invoke(this, EventArgs.Empty);
            debugButton.Tag = "no-gesture"; // отладка жестом не открывается (S72, S77)

            // «К трекам» (specs/player/trial-pre-game.md, S66, T70): назад к библиотеке, слева от шестерёнки
            var backButton = GameStyle.MakeSecondaryButton("К трекам", 130);
            backButton.VerticalAlignment = VerticalAlignment.Center;
            backButton.Margin = new Thickness(0, 0, 8, 0);
            backButton.Click += (sender, e) => BackClick?.Invoke(this, EventArgs.Empty);

            var rightStack = new StackPanel { Orientation = Orientation.Horizontal };
            rightStack.Children.Add(scorePlate);
            rightStack.Children.Add(backButton);
            rightStack.Children.Add(debugButton);
            Grid.SetColumn(rightStack, 2);
            top.Children.Add(rightStack);

            return top;
        }

        private FrameworkElement BuildBottom()
        {
            var bottom = new Grid
            {
                Height = 88,
                Margin = new Thickness(16, 6, 16, 12),
            };
            bottom.Tag = "no-gesture"; // полосы HUD вне жестов (S148 trial-layout-gesture.md) — см. BuildTop
            bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Слева: плей/пауза, рестарт, старт попытки.
            _playButton = GameStyle.MakeRoundButton("⏸");
            _playButton.ToolTip = "Пауза (Space)";
            _playButton.Click += (sender, e) => PlayClick?.Invoke(this, EventArgs.Empty);

            var restartButton = GameStyle.MakeRoundButton("⟳");
            restartButton.ToolTip = "Сначала (R)";
            restartButton.Margin = new Thickness(8, 0, 0, 0);
            restartButton.Click += (sender, e) => RestartClick?.Invoke(this, EventArgs.Empty);

            var attemptButton = GameStyle.MakePrimaryButton("Старт", 110);
            attemptButton.Margin = new Thickness(16, 0, 0, 0);
            attemptButton.Click += (sender, e) => AttemptClick?.Invoke(this, EventArgs.Empty);

            // «Остановить показ» (S106, trial-dance-flow.md, T109o2): кнопка нижней полосы —
            // мышь и клавиатура, без цели жеста (полосы HUD вне жестов, S148 trial-layout-gesture.md);
            // видна только в режиме показа (SetPreview)
            _previewStopButton = GameStyle.MakeSecondaryButton("Остановить показ", 170);
            _previewStopButton.Margin = new Thickness(16, 0, 0, 0);
            _previewStopButton.Visibility = Visibility.Collapsed;
            _previewStopButton.Click += (sender, e) => PreviewStopClick?.Invoke(this, EventArgs.Empty);

            var playStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            playStack.Children.Add(_playButton);
            playStack.Children.Add(restartButton);
            playStack.Children.Add(attemptButton);
            playStack.Children.Add(_previewStopButton);
            Grid.SetColumn(playStack, 0);
            bottom.Children.Add(playStack);

            // В центре: таймер и дорожка прогресса.
            _timeText = GameStyle.MakeText("0:00 / 0:00", 20, GameStyle.Solid(GameStyle.TextColor));
            _timeText.FontFamily = new FontFamily("Consolas");

            var progressGrid = new Grid { Height = 6, Margin = new Thickness(0, 8, 0, 0) };
            _progressTrack = new Border
            {
                Background = GameStyle.Solid(GameStyle.TrackColor),
                CornerRadius = new CornerRadius(3),
            };
            var fillBrush = new LinearGradientBrush(GameStyle.AccentColor, GameStyle.ScoreColor, 0.0);
            fillBrush.Freeze();
            _progressFill = new Border
            {
                Background = fillBrush,
                CornerRadius = new CornerRadius(3),
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = 0,
            };
            progressGrid.Children.Add(_progressTrack);
            progressGrid.Children.Add(_progressFill);
            _progressTrack.SizeChanged += (sender, e) => UpdateProgressFill();

            var timerGrid = new Grid();
            timerGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            timerGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(_timeText, 0);
            Grid.SetRow(progressGrid, 1);
            timerGrid.Children.Add(_timeText);
            timerGrid.Children.Add(progressGrid);

            var timerPlate = GameStyle.MakePlate();
            timerPlate.Margin = new Thickness(16, 0, 16, 0);
            timerPlate.Padding = new Thickness(16, 8, 16, 8);
            timerPlate.VerticalAlignment = VerticalAlignment.Center;
            timerPlate.Child = timerGrid;
            Grid.SetColumn(timerPlate, 1);
            bottom.Children.Add(timerPlate);

            // Справа: сегменты скорости, «Кадр», кнопка ракурса.
            var segmentPlate = GameStyle.MakePlate();
            segmentPlate.Padding = new Thickness(4);
            var segmentStack = new StackPanel { Orientation = Orientation.Horizontal };
            foreach (var (text, speed) in SpeedSteps)
            {
                var segment = GameStyle.MakeSegmentButton(text);
                segment.Margin = new Thickness(2);
                GameStyle.SetSegmentSelected(segment, selected: false);
                double segmentSpeed = speed;
                segment.Click += (sender, e) => SpeedSelected?.Invoke(this, segmentSpeed);
                _speedSegments.Add((segment, segmentSpeed));
                segmentStack.Children.Add(segment);
            }

            segmentPlate.Child = segmentStack;

            var zoomLabel = GameStyle.MakeText("Кадр", 13, GameStyle.Solid(GameStyle.DimColor));
            zoomLabel.VerticalAlignment = VerticalAlignment.Center;
            zoomLabel.Margin = new Thickness(0, 0, 8, 0);

            _zoomSlider = new Slider
            {
                Width = 100,
                Minimum = 1,
                Maximum = 3,
                TickFrequency = 0.1,
                IsSnapToTickEnabled = true,
                VerticalAlignment = VerticalAlignment.Center,
                Background = GameStyle.Solid(GameStyle.TrackColor),
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
            };
            _zoomSlider.ValueChanged += OnZoomValueChanged;

            _zoomValue = GameStyle.MakeText("x1.0", 13, GameStyle.Solid(GameStyle.TextColor));
            _zoomValue.FontFamily = new FontFamily("Segoe UI");
            _zoomValue.VerticalAlignment = VerticalAlignment.Center;
            _zoomValue.Margin = new Thickness(8, 0, 0, 0);

            var zoomStack = new StackPanel { Orientation = Orientation.Horizontal };
            zoomStack.Children.Add(zoomLabel);
            zoomStack.Children.Add(_zoomSlider);
            zoomStack.Children.Add(_zoomValue);

            var zoomPlate = GameStyle.MakePlate();
            zoomPlate.Padding = new Thickness(10, 4, 10, 4);
            zoomPlate.Margin = new Thickness(8, 0, 0, 0);
            zoomPlate.Child = zoomStack;

            var cameraButton = _cameraButton = GameStyle.MakeRoundButton("◉");
            cameraButton.ToolTip = "Ракурс";
            cameraButton.Margin = new Thickness(8, 0, 0, 0);
            cameraButton.VerticalAlignment = VerticalAlignment.Center;
            cameraButton.Click += (sender, e) => CameraMenuClick?.Invoke(this, EventArgs.Empty);
            cameraButton.Tag = "no-gesture"; // полосы HUD вне жестов (S148): ракурс на паузе — кнопка меню паузы

            var rightStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            rightStack.Children.Add(segmentPlate);
            rightStack.Children.Add(zoomPlate);
            rightStack.Children.Add(cameraButton);
            Grid.SetColumn(rightStack, 2);
            bottom.Children.Add(rightStack);

            return bottom;
        }

        /// <summary>Слой Overlay: таблетка паузы, отсчёт, карточка результатов, меню ракурса (S54-S55).</summary>
        private FrameworkElement BuildOverlay()
        {
            var overlay = new Grid();

            // Таблетка «Пауза» вверху по центру; клики сквозь неё не нужны.
            _pausePill = GameStyle.MakePlate();
            _pausePill.Padding = new Thickness(16, 6, 16, 6);
            _pausePill.HorizontalAlignment = HorizontalAlignment.Center;
            _pausePill.VerticalAlignment = VerticalAlignment.Top;
            _pausePill.Margin = new Thickness(0, 12, 0, 0);
            _pausePill.IsHitTestVisible = false;
            _pausePill.Child = GameStyle.MakeText("Пауза", 16, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            _pausePill.Visibility = Visibility.Collapsed;
            overlay.Children.Add(_pausePill);

            // Надпись «Показ» (S106, trial-dance-flow.md, T109o2): таблетка на месте таблетки
            // «Пауза» — в режиме показа паузы нет (поза остановки не ставит паузу, а останавливает
            // показ); показывается только в режиме показа (SetPreview)
            _previewPill = GameStyle.MakePlate();
            _previewPill.Padding = new Thickness(16, 6, 16, 6);
            _previewPill.HorizontalAlignment = HorizontalAlignment.Center;
            _previewPill.VerticalAlignment = VerticalAlignment.Top;
            _previewPill.Margin = new Thickness(0, 12, 0, 0);
            _previewPill.IsHitTestVisible = false;
            _previewPill.Child = GameStyle.MakeText("Показ", 16, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            _previewPill.Visibility = Visibility.Collapsed;
            overlay.Children.Add(_previewPill);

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

            // Отсчёт: эллипс 260 с затемнением и крупная цифра; масштаб анимируется в ShowCountdown.
            _countdown = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false,
                RenderTransform = new ScaleTransform(0.7, 0.7),
                RenderTransformOrigin = new Point(0.5, 0.5),
                Visibility = Visibility.Collapsed,
            };
            var ring = new Ellipse
            {
                Width = 260,
                Height = 260,
                Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(CountdownFillColor)),
                Stroke = GameStyle.Solid(GameStyle.AccentColor),
                StrokeThickness = 2,
            };
            _countdownText = GameStyle.MakeText(string.Empty, 150, GameStyle.Solid(GameStyle.AccentColor), semiBold: true);
            _countdownText.HorizontalAlignment = HorizontalAlignment.Center;
            _countdownText.VerticalAlignment = VerticalAlignment.Center;
            _countdown.Children.Add(ring);
            _countdown.Children.Add(_countdownText);
            overlay.Children.Add(_countdown);

            // Надпись «Приготовиться» под кольцом отсчёта (S102, trial-dance-flow.md): короткий
            // отсчёт 3 секунды после отката к началу позы остановки.
            _prepareText = GameStyle.MakeText(string.Empty, 26, GameStyle.Solid(GameStyle.AccentColor), semiBold: true);
            _prepareText.HorizontalAlignment = HorizontalAlignment.Center;
            _prepareText.VerticalAlignment = VerticalAlignment.Center;
            _prepareText.Margin = new Thickness(0, 160, 0, 0); // ниже кольца отсчёта (радиус 130)
            _prepareText.IsHitTestVisible = false;
            _prepareText.Visibility = Visibility.Collapsed;
            overlay.Children.Add(_prepareText);

            // Индикатор позы остановки (S107, trial-dance-flow.md, T110p): плашка 220 на 140 по
            // центру игрового экрана — слева силуэт человека 72 на 96 с правой рукой, поднятой
            // вбок под 60 градусов от вертикали (как поза StopPoseDemo), справа число секунд
            // до паузы шрифтом цифры отсчёта. Фон и скругление — как у кольца отсчёта
            // (CountdownFillColor) и плашек (GameStyle.Radius); кликов не ловит, без анимации;
            // показывает и прячет SetStopPoseHold.
            _stopPoseHold = new Grid
            {
                Width = 220,
                Height = 140,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false,
                Visibility = Visibility.Collapsed,
            };
            var stopPosePlate = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(CountdownFillColor)),
                BorderBrush = GameStyle.Solid(GameStyle.AccentColor),
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(GameStyle.Radius),
            };
            var stopPoseContent = new Grid { Margin = new Thickness(8, 0, 8, 0) };
            stopPoseContent.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(88) });
            stopPoseContent.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var stopPoseIcon = MakeStopPoseIcon();
            Grid.SetColumn(stopPoseIcon, 0);
            stopPoseContent.Children.Add(stopPoseIcon);
            _stopPoseHoldSeconds = GameStyle.MakeText(string.Empty, 100, GameStyle.Solid(GameStyle.AccentColor), semiBold: true);
            _stopPoseHoldSeconds.HorizontalAlignment = HorizontalAlignment.Center;
            _stopPoseHoldSeconds.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_stopPoseHoldSeconds, 1);
            stopPoseContent.Children.Add(_stopPoseHoldSeconds);
            stopPosePlate.Child = stopPoseContent;
            _stopPoseHold.Children.Add(stopPosePlate);
            StopPoseHoldRoot = _stopPoseHold;
            overlay.Children.Add(_stopPoseHold);

            // Карточка результатов по центру: заголовок, число, статистика. Кнопок на карточке
            // больше нет: «Старт» и «К трекам» стоят полосой внизу экрана (S151, редакция 3,
            // T110y4) — прежние кнопки 180 на 44 убраны.
            _finalTitle = GameStyle.MakeText(string.Empty, 32, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            _finalTitle.HorizontalAlignment = HorizontalAlignment.Center;
            _finalBig = GameStyle.MakeText(string.Empty, 88, GameStyle.Solid(GameStyle.ScoreColor));
            _finalBig.FontWeight = FontWeights.Bold;
            _finalBig.HorizontalAlignment = HorizontalAlignment.Center;
            _finalStats = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));
            _finalStats.HorizontalAlignment = HorizontalAlignment.Center;

            _finalSingleStack = new StackPanel();
            _finalSingleStack.Children.Add(_finalTitle);
            _finalSingleStack.Children.Add(_finalBig);
            _finalSingleStack.Children.Add(_finalStats);

            // Итог игры вдвоём (trial-duel, раздел 4 «Итог», T107d): две колонки — имя игрока,
            // «Трек пройден»/«Трек закончен», процент и статистика каждого; длительность общая.
            // Колонки равной ширины (звёзды) — не налезают друг на друга; шрифты и отступы —
            // те же, что у карточки итога одиночной игры.
            var duoColumns = new Grid();
            duoColumns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            duoColumns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (var i = 0; i < 2; i++)
            {
                var name = GameStyle.MakeText(string.Empty, 20, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
                name.HorizontalAlignment = HorizontalAlignment.Center;
                name.Margin = new Thickness(0, 0, 0, 8);
                var title = GameStyle.MakeText(string.Empty, 32, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
                title.HorizontalAlignment = HorizontalAlignment.Center;
                title.Margin = new Thickness(0, 0, 0, 8);
                var big = GameStyle.MakeText(string.Empty, 72, GameStyle.Solid(GameStyle.ScoreColor));
                big.FontWeight = FontWeights.Bold;
                big.HorizontalAlignment = HorizontalAlignment.Center;
                big.Margin = new Thickness(0, 0, 0, 12);
                var stats = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));
                stats.HorizontalAlignment = HorizontalAlignment.Center;

                var column = new StackPanel { Margin = new Thickness(28, 0, 28, 0) };
                column.Children.Add(name);
                column.Children.Add(title);
                column.Children.Add(big);
                column.Children.Add(stats);
                Grid.SetColumn(column, i);
                duoColumns.Children.Add(column);

                _duoNames[i] = name;
                _duoTitles[i] = title;
                _duoBigs[i] = big;
                _duoStats[i] = stats;
            }

            _duoDuration = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.DimColor));
            _duoDuration.HorizontalAlignment = HorizontalAlignment.Center;
            _duoDuration.Margin = new Thickness(0, 18, 0, 0);

            _finalDuoRoot = new Grid();
            _finalDuoRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            _finalDuoRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(duoColumns, 0);
            Grid.SetRow(_duoDuration, 1);
            Grid.SetColumnSpan(_duoDuration, 2);
            _finalDuoRoot.Children.Add(duoColumns);
            _finalDuoRoot.Children.Add(_duoDuration);

            var finalContent = new Grid();
            finalContent.Children.Add(_finalSingleStack);
            finalContent.Children.Add(_finalDuoRoot); // по умолчанию свёрнут, показывает ShowFinalDuo

            _finalCard = GameStyle.MakePlate();
            _finalCard.Padding = new Thickness(40);
            _finalCard.HorizontalAlignment = HorizontalAlignment.Center;
            _finalCard.VerticalAlignment = VerticalAlignment.Center;
            _finalCard.Child = finalContent;
            _finalCard.Visibility = Visibility.Collapsed;
            overlay.Children.Add(_finalCard);

            // Полоса итоговой карточки (S151, редакция 3, T110y4): та же рамка снизу, что у
            // меню паузы — строка подсказки жестов над полосой из двух кнопок «Старт»
            // (повторить попытку) и «К трекам» по StripMath.Slots(2, W, H, false): кнопки
            // не шире 0,50 H, ряд по центру; под ними тёмная подложка. Прежние кнопки
            // «Старт»/«К трекам» 180 на 44 с карточки убраны. Кнопки полосы — цели жеста
            // (ореолы рисует слой жестов, S95), доступны мышью и клавиатурой, как прежние;
            // голос «старт» и «к трекам» ведут прежние события. Размеры от игровой площади
            // ведёт UpdateFinalBandLayout (окно передаёт их через SetWindowSize, T109m5).
            // Панель добавлена до меню паузы: экран положений поверх.
            var finalBandGrid = new Grid
            {
                VerticalAlignment = VerticalAlignment.Bottom,
                Visibility = Visibility.Collapsed,
            };
            FinalBandRoot = finalBandGrid;
            for (var i = 0; i < 4; i++)
            {
                finalBandGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            }

            // тёмная подложка под строкой подсказки и полосой (S151): кадр игры над ней виден
            var finalBackdrop = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xD9, 0x0A, 0x0E, 0x14)),
                Tag = "no-gesture", // подложка не цель жеста
            };
            Grid.SetRowSpan(finalBackdrop, 4);
            finalBandGrid.Children.Add(finalBackdrop);

            _finalHint = GameStyle.MakeText(PreGameChrome.GestureHintFinal, 18, GameStyle.Solid(GameStyle.DimColor));
            _finalHint.VerticalAlignment = VerticalAlignment.Center;
            _finalHint.Margin = new Thickness(16, 0, 16, 0);
            _finalHint.Tag = "no-gesture"; // строка подсказки целей не даёт («Считалка»)
            Grid.SetRow(_finalHint, 0);
            finalBandGrid.Children.Add(_finalHint);

            _finalBand = new Grid();
            Grid.SetRow(_finalBand, 2);
            finalBandGrid.Children.Add(_finalBand);

            var finalBandHandlers = new[]
            {
                (Text: "Старт", Event: (RoutedEventHandler)((s, e) => FinalRetryClick?.Invoke(this, EventArgs.Empty))),
                (Text: "К трекам", Event: (RoutedEventHandler)((s, e) => FinalCloseClick?.Invoke(this, EventArgs.Empty))),
            };
            for (var i = 0; i < finalBandHandlers.Length; i++)
            {
                // кнопка полосы: тот же вид, что у кнопок экранов до трека (T110y1); размер ведёт
                // UpdateFinalBandLayout по слотам StripMath.Slots(2, W, H, false)
                var button = PreGameChrome.MakeBandButton(
                    finalBandHandlers[i].Text, 390.0, StripMath.BandHeightFrac * 780.0);
                button.Tag = "band-target"; // цель жеста с ореолом (S151, T110y4)
                button.Click += finalBandHandlers[i].Event;
                _finalBandButtons[i] = button;
                _finalBand.Children.Add(button);
            }

            overlay.Children.Add(finalBandGrid);

            // Меню паузы (S103, trial-dance-flow.md; раскладка S148 trial-layout-gesture.md,
            // редакция 3, T110y1): та же рамка снизу, что у экранов до трека — строка подсказки
            // над полосой из четырёх кнопок «Продолжить», «Сначала», «Ракурс», «К трекам» по
            // StripMath.Slots(4, W, H, false), под ними тёмная подложка; размеры от игровой
            // площади ведёт UpdatePauseMenuLayout (окно передаёт их через SetWindowSize, T109m5).
            // Цели жестов на паузе — эти кнопки (ореолы рисует слой жестов, S95), полосы HUD
            // вне жестов. Кнопки доступны мышью; голос ведут прежние команды. Панель добавлена
            // до меню ракурса: экран положений поверх.
            var pauseMenuGrid = new Grid
            {
                VerticalAlignment = VerticalAlignment.Bottom,
            };
            PauseMenuRoot = pauseMenuGrid;
            for (var i = 0; i < 4; i++)
            {
                pauseMenuGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            }

            // тёмная подложка под строкой подсказки и полосой (S148): кадр игры над ней виден
            var pauseBackdrop = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xD9, 0x0A, 0x0E, 0x14)),
                Tag = "no-gesture", // подложка не цель жеста
            };
            Grid.SetRowSpan(pauseBackdrop, 4);
            pauseMenuGrid.Children.Add(pauseBackdrop);

            _pauseMenuHint = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.DimColor));
            _pauseMenuHint.VerticalAlignment = VerticalAlignment.Center;
            _pauseMenuHint.Margin = new Thickness(16, 0, 16, 0);
            _pauseMenuHint.Tag = "no-gesture"; // строка подсказки целей не даёт («Считалка»)
            Grid.SetRow(_pauseMenuHint, 0);
            pauseMenuGrid.Children.Add(_pauseMenuHint);

            _pauseMenuBand = new Grid();
            Grid.SetRow(_pauseMenuBand, 2);
            pauseMenuGrid.Children.Add(_pauseMenuBand);

            var pauseHandlers = new[]
            {
                (Text: "Продолжить", Event: (RoutedEventHandler)((s, e) => PauseResumeClick?.Invoke(this, EventArgs.Empty))),
                (Text: "Сначала", Event: (RoutedEventHandler)((s, e) => PauseRestartClick?.Invoke(this, EventArgs.Empty))),
                (Text: "Ракурс", Event: (RoutedEventHandler)((s, e) => PauseCameraClick?.Invoke(this, EventArgs.Empty))),
                (Text: "К трекам", Event: (RoutedEventHandler)((s, e) => PauseBackClick?.Invoke(this, EventArgs.Empty))),
            };
            for (var i = 0; i < pauseHandlers.Length; i++)
            {
                // кнопка полосы: тот же вид, что у кнопок экранов до трека (T110y1); размер ведёт
                // UpdatePauseMenuLayout по слотам StripMath.Slots(4, W, H, false)
                var button = PreGameChrome.MakeBandButton(
                    pauseHandlers[i].Text, 287.7, StripMath.BandHeightFrac * 780.0);
                button.Click += pauseHandlers[i].Event;
                _pauseMenuButtons[i] = button;
                _pauseMenuBand.Children.Add(button);
            }

            _pauseMenu = pauseMenuGrid;
            _pauseMenu.Visibility = Visibility.Collapsed;
            overlay.Children.Add(_pauseMenu);

            // Ожидание начальной позы (S104, trial-dance-flow.md): планшет по центру — надпись
            // «Встаньте, как призрак» и подсказка «что не совпадает» костью за костью (S105),
            // текст подсказки ставит окно на каждом тике. Ширину планшета (не меньше половины
            // ширины площади) и шрифты (заголовок 0,04 H, подсказка 0,028 H — «Размеры
            // шрифтов» trial-layout-gesture.md, 19.12.2026: на снимке плашка была уже трети
            // ширины с текстом 18 и 16 пикселей) ведёт UpdateStartGateLayout от размера,
            // который окно передаёт через SetWindowSize. Без кнопок: выход из ожидания —
            // «К трекам» (кнопка шапки, голос). Добавлено до меню ракурса: экран
            // положений поверх.
            var gateStack = new StackPanel();
            _startGateTitle = GameStyle.MakeText("Встаньте, как призрак", 20, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            _startGateTitle.HorizontalAlignment = HorizontalAlignment.Center;
            gateStack.Children.Add(_startGateTitle);
            _startGateHint = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.DimColor));
            _startGateHint.HorizontalAlignment = HorizontalAlignment.Center;
            _startGateHint.Margin = new Thickness(0, 12, 0, 0);
            gateStack.Children.Add(_startGateHint);

            // Полоса удержания (S104, T110v): под надписью и подсказкой, шириной с текстовый
            // блок (растяжение в StackPanel даёт ширину самого широкого текста планшета);
            // заполнение идёт слева, долю столбцов ставит SetStartGateProgress.
            _startGateFill = new Border { Background = GameStyle.Solid(GameStyle.AccentColor) };
            var progressTrack = new Border { Background = GameStyle.Solid(GameStyle.DimColor) };
            _startGateProgress = new Grid();
            _startGateFillColumn = new ColumnDefinition { Width = new GridLength(0.0, GridUnitType.Star) };
            _startGateTrackColumn = new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) };
            _startGateProgress.ColumnDefinitions.Add(_startGateFillColumn);
            _startGateProgress.ColumnDefinitions.Add(_startGateTrackColumn);
            Grid.SetColumn(_startGateFill, 0);
            Grid.SetColumn(progressTrack, 1);
            _startGateProgress.Children.Add(_startGateFill);
            _startGateProgress.Children.Add(progressTrack);
            _startGateProgress.Margin = new Thickness(0, 12, 0, 0);
            gateStack.Children.Add(_startGateProgress);

            var gatePlate = GameStyle.MakePlate();
            gatePlate.Padding = new Thickness(24);
            gatePlate.HorizontalAlignment = HorizontalAlignment.Center;
            gatePlate.VerticalAlignment = VerticalAlignment.Center;
            gatePlate.Child = gateStack;
            _startGatePlate = gatePlate;

            _startGate = new Grid();
            _startGate.Children.Add(gatePlate);
            _startGate.Visibility = Visibility.Collapsed;
            overlay.Children.Add(_startGate);

            // Экраны ракурсов на паузе (S146, S148, T109le; рамка редакции 3, T110y2): те же
            // экраны, что на карточке записи, — полоса кнопок снизу по StripMath.Slots, кнопки
            // положений строит общий CameraRowsBuilder.BuildBandItems (BuildViewsItems у числа
            // ракурсов). Затемнение на всю площадь (клик закрывает в меню паузы), поверх —
            // тёмная подложка с заголовком, полосой и индикатором листания. Добавлены
            // последними: поверх меню паузы.
            var pauseCameraDim = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(MenuDimColor)),
            };
            pauseCameraDim.MouseLeftButtonDown += (sender, e) => ClosePauseCameraScreens();

            _pauseCameraHost = BuildPauseScreenHost("Ракурс", out var pauseCameraBand);
            _pauseCameraBand = pauseCameraBand;
            _pausePageIndicatorCamera = new PausePageIndicator();
            Grid.SetRowSpan(_pausePageIndicatorCamera.Canvas, 4);
            _pauseCameraHost.Children.Add(_pausePageIndicatorCamera.Canvas);
            _pauseCameraMenu = new Grid { Tag = "pause-camera" };
            _pauseCameraMenu.Children.Add(pauseCameraDim);
            _pauseCameraMenu.Children.Add(_pauseCameraHost);
            _pauseCameraMenu.Visibility = Visibility.Collapsed;
            overlay.Children.Add(_pauseCameraMenu);

            var pauseViewsDim = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(MenuDimColor)),
            };
            pauseViewsDim.MouseLeftButtonDown += (sender, e) => ClosePauseViewsToCamera();

            _pauseViewsHost = BuildPauseScreenHost("Ракурсы эталона", out var pauseViewsBand);
            _pauseViewsBand = pauseViewsBand;
            _pausePageIndicatorViews = new PausePageIndicator();
            Grid.SetRowSpan(_pausePageIndicatorViews.Canvas, 4);
            _pauseViewsHost.Children.Add(_pausePageIndicatorViews.Canvas);
            _pauseViewsMenu = new Grid { Tag = "pause-views" };
            _pauseViewsMenu.Children.Add(pauseViewsDim);
            _pauseViewsMenu.Children.Add(_pauseViewsHost);
            _pauseViewsMenu.Visibility = Visibility.Collapsed;
            overlay.Children.Add(_pauseViewsMenu);

            return overlay;
        }

        /// <summary>Подложка экрана ракурсов паузы в рамке снизу (S148, T110y2): строка
        /// заголовка, зазор, полоса кнопок и нижнее поле (0,05/0,008/0,164/0,062 H);
        /// над полосой — Canvas индикатора листания (стрелки и кольца в боковых полях).</summary>
        private Grid BuildPauseScreenHost(string title, out Grid band)
        {
            var host = new Grid { VerticalAlignment = VerticalAlignment.Bottom };
            for (var i = 0; i < 4; i++)
            {
                host.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            }

            var backdrop = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xD9, 0x0A, 0x0E, 0x14)),
                Tag = "no-gesture", // подложка не цель жеста
            };
            Grid.SetRowSpan(backdrop, 4);
            host.Children.Add(backdrop);

            var heading = GameStyle.MakeText(title, 20, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            heading.HorizontalAlignment = HorizontalAlignment.Center;
            heading.VerticalAlignment = VerticalAlignment.Center;
            heading.Tag = "no-gesture";
            Grid.SetRow(heading, 0);
            host.Children.Add(heading);

            band = new Grid();
            Grid.SetRow(band, 2);
            host.Children.Add(band);
            return host;
        }

        /// <summary>Название трека: «LO · базовый · mLO5».</summary>
        public void SetTrack(string title)
        {
            _title.Text = title;
        }

        /// <summary>Ракурс (specs/player/trial-labels.md, раздел 3): в игре «Ракурс 5», в отладке «Ракурс c05».</summary>
        public void SetCamera(string camera, bool gameForm)
        {
            _camera.Text = "Ракурс " + (gameForm && int.TryParse(camera.TrimStart('c'), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number)
                ? number.ToString(CultureInfo.InvariantCulture)
                : camera);
        }

        /// <summary>Время «m:ss / m:ss» и заполнение дорожки; duration ≤ 0 → «--:--».</summary>
        public void SetTime(double tSec, double durationSec)
        {
            _timeText.Text = durationSec > 0
                ? FormatClock(tSec) + " / " + FormatClock(durationSec)
                : NoTimeText;
            _progressFraction = durationSec > 0
                ? Math.Max(0.0, Math.Min(1.0, tSec / durationSec))
                : 0.0;
            UpdateProgressFill();
        }

        /// <summary>Оценка: число «NN%» и подстрока «итог N% · ошибки E» или прочерк.</summary>
        public void SetScore(bool hasScore, double running01, double total01, int errors)
        {
            if (hasScore)
            {
                _scoreValue.Text = Math.Round(running01 * 100).ToString(CultureInfo.InvariantCulture) + "%";
                _scoreDetail.Text = "итог " + Math.Round(total01 * 100).ToString(CultureInfo.InvariantCulture)
                    + "% · ошибки " + errors.ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                _scoreValue.Text = "—";
                _scoreDetail.Text = "нужен сенсор";
            }
        }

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
        {
            _duoScreen = duoOn;
            UpdateScorePlate();
        }

        /// <summary>Режим показа (S106, trial-dance-flow.md, T109o2): надпись «Показ» и кнопка
        /// «Остановить показ» показаны, плашка «Совпадение» скрыта — оценка в показе не
        /// считается; вместе с вдвоём (SetDuoScreen) через UpdateScorePlate.</summary>
        public void SetPreview(bool on)
        {
            _previewOn = on;
            _previewPill.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
            _previewStopButton.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
            UpdateScorePlate();
        }

        /// <summary>Плашка «Совпадение» (S6, S106): скрыта вдвоём и в режиме показа.</summary>
        private void UpdateScorePlate()
        {
            _scorePlate.Visibility = _duoScreen || _previewOn ? Visibility.Collapsed : Visibility.Visible;
        }

        /// <summary>Плашка «Совпадение» шапки — для проверок регрессии (T107f).</summary>
        public FrameworkElement ScorePlateElement => _scorePlate;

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
        {
            if (_playButton.Tag is TextBlock glyph)
            {
                glyph.Text = playing ? "⏸" : "▶";
            }

            _playButton.ToolTip = playing ? "Пауза (Space)" : "Продолжить (Space)";
        }

        /// <summary>Отметить выбранный сегмент скорости (допуск 0.01).</summary>
        public void SetSpeed(double speed)
        {
            foreach (var (button, segmentSpeed) in _speedSegments)
            {
                GameStyle.SetSegmentSelected(button, Math.Abs(segmentSpeed - speed) <= 0.01);
            }
        }

        /// <summary>Задать «Кадр» слайдером и подписью, не вызывая ZoomSelected.</summary>
        public void SetZoom(double zoom)
        {
            _zoomUpdateGuard = true;
            try
            {
                _zoomSlider.Value = zoom;
            }
            finally
            {
                _zoomUpdateGuard = false;
            }

            _zoomValue.Text = "x" + zoom.ToString("0.0", CultureInfo.InvariantCulture);
        }

        /// <summary>Таблетка «Пауза» (S54): видна только при паузе без отсчёта и без карточки результатов.</summary>
        public void SetPaused(bool paused)
        {
            _pausePaused = paused;
            UpdatePausePill();
        }

        /// <summary>Таблетка «Пауза» (S54): видна только при паузе без отсчёта, без карточки
        /// результатов, без меню паузы — у открытого меню свой заголовок «Пауза» (S103) —, без
        /// экранов ракурсов паузы (S148, T109le: у экрана свой заголовок) и без ожидания
        /// начальной позы: у него своя надпись «Встаньте, как призрак» (S104).</summary>
        private void UpdatePausePill()
        {
            _pausePill.Visibility = _pausePaused
                && _countdown.Visibility != Visibility.Visible
                && _finalCard.Visibility != Visibility.Visible
                && _pauseMenu.Visibility != Visibility.Visible
                && _pauseCameraMenu.Visibility != Visibility.Visible
                && _pauseViewsMenu.Visibility != Visibility.Visible
                && _startGate.Visibility != Visibility.Visible
                ? Visibility.Visible
                : Visibility.Collapsed;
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
            _pauseMenu.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            if (changed)
            {
                // нижняя полоса HUD меняется только при смене состояния меню (правка первого
                // контура T110y1b): окно зовёт SetPauseMenu(false) вне паузы при каждом
                // обновлении игры и не должен возвращать полосу, скрытую отладкой
                UpdateBottomVisibility(_bottomGameUi);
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
        {
            _bottomGameUi = gameUiShown;
            Bottom.Visibility = gameUiShown && !_pauseMenuRequested && !_finalShown
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        /// <summary>Размеры полосы итоговой карточки от игровой площади (S151, редакция 3,
        /// T110y4): та же рамка снизу, что у меню паузы — строки в тысячных H 33/8/164/62
        /// (строка подсказки 0,023 H, зазор, полоса, нижнее поле), панель по нижнему краю;
        /// кнопки полосы по StripMath.Slots(2, W, H, false), высота кнопки BandHeightFrac · H,
        /// шрифт 0,028 H.</summary>
        private void UpdateFinalBandLayout()
        {
            var width = _windowWidth;
            var height = _windowHeight;
            if (width <= 0 || height <= 0)
            {
                return; // окно ещё не передало размер
            }

            var root = (Grid)FinalBandRoot;
            root.Height = 0.267 * height; // строка подсказки, зазор, полоса и нижнее поле
            var rows = new[] { 0.033, 0.008, 0.164, 0.062 };
            for (var i = 0; i < rows.Length && i < root.RowDefinitions.Count; i++)
            {
                root.RowDefinitions[i].Height = new GridLength(rows[i] * height);
            }

            _finalHint.FontSize = 0.023 * height;
            SizePauseBand(_finalBand, new List<Button>(_finalBandButtons), false, width, height);
        }

        /// <summary>Текст строки подсказки меню паузы (S148, редакция 3, T110y1): окно ставит
        /// его при открытии меню — тот же, что в строке подсказки главного меню.</summary>
        public void SetPauseMenuHint(string text)
        {
            _pauseMenuHint.Text = text ?? string.Empty;
        }

        /// <summary>Надпись «Приготовиться» под кольцом отсчёта (S102): пусто или null — скрыта.</summary>
        public void ShowPrepare(string? text)
        {
            _prepareText.Text = text ?? string.Empty;
            _prepareText.Visibility = text != null && text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Ожидание начальной позы (S104): открыть или закрыть; закрывает и таблетку
        /// «Пауза» — у ожидания своя надпись по центру.</summary>
        public void ShowStartGate(bool open)
        {
            _startGate.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            UpdatePausePill();
        }

        /// <summary>Подсказка ожидания начальной позы (S105): что не совпадает, костью за костью;
        /// пусто — строка скрыта, остаётся надпись «Встаньте, как призрак».</summary>
        public void SetStartGateHint(string hint)
        {
            _startGateHint.Text = hint ?? string.Empty;
        }

        /// <summary>Полоса удержания начальной позы (S104, T110v): fraction01 — время удержания
        /// в долях StartGateHoldSec; доля ограничена от 0 до 1, при 0 заполнения не видно.
        /// Полоса скрыта вместе с экраном ожидания (ShowStartGate(false)); на паузе и в игре
        /// ожидание закрыто — полосы нет.</summary>
        public void SetStartGateProgress(double fraction01)
        {
            var fraction = double.IsNaN(fraction01) ? 0.0 : Math.Max(0.0, Math.Min(1.0, fraction01));
            _startGateFillColumn.Width = new GridLength(fraction, GridUnitType.Star);
            _startGateTrackColumn.Width = new GridLength(1.0 - fraction, GridUnitType.Star);
        }

        /// <summary>Корень ожидания начальной позы — для проверок регрессии и снимков (T109n).</summary>
        public FrameworkElement StartGateRoot => _startGate;

        /// <summary>Текст подсказки ожидания — для проверок регрессии (T109n).</summary>
        public string StartGateHintText => _startGateHint.Text;

        /// <summary>Полоса удержания и её заполнение — для проверок регрессии и безоконных
        /// тестов (T110v): размеры и видимость измеряют по этим элементам.</summary>
        public FrameworkElement StartGateProgressRoot => _startGateProgress;
        public FrameworkElement StartGateProgressFill => _startGateFill;

        /// <summary>Доля заполнения полосы удержания (0..1, доли столбцов сетки) — для
        /// проверок (T110v).</summary>
        public double StartGateProgressFraction => _startGateFillColumn.Width.Value;

        /// <summary>Надпись «Показ» — для проверок регрессии и снимков (T109o2).</summary>
        public FrameworkElement PreviewRoot => _previewPill;

        /// <summary>Кнопка «Остановить показ» нижней полосы — для проверок регрессии (T109o2).</summary>
        public FrameworkElement PreviewStopButtonElement => _previewStopButton;

        /// <summary>Размер окна для расчёта меню паузы (S148, T109m5) и экранов ракурсов
        /// паузы (T109le): тот же путь, что PreGameChrome.UpdateGridMetrics — окно сообщает
        /// свои размеры по SizeChanged. Оверлей меню лежит между полосами HUD и по высоте
        /// окну не равен, поэтому мерить кнопки по нему нельзя (дефект T109m-critic п.13).</summary>
        public void SetWindowSize(double width, double height)
        {
            _windowWidth = width;
            _windowHeight = height;
            UpdatePauseMenuLayout();
            UpdateFinalBandLayout();
            UpdatePauseCameraLayout();
            UpdateStartGateLayout();
        }

        /// <summary>Плашка ожидания начальной позы от игровой площади (S104, «Размеры
        /// шрифтов» trial-layout-gesture.md, T109t5): шириной не меньше половины ширины
        /// площади, по центру игрового экрана (выравнивание планшета задано при
        /// построении), заголовок «Встаньте, как призрак» 0,04 высоты площади, подсказка
        /// конечностей 0,028 высоты.</summary>
        private void UpdateStartGateLayout()
        {
            var width = _windowWidth;
            var height = _windowHeight;
            if (width <= 0 || height <= 0)
            {
                return; // окно ещё не передало размер
            }

            _startGatePlate.MinWidth = 0.5 * width;
            _startGateTitle.FontSize = 0.04 * height;
            _startGateHint.FontSize = 0.028 * height;
            _startGateProgress.Height = 0.012 * height; // полоса удержания (S104, T110v)
        }

        /// <summary>Размеры меню паузы от игровой площади (S148 trial-layout-gesture.md,
        /// редакция 3, T110y1): та же рамка снизу, что у экранов до трека — строки в тысячных
        /// H 33/8/164/62 (строка подсказки 0,023 H, зазор, полоса, нижнее поле), панель по
        /// нижнему краю; кнопки полосы по StripMath.Slots(4, W, H, false), высота кнопки
        /// BandHeightFrac · H, шрифт 0,028 H.</summary>
        private void UpdatePauseMenuLayout()
        {
            var width = _windowWidth;
            var height = _windowHeight;
            if (width <= 0 || height <= 0)
            {
                return; // окно ещё не передало размер
            }

            var root = (Grid)PauseMenuRoot;
            root.Height = 0.267 * height; // строка подсказки, зазор, полоса и нижнее поле
            var rows = new[] { 0.033, 0.008, 0.164, 0.062 };
            for (var i = 0; i < rows.Length && i < root.RowDefinitions.Count; i++)
            {
                root.RowDefinitions[i].Height = new GridLength(rows[i] * height);
            }

            _pauseMenuHint.FontSize = 0.023 * height;
            var slots = StripMath.Slots(4, width, height, false);
            var font = 0.028 * height;
            for (var i = 0; i < _pauseMenuButtons.Length && i < slots.Count; i++)
            {
                var button = _pauseMenuButtons[i];
                button.Width = slots[i].Width;
                button.Height = StripMath.BandHeightFrac * height;
                button.HorizontalAlignment = HorizontalAlignment.Left;
                button.VerticalAlignment = VerticalAlignment.Top;
                button.Margin = new Thickness(slots[i].X, 0, 0, 0);
                if (button.Content is TextBlock label)
                {
                    label.FontSize = font;
                }
            }
        }

        /// <summary>Последняя голосовая фраза на паузе (S88, T82): пусто или null: пластина скрыта.</summary>
        public void ShowVoicePhrase(string? phrase)
        {
            _voicePillText.Text = phrase ?? string.Empty;
            _voicePill.Visibility = phrase != null && phrase.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Секунды до паузы на индикаторе позы остановки (S107, trial-dance-flow.md,
        /// T110p): holdSec − heldSec с округлением вверх, минимум 1. Нечисловой аргумент или
        /// не положительный holdSec дают 1.</summary>
        public static int StopPoseSecondsLeft(double heldSec, double holdSec)
        {
            if (double.IsNaN(heldSec) || double.IsNaN(holdSec) || holdSec <= 0)
            {
                return 1;
            }

            var left = Math.Ceiling(holdSec - heldSec);
            return left < 1.0 ? 1 : (int)Math.Min(left, int.MaxValue);
        }

        /// <summary>Индикатор позы остановки (S107, T110p): visible — плашка с силуэтом и числом
        /// секунд по центру игрового экрана, иначе скрыта; без анимации. Зовёт окно каждый тик
        /// распознавания позы; пауза, отсчёт попытки, «Приготовиться», итоговая карточка,
        /// ожидание начальной позы и показ зовут с visible=false.</summary>
        public void SetStopPoseHold(bool visible, int secondsLeft)
        {
            StopPoseHoldVisible = visible;
            StopPoseHoldSeconds = secondsLeft;
            _stopPoseHoldSeconds.Text = secondsLeft.ToString(CultureInfo.InvariantCulture);
            _stopPoseHold.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Отсчёт (S54): null или меньше 1 — скрыт; иначе цифра видна, при смене числа —
        /// анимация масштаба 0.7 → 1.0 за 200 мс.
        /// </summary>
        public void ShowCountdown(int? seconds)
        {
            if (seconds is null || seconds.Value < 1)
            {
                _countdown.Visibility = Visibility.Collapsed;
                _countdownShown = null;
                UpdatePausePill();
                return;
            }

            _countdownText.Text = seconds.Value.ToString(CultureInfo.InvariantCulture);
            bool animate = _countdownShown != seconds.Value;
            _countdownShown = seconds.Value;
            _countdown.Visibility = Visibility.Visible;
            UpdatePausePill();
            if (animate)
            {
                var scale = (ScaleTransform)_countdown.RenderTransform;
                scale.BeginAnimation(ScaleTransform.ScaleXProperty,
                    new DoubleAnimation(0.7, 1.0, TimeSpan.FromMilliseconds(200)));
                scale.BeginAnimation(ScaleTransform.ScaleYProperty,
                    new DoubleAnimation(0.7, 1.0, TimeSpan.FromMilliseconds(200)));
            }
        }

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

            _finalSingleStack.Visibility = Visibility.Visible; // вариант вдвоём убирается (T107d)
            _finalDuoRoot.Visibility = Visibility.Collapsed;
            _finalTitle.Text = title;
            _finalBig.Text = bigText ?? string.Empty;
            _finalBig.FontSize = bigFontSize;
            _finalStats.Text = stats ?? string.Empty;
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
            UpdateBottomVisibility(_bottomGameUi);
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
        public string DuoColumnName(int index) => _duoNames[index].Text;

        /// <summary>Итог игрока в колонке («NN%») — для проверок регрессии (T107d).</summary>
        public string DuoColumnBig(int index) => _duoBigs[index].Text;

        /// <summary>Карточка результатов игры вдвоём (trial-duel, раздел 4 «Итог», T107d): две колонки —
        /// имя игрока, «Трек пройден»/«Трек закончен», итог и статистика каждого, длительность общая;
        /// шрифты и отступы — те же, что у карточки одиночной игры. С итогами показывается полоса
        /// внизу (S151, T110y4).</summary>
        public void ShowFinalDuo(IReadOnlyList<DuoFinalColumn> columns, string duration)
        {
            SetStopPoseHold(false, 0); // итоговая карточка поверх индикатора позы (S107, T110p)
            _finalSingleStack.Visibility = Visibility.Collapsed;
            _finalDuoRoot.Visibility = Visibility.Visible;
            for (var i = 0; i < _duoNames.Length; i++)
            {
                var column = i < columns.Count ? columns[i] : null;
                _duoNames[i].Text = column?.Name ?? string.Empty;
                _duoTitles[i].Text = column?.Title ?? string.Empty;
                _duoBigs[i].Text = column?.Big ?? string.Empty;
                _duoStats[i].Text = column?.Stats ?? string.Empty;
            }

            _duoDuration.Text = duration ?? string.Empty;
            _finalCard.Visibility = Visibility.Visible;
            SetFinalBandVisible(true);
            UpdatePausePill();
        }

        /// <summary>
        /// Состояние экранов ракурсов паузы (S146, S148, T109le): окно отдаёт доступные
        /// положения, выбранное положение, число ракурсов и второй ракурс — экраны
        /// перестраиваются. Зовёт окно при открытии и после каждой смены (выбор положения,
        /// второй ракурс, число ракурсов, голос).
        /// </summary>
        public void SetPauseCameraScreens(IReadOnlyList<int> positions, int currentCamera, int viewCount, int secondCamera)
        {
            _pauseCameraPositions = new List<int>(positions);
            _pauseCameraCurrent = currentCamera;
            _pauseViewCount = viewCount == 2 ? 2 : 1;
            _pauseSecondCamera = secondCamera;
            if (!_pauseRowsBuilt)
            {
                return; // окно ещё не передало размер: ряды построит UpdatePauseCameraLayout
            }

            RebuildPauseCameraRows();
            RebuildPauseViewsRow();
            UpdatePauseCameraLayout();
        }

        /// <summary>Открыть экран положений на паузе (S148, T109le): основной ряд, планшет
        /// меню паузы спрятан — цели жестов только у кнопок экрана.</summary>
        public void OpenPauseCamera()
        {
            _pauseSecondRowOpen = false;
            _pauseCameraPage = 0; // вход на экран — первая страница (S146, контракт «Листание», T110y2)
            if (!_pauseRowsBuilt)
            {
                UpdatePauseCameraLayout(); // построить ряды до первого показа
            }
            else
            {
                RebuildPauseCameraRows();
            }

            UpdatePauseCameraLayout();
            _pauseViewsMenu.Visibility = Visibility.Collapsed;
            _pauseCameraMenu.Visibility = Visibility.Visible;
            _pauseMenu.Visibility = Visibility.Collapsed; // открытый экран заменяет меню (S148)
            UpdatePausePill();
        }

        /// <summary>Закрыть экраны ракурсов паузы (S148, T109le): возврат в меню паузы, если
        /// оно было открыто; зовут окно («нет» головой, продолжение, уход из записи) и
        /// затемнение экрана по клику.</summary>
        public void ClosePauseCameraScreens()
        {
            _pauseCameraMenu.Visibility = Visibility.Collapsed;
            _pauseViewsMenu.Visibility = Visibility.Collapsed;
            _pauseMenu.Visibility = _pauseMenuRequested ? Visibility.Visible : Visibility.Collapsed;
            UpdatePausePill();
        }

        /// <summary>С экрана «Ракурсы эталона» на экран положений (S146, T109le): ряд
        /// второго ракурса не трогается — как «‹ Назад» и «нет» головой на карточке.</summary>
        public void ClosePauseViewsToCamera()
        {
            _pauseViewsMenu.Visibility = Visibility.Collapsed;
            _pauseCameraMenu.Visibility = Visibility.Visible;
            UpdatePausePill();
        }

        /// <summary>Полоса положений экрана паузы: тот же построитель, что на карточке записи
        /// (S146, T109le; рамка редакции 3, T110y2) — страницы по пять, «Ракурсы ›» на последней
        /// странице (в ряду второго ракурса «Основной ›»). Выбор основного положения закрывает
        /// экран в меню паузы и зовёт PauseCameraPicked; второго — остаётся, зовёт PauseSecondPicked.</summary>
        private void RebuildPauseCameraRows()
        {
            _pauseCameraBand.Children.Clear();
            _pauseCameraBandButtons.Clear();
            _pauseCameraCorner = null;
            var secondRow = _pauseViewCount == 2 && _pauseSecondRowOpen;
            var (pageItems, _) = CameraRowsBuilder.BuildBandItems(
                _pauseCameraPositions, secondRow ? _pauseSecondCamera : _pauseCameraCurrent, secondRow,
                _pauseCameraPage,
                PickPauseMainCamera, position => PauseSecondPicked?.Invoke(position),
                OpenPauseViewsScreen,
                () =>
                {
                    _pauseSecondRowOpen = false; // «Основной ›»: возврат в основной ряд (S146)
                    RebuildPauseCameraRows();
                    UpdatePauseCameraLayout();
                });
            _pauseCameraPaged = PauseCameraPagesCount() > 1;
            PlacePauseBand(_pauseCameraBand, pageItems, _pauseCameraBandButtons);
            _pauseCameraCorner = _pauseCameraBandButtons.Count > 0
                ? _pauseCameraBandButtons[_pauseCameraBandButtons.Count - 1]
                : null;
            // направление положения — 0,025 высоты площади сразу при построении
            // («Размеры шрифты», 19.12.2026); смену размера ведёт UpdatePauseCameraLayout
            CameraRowsBuilder.ApplyDirectionFonts(_pauseCameraBand, _pauseCameraBand, 0.025 * _windowHeight);
        }

        /// <summary>Число страниц экрана положений паузы (S146, T110y2): положения и «Ракурсы ›»
        /// страницами по пять.</summary>
        public int PauseCameraPagesCount()
        {
            return (_pauseCameraPositions.Count + 1 + CameraRowsBuilder.PerPage - 1) / CameraRowsBuilder.PerPage;
        }

        /// <summary>Листание экрана положений паузы (S146, T110y2): шаг −1 или +1, за границей —
        /// ничего; событие переворота от листания у края (S149).</summary>
        public void TurnPauseCameraPage(int delta)
        {
            var page = _pauseCameraPage + delta;
            if (page < 0 || page >= PauseCameraPagesCount())
            {
                return;
            }

            _pauseCameraPage = page;
            RebuildPauseCameraRows();
            UpdatePauseCameraLayout();
        }

        /// <summary>Страница экрана положений паузы с нуля (T110y2) — для проверок регрессии.</summary>
        public int PauseCameraPage => _pauseCameraPage;

        /// <summary>Индикатор листания экрана положений паузы (S149, T110y2): «›» есть следующая
        /// страница, «‹» — предыдущая; прогресс колец ведёт окно. Зовёт каждый тик листания.</summary>
        public void SetPausePageIndicator(bool showForward, bool showBackward, double forwardProgress, double backwardProgress)
        {
            _pauseIndicatorForward = showForward;
            _pauseIndicatorBackward = showBackward;
            _pauseIndicatorForwardProgress = forwardProgress;
            _pauseIndicatorBackwardProgress = backwardProgress;
            if (_pauseRowsBuilt)
            {
                UpdatePauseCameraLayout(); // геометрия индикатора и полосы от размеров площади
            }
        }

        /// <summary>Раскладка кнопок полосы экрана паузы (T110y2): слоты StripMath.Slots, кнопка
        /// PreGameChrome.MakeBandButton (тот же вид, что на экранах до трека), Tag «band-target»,
        /// клик мышью и жест зовут одно действие (S74).</summary>
        private void PlacePauseBand(Grid band, IReadOnlyList<PreGameChrome.BandItem> items, List<Button> placed)
        {
            band.Children.Clear();
            placed.Clear();
            var width = _windowWidth;
            var height = _windowHeight;
            var fallbackHeight = StripMath.BandHeightFrac * Math.Max(1.0, Math.Max(height, 780.0));
            foreach (var item in items)
            {
                if (string.IsNullOrEmpty(item.Text) && item.View == null)
                {
                    continue;
                }

                var button = PreGameChrome.MakeBandButton(item.Text, StripMath.BandHeightFrac * Math.Max(1.0, height), fallbackHeight, item.View);
                button.Tag = "band-target";
                var click = item.Click;
                if (click != null)
                {
                    button.Click += (s, e) => click();
                    Gesture.SetAction(button, click); // клик мышью и жест зовут одно действие (S74)
                }

                PreGameChrome.MarkTargetSelected(button, item.Selected);
                band.Children.Add(button);
                placed.Add(button);
            }
        }

        /// <summary>Выбор основного положения (S146, S148): экран закрывается в меню паузы,
        /// окно меняет ракурс с сохранением времени трека.</summary>
        private void PickPauseMainCamera(int position)
        {
            ClosePauseCameraScreens();
            PauseCameraPicked?.Invoke(position);
        }

        /// <summary>«Ракурсы ›» (S146): экран «Ракурсы эталона» поверх.</summary>
        private void OpenPauseViewsScreen()
        {
            if (_pauseRowsBuilt)
            {
                RebuildPauseViewsRow();
                UpdatePauseCameraLayout();
            }

            _pauseCameraMenu.Visibility = Visibility.Collapsed;
            _pauseViewsMenu.Visibility = Visibility.Visible;
            UpdatePausePill();
        }

        /// <summary>Ряд числа ракурсов экрана «Ракурсы эталона» паузы — тот же построитель,
        /// что на карточке записи (S146, T109le).</summary>
        private void RebuildPauseViewsRow()
        {
            _pauseViewsBand.Children.Clear();
            _pauseViewsBandButtons.Clear();
            var items = CameraRowsBuilder.BuildViewsItems(_pauseViewCount,
                count => PauseViewsCountSelected?.Invoke(count), // сохранение сразу в окне (S130, S134)
                () =>
                {
                    _pauseSecondRowOpen = true; // «Второй ›»: ряд второго ракурса (S146)
                    RebuildPauseCameraRows();
                    _pauseViewsMenu.Visibility = Visibility.Collapsed;
                    _pauseCameraMenu.Visibility = Visibility.Visible;
                    UpdatePauseCameraLayout();
                });
            PlacePauseBand(_pauseViewsBand, items, _pauseViewsBandButtons);
        }

        /// <summary>Кнопки обоих экранов для раскладки — собираются заново после перестройки
        /// рядов (UpdatePauseCameraLayout задаёт каждой ширину и высоту).</summary>
        /// <summary>Размеры экранов ракурсов паузы в долях высоты окна (S146, S148, T109le):
        /// те же правила, что у карточки записи — колонка 0,25 H, зазор 0,10 H; ряды всегда
        /// из пяти колонок (T109lf: игровая площадь не уже 1,65 к 1, узких окон нет).
        /// Первая вызов строит ряды по переданным положениям.</summary>
        private void UpdatePauseCameraLayout()
        {
            var width = _windowWidth;
            var height = _windowHeight;
            if (width <= 0 || height <= 0)
            {
                return; // окно ещё не передало размер
            }

            // направление положения экрана «Ракурс» — 0,025 высоты площади («Размеры
            // шрифтов», 19.12.2026, T109t5): пересчёт при смене размера окна
            CameraRowsBuilder.ApplyDirectionFonts(_pauseCameraBand, _pauseCameraBand, 0.025 * height);
            if (!_pauseRowsBuilt)
            {
                _pauseRowsBuilt = true;
                RebuildPauseCameraRows();
                RebuildPauseViewsRow();
            }

            // подложки экранов в рамке снизу (S148, T110y2): заголовок 0,05 H, зазор 0,008 H,
            // полоса 0,164 H, нижнее поле 0,062 H
            var rows = new[] { 0.05, 0.008, StripMath.BandHeightFrac, 0.062 };
            var hostHeight = rows[0] + rows[1] + rows[2] + rows[3];
            foreach (var host in new[] { _pauseCameraHost, _pauseViewsHost })
            {
                host.Height = hostHeight * height;
                for (var i = 0; i < rows.Length && i < host.RowDefinitions.Count; i++)
                {
                    host.RowDefinitions[i].Height = new GridLength(rows[i] * height);
                }
            }

            SizePauseBand(_pauseCameraBand, _pauseCameraBandButtons, _pauseCameraPaged, width, height);
            SizePauseBand(_pauseViewsBand, _pauseViewsBandButtons, false, width, height);
            // индикатор листания в боковых полях полосы (S149, T110y2): кольца 0,113 H по центру
            // её высоты (0,05 заголовка + 0,008 зазор + половина полосы от верха подложки)
            var centerY = (0.05 + 0.008 + StripMath.BandHeightFrac / 2.0) * height;
            _pausePageIndicatorCamera.Set(_pauseIndicatorForward, _pauseIndicatorBackward,
                _pauseIndicatorForwardProgress, _pauseIndicatorBackwardProgress, width, height, centerY);
            _pausePageIndicatorViews.Set(false, false, 0.0, 0.0, width, height, centerY);
        }

        /// <summary>Размеры кнопок полосы экрана паузы от размеров площади (T110y2): слоты
        /// StripMath.Slots, высота кнопки 0,164 H, шрифт 0,028 H.</summary>
        private void SizePauseBand(Grid band, List<Button> buttons, bool paged, double width, double height)
        {
            if (buttons.Count == 0)
            {
                return;
            }

            var slots = StripMath.Slots(buttons.Count, width, height, paged);
            var font = 0.028 * height;
            for (var i = 0; i < buttons.Count && i < slots.Count; i++)
            {
                var button = buttons[i];
                button.Width = slots[i].Width;
                button.Height = StripMath.BandHeightFrac * height;
                button.HorizontalAlignment = HorizontalAlignment.Left;
                button.VerticalAlignment = VerticalAlignment.Top;
                button.Margin = new Thickness(slots[i].X, 0, 0, 0);
                if (button.Content is TextBlock label)
                {
                    label.FontSize = font;
                }
            }
        }

        /// <summary>Индикатор листания у края на экранах паузы (S149, T110y2): тот же вид, что
        /// у экранов до трека (PreGameChrome, T110y1) — стрелки 0,072 H, кольца 0,113 H в боковых
        /// полях полосы, дуги заполнения от верха по часовой; цель жеста не является.</summary>
        private sealed class PausePageIndicator
        {
            public readonly Canvas Canvas = new Canvas
            {
                IsHitTestVisible = false,
                Tag = "no-gesture",
                Visibility = Visibility.Collapsed,
            };

            private readonly TextBlock arrowForward = GameStyle.MakeText("›", 56, GameStyle.Solid(GameStyle.TextColor));

            private readonly TextBlock arrowBackward = GameStyle.MakeText("‹", 56, GameStyle.Solid(GameStyle.TextColor));

            private readonly Ellipse ringForwardTrack = new Ellipse
            {
                Stroke = GameStyle.Solid(GameStyle.PanelBorder),
                Visibility = Visibility.Hidden,
            };

            private readonly Ellipse ringBackwardTrack = new Ellipse
            {
                Stroke = GameStyle.Solid(GameStyle.PanelBorder),
                Visibility = Visibility.Hidden,
            };

            private readonly Path arcForward = new Path
            {
                Stroke = GameStyle.Solid(GameStyle.AccentColor),
                Visibility = Visibility.Hidden,
            };

            private readonly Path arcBackward = new Path
            {
                Stroke = GameStyle.Solid(GameStyle.AccentColor),
                Visibility = Visibility.Hidden,
            };

            private bool showForward;

            private bool showBackward;

            private double forwardProgress;

            private double backwardProgress;

            public PausePageIndicator()
            {
                Canvas.Children.Add(ringForwardTrack);
                Canvas.Children.Add(ringBackwardTrack);
                Canvas.Children.Add(arcForward);
                Canvas.Children.Add(arcBackward);
                Canvas.Children.Add(arrowForward);
                Canvas.Children.Add(arrowBackward);
            }

            /// <summary>Показ и геометрия: centerY — центр полосы от верха подложки; кольца в
            /// боковых полях, стрелки поверх, дуги по прогрессу (зеркально у «‹»).</summary>
            public void Set(bool showForward, bool showBackward, double forward, double backward, double width, double height, double centerY)
            {
                this.showForward = showForward;
                this.showBackward = showBackward;
                this.forwardProgress = Math.Max(0.0, Math.Min(1.0, forward));
                this.backwardProgress = Math.Max(0.0, Math.Min(1.0, backward));
                var show = (showForward || showBackward) && width > 0 && height > 0;
                Canvas.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
                if (!show)
                {
                    return;
                }

                var diameter = 0.113 * height;
                var radius = diameter / 2.0;
                var thickness = diameter / 8.0;
                var leftX = radius;
                var rightX = width - radius;
                var font = 0.072 * height;
                foreach (var (track, arc, arrow, cx, progress, visible, mirrored) in new[]
                {
                    (ringForwardTrack, arcForward, arrowForward, rightX, forwardProgress, showForward, false),
                    (ringBackwardTrack, arcBackward, arrowBackward, leftX, backwardProgress, showBackward, true),
                })
                {
                    track.Width = diameter;
                    track.Height = diameter;
                    track.StrokeThickness = thickness;
                    Canvas.SetLeft(track, cx - radius);
                    Canvas.SetTop(track, centerY - radius);
                    arrow.FontSize = font;
                    arrow.Width = diameter;
                    arrow.TextAlignment = TextAlignment.Center;
                    Canvas.SetLeft(arrow, cx - radius);
                    Canvas.SetTop(arrow, centerY - font / 2.0);
                    if (!visible || progress <= 0.0)
                    {
                        arc.Visibility = Visibility.Hidden;
                        continue;
                    }

                    arc.Visibility = Visibility.Visible;
                    arc.StrokeThickness = thickness;
                    arc.StrokeStartLineCap = PenLineCap.Round;
                    arc.StrokeEndLineCap = PenLineCap.Round;
                    var sweep = 2.0 * Math.PI * Math.Min(progress, 1.0);
                    var direction = mirrored ? SweepDirection.Counterclockwise : SweepDirection.Clockwise;
                    var endX = cx + (radius * Math.Sin(sweep) * (mirrored ? -1.0 : 1.0));
                    var endY = centerY - (radius * Math.Cos(sweep));
                    var figure = new PathFigure
                    {
                        StartPoint = new Point(cx, centerY - radius),
                        IsClosed = progress >= 1.0,
                    };
                    figure.Segments.Add(new ArcSegment
                    {
                        Point = new Point(endX, endY),
                        Size = new Size(radius, radius),
                        IsLargeArc = progress > 0.5,
                        SweepDirection = direction,
                    });
                    arc.Data = new PathGeometry(new[] { figure });
                }
            }
        }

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

        private void OnZoomValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_zoomUpdateGuard)
            {
                return;
            }

            ZoomSelected?.Invoke(this, Math.Round(_zoomSlider.Value, 1));
        }

        private void UpdateProgressFill()
        {
            _progressFill.Width = Math.Max(0.0, _progressTrack.ActualWidth * _progressFraction);
        }

        private static string FormatClock(double seconds)
        {
            int total = (int)Math.Floor(Math.Max(0.0, seconds));
            int minutes = total / 60;
            int rest = total % 60;
            return minutes + ":" + rest.ToString("00", CultureInfo.InvariantCulture);
        }
    }
}

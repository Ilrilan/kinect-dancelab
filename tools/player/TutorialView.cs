// T111f8pg1: экран обучения жестам и колонка текста шага — подвид PreGameChrome: построение
// перенесено из конструктора класса слово в слово (экран обучения, колонка текста шага,
// кнопки ряда 2); родитель root и готовые элементы (tutorialInfoPanel, tutorialTitle)
// приходят параметрами, точки шагов строит делегат окна BuildTutorialDots. Подписок на
// события в этих кусках нет. Спека: specs/player/gesture-menu.md (S80-S82, T78),
// specs/player/layout-gesture.md («Обучение», T109ze).

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Core.Flow;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    /// <summary>
    /// Экран обучения жестам (S80-S82, T78) — подвид PreGameChrome (T111f8pg1): сцена
    /// наставника с масштабом, слой учебного курсора, текст удержания, панель наставника
    /// в корне, колонка текста шага и кнопки ряда 2; окно держит переходники с прежними
    /// именами, типами и доступностью.
    /// </summary>
    internal sealed class TutorialView
    {
        /// <summary>Панель наставника экрана обучения (S80-S82, T78; раскладка layout-gesture,
        /// «Обучение», T109ze): стоит в корневой сетке слева (колонки 1-2, от ряда 1 до ряда 2),
        /// цели жеста не даёт; сцену 420x520 масштабирует в панель целиком.</summary>
        private readonly Border _mentorPanel = new Border { Visibility = Visibility.Collapsed };

        /// <summary>Масштаб сцены наставника в панели обучения (T109ze): сцена остаётся 420x520,
        /// целым масштабом вписывается в панель, чтобы курсор и поза не расходились.</summary>
        private readonly ScaleTransform _stageScale = new ScaleTransform();

        /// <summary>Слой учебного курсора над сценой (S81): кольцо и пунктир от центра.</summary>
        private readonly Canvas _cursorLayer = new Canvas
        {
            Width = 420,
            Height = 520,
            IsHitTestVisible = false,
        };

        private readonly Ellipse _cursorRing = new Ellipse
        {
            Width = 24,
            Height = 24,
            StrokeThickness = 2,
            Stroke = GameStyle.Solid(GameStyle.AccentColor),
        };

        private readonly Line _cursorLine = new Line
        {
            StrokeThickness = 2,
            Stroke = new SolidColorBrush(Color.FromArgb(0x99, 0x7F, 0xD3, 0xFF)), // акцент 60 процентов: линия видна на тёмной сцене
            StrokeDashArray = new DoubleCollection { 4.0, 4.0 },
        };

        private readonly TextBlock _caption = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));

        /// <summary>Ряд точек шагов обучения: точки по плану перестраивает делегат окна
        /// BuildTutorialDots; панель остаётся полем класса и приходит параметром, поэтому
        /// вид держит её как полученную.</summary>
        private readonly StackPanel _dotsPanel;

        /// <summary>Подпись оставшихся шагов обучения (S157, T157): «Осталось шагов: N», N —
        /// число шагов после текущего по плану; текст ведёт RebuildTutorialPanel.</summary>
        private readonly TextBlock _stepsLeft = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.DimColor));

        /// <summary>Счёт времени шага «Остановка танца» (S137, T109ze): «Держите N,N секунды»
        /// под сценой наставника; виден только на этом шаге. Число — время удержания из
        /// настроек, окно подаёт его SetTutorialHoldText (specs/player/settings.md,
        /// S1, T110ae2, T110ae4); начальный текст — из умолчания-параметра конструктора (T112s-b6-b).</summary>
        private readonly TextBlock _holdText;

        private Button? _skipButton;
        private Button? _practiceButton;
        private GhostCanvas _scene = null!;

        /// <summary>Построение экрана обучения: root — корневая сетка класса, tutorialInfoPanel,
        /// tutorialTitle и tutorialDotsPanel — элементы из других частей класса, buildDots —
        /// метод окна BuildTutorialDots; код перенесён слово в слово, порядок тот же.
        /// Удержание начального текста приходит при сборке параметром (T112s-b6-b).</summary>
        public TutorialView(RootGrid root, StackPanel tutorialInfoPanel, TextBlock tutorialTitle, StackPanel tutorialDotsPanel, Action buildDots,
            double tutorialHoldSec = TuningSettings.DefaultHoldSec)
        {
            _dotsPanel = tutorialDotsPanel;
            _holdText = GameStyle.MakeText(
                "Держите " + TuningSettings.HoldWords(tutorialHoldSec), 20, GameStyle.Solid(GameStyle.AccentColor), semiBold: true);
            // экран обучения жестам (specs/player/gesture-menu.md, S80-S82, T78; раскладка
            // specs/player/layout-gesture.md, «Обучение», T109ze): та же сетка и шапка, что у
            // прочих экранов (текст шага и кнопки в рядах ставит RebuildTutorial), наставник с
            // призраком — в панели сцены слева (колонки 1-2, от ряда 1 до ряда 2). Сцена остаётся
            // 420x520 и вписывается в панель целым масштабом: учебный курсор и поза наставника
            // остаются согласованными (высота кисти 151, центр 210, взмах 90 — в системе сцены)
            _scene = new GhostCanvas
            {
                Width = 420,
                Height = 520,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0,
                UserAtReferenceRoot = true, // фигура ученика у корня эталона (S123, T110g)
            };
            _scene.SetLengths(GhostLengths.FromLeg(0.85));
            _scene.SetGroundShift(0);
            var tutorialStage = new Grid
            {
                Width = 420,
                Height = 520,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                RenderTransform = _stageScale,
                RenderTransformOrigin = new Point(0.5, 0.5),
            };
            tutorialStage.Children.Add(_scene);
            _cursorLayer.Children.Add(_cursorLine);
            _cursorLayer.Children.Add(_cursorRing);
            tutorialStage.Children.Add(_cursorLayer);
            _holdText.HorizontalAlignment = HorizontalAlignment.Center;
            _holdText.VerticalAlignment = VerticalAlignment.Bottom;
            _holdText.Margin = new Thickness(0, 0, 0, 14);
            _holdText.Visibility = Visibility.Collapsed; // показывается только на шаге Stop (S137, T109ze)
            var tutorialMentorHost = new Grid();
            tutorialMentorHost.Children.Add(tutorialStage);
            tutorialMentorHost.Children.Add(_holdText);
            _mentorPanel.BorderBrush = GameStyle.Solid(GameStyle.PanelBorder);
            _mentorPanel.BorderThickness = new Thickness(1);
            _mentorPanel.CornerRadius = new CornerRadius(14);
            _mentorPanel.Margin = new Thickness(0, 12, 12, 12); // левый край по колонке 1 ряда и ширину ведёт UpdateGridMetrics (T110y3g)
            _mentorPanel.HorizontalAlignment = HorizontalAlignment.Left;
            _mentorPanel.VerticalAlignment = VerticalAlignment.Stretch;
            _mentorPanel.Child = tutorialMentorHost;
            Grid.SetRow(_mentorPanel, 2); // от ряда 1 до ряда 2: строки 2-4 корневой сетки
            Grid.SetRowSpan(_mentorPanel, 3);
            root.Children.Add(_mentorPanel);

            // колонка текста шага (раскладка «Обучение», T109ze): заголовок, подсказка, точки шагов;
            // в ряд 1 (колонки 3-5) ставит RebuildTutorial
            tutorialInfoPanel.Children.Add(tutorialTitle);
            _caption.TextWrapping = TextWrapping.Wrap;
            _caption.Margin = new Thickness(0, 16, 24, 0);
            tutorialInfoPanel.Children.Add(_caption);

            tutorialInfoPanel.Children.Add(tutorialDotsPanel);
            buildDots(); // точки по умолчанию — полный план (S157); по плану фичи перестраивает ShowTutorialPlan
            _stepsLeft.Margin = new Thickness(0, 8, 0, 0);
            tutorialInfoPanel.Children.Add(_stepsLeft);

            // кнопки ряда 2 (раскладка «Обучение», T109ze): «Пропустить» в колонке 4, учебная
            // кнопка «Нажмите жестом» в колонке 5; обе размером в ячейку, как цели сетки
            var skip = TargetButtons.MakeTargetButton("Пропустить");
            FlowDecl.SetKind(skip, CommandKind.Press); // команда Tutorial.Skip ведёт таблицу (T111f5d2e)
            FlowDecl.SetTarget(skip, Targets.TutorialSkip);
            _skipButton = skip;
            var practice = TargetButtons.MakeTargetButton("Нажмите жестом");
            _practiceButton = practice;
            practice.Visibility = Visibility.Collapsed; // до первой перестройки панели шага
        }

        public Border MentorPanel => _mentorPanel;
        public ScaleTransform StageScale => _stageScale;
        public Canvas CursorLayer => _cursorLayer;
        public Ellipse CursorRing => _cursorRing;
        public Line CursorLine => _cursorLine;
        public TextBlock Caption => _caption;

        /// <summary>Ряд точек шагов обучения.</summary>
        public StackPanel DotsPanel => _dotsPanel;

        /// <summary>Подпись оставшихся шагов обучения (S157, T157).</summary>
        public TextBlock StepsLeft => _stepsLeft;

        /// <summary>Счёт времени шага «Остановка танца» (S137, T109ze).</summary>
        public TextBlock HoldText => _holdText;

        public Button? SkipButton => _skipButton;
        public Button? PracticeButton => _practiceButton;

        /// <summary>Сцена обучения (S81): призрак-наставник и силуэт человека, как на входе.</summary>
        public GhostCanvas Scene => _scene;
    }
}

// T111f8pg3: экран полной настройки сцены — подвид PreGameChrome: построение перенесено
// из конструктора класса слово в слово (экран, макет, колонка текста, рамка, панель пары,
// шаг места, шаг показов с кружками и кольцом); родитель root и готовые элементы (подсказка,
// счётчик, результат, заголовок и вторая строка шага места, верхняя полоса) приходят
// параметрами. Подписок на события в куске нет. Спека: specs/player/trial-scene.md
// (S112, S113, S128, S130, T110s2, T110af3a).

using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace PlayerTrial
{
    /// <summary>
    /// Экран полной настройки сцены (S112, S113, T110s2) — подвид PreGameChrome (T111f8pg3):
    /// макет и колонка текста стоят парой по центру площади (T109t4), шаг места, шаг показов
    /// с кружками точек и кольцом удержания; окно держит переходники с прежними именами,
    /// типами и доступностью.
    /// </summary>
    internal sealed class SceneSetupView
    {
        /// <summary>Экран полной настройки сцены (S112, S113, T109t2): кнопки шагов строит
        /// RebuildSceneSetup в ряду 2.</summary>
        private readonly Grid _screen = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Макет экрана телевизора 16:9 с углами и точками проверки (S112, S113, T109t2);
        /// размер 0,20 высоты площади ведёт UpdateSceneSetupMetrics (T109t4).</summary>
        private readonly Canvas _layout = new Canvas();

        /// <summary>Слой точек шага показов (S112, T110s2): кружки пяти точек поверх экрана
        /// в долях игрового поля (та же система координат, что у курсора жеста) и кольцо
        /// заполнения; виден только на шаге Points.</summary>
        private readonly Canvas _pointsLayer = new Canvas
        {
            IsHitTestVisible = false,
            Visibility = Visibility.Hidden,
        };

        /// <summary>Кружки пяти точек калибровки (S112, T110s2): круг 24 пикселя; текущая
        /// подсвечена акцентом, остальные тусклые.</summary>
        private readonly Ellipse[] _dots = new Ellipse[5];

        /// <summary>Кольцо заполнения удержания вокруг подсвеченной точки (S112, T110s2):
        /// контур будущего кольца (наружный диаметр вдвое больше кружка, 48 пикселей).</summary>
        private readonly Ellipse _ringTrack = new Ellipse
        {
            Width = 48,
            Height = 48,
            StrokeThickness = 6,
            Visibility = Visibility.Hidden,
        };

        /// <summary>Заполнение кольца удержания (S112, T110s2): дуга растёт с накоплением,
        /// наружный диаметр 48 пикселей; геометрию строит ApplySceneSetupRing.</summary>
        private readonly Path _ring = new Path
        {
            StrokeThickness = 6,
            Visibility = Visibility.Hidden,
        };

        /// <summary>Панель инструкции шага «Точность низка» (S130, T110af3a): три строки
        /// постоянным текстом под строкой результата в колонке текста.</summary>
        private readonly StackPanel _lowInstructions = new StackPanel();

        /// <summary>Строки инструкции шага «Точность низка» (S130, T110af3a): «Кивок —
        /// повторить настройку», «Покачивание головой — сохранить как есть», «Можно голосом:
        /// „да“ или „нет“»; размер и отступы ведёт UpdateSceneSetupMetrics.</summary>
        private readonly TextBlock[] _lowInstructionLines =
        {
            GameStyle.MakeText("Кивок — повторить настройку", 16, GameStyle.Solid(GameStyle.TextColor)),
            GameStyle.MakeText("Покачивание головой — сохранить как есть", 16, GameStyle.Solid(GameStyle.TextColor)),
            GameStyle.MakeText("Можно голосом: „да“ или „нет“", 16, GameStyle.Solid(GameStyle.TextColor)),
        };

        private readonly StackPanel _texts;
        private readonly Border _frame;
        private readonly StackPanel _placePanel;
        private readonly StackPanel _pair;

        /// <summary>Построение экрана полной настройки сцены: root — корневая сетка класса,
        /// подсказка, счётчик, результат, заголовок и вторая строка шага места и верхняя
        /// полоса — элементы из других частей класса; код перенесён слово в слово, порядок
        /// тот же.</summary>
        public SceneSetupView(RootGrid root, TextBlock sceneSetupHint, TextBlock sceneSetupCounter,
            TextBlock sceneSetupResult, TextBlock sceneSetupPlaceTitle, TextBlock sceneSetupPlaceRemaining,
            StackPanel sceneSetupTopStrip)
        {
            // полная настройка сцены (S112, S113, T110s2): макет и колонка текста стоят парой
            // по центру площади (T109t4) на шагах кроме показов; размеры от площади ведёт
            // UpdateSceneSetupMetrics; кнопки шагов строит RebuildSceneSetup
            _layout.Background = GameStyle.Solid(GameStyle.TrackColor);
            sceneSetupHint.TextWrapping = TextWrapping.Wrap;
            _texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            _texts.Children.Add(sceneSetupHint);
            _texts.Children.Add(sceneSetupCounter);
            _texts.Children.Add(sceneSetupResult);
            // инструкция шага «Точность низка» (S130, T110af3a): три строки постоянным текстом
            // под строкой результата в колонке текста
            foreach (var line in _lowInstructionLines)
            {
                _lowInstructions.Children.Add(line);
            }

            _texts.Children.Add(_lowInstructions);
            var setupPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false, // панель текстовая: целей жеста и нажатий в ней нет
            };
            _frame = new Border
            {
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Margin = new Thickness(0, 0, 16, 0),
                Child = _layout,
            };
            setupPanel.Children.Add(_frame);
            setupPanel.Children.Add(_texts);
            _pair = setupPanel;
            _screen.Children.Add(setupPanel);

            // шаг места (S128, T110af3a): заголовок и вторая строка по центру поля содержания
            // вместо пары «макет + колонка»; панель текстовая, целей жеста и нажатий в ней нет;
            // в поле содержания её пересаживает RebuildSceneSetup
            sceneSetupPlaceTitle.TextWrapping = TextWrapping.Wrap;
            _placePanel = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false,
            };
            _placePanel.Children.Add(sceneSetupPlaceTitle);
            _placePanel.Children.Add(sceneSetupPlaceRemaining);
            _screen.Children.Add(_placePanel);

            // шаг показов (S112, T110s2): кружки точек поверх экрана в долях игрового поля —
            // та же система координат, что у курсора жеста; слой и верхняя полоса текстов
            // видит только SetSceneSetupStep(Points)
            for (var i = 0; i < _dots.Length; i++)
            {
                var dot = new Ellipse
                {
                    Width = 24,
                    Height = 24,
                    Fill = GameStyle.Solid(GameStyle.DimColor),
                    Opacity = 0.55,
                };
                _dots[i] = dot;
                _pointsLayer.Children.Add(dot);
            }

            _ringTrack.Stroke = GameStyle.Solid(GameStyle.PanelBorder);
            _ring.Stroke = GameStyle.Solid(GameStyle.AccentColor);
            _pointsLayer.Children.Add(_ringTrack);
            _pointsLayer.Children.Add(_ring);
            Grid.SetRow(_pointsLayer, 0); // вся игровая площадь
            Grid.SetRowSpan(_pointsLayer, 6);
            _screen.Children.Add(_pointsLayer);
            sceneSetupTopStrip.HorizontalAlignment = HorizontalAlignment.Center;
            Grid.SetRow(sceneSetupTopStrip, 0); // верхние 0,12 высоты площади (S112, T110s2)
            Grid.SetRowSpan(sceneSetupTopStrip, 6);
            _screen.Children.Add(sceneSetupTopStrip);
            _screen.IsHitTestVisible = false; // экран целей жеста не держит, нажатия идут сквозь
            Grid.SetRow(_screen, 0); // вся игровая площадь: слой точек шага
            // показов и верхняя полоса текстов рисуются поверх всего поля (S112, T110s2);
            // пару «макет + колонка» в поле содержания пересаживает RebuildSceneSetup (T110y3b)
            Grid.SetRowSpan(_screen, 5);
            root.Children.Add(_screen);
        }

        /// <summary>Экран полной настройки сцены.</summary>
        public Grid Screen => _screen;

        /// <summary>Макет экрана телевизора 16:9.</summary>
        public Canvas Layout => _layout;

        /// <summary>Рамка вокруг макета полной настройки.</summary>
        public Border Frame => _frame;

        /// <summary>Колонка текста полной настройки (подсказка, счётчик, результат, инструкции).</summary>
        public StackPanel Texts => _texts;

        /// <summary>Слой точек шага показов.</summary>
        public Canvas PointsLayer => _pointsLayer;

        /// <summary>Кружки пяти точек калибровки.</summary>
        public Ellipse[] Dots => _dots;

        /// <summary>Кольцо заполнения удержания: контур.</summary>
        public Ellipse RingTrack => _ringTrack;

        /// <summary>Заполнение кольца удержания.</summary>
        public Path Ring => _ring;

        /// <summary>Панель шага места.</summary>
        public StackPanel PlacePanel => _placePanel;

        /// <summary>Панель инструкции шага «Точность низка».</summary>
        public StackPanel LowInstructions => _lowInstructions;

        /// <summary>Строки инструкции шага «Точность низка».</summary>
        public TextBlock[] LowInstructionLines => _lowInstructionLines;

        /// <summary>Панель пары «макет + колонка»: класс присваивает её sceneSetupPair сразу
        /// после создания подвида (тот же приём, что у PauseMenuRoot в GameChrome).</summary>
        public StackPanel Pair => _pair;
    }
}

// T111f8vw1: панель «Сцена сенсора» (S16) — подвид окна: Front слева, Top справа,
// строка статистики снизу, текст «сенсор не запущен» без сессии. Подвид строит сетку
// sceneView и добавляет views в mainArea (бывший хвост секции построения окна).
// Состоянием ведут окно и SceneFeature через открытые элементы (видимость панели
// и надписи, тексты статистики, TrackerId и пользователи канвасов).

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DanceLab.Player
{
    /// <summary>
    /// Панель «Сцена сенсора» (S16) — подвид окна (T111f8vw1): построение двух SceneCanvas,
    /// строки статистики и сетки sceneView.
    /// </summary>
    internal sealed class SensorPanelView
    {
        private readonly SceneCanvas _front = null!;
        private readonly SceneCanvas _top = null!;
        private readonly TextBlock _stats = null!;
        private readonly TextBlock _noSensor = null!;
        private readonly Grid _sceneView = null!;

        public SensorPanelView(Brush text, Grid views, Grid mainArea)
        {
            // панель «Сцена сенсора» (S16): Front слева, Top справа, статистика снизу, текст без сессии
            _front = new SceneCanvas(false, "вид спереди (x, y)");
            _top = new SceneCanvas(true, "вид сверху (x, z)");
            _stats = new TextBlock
            {
                Foreground = text,
                Background = new SolidColorBrush(Color.FromRgb(0x1b, 0x1c, 0x22)),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 15,
                FontWeight = FontWeights.Normal,
                LineHeight = 24,
                LineStackingStrategy = LineStackingStrategy.BlockLineHeight,
                Padding = new Thickness(14, 10, 14, 12),
                Margin = new Thickness(10, 0, 10, 10),
            };
            _noSensor = new TextBlock
            {
                Foreground = text,
                FontSize = 22,
                Text = "сенсор не запущен",
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false,
            };
            _sceneView = new Grid { Visibility = Visibility.Collapsed };
            BuildPanel(views, mainArea);
        }

        /// <summary>Сетка панели «Сцена сенсора» — элемент mainArea.</summary>
        public Grid SceneView => _sceneView;
        public SceneCanvas SceneFront => _front;
        public SceneCanvas SceneTop => _top;
        public TextBlock SceneStats => _stats;
        public TextBlock SceneNoSensor => _noSensor;

        // Код построения перенесён из конструктора окна слово в слово: две колонки
        // на канвасы, авто-строка статистики снизу, оверлей без сенсора поверх и
        // добавление views в mainArea.
        private void BuildPanel(Grid views, Grid mainArea)
        {
            _sceneView.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _sceneView.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _sceneView.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _sceneView.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetColumn(_front, 0);
            Grid.SetRow(_front, 0);
            Grid.SetColumn(_top, 1);
            Grid.SetRow(_top, 0);
            Grid.SetColumnSpan(_stats, 2);
            Grid.SetRow(_stats, 1);
            Grid.SetColumnSpan(_noSensor, 2);
            Grid.SetRow(_noSensor, 0);
            _sceneView.Children.Add(_front);
            _sceneView.Children.Add(_top);
            _sceneView.Children.Add(_stats);
            _sceneView.Children.Add(_noSensor);

            mainArea.Children.Add(views);
        }
    }
}

// T111f8pg1: макет быстрой проверки сцены — подвид PreGameChrome: построение перенесено
// из конструктора класса слово в слово (строки и колонки экрана, настройка макета, точка,
// кольцо удержания и его контур, рамка, посадка рамки в хост и хоста в экран). Уже
// существующие элементы (sceneCheckScreen, sceneCheckView, sceneCheckRing,
// sceneCheckViewHost) приходят параметрами; подписка sceneCheckViewHost.SizeChanged
// остаётся в классе. Спека: specs/player/trial-scene.md (S114, T109s; сетка жестов T109t4).

using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace PlayerTrial
{
    /// <summary>
    /// Макет быстрой проверки сцены (S114, T109s) — подвид PreGameChrome (T111f8pg1):
    /// экран строит строки и колонки, макет 16:9 с точкой и кольцом удержания и рамку;
    /// окно держит переходники с прежними именами, типами и доступностью.
    /// </summary>
    internal sealed class SceneCheckMockView
    {
        /// <summary>Подсвеченная точка на макете экрана: круг 24 пикселя акцентного цвета (S114).</summary>
        private readonly Ellipse _point = new Ellipse();

        /// <summary>Кольцо заполнения удержания вокруг подсвеченной точки проверки (S114, T110s3):
        /// контур будущего кольца (наружный диаметр вдвое больше кружка, 48 пикселей), как на
        /// шаге показов полной настройки (T110s2).</summary>
        private readonly Ellipse _ringTrack = new Ellipse
        {
            Width = 48,
            Height = 48,
            StrokeThickness = 6,
            Visibility = Visibility.Hidden,
        };

        /// <summary>Рамка макета проверки: акцентная линия 2 пикселя, чтобы макет читался на
        /// тёмном фоне (T109t4); строится в конструкторе.</summary>
        private Border _frame = null!;

        /// <summary>Построение макета проверки: sceneCheckScreen — экран, sceneCheckView —
        /// макет (поле окна, приходит параметром), sceneCheckRing — кольцо удержания,
        /// sceneCheckViewHost — хост макета; код перенесён слово в слово, порядок тот же.</summary>
        public SceneCheckMockView(Grid sceneCheckScreen, Canvas sceneCheckView, Path sceneCheckRing, Grid sceneCheckViewHost)
        {
            // экран быстрой проверки сцены (specs/player/trial-scene.md, S114, T109s; сетка
            // жестов T109t4): макет телевизора 16:9 занимает колонки 1-4 от ряда 1 до ряда 2
            // (наибольший прямоугольник 16:9 области), рамка акцентная 2 пикселя; тексты
            // колонки 5 ряда 1 и «Позже» колонки 5 ряда 2 строит RebuildSceneCheck
            sceneCheckScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(25, GridUnitType.Star) });
            sceneCheckScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(10, GridUnitType.Star) });
            sceneCheckScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(25, GridUnitType.Star) });
            for (var i = 0; i < 5; i++)
            {
                sceneCheckScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                if (i < 4)
                {
                    sceneCheckScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0) });
                }
            }

            sceneCheckView.Background = GameStyle.Solid(GameStyle.TrackColor);
            _point.Width = 24; // круг 24 пикселя акцентного цвета (S114)
            _point.Height = 24;
            _point.Fill = GameStyle.Solid(GameStyle.AccentColor);
            _ringTrack.Stroke = GameStyle.Solid(GameStyle.PanelBorder); // кольцо удержания (T110s3)
            sceneCheckRing.Stroke = GameStyle.Solid(GameStyle.AccentColor);
            _ringTrack.Visibility = Visibility.Visible; // пустое кольцо — контур вокруг точки
            sceneCheckView.Children.Add(_ringTrack);
            sceneCheckView.Children.Add(sceneCheckRing);
            sceneCheckView.Children.Add(_point);
            _frame = new Border
            {
                BorderBrush = GameStyle.Solid(GameStyle.AccentColor),
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(4),
                Child = sceneCheckView,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            sceneCheckViewHost.Children.Add(_frame);
            sceneCheckScreen.Children.Add(sceneCheckViewHost);
        }

        /// <summary>Рамка макета проверки (T109t4).</summary>
        public Border Frame => _frame;

        /// <summary>Подсвеченная точка на макете экрана (S114).</summary>
        public Ellipse Point => _point;

        /// <summary>Кольцо заполнения удержания вокруг точки проверки (S114, T110s3): контур.</summary>
        public Ellipse RingTrack => _ringTrack;
    }
}

// T111f8vw2: игровой экран вдвоём (trial-duel, S4, T107e) — подвид окна: сетка трёх
// колонок duoViews с зонами игроков слева и справа, в центре панели видео/сцены,
// поверх — разделители. Построение перенесено из конструктора MainWindow слово в
// слово; окно держит переходники с прежними именами членов.
// Спека: specs/player/trial.md (раздел «Игровой экран вдвоём»), trial-duel.md.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using DanceLab.View;

namespace PlayerTrial
{
    /// <summary>
    /// Игровой экран вдвоём (trial-duel, S4, T107e) — подвид окна (T111f8vw2):
    /// построение сетки duoViews, зон игроков и разделителей у подвида.
    /// </summary>
    internal sealed class DuoScreenView
    {
        /// <summary>Сетка трёх колонок игрового экрана вдвоём (trial-duel, S4, T107e): зоны
        /// игроков по DuoLayout.Layout с разделителями, в центре — панели видео/сцены;
        /// вместо views при DuoAttemptOn, размеры пересчитываются на каждом тике.</summary>
        private readonly Grid _duoViews = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Зоны игроков (trial-duel, S5, T107e): строка «имя NN%» и холст с бледным
        /// эталоном и призраком игрока; панель заполняет свою колонку целиком (ширины колонок
        /// равны точно), поле 2 пикселя у разделителя несёт холст.</summary>
        private readonly Grid _leftZone = new Grid();
        private readonly Grid _rightZone = new Grid();
        private readonly GhostCanvas _ghostLeft = new GhostCanvas();
        private readonly GhostCanvas _ghostRight = new GhostCanvas();

        /// <summary>Разделители трёх частей (trial-duel, S4, T107e): линии по 2 пикселя
        /// цветом линий игрового оформления, позиции — LeftDividerX и RightDividerX DuoLayout.</summary>
        private readonly Canvas _dividerLayer = new Canvas { IsHitTestVisible = false };
        private readonly Rectangle _leftDivider = new Rectangle
        {
            Width = DuoLayout.DividerPx,
            Fill = GameStyle.Solid(GameStyle.PanelBorder),
        };
        private readonly Rectangle _rightDivider = new Rectangle
        {
            Width = DuoLayout.DividerPx,
            Fill = GameStyle.Solid(GameStyle.PanelBorder),
        };

        public DuoScreenView(Grid views, Grid mainArea, Grid duoCenter, GameChrome game)
        {
            // игровой экран вдвоём (trial-duel, S4, T107e): три колонки DuoLayout вместо views,
            // зоны игроков слева и справа, в центре панели видео/сцены, поверх — разделители
            _duoViews.Margin = views.Margin;
            mainArea.Children.Add(_duoViews);
            _duoViews.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _duoViews.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _duoViews.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _leftZone.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            _leftZone.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            Grid.SetRow(game.ZoneScoreElement(0), 0);
            _leftZone.Children.Add(game.ZoneScoreElement(0));
            _ghostLeft.ShowLabels = false;
            _ghostLeft.ShowFloor = false; // сетка пола, подписи и стрелка направления в зонах не рисуются
            _ghostLeft.ShowDirectionArrow = false;
            _ghostLeft.ReferenceOpacity = 0.35; // бледный призрак эталона (trial-duel, S5)
            _ghostLeft.UserAtReferenceRoot = true; // призрак игрока у корня эталона: ось середины зоны — корень эталона (T110k, S123)
            Grid.SetRow(_ghostLeft, 1);
            _ghostLeft.Margin = new Thickness(0, 0, DuoLayout.DividerPx, 0); // контент не рисуется в полосе разделителя
            _leftZone.Children.Add(_ghostLeft);
            Grid.SetRow(game.ZoneHintElement(0), 1); // подсказка «игрока не видно» поверх холста зоны (S8, T107f)
            _leftZone.Children.Add(game.ZoneHintElement(0));
            Grid.SetColumn(_leftZone, 0);
            _duoViews.Children.Add(_leftZone);
            Grid.SetColumn(duoCenter, 1);
            _duoViews.Children.Add(duoCenter);
            _rightZone.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            _rightZone.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            Grid.SetRow(game.ZoneScoreElement(1), 0);
            _rightZone.Children.Add(game.ZoneScoreElement(1));
            _ghostRight.ShowLabels = false;
            _ghostRight.ShowFloor = false;
            _ghostRight.ShowDirectionArrow = false;
            _ghostRight.ReferenceOpacity = 0.35;
            _ghostRight.UserAtReferenceRoot = true; // как у левой зоны (T110k, S123)
            Grid.SetRow(_ghostRight, 1);
            _ghostRight.Margin = new Thickness(DuoLayout.DividerPx, 0, 0, 0);
            _rightZone.Children.Add(_ghostRight);
            Grid.SetRow(game.ZoneHintElement(1), 1);
            _rightZone.Children.Add(game.ZoneHintElement(1));
            Grid.SetColumn(_rightZone, 2);
            _duoViews.Children.Add(_rightZone);
            Grid.SetColumnSpan(_dividerLayer, 3);
            _dividerLayer.Children.Add(_leftDivider);
            _dividerLayer.Children.Add(_rightDivider);
            _duoViews.Children.Add(_dividerLayer);
        }

        /// <summary>Сетка трёх колонок — живёт в mainArea вместо views при игре вдвоём.</summary>
        public Grid DuoViews => _duoViews;

        /// <summary>Зона левого игрока: строка счёта и холст призрака.</summary>
        public Grid LeftZone => _leftZone;

        /// <summary>Зона правого игрока.</summary>
        public Grid RightZone => _rightZone;

        /// <summary>Призрак зоны левого игрока — читают карточка записи и тик игры вдвоём.</summary>
        public GhostCanvas ZoneGhostLeft => _ghostLeft;

        /// <summary>Призрак зоны правого игрока.</summary>
        public GhostCanvas ZoneGhostRight => _ghostRight;

        /// <summary>Слой разделителей поверх трёх колонок.</summary>
        public Canvas DividerLayer => _dividerLayer;

        /// <summary>Левый разделитель, позицию ведёт DuoLayout на тике.</summary>
        public Rectangle LeftDivider => _leftDivider;

        /// <summary>Правый разделитель.</summary>
        public Rectangle RightDivider => _rightDivider;
    }
}

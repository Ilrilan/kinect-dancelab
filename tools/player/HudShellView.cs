// T111f8vw2: игровое оформление (S52) — подвид окна: полосы HUD над и под сценой,
// корень игрового экрана (playRoot) и обёртка игровой площади (T109lf). Построение
// перенесено из конструктора MainWindow слово в слово; лямбда, читающая метод окна
// ApplyPlayArea, приходит делегатом (образец: CountdownView, T111f8sl24).
// Спека: specs/player/player.md (раздел «Игровой экран (S50-S57)»), layout-gesture.md.

using System;
using System.Windows;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>
    /// Игровое оформление (S52) — подвид окна (T111f8vw2): корень игрового экрана,
    /// обёртка игровой площади и сборка ступеней окна; размеры меряет shell.
    /// T112s-c8a: владелец PlayArea и PlayAreaHost, реализует IPlayAreaView.
    /// </summary>
    internal sealed class HudShellView : IPlayAreaView
    {
        /// <summary>Обёртка игровой площади (T109lf, «Считалка» specs/player/layout-gesture.md):
        /// контейнер площади внутри окна; Content окна. Shell лежит в ней.</summary>
        private readonly Grid _playAreaHost = new Grid();

        /// <summary>Игровая площадь: отношение сторон не уже 1,65 к 1 (T109lf). Окно уже —
        /// площадь ниже, по центру по вертикали, сверху и снизу полосы цвета фона окна.</summary>
        private readonly Grid _playArea = new Grid();

        /// <summary>Игровой экран — прежний корень окна (S50-S57); скрыт, пока открыты экраны до трека.</summary>
        private readonly DockPanel _playRoot = new DockPanel();

        public HudShellView(GameChrome game, Grid mainArea, Grid shell, FrameworkElement preGameRoot,
            UIElement gestureOverlayRoot, StackPanel bars, Action playAreaChanged)
        {
            // игровое оформление (S52): полосы HUD над и под сценой, в отладке скрыты
            DockPanel.SetDock(bars, Dock.Top);
            _playRoot.Children.Add(bars);
            DockPanel.SetDock(game.Top, Dock.Top);
            game.Top.Visibility = Visibility.Collapsed;
            _playRoot.Children.Add(game.Top);
            DockPanel.SetDock(game.Bottom, Dock.Bottom);
            game.Bottom.Visibility = Visibility.Collapsed;
            _playRoot.Children.Add(game.Bottom);
            _playRoot.Children.Add(mainArea);

            // ступени окна (specs/player/pre-game.md, S69, T68): игровой экран или экраны до трека
            shell.Children.Add(_playRoot);
            preGameRoot.Visibility = Visibility.Collapsed;
            shell.Children.Add(preGameRoot);
            shell.Children.Add(gestureOverlayRoot); // слой жестов поверх обеих ступеней (S74, T76)
            // обёртка игровой площади (T109lf, «Считалка» specs/player/layout-gesture.md):
            // содержимое окна лежит в контейнере площади, отношение сторон не уже 1,65 к 1; на
            // узком окне площадь по центру по вертикали, сверху и снизу полосы цвета фона окна.
            // Все расчёты размеров меряют shell, то есть площадь: UpdateGridMetrics, слой жестов
            // (курсор, зоны целей, проверка «помещается в сетку»), SetWindowSize меню паузы
            _playArea.VerticalAlignment = VerticalAlignment.Top; // сдвиг сверху, полосы поровну
            _playAreaHost.Children.Add(_playArea);
            _playArea.Children.Add(shell);
            _playAreaHost.SizeChanged += (s, e) => playAreaChanged();
            // размеры меню паузы от площади (S148, T109m5): оверлей между полосами HUD площади по
            // высоте не равен — размеры передаются так же, как PreGameChrome.UpdateGridMetrics
            shell.SizeChanged += (s, e) => game.SetWindowSize(shell.ActualWidth, shell.ActualHeight);
        }

        /// <summary>Обёртка игровой площади — Content окна.</summary>
        public Grid PlayAreaHost => _playAreaHost;

        /// <summary>Игровая площадь — контейнер с отношением сторон (T109lf).</summary>
        public Grid PlayArea => _playArea;

        /// <summary>Игровой экран — прежний корень окна; читают вход логина и Regression (К16-d).</summary>
        public DockPanel PlayRoot => _playRoot;

        // --- IPlayAreaView (T112s-c8a): владелец PlayArea и PlayAreaHost — shell; размеры
        // обёртки читает и площадку задаёт оформление окна настроек (SettingsWindowChrome),
        // тела — прежние явные реализации окна слово в слово. ---
        /// <summary>Размеры обёртки игровой площади: ширина.</summary>
        public double PlayAreaHostWidth => _playAreaHost.ActualWidth;

        /// <summary>Размеры обёртки игровой площади: высота.</summary>
        public double PlayAreaHostHeight => _playAreaHost.ActualHeight;

        /// <summary>Задать игровую площадку: ширина, высота и отступы (лево, верх, право, низ).</summary>
        public void SetPlayAreaSize(double width, double height, double left, double top, double right, double bottom)
        {
            _playArea.Width = width;
            _playArea.Height = height;
            _playArea.Margin = new Thickness(left, top, right, bottom);
        }
    }
}

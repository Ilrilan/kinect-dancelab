// T111f8vw2: безоконные проверки подвида игрового оформления (S52): панели отладки и
// полосы HUD над и под сценой пришиты к корню игрового экрана (панели скрыты в отладке),
// shell держит ступени окна (игровой экран, экраны до трека, слой жестов), обёртка
// игровой площади поднимает shell и передаёт изменение размера делегату окна.
// Поток STA (StaRunner), окно не создаётся — как в PausePillViewTests.

using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид игрового оформления (T111f8vw2): сборка корня, ступеней и обёртки.</summary>
    public class HudShellViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся;
        /// панели отладки, полосы HUD, основная площадь, shell и ступени до трека приходят
        /// параметрами.</summary>
        private static void Run(Action<HudShellView, GameChrome, Grid, Grid, FrameworkElement, StackPanel> body)
        {
            StaRunner.Run(() =>
            {
                var game = new GameChrome();
                var mainArea = new Grid();
                var shell = new Grid();
                var preGameRoot = new Grid { Visibility = Visibility.Visible };
                var gestureRoot = new Canvas();
                var bars = new StackPanel();
                var hud = new HudShellView(game, mainArea, shell, preGameRoot, gestureRoot, bars, () => { });
                body(hud, game, mainArea, shell, preGameRoot, bars);
            });
        }

        /// <summary>(а) Порядок слоёв корня прежний (S52): панели отладки сверху, затем
        /// скрытые полосы HUD (верх и низ), затем основная площадь.</summary>
        [Fact]
        public void Build_DocksBarsHudAndMainAreaIntoPlayRoot()
        {
            Run((hud, game, mainArea, shell, preGameRoot, bars) =>
            {
                Assert.Equal(4, hud.PlayRoot.Children.Count);
                Assert.Same(bars, hud.PlayRoot.Children[0]);
                Assert.Equal(Dock.Top, DockPanel.GetDock(bars));
                Assert.Equal(Dock.Top, DockPanel.GetDock(game.Top));
                Assert.Equal(Visibility.Collapsed, game.Top.Visibility);
                Assert.Equal(Dock.Bottom, DockPanel.GetDock(game.Bottom));
                Assert.Equal(Visibility.Collapsed, game.Bottom.Visibility);
                Assert.Same(game.Top, hud.PlayRoot.Children[1]);
                Assert.Same(game.Bottom, hud.PlayRoot.Children[2]);
                Assert.Same(mainArea, hud.PlayRoot.Children[3]);
            });
        }

        /// <summary>(б) Ступени окна (S69, T68): корень игры, затем скрытый корень экранов
        /// до трека, затем слой жестов поверх обеих ступеней (S74, T76).</summary>
        [Fact]
        public void Build_AssemblesShellSteps()
        {
            Run((hud, game, mainArea, shell, preGameRoot, bars) =>
            {
                Assert.Equal(3, shell.Children.Count);
                Assert.Same(hud.PlayRoot, shell.Children[0]);
                Assert.Same(preGameRoot, shell.Children[1]);
                Assert.Equal(Visibility.Collapsed, preGameRoot.Visibility);
                Assert.IsType<Canvas>(shell.Children[2]);
            });
        }

        /// <summary>(в) Обёртка игровой площади (T109lf): площадь в обёртке с выравниванием
        /// сверху, shell в площади, Content окна берёт обёртку.</summary>
        [Fact]
        public void Build_WrapsPlayAreaAroundShell()
        {
            Run((hud, game, mainArea, shell, preGameRoot, bars) =>
            {
                Assert.Single(hud.PlayAreaHost.Children);
                Assert.Same(hud.PlayArea, hud.PlayAreaHost.Children[0]);
                Assert.Equal(VerticalAlignment.Top, hud.PlayArea.VerticalAlignment);
                Assert.Same(shell, hud.PlayArea.Children[0]);
            });
        }

        /// <summary>(г) Изменение размера обёртки доходит до делегата окна
        /// (ApplyPlayArea читает площадь, T109lf): событие поднимается на обёртке.</summary>
        [Fact]
        public void PlayAreaHostSizeChanged_CallsWindowDelegate()
        {
            int calls = 0;
            StaRunner.Run(() =>
            {
                var game = new GameChrome();
                var hud = new HudShellView(game, new Grid(), new Grid(),
                    new Grid(), new Canvas(), new StackPanel(), () => calls++);
                // SizeChangedEventArgs без окна не собрать раскладкой: конструктор внутренний
                // и берёт SizeChangedInfo, событие поднимаем на обёртке через RaiseEvent.
                var info = new SizeChangedInfo(hud.PlayAreaHost, new Size(0, 0), true, true);
                var ctor = typeof(SizeChangedEventArgs).GetConstructor(
                    BindingFlags.Instance | BindingFlags.NonPublic, null,
                    new[] { typeof(UIElement), typeof(SizeChangedInfo) }, null);
                var args = (SizeChangedEventArgs)ctor!.Invoke(new object[] { hud.PlayAreaHost, info });
                args.RoutedEvent = FrameworkElement.SizeChangedEvent;
                hud.PlayAreaHost.RaiseEvent(args);
            });
            Assert.Equal(1, calls);
        }
    }
}

using System.Windows;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка полосы удержания начальной позы (S104, specs/player/trial-dance-flow.md,
    /// T110v): GameChrome строится в потоке STA без создания окна, как в StopPoseIndicatorTests.
    /// Элемент, скрытый окном (экран ожидания свёрнут), показывается тестом через ShowStartGate,
    /// размеры измеряются Measure/Arrange. Проверки по брифу T110v:
    /// - высота полосы 0,012 игровой площади (SetWindowSize 1000x500 — 6 px);
    /// - SetStartGateProgress(0.5) — заполнение ровно половины полосы;
    /// - SetStartGateProgress(0) — пустая полоса, заполнения не видно;
    /// - доля ограничена от 0 до 1;
    /// - ShowStartGate(false) прячет полосу вместе с экраном ожидания; до открытия ожидания
    ///   полоса скрыта.
    /// </summary>
    public class StartGateProgressTests
    {
        [Fact]
        public void StartGateProgress_FractionAndSizes()
        {
            StaRunner.Run(() =>
            {
                var game = new GameChrome();
                game.SetWindowSize(1000, 500); // размеры для UpdateStartGateLayout

                // до открытия ожидания полоса скрыта вместе с экраном
                Assert.Equal(Visibility.Collapsed, game.StartGateRoot.Visibility);
                game.ShowStartGate(true);
                Assert.Equal(Visibility.Visible, game.StartGateRoot.Visibility);

                // высота полосы 0,012 игровой площади
                var root = game.StartGateProgressRoot;
                Assert.Equal(6.0, root.Height, 5);

                // половина заполнения: доля 0,5, при раскладке на 400 px заполнение 200 px
                game.SetStartGateProgress(0.5);
                Assert.Equal(0.5, game.StartGateProgressFraction, 5);
                root.Measure(new Size(400, 20));
                root.Arrange(new Rect(0, 0, 400, 20));
                Assert.Equal(200.0, game.StartGateProgressFill.ActualWidth, 1);

                // пустая полоса: доля 0, заполнения не видно
                game.SetStartGateProgress(0.0);
                Assert.Equal(0.0, game.StartGateProgressFraction, 5);
                root.Measure(new Size(400, 20));
                root.Arrange(new Rect(0, 0, 400, 20));
                Assert.True(game.StartGateProgressFill.ActualWidth < 0.01,
                    "заполнение=" + game.StartGateProgressFill.ActualWidth.ToString("0.000"));

                // доля ограничена от 0 до 1
                game.SetStartGateProgress(1.5);
                Assert.Equal(1.0, game.StartGateProgressFraction, 5);
                game.SetStartGateProgress(-0.2);
                Assert.Equal(0.0, game.StartGateProgressFraction, 5);

                // выход из ожидания прячет полосу вместе с экраном (S104)
                game.SetStartGateProgress(0.8);
                game.ShowStartGate(false);
                Assert.Equal(Visibility.Collapsed, game.StartGateRoot.Visibility);
            });
        }
    }
}

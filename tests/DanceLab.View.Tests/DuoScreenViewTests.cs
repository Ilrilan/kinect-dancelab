// T111f8vw2: безоконные проверки подвида игрового экрана вдвоём (trial-duel, S4, T107e):
// построение даёт скрытую сетку трёх колонок в mainArea с зонами игроков по краям,
// панелью видео/сцены в центре и слоем разделителей поверх трёх колонок.
// Поток STA (StaRunner), окно не создаётся — как в PausePillViewTests.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.View;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид игрового экрана вдвоём (T111f8vw2): построение и раскладка.</summary>
    public class DuoScreenViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся;
        /// родитель, центральная колонка и элементы зон приходят параметрами.</summary>
        private static void Run(Action<DuoScreenView, Grid, Grid, GameChrome> body)
        {
            StaRunner.Run(() =>
            {
                var views = new Grid { Margin = new Thickness(16, 8, 16, 8) };
                var mainArea = new Grid();
                var duoCenter = new Grid();
                var game = new GameChrome();
                var duo = new DuoScreenView(views, mainArea, duoCenter, game);
                body(duo, mainArea, duoCenter, game);
            });
        }

        /// <summary>(а) Построение: сетка скрыта, лежит в mainArea, три равные колонки,
        /// поле наследует Margin views, центральная колонка — duoCenter (S4, T107e).</summary>
        [Fact]
        public void Build_GivesCollapsedThreeColumnGridInMainArea()
        {
            Run((duo, mainArea, duoCenter, game) =>
            {
                Assert.Equal(Visibility.Collapsed, duo.DuoViews.Visibility);
                Assert.Same(mainArea, duo.DuoViews.Parent);
                Assert.Equal(3, duo.DuoViews.ColumnDefinitions.Count);
                Assert.Equal(new Thickness(16, 8, 16, 8), duo.DuoViews.Margin);
                Assert.Same(duoCenter, duo.DuoViews.Children[1]);
                Assert.Equal(1, Grid.GetColumn(duoCenter));
            });
        }

        /// <summary>(б) Левая зона: колонка 0, две строки (счёт, холст), бледный призрак
        /// с осью у корня эталона в строке 1 с полем от разделителя (S5, T110k).</summary>
        [Fact]
        public void Build_PlacesLeftZoneWithConfiguredGhost()
        {
            Run((duo, mainArea, duoCenter, game) =>
            {
                Assert.Same(duo.DuoViews.Children[0], duo.LeftZone);
                Assert.Equal(0, Grid.GetColumn(duo.LeftZone));
                Assert.Equal(2, duo.LeftZone.RowDefinitions.Count);
                Assert.Equal(3, duo.LeftZone.Children.Count);
                Assert.Equal(1, Grid.GetRow(duo.ZoneGhostLeft));
                Assert.False(duo.ZoneGhostLeft.ShowLabels);
                Assert.False(duo.ZoneGhostLeft.ShowFloor);
                Assert.False(duo.ZoneGhostLeft.ShowDirectionArrow);
                Assert.Equal(0.35, duo.ZoneGhostLeft.ReferenceOpacity);
                Assert.True(duo.ZoneGhostLeft.UserAtReferenceRoot);
                Assert.Equal(DuoLayout.DividerPx, duo.ZoneGhostLeft.Margin.Right);
            });
        }

        /// <summary>(в) Правая зона зеркальна левой: колонка 2, призрак с той же настройкой,
        /// поле у разделителя слева, свои элементы счёта и подсказки.</summary>
        [Fact]
        public void Build_PlacesRightZoneMirrorOfLeft()
        {
            Run((duo, mainArea, duoCenter, game) =>
            {
                Assert.Equal(2, Grid.GetColumn(duo.RightZone));
                Assert.Equal(1, Grid.GetRow(duo.ZoneGhostRight));
                Assert.True(duo.ZoneGhostRight.UserAtReferenceRoot);
                Assert.Equal(0.35, duo.ZoneGhostRight.ReferenceOpacity);
                Assert.Equal(DuoLayout.DividerPx, duo.ZoneGhostRight.Margin.Left);
                Assert.NotSame(duo.ZoneGhostLeft, duo.ZoneGhostRight);
                Assert.Equal(3, duo.RightZone.Children.Count);
            });
        }

        /// <summary>(г) Разделители: слой растянут на три колонки, клики сквозь него,
        /// обе линии по 2 пикселя цветом линий игрового оформления (S4).</summary>
        [Fact]
        public void Build_PutsDividerLayerOverThreeColumns()
        {
            Run((duo, mainArea, duoCenter, game) =>
            {
                Assert.Equal(3, Grid.GetColumnSpan(duo.DividerLayer));
                Assert.False(duo.DividerLayer.IsHitTestVisible);
                Assert.Equal(2, duo.DividerLayer.Children.Count);
                Assert.Equal(DuoLayout.DividerPx, duo.LeftDivider.Width);
                Assert.Equal(DuoLayout.DividerPx, duo.RightDivider.Width);
                Assert.Equal(GameStyle.PanelBorder, ((SolidColorBrush)duo.LeftDivider.Fill).Color);
                Assert.Equal(GameStyle.PanelBorder, ((SolidColorBrush)duo.RightDivider.Fill).Color);
            });
        }
    }
}

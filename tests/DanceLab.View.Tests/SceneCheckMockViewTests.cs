// T111f8pg1: безоконные проверки подвида макета быстрой проверки сцены
// (specs/player/trial-scene.md, S114, T109s; сетка жестов T109t4): экран получает три строки
// и девять колонок, у макета три ребёнка в порядке кольцо-контур, кольцо, точка; рамка несёт
// макет и сидит в хосте. Поток STA (StaRunner), окно не создаётся — как в PausePillViewTests.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид макета быстрой проверки сцены (T111f8pg1): построение и посадка.</summary>
    public class SceneCheckMockViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся;
        // экран, макет, кольцо и хост приходят параметрами, как от класса.</summary>
        private static void Run(Action<SceneCheckMockView, Grid, Canvas, Path, Grid> body)
        {
            StaRunner.Run(() =>
            {
                var screen = new Grid();
                var mock = new Canvas();
                var ring = new Path();
                var host = new Grid();
                var view = new SceneCheckMockView(screen, mock, ring, host);
                body(view, screen, mock, ring, host);
            });
        }

        /// <summary>(а) Экран получил три строки (25/10/25 звёздных) и девять колонок
        /// (пять звёздных по единице и четыре нулевых), хост макета посажен в экран (T109t4).</summary>
        [Fact]
        public void Build_ScreenGetsThreeRowsNineColumnsAndHostInScreen()
        {
            Run((view, screen, mock, ring, host) =>
            {
                Assert.Equal(3, screen.RowDefinitions.Count);
                Assert.Equal(25, screen.RowDefinitions[0].Height.Value);
                Assert.Equal(10, screen.RowDefinitions[1].Height.Value);
                Assert.Equal(25, screen.RowDefinitions[2].Height.Value);
                Assert.Equal(9, screen.ColumnDefinitions.Count);
                for (var i = 0; i < 9; i++)
                {
                    var star = i % 2 == 0; // пять звёздных на чётных позициях, четыре нулевых между ними (T109t4)
                    Assert.Equal(star ? 1 : 0, screen.ColumnDefinitions[i].Width.Value);
                    Assert.Equal(star ? GridUnitType.Star : GridUnitType.Pixel, screen.ColumnDefinitions[i].Width.GridUnitType);
                }
                Assert.Single(screen.Children);
                Assert.Same(host, screen.Children[0]);
            });
        }

        /// <summary>(б) У макета три ребёнка в порядке кольцо-контур, кольцо, точка; контур
        /// кольца видим (S114, T110s3).</summary>
        [Fact]
        public void Build_MockChildrenOrderRingTrackRingPoint()
        {
            Run((view, screen, mock, ring, host) =>
            {
                Assert.Equal(3, mock.Children.Count);
                Assert.Same(view.RingTrack, mock.Children[0]);
                Assert.Same(ring, mock.Children[1]);
                Assert.Same(view.Point, mock.Children[2]);
                Assert.Equal(Visibility.Visible, view.RingTrack.Visibility);
            });
        }

        /// <summary>(в) Рамка несёт макет и сидит в хосте, акцентная линия 2 пикселя (T109t4).</summary>
        [Fact]
        public void Build_FrameCarriesMockAndSitsInHost()
        {
            Run((view, screen, mock, ring, host) =>
            {
                Assert.Same(mock, view.Frame.Child);
                Assert.Single(host.Children);
                Assert.Same(view.Frame, host.Children[0]);
                Assert.Equal(new Thickness(2), view.Frame.BorderThickness);
                Assert.Equal(new CornerRadius(4), view.Frame.CornerRadius);
            });
        }

        /// <summary>(г) Точка 24 пикселя, контур кольца 48 пикселей с толщиной 6 (S114, T110s3).</summary>
        [Fact]
        public void Build_PointAndRingTrackSizes()
        {
            Run((view, screen, mock, ring, host) =>
            {
                Assert.Equal(24, view.Point.Width);
                Assert.Equal(24, view.Point.Height);
                Assert.Equal(48, view.RingTrack.Width);
                Assert.Equal(48, view.RingTrack.Height);
                Assert.Equal(6, view.RingTrack.StrokeThickness);
            });
        }
    }
}

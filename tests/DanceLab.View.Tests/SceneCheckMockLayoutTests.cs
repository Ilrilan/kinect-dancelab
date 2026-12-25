// SceneCheckMockLayoutTests: разметка макета быстрой проверки (T111f8sl31): отступ точки
// 12 пикселей, инверсия доли v, без размеров макет не размечается, кольцо при нуле скрыто,
// половина — открытая дуга от верха, полное — замкнутая окружность, рамка 16:9 по хосту,
// хост без размеров рамку не трогает. Без окна, WPF в STA-потоке.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Разметка макета быстрой проверки (S114, T109t4, T110s3; T111f8sl31):
    /// точка, кольцо удержания и рамка 16:9 считаются от размеров макета и хоста.</summary>
    public class SceneCheckMockLayoutTests
    {
        /// <summary>Точка прижимается к краям с отступом 12 пикселей: u=0, v=1 — верхний
        /// левый угол малого макета; трек кольца центрируется на точке.</summary>
        [Fact]
        public void ApplyPoint_SmallMock_ClampsToTwelvePxMargin()
        {
            StaRunner.Run(() =>
            {
                var t = NewLayout(40, 40);
                t.Layout.ApplyPoint(0.0, 1.0, 0.0);
                Assert.Equal(0.0, Canvas.GetLeft(t.Point));
                Assert.Equal(0.0, Canvas.GetTop(t.Point));
                Assert.Equal(-12.0, Canvas.GetLeft(t.RingTrack));
                Assert.Equal(-12.0, Canvas.GetTop(t.RingTrack));
            });
        }

        /// <summary>Доля v отсчитывается от низа: u=0.25, v=0.25 на макете 100x200 —
        /// точка в (25, 150), с отступом на радиус круга.</summary>
        [Fact]
        public void ApplyPoint_ShareFromBottom_PlacesPointInverted()
        {
            StaRunner.Run(() =>
            {
                var t = NewLayout(100, 200);
                t.Layout.ApplyPoint(0.25, 0.25, 0.5);
                Assert.Equal(13.0, Canvas.GetLeft(t.Point));
                Assert.Equal(138.0, Canvas.GetTop(t.Point));
            });
        }

        /// <summary>Макет без размеров — позиция точки не ставится (пересчитает размер).</summary>
        [Fact]
        public void ApplyPoint_UnsizedMock_LeavesPointUnplaced()
        {
            StaRunner.Run(() =>
            {
                var t = NewLayout(double.NaN, double.NaN);
                t.Layout.ApplyPoint(0.5, 0.5, 0.5);
                Assert.True(double.IsNaN(Canvas.GetLeft(t.Point)));
                Assert.True(double.IsNaN(Canvas.GetTop(t.Point)));
            });
        }

        /// <summary>Нулевое заполнение — кольцо скрыто.</summary>
        [Fact]
        public void ApplyRing_ZeroProgress_HidesRing()
        {
            StaRunner.Run(() =>
            {
                var t = NewLayout(200, 100);
                t.Layout.ApplyRing(0.5, 0.5, 0.0);
                Assert.Equal(Visibility.Hidden, t.Ring.Visibility);
            });
        }

        /// <summary>Половина заполнения — видимая открытая дуга от верха по часовой:
        /// старт в верхней точке окружности, конец в нижней, большой дуги нет.</summary>
        [Fact]
        public void ApplyRing_HalfProgress_BuildsOpenArcFromTop()
        {
            StaRunner.Run(() =>
            {
                var t = NewLayout(200, 100);
                t.Layout.ApplyRing(0.5, 0.5, 0.5);
                Assert.Equal(Visibility.Visible, t.Ring.Visibility);
                var figure = Assert.IsAssignableFrom<PathGeometry>(t.Ring.Data).Figures[0];
                Assert.False(figure.IsClosed);
                Assert.Equal(new Point(100, 26), figure.StartPoint);
                var arc = Assert.IsAssignableFrom<ArcSegment>(figure.Segments[0]);
                Assert.Equal(new Size(24, 24), arc.Size);
                Assert.False(arc.IsLargeArc);
                Assert.True(Math.Abs(arc.Point.X - 100.0) < 1e-6);
                Assert.True(Math.Abs(arc.Point.Y - 74.0) < 1e-6);
            });
        }

        /// <summary>Полное заполнение — замкнутая окружность с большой дугой.</summary>
        [Fact]
        public void ApplyRing_FullProgress_ClosesCircle()
        {
            StaRunner.Run(() =>
            {
                var t = NewLayout(200, 100);
                t.Layout.ApplyRing(0.5, 0.5, 1.0);
                var figure = Assert.IsAssignableFrom<PathGeometry>(t.Ring.Data).Figures[0];
                Assert.True(figure.IsClosed);
                var arc = Assert.IsAssignableFrom<ArcSegment>(figure.Segments[0]);
                Assert.True(arc.IsLargeArc);
            });
        }

        /// <summary>Рамка занимает наибольший прямоугольник 16:9 области хоста:
        /// хост 16:9 заполняется целиком, хост выше 16:9 ограничен шириной
        /// (800x900 даёт 800x450).</summary>
        [Fact]
        public void ApplyMockSize_TakesLargest16By9OfHost()
        {
            StaRunner.Run(() =>
            {
                var wide = NewLayout(320, 180);
                wide.Host.Measure(new Size(1600, 900));
                wide.Host.Arrange(new Rect(0, 0, 1600, 900));
                wide.Layout.ApplyMockSize(0.5, 0.5, 0.0);
                Assert.Equal(1600.0, wide.Frame.Width);
                Assert.Equal(900.0, wide.Frame.Height);
                var tall = NewLayout(320, 180);
                tall.Host.Measure(new Size(800, 900));
                tall.Host.Arrange(new Rect(0, 0, 800, 900));
                tall.Layout.ApplyMockSize(0.5, 0.5, 0.0);
                Assert.Equal(800.0, tall.Frame.Width);
                Assert.Equal(450.0, tall.Frame.Height);
            });
        }

        /// <summary>Хост без размеров — рамка не трогается, точка не ставится.</summary>
        [Fact]
        public void ApplyMockSize_UnsizedHost_LeavesFrameAndPointUnplaced()
        {
            StaRunner.Run(() =>
            {
                var t = NewLayout(320, 180);
                t.Layout.ApplyMockSize(0.5, 0.5, 0.0);
                Assert.True(double.IsNaN(t.Frame.Width));
                Assert.True(double.IsNaN(Canvas.GetLeft(t.Point)));
            });
        }

        private static (SceneCheckMockLayout Layout, Canvas Mock, Ellipse Point, Ellipse RingTrack, Path Ring, Border Frame, Grid Host) NewLayout(
            double width, double height)
        {
            var mock = new Canvas { Width = width, Height = height };
            var host = new Grid();
            var frame = new Border();
            var point = new Ellipse();
            var ringTrack = new Ellipse { Width = 48, Height = 48 };
            var ring = new Path { StrokeThickness = 6, Visibility = Visibility.Hidden };
            var layout = new SceneCheckMockLayout(mock, host, frame, point, ringTrack, ring);
            return (layout, mock, point, ringTrack, ring, frame, host);
        }
    }
}

using System.Windows;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты построения пола GhostFloorPainter (T111f8ea3): FloorLine кладёт проекцию отрезка
    /// пола с толщиной пера (горизонтальный отрезок — ровно 8 м масштаба и высота пера), отрезок вдоль z
    /// уходит в глубину (перспектива разводит концы по y), DrawFloor записывает сетку и зелёную линию.
    /// DrawingContext создаётся через DrawingVisual.RenderOpen в StaRunner: WPF требует STA, окно не
    /// создаётся и не показывается.
    /// </summary>
    public class GhostFloorPainterTests
    {
        private static readonly GhostSceneView Scene = new GhostSceneView();

        [Fact]
        public void FloorLine_HorizontalSegmentBoundsFollowProjectionAndPen()
        {
            Rect bounds = Rect.Empty;
            double floorY = 0;
            StaRunner.Run(() =>
            {
                var visual = new DrawingVisual();
                using (var dc = visual.RenderOpen())
                {
                    GhostFloorPainter.FloorLine(dc, -4, 0, 4, 0, GhostFloorPainter.FloorPen, 200, 150, 100, Scene);
                }

                bounds = visual.ContentBounds;
                floorY = Scene.Project(0, 0, 0, 200, 150, 100).Y;
            });

            // оба конца на одной глубине (z = 0, f = 1): ровно сегмент 8 м масштаба, высота — перо 2 px
            Assert.Equal(200 - 400, bounds.X, 6);
            Assert.Equal(800, bounds.Width, 6);
            Assert.Equal(floorY - 1, bounds.Y, 6);
            Assert.True(bounds.Height <= 2.01);
        }

        [Fact]
        public void FloorLine_DepthSegmentGetsPerspectiveHeight()
        {
            Rect bounds = Rect.Empty;
            StaRunner.Run(() =>
            {
                var visual = new DrawingVisual();
                using (var dc = visual.RenderOpen())
                {
                    GhostFloorPainter.FloorLine(dc, 0, 0, 0, 2, GhostFloorPainter.FloorPen, 200, 150, 100, Scene);
                }

                bounds = visual.ContentBounds;
            });

            // дальний конец дальше от камеры (f меньше): концы на разных y, ширина — только перо
            Assert.True(bounds.Height > 2.01);
            Assert.True(bounds.Width <= 2.01);
        }

        [Fact]
        public void DrawFloor_RecordsGridAndGreenLine()
        {
            Rect bounds = Rect.Empty;
            StaRunner.Run(() =>
            {
                var visual = new DrawingVisual();
                using (var dc = visual.RenderOpen())
                {
                    GhostFloorPainter.DrawFloor(dc, 400, 300, 200, 150, 100, 0.0, 0, 0, Scene);
                }

                bounds = visual.ContentBounds;
            });

            Assert.False(bounds.IsEmpty);
            Assert.True(bounds.Width > 0);
            Assert.True(bounds.Height > 0);
        }
    }
}

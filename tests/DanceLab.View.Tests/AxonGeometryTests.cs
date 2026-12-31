// T111f8ea4: тесты чистой геометрии фигур аксонометрии AxonGeometry (из SceneCanvas.cs):
// габарит сцены без сетки и подписей, вписывание рисунка в холст, пересечения отрезков.

using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class AxonGeometryTests
    {
        private static AxonShape Line(Point a, Point b, Pen pen)
        {
            return new AxonShape { Kind = AxonShapeKind.Line, A = a, B = b, Pen = pen };
        }

        private static AxonShape Label(double x, double y)
        {
            return new AxonShape { Kind = AxonShapeKind.Label, A = new Point(x, y), B = new Point(x + 30, y + 10) };
        }

        [Fact]
        public void SegmentsIntersect_DetectsCrossing()
        {
            StaRunner.Run(() =>
            {
                Assert.True(AxonGeometry.SegmentsIntersect(new Point(0, 0), new Point(10, 10), new Point(0, 10), new Point(10, 0)));
                Assert.False(AxonGeometry.SegmentsIntersect(new Point(0, 0), new Point(10, 0), new Point(0, 5), new Point(10, 5)));
            });
        }

        [Fact]
        public void SegmentIntersectsRect_EndpointInsideOrCrossing()
        {
            StaRunner.Run(() =>
            {
                var rect = new Rect(0, 0, 10, 10);
                Assert.True(AxonGeometry.SegmentIntersectsRect(new Point(5, 5), new Point(20, 20), rect)); // конец внутри
                Assert.True(AxonGeometry.SegmentIntersectsRect(new Point(-5, 5), new Point(15, 5), rect)); // сквозь сторону
                Assert.False(AxonGeometry.SegmentIntersectsRect(new Point(12, 12), new Point(20, 20), rect)); // мимо
            });
        }

        [Fact]
        public void FigureBounds_ExcludesGridAndLabels()
        {
            StaRunner.Run(() =>
            {
                var gridPen = AxonGeometry.Freeze(new Pen(Brushes.Gray, 1));
                var pen = AxonGeometry.Freeze(new Pen(Brushes.Black, 1));
                var shapes = new List<AxonShape>
                {
                    Label(5, 5),                                        // подпись: в габарит не входит
                    Line(new Point(0, -100), new Point(0, 100), gridPen), // сетка пола: фон
                    Line(new Point(10, 10), new Point(50, 60), pen),
                    new AxonShape { Kind = AxonShapeKind.Ellipse, A = new Point(70, 70), R = 5, Pen = pen },
                };
                var bounds = AxonGeometry.FigureBounds(shapes, gridPen);
                Assert.Equal(new Rect(10, 10, 60, 60), bounds);
            });
        }

        [Fact]
        public void FigureBounds_EmptyWhenNoShapes()
        {
            StaRunner.Run(() =>
            {
                Assert.Equal(Rect.Empty, AxonGeometry.FigureBounds(new List<AxonShape>(), null));
            });
        }

        [Fact]
        public void FitToCanvas_ScalesFigureAroundCenter()
        {
            StaRunner.Run(() =>
            {
                var shapes = new List<AxonShape> { Line(new Point(90, 90), new Point(110, 110), new Pen(Brushes.Black, 1)) };
                AxonGeometry.FitToCanvas(shapes, 200, 200, null); // габарит 20: масштаб 0,9 * 200 / 20 = 9 (T112z-e3-b)
                Assert.Equal(new Point(10, 10), shapes[0].A);
                Assert.Equal(new Point(190, 190), shapes[0].B);
            });
        }

        [Fact]
        public void ScalePoint_ScalesAroundCenter()
        {
            StaRunner.Run(() =>
            {
                Assert.Equal(new Point(80, 120), AxonGeometry.ScalePoint(new Point(90, 110), 100, 100, 2));
            });
        }
    }
}

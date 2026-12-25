// T111f8ea4: тесты раскладки подписей аксонометрии AxonLabelLayout (из SceneCanvas.cs):
// сдвиг подписи от линий рисунка и проверка «подписи вне рисунка» без окна (StaRunner).

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class AxonLabelLayoutTests
    {
        private static FormattedText Text(string s)
        {
            return new FormattedText(s, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 11, Brushes.Gray, 1.0);
        }

        private static AxonShape DrawingLine(Point a, Point b)
        {
            return new AxonShape { Kind = AxonShapeKind.Line, A = a, B = b, Pen = new Pen(Brushes.Black, 1) };
        }

        private static AxonShape LabelShape(string text, Point anchor)
        {
            return new AxonShape { Kind = AxonShapeKind.Label, Text = text, A = anchor };
        }

        [Fact]
        public void ClearOfDrawing_TrueWhenNoLabelsOrSegments()
        {
            StaRunner.Run(() =>
            {
                Assert.True(AxonLabelLayout.ClearOfDrawing(new List<AxonShape>(), null));
            });
        }

        [Fact]
        public void ClearOfDrawing_FalseWhenLabelRectHitsSegment()
        {
            StaRunner.Run(() =>
            {
                var shapes = new List<AxonShape>
                {
                    DrawingLine(new Point(100, 0), new Point(100, 200)),
                    new AxonShape { Kind = AxonShapeKind.Label, Text = "Сенсор", A = new Point(90, 50), B = new Point(110, 70) },
                };
                Assert.False(AxonLabelLayout.ClearOfDrawing(shapes, null));
            });
        }

        [Fact]
        public void ClearOfDrawing_FalseWhenTwoLabelsOverlap()
        {
            StaRunner.Run(() =>
            {
                var shapes = new List<AxonShape>
                {
                    new AxonShape { Kind = AxonShapeKind.Label, Text = "Телевизор 55″", A = new Point(50, 50), B = new Point(150, 70) },
                    new AxonShape { Kind = AxonShapeKind.Label, Text = "Сенсор", A = new Point(100, 60), B = new Point(160, 80) },
                };
                Assert.False(AxonLabelLayout.ClearOfDrawing(shapes, null));
            });
        }

        [Fact]
        public void ClearOfDrawing_TrueWhenLabelsClearOfDrawingAndEachOther()
        {
            StaRunner.Run(() =>
            {
                var shapes = new List<AxonShape>
                {
                    DrawingLine(new Point(100, 0), new Point(100, 200)),
                    new AxonShape { Kind = AxonShapeKind.Label, Text = "Телевизор 55″", A = new Point(150, 50), B = new Point(250, 70) },
                    new AxonShape { Kind = AxonShapeKind.Label, Text = "Сенсор", A = new Point(20, 220), B = new Point(80, 240) },
                };
                Assert.True(AxonLabelLayout.ClearOfDrawing(shapes, null));
            });
        }

        [Fact]
        public void Place_ShiftsLabelOffTheLine()
        {
            StaRunner.Run(() =>
            {
                var shapes = new List<AxonShape>
                {
                    DrawingLine(new Point(100, 0), new Point(100, 200)),
                    LabelShape("Сенсор", new Point(100, 100)),
                };
                AxonLabelLayout.Place(shapes, 400, 300, Text, null);
                var label = shapes[1];
                Assert.True(label.B.X > label.A.X && label.B.Y > label.A.Y); // габарит подписи поставлен
                Assert.True(AxonLabelLayout.ClearOfDrawing(shapes, null)); // подпись вне линии рисунка (T109t5b)
            });
        }
    }
}

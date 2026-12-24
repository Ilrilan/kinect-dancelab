// T111f8sh4: сетки видов (спереди и сверху) и общие помощники рисования (текст, заморозка кистей),
// вынесены из SkeletonCanvas по правилу размеров файлов. Код перенесён слово в слово.

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace SensorView
{
    /// <summary>Сетки видов: спереди (шаг, пол) и сверху (метры, конус поля зрения сенсора).</summary>
    internal static class ViewGridPainter
    {
        private static readonly Pen GridPen = Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0x2c, 0x2e, 0x36)), 1));
        private static readonly Pen FloorPen = Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0x4c, 0xaf, 0x50)), 2));
        private static readonly Pen FovPen = Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0x55, 0x5a, 0x66)), 1) { DashStyle = DashStyles.Dash });

        /// <summary>Общая кисть подписей: используется также заголовком вида в SkeletonCanvas.</summary>
        internal static readonly Brush LabelBrush = Freeze(new SolidColorBrush(Color.FromRgb(0x9a, 0xa0, 0xaa)));

        internal static void DrawFrontGrid(DrawingContext dc, double w, double h, double cx, double cy, double scale, double[]? floor, double pixelsPerDip)
        {
            for (var m = -3; m <= 3; m++)
            {
                var x = cx + (m * scale);
                dc.DrawLine(GridPen, new Point(x, 0), new Point(x, h));
                var y = cy - (m * scale);
                dc.DrawLine(GridPen, new Point(0, y), new Point(w, y));
            }

            dc.DrawEllipse(null, new Pen(LabelBrush, 1), new Point(cx, cy), 5, 5);
            Text(dc, "сенсор (по горизонтали вид центрирован на человеке)", cx + 8, cy - 8, 11, LabelBrush, pixelsPerDip);
            if (floor != null && Math.Abs(floor[1]) > 1e-6)
            {
                var y0 = -(floor[3]) / floor[1];
                var p0 = new Point(0, cy - (y0 * scale));
                var p1 = new Point(w, cy - (y0 * scale));
                dc.DrawLine(FloorPen, p0, p1);
                Text(dc, "пол", 8, p0.Y - 16, 11, FloorPen.Brush, pixelsPerDip);
            }
        }

        internal static void DrawTopGrid(DrawingContext dc, double w, double h, double cx, double scale, double hfovRad, double pixelsPerDip)
        {
            for (var m = 0; m <= 5; m++)
            {
                var y = h - 20 - (m * scale);
                dc.DrawLine(GridPen, new Point(0, y), new Point(w, y));
                Text(dc, m + " м", 4, y - 14, 11, LabelBrush, pixelsPerDip);
            }

            for (var m = -2; m <= 2; m++)
            {
                var x = cx + (m * scale);
                dc.DrawLine(GridPen, new Point(x, 0), new Point(x, h));
            }

            var origin = new Point(cx, h - 20);
            var half = hfovRad / 2;
            dc.DrawLine(FovPen, origin, new Point(cx - (Math.Sin(half) * 5 * scale), origin.Y - (Math.Cos(half) * 5 * scale)));
            dc.DrawLine(FovPen, origin, new Point(cx + (Math.Sin(half) * 5 * scale), origin.Y - (Math.Cos(half) * 5 * scale)));
            dc.DrawEllipse(null, new Pen(LabelBrush, 1), origin, 5, 5);
            Text(dc, "сенсор, поле зрения " + (hfovRad * 180 / Math.PI).ToString("0", CultureInfo.InvariantCulture) + " град", cx + 10, origin.Y - 18, 11, LabelBrush, pixelsPerDip);
        }

        internal static void Text(DrawingContext dc, string text, double x, double y, double size, Brush brush, double pixelsPerDip)
        {
            var ft = new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), size, brush, pixelsPerDip);
            dc.DrawText(ft, new Point(x, y));
        }

        internal static T Freeze<T>(T freezable)
            where T : Freezable
        {
            freezable.Freeze();
            return freezable;
        }
    }
}

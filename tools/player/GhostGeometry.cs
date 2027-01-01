using System;
using System.Windows;
using System.Windows.Media;

namespace DanceLab.Player
{
    /// <summary>
    /// Чистая геометрия и текст отрисовки GhostCanvas (T111f8ea2): фигуры Quad/ConeGeometry (S43) и
    /// подписи FormattedText на пилюлях-подложках (S41, приём из SceneCanvas). Без состояния и без
    /// привязки к элементу: пиксели на DIP передаются параметром (холст даёт VisualTreeHelper.GetDpi
    /// своего элемента); подложка пилюли — статическое поле здесь. Quad, ConeGeometry и MakeText
    /// строят фигуры и текст, TextOnPill рисует подпись на пилюле-подложке; зовут пейнтеры напрямую.
    /// </summary>
    internal static class GhostGeometry
    {
        /// <summary>Подложка подписей сцены (S41): цвет фона #0A0B0E с непрозрачностью 0xB0 (приём из SceneCanvas).</summary>
        private static readonly Brush LabelPillBrush = Freeze(new SolidColorBrush(Color.FromArgb(0xB0, 0x0A, 0x0B, 0x0E)));

        /// <summary>Четырёхугольник по четырём экранным точкам (торс, панели, козырёк).</summary>
        internal static StreamGeometry Quad(Point a, Point b, Point c, Point d)
        {
            var g = new StreamGeometry();
            using (var ctx = g.Open())
            {
                ctx.BeginFigure(a, true, true);
                ctx.LineTo(b, true, false);
                ctx.LineTo(c, true, false);
                ctx.LineTo(d, true, false);
            }

            return g;
        }

        /// <summary>
        /// Конус с закруглёнными концами (S43): замкнутая фигура по двум экранным точкам и пиксельным
        /// радиусам концов (ra у точки a, rb у точки b; rb может равняться ra). Боковые стороны — внешние
        /// касательные окружностей концов (угол alpha = Asin((ra − rb)/d) от перпендикуляра к оси), торцы —
        /// дуги радиусов rb и ra. Вырожденный случай (концы совпали) — эллипс радиуса max(ra, rb) вокруг a.
        /// </summary>
        internal static StreamGeometry ConeGeometry(Point a, Point b, double ra, double rb)
        {
            var g = new StreamGeometry();
            var dx = b.X - a.X;
            var dy = b.Y - a.Y;
            var d = Math.Sqrt((dx * dx) + (dy * dy));
            using (var ctx = g.Open())
            {
                if (d < 1e-6)
                {
                    var r = Math.Max(ra, rb);
                    ctx.BeginFigure(new Point(a.X - r, a.Y), true, false);
                    ctx.ArcTo(new Point(a.X + r, a.Y), new Size(r, r), 0, false, SweepDirection.Counterclockwise, true, false);
                    ctx.ArcTo(new Point(a.X - r, a.Y), new Size(r, r), 0, false, SweepDirection.Counterclockwise, true, false);
                }
                else
                {
                    var ux = dx / d;
                    var uy = dy / d;
                    var nx = -uy;
                    var ny = ux;
                    var alpha = Math.Asin(Math.Max(-1.0, Math.Min(1.0, (ra - rb) / d)));
                    var ca = Math.Cos(alpha);
                    var sa = Math.Sin(alpha);
                    var wx = (nx * ca) + (ux * sa); // w = n·cos(alpha) + u·sin(alpha)
                    var wy = (ny * ca) + (uy * sa);
                    var t1a = new Point(a.X + (ra * wx), a.Y + (ra * wy));
                    var t1b = new Point(b.X + (rb * wx), b.Y + (rb * wy));
                    var t2b = new Point(b.X - (rb * wx), b.Y - (rb * wy));
                    var t2a = new Point(a.X - (ra * wx), a.Y - (ra * wy));
                    ctx.BeginFigure(t1a, true, false);
                    ctx.LineTo(t1b, true, false);
                    ctx.ArcTo(t2b, new Size(rb, rb), 0, false, SweepDirection.Counterclockwise, true, false);
                    ctx.LineTo(t2a, true, false);
                    ctx.ArcTo(t1a, new Size(ra, ra), 0, false, SweepDirection.Counterclockwise, true, false);
                }
            }

            g.Freeze();
            return g;
        }

        /// <summary>Текст подписи FormattedText (S41): pixelsPerDip передаёт холст (VisualTreeHelper.GetDpi своего элемента).</summary>
        internal static FormattedText MakeText(string text, double size, Brush brush, double pixelsPerDip)
        {
            return new FormattedText(text, System.Globalization.CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), size, brush, pixelsPerDip);
        }

        /// <summary>
        /// Подпись на пилюле-подложке (S41): скруглённый прямоугольник цвета фона с непрозрачностью 0xB0,
        /// радиус 4, поля 8 по горизонтали и 4 по вертикали (приём из SceneCanvas); поверх — текст
        /// FormattedText в заданной точке (x, y — позиция текста, как без подложки).
        /// </summary>
        internal static void TextOnPill(DrawingContext dc, FormattedText text, double x, double y)
        {
            dc.DrawRoundedRectangle(LabelPillBrush, null, new Rect(x - 8, y - 4, text.Width + 16, text.Height + 8), 4, 4);
            dc.DrawText(text, new Point(x, y));
        }

        private static T Freeze<T>(T freezable)
            where T : Freezable
        {
            freezable.Freeze();
            return freezable;
        }
    }
}

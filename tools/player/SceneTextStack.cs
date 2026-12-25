// T111f8ea5: текстовый стек сцены (MakeText, Caption, Text), вынесен из SceneCanvas.cs
// (второй шаг дробления длинного файла по правилу размеров). Код перенесён слово в слово;
// замер текста идёт по DPI визуала-владельца (у SceneCanvas это сам холст).

using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace DanceLab.Player
{
    /// <summary>Текстовый стек сцены (S29, S118): FormattedText по DPI владельца, пилюля-подложка
    /// подписи скруглённым прямоугольником и прямая отрисовка текста поверх линий сетки.</summary>
    internal sealed class SceneTextStack
    {
        private static readonly Brush CaptionPillBrush = AxonGeometry.Freeze(new SolidColorBrush(Color.FromArgb(0xB0, 0x10, 0x11, 0x14)));

        private readonly Visual owner;

        public SceneTextStack(Visual owner)
        {
            this.owner = owner;
        }

        public FormattedText MakeText(string text, double size, Brush brush)
        {
            return new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), size, brush, VisualTreeHelper.GetDpi(owner).PixelsPerDip);
        }

        /// <summary>Подпись вида (S29): пилюля-подложка скруглённым прямоугольником, чтобы текст читался поверх линий сетки.</summary>
        public void Caption(DrawingContext dc, FormattedText ft, double x, double y)
        {
            dc.DrawRoundedRectangle(CaptionPillBrush, null, new Rect(x - 8, y - 4, ft.Width + 16, ft.Height + 8), 4, 4);
            dc.DrawText(ft, new Point(x, y));
        }

        public void Text(DrawingContext dc, string text, double x, double y, double size, Brush brush)
        {
            dc.DrawText(MakeText(text, size, brush), new Point(x, y));
        }
    }
}

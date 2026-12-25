// Shots/TourSheetWriter.cs — запись листа «девять ракурсов» (sheet-zZ-tT.png)
// и формат чисел строки tour.log.
// Вынесено из MainWindow (T111f8sl17, дробление Shots/GameShots.cs по правилу размеров).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DanceLab.Player
{
    /// <summary>Запись листа обзора тура: SaveTourSheet собирает PNG-лист сеткой 3 на 3
    /// по камерам на каждый (момент, множитель); JoinNums форматирует список чисел для
    /// строки tour.log.</summary>
    internal static class TourSheetWriter
    {
        /// <summary>Лист «девять ракурсов» sheet-z&lt;Z&gt;-t&lt;T&gt;.png (S34): фон #0A0B0E, строка-заголовок,
        /// сетка 3 на 3 по камерам, в ячейке подпись камеры и кадры видео и сцены по 300 px шириной
        /// (высота по пропорции исходника), в режиме без видео — только кадр сцены; зазоры 8 px.</summary>
        internal static void SaveTourSheet(string dir, string seq, string source, double t, double z,
                List<(string Cam, BitmapSource? Video, BitmapSource Scene)> cells, CultureInfo inv)
        {
            const double FrameW = 300.0;
            const double Gap = 8.0;
            const double CaptionH = 16.0;
            const double HeaderH = 24.0;
            var columns = 3;

            double FrameH(BitmapSource bmp) => bmp.PixelWidth > 0 ? FrameW * bmp.PixelHeight / bmp.PixelWidth : FrameW * 9.0 / 16.0;

            // камеры по порядку номера слева направо и сверху вниз
            var ordered = new List<(string Cam, BitmapSource? Video, BitmapSource Scene)>(cells);
            ordered.Sort((a, b) => string.CompareOrdinal(a.Cam, b.Cam));

            // высоты строк по самой высокой ячейке строки, верха строк, итоговый размер листа
            var rowHeights = new double[columns];
            for (var i = 0; i < ordered.Count; i++)
            {
                var frameH = Math.Max(
                    ordered[i].Video == null ? 0 : FrameH(ordered[i].Video!),
                    FrameH(ordered[i].Scene));
                rowHeights[i / columns] = Math.Max(rowHeights[i / columns], CaptionH + frameH);
            }

            var rowTops = new double[columns];
            var y = HeaderH + Gap;
            for (var r = 0; r < columns; r++)
            {
                rowTops[r] = y;
                y += rowHeights[r] + Gap;
            }

            var cellW = ordered.Count > 0 && ordered[0].Video != null ? (2 * FrameW) + Gap : FrameW;
            var width = (4 * Gap) + (columns * cellW);
            var height = y;

            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0x0A, 0x0B, 0x0E)), null, new Rect(0, 0, width, height));
                var header = new FormattedText(
                    seq + "  источник " + source + "  Кадр x" + z.ToString("0.0", inv) + "  t=" + t.ToString("0.0", inv) + " с",
                    inv, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 14, Brushes.White, 1.0);
                dc.DrawText(header, new Point(Gap, 4));

                var caption = new Typeface("Segoe UI");
                for (var i = 0; i < ordered.Count; i++)
                {
                    var x0 = Gap + ((i % columns) * (cellW + Gap));
                    var y0 = rowTops[i / columns];
                    dc.DrawText(new FormattedText(ordered[i].Cam, inv, FlowDirection.LeftToRight, caption, 12, Brushes.White, 1.0),
                        new Point(x0, y0));

                    var frameY = y0 + CaptionH;
                    if (ordered[i].Video != null)
                    {
                        dc.DrawImage(ordered[i].Video, new Rect(x0, frameY, FrameW, FrameH(ordered[i].Video!)));
                        dc.DrawImage(ordered[i].Scene, new Rect(x0 + FrameW + Gap, frameY, FrameW, FrameH(ordered[i].Scene)));
                    }
                    else
                    {
                        dc.DrawImage(ordered[i].Scene, new Rect(x0, frameY, FrameW, FrameH(ordered[i].Scene)));
                    }
                }
            }

            var bmp = new RenderTargetBitmap((int)Math.Round(width), (int)Math.Round(height), 96, 96, PixelFormats.Pbgra32);
            bmp.Render(dv);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            var path = Path.Combine(dir, "sheet-z" + z.ToString("0.0", inv) + "-t" + t.ToString("0.0", inv) + ".png");
            using (var fs = File.Create(path))
            {
                enc.Save(fs);
            }
        }

        /// <summary>Список чисел через запятую для строки tour.log (InvariantCulture, одна десятая минимум).</summary>
        internal static string JoinNums(IEnumerable<double> values, CultureInfo inv)
        {
            var parts = new List<string>();
            foreach (var v in values)
            {
                parts.Add(v.ToString("0.0#", inv));
            }

            return string.Join(",", parts);
        }
    }
}

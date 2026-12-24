// T111f8sh1: рисование картинки глубины в элементе Image окна просмотра (вынесено из MainWindow.cs).
// Тело DrawDepth перенесено слово в слово вместе с полями depthBitmap и lastDepthDrawn;
// элемент Image окно отдаёт в конструкторе.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using DanceLab.Capture;

namespace SensorView
{
    /// <summary>Перекладывает кадр Depth16 в WriteableBitmap Gray8 и показывает его в элементе Image.</summary>
    internal sealed class DepthImageRenderer
    {
        private WriteableBitmap? depthBitmap;
        private ImageFrame? lastDepthDrawn;
        private readonly Image depthImage;

        public DepthImageRenderer(Image depthImage)
        {
            this.depthImage = depthImage;
        }

        public void Draw(ImageFrame? f)
        {
            if (f == null || ReferenceEquals(f, lastDepthDrawn) || f.Format != "Depth16" || f.Data.Length < f.Width * f.Height * 2)
            {
                return;
            }

            lastDepthDrawn = f;
            if (depthBitmap == null || depthBitmap.PixelWidth != f.Width || depthBitmap.PixelHeight != f.Height)
            {
                depthBitmap = new WriteableBitmap(f.Width, f.Height, 96, 96, PixelFormats.Gray8, null);
                depthImage.Source = depthBitmap;
            }

            var pixels = new byte[f.Width * f.Height];
            for (var i = 0; i < pixels.Length; i++)
            {
                int mm = f.Data[2 * i] | (f.Data[(2 * i) + 1] << 8);
                if (mm == 0)
                {
                    pixels[i] = 0;
                    continue;
                }

                var t = (mm - 500) / 4000.0;
                t = Math.Max(0, Math.Min(1, t));
                pixels[i] = (byte)(255 - (t * 230));
            }

            depthBitmap.WritePixels(new Int32Rect(0, 0, f.Width, f.Height), pixels, f.Width, 0);
        }
    }
}

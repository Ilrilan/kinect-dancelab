// Regression/PngSnapshot.cs — рендер содержимого окна в PNG (T111f8sd9, выделено из
// Regression/Drivers.cs): используется --shot и --regress media. Окна не читает:
// элемент содержимого передаёт вызывающий.
using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DanceLab.Player
{
    /// <summary>Рендер содержимого окна в PNG-файл.</summary>
    internal static class PngSnapshot
    {
        /// <summary>Рендер элемента содержимого окна в PNG (используется --shot и --regress media).</summary>
        internal static void Save(FrameworkElement content, string full)
        {
            var dir = Path.GetDirectoryName(full);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var bmp = new RenderTargetBitmap((int)content.ActualWidth, (int)content.ActualHeight, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(content);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            using (var fs = File.Create(full))
            {
                enc.Save(fs);
            }
        }
    }
}

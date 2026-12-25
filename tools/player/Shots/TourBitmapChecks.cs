// Shots/TourBitmapChecks.cs — проверки растров тура: снимок элемента, хеш кадра,
// число непрозрачных пикселей, минимум столбца sceneOpaquePx.
// Вынесено из MainWindow (T111f8sl17, дробление Shots/GameShots.cs по правилу размеров).
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DanceLab.Player
{
    /// <summary>Статические проверки растров снимков игровой ступени: снимок элемента в
    /// BitmapSource (CaptureElement), дешёвый хеш кадра (ImageHash), число непрозрачных
    /// пикселей (CountOpaquePixels), минимум столбца sceneOpaquePx по строкам отчёта тура
    /// (MinSceneOpaquePx).</summary>
    internal static class TourBitmapChecks
    {
        /// <summary>Дёшево хеш пикселей снимка для сравнения двух кадров одной панели: снимок
        /// приводится к Bgra32 (FormatConvertedBitmap, если формат другой), пиксели копируются в
        /// массив байт, FNV-1a по каждому четвёртому байту (синий канал — содержимое кадра, альфа у
        /// непрозрачного рендера постоянна и смены кадра не покажет); любое исключение даёт 0.</summary>
        internal static int ImageHash(BitmapSource bmp)
        {
            try
            {
                if (bmp.Format != PixelFormats.Bgra32)
                {
                    bmp = new FormatConvertedBitmap(bmp, PixelFormats.Bgra32, null, 0);
                }

                var pixels = new byte[bmp.PixelWidth * bmp.PixelHeight * 4];
                bmp.CopyPixels(pixels, bmp.PixelWidth * 4, 0);
                unchecked
                {
                    var hash = (int)2166136261;
                    for (var i = 0; i < pixels.Length; i += 4)
                    {
                        hash = (hash ^ pixels[i]) * 16777619;
                    }

                    return hash;
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }

        /// <summary>Снимок элемента в PNG-совместимый BitmapSource (панели тура); пустой элемент — null.
        /// Рендер через VisualBrush: RenderTargetBitmap.Render(элемент-потомок) рисует содержимое со
        /// сдвигом VisualOffset элемента внутри окна — панель сцены (вторая колонка сетки) уезжала
        /// целиком за границы снимка, кадр выходил пустым; кисть же рисует содержимое от (0, 0).</summary>
        internal static BitmapSource? CaptureElement(FrameworkElement element)
        {
            var w = (int)Math.Round(element.ActualWidth);
            var h = (int)Math.Round(element.ActualHeight);
            if (w <= 0 || h <= 0)
            {
                return null;
            }

            var rect = new System.Windows.Shapes.Rectangle
            {
                Width = w,
                Height = h,
                Fill = new VisualBrush(element),
            };
            rect.Measure(new Size(w, h));
            rect.Arrange(new Rect(0, 0, w, h));

            var bmp = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(rect);
            bmp.Freeze();
            return bmp;
        }

        /// <summary>Число непрозрачных пикселей кадра (байт альфы, каждый четвёртый, больше 0); null — 0.</summary>
        internal static int CountOpaquePixels(BitmapSource? bmp)
        {
            if (bmp == null)
            {
                return 0;
            }

            var pixels = new byte[bmp.PixelWidth * bmp.PixelHeight * 4];
            bmp.CopyPixels(pixels, bmp.PixelWidth * 4, 0);
            var count = 0;
            for (var i = 3; i < pixels.Length; i += 4)
            {
                if (pixels[i] > 0)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Минимум столбца sceneOpaquePx по строкам tour.tsv; нет ни одного числа — 0.
        /// Столбец ищется по имени в переданных столбцах отчёта (TourReport.TsvColumns):
        /// он больше не последний (дальше curRootDx и ghostRootDx, S34/E54).</summary>
        internal static int MinSceneOpaquePx(IEnumerable<string> rows, string[] tsvColumns)
        {
            var opaqueIndex = Array.IndexOf(tsvColumns, "sceneOpaquePx");
            var min = int.MaxValue;
            foreach (var row in rows)
            {
                var cols = row.Split('\t');
                if (cols.Length > opaqueIndex && int.TryParse(cols[opaqueIndex], out var v) && v < min)
                {
                    min = v;
                }
            }

            return min == int.MaxValue ? 0 : min;
        }
    }
}

// T111f8sl17: тесты записи листа обзора тура (DanceLab.Player.TourSheetWriter).
// Без окна: рендер листа выполняется на STA-потоке (StaRunner), файлы во временном каталоге.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class TourSheetWriterTests
    {
        private static WriteableBitmap Bgra(int width, int height)
        {
            var bmp = new WriteableBitmap(width, height, 96, 96, System.Windows.Media.PixelFormats.Bgra32, null);
            bmp.WritePixels(new Int32Rect(0, 0, width, height), new byte[width * height * 4], width * 4, 0);
            return bmp;
        }

        private static string TempDir()
        {
            var dir = Path.Combine(Path.GetTempPath(), "T111f8sl17-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            return dir;
        }

        [Fact]
        public void JoinNums_FormatsInvariantWithOneDecimal()
        {
            Assert.Equal("1.0,2.5,3.25",
                TourSheetWriter.JoinNums(new[] { 1.0, 2.5, 3.25 }, CultureInfo.InvariantCulture));
        }

        [Fact]
        public void JoinNums_EmptyList_ReturnsEmptyString()
        {
            Assert.Equal(string.Empty,
                TourSheetWriter.JoinNums(Array.Empty<double>(), CultureInfo.InvariantCulture));
        }

        [Fact]
        public void SaveTourSheet_WritesPngNamedByZoomAndMoment()
        {
            StaRunner.Run(() =>
            {
                var dir = TempDir();
                try
                {
                    var cells = new List<(string Cam, BitmapSource? Video, BitmapSource Scene)>
                    {
                        ("c01", Bgra(8, 6), Bgra(8, 6)),
                    };
                    TourSheetWriter.SaveTourSheet(dir, "seq", "src", 2.0, 1.0, cells, CultureInfo.InvariantCulture);
                    var path = Path.Combine(dir, "sheet-z1.0-t2.0.png");
                    Assert.True(File.Exists(path));
                    Assert.True(new FileInfo(path).Length > 0);
                }
                finally
                {
                    Directory.Delete(dir, recursive: true);
                }
            });
        }

        [Fact]
        public void SaveTourSheet_NoVideoCells_WritesSceneOnlySheet()
        {
            StaRunner.Run(() =>
            {
                var dir = TempDir();
                try
                {
                    var cells = new List<(string Cam, BitmapSource? Video, BitmapSource Scene)>
                    {
                        ("c01", null, Bgra(8, 6)),
                        ("c02", null, Bgra(8, 6)),
                    };
                    TourSheetWriter.SaveTourSheet(dir, "seq", "src", 0.5, 3.0, cells, CultureInfo.InvariantCulture);
                    Assert.True(File.Exists(Path.Combine(dir, "sheet-z3.0-t0.5.png")));
                }
                finally
                {
                    Directory.Delete(dir, recursive: true);
                }
            });
        }
    }
}

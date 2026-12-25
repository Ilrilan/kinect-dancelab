// T111f8sl17: тесты вынесенных проверок растров тура (DanceLab.Player.TourBitmapChecks).
// Без окна: растры и элементы создаются на STA-потоке (StaRunner).

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class TourBitmapChecksTests
    {
        private static WriteableBitmap Bgra(int width, int height, byte[] pixels)
        {
            var bmp = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
            bmp.WritePixels(new Int32Rect(0, 0, width, height), pixels, width * 4, 0);
            return bmp;
        }

        [Fact]
        public void ImageHash_SamePixels_SameNonZeroHash()
        {
            StaRunner.Run(() =>
            {
                var pixels = new byte[] { 1, 2, 3, 255, 4, 5, 6, 255, 7, 8, 9, 255, 10, 11, 12, 255 };
                var first = TourBitmapChecks.ImageHash(Bgra(2, 2, pixels));
                Assert.NotEqual(0, first);
                Assert.Equal(first, TourBitmapChecks.ImageHash(Bgra(2, 2, pixels)));
            });
        }

        [Fact]
        public void ImageHash_DifferentPixels_DifferentHash()
        {
            StaRunner.Run(() =>
            {
                var bright = TourBitmapChecks.ImageHash(Bgra(1, 1, new byte[] { 255, 0, 0, 255 }));
                var dark = TourBitmapChecks.ImageHash(Bgra(1, 1, new byte[] { 1, 0, 0, 255 }));
                Assert.NotEqual(bright, dark);
            });
        }

        [Fact]
        public void CountOpaquePixels_CountsAlphaAboveZero()
        {
            StaRunner.Run(() =>
            {
                // два пикселя: альфа первого 0, второго 200
                var bmp = Bgra(2, 1, new byte[] { 0, 0, 0, 0, 1, 2, 3, 200 });
                Assert.Equal(1, TourBitmapChecks.CountOpaquePixels(bmp));
            });
        }

        [Fact]
        public void CountOpaquePixels_Null_ReturnsZero()
        {
            Assert.Equal(0, TourBitmapChecks.CountOpaquePixels(null));
        }

        [Fact]
        public void MinSceneOpaquePx_MinOverNumericRows()
        {
            var columns = new[] { "cam", "sceneOpaquePx", "t" };
            Assert.Equal(0, TourBitmapChecks.MinSceneOpaquePx(new[] { "c01\t5\t1", "c01\t0\t2", "c01\tno\t3" }, columns));
            Assert.Equal(5, TourBitmapChecks.MinSceneOpaquePx(new[] { "c01\t9\t1", "c01\t5\t2" }, columns));
        }

        [Fact]
        public void MinSceneOpaquePx_MissingColumnOrNoNumbers_ReturnsZero()
        {
            Assert.Equal(0, TourBitmapChecks.MinSceneOpaquePx(new[] { "c01" }, new[] { "cam", "sceneOpaquePx" }));
            Assert.Equal(0, TourBitmapChecks.MinSceneOpaquePx(new[] { "c01\tno" }, new[] { "cam", "sceneOpaquePx" }));
        }

        [Fact]
        public void CaptureElement_UnsizedElement_ReturnsNull()
        {
            StaRunner.Run(() =>
            {
                Assert.Null(TourBitmapChecks.CaptureElement(new Grid()));
            });
        }

        [Fact]
        public void CaptureElement_SizedElement_ReturnsFrozenBitmap()
        {
            StaRunner.Run(() =>
            {
                var panel = new Grid { Width = 20, Height = 10 };
                panel.Measure(new Size(20, 10));
                panel.Arrange(new Rect(0, 0, 20, 10));
                var bmp = TourBitmapChecks.CaptureElement(panel);
                Assert.NotNull(bmp);
                Assert.Equal(20, bmp!.PixelWidth);
                Assert.Equal(10, bmp.PixelHeight);
                Assert.True(bmp.IsFrozen);
            });
        }
    }
}

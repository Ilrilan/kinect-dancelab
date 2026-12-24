// T111f8sh1: проверка вынесенного рисования глубины (tools/sensor_view).
// Без окна: элемент Image создаётся на STA-потоке (StaRunner), кадры Depth16 собираются вручную.

using System;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using DanceLab.Capture;
using SensorView;
using Xunit;

namespace DanceLab.View.Tests
{
    public class DepthImageRendererTests
    {
        private static ImageFrame Depth(short[] millimeters, int width, int height)
        {
            var data = new byte[millimeters.Length * 2];
            for (var i = 0; i < millimeters.Length; i++)
            {
                data[2 * i] = (byte)(millimeters[i] & 0xFF);
                data[(2 * i) + 1] = (byte)(millimeters[i] >> 8);
            }

            return new ImageFrame(0, 0, width, height, "Depth16", data);
        }

        private static byte[] GrayPixels(WriteableBitmap bitmap, int count)
        {
            var pixels = new byte[count];
            bitmap.CopyPixels(pixels, bitmap.PixelWidth, 0);
            return pixels;
        }

        [Fact]
        public void Draw_NullFrame_LeavesSourceEmpty()
        {
            StaRunner.Run(() =>
            {
                var image = new Image();
                new DepthImageRenderer(image).Draw(null);
                Assert.Null(image.Source);
            });
        }

        [Fact]
        public void Draw_NonDepthFormat_Ignored()
        {
            StaRunner.Run(() =>
            {
                var image = new Image();
                var frame = new ImageFrame(0, 0, 4, 2, "ColorY8", new byte[16]);
                new DepthImageRenderer(image).Draw(frame);
                Assert.Null(image.Source);
            });
        }

        [Fact]
        public void Draw_ShortData_Ignored()
        {
            StaRunner.Run(() =>
            {
                var image = new Image();
                var frame = new ImageFrame(0, 0, 4, 2, "Depth16", new byte[10]);
                new DepthImageRenderer(image).Draw(frame);
                Assert.Null(image.Source);
            });
        }

        [Fact]
        public void Draw_ValidFrame_CreatesGrayBitmapWithMappedPixels()
        {
            StaRunner.Run(() =>
            {
                var image = new Image();
                new DepthImageRenderer(image).Draw(Depth(new short[] { 0, 1000, 0, 0, 0, 0, 0, 0 }, 4, 2));
                var bitmap = Assert.IsType<WriteableBitmap>(image.Source);
                Assert.Equal(4, bitmap.PixelWidth);
                Assert.Equal(2, bitmap.PixelHeight);
                var pixels = GrayPixels(bitmap, 8);
                Assert.Equal(0, pixels[0]);
                Assert.Equal(226, pixels[1]);
            });
        }

        [Fact]
        public void Draw_SameSizeFrame_ReusesBitmapAndRewritesPixels()
        {
            StaRunner.Run(() =>
            {
                var image = new Image();
                var renderer = new DepthImageRenderer(image);
                renderer.Draw(Depth(new short[] { 0, 0, 0, 0, 0, 0, 0, 0 }, 4, 2));
                var first = (WriteableBitmap)image.Source;
                renderer.Draw(Depth(new short[] { 1000, 0, 0, 0, 0, 0, 0, 0 }, 4, 2));
                Assert.Same(first, image.Source);
                Assert.Equal(226, GrayPixels(first, 8)[0]);
            });
        }

        [Fact]
        public void Draw_DifferentSizeFrame_ReplacesBitmap()
        {
            StaRunner.Run(() =>
            {
                var image = new Image();
                var renderer = new DepthImageRenderer(image);
                renderer.Draw(Depth(new short[] { 0, 0, 0, 0, 0, 0, 0, 0 }, 4, 2));
                var first = (WriteableBitmap)image.Source;
                renderer.Draw(Depth(new short[] { 0, 0 }, 2, 1));
                var second = Assert.IsType<WriteableBitmap>(image.Source);
                Assert.NotSame(first, second);
                Assert.Equal(2, second.PixelWidth);
                Assert.Equal(1, second.PixelHeight);
            });
        }
    }
}

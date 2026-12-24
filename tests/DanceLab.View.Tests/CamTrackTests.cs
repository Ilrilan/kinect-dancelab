using System;
using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Тесты трека камеры (T111f8sc1): окно bbox, точный root, интерполяция момента,
    /// RootU и поиск ближайшего кадра. Строки [t, rootU, rootV, uMin, vMin, uMax, vMax].
    /// </summary>
    public class CamTrackTests
    {
        /// <summary>Трек из двух кадров: t=0 и t=10, bbox и корень различаются вдвое.</summary>
        private static CamTrack Track()
        {
            return new CamTrack(new[]
            {
                new[] { 0.0, 1.0, 2.0, 10.0, 20.0, 30.0, 40.0 },
                new[] { 10.0, 11.0, 12.0, 110.0, 120.0, 130.0, 140.0 },
            });
        }

        [Fact]
        public void TryGetBox_WindowMergesFrames()
        {
            // окно 5 вокруг t=5 накрывает оба кадра: bbox — объединение
            Assert.True(Track().TryGetBox(5.0, 5.0, out var box));

            Assert.Equal(10.0, box.UMin, 9);
            Assert.Equal(20.0, box.VMin, 9);
            Assert.Equal(130.0, box.UMax, 9);
            Assert.Equal(140.0, box.VMax, 9);
        }

        [Fact]
        public void TryGetBox_EmptyWindow_False()
        {
            // окно 1 вокруг t=20 не накрывает ни один кадр
            Assert.False(Track().TryGetBox(20.0, 1.0, out _));
        }

        [Fact]
        public void TryGetRoot_ExactTimeOnly()
        {
            Assert.True(Track().TryGetRoot(10.0, out var root));

            Assert.Equal(11.0, root.U, 9);
            Assert.Equal(12.0, root.V, 9);
            Assert.False(Track().TryGetRoot(5.0, out _)); // кадра с временем 5 нет
        }

        [Fact]
        public void TryGetMoment_InterpolatesBetweenDetections()
        {
            // t=5: середина между кадрами 0 и 10 — рамка и корень на середине
            Assert.True(Track().TryGetMoment(5.0, out var uMin, out var vMin, out var uMax, out var vMax, out var rootU));

            Assert.Equal(60.0, uMin, 9);
            Assert.Equal(70.0, vMin, 9);
            Assert.Equal(80.0, uMax, 9);
            Assert.Equal(90.0, vMax, 9);
            Assert.Equal(6.0, rootU, 9);
        }

        [Fact]
        public void RootU_NonFiniteIsNaN_OutOfRangeThrows()
        {
            var track = new CamTrack(new[] { new[] { 0.0, double.NaN, 2.0, 10.0, 20.0, 30.0, 40.0 } });

            Assert.True(double.IsNaN(track.RootU(0)));
            Assert.Throws<ArgumentOutOfRangeException>(() => track.RootU(1));
            Assert.Throws<ArgumentOutOfRangeException>(() => track.RootU(-1));
        }

        [Fact]
        public void IndexOfNearest_TieTakesEarlier_EmptyIsMinusOne()
        {
            // равные расстояния до кадров 0 и 10 — берётся более ранний
            Assert.Equal(0, Track().IndexOfNearest(5.0));
            Assert.Equal(1, Track().IndexOfNearest(9.0));
            Assert.Equal(-1, new CamTrack(new double[0][]).IndexOfNearest(5.0));
        }
    }
}

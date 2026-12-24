using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Тесты кеша планов (T111f8sc1): план строится один раз на камеру и набор размеров
    /// окна и видео; смена любого размера перестраивает кеш целиком.
    /// </summary>
    public class FramingPlanCacheTests
    {
        private static readonly double[][] Rows =
        {
            new[] { 0.0, 1.0, 2.0, 800.0, 400.0, 1120.0, 1000.0 },
            new[] { 1.0, 3.0, 4.0, 800.0, 400.0, 1120.0, 1000.0 },
        };

        private static CamTrack Track()
        {
            return new CamTrack(Rows);
        }

        [Fact]
        public void SameSizes_ReturnsCachedPlan()
        {
            var cache = new FramingPlanCache();

            var a = cache.Get("cam", Track(), 617.667, 548.707, 1920.0, 1080.0);
            var b = cache.Get("cam", Track(), 617.667, 548.707, 1920.0, 1080.0);

            Assert.Same(a, b);
        }

        [Fact]
        public void SizeChanged_RebuildsCache()
        {
            var cache = new FramingPlanCache();

            var a = cache.Get("cam", Track(), 617.667, 548.707, 1920.0, 1080.0);
            var b = cache.Get("cam", Track(), 600.0, 548.707, 1920.0, 1080.0);

            Assert.NotSame(a, b);
        }

        [Fact]
        public void DifferentCameras_DifferentPlans_PerCameraCache()
        {
            var cache = new FramingPlanCache();

            var a = cache.Get("cam", Track(), 617.667, 548.707, 1920.0, 1080.0);
            var b = cache.Get("other", Track(), 617.667, 548.707, 1920.0, 1080.0);

            Assert.NotSame(a, b);
            Assert.Same(a, cache.Get("cam", Track(), 617.667, 548.707, 1920.0, 1080.0));
        }
    }
}

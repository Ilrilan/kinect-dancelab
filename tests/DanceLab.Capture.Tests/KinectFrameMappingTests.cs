using DanceLab.Capture.Kinect;
using Xunit;

namespace DanceLab.Capture.Tests
{
    /// <summary>
    /// Чистые отображения KinectFrameMapping без живого сенсора (T111f8sc3): плоскость пола и
    /// словарь интринсиков глубинной камеры. StateName не проверяется: перечисление TrackingState
    /// живёт в Microsoft.Kinect, который в тесты не транзитивен.
    /// </summary>
    public class KinectFrameMappingTests
    {
        [Fact]
        public void FloorPlane_ZeroVector_IsNull()
        {
            Assert.Null(KinectFrameMapping.FloorPlane(0, 0, 0, 0));
        }

        [Fact]
        public void FloorPlane_NonZero_KeepsComponentsInOrder()
        {
            var floor = KinectFrameMapping.FloorPlane(0.1, -0.2, 0.3, 0.4);
            Assert.Equal(new double[] { 0.1, -0.2, 0.3, 0.4 }, floor);
        }

        [Fact]
        public void IntrinsicsToDictionary_UsesDepthKeys()
        {
            var d = KinectFrameMapping.IntrinsicsToDictionary(1, 2, 3, 4, 5, 6, 7);
            Assert.Equal(1.0, d["depthFx"]);
            Assert.Equal(2.0, d["depthFy"]);
            Assert.Equal(3.0, d["depthCx"]);
            Assert.Equal(4.0, d["depthCy"]);
            Assert.Equal(5.0, d["depthRadialK2"]);
            Assert.Equal(6.0, d["depthRadialK4"]);
            Assert.Equal(7.0, d["depthRadialK6"]);
        }

        [Fact]
        public void IntrinsicsToDictionary_HasExactlySevenDepthKeys()
        {
            var d = KinectFrameMapping.IntrinsicsToDictionary(0, 0, 0, 0, 0, 0, 0);
            Assert.Equal(7, d.Count);
        }
    }
}

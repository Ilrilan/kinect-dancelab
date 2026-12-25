using System;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Кадр жестов CursorFrameSample (T111f8sd3): конструктор сохраняет все поля,
    /// Pointing отличает наведение от кадра без руки. Окно не запускается.
    /// </summary>
    public class CursorFrameSampleTests
    {
        private static readonly Vec3 Origin = new Vec3(0.0, 1.5, 0.0);
        private static readonly Vec3 Tip = new Vec3(0.1, 1.6, -0.6);

        [Fact]
        public void Constructor_StoresAllFields()
        {
            var frame = new CursorFrameSample(1.25, PointingHand.Right, true,
                Origin, Tip, Origin, Tip, 0.3, 0.7);
            Assert.Equal(1.25, frame.Sec, 10);
            Assert.Equal(PointingHand.Right, frame.Hand);
            Assert.True(frame.Directed);
            Assert.Equal(Origin, frame.Origin);
            Assert.Equal(Tip, frame.Tip);
            Assert.Equal(Origin, frame.RawOrigin);
            Assert.Equal(Tip, frame.RawTip);
            Assert.Equal(0.3, frame.U, 10);
            Assert.Equal(0.7, frame.V, 10);
        }

        [Fact]
        public void Pointing_WithHand_True()
        {
            var frame = new CursorFrameSample(0.0, PointingHand.Left, false,
                default, default, default, default, double.NaN, double.NaN);
            Assert.True(frame.Pointing);
        }

        [Fact]
        public void Pointing_HandNone_False()
        {
            var frame = new CursorFrameSample(0.0, PointingHand.None, false,
                default, default, default, default, double.NaN, double.NaN);
            Assert.False(frame.Pointing);
        }
    }
}

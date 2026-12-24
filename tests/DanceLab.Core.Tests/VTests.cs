using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Тесты векторной математики V, вынесенной из PoseReconstructor (T111f8sa7).</summary>
    public class VTests
    {
        [Fact]
        public void Length_IsPythagoras()
        {
            Assert.InRange(new V(3, -4, 12).Length, 13 - 1e-9, 13 + 1e-9);
        }

        [Fact]
        public void Add_Subtract_Scale_AreComponentwise()
        {
            var a = new V(1, 2, 3);
            var b = new V(4, 5, 6);
            var s = a + b;
            Assert.Equal(5, s.X, 9);
            Assert.Equal(7, s.Y, 9);
            Assert.Equal(9, s.Z, 9);
            var d = s - b;
            Assert.Equal(1, d.X, 9);
            Assert.Equal(2, d.Y, 9);
            Assert.Equal(3, d.Z, 9);
            var m = a * 2;
            Assert.Equal(2, m.X, 9);
            Assert.Equal(4, m.Y, 9);
            Assert.Equal(6, m.Z, 9);
        }

        [Fact]
        public void Dot_IsSumOfProducts()
        {
            Assert.Equal(12, V.Dot(new V(1, 2, 3), new V(4, -5, 6)), 9);
        }

        [Fact]
        public void Normalized_IsUnitVector()
        {
            var n = new V(0, 3, 4).Normalized();
            Assert.Equal(0, n.X, 9);
            Assert.Equal(0.6, n.Y, 9);
            Assert.Equal(0.8, n.Z, 9);
            Assert.Equal(1, n.Length, 9);
        }

        [Fact]
        public void Normalized_ZeroVectorStaysZero()
        {
            var n = new V(0, 0, 0).Normalized();
            Assert.Equal(0, n.X, 9);
            Assert.Equal(0, n.Y, 9);
            Assert.Equal(0, n.Z, 9);
        }
    }
}

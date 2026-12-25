using System;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты 3D-вектора мира призрака (T111f8ea1): компоненты и длина, операторы,
    /// Dot/Cross, нормировка с защитой от нуля, перпендикулярная составляющая, поворот вокруг вертикали.
    /// </summary>
    public class GhostVecTests
    {
        [Fact]
        public void ComponentsAndLength()
        {
            var v = new GhostVec(3, 4, 0);
            Assert.Equal(3, v.X, 10);
            Assert.Equal(4, v.Y, 10);
            Assert.Equal(0, v.Z, 10);
            Assert.Equal(5, v.Length, 10);
        }

        [Fact]
        public void ArithmeticOperators()
        {
            var a = new GhostVec(1, 2, 3);
            var b = new GhostVec(0.5, 0.5, 0.5);
            Assert.Equal(new GhostVec(1.5, 2.5, 3.5), a + b);
            Assert.Equal(new GhostVec(0.5, 1.5, 2.5), a - b);
            Assert.Equal(new GhostVec(-1, -2, -3), -a);
            Assert.Equal(new GhostVec(2, 4, 6), a * 2);
            Assert.Equal(new GhostVec(2, 4, 6), 2 * a);
        }

        [Fact]
        public void DotAndCross()
        {
            var x = new GhostVec(1, 0, 0);
            var y = new GhostVec(0, 1, 0);
            Assert.Equal(0, GhostVec.Dot(x, y), 12);
            Assert.Equal(1, GhostVec.Dot(x, x), 12);
            Assert.Equal(new GhostVec(0, 0, 1), GhostVec.Cross(x, y));
        }

        [Fact]
        public void NormalizedAndZeroGuard()
        {
            Assert.Equal(new GhostVec(0, 0, 1), new GhostVec(0, 0, 2).Normalized());
            Assert.Equal(new GhostVec(0, 0, 0), new GhostVec(0, 0, 0).Normalized());
        }

        [Fact]
        public void OrthogonalizedDropsAxisComponent()
        {
            Assert.Equal(new GhostVec(0, 1, 0), new GhostVec(2, 3, 0).Orthogonalized(new GhostVec(1, 0, 0)));
        }

        [Fact]
        public void RotateYTurnsForwardToSide()
        {
            var turned = GhostVec.RotateY(new GhostVec(0, 0, 1), Math.PI / 2);
            Assert.Equal(1, turned.X, 10);
            Assert.Equal(0, turned.Y, 10);
            Assert.Equal(0, turned.Z, 10);
        }
    }
}

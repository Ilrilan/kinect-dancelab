using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты курсора по лучу RayCursor (T111f8sk3, S115): пересечение с плоскостью
    /// экрана, память последнего пересечения, центр окна без пересечения. Без окна и WPF.</summary>
    public class RayCursorTests
    {
        private const double Width = 400.0;

        private const double Height = 200.0;

        /// <summary>Экран сцены: центр (0, 0, -3) м, ширина 2 м, высота 1 м. Нормаль смотрит
        /// на игрока (как в демо-сцене, экран на z = -2,5): луч указания идёт от игрока в
        /// сторону минус Z, иначе пересечение отбрасывается по знаку (ScreenPlane.Intersect).</summary>
        private static ScreenPlane Screen()
        {
            return new ScreenPlane(new Vec3(0.0, 0.0, -3.0), 0.0, 0.0, 2.0, 1.0);
        }

        /// <summary>Луч указания из origin в точку target метрах системы сенсора.</summary>
        private static PointingState Pointing(Vec3 origin, Vec3 target)
        {
            var direction = (target - origin).Normalized();
            return new PointingState(PointingHand.Right, 0.0, 0.0, true, origin, origin + (direction * 0.5));
        }

        [Fact]
        public void WithoutHitReturnsWindowCenter()
        {
            var cursor = new RayCursor();
            // луч параллелен плоскости экрана: пересечения нет
            var pointing = Pointing(new Vec3(0.0, 0.0, 0.0), new Vec3(3.0, 0.0, 0.0));
            var point = cursor.Next(pointing, Screen(), Width, Height);
            Assert.Equal(Width / 2.0, point.X, 5);
            Assert.Equal(Height / 2.0, point.Y, 5);
        }

        [Fact]
        public void HitMapsScreenPointToWindow()
        {
            var cursor = new RayCursor();
            // точка экрана (u, v) = (0.25, 0.75): окно (x, y) = (100, 50)
            var target = Screen().Point(0.25, 0.75);
            var pointing = Pointing(new Vec3(0.0, 0.0, 0.0), target);
            var point = cursor.Next(pointing, Screen(), Width, Height);
            Assert.Equal(100.0, point.X, 5);
            Assert.Equal(50.0, point.Y, 5);
        }

        [Fact]
        public void MissKeepsLastHit()
        {
            var cursor = new RayCursor();
            var hit = Pointing(new Vec3(0.0, 0.0, 0.0), Screen().Point(0.25, 0.75));
            cursor.Next(hit, Screen(), Width, Height);
            // после пересечения луч мимо плоскости держит последнюю точку, не центр окна
            var miss = Pointing(new Vec3(0.0, 0.0, 0.0), new Vec3(3.0, 0.0, 0.0));
            var point = cursor.Next(miss, Screen(), Width, Height);
            Assert.Equal(100.0, point.X, 5);
            Assert.Equal(50.0, point.Y, 5);
        }

        [Fact]
        public void ResetForgetsLastHit()
        {
            var cursor = new RayCursor();
            var hit = Pointing(new Vec3(0.0, 0.0, 0.0), Screen().Point(0.25, 0.75));
            cursor.Next(hit, Screen(), Width, Height);
            cursor.Reset();
            var miss = Pointing(new Vec3(0.0, 0.0, 0.0), new Vec3(3.0, 0.0, 0.0));
            var point = cursor.Next(miss, Screen(), Width, Height);
            Assert.Equal(Width / 2.0, point.X, 5);
            Assert.Equal(Height / 2.0, point.Y, 5);
        }
    }
}

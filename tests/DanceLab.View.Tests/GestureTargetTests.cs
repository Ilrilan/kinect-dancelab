using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты цели жеста GestureTarget (T111f8sk3): хранение элемента и границ.
    /// Без окна; WPF-элементы создаются в STA-потоке (StaRunner, T109lt).</summary>
    public class GestureTargetTests
    {
        [Fact]
        public void KeepsElementAndBounds()
        {
            StaRunner.Run(() =>
            {
                var element = new Button();
                var bounds = new Rect(10, 20, 30, 40);
                var target = new GestureTarget(element, bounds);
                Assert.Same(element, target.Element);
                Assert.Equal(bounds, target.Bounds);
            });
        }

        [Fact]
        public void BoundsKeepExactValues()
        {
            StaRunner.Run(() =>
            {
                var element = new Grid();
                var target = new GestureTarget(element, new Rect(1.5, 2.5, 3.5, 4.5));
                Assert.Equal(1.5, target.Bounds.X);
                Assert.Equal(2.5, target.Bounds.Y);
                Assert.Equal(3.5, target.Bounds.Width);
                Assert.Equal(4.5, target.Bounds.Height);
            });
        }

        [Fact]
        public void TargetsKeepIndependentElements()
        {
            StaRunner.Run(() =>
            {
                var left = new Button();
                var right = new Button();
                var bounds = new Rect(0, 0, 100, 50);
                var leftTarget = new GestureTarget(left, bounds);
                var rightTarget = new GestureTarget(right, bounds);
                Assert.Same(left, leftTarget.Element);
                Assert.Same(right, rightTarget.Element);
            });
        }
    }
}

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты учебного курсора обучения (T111f8sl14): видимость слоя и положение
    /// кольца с линией по шагу и времени. Окно не создаётся: WPF-элементы в STA-потоке
    /// (StaRunner).
    /// </summary>
    public class TutorialCursorAnimatorTests
    {
        private static (TutorialCursorAnimator Animator, Canvas Layer, Ellipse Ring, Line Line) Make()
        {
            var layer = new Canvas();
            var ring = new Ellipse();
            var line = new Line();
            return (new TutorialCursorAnimator(layer, ring, line), layer, ring, line);
        }

        [Fact]
        public void Update_Point_ShowsCursor_AtHandHeight()
        {
            StaRunner.Run(() =>
            {
                var (animator, layer, ring, line) = Make();
                animator.Update(TutorialStep.Point, 0.0);
                Assert.Equal(Visibility.Visible, layer.Visibility);
                // кольцо на высоте кисти наставника: 151 пиксель от верха сцены, минус половина кольца
                Assert.Equal(139.0, Canvas.GetTop(ring), 9);
                Assert.InRange(Canvas.GetLeft(ring), 197.999999, 198.000001); // 210 минус половина кольца
                Assert.Equal(210.0, line.X1, 9);
                Assert.Equal(151.0, line.Y1, 9);
                Assert.InRange(line.X2, 209.999999, 210.000001);
                Assert.Equal(151.0, line.Y2, 9);
            });
        }

        [Fact]
        public void Update_Point_OffsetFollowsTime()
        {
            StaRunner.Run(() =>
            {
                var (animator, layer, ring, line) = Make();
                animator.Update(TutorialStep.Point, GestureLeader.PointPeriodSec / 4.0);
                Assert.Equal(Visibility.Visible, layer.Visibility);
                // четверть периода взмаха: отступ максимален, 90 пикселей от центра (210)
                Assert.InRange(line.X2, 299.999999, 300.000001);
                Assert.InRange(Canvas.GetLeft(ring), 287.999999, 288.000001);
            });
        }

        [Fact]
        public void Update_Nod_KeepsConstantOffset()
        {
            StaRunner.Run(() =>
            {
                var (animator, layer, ring, line) = Make();
                animator.Update(TutorialStep.Nod, 3.3);
                Assert.Equal(Visibility.Visible, layer.Visibility);
                // на шагах «да», кроме Point, отступ постоянный: 15 пикселей
                Assert.InRange(line.X2, 224.999999, 225.000001);
                Assert.InRange(Canvas.GetLeft(ring), 212.999999, 213.000001);
            });
        }

        [Fact]
        public void Update_HidesCursor_OnShakeAndStop()
        {
            StaRunner.Run(() =>
            {
                var (animator, layer, ring, line) = Make();
                animator.Update(TutorialStep.Shake, 0.0);
                Assert.Equal(Visibility.Collapsed, layer.Visibility);
                animator.Update(TutorialStep.Stop, 0.0);
                Assert.Equal(Visibility.Collapsed, layer.Visibility);
            });
        }
    }
}

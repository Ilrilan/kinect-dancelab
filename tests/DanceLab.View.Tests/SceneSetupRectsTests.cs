// T111f8sl7: проверка прямоугольников элементов полной настройки в координатах корня
// (SceneSetupRects, общее тело SceneSetupMockRect и SceneSetupTextRect, вынесено из
// PreGameChrome.SceneSetup.cs): элемент вне дерева даёт Rect.Empty, размеченный элемент
// даёт свои границы, отступ сдвигает прямоугольник. Без окна, WPF в STA-потоке.

using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Прямоугольники полной настройки (T109t4, T111f8sl7): TransformToAncestor
    /// с уходом от исключения.</summary>
    public class SceneSetupRectsTests
    {
        /// <summary>Элемент вне визуального дерева — Rect.Empty (элемент ещё не размечен).</summary>
        [Fact]
        public void Of_ElementOutsideTree_ReturnsEmpty()
        {
            StaRunner.Run(() =>
            {
                var child = new Grid();
                Assert.Equal(Rect.Empty, SceneSetupRects.Of(child, new Grid()));
            });
        }

        /// <summary>Размеченный элемент в корне отдаёт свои границы.</summary>
        [Fact]
        public void Of_ChildOfMeasuredRoot_ReturnsChildRect()
        {
            StaRunner.Run(() =>
            {
                var root = new Grid();
                var child = new Grid
                {
                    Width = 50,
                    Height = 20,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                };
                root.Children.Add(child);
                root.Measure(new Size(200, 100));
                root.Arrange(new Rect(0, 0, 200, 100));
                var rect = SceneSetupRects.Of(child, root);
                Assert.Equal(0.0, rect.Left, 6);
                Assert.Equal(0.0, rect.Top, 6);
                Assert.Equal(50.0, rect.Width, 6);
                Assert.Equal(20.0, rect.Height, 6);
            });
        }

        /// <summary>Отступ элемента сдвигает прямоугольник в координатах корня.</summary>
        [Fact]
        public void Of_MarginedChild_ReturnsOffsetRect()
        {
            StaRunner.Run(() =>
            {
                var root = new Grid();
                var child = new Grid
                {
                    Width = 50,
                    Height = 20,
                    Margin = new Thickness(30, 10, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                };
                root.Children.Add(child);
                root.Measure(new Size(200, 100));
                root.Arrange(new Rect(0, 0, 200, 100));
                var rect = SceneSetupRects.Of(child, root);
                Assert.Equal(30.0, rect.Left, 6);
                Assert.Equal(10.0, rect.Top, 6);
            });
        }
    }
}

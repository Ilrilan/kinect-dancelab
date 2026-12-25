// SceneCheckViewRectsTests: прямоугольник макета быстрой проверки в координатах корня
// (T111f8sl31): макет вне дерева — Rect.Empty, размеченный макет — его границы, отступ
// контейнера сдвигает прямоугольник, чужой корень — Rect.Empty. Без окна, WPF в STA-потоке.

using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Прямоугольник макета быстрой проверки (S114, T109t4; T111f8sl31):
    /// TransformToAncestor с уходом от исключения, как SceneSetupRects (T111f8sl7).</summary>
    public class SceneCheckViewRectsTests
    {
        /// <summary>Макет вне визуального дерева — Rect.Empty (макет ещё не размечен).</summary>
        [Fact]
        public void Of_MockOutsideTree_ReturnsEmpty()
        {
            StaRunner.Run(() =>
            {
                Assert.Equal(Rect.Empty, SceneCheckViewRects.Of(new Canvas(), new Grid()));
            });
        }

        /// <summary>Размеченный макет в корне отдаёт свои границы.</summary>
        [Fact]
        public void Of_MeasuredMock_ReturnsMockRect()
        {
            StaRunner.Run(() =>
            {
                var root = new Grid();
                var mock = new Canvas
                {
                    Width = 320,
                    Height = 180,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                };
                root.Children.Add(mock);
                root.Measure(new Size(400, 300));
                root.Arrange(new Rect(0, 0, 400, 300));
                Assert.Equal(new Rect(0, 0, 320, 180), SceneCheckViewRects.Of(mock, root));
            });
        }

        /// <summary>Отступ контейнера сдвигает прямоугольник макета.</summary>
        [Fact]
        public void Of_MockInsideOffsetContainer_ShiftsRectByMargin()
        {
            StaRunner.Run(() =>
            {
                var root = new Grid();
                var box = new Border
                {
                    Margin = new Thickness(40, 10, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                };
                var mock = new Canvas { Width = 320, Height = 180 };
                box.Child = mock;
                root.Children.Add(box);
                root.Measure(new Size(400, 300));
                root.Arrange(new Rect(0, 0, 400, 300));
                Assert.Equal(new Rect(40, 10, 320, 180), SceneCheckViewRects.Of(mock, root));
            });
        }

        /// <summary>Переданный корень не предок макета — Rect.Empty (исключение поймано).</summary>
        [Fact]
        public void Of_RootIsNotAncestor_ReturnsEmpty()
        {
            StaRunner.Run(() =>
            {
                var treeRoot = new Grid();
                var mock = new Canvas();
                treeRoot.Children.Add(mock);
                Assert.Equal(Rect.Empty, SceneCheckViewRects.Of(mock, new Grid()));
            });
        }
    }
}

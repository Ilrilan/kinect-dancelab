// T111f8vw3: безоконные проверки подвида «кольцо камер» (стрелка танцора и подпись
// в центре кольца, S13, S24, T108e): построение кладёт стрелку и подпись в холст
// кольца в прежнем порядке, на позициях CameraRing, с поворотом по DancerGazeDeg
// и подсказкой из CameraRingView.ArrowToolTip. Поток STA (StaRunner), окно не
// создаётся — как в PausePillViewTests.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.View;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид «кольцо камер» (T111f8vw3): построение стрелки и подписи.</summary>
    public class CameraRingViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся;
        /// холст кольца приходит параметром-родителем, кисть текста — параметром.</summary>
        private static void Run(Action<Canvas, CameraRingView> body)
        {
            StaRunner.Run(() =>
            {
                var angleRing = new Canvas
                {
                    Width = CameraRing.CanvasW,
                    Height = CameraRing.CanvasH,
                };
                var view = new CameraRingView(angleRing, Brushes.White);
                body(angleRing, view);
            });
        }

        /// <summary>(а) Построение: стрелка лежит в холсте первой, подпись «танцор» второй —
        /// порядок детей кольца прежний (кнопки ракурсов добавляются позже фичей).</summary>
        [Fact]
        public void Build_AddsArrowThenLabelInOrder()
        {
            Run((angleRing, view) =>
            {
                Assert.Equal(2, angleRing.Children.Count);
                Assert.Same(view.Arrow, angleRing.Children[0]);
                Assert.Same(view.DancerLabel, angleRing.Children[1]);
                Assert.Equal("танцор", view.DancerLabel.Text);
            });
        }

        /// <summary>(б) Стрелка: размеры 14 на 20 и поворот по раскладке — угол
        /// CameraRing.DancerGazeDeg - 270, центр поворота в середине стрелки.</summary>
        [Fact]
        public void Build_ArrowSizeAndRotationFollowLayout()
        {
            Run((_, view) =>
            {
                Assert.Equal(14, view.Arrow.Width);
                Assert.Equal(20, view.Arrow.Height);
                var rotate = Assert.IsType<RotateTransform>(view.Arrow.RenderTransform);
                Assert.Equal(CameraRing.DancerGazeDeg - 270.0, rotate.Angle);
                Assert.Equal(new Point(0.5, 0.5), view.Arrow.RenderTransformOrigin);
            });
        }

        /// <summary>(в) Позиции на холсте: стрелка по центру выше середины
        /// (CameraRing.CenterX - 7, CenterY - 24), подпись во всю ширину холста ниже.</summary>
        [Fact]
        public void Build_PlacesArrowAndLabelOnRingCanvas()
        {
            Run((angleRing, view) =>
            {
                Assert.Equal(CameraRing.CenterX - 7, Canvas.GetLeft(view.Arrow));
                Assert.Equal(CameraRing.CenterY - 24, Canvas.GetTop(view.Arrow));
                Assert.Equal(0, Canvas.GetLeft(view.DancerLabel));
                Assert.Equal(CameraRing.CenterY + 2, Canvas.GetTop(view.DancerLabel));
                Assert.Equal(CameraRing.CanvasW, view.DancerLabel.Width);
                Assert.Equal(TextAlignment.Center, view.DancerLabel.TextAlignment);
            });
        }

        /// <summary>(г) Подсказка стрелки и подписи равна словарю меток окна
        /// CameraRingView.ArrowToolTip (регрессия К16-cat1 сверяет по ней).</summary>
        [Fact]
        public void Build_ToolTipsComeFromSharedLabel()
        {
            Run((_, view) =>
            {
                Assert.Equal(CameraRingView.ArrowToolTip, view.Arrow.ToolTip);
                Assert.Equal(CameraRingView.ArrowToolTip, view.DancerLabel.ToolTip);
            });
        }

        /// <summary>(д) Стрелка — не кнопка: проверка регрессии читает её как
        /// FrameworkElement и ожидает Path (К16-cat1).</summary>
        [Fact]
        public void Build_ArrowIsPathNotButton()
        {
            Run((_, view) =>
            {
                FrameworkElement element = view.Arrow;
                Assert.IsType<Path>(element);
                Assert.IsNotAssignableFrom<Button>(element);
            });
        }

        /// <summary>(е) Кисть текста приходит параметром: и стрелка, и подпись
        /// залиты переданной кистью (у окна это статическая Text).</summary>
        [Fact]
        public void Build_UsesPassedTextBrush()
        {
            Run((_, view) =>
            {
                var brush = Brushes.White;
                Assert.Equal(brush, view.Arrow.Fill);
                Assert.Equal(brush, view.DancerLabel.Foreground);
            });
        }
    }
}

// T111f8pg3: безоконные проверки подвида экрана полной настройки сцены (S112, S113, T110s2):
// кружки и кольцо в слое точек, слой в ряду 0 с охватом 6, экран в корневой сетке, рамка
// с макетом, колонка текста, панель места, панель пары. Поток STA (StaRunner), окно
// не создаётся — как в TutorialViewTests.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид экрана полной настройки сцены (T111f8pg3): построение и размещения.</summary>
    public class SceneSetupViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся;
        /// родитель и готовые элементы приходят параметрами.</summary>
        private static void Run(Action<SceneSetupView, RootGrid, TextBlock, TextBlock, TextBlock, TextBlock, TextBlock, StackPanel> body)
        {
            StaRunner.Run(() =>
            {
                var root = new RootGrid();
                var hint = new TextBlock();
                var counter = new TextBlock();
                var result = new TextBlock();
                var placeTitle = new TextBlock();
                var placeRemaining = new TextBlock();
                var topStrip = new StackPanel();
                var view = new SceneSetupView(root, hint, counter, result, placeTitle, placeRemaining, topStrip);
                body(view, root, hint, counter, result, placeTitle, placeRemaining, topStrip);
            });
        }

        /// <summary>(а) Шаг показов: пять кружков в слое точек, за ними контур кольца
        /// и кольцо (S112, T110s2).</summary>
        [Fact]
        public void Build_PointsLayerHoldsFiveDotsThenRingTrackAndRing()
        {
            Run((view, root, hint, counter, result, placeTitle, placeRemaining, topStrip) =>
            {
                Assert.Equal(7, view.PointsLayer.Children.Count);
                for (var i = 0; i < 5; i++)
                {
                    var dot = Assert.IsType<Ellipse>(view.PointsLayer.Children[i]);
                    Assert.Same(view.Dots[i], view.PointsLayer.Children[i]);
                    Assert.Equal(24, dot.Width);
                }

                Assert.Same(view.RingTrack, view.PointsLayer.Children[5]);
                Assert.Same(view.Ring, view.PointsLayer.Children[6]);
            });
        }

        /// <summary>(б) Слой точек в ряду 0 с охватом 6 и скрыт до шага показов.</summary>
        [Fact]
        public void Build_PointsLayerSitsInRowZeroWithSpanSix()
        {
            Run((view, root, hint, counter, result, placeTitle, placeRemaining, topStrip) =>
            {
                Assert.Equal(0, Grid.GetRow(view.PointsLayer));
                Assert.Equal(6, Grid.GetRowSpan(view.PointsLayer));
                Assert.Equal(Visibility.Hidden, view.PointsLayer.Visibility);
            });
        }

        /// <summary>(в) Экран настройки в корневой сетке в ряду 0 с охватом 5 и без целей
        /// жеста (нажатия идут сквозь).</summary>
        [Fact]
        public void Build_ScreenSitsInRootRowZeroWithSpanFiveWithoutHitTargets()
        {
            Run((view, root, hint, counter, result, placeTitle, placeRemaining, topStrip) =>
            {
                Assert.Single(root.Children);
                Assert.Same(view.Screen, root.Children[0]);
                Assert.Equal(0, Grid.GetRow(view.Screen));
                Assert.Equal(5, Grid.GetRowSpan(view.Screen));
                Assert.False(view.Screen.IsHitTestVisible);
            });
        }

        /// <summary>(г) Рамка держит макет: скруглённый бордюр и зазор до колонки текста.</summary>
        [Fact]
        public void Build_FrameHoldsLayout()
        {
            Run((view, root, hint, counter, result, placeTitle, placeRemaining, topStrip) =>
            {
                Assert.Same(view.Layout, view.Frame.Child);
                Assert.Equal(6, view.Frame.CornerRadius.TopLeft);
                Assert.Equal(new Thickness(0, 0, 16, 0), view.Frame.Margin);
            });
        }

        /// <summary>(д) Колонка текста содержит подсказку, счётчик, результат и блок
        /// инструкций; в блоке три строки (S130, T110af3a).</summary>
        [Fact]
        public void Build_TextColumnHoldsHintCounterResultAndLowInstructions()
        {
            Run((view, root, hint, counter, result, placeTitle, placeRemaining, topStrip) =>
            {
                Assert.Equal(4, view.Texts.Children.Count);
                Assert.Same(hint, view.Texts.Children[0]);
                Assert.Same(counter, view.Texts.Children[1]);
                Assert.Same(result, view.Texts.Children[2]);
                Assert.Same(view.LowInstructions, view.Texts.Children[3]);
                Assert.Equal(TextWrapping.Wrap, hint.TextWrapping);
                Assert.Equal(3, view.LowInstructions.Children.Count);
                Assert.Equal(3, view.LowInstructionLines.Length);
            });
        }

        /// <summary>(е) Панель места содержит заголовок и остаток; заголовок переносит строки.</summary>
        [Fact]
        public void Build_PlacePanelHoldsTitleAndRemaining()
        {
            Run((view, root, hint, counter, result, placeTitle, placeRemaining, topStrip) =>
            {
                Assert.Equal(2, view.PlacePanel.Children.Count);
                Assert.Same(placeTitle, view.PlacePanel.Children[0]);
                Assert.Same(placeRemaining, view.PlacePanel.Children[1]);
                Assert.Equal(TextWrapping.Wrap, placeTitle.TextWrapping);
            });
        }

        /// <summary>(ж) Панель пары держит рамку и колонку текста, стоит первой на экране
        /// настройки и не даёт целей жеста (T109t4).</summary>
        [Fact]
        public void Build_PairPanelHoldsFrameAndTextColumn()
        {
            Run((view, root, hint, counter, result, placeTitle, placeRemaining, topStrip) =>
            {
                var pair = view.Pair;
                Assert.Same(view.Screen.Children[0], pair);
                Assert.Same(view.Frame, pair.Children[0]);
                Assert.Same(view.Texts, pair.Children[1]);
                Assert.Equal(Orientation.Horizontal, pair.Orientation);
                Assert.False(pair.IsHitTestVisible);
            });
        }
    }
}

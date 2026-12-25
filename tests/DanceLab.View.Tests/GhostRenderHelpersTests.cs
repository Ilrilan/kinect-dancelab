using System.Windows;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты чистых помощников отрисовки GhostRenderHelpers (T111f8ea2): Quad покрывает все
    /// четыре угла, ConeGeometry замораживается, вырожденный случай (концы совпали) даёт окружность
    /// максимального радиуса, горизонтальная капсула равных радиусов даёт границы сегмент плюс радиусы
    /// концов, MakeText измеряет непустой текст, TextOnPill рисует подложку с полями 8/4 вокруг текста.
    /// DrawingContext создаётся через DrawingVisual.RenderOpen в StaRunner: WPF требует STA, окно не
    /// создаётся и не показывается.
    /// </summary>
    public class GhostRenderHelpersTests
    {
        [Fact]
        public void Quad_CoversAllFourCorners()
        {
            var q = GhostRenderHelpers.Quad(new Point(0, 0), new Point(10, 0), new Point(10, 6), new Point(0, 6));
            Assert.Equal(new Rect(0, 0, 10, 6), q.Bounds);
        }

        [Fact]
        public void ConeGeometry_IsFrozen()
        {
            var g = GhostRenderHelpers.ConeGeometry(new Point(0, 0), new Point(10, 0), 2, 1);
            Assert.True(g.IsFrozen);
        }

        [Fact]
        public void ConeGeometry_DegenerateBecomesCircleOfMaxRadius()
        {
            var g = GhostRenderHelpers.ConeGeometry(new Point(5, 5), new Point(5, 5), 3, 1);
            Assert.Equal(new Rect(2, 2, 6, 6), g.Bounds);
        }

        [Fact]
        public void ConeGeometry_CapsuleBoundsForEqualRadii()
        {
            var g = GhostRenderHelpers.ConeGeometry(new Point(0, 0), new Point(20, 0), 2, 2);
            Assert.Equal(new Rect(-2, -2, 24, 4), g.Bounds);
        }

        [Fact]
        public void MakeText_MeasuresNonEmptyText()
        {
            var text = GhostRenderHelpers.MakeText("сцена 3D", 13, new SolidColorBrush(Colors.Gray), 1.0);
            Assert.True(text.Width > 0);
            Assert.True(text.Height > 0);
        }

        [Fact]
        public void TextOnPill_DrawsPillAroundText()
        {
            Rect bounds = Rect.Empty;
            double textWidth = 0;
            double textHeight = 0;
            StaRunner.Run(() =>
            {
                var text = GhostRenderHelpers.MakeText("пол", 11, new SolidColorBrush(Colors.Gray), 1.0);
                textWidth = text.Width;
                textHeight = text.Height;
                var visual = new DrawingVisual();
                using (var dc = visual.RenderOpen())
                {
                    GhostRenderHelpers.TextOnPill(dc, text, 20, 10);
                }

                bounds = visual.ContentBounds;
            });

            Assert.Equal(new Rect(12, 6, textWidth + 16, textHeight + 8), bounds);
        }
    }
}

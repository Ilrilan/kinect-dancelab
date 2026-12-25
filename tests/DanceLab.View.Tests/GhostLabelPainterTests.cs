using System.Windows;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты подписей сцены GhostLabelPainter (T111f8ea3): выключенный флаг не рисует ничего,
    /// включённый кладёт пилюлю «пол» прижатой к левому краю (поле 8: левый край 4) и заголовок панели
    /// к правому верхнему углу (правый край пилюли совпадает с краем панели), подпись «пол» стоит на
    /// высоте проекции цели камеры. DrawingContext — DrawingVisual.RenderOpen в StaRunner, окно не
    /// создаётся и не показывается.
    /// </summary>
    public class GhostLabelPainterTests
    {
        private static readonly GhostSceneView Scene = new GhostSceneView();

        [Fact]
        public void DrawLabels_WithLabelsOffDrawsNothing()
        {
            Rect bounds = Rect.Empty;
            StaRunner.Run(() =>
            {
                var visual = new DrawingVisual();
                using (var dc = visual.RenderOpen())
                {
                    GhostLabelPainter.DrawLabels(dc, 400, 200, 150, 100, false, 0.0, 0, 0, 1.0, Scene);
                }

                bounds = visual.ContentBounds;
            });

            Assert.True(bounds.IsEmpty);
        }

        [Fact]
        public void DrawLabels_PillsHugPanelEdges()
        {
            Rect bounds = Rect.Empty;
            StaRunner.Run(() =>
            {
                var visual = new DrawingVisual();
                using (var dc = visual.RenderOpen())
                {
                    GhostLabelPainter.DrawLabels(dc, 400, 200, 150, 100, true, 0.0, 0, 0, 1.0, Scene);
                }

                bounds = visual.ContentBounds;
            });

            // текст «пол» на x = 12, подложка с левым полем 8 → левый край 4; заголовок прижат вправо,
            // его подложка (правое поле 8 вокруг текста на w - width - 8) заканчивается ровно на краю панели
            Assert.Equal(4, bounds.Left, 6);
            Assert.Equal(400, bounds.Right, 6);
        }

        [Fact]
        public void DrawLabels_FloorLabelSitsAtTargetProjection()
        {
            Rect bounds = Rect.Empty;
            double floorY = 0;
            double textHeight = 0;
            StaRunner.Run(() =>
            {
                var visual = new DrawingVisual();
                using (var dc = visual.RenderOpen())
                {
                    GhostLabelPainter.DrawLabels(dc, 400, 200, 150, 100, true, 0.0, 0, 0, 1.0, Scene);
                }

                bounds = visual.ContentBounds;
                floorY = Scene.Project(0, 0, 0, 200, 150, 100).Y;
                textHeight = GhostRenderHelpers.MakeText("пол", 11, new SolidColorBrush(Colors.Gray), 1.0).Height;
            });

            // подпись «пол» на 16 px выше проекции цели; подложка: верх на 4 выше текста,
            // низ на 4 ниже → нижний край содержимого floorY - 12 + textHeight
            Assert.Equal(floorY - 12 + textHeight, bounds.Bottom, 6);
        }
    }
}

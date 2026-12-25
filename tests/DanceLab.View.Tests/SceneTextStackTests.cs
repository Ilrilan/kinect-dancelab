// T111f8ea5: тесты вынесенного текстового стека SceneTextStack (из SceneCanvas.cs): замер
// FormattedText по DPI владельца, пилюля-подложка подписи и прямая отрисовка текста.
// Текст рисуется в DrawingContext от DrawingVisual без окна, в STA-потоке StaRunner.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneTextStackTests
    {
        private static (List<GeometryDrawing> geometry, List<GlyphRunDrawing> glyphs) Draw(Action<DrawingContext> draw)
        {
            var visual = new DrawingVisual();
            using (var dc = visual.RenderOpen())
            {
                draw(dc);
            }

            var geometry = new List<GeometryDrawing>();
            var glyphs = new List<GlyphRunDrawing>();
            Collect(VisualTreeHelper.GetDrawing(visual), geometry, glyphs); // DrawText кладёт текст в вложенную DrawingGroup
            return (geometry, glyphs);
        }

        private static void Collect(DrawingGroup group, List<GeometryDrawing> geometry, List<GlyphRunDrawing> glyphs)
        {
            foreach (var child in group.Children)
            {
                if (child is GeometryDrawing g)
                {
                    geometry.Add(g);
                }

                if (child is GlyphRunDrawing t)
                {
                    glyphs.Add(t);
                }

                if (child is DrawingGroup nested)
                {
                    Collect(nested, geometry, glyphs);
                }
            }
        }

        [Fact]
        public void MakeText_MeasuresCyrillicText()
        {
            StaRunner.Run(() =>
            {
                var stack = new SceneTextStack(new DrawingVisual());
                var ft = stack.MakeText("Вращение", 13, Brushes.Gray);
                Assert.True(ft.Width > 0);
                Assert.True(ft.Height >= 13);
            });
        }

        [Fact]
        public void MakeText_WidthGrowsWithFontSize()
        {
            StaRunner.Run(() =>
            {
                var stack = new SceneTextStack(new DrawingVisual());
                var small = stack.MakeText("Вращение", 12, Brushes.Gray);
                var big = stack.MakeText("Вращение", 24, Brushes.Gray);
                Assert.True(big.Width > small.Width);
            });
        }

        [Fact]
        public void Caption_DrawsPillUnderText()
        {
            StaRunner.Run(() =>
            {
                var stack = new SceneTextStack(new DrawingVisual());
                var ft = stack.MakeText("пол", 11, Brushes.Gray);
                var (geometry, glyphs) = Draw(dc => stack.Caption(dc, ft, 12, 10));
                var pill = Assert.Single(geometry); // скруглённая пилюля-подложка
                Assert.Single(glyphs); // один глиф-рун
                Assert.Equal(ft.Width + 16, pill.Geometry.Bounds.Width, 3); // подложка шире текста
            });
        }

        [Fact]
        public void Text_DrawsMeasuredGlyphRun()
        {
            StaRunner.Run(() =>
            {
                var stack = new SceneTextStack(new DrawingVisual());
                var (geometry, glyphs) = Draw(dc => stack.Text(dc, "пол 1.25 м", 6, 10, 11, Brushes.Green));
                Assert.Empty(geometry); // прямой текст без подложки
                Assert.Single(glyphs); // один глиф-рун
                Assert.Equal("пол 1.25 м", string.Join(string.Empty, glyphs[0].GlyphRun.Characters));
            });
        }
    }
}

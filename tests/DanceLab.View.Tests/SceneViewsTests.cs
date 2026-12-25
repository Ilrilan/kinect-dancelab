// T111f8ea5: тесты вынесенных видов спереди и сверху SceneViews (из SceneCanvas.cs): состав
// сетки, линия и подпись пола, точка сенсора, привязка скелета к координатам вида и знак
// экранного x. Рисование идёт в DrawingContext от DrawingVisual без окна, в STA-потоке
// StaRunner; подписи рисует SceneTextStack (DrawText кладёт текст в вложенную DrawingGroup).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using DanceLab.Core.Reconstruction;
using DanceLab.View;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneViewsTests
    {
        private static Pen GridPen()
        {
            return new Pen(Brushes.DimGray, 1);
        }

        private static ReconstructedPose Pose(params ReconstructedJoint[] joints)
        {
            return new ReconstructedPose(0, joints);
        }

        private static Action<DrawingContext, string, double, double, double, Brush> TextDraw(SceneTextStack text)
        {
            return (dc2, t, x, y, size, b) => text.Text(dc2, t, x, y, size, b);
        }

        private static (List<GeometryDrawing> geometry, List<GlyphRunDrawing> glyphs) Draw(Action<DrawingContext> draw)
        {
            var visual = new DrawingVisual();
            using (var dc = visual.RenderOpen())
            {
                draw(dc);
            }

            var geometry = new List<GeometryDrawing>();
            var glyphs = new List<GlyphRunDrawing>();
            Collect(VisualTreeHelper.GetDrawing(visual), geometry, glyphs);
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

        private static LineGeometry LastLine(List<GeometryDrawing> geometry)
        {
            LineGeometry? line = null;
            foreach (var g in geometry)
            {
                if (g.Geometry is LineGeometry lg)
                {
                    line = lg; // скелет рисуется последним: последняя линия это кость корень-грудь
                }
            }

            Assert.NotNull(line);
            return line!;
        }

        [Fact]
        public void DrawFront_BuildsGridWithoutFloor()
        {
            StaRunner.Run(() =>
            {
                var text = new SceneTextStack(new DrawingVisual());
                var (geometry, glyphs) = Draw(dc => SceneViews.DrawFront(
                    dc, 300, 300, 0.0, false, Array.Empty<(int, ReconstructedPose)>(), Topology.Kinect,
                    GridPen(), Brushes.DimGray, TextDraw(text)));
                Assert.Equal(9, geometry.Count); // 7 вертикалей x и 2 горизонтали до пола
                Assert.Equal(3, glyphs.Count); // метки «0 м», «1 м», «2 м»; «3 м» у нижней кромки пропущена
            });
        }

        [Fact]
        public void DrawFront_ReadyFloorAddsLineAndLabel()
        {
            StaRunner.Run(() =>
            {
                var text = new SceneTextStack(new DrawingVisual());
                var (geometry, glyphs) = Draw(dc => SceneViews.DrawFront(
                    dc, 300, 300, 1.25, true, Array.Empty<(int, ReconstructedPose)>(), Topology.Kinect,
                    GridPen(), Brushes.DimGray, TextDraw(text)));
                Assert.Equal(9, geometry.Count); // 7 вертикалей + 1 горизонталь + линия пола
                var label = Assert.Single(glyphs); // нулевая метка под зелёной подписью и низкие метки пропущены
                Assert.Equal("пол 1.25 м", string.Join(string.Empty, label.GlyphRun.Characters));
            });
        }

        [Fact]
        public void DrawTop_BuildsGridAndSensorDot()
        {
            StaRunner.Run(() =>
            {
                var text = new SceneTextStack(new DrawingVisual());
                var (geometry, glyphs) = Draw(dc => SceneViews.DrawTop(
                    dc, 300, 300, Array.Empty<(int, ReconstructedPose)>(), Topology.Kinect,
                    GridPen(), Brushes.DimGray, TextDraw(text)));
                Assert.Equal(12, geometry.Count); // 6 горизонталей + 5 вертикалей + точка сенсора
                Assert.Equal(7, glyphs.Count); // 6 меток «N м» и «сенсор»
            });
        }

        [Fact]
        public void DrawTop_MapsJointDepthUpwards()
        {
            StaRunner.Run(() =>
            {
                var text = new SceneTextStack(new DrawingVisual());
                var pose = Pose(
                    new ReconstructedJoint("SpineBase", 0, 0, 1, JointOrigin.Measured, 1.0),
                    new ReconstructedJoint("SpineMid", 0, 0, 1.5, JointOrigin.Measured, 1.0));
                var (geometry, _) = Draw(dc => SceneViews.DrawTop(
                    dc, 300, 300, new List<(int, ReconstructedPose)> { (0, pose) }, Topology.Kinect,
                    GridPen(), Brushes.DimGray, TextDraw(text)));
                Assert.Equal(15, geometry.Count); // сетка и сенсор 12 + кость + 2 точки суставов
                var line = LastLine(geometry);
                Assert.Equal(150.0, line.StartPoint.X, 3); // x = 0 у корня: центр холста при знаке Kinect
                Assert.Equal(228.0, line.StartPoint.Y, 3); // глубина z = 1 м: 280 - 1 * 52
                Assert.Equal(202.0, line.EndPoint.Y, 3); // глубина z = 1.5 м: 280 - 1.5 * 52
            });
        }

        [Fact]
        public void DrawFront_MapsJointXWithKinectSign()
        {
            StaRunner.Run(() =>
            {
                var text = new SceneTextStack(new DrawingVisual());
                var pose = Pose(
                    new ReconstructedJoint("SpineBase", 1, 0, 0, JointOrigin.Measured, 1.0),
                    new ReconstructedJoint("SpineMid", 1, 1, 0, JointOrigin.Measured, 1.0));
                var (geometry, _) = Draw(dc => SceneViews.DrawFront(
                    dc, 300, 300, 0.0, false, new List<(int, ReconstructedPose)> { (0, pose) }, Topology.Kinect,
                    GridPen(), Brushes.DimGray, TextDraw(text)));
                Assert.Equal(12, geometry.Count); // сетка 9 + кость + 2 точки суставов
                var line = LastLine(geometry);
                Assert.Equal(56.25, line.StartPoint.X, 3); // x = 1 м слева от центра: знак Kinect −1
                Assert.Equal(258.0, line.StartPoint.Y, 3); // пол на высоте 0: 300 * 0.86
                Assert.Equal(164.25, line.EndPoint.Y, 3); // высота y = 1 м: 258 - 1 * 93.75
            });
        }
    }
}

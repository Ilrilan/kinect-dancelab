// T111f8ea5: тесты вынесенного сборщика фигур аксонометрии AxonSceneShapes (из SceneCanvas.cs):
// сетка пола пустой сцены, рамка и подпись телевизора, пирамида сенсора, фигура игрока,
// скелет человека в sink и поворот вида. Перья создаются в STA-потоке StaRunner.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class AxonSceneShapesTests
    {
        private static ReconstructedJoint J(string name, double x, double y, JointOrigin origin)
        {
            return new ReconstructedJoint(name, x, y, 0, origin, 1.0);
        }

        private static ReconstructedPose Pose(params ReconstructedJoint[] joints)
        {
            return new ReconstructedPose(0, joints);
        }

        private static Pen GridPen()
        {
            return new Pen(Brushes.DimGray, 1);
        }

        private static List<AxonShape> Collect(
            double yawDeg,
            ScreenPlane? screen = null,
            FloorInfo? floor = null,
            Vec3? playerStart = null,
            IReadOnlyList<string>? sensors = null,
            IReadOnlyList<(int id, ReconstructedPose pose)>? users = null)
        {
            return AxonSceneShapes.Collect(
                1.0, 400, 400, yawDeg, 22.0, screen, floor, playerStart, double.NaN,
                sensors ?? Array.Empty<string>(), users ?? Array.Empty<(int, ReconstructedPose)>(),
                GridPen(), (dc, t, x, y, s, b) => { });
        }

        [Fact]
        public void Collect_EmptySceneBuildsFloorGrid()
        {
            StaRunner.Run(() =>
            {
                var shapes = Collect(32.0);
                Assert.Equal(15, shapes.Count); // 7 вертикалей x = -3..3 и 8 горизонталей z = -3..4
                Assert.All(shapes, s => Assert.Equal(AxonShapeKind.Line, s.Kind));
            });
        }

        [Fact]
        public void Collect_ScreenAddsClosedFrameAndLabel()
        {
            StaRunner.Run(() =>
            {
                var shapes = Collect(32.0, screen: new ScreenPlane(new Vec3(0.0, 0.0, 2.5), 0.0, 0.0, 1.44, 0.81));
                Assert.Equal(20, shapes.Count); // сетка 15 + замкнутая рамка 4 линии + подпись диагонали
                var label = Assert.Single(shapes, s => s.Kind == AxonShapeKind.Label);
                Assert.Contains("Телевизор", label.Text); // подпись с диагональю экрана
            });
        }

        [Fact]
        public void Collect_SensorAddsDotLabelAndPyramid()
        {
            StaRunner.Run(() =>
            {
                var shapes = Collect(32.0, sensors: new[] { "kinect" });
                Assert.Equal(25, shapes.Count); // сетка 15 + 8 рёбер пирамиды + точка сенсора + подпись
                Assert.Contains(shapes, s => s.Kind == AxonShapeKind.Ellipse && s.R == 4); // точка у нуля сенсора
                Assert.Contains(shapes, s => s.Kind == AxonShapeKind.Label && s.Text == "Сенсор");
            });
        }

        [Fact]
        public void Collect_PlayerAddsStickFigureWithHeadDot()
        {
            StaRunner.Run(() =>
            {
                var shapes = Collect(32.0, floor: new FloorInfo(1.2, 0.0, 0.0), playerStart: new Vec3(0.0, 1.0, 2.0));
                Assert.Equal(21, shapes.Count); // сетка 15 + 5 линий фигуры + голова
                Assert.Equal(1, Count(shapes, s => s.Kind == AxonShapeKind.Ellipse));
                Assert.Contains(shapes, s => s.Kind == AxonShapeKind.Ellipse && s.R == 6); // голова игрока
            });
        }

        [Fact]
        public void Collect_UserSkeletonGoesToSinkWithIdLabel()
        {
            StaRunner.Run(() =>
            {
                var pose = Pose(J("SpineBase", 0, 0, JointOrigin.Measured), J("SpineMid", 0, 1, JointOrigin.Measured));
                var shapes = Collect(32.0, users: new List<(int, ReconstructedPose)> { (0, pose) });
                Assert.Equal(16, Count(shapes, s => s.Kind == AxonShapeKind.Line)); // сетка 15 + кость
                Assert.Equal(2, Count(shapes, s => s.Kind == AxonShapeKind.Ellipse)); // точки измерённых суставов
                var label = Assert.Single(shapes, s => s.Kind == AxonShapeKind.Label);
                Assert.Equal("id 0", label.Text);
            });
        }

        [Fact]
        public void Collect_YawRotatesProjection()
        {
            StaRunner.Run(() =>
            {
                var yaw0 = Collect(0.0);
                var yaw32 = Collect(32.0);
                // последняя горизонталь сетки: B = проекция (3, 0, 4), азимут меняет точку
                Assert.NotEqual(yaw0[14].B, yaw32[14].B);
            });
        }

        private static int Count(List<AxonShape> shapes, Func<AxonShape, bool> predicate)
        {
            var n = 0;
            foreach (var s in shapes)
            {
                if (predicate(s))
                {
                    n++;
                }
            }

            return n;
        }
    }
}

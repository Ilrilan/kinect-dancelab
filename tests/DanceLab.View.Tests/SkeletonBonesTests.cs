// T111f8ea4: тесты вынесенного отрисовщика скелета SkeletonBones (из SceneCanvas.cs):
// сбор фигур в приёмник sink без окна, цвет костей по id, золото достроенных суставов,
// пропуск Invalid и подпись id у корня. Перья и кисти создаются в STA-потоке StaRunner
// и принадлежат ему, поэтому и рисование, и утверждения идут внутри одного Run.
// Отрисовка в DrawingContext без окна не проверяется.

using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SkeletonBonesTests
    {
        private static ReconstructedJoint J(string name, double x, double y, JointOrigin origin)
        {
            return new ReconstructedJoint(name, x, y, 0, origin, 1.0);
        }

        private static ReconstructedPose Pose(params ReconstructedJoint[] joints)
        {
            return new ReconstructedPose(0, joints);
        }

        private static List<AxonShape> Sink(int id, ReconstructedPose pose)
        {
            var sink = new List<AxonShape>();
            SkeletonBones.Draw(null, id, pose, j => new Point(j.X, j.Y), sink, (dc, t, x, y, s, b) => { });
            return sink;
        }

        [Fact]
        public void Draw_SinkBuildsBoneLineForMeasuredPair()
        {
            StaRunner.Run(() =>
            {
                var sink = Sink(0, Pose(J("SpineBase", 10, 20, JointOrigin.Measured), J("SpineMid", 10, 30, JointOrigin.Measured)));
                var line = Assert.Single(sink, s => s.Kind == AxonShapeKind.Line);
                Assert.Equal(new Point(10, 20), line.A);
                Assert.Equal(new Point(10, 30), line.B);
                Assert.Equal(3, line.Pen.Thickness);
            });
        }

        [Fact]
        public void Draw_MeasuredBoneUsesPersonColorById()
        {
            StaRunner.Run(() =>
            {
                var sink = Sink(0, Pose(J("SpineBase", 0, 0, JointOrigin.Measured), J("SpineMid", 0, 1, JointOrigin.Measured)));
                var line = Assert.Single(sink, s => s.Kind == AxonShapeKind.Line);
                var brush = Assert.IsType<SolidColorBrush>(line.Pen.Brush);
                Assert.Equal(Color.FromRgb(0x64, 0xb5, 0xf6), brush.Color); // палитра id 0
            });
        }

        [Fact]
        public void Draw_ReconstructedJointMakesGoldBone()
        {
            StaRunner.Run(() =>
            {
                var sink = Sink(2, Pose(J("SpineBase", 0, 0, JointOrigin.Measured), J("SpineMid", 0, 1, JointOrigin.Reconstructed)));
                var line = Assert.Single(sink, s => s.Kind == AxonShapeKind.Line);
                var brush = Assert.IsType<SolidColorBrush>(line.Pen.Brush);
                Assert.Equal(Colors.Gold, brush.Color); // достроенная кость — золотая (S16)
            });
        }

        [Fact]
        public void Draw_InvalidJointsAreSkipped()
        {
            StaRunner.Run(() =>
            {
                var sink = Sink(0, Pose(J("SpineBase", 0, 0, JointOrigin.Invalid), J("SpineMid", 0, 1, JointOrigin.Measured)));
                Assert.DoesNotContain(sink, s => s.Kind == AxonShapeKind.Line);
                Assert.DoesNotContain(sink, s => s.Kind == AxonShapeKind.Label); // корень Invalid: ни кости, ни подписи id
            });
        }

        [Fact]
        public void Draw_MeasuredJointsGetColorDots()
        {
            StaRunner.Run(() =>
            {
                var sink = Sink(1, Pose(J("SpineBase", 5, 5, JointOrigin.Measured), J("SpineMid", 5, 6, JointOrigin.Measured)));
                var dots = new List<AxonShape>();
                foreach (var s in sink)
                {
                    if (s.Kind == AxonShapeKind.Ellipse)
                    {
                        dots.Add(s);
                    }
                }

                Assert.Equal(2, dots.Count);
                foreach (var dot in dots)
                {
                    Assert.Equal(3, dot.R);
                    var brush = Assert.IsType<SolidColorBrush>(dot.Pen!.Brush);
                    Assert.Equal(Color.FromRgb(0xff, 0xb7, 0x4d), brush.Color); // палитра id 1
                }
            });
        }

        [Fact]
        public void Draw_ReconstructedJointGetsGoldRing()
        {
            StaRunner.Run(() =>
            {
                var sink = Sink(0, Pose(J("SpineBase", 0, 0, JointOrigin.Measured), J("SpineMid", 0, 1, JointOrigin.Extrapolated)));
                Assert.Contains(sink, s => s.Kind == AxonShapeKind.Ellipse && s.R == 4
                    && ((SolidColorBrush)s.Pen!.Brush).Color == Colors.Gold); // кольцо достроенного сустава
            });
        }

        [Fact]
        public void Draw_IdLabelAddedToSink()
        {
            StaRunner.Run(() =>
            {
                var sink = Sink(7, Pose(J("SpineBase", 30, 40, JointOrigin.Measured)));
                var label = Assert.Single(sink, s => s.Kind == AxonShapeKind.Label);
                Assert.Equal("id 7", label.Text);
                Assert.Equal(new Point(38, 32), label.A); // у корня со сдвигом (+8, -8)
            });
        }

        [Fact]
        public void Draw_PersonColorWrapsByModulo()
        {
            StaRunner.Run(() =>
            {
                // id -1: ((−1 mod 4) + 4) mod 4 = 3 — четвёртый цвет палитры
                var sink = Sink(-1, Pose(J("SpineBase", 0, 0, JointOrigin.Measured), J("SpineMid", 0, 1, JointOrigin.Measured)));
                var line = Assert.Single(sink, s => s.Kind == AxonShapeKind.Line);
                var brush = Assert.IsType<SolidColorBrush>(line.Pen.Brush);
                Assert.Equal(Color.FromRgb(0xba, 0x68, 0xc8), brush.Color);
            });
        }
    }
}

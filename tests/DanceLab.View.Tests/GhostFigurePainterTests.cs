using System;
using System.Windows;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты фигуры призрака GhostFigurePainter (T111f8ea3): DrawGhost на нулевой позе рисует
    /// торс, позвоночник и голову (содержимое непустое), массив отклонений не ломает отрисовку, стрелка
    /// направления при heading pi/2 (перед фигуры +X) выходит вперёд и раздвигает правый край содержимого.
    /// DrawingContext — DrawingVisual.RenderOpen в StaRunner, окно не создаётся и не показывается.
    /// </summary>
    public class GhostFigurePainterTests
    {
        private static readonly GhostLengths Unit = GhostLengths.FromLeg(1.0);
        private static readonly GhostSceneView Scene = new GhostSceneView();

        private static CanonicalFrame ZeroFrame(double heading = 0)
        {
            return new CanonicalFrame(0.0, new double[24], new bool[8], 0, 0, 0, 0, 0, 0, heading);
        }

        private static Rect Draw(double heading, double[]? deviation, bool showArrow)
        {
            Rect bounds = Rect.Empty;
            StaRunner.Run(() =>
            {
                var visual = new DrawingVisual();
                using (var dc = visual.RenderOpen())
                {
                    GhostFigurePainter.DrawGhost(dc, ZeroFrame(heading), GhostSkin.ReferenceColor, GhostSkin.ReferenceSkin,
                            deviation, 1.0, 200, 150, 100, 0.0, Unit, Scene, showArrow);
                }

                bounds = visual.ContentBounds;
            });

            return bounds;
        }

        [Fact]
        public void DrawGhost_ZeroPoseRecordsTorsoHeadAndSpine()
        {
            var bounds = Draw(0.0, null, showArrow: false);
            Assert.False(bounds.IsEmpty);
            Assert.True(bounds.Width > 0);
            Assert.True(bounds.Height > 0);
        }

        [Fact]
        public void DrawGhost_DeviationArrayPaintsWithoutErrors()
        {
            var deviation = new double[8];
            for (var i = 0; i < deviation.Length; i++)
            {
                deviation[i] = 0.3;
            }

            var bounds = Draw(0.0, deviation, showArrow: false);
            Assert.False(bounds.IsEmpty);
            Assert.True(bounds.Width > 0);
        }

        [Fact]
        public void DrawGhost_DirectionArrowExtendsBoundsForward()
        {
            // перед фигуры по экранной горизонтали камеры: heading = фронт сцены + pi/2
            // (FwdH повёрнут на heading от +Z, экранная ось H повёрнута на yaw + фронт),
            // тогда стрелка от проекции корня вперёд по heading раздвигает границы по ширине
            var heading = GhostPoseSolver.StageFrontOffsetRad + (Math.PI / 2);
            var withoutArrow = Draw(heading, null, showArrow: false);
            var withArrow = Draw(heading, null, showArrow: true);
            Assert.True(withArrow.Width > withoutArrow.Width);
        }
    }
}

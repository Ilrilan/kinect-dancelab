using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Наведение в точку окна (S127): курсор стоит в точке при трёх сдвигах человека.</summary>
    public class PointingRayPointAtTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        /// <summary>Окно регрессий, пиксели (как в GestureTests).</summary>
        private const double WindowW = 1320.0;

        private const double WindowH = 780.0;

        /// <summary>
        /// PointAt в точку окна кадрами шагом 1/30 с: при сдвигах демо-человека 0, −0,6 и +0,6
        /// метра курсор стоит в этой точке в пределах 3 пикселей; правая рука позы направлена
        /// к экрану (условие Directed по плечу и запястью), левая — нет.
        /// </summary>
        [Fact]
        public void PointAt_ThreeShifts_CursorOnPointAndDirectedRightOnly()
        {
            const double aimX = 950.0;
            const double aimY = 280.0;
            foreach (var shiftXM in new[] { 0.0, -0.6, 0.6 })
            {
                var pose = GestureDemo.PointAt(aimX, aimY, WindowW, WindowH, shiftXM);
                AssertDirectedToScreen(pose, "shift " + shiftXM.ToString("0.0", CultureInfo.InvariantCulture));

                var tracker = new GestureTracker();
                GestureFrame frame = default!;
                for (var i = 0; i < 9; i++)
                {
                    frame = tracker.Update(i * Step, pose);
                }

                Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
                Assert.True(frame.Pointing.Directed, "Directed при сдвиге " + shiftXM.ToString("0.0", CultureInfo.InvariantCulture));
                var ray = new AimRay(frame.Pointing.Origin, (frame.Pointing.Tip - frame.Pointing.Origin).Normalized());
                var cursor = GestureMath.ToScreen(ray, GestureDemo.Scene, WindowW, WindowH);
                Assert.True(cursor.HasValue, "луч указания не пересёк экран при сдвиге " + shiftXM.ToString("0.0", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(cursor!.Value.X - aimX) <= 3.0,
                    "x при сдвиге " + shiftXM.ToString("0.0", CultureInfo.InvariantCulture) + ": " + cursor.Value.X);
                Assert.True(Math.Abs(cursor!.Value.Y - aimY) <= 3.0,
                    "y при сдвиге " + shiftXM.ToString("0.0", CultureInfo.InvariantCulture) + ": " + cursor.Value.Y);
            }
        }

        /// <summary>Условие «рука направлена к экрану» по плечу и запястью порога трекера.</summary>
        private static void AssertDirectedToScreen(ReconstructedPose pose, string what)
        {
            Assert.True(DirectedToScreen(pose.Find("ShoulderRight")!, pose.Find("WristRight")!), "правая рука не направлена к экрану: " + what);
            Assert.False(DirectedToScreen(pose.Find("ShoulderLeft")!, pose.Find("WristLeft")!), "левая рука направлена к экрану: " + what);
        }

        private static bool DirectedToScreen(ReconstructedJoint s, ReconstructedJoint w)
        {
            var vX = w.X - s.X;
            var vY = w.Y - s.Y;
            var vZ = w.Z - s.Z;
            var elev = Math.Atan2(vY, Math.Sqrt((vX * vX) + (vZ * vZ)));
            var len = Math.Sqrt((vX * vX) + (vY * vY) + (vZ * vZ));
            return elev >= GestureTracker.PointElevMinRad && elev <= GestureTracker.PointElevMaxRad
                && len >= GestureTracker.ReachMinM && (s.Z - w.Z) >= GestureTracker.ForwardMinM;
        }
    }
}

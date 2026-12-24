using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;
using static DanceLab.Core.Tests.GestureTestsHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>Курсор и состояние наведения по демо-сцене (specs/player/trial-scene.md): точки на экране и сдвиг игрока.</summary>
    public class GesturePointingTests
    {
        [Fact]
        public void PointAtScene_LeftLowerPoint_LandsOnPoint()
        {
            var tracker = new GestureTracker();
            GestureFrame frame = default!;
            for (var i = 0; i < 9; i++)
            {
                frame = tracker.Update(i * Step, GestureDemo.PointAt(120.0, 650.0, WindowW, WindowH));
            }

            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            var cursor = Cursor(frame.Pointing);
            Assert.True(Math.Abs(cursor.X - 120.0) <= 3.0, "x " + cursor.X);
            Assert.True(Math.Abs(cursor.Y - 650.0) <= 3.0, "y " + cursor.Y);
        }

        [Fact]
        public void PointingState_HandNone_OriginAndTipZero()
        {
            var state = new PointingState(PointingHand.None, 0.0, 0.0, false);
            Assert.Equal(default, state.Origin);
            Assert.Equal(default, state.Tip);

            // Трекер на стойке (рука не указывает) тоже даёт нулевые начало и конец луча.
            var frame = DriveToPointer(GestureDemo.Stance());
            Assert.Equal(PointingHand.None, frame.Pointing.Hand);
            Assert.Equal(default, frame.Pointing.Origin);
            Assert.Equal(default, frame.Pointing.Tip);
        }

        [Fact]
        public void PointAtScene_Center_CursorWithinThreePixels()
        {
            var frame = DriveToPointer(GestureDemo.PointAt(660.0, 390.0, WindowW, WindowH));
            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            Assert.NotEqual(default, frame.Pointing.Origin);
            Assert.NotEqual(default, frame.Pointing.Tip);

            var cursor = Cursor(frame.Pointing);
            Assert.True(Math.Abs(cursor.X - 660.0) <= 3.0, "x центра " + cursor.X);
            Assert.True(Math.Abs(cursor.Y - 390.0) <= 3.0, "y центра " + cursor.Y);
        }

        [Fact]
        public void PointAtScene_OffCenterPoint_ReturnsSamePoint()
        {
            var frame = DriveToPointer(GestureDemo.PointAt(200.0, 600.0, WindowW, WindowH));
            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);

            var cursor = Cursor(frame.Pointing);
            Assert.True(Math.Abs(cursor.X - 200.0) <= 3.0, "x точки " + cursor.X);
            Assert.True(Math.Abs(cursor.Y - 600.0) <= 3.0, "y точки " + cursor.Y);
        }

        [Fact]
        public void PointAtScene_PlayerShiftedSideways_SameScreenPoint()
        {
            // Игрок на метр правее демо-точки: луч указания построен из его точки глаз в ту же точку экрана.
            var pose = GestureDemo.PointAt(200.0, 600.0, WindowW, WindowH, 1.0);
            var frame = DriveToPointer(pose);
            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);

            var cursor = Cursor(frame.Pointing);
            Assert.True(Math.Abs(cursor.X - 200.0) <= 3.0, "x точки при сдвиге " + cursor.X);
            Assert.True(Math.Abs(cursor.Y - 600.0) <= 3.0, "y точки при сдвиге " + cursor.Y);
        }

        /// <summary>Девять кадров 1/30 с: больше HoldOnSec, курсор уже показан.</summary>
        private static GestureFrame DriveToPointer(ReconstructedPose pose)
        {
            var tracker = new GestureTracker();
            GestureFrame frame = default!;
            for (var i = 0; i < 9; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            return frame;
        }
    }
}

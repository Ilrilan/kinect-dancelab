using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Settings;
using Xunit;
using static DanceLab.Core.Tests.StopPoseHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Неподвижность: непрерывное движение другой руки больше StillDeg и сдвиг корня больше StillRootM не дают сработать, нарушение 0,2 с счёт не сбрасывает и 0,4 с сбрасывает, без человека дольше GraceSec всё сбрасывается. Выделено из StopPoseTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class StopPoseStillnessTests
    {
        /// <summary>Поза с непрерывным движением другой руки больше StillDeg не даёт Fired: попытка
        /// перезапускается раньше HoldSec, пока движение не кончилось.</summary>
        [Fact]
        public void OtherArmMotionBeyondStillDegPreventsFiring()
        {
            var tracker = new StopPoseTracker();
            for (var k = 0; k <= 24; k++) // 0..6 с
            {
                var t = k * Step;
                // Левая рука уходит со 2° до 28° (~4,3°/с): условие позы выполняется (левое ≤ 30°),
                // отклонение от точки отсчёта превышает StillDeg раньше HoldSec.
                var leftDeg = 2.0 + ((26.0 / 6.0) * t);
                Assert.NotEqual(StopPoseState.Fired, tracker.Update(t, t, PoseFrame(t, leftDeg, StopPoseDemo.ArmDeg)));
            }

            Assert.Equal(StopPoseState.Holding, tracker.State);
        }

        /// <summary>Нарушение на 0,2 секунды не сбрасывает счёт: Fired приходит в тот же момент, что и без нарушения.</summary>
        [Fact]
        public void ShortViolationOfTwoTenthsKeepsCount()
        {
            var tracker = new StopPoseTracker();
            var firedAtSec = -1.0;
            var holdStartSec = double.NaN;
            var firedCount = 0;
            var fineStep = 0.1;
            for (var k = 0; k <= 45; k++) // 0..4,5 с
            {
                var t = k * fineStep;
                var inPose = t <= 0.9 || t >= 1.2; // нарушение 1,0..1,1: 0,2 с
                var frame = inPose ? StopPoseDemo.Pose() : StanceFrame(t);
                if (tracker.Update(t, t, frame) == StopPoseState.Fired)
                {
                    firedCount++;
                    firedAtSec = t;
                    holdStartSec = tracker.HoldStartTrackSec;
                }
            }

            Assert.Equal(1, firedCount);
            Assert.Equal(TuningSettings.DefaultHoldSec, firedAtSec, 1);
            Assert.Equal(0.0, holdStartSec, 1);
        }

        /// <summary>Нарушение на 0,4 секунды сбрасывает счёт: новая попытка с кадра возобновления, Fired на HoldSec позже.</summary>
        [Fact]
        public void LongViolationOfFourTenthsResetsCount()
        {
            var tracker = new StopPoseTracker();
            var firedAtSec = -1.0;
            var holdStartSec = double.NaN;
            var firedCount = 0;
            var fineStep = 0.1;
            for (var k = 0; k <= 60; k++) // 0..6,0 с
            {
                var t = k * fineStep;
                var inPose = t <= 0.9 || t >= 1.4; // нарушение 1,0..1,3: 0,4 с
                var frame = inPose ? StopPoseDemo.Pose() : StanceFrame(t);
                if (tracker.Update(t, t, frame) == StopPoseState.Fired)
                {
                    firedCount++;
                    firedAtSec = t;
                    holdStartSec = tracker.HoldStartTrackSec;
                }
            }

            Assert.Equal(1, firedCount);
            Assert.Equal(1.4 + TuningSettings.DefaultHoldSec, firedAtSec, 1);   // возобновление 1,4 + HoldSec
            Assert.Equal(1.4, holdStartSec, 1);
        }

        /// <summary>Без человека дольше GraceSec всё сбрасывается: состояние None, отметка начала NaN, счёт заново.</summary>
        [Fact]
        public void MissingPersonResetsEverything()
        {
            var tracker = new StopPoseTracker();
            var fineStep = 0.1;
            for (var k = 0; k <= 20; k++) // 0..2,0 с позы
            {
                var t = k * fineStep;
                tracker.Update(t, t, StopPoseDemo.Pose());
            }

            Assert.Equal(StopPoseState.Holding, tracker.State);

            double stateTrack = 0;
            for (var k = 21; k <= 25; k++) // человека нет 2,1..2,5 с (дольше GraceSec)
            {
                var t = k * fineStep;
                tracker.Update(t, t, null);
                stateTrack = t;
            }

            Assert.Equal(StopPoseState.None, tracker.State);
            Assert.True(double.IsNaN(tracker.HoldStartTrackSec));
            Assert.Equal(0.0, tracker.HeldSec, 9);
            Assert.True(stateTrack > 0);

            var firedAtSec = -1.0;
            var holdStartSec = double.NaN;
            var firedCount = 0;
            for (var k = 26; k <= 67; k++) // 2,6..6,7 с позы
            {
                var t = k * fineStep;
                if (tracker.Update(t, t, StopPoseDemo.Pose()) == StopPoseState.Fired)
                {
                    firedCount++;
                    firedAtSec = t;
                    holdStartSec = tracker.HoldStartTrackSec;
                }
            }

            Assert.Equal(1, firedCount);
            Assert.Equal(2.6 + TuningSettings.DefaultHoldSec, firedAtSec, 1);   // возобновление 2,6 + HoldSec
            Assert.Equal(2.6, holdStartSec, 1);
        }

        /// <summary>Перемещение корня 0,16 доли длины ноги (меньше StillRootM) неподвижность не нарушает:
        /// счёт идёт, Fired приходит через HoldSec ровно одним кадром.</summary>
        [Fact]
        public void RootShiftWithinStillRootMKeepsHold()
        {
            var tracker = new StopPoseTracker();
            var firedCount = 0;
            var firedAtSec = -1.0;
            for (var k = 0; k <= 24; k++) // 0..6 с
            {
                var t = k * Step;
                // Корень уходит в сторону 0,04 доли длины ноги в секунду: 0,16 к моменту HoldSec,
                // меньше StillRootM, попытка не перезапускается.
                var frame = PoseFrame(t, 8.0, StopPoseDemo.ArmDeg, 0.0, 0.04 * t);
                if (tracker.Update(t, t, frame) == StopPoseState.Fired)
                {
                    firedCount++;
                    firedAtSec = t;
                }
            }

            Assert.Equal(1, firedCount);
            Assert.Equal(TuningSettings.DefaultHoldSec, firedAtSec, 9);
        }

        /// <summary>Перемещение корня больше StillRootM нарушает неподвижность: попытка перезапускается, Fired нет.</summary>
        [Fact]
        public void RootShiftBeyondStillRootMPreventsFiring()
        {
            var tracker = new StopPoseTracker();
            for (var k = 0; k <= 28; k++) // 0..7 с
            {
                var t = k * Step;
                // Корень уходит в сторону 0,08 доли длины ноги в секунду: порог StillRootM 0,18
                // проходится за 2,25 с, раньше HoldSec (2,5 с), и снова после перезапуска.
                var frame = PoseFrame(t, 8.0, StopPoseDemo.ArmDeg, 0.0, 0.08 * t);
                Assert.NotEqual(StopPoseState.Fired, tracker.Update(t, t, frame));
            }

            Assert.Equal(StopPoseState.Holding, tracker.State);
        }
    }
}

using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Settings;
using Xunit;
using static DanceLab.Core.Tests.StopPoseHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Срабатывание позы остановки (specs/player/trial-dance-flow.md): Fired ровно одним кадром через HoldSec, часы трека вдвое медленнее реального времени, опускание руки в середине перезапускает счёт, стойка за десять секунд не срабатывает. Выделено из StopPoseTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class StopPoseFiringTests
    {
        /// <summary>Поза остановки, поданная с нуля (wallSec и trackSec растут одинаково): через HoldSec
        /// ровно один кадр Fired, HoldStartTrackSec равен trackSec первого кадра.</summary>
        [Fact]
        public void PoseFromZeroFiresExactlyOnceAfterHoldSec()
        {
            var tracker = new StopPoseTracker();
            var firedCount = 0;
            var firedAtSec = -1.0;
            var holdStartSec = double.NaN;
            var heldAtFireSec = -1.0;
            for (var k = 0; k <= 24; k++) // 0..6 с
            {
                var t = k * Step;
                var state = tracker.Update(t, t, StopPoseDemo.Pose());
                if (state == StopPoseState.Fired)
                {
                    firedCount++;
                    firedAtSec = t;
                    holdStartSec = tracker.HoldStartTrackSec;
                    heldAtFireSec = tracker.HeldSec;
                }
            }

            Assert.Equal(1, firedCount);
            Assert.Equal(TuningSettings.DefaultHoldSec, firedAtSec, 9);       // через HoldSec реального времени
            Assert.Equal(0.0, holdStartSec, 9);     // часы трека первого кадра
            Assert.Equal(TuningSettings.DefaultHoldSec, heldAtFireSec, 9);
            Assert.Equal(StopPoseState.Fired, tracker.State);
            Assert.Equal(0.0, tracker.HoldStartTrackSec, 9); // отметка осталась после срабатывания
        }

        /// <summary>Часы трека идут вдвое медленнее (trackSec = wallSec / 2): Fired приходит через те же
        /// HoldSec реального времени, HoldStartTrackSec вдвое меньше стартового wallSec.</summary>
        [Fact]
        public void HalfSpeedTrackClockFiresAfterSameRealTime()
        {
            var tracker = new StopPoseTracker();
            var firedCount = 0;
            var firedAtWallSec = -1.0;
            var holdStartTrackSec = double.NaN;
            for (var k = 0; k <= 24; k++) // wall 10..16 с, track 5..8 с
            {
                var wall = 10.0 + (k * Step);
                var state = tracker.Update(wall, wall / 2.0, StopPoseDemo.Pose());
                if (state == StopPoseState.Fired)
                {
                    firedCount++;
                    firedAtWallSec = wall;
                    holdStartTrackSec = tracker.HoldStartTrackSec;
                }
            }

            Assert.Equal(1, firedCount);
            Assert.Equal(10.0 + TuningSettings.DefaultHoldSec, firedAtWallSec, 9); // 10 + HoldSec: те же реальные секунды
            Assert.Equal(5.0, holdStartTrackSec, 9); // вдвое меньше отметки по реальным часам (10 / 2)
            Assert.Equal(StopPoseState.Fired, tracker.State);
        }

        /// <summary>Рука опустилась в середине: счёт начался заново, Fired на HoldSec позже возобновления.</summary>
        [Fact]
        public void ArmDropRestartsHoldCount()
        {
            var tracker = new StopPoseTracker();
            var firedAtSec = -1.0;
            var holdStartSec = double.NaN;
            var firedCount = 0;
            for (var k = 0; k <= 29; k++) // 0..7,25 с
            {
                var t = k * Step;
                var inPose = t <= 2.0 || t >= 3.0; // рука опущена 2,25..2,75 с (дольше GraceSec)
                var frame = inPose ? StopPoseDemo.Pose() : StanceFrame(t);
                if (tracker.Update(t, t, frame) == StopPoseState.Fired)
                {
                    firedCount++;
                    firedAtSec = t;
                    holdStartSec = tracker.HoldStartTrackSec;
                }
            }

            Assert.Equal(1, firedCount);
            Assert.Equal(3.0 + TuningSettings.DefaultHoldSec, firedAtSec, 9);   // возобновление 3,0 + HoldSec: на HoldSec позже
            Assert.Equal(3.0, holdStartSec, 9); // счёт начался заново с кадра возобновления
        }

        /// <summary>Стойка с опущенными руками за десять секунд не даёт Fired.</summary>
        [Fact]
        public void StanceDoesNotFireForTenSeconds()
        {
            var tracker = new StopPoseTracker();
            for (var k = 0; k <= 40; k++) // 0..10 с
            {
                var t = k * Step;
                Assert.NotEqual(StopPoseState.Fired, tracker.Update(t, t, StanceFrame(t)));
            }

            Assert.Equal(StopPoseState.None, tracker.State);
            Assert.True(double.IsNaN(tracker.HoldStartTrackSec));
            Assert.Equal(0.0, tracker.HeldSec, 9);
        }
    }
}

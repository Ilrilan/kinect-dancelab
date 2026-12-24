using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using Xunit;
using static DanceLab.Core.Tests.RitualTrackerHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Терминальные состояния: Done и TimedOut держатся на любых кадрах до Reset, Reset возвращает Waiting и ритуал проходится заново. Выделено из RitualTrackerTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class RitualTrackerStatesTests
    {
        /// <summary>Done держится на любых кадрах, Reset возвращает Waiting, ритуал проходится заново.</summary>
        [Fact]
        public void DoneState_HoldsUntilReset_AndResetRestarts()
        {
            var tracker = new RitualTracker(HoldSec);
            Run(tracker, Step, 31, 0, 0);
            Run(tracker, 32 * Step, HoldSteps() + 1, 90, 90);
            Run(tracker, 153 * Step, HoldSteps() + 1, 150, 150);
            var done = Run(tracker, 274 * Step, HoldSteps() + 1, 0, 0);
            Assert.Equal(RitualPhase.Done, done.Phase);
            Assert.NotNull(done.Measures);

            // Любые кадры после Done возвращают то же состояние с теми же мерками.
            var moreHuman = Run(tracker, 395 * Step, 5, 120, 120);
            var moreNull = tracker.Update(400 * Step + (2 * RitualTracker.GraceSec), null, FloorYm);
            Assert.Equal(RitualPhase.Done, moreHuman.Phase);
            Assert.Same(done.Measures, moreHuman.Measures);
            Assert.Equal(RitualPhase.Done, moreNull.Phase);
            Assert.Same(done.Measures, moreNull.Measures);
            Assert.Equal(done.ShoulderElevDeg, moreNull.ShoulderElevDeg);

            // Reset возвращает Waiting, ритуал проходится заново.
            tracker.Reset();
            var waiting = tracker.Update(404 * Step, null, FloorYm);
            Assert.Equal(RitualPhase.Waiting, waiting.Phase);
            var again = Run(tracker, 405 * Step, 31, 0, 0);
            Assert.Equal(RitualPhase.ArmsOut, again.Phase);
        }

        /// <summary>TimedOut держится на любых кадрах до Reset.</summary>
        [Fact]
        public void TimedOutState_HoldsUntilReset()
        {
            var tracker = new RitualTracker(HoldSec);
            RitualState timedOut = null!;
            for (var i = 0; i <= TimeoutSteps() + 5; i++)
            {
                timedOut = tracker.Update(Step + (i * Step), Pose(60, 60), FloorYm);
                if (timedOut.Phase == RitualPhase.TimedOut)
                {
                    break;
                }
            }

            Assert.Equal(RitualPhase.TimedOut, timedOut.Phase);

            var moreHuman = tracker.Update(Step + (901 * Step), Pose(0, 0), FloorYm);
            var moreNull = tracker.Update(Step + (902 * Step) + RitualTracker.GraceSec, null, FloorYm);
            Assert.Equal(RitualPhase.TimedOut, moreHuman.Phase);
            Assert.Equal(RitualPhase.TimedOut, moreNull.Phase);
        }
    }
}

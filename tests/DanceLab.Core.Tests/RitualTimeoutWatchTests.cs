using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Таймаут и уход RitualTimeoutWatch (T111f8sb2): первое появление, запас на пропуски, сброс.</summary>
    public class RitualTimeoutWatchTests
    {
        [Fact]
        public void RepeatedAbsentFrames_KeepAbsenceStartAtFirst()
        {
            var watch = new RitualTimeoutWatch();
            watch.MarkAbsent(5.0);
            watch.MarkAbsent(5.3);

            Assert.False(watch.IsAbsenceExceeded(5.0 + RitualTracker.GraceSec));
            Assert.True(watch.IsAbsenceExceeded(5.0 + RitualTracker.GraceSec + 0.1));
        }

        [Fact]
        public void MarkPresent_ExpiresAfterTimeoutSec()
        {
            var watch = new RitualTimeoutWatch();
            watch.MarkPresent(10.0);

            Assert.False(watch.IsExpired(10.0 + RitualTracker.TimeoutSec - 0.1));
            Assert.True(watch.IsExpired(10.0 + RitualTracker.TimeoutSec));
        }

        [Fact]
        public void MarkPresent_KeepsFirstSeenOnLaterFrames()
        {
            var watch = new RitualTimeoutWatch();
            watch.MarkPresent(10.0);
            watch.MarkPresent(20.0);
            watch.MarkPresent(25.0);

            Assert.False(watch.IsExpired(10.0 + RitualTracker.TimeoutSec - 0.1));
            Assert.True(watch.IsExpired(10.0 + RitualTracker.TimeoutSec));
        }

        [Fact]
        public void MarkAbsent_ExceedsOnlyAfterGraceSec()
        {
            var watch = new RitualTimeoutWatch();
            watch.MarkAbsent(5.0);

            Assert.False(watch.IsAbsenceExceeded(5.0 + RitualTracker.GraceSec));
            Assert.True(watch.IsAbsenceExceeded(5.0 + RitualTracker.GraceSec + 0.1));
        }

        [Fact]
        public void MarkPresent_ClearsAbsence()
        {
            var watch = new RitualTimeoutWatch();
            watch.MarkAbsent(1.0);
            watch.MarkPresent(2.0);
            watch.MarkAbsent(3.0);

            // Уход считается с момента нового MarkAbsent (3.0), а не с прежнего (1.0).
            Assert.False(watch.IsAbsenceExceeded(3.0 + RitualTracker.GraceSec));
            Assert.True(watch.IsAbsenceExceeded(3.0 + RitualTracker.GraceSec + 0.1));
        }

        [Fact]
        public void Reset_ClearsFirstSeenAndAbsence()
        {
            var watch = new RitualTimeoutWatch();
            watch.MarkPresent(0.0);
            watch.MarkAbsent(0.0);
            watch.Reset();

            watch.MarkAbsent(5.0);
            Assert.False(watch.IsAbsenceExceeded(5.0 + RitualTracker.GraceSec));

            watch.MarkPresent(100.0);
            Assert.False(watch.IsExpired(100.0 + RitualTracker.TimeoutSec - 0.1));
            Assert.True(watch.IsExpired(100.0 + RitualTracker.TimeoutSec));
        }
    }
}

// Tests/E2eGameTrackLimitTests.cs: стеночный предел отрезка трека каркаса e2e
// учитывает скорость попытки (T112z-r5-c).
using Xunit;

namespace DanceLab.Player.Tests
{
    public class E2eGameTrackLimitTests
    {
        [Fact]
        public void HalfSpeed_ExtendsLimitByDuration()
        {
            Assert.Equal(10.0, E2eGame.TrackLimitSec(10.0, 0.5) - E2eGame.TrackLimitSec(10.0, 1.0), 10);
        }

        [Fact]
        public void NormalSpeed_KeepsOldLimit()
        {
            Assert.Equal(12.0, E2eGame.TrackLimitSec(10.0, 1.0), 10);
        }

        [Fact]
        public void BelowFloor_ClampsToFloor()
        {
            Assert.Equal(E2eGame.TrackLimitSec(10.0, 0.2), E2eGame.TrackLimitSec(10.0, 0.1), 10);
        }
    }
}

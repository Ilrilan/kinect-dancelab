using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка часов воспроизведения записи (T111f8cv1): TrackFrame накапливает
    /// первый и последний DeviceTimeUs кадров, Sec даёт разность в секундах (пустые часы — 0),
    /// Reset возвращает часы в исходное и новый сеанс считается от своего первого кадра.
    /// </summary>
    public class ReplayClockTests
    {
        [Fact]
        public void EmptyClockGivesZeroSec()
        {
            var clock = new ReplayClock();
            Assert.Equal(0.0, clock.Sec);
        }

        [Fact]
        public void SingleFrameGivesZeroSec()
        {
            var clock = new ReplayClock();
            clock.TrackFrame(1_000_000);
            Assert.Equal(0.0, clock.Sec);
        }

        [Fact]
        public void TwoFramesGiveDifferenceSec()
        {
            var clock = new ReplayClock();
            clock.TrackFrame(1_000_000);
            clock.TrackFrame(2_500_000);
            Assert.Equal(1.5, clock.Sec);
        }

        [Fact]
        public void EarlierFrameKeepsFirstMoment()
        {
            var clock = new ReplayClock();
            clock.TrackFrame(2_000_000);
            clock.TrackFrame(1_000_000); // кадр с более ранним моментом двигает первый момент назад
            Assert.Equal(0.0, clock.Sec);
        }

        [Fact]
        public void ResetReturnsToZeroAndReanchors()
        {
            var clock = new ReplayClock();
            clock.TrackFrame(1_000_000);
            clock.TrackFrame(2_000_000);
            Assert.Equal(1.0, clock.Sec);
            clock.Reset(); // так StartAsync готовит часы к новому сеансу
            Assert.Equal(0.0, clock.Sec);
            clock.TrackFrame(10_000_000); // первый кадр нового сеанса — новый ноль
            Assert.Equal(0.0, clock.Sec);
        }
    }
}

using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Разбор ключей игры по записи (--replay, --replay-speed, --replay-loop; T111b,
    /// specs/player/trial-replay.md, раздел «Игра») через Options.Parse.
    /// </summary>
    public class ReplayOptionsTests
    {
        [Fact]
        public void ReplayKeysAreRead()
        {
            var o = Options.Parse(new[]
            {
                "--replay", "data/captures/20261219-173636_kinect_pointing/skeleton.jsonl",
                "--replay-speed", "2.5",
                "--replay-loop",
            });

            Assert.Null(o.ParseError);
            Assert.Equal("data/captures/20261219-173636_kinect_pointing/skeleton.jsonl", o.Replay);
            Assert.Equal(2.5, o.ReplaySpeed);
            Assert.True(o.ReplayLoop);
            Assert.False(o.NoSensor);
        }

        [Fact]
        public void SpeedDefaultsToOne()
        {
            var o = Options.Parse(new[] { "--replay", "skeleton.jsonl" });

            Assert.Null(o.ParseError);
            Assert.Equal(1.0, o.ReplaySpeed);
            Assert.False(o.ReplayLoop);
        }

        [Theory]
        [InlineData("0")]
        [InlineData("-2")]
        [InlineData("abc")]
        [InlineData("NaN")]
        public void BadSpeedIsError(string speed)
        {
            var o = Options.Parse(new[] { "--replay", "skeleton.jsonl", "--replay-speed", speed });

            Assert.NotNull(o.ParseError);
            Assert.Contains("--replay-speed", o.ParseError);
        }

        [Fact]
        public void ReplayWithoutPathIsError()
        {
            var o = Options.Parse(new[] { "--replay" });

            Assert.NotNull(o.ParseError);
            Assert.Null(o.Replay);
        }

        [Fact]
        public void ReplayWithNoSensorIsError()
        {
            var o = Options.Parse(new[] { "--replay", "skeleton.jsonl", "--no-sensor" });

            Assert.NotNull(o.ParseError);
            Assert.Contains("--no-sensor", o.ParseError);
            Assert.Null(o.Replay);
        }
    }
}

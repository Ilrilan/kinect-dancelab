// RecordCardStarsTests.cs — звёзды сложности и длительность без окна (T111f8sl6, S65, T68, T69):
// без показателей «—», число звёзд по оценке с границами 0 и 5, длительность «м:сс».
// WPF-элементы требуют STA: факты звёзд через StaRunner, окно не создаётся.
using System.Linq;
using System.Windows.Controls;
using System.Windows.Documents;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordCardStarsTests
    {
        [Fact]
        public void MakeStars_NullStatsShowsDash()
        {
            StaRunner.Run(() =>
            {
                var stars = Assert.IsType<TextBlock>(RecordCardStars.MakeStars(null));

                Assert.Equal("—", stars.Text);
            });
        }

        [Fact]
        public void MakeStars_ThreeOfFiveFilled()
        {
            StaRunner.Run(() =>
            {
                var runs = Assert.IsType<TextBlock>(RecordCardStars.MakeStars(3)).Inlines.OfType<Run>().ToList();

                Assert.Equal(5, runs.Count);
                Assert.Equal("★", runs[0].Text);
                Assert.Equal("☆", runs[4].Text);
            });
        }

        [Fact]
        public void MakeStars_AboveFiveClampsToFiveFilled()
        {
            StaRunner.Run(() =>
            {
                var runs = Assert.IsType<TextBlock>(RecordCardStars.MakeStars(7)).Inlines.OfType<Run>().ToList();

                Assert.Equal(5, runs.Count);
                Assert.True(runs.All(r => r.Text == "★"));
            });
        }

        [Fact]
        public void MakeStars_BelowZeroClampsToFiveEmpty()
        {
            StaRunner.Run(() =>
            {
                var runs = Assert.IsType<TextBlock>(RecordCardStars.MakeStars(-2)).Inlines.OfType<Run>().ToList();

                Assert.Equal(5, runs.Count);
                Assert.True(runs.All(r => r.Text == "☆"));
            });
        }

        [Fact]
        public void FormatDuration_MinutesAndSeconds()
        {
            Assert.Equal("0:00", RecordCardStars.FormatDuration(0));
            Assert.Equal("1:05", RecordCardStars.FormatDuration(65));
            Assert.Equal("9:59", RecordCardStars.FormatDuration(599));
            Assert.Equal("10:00", RecordCardStars.FormatDuration(600));
        }
    }
}

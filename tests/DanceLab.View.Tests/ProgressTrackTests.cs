// T111f8m: безоконные проверки подвида дорожки времени ProgressTrack
// (specs/player/trial-architecture.md, задача T111f8 «Размеры файлов»): построение
// даёт надпись времени, дорожку и заполнение; SetTime пишет часы и сбрасывает
// долю при нулевой длительности; FormatClock на трёх значениях.
// Поток STA (StaRunner), окно не создаётся — как в PauseCameraScreensTests.

using System;
using System.Windows;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид дорожки времени (T111f8m): построение, SetTime, FormatClock.</summary>
    public class ProgressTrackTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<ProgressTrack> body)
        {
            StaRunner.Run(() =>
            {
                var track = new ProgressTrack();
                Assert.IsType<Border>(track.Build()); // плашка-рамка — корень дорожки
                body(track);
            });
        }

        /// <summary>(а) Построение даёт элементы: надпись «0:00 / 0:00», дорожка и её
        /// заполнение (Border'ы внутри корня).</summary>
        [Fact]
        public void Build_GivesTimeText_TrackAndFill()
        {
            Run((track) =>
            {
                Assert.Equal("0:00 / 0:00", ((TextBlock)track.TimeTextElement).Text);
                Assert.NotNull(track.TrackElement);
                Assert.NotNull(track.FillElement);
            });
        }

        /// <summary>(б) SetTime пишет часы «m:ss / m:ss»; нулевая длительность даёт «--:--»
        /// (продолжение правила: duration ≤ 0 → «--:--»).</summary>
        [Fact]
        public void SetTime_WritesClock_OrNoTime()
        {
            Run((track) =>
            {
                track.SetTime(75, 125);
                Assert.Equal("1:15 / 2:05", ((TextBlock)track.TimeTextElement).Text);
                track.SetTime(10, 0);
                Assert.Equal("--:--", ((TextBlock)track.TimeTextElement).Text);
            });
        }

        /// <summary>(в) FormatClock: ноль, минуты с переносом и больше часа (без часов).</summary>
        [Fact]
        public void FormatClock_FormatsThreeValues()
        {
            Assert.Equal("0:00", ProgressTrack.FormatClock(0));
            Assert.Equal("1:15", ProgressTrack.FormatClock(75));
            Assert.Equal("61:01", ProgressTrack.FormatClock(3661));
        }
    }
}

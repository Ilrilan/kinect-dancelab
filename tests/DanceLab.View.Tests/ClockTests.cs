using System;
using System.Globalization;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Устройство часов (T112s-a6, D2): рабочие часы читают DateTime.UtcNow,
    /// подставные часы двигают интервал и штамп без реального ожидания.</summary>
    public class ClockTests
    {
        /// <summary>Подставные часы с фиксированным временем: показание двигает только тест.</summary>
        private sealed class FakeClock : IClock
        {
            private DateTime utc;

            internal FakeClock(DateTime startUtc)
            {
                utc = startUtc;
            }

            public DateTime UtcNow => utc;

            internal void AdvanceSeconds(double seconds)
            {
                utc = utc.AddSeconds(seconds);
            }
        }

        [Fact]
        public void SystemClock_ReadsUtcNow()
        {
            var before = DateTime.UtcNow;
            var now = SystemClock.Instance.UtcNow;
            var after = DateTime.UtcNow;
            Assert.InRange(now.Ticks, before.Ticks, after.Ticks);
            Assert.Equal(DateTimeKind.Utc, now.Kind);
        }

        [Fact]
        public void VoicePhraseWindow_FakeClock_Interval()
        {
            var clock = new FakeClock(new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc));
            var window = new VoicePhraseWindow { Clock = clock };
            window.Set("да"); // момент фразы берётся из подставных часов
            Assert.Equal("да", window.Current);
            clock.AdvanceSeconds(VoiceController.PhraseShowSec); // ровно на границе окна показа
            Assert.Equal("да", window.Current);
            clock.AdvanceSeconds(0.1); // окно показа прошло: пусто
            Assert.Equal(string.Empty, window.Current);
        }

        [Fact]
        public void LocalStamp_FromUtc_MatchesLocalTimeAndFormat()
        {
            var utc = new DateTime(2027, 1, 1, 10, 0, 0, DateTimeKind.Utc);
            Assert.Equal(utc.ToLocalTime(), LocalStamp.FromUtc(utc));
            Assert.Equal(
                utc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                LocalStamp.Text(utc, "yyyy-MM-dd HH:mm:ss"));
        }

        [Fact]
        public void SceneParamsCalc_Demo_FakeClock_Stamp()
        {
            var clock = new FakeClock(new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc));
            var scene = SceneParamsCalc.Demo(clock); // штампы демо-сцены от подставных часов (D2, T112s-a8)
            Assert.Equal(clock.UtcNow, scene.CalibratedUtc);
            Assert.Equal(clock.UtcNow, scene.CheckedUtc);
        }

        [Fact]
        public void DemoHistory_FakeClock_RecordDates()
        {
            var clock = new FakeClock(new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc));
            var records = DemoHistory.Build(clock);
            var expectedUtc = clock.UtcNow.ToLocalTime().Date.AddDays(-21).AddHours(20).ToUniversalTime(); // первая запись набора: 21 день назад в 20:00 местное
            var file = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "dh" + Guid.NewGuid().ToString("N") + ".json");
            DanceLab.Core.Profiles.AttemptHistory.Append(file, records[0]); // тот же писатель файла истории
            Assert.Contains(expectedUtc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture), System.IO.File.ReadAllText(file));
        }

        [Fact]
        public void RegressionLog_FakeClock_LogStamp()
        {
            var clock = new FakeClock(new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc));
            var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "rl" + Guid.NewGuid().ToString("N") + ".log");
            using var log = new RegressionLog(path) { Clock = clock };
            log.Say("строка часов");
            var expected = "[" + clock.UtcNow.ToLocalTime().ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture) + "] строка часов";
            Assert.Contains(expected, System.IO.File.ReadAllText(path));
        }

        [Fact]
        public void SessionJournal_FakeClock_DirName()
        {
            var clock = new FakeClock(new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc));
            var root = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "sj" + Guid.NewGuid().ToString("N"));
            var journal = SessionJournal.Start(root, "тест часов", () => 0.0, clock);
            Assert.NotNull(journal);
            var expectedName = clock.UtcNow.ToLocalTime().ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
            Assert.True(System.IO.Directory.Exists(System.IO.Path.Combine(root, expectedName)));
            journal!.Dispose();
        }
    }
}

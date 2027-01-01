using System;
using System.Globalization;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты часов части B1 (T112s-a7): чтения DateTime.UtcNow и DateTime.Now из части B1
    /// на подставных часах с фиксированным моментом. Подкладка FakeClock живёт в ClockTests.cs
    /// (T112s-a6), здесь используется как ClockTests.FakeClock.</summary>
    public class ClockTestsB1
    {
        /// <summary>Минимальная заглушка ITrackClockHost: SceneDt часов хост не читает,
        /// состояние не важно; тест перенесён из TrackClockTests.cs ради лимита 200 строк
        /// кода на файл.</summary>
        private sealed class EmptyClockHost : ITrackClockHost
        {
            public bool StartGate { get; set; }
            public bool MediaOk { get; set; }
            public bool VideoOk { get; set; }
            public StopwatchLike FallbackClock { get; } = new StopwatchLike();
            public bool SwitchingCamera { get; set; }
            public bool MusicEnded { get; set; }
            public double MusicEndSeconds { get; set; }
            public StopwatchLike MusicTailClock { get; } = new StopwatchLike();
            public TimeSpan MediaPosition { get; set; }
            public double LastVideoSeconds { get; set; }
            public DateTime RestartClockGuardUtc { get; set; }
            public DateTime RestartClockStartUtc { get; set; } = DateTime.MinValue;
            public double SpeedFactor { get; set; } = 1.0;
            public int RestartClockFixes { get; set; }
            public bool RestartDiagActive { get; set; }
            public System.Collections.Generic.List<string> RestartDiagLines { get; } = new System.Collections.Generic.List<string>();
            public int RestartDiagRun { get; set; }
            public System.Diagnostics.Stopwatch RestartDiagClock { get; } = new System.Diagnostics.Stopwatch();
        }

        [Fact]
        public void TrackClock_FakeClock_SceneDtClampedToTenth()
        {
            var fake = new ClockTests.FakeClock(new DateTime(2025, 6, 15, 12, 0, 0, DateTimeKind.Utc));
            var track = new TrackClock(new EmptyClockHost()) { Clock = fake };
            Assert.Equal(0.0, track.SceneDt()); // первый тик: прошлого показания нет
            fake.AdvanceSeconds(1.0);
            Assert.Equal(0.1, track.SceneDt()); // зажим 0.1 (T109t3); на системных часах второй тик дал бы 0
        }

        [Fact]
        public void DemoHistory_FakeClock_RecordDates()
        {
            var clock = new ClockTests.FakeClock(new DateTime(2025, 6, 15, 12, 0, 0, DateTimeKind.Utc));
            var records = DemoHistory.Build(clock);
            var expectedUtc = clock.UtcNow.ToLocalTime().Date.AddDays(-21).AddHours(20).ToUniversalTime(); // первая запись набора: 21 день назад в 20:00 местное, момент далёк от системного
            var file = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "dh" + Guid.NewGuid().ToString("N") + ".json");
            DanceLab.Core.Profiles.AttemptHistory.Append(file, records[0]); // тот же писатель файла истории
            Assert.Contains(expectedUtc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture), System.IO.File.ReadAllText(file));
        }

        [Fact]
        public void RegressionLog_FakeClock_LogStamp()
        {
            var clock = new ClockTests.FakeClock(new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc));
            var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "rl" + Guid.NewGuid().ToString("N") + ".log");
            using var log = new RegressionLog(path) { Clock = clock };
            log.Say("строка часов");
            var expected = "[" + clock.UtcNow.ToLocalTime().ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture) + "] строка часов";
            Assert.Contains(expected, System.IO.File.ReadAllText(path));
        }

        [Fact]
        public void SessionJournal_FakeClock_DirName()
        {
            var clock = new ClockTests.FakeClock(new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc));
            var root = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "sj" + Guid.NewGuid().ToString("N"));
            var journal = SessionJournal.Start(root, "тест часов", () => 0.0, clock);
            Assert.NotNull(journal);
            var expectedName = clock.UtcNow.ToLocalTime().ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
            Assert.True(System.IO.Directory.Exists(System.IO.Path.Combine(root, expectedName)));
            journal!.Dispose();
        }
    }
}

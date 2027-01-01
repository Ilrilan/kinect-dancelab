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

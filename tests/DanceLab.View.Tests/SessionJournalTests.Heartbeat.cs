using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SessionJournalTests
    {
        [Fact]
        public void Heartbeat_WritesAtMostOncePerSecond()
        {
            var clock = new FakeClock();
            var journal = SessionJournal.Start(root, string.Empty, clock.Seconds)!;
            journal.Heartbeat("кадров/с 30"); // первый — всегда
            clock.Now = 0.5;
            journal.Heartbeat("рано");
            clock.Now = 1.0;
            journal.Heartbeat("ровно секунда"); // прошло не меньше 1,0 с — пишется
            clock.Now = 1.5;
            journal.Heartbeat("опять рано");
            journal.Dispose();
            var sensor = ParseAll(journal.Path).Where(l => l.Kind == "sensor").ToList();
            Assert.Equal(2, sensor.Count);
            Assert.Equal("кадров/с 30", sensor[0].Details);
            Assert.Equal("ровно секунда", sensor[1].Details);
        }

        /// <summary>Возврат Heartbeat (T110ai1, контракт-дельта trial-debug-journal-change.md):
        /// первый вызов пишет строку и возвращает true; вызов сразу после — false и без строки;
        /// вызов через секунду — true и строка. Время задаётся тестом (контракт «Журнал»).</summary>
        [Fact]
        public void Heartbeat_ReturnsTrueOnlyWhenLineWritten()
        {
            var clock = new FakeClock();
            var journal = SessionJournal.Start(root, string.Empty, clock.Seconds)!;
            Assert.True(journal.Heartbeat("первый такт")); // первый вызов — строка и true
            Assert.False(journal.Heartbeat("сразу после")); // секунды не прошло — false и строки нет
            clock.Now = 1.0;
            Assert.True(journal.Heartbeat("через секунду")); // не меньше 1,0 с — строка и true
            journal.Dispose();
            var sensor = ParseAll(journal.Path).Where(l => l.Kind == "sensor").ToList();
            Assert.Equal(2, sensor.Count);
            Assert.Equal("первый такт", sensor[0].Details);
            Assert.Equal("через секунду", sensor[1].Details);
        }
    }
}

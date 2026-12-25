using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SessionJournalTests
    {
        [Fact]
        public void Debug_DoesNotRepeatSameLine()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            journal.Note("debug", "одно и то же");
            journal.Note("debug", "одно и то же");
            journal.Note("debug", "другое");
            journal.Note("debug", "другое");
            journal.Dispose();
            var debug = ParseAll(journal.Path).Where(l => l.Kind == "debug").ToList();
            Assert.Equal(2, debug.Count);
            Assert.Equal("одно и то же", debug[0].Details);
            Assert.Equal("другое", debug[1].Details);
        }
    }
}

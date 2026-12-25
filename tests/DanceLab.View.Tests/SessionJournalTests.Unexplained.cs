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
        public void Unexplained_CountsOnlyStateWithAutoReason()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            var screen = "s1";
            var people = "p1";
            journal.Watch("screen", () => screen); // причина без ввода — auto
            journal.Watch("people", () => people, "сенсор"); // своя причина без ввода
            journal.BeginTick();
            screen = "s2";
            people = "p2";
            journal.EndTick(); // две строки state: auto и «сенсор»
            Assert.Equal(1, journal.Unexplained);

            journal.Input("nod", "кивок");
            screen = "s3";
            journal.EndTick(); // state с причиной ввода не считается
            Assert.Equal(1, journal.Unexplained);
            journal.Dispose();
            Assert.Equal(3, ParseAll(journal.Path).Count(l => l.Kind == "state"));
        }
    }
}

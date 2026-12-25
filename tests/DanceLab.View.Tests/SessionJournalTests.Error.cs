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
        /// <summary>Брошенное исключение со стеком (у сконструированного стека нет).</summary>
        private static Exception Thrown()
        {
            try
            {
                throw new InvalidOperationException("сенсор не отвечает");
            }
            catch (InvalidOperationException e)
            {
                return e;
            }
        }

        [Fact]
        public void Error_WritesTypeAndMessage()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            journal.Error("OnTick", Thrown());
            var line = ParseAll(journal.Path).Single(l => l.Kind == "error"); // чтение с диска — строка уже записана
            Assert.Equal("OnTick", line.What);
            Assert.Contains("InvalidOperationException", line.Details);
            Assert.Contains("сенсор не отвечает", line.Details);
            journal.Dispose();
        }
    }
}

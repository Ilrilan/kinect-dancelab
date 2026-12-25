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
        public void Print_PrintsSummaryAndMarksTruncatedLine()
        {
            var okLine = "{\"seq\":1,\"t\":1.500,\"kind\":\"state\",\"what\":\"screen\",\"from\":\"menu\",\"to\":\"login\",\"reason\":\"auto\",\"details\":\"\"}";
            var broken = "{\"seq\":2,\"t\":2.000,\"kind\":\"input\",\"what\":\"nod";
            var text = SessionJournal.Print(new[] { okLine, broken });
            Assert.Contains("1.500  state  screen  menu → login  [auto]", text);
            Assert.Contains(broken + " (строка оборвана)", text);
            Assert.Contains("необъяснённых смен: 1", text);
        }
    }
}

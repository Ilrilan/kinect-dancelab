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
        public void Start_Keeps30SessionDirs_LeavesForeignNames()
        {
            var now = DateTime.Now;
            for (var days = 33; days >= 1; days--)
            {
                Directory.CreateDirectory(Path.Combine(root, now.AddDays(-days).ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)));
            }

            Directory.CreateDirectory(Path.Combine(root, "not-a-session"));
            File.WriteAllText(Path.Combine(root, "keep.txt"), "чужой файл");

            var journal = SessionJournal.Start(root, "чистка");
            Assert.NotNull(journal);

            var sessionDirs = Directory
                .GetDirectories(root)
                .Count(n => Regex.IsMatch(Path.GetFileName(n), @"^\d{8}-\d{6}$"));
            Assert.Equal(30, sessionDirs);
            Assert.True(Directory.Exists(Path.Combine(root, "not-a-session")), "чужое имя папки не тронуто");
            Assert.True(File.Exists(Path.Combine(root, "keep.txt")), "чужой файл не тронут");
            Assert.False(Directory.Exists(Path.Combine(root, now.AddDays(-33).ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture))), "самая старая папка удалена");
            Assert.True(Directory.Exists(Path.Combine(root, now.AddDays(-1).ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture))), "свежая старая папка осталась");
            Assert.True(Directory.Exists(journal!.SessionDir), "новая папка сеанса на месте");
            journal.Dispose();
        }
    }
}

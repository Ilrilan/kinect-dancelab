using System;
using System.Globalization;
using System.IO;
using System.Linq;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Чистка хранения сеансов (T111f8sk2): поверхность SessionCleanup.Run. Без окна:
    /// временные каталоги, имена папок — метки времени по контракту.
    /// </summary>
    public class SessionCleanupTests
    {
        private static string NewRoot()
        {
            var root = Path.Combine(Path.GetTempPath(), "cleanup-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            return root;
        }

        private static string SessionName(DateTime moment)
        {
            return moment.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        }

        [Fact]
        public void Run_KeepsLastKeepSessionsAndDeletesOlder()
        {
            var root = NewRoot();
            var start = new DateTime(2026, 1, 1, 0, 0, 0);
            for (var i = 0; i < SessionJournal.KeepSessions + 5; i++)
            {
                Directory.CreateDirectory(Path.Combine(root, SessionName(start.AddMinutes(i))));
            }

            SessionCleanup.Run(root);
            var left = Directory.EnumerateDirectories(root)
                .Select(Path.GetFileName)
                .OrderBy(n => n, StringComparer.Ordinal)
                .ToList();
            Assert.Equal(SessionJournal.KeepSessions, left.Count);
            Assert.Equal(SessionName(start.AddMinutes(5)), left[0]); // пять старейших удалены
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public void Run_LeavesForeignNamesAndFiles()
        {
            var root = NewRoot();
            Directory.CreateDirectory(Path.Combine(root, "not-a-session"));
            File.WriteAllText(Path.Combine(root, "20260101-000000.txt"), "x");
            SessionCleanup.Run(root);
            Assert.Contains("not-a-session", Directory.EnumerateDirectories(root).Select(Path.GetFileName));
            Assert.True(File.Exists(Path.Combine(root, "20260101-000000.txt")));
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public void Run_MissingRootIsSkipped()
        {
            var root = Path.Combine(Path.GetTempPath(), "cleanup-tests-" + Guid.NewGuid().ToString("N"));
            SessionCleanup.Run(root); // корня нет: чистка пропускается, исключения нет
        }

        [Fact]
        public void Run_UnderLimitDeletesNothing()
        {
            var root = NewRoot();
            Directory.CreateDirectory(Path.Combine(root, "20260101-000000"));
            Directory.CreateDirectory(Path.Combine(root, "20260101-000001"));
            SessionCleanup.Run(root);
            Assert.Equal(2, Directory.EnumerateDirectories(root).Count());
            Directory.Delete(root, recursive: true);
        }
    }
}

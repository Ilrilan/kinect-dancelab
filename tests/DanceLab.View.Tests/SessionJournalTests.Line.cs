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
    /// <summary>
    /// Безоконная проверка журнала сеанса (specs/player/trial-debug-journal.md, контракт «Журнал»,
    /// S11, T110ad1): строка читается назад, правило причины, наблюдатели, паузы debug и sensor,
    /// строка на диске до Dispose, хранение 30 сеансов, печать, error, Unexplained.
    /// Время задаётся тестом (контракт: часы вводятся в класс), файлы — во временном каталоге.
    /// </summary>
    public partial class SessionJournalTests : IDisposable
    {
        private readonly string root;

        public SessionJournalTests()
        {
            root = Path.Combine(Path.GetTempPath(), "journal-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        [Fact]
        public void Line_ReadsBackWithSameFieldsInSameOrder()
        {
            var clock = new FakeClock();
            var journal = SessionJournal.Start(root, "аргументы запуска", clock.Seconds)!;
            clock.Now = 1.25;
            journal.Input("nod", "кивок без выбранного элемента");
            var lines = ReadAll(journal.Path);
            Assert.Equal(2, lines.Length);

            // ключи строки всегда в порядке seq, t, kind, what, from, to, reason, details
            var raw = lines[1];
            var last = -1;
            foreach (var key in new[] { "seq", "t", "kind", "what", "from", "to", "reason", "details" })
            {
                var at = raw.IndexOf("\"" + key + "\"", StringComparison.Ordinal);
                Assert.True(at > last, "ключ не по порядку: " + key);
                last = at;
            }

            var line = JournalLine.Parse(raw);
            Assert.False(line.Truncated);
            Assert.Equal(2, line.Seq);
            Assert.Equal(1.25, line.T, 3);
            Assert.Equal("input", line.Kind);
            Assert.Equal("nod", line.What);
            Assert.Equal(string.Empty, line.From);
            Assert.Equal(string.Empty, line.To);
            Assert.Equal(string.Empty, line.Reason);
            Assert.Equal("кивок без выбранного элемента", line.Details);

            var start = JournalLine.Parse(lines[0]);
            Assert.Equal(1, start.Seq);
            Assert.Equal("start", start.Kind);
            Assert.Equal(Path.GetFileName(journal.SessionDir), start.What);
            Assert.Equal("аргументы запуска", start.Details);
            journal.Dispose();
        }

        [Fact]
        public void Line_IsOnDiskBeforeDispose()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            journal.Note("event", "сцена сохранена: версия 2, экран записан");
            Assert.True(File.Exists(journal.Path));
            Assert.Contains(ParseAll(journal.Path), l => l.Kind == "event" && l.Details.Contains("сцена сохранена"));
            journal.Dispose();
        }
    }
}

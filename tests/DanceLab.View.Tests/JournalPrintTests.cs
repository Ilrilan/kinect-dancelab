// Поверхность JournalPrint.Run (T111f8sg3, вынесен из Program.cs): коды возврата и
// разрешение относительного пути от корня. Без окна. Вывод в перехвате не проверяется:
// при перенаправленном stdout метод подменяет Console.Out на UTF-8 поверх стандартного
// дескриптора, поэтому фактами служат коды возврата; текст печати покрывают тесты
// SessionJournalTests.
using System;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    [Collection("player-trial-console")]
    public class JournalPrintTests
    {
        [Fact]
        public void Run_MissingFile_Returns1()
        {
            var root = NewTempDir();
            WithRestoredOut(() => Assert.Equal(1, JournalPrint.Run(root, "no-such.jsonl")));
        }

        [Fact]
        public void Run_ExistingFile_Returns0()
        {
            var root = NewTempDir();
            var path = Path.Combine(root, "journal.jsonl");
            File.WriteAllLines(path, new[] { "{\"e\":1}", "{\"e\":2}" });
            WithRestoredOut(() => Assert.Equal(0, JournalPrint.Run(root, path)));
        }

        [Fact]
        public void Run_RelativePath_ResolvedFromRoot()
        {
            var root = NewTempDir();
            File.WriteAllLines(Path.Combine(root, "journal.jsonl"), new[] { "{\"e\":1}" });
            WithRestoredOut(() => Assert.Equal(0, JournalPrint.Run(root, "journal.jsonl")));
        }

        [Fact]
        public void Run_RelativeMissing_Returns1()
        {
            var root = NewTempDir();
            WithRestoredOut(() => Assert.Equal(1, JournalPrint.Run(root, "sub/dir/journal.jsonl")));
        }

        private static string NewTempDir()
        {
            var dir = Path.Combine(Path.GetTempPath(), "jprint-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            return dir;
        }

        private static void WithRestoredOut(Action run)
        {
            var old = Console.Out;
            try
            {
                run();
            }
            finally
            {
                Console.SetOut(old);
            }
        }
    }
}

// Поверхность ScanLaunch.Run (T111f8sg6, вынесен из Program.cs): ветка отсутствующего
// файла списка (--tour-set): код возврата 1, scan.log с вердиктом, создание каталога
// прогона. Корень репозитория передаётся параметром, тесты работают во временных
// каталогах и не трогают данные репозитория. Без окна.
using System;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class ScanLaunchTests
    {
        private static string TempDir()
        {
            var dir = Path.Combine(Path.GetTempPath(), "dancelab-scanlaunch-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            return dir;
        }

        [Fact]
        public void Run_MissingRelativeSet_WritesFailLog_Returns1()
        {
            var root = TempDir();
            try
            {
                var opts = Options.Parse(new[] { "--scan", "scan-out", "--tour-set", "missing.txt" });
                var code = ScanLaunch.Run(root, opts);
                Assert.Equal(1, code);
                var log = File.ReadAllText(Path.Combine(root, "scan-out", "scan.log"));
                Assert.Contains("RESULT: FAIL: нет файла списка missing.txt", log);
            }
            finally
            {
                Directory.Delete(root, true);
            }
        }

        [Fact]
        public void Run_MissingRootedSet_Returns1()
        {
            var root = TempDir();
            try
            {
                var missing = Path.Combine(root, "no-such-set.txt");
                var opts = Options.Parse(new[] { "--scan", Path.Combine(root, "scan-out"), "--tour-set", missing });
                var code = ScanLaunch.Run(root, opts);
                Assert.Equal(1, code);
                Assert.True(File.Exists(Path.Combine(root, "scan-out", "scan.log")));
            }
            finally
            {
                Directory.Delete(root, true);
            }
        }

        [Fact]
        public void Run_MissingSet_CreatesNestedOutDir()
        {
            var root = TempDir();
            try
            {
                var opts = Options.Parse(new[] { "--scan", Path.Combine(root, "a", "b", "c"), "--tour-set", "missing.txt" });
                ScanLaunch.Run(root, opts);
                Assert.True(Directory.Exists(Path.Combine(root, "a", "b", "c")));
            }
            finally
            {
                Directory.Delete(root, true);
            }
        }
    }
}

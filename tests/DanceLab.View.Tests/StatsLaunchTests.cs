// Поверхность StatsLaunch.Run (T111f8sg6, вынесен из Program.cs): разрешение путей набора
// и TSV от корня, переданного параметром; поведение StatsTable на пустом наборе и отсутствие
// файла набора. Тесты работают во временных каталогах и не трогают данные репозитория.
// Без окна.
using System;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class StatsLaunchTests
    {
        private static string TempDir()
        {
            var dir = Path.Combine(Path.GetTempPath(), "dancelab-statslaunch-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            return dir;
        }

        [Fact]
        public void Run_MissingSet_ThrowsFileNotFound()
        {
            var root = TempDir();
            try
            {
                var opts = Options.Parse(new[] { "--stats", Path.Combine(root, "stats.tsv"), "--tour-set", "missing.txt" });
                Assert.Throws<FileNotFoundException>(() => StatsLaunch.Run(root, opts));
            }
            finally
            {
                Directory.Delete(root, true);
            }
        }

        [Fact]
        public void Run_EmptySet_WritesHeaderOnly_Returns0()
        {
            var root = TempDir();
            try
            {
                File.WriteAllText(Path.Combine(root, "set.txt"), string.Empty);
                var opts = Options.Parse(new[] { "--stats", Path.Combine("out", "stats.tsv"), "--tour-set", "set.txt" });
                var code = StatsLaunch.Run(root, opts);
                Assert.Equal(0, code);
                var lines = File.ReadAllLines(Path.Combine(root, "out", "stats.tsv"));
                Assert.Single(lines);
                Assert.StartsWith("seq\t", lines[0]);
            }
            finally
            {
                Directory.Delete(root, true);
            }
        }

        [Fact]
        public void Run_RootedOutPath_WritesThere()
        {
            var root = TempDir();
            try
            {
                File.WriteAllText(Path.Combine(root, "set.txt"), string.Empty);
                var outPath = Path.Combine(root, "nested", "stats.tsv");
                var opts = Options.Parse(new[] { "--stats", outPath, "--tour-set", "set.txt" });
                var code = StatsLaunch.Run(root, opts);
                Assert.Equal(0, code);
                Assert.True(File.Exists(outPath));
            }
            finally
            {
                Directory.Delete(root, true);
            }
        }
    }
}

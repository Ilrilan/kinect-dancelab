// T111f8sd9: безоконная проверка путей репозитория (выделено из Regression/Drivers.cs):
// относительный путь сочетается с корнем и создаёт каталоги, корневой путь возвращается
// как есть, имя без каталога возвращается без изменений. Окно не создаётся.

using System;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Пути внутри репозитория (RepoPaths), без окна.</summary>
    public class RepoPathsTests : IDisposable
    {
        private readonly string root;

        public RepoPathsTests()
        {
            root = Path.Combine(Path.GetTempPath(), "repo-paths-tests-" + Guid.NewGuid().ToString("N"));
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
        public void Resolve_Relative_CombinesWithRootAndCreatesDirectories()
        {
            var path = RepoPaths.Resolve(root, Path.Combine("logs", "sub", "log.txt"));

            Assert.Equal(Path.Combine(root, "logs", "sub", "log.txt"), path);
            Assert.True(Directory.Exists(Path.Combine(root, "logs", "sub")), "каталог не создан");
        }

        [Fact]
        public void Resolve_Rooted_ReturnedAsIsAndCreatesDirectory()
        {
            var path = Path.Combine(root, "shots", "shot.png");

            var full = RepoPaths.Resolve(root, path);

            Assert.Equal(path, full);
            Assert.True(Directory.Exists(Path.Combine(root, "shots")), "каталог не создан");
        }

        [Fact]
        public void Resolve_BareName_CombinesWithRoot()
        {
            var full = RepoPaths.Resolve(root, "name.txt");

            Assert.Equal(Path.Combine(root, "name.txt"), full);
        }
    }
}

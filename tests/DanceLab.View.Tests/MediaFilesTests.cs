// T111f8sd8: безоконная проверка сущности «поиск файлов записи» (MediaFiles), вынесенной из
// MediaFeature по правилу размеров владельца. Заглушка окна — та же, что у MediaFeatureTests;
// WPF-элементы не создаются: файлы ищутся во временном каталоге, настоящие носители не открываются.

using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Сущность поиска файлов записи без окна (T111f8sd8): видео AIST++, музыка по
    /// токену mXXN, музыка из строки каталога игры.</summary>
    public class MediaFilesTests : IDisposable
    {
        private readonly string root;

        public MediaFilesTests()
        {
            root = Path.Combine(Path.GetTempPath(), "media-files-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Сущность с заглушкой окна: WPF не нужен, файлы ищутся от временного корня.</summary>
        private void Run(Action<MediaFiles, StubMediaHost> body)
        {
            var host = new StubMediaHost(root);
            var files = new MediaFiles(host);
            body(files, host);
        }

        /// <summary>Факт 1: пустое имя файла — null.</summary>
        [Fact]
        public void FindVideo_NullOrEmpty_ReturnsNull()
        {
            Run((files, _) =>
            {
                Assert.Null(files.FindVideo(null));
                Assert.Null(files.FindVideo(string.Empty));
            });
        }

        /// <summary>Факт 2: видео в data/aist/video/10M — прямой путь (раздел 13).</summary>
        [Fact]
        public void FindVideo_DirectFileUnder10M_ReturnsPath()
        {
            var dir = Path.Combine(root, "data", "aist", "video", "10M");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "gLO1.mp4"), "mp4");
            Run((files, _) =>
            {
                Assert.Equal(Path.Combine(dir, "gLO1.mp4"), files.FindVideo("gLO1.mp4"));
                Assert.Null(files.FindVideo("gZZ9.mp4")); // файла нет — null
            });
        }

        /// <summary>Факт 3: файла в 10M нет — поиск по подкаталогам data/aist/video.</summary>
        [Fact]
        public void FindVideo_SearchesSubdirectories()
        {
            var dir = Path.Combine(root, "data", "aist", "video", "sub");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "gLO2.mp4"), "mp4");
            Run((files, _) =>
            {
                Assert.Equal(Path.Combine(dir, "gLO2.mp4"), files.FindVideo("gLO2.mp4"));
            });
        }

        /// <summary>Факт 4: музыка записи (trial-sound, раздел 1) — файл от корня по токену mXXN;
        /// токена или файла нет — null.</summary>
        [Fact]
        public void FindMusic_ResolvesFromRepoRoot()
        {
            Directory.CreateDirectory(Path.Combine(root, "data", "aist", "audio", "wav"));
            File.WriteAllText(Path.Combine(root, "data", "aist", "audio", "wav", "mXX1.wav"), "wav");
            Run((files, _) =>
            {
                Assert.Equal(Path.Combine(root, "data", "aist", "audio", "wav", "mXX1.wav"), files.FindMusic("mXX1_hogehoge"));
                Assert.Null(files.FindMusic("hogehoge"));
                Assert.Null(files.FindMusic("mYY2_hogehoge"));
            });
        }

        /// <summary>Факт 5: музыка из строки каталога (trial-catalog, раздел 1, токен music=):
        /// путь существующего файла; записи нет в каталоге — null.</summary>
        [Fact]
        public void MusicFromCatalog_ResolvesCatalogEntry()
        {
            File.WriteAllText(Path.Combine(root, "music.wav"), "wav");
            Run((files, host) =>
            {
                var entry = new RecordEntry("mZZ3_hogehoge", "ZZ", false, "3", "smpl", music: "music.wav");
                host.CatalogValue = new List<DanceLab.Player.RecordEntry> { entry };
                Assert.Equal(Path.Combine(root, "music.wav"), files.MusicFromCatalog("mZZ3_hogehoge"));
                Assert.Null(files.MusicFromCatalog("mQQ4_hogehoge")); // записи нет в каталоге
            });
        }
    }
}

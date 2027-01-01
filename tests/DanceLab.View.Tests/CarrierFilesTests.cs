// CarrierFilesTests.cs — адаптер файлов ракурсов и носителей без окна (T112s-b1): подмена
// кода камеры в имени, существование файла ракурса во временном каталоге, пути носителей
// от корня репозитория. Окно не создаётся.
using System;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class CarrierFilesTests : IDisposable
    {
        private readonly string root;

        public CarrierFilesTests()
        {
            root = Path.Combine(Path.GetTempPath(), "carrier-files-tests-" + Guid.NewGuid().ToString("N"));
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
        public void WithCameraCode_ReplacesCode_AtMatchPositionOnly()
        {
            Assert.Equal("gLO_sBM_c03.mp4", CarrierFiles.WithCameraCode("gLO_sBM_c01.mp4", "c03")); // c01 даёт c03
            Assert.Equal("video.mp4", CarrierFiles.WithCameraCode("video.mp4", "c03"));             // кода нет: имя без изменений
            Assert.Equal("xc03c02.mp4", CarrierFiles.WithCameraCode("xc01c02.mp4", "c03"));         // заменяется только позиция совпадения
            Assert.Equal("c05.mp4", CarrierFiles.WithCameraCode("c01.mp4", "c05"));                 // код в начале имени
        }

        [Fact]
        public void CameraCode_ExtractsCode_OrNullWithoutMatch()
        {
            Assert.Equal("c07", CarrierFiles.CameraCode("mXX1_c07_video.mp4"));
            Assert.Null(CarrierFiles.CameraCode("video.mp4"));
        }

        [Fact]
        public void ViewFileExists_FindsFileInDirectoryOfCurrentVideo()
        {
            var current = Path.Combine(root, "rec_c01.mp4");
            File.WriteAllText(current, "x");
            File.WriteAllText(Path.Combine(root, "rec_c02.mp4"), "x");

            Assert.True(CarrierFiles.ViewFileExists(current, "rec_c02.mp4"));    // рядом с текущим видео: есть
            Assert.False(CarrierFiles.ViewFileExists(current, "rec_c03.mp4"));  // файла другого ракурса нет
            Assert.False(CarrierFiles.ViewFileExists(current, "nope_c01.mp4")); // чужого имени нет
            Assert.False(CarrierFiles.ViewFileExists("rec_c01.mp4", "rec_c02.mp4")); // у текущего файла нет каталога
        }

        [Fact]
        public void MediaPaths_AreBuiltFromRepoRoot()
        {
            Assert.Equal(Path.Combine(root, "data", "aist", "video", "10M", "gLO_c01.mp4"),
                CarrierFiles.VideoPath(root, "gLO_c01.mp4"));
            Assert.Equal(Path.Combine(root, "data", "aist", "video"),
                CarrierFiles.VideoRoot(root));
            Assert.Equal(Path.Combine(root, "data", "aist", "audio", "wav", "mLO1.wav"),
                CarrierFiles.MusicWavPath(root, "mLO1"));
            Assert.Equal(Path.Combine(root, "data", "derived", "trial", "gLO1.canonical.json"),
                CarrierFiles.TrialJsonPath(root, "gLO1"));
            Assert.Equal(Path.Combine(root, "data", "derived", "trial", "gLO1.cams.json"),
                CarrierFiles.TrialCamsPath(root, "gLO1"));
        }

        [Fact]
        public void HistoryPath_IsHistoryJsonl_InDirectoryOfProfilesFile()
        {
            var profiles = Path.Combine(root, "profiles.json");

            Assert.Equal(Path.Combine(root, "history", "gLO1.jsonl"), CarrierFiles.HistoryPath(profiles, "gLO1"));
        }

        [Fact]
        public void DeleteHistoryFile_RemovesExistingFile_AndIgnoresMissing()
        {
            var path = Path.Combine(root, "history", "gLO1.jsonl");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, "x");

            CarrierFiles.DeleteHistoryFile(path);

            Assert.False(File.Exists(path));
            CarrierFiles.DeleteHistoryFile(path); // файла нет — делать нечего, без ошибки
        }
    }
}

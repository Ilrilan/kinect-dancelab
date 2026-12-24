using System;
using System.IO;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Поверхность SceneFileWriter (T111f8sa4, выделен из SceneStore): запись во
    /// временный файл path + ".tmp" с заменой целевого, каталог создаётся, NaN пишется как null,
    /// даты с точностью до секунды в UTC.</summary>
    public class SceneFileWriterTests : IDisposable
    {
        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public SceneFileWriterTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-scene-writer-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(_dir, true);
            }
            catch
            {
                // каталог во временной папке: мгновенная занятость Windows не должна ломать тест
            }
        }

        [Fact]
        public void Save_NewPath_WritesVersion2CamelCaseWithoutTmp()
        {
            var path = Path.Combine(_dir, "scene.json");

            SceneFileWriter.Save(path, SceneStoreState.Empty);

            var text = File.ReadAllText(path);
            Assert.Contains("\"formatVersion\": 2", text, StringComparison.Ordinal);
            Assert.Contains("\"diagonalIn\": 65", text, StringComparison.Ordinal);
            Assert.Contains("\"facingDeg\": null", text, StringComparison.Ordinal);
            Assert.Contains("\"checkErrorM\": null", text, StringComparison.Ordinal);
            Assert.Contains("\"screen\": null", text, StringComparison.Ordinal);
            Assert.False(File.Exists(path + ".tmp"), "временный файл не удалён");
        }

        /// <summary>Замена существующего целевого через File.Replace: новое содержимое, временного файла нет.</summary>
        [Fact]
        public void Save_ExistingFile_IsReplacedAndTmpRemoved()
        {
            var path = Path.Combine(_dir, "scene.json");

            SceneFileWriter.Save(path, SceneStoreState.Empty);
            SceneFileWriter.Save(path, new SceneStoreState(SceneSettings.Empty.WithDiagonal(70.0), new SceneSettings[0]));

            var loaded = SceneFileReader.Load(path);
            Assert.Equal(70.0, loaded.Current.DiagonalIn);
            Assert.False(File.Exists(path + ".tmp"), "временный файл не удалён после замены");
        }

        [Fact]
        public void Save_MissingDirectories_Created()
        {
            var path = Path.Combine(_dir, "a", "b", "scene.json");

            SceneFileWriter.Save(path, SceneStoreState.Empty);

            Assert.True(File.Exists(path), "файл во вложенном каталоге не создан");
        }

        [Fact]
        public void Save_NullPathOrState_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => SceneFileWriter.Save(null!, SceneStoreState.Empty));
            Assert.Throws<ArgumentNullException>(() => SceneFileWriter.Save(Path.Combine(_dir, "scene.json"), null!));
        }

        /// <summary>Даты пишутся в UTC с точностью до секунды (миллисекунды отбрасываются).</summary>
        [Fact]
        public void Save_Dates_WrittenAsUtcSeconds()
        {
            var path = Path.Combine(_dir, "scene.json");
            var settings = SceneSettings.Empty
                .WithScreen(new ScreenPlane(new Vec3(0, 1.2, 0), 0.0, 0.0, 1.439, 0.809),
                    new DateTime(2026, 12, 18, 10, 0, 0, 123, DateTimeKind.Utc))
                .WithCheck(0.05, new DateTime(2026, 12, 18, 10, 5, 0, DateTimeKind.Utc));

            SceneFileWriter.Save(path, new SceneStoreState(settings, new SceneSettings[0]));

            var text = File.ReadAllText(path);
            Assert.Contains("\"calibratedUtc\": \"2026-12-18T10:00:00Z\"", text, StringComparison.Ordinal);
            Assert.Contains("\"checkedUtc\": \"2026-12-18T10:05:00Z\"", text, StringComparison.Ordinal);
        }
    }
}

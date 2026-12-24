using System;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Запись profiles.json (T111f8sb1, ProfileStoreWriter): каталог создаётся, временный файл заменяет целевой и не остаётся, camelCase и даты с точностью до секунды, null-аргументы.</summary>
    public class ProfileStoreWriterTests : IDisposable
    {
        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public ProfileStoreWriterTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-profile-writer-tests-" + Guid.NewGuid().ToString("N"));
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
        public void Save_NullPath_ThrowsArgumentNullException()
        {
            var state = new ProfileStoreState(new UserProfile[0], null);

            Assert.Throws<ArgumentNullException>(() => ProfileStoreWriter.Save(null!, state));
        }

        [Fact]
        public void Save_NullState_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => ProfileStoreWriter.Save(Path.Combine(_dir, "profiles.json"), null!));
        }

        [Fact]
        public void Save_CreatesDirectoryAndWritesCamelCaseJson()
        {
            var path = Path.Combine(_dir, "nested", "deeper", "profiles.json");
            var profile = UserProfile.Create("Alice", "#7FD3FF", Utc(2026, 12, 15, 9, 0, 0))
                .WithVersion(new BodyMeasures(1.82, 0.39, 0.31, 0.58, 0.92, 0.50, 165.0));

            ProfileStoreWriter.Save(path, new ProfileStoreState(new[] { profile }, profile.Id));

            var text = File.ReadAllText(path);
            Assert.True(File.Exists(path));
            Assert.Contains("\"formatVersion\": 1", text, StringComparison.Ordinal);
            Assert.Contains("\"heightM\": 1.82", text, StringComparison.Ordinal);
            Assert.Contains("\"lastUsedUtc\": \"2026-12-15T09:00:00Z\"", text, StringComparison.Ordinal);
        }

        [Fact]
        public void Save_ToNewPath_LeavesNoTmpFile()
        {
            var path = Path.Combine(_dir, "profiles.json");
            var profile = UserProfile.Create("Alice", "#7FD3FF", Utc(2026, 12, 15, 9, 0, 0));

            ProfileStoreWriter.Save(path, new ProfileStoreState(new[] { profile }, null));

            Assert.True(File.Exists(path));
            Assert.False(File.Exists(path + ".tmp"));
        }

        [Fact]
        public void Save_ToExistingPath_ReplacesContent()
        {
            var path = Path.Combine(_dir, "profiles.json");
            var first = UserProfile.Create("Alice", "#7FD3FF", Utc(2026, 12, 15, 9, 0, 0));
            var second = UserProfile.Create("Bob", "#FFC24A", Utc(2026, 12, 14, 8, 0, 0));

            ProfileStoreWriter.Save(path, new ProfileStoreState(new[] { first }, first.Id));
            ProfileStoreWriter.Save(path, new ProfileStoreState(new[] { second }, null));

            var text = File.ReadAllText(path);
            Assert.Contains("Bob", text, StringComparison.Ordinal);
            Assert.DoesNotContain("Alice", text, StringComparison.Ordinal);
            Assert.False(File.Exists(path + ".tmp"));
        }

        [Fact]
        public void Save_WritesDatesWithSecondsPrecision()
        {
            var path = Path.Combine(_dir, "profiles.json");
            var withMillis = new DateTime(2026, 12, 15, 9, 0, 0, 123, DateTimeKind.Utc);
            var profile = UserProfile.Create("Alice", "#7FD3FF", withMillis);

            ProfileStoreWriter.Save(path, new ProfileStoreState(new[] { profile }, null));

            var text = File.ReadAllText(path);
            Assert.Contains("\"createdUtc\": \"2026-12-15T09:00:00Z\"", text, StringComparison.Ordinal);
        }

        private static DateTime Utc(int year, int month, int day, int hour, int minute, int second)
        {
            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
        }
    }
}

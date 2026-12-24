using System;
using System.IO;
using System.Text.Json;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Чтение и разбор profiles.json (T111f8sb1, ProfileStoreReader): разбор корня, пропуск неполных профилей и версий, другая formatVersion, гашение ошибок Load в Empty.</summary>
    public class ProfileStoreReaderTests : IDisposable
    {
        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public ProfileStoreReaderTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-profile-reader-tests-" + Guid.NewGuid().ToString("N"));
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
        public void Parse_ValidRoot_ReturnsProfilesAndCurrentId()
        {
            var state = ProfileStoreReader.Parse(Json(@"{
  ""formatVersion"": 1,
  ""currentId"": ""11111111-1111-1111-1111-111111111111"",
  ""profiles"": [
    {
      ""id"": ""11111111-1111-1111-1111-111111111111"",
      ""name"": ""Alice"",
      ""colorHex"": ""#7FD3FF"",
      ""createdUtc"": ""2026-12-15T09:00:00Z"",
      ""lastUsedUtc"": ""2026-12-15T10:30:00Z"",
      ""versions"": [
        { ""heightM"": 1.82, ""shoulderM"": 0.39, ""hipM"": 0.31, ""armM"": 0.58, ""legM"": 0.92, ""torsoM"": 0.50, ""shoulderElevDeg"": 165.0 }
      ]
    }
  ]
}"));

            Assert.Single(state.Profiles);
            Assert.Equal("11111111-1111-1111-1111-111111111111", state.Profiles[0].Id);
            Assert.Equal("Alice", state.Profiles[0].Name);
            Assert.Equal("#7FD3FF", state.Profiles[0].ColorHex);
            Assert.Single(state.Profiles[0].Versions);
            Assert.Equal(1.82, state.Profiles[0].Versions[0].HeightM);
            Assert.Equal(165.0, state.Profiles[0].Versions[0].ShoulderElevDeg);
            Assert.Equal("11111111-1111-1111-1111-111111111111", state.CurrentId);
        }

        [Fact]
        public void Parse_SkipsProfileWithoutRequiredField()
        {
            var state = ProfileStoreReader.Parse(Json(@"{
  ""formatVersion"": 1,
  ""currentId"": null,
  ""profiles"": [
    { ""id"": ""22222222-2222-2222-2222-222222222222"", ""colorHex"": ""#FFC24A"", ""createdUtc"": ""2026-12-14T08:00:00Z"", ""lastUsedUtc"": ""2026-12-14T08:00:00Z"" }
  ]
}"));

            Assert.Empty(state.Profiles);
            Assert.Null(state.CurrentId);
        }

        [Fact]
        public void Parse_WrongFormatVersion_ThrowsInvalidData()
        {
            var root = Json(@"{
  ""formatVersion"": 99,
  ""currentId"": null,
  ""profiles"": []
}");

            Assert.Throws<InvalidDataException>(() => ProfileStoreReader.Parse(root));
        }

        [Fact]
        public void Parse_SkipsVersionWithMissingField()
        {
            var state = ProfileStoreReader.Parse(Json(@"{
  ""formatVersion"": 1,
  ""currentId"": null,
  ""profiles"": [
    {
      ""id"": ""33333333-3333-3333-3333-333333333333"",
      ""name"": ""Bob"",
      ""colorHex"": ""#7FD3FF"",
      ""createdUtc"": ""2026-12-15T09:00:00Z"",
      ""lastUsedUtc"": ""2026-12-15T09:00:00Z"",
      ""versions"": [
        { ""heightM"": 1.82, ""shoulderM"": 0.39, ""hipM"": 0.31, ""armM"": 0.58, ""torsoM"": 0.50, ""shoulderElevDeg"": 165.0 }
      ]
    }
  ]
}"));

            Assert.Single(state.Profiles);
            Assert.Empty(state.Profiles[0].Versions);
        }

        [Fact]
        public void Load_MissingFile_GivesEmpty()
        {
            var loaded = ProfileStoreReader.Load(Path.Combine(_dir, "missing.json"));

            Assert.Empty(loaded.Profiles);
            Assert.Null(loaded.Current);
        }

        [Fact]
        public void Load_DamagedJson_GivesEmpty()
        {
            var path = Path.Combine(_dir, "broken.json");
            File.WriteAllText(path, "{ это не json");

            var loaded = ProfileStoreReader.Load(path);

            Assert.Empty(loaded.Profiles);
            Assert.Null(loaded.Current);
        }

        /// <summary>Корень JSON для Parse: сам документ разбирается как JsonDocument, как это делает Load.</summary>
        private static JsonElement Json(string text)
        {
            using var doc = JsonDocument.Parse(text);
            return doc.RootElement.Clone();
        }
    }
}

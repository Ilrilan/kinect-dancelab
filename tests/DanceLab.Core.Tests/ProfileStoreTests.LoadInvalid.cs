using System;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class ProfileStoreTests
    {

        /// <summary>tutorialDoneUtc: поле отсутствует или null — не пройдено (null), не дата или число — весь файл Empty (specs/player/trial-gesture-menu.md, S80, T75).</summary>
        [Fact]
        public void Load_TutorialDoneUtc_MissingNullAndBadTypes()
        {
            var path = Path.Combine(_dir, "profiles.json");

            // Поле отсутствует.
            File.WriteAllText(path, ProfileJson(""));
            var missing = ProfileStore.Load(path);
            Assert.Single(missing.Profiles);
            Assert.Null(missing.Profiles[0].TutorialDoneUtc);

            // Явный null.
            File.WriteAllText(path, ProfileJson("      \"tutorialDoneUtc\": null,\n"));
            var nullField = ProfileStore.Load(path);
            Assert.Single(nullField.Profiles);
            Assert.Null(nullField.Profiles[0].TutorialDoneUtc);

            // Не дата (строка) — весь файл Empty.
            File.WriteAllText(path, ProfileJson("      \"tutorialDoneUtc\": \"not a date\",\n"));
            var notDate = ProfileStore.Load(path);
            Assert.Empty(notDate.Profiles);
            Assert.Null(notDate.Current);

            // Число — весь файл Empty.
            File.WriteAllText(path, ProfileJson("      \"tutorialDoneUtc\": 42,\n"));
            var number = ProfileStore.Load(path);
            Assert.Empty(number.Profiles);
            Assert.Null(number.Current);
        }

        [Fact]
        public void Load_MissingFile_ReturnsEmpty()
        {
            var loaded = ProfileStore.Load(Path.Combine(_dir, "missing.json"));

            Assert.Empty(loaded.Profiles);
            Assert.Null(loaded.Current);
        }

        [Fact]
        public void Load_DamagedFile_ReturnsEmpty()
        {
            var empty = Path.Combine(_dir, "empty.json");
            var broken = Path.Combine(_dir, "broken.json");
            var otherVersion = Path.Combine(_dir, "version99.json");
            File.WriteAllText(empty, "");
            File.WriteAllText(broken, "{ это не json");
            File.WriteAllText(otherVersion, "{\"formatVersion\": 99, \"currentId\": null, \"profiles\": []}");

            foreach (var path in new[] { empty, broken, otherVersion })
            {
                var loaded = ProfileStore.Load(path);
                Assert.Empty(loaded.Profiles);
                Assert.Null(loaded.Current);
            }
        }

        [Fact]
        public void Load_IgnoresUnknownFields()
        {
            var path = Path.Combine(_dir, "profiles.json");
            File.WriteAllText(path, @"{
  ""formatVersion"": 1,
  ""extra"": 1,
  ""currentId"": null,
  ""profiles"": [
    {
      ""id"": ""11111111-1111-1111-1111-111111111111"",
      ""name"": ""Миша"",
      ""colorHex"": ""#7FD3FF"",
      ""createdUtc"": ""2026-12-15T09:00:00Z"",
      ""lastUsedUtc"": ""2026-12-15T09:00:00Z"",
      ""extraField"": true
    }
  ]
}");

            var loaded = ProfileStore.Load(path);

            Assert.Single(loaded.Profiles);
            Assert.Equal("11111111-1111-1111-1111-111111111111", loaded.Profiles[0].Id);
            Assert.Equal("Миша", loaded.Profiles[0].Name);
            Assert.Empty(loaded.Profiles[0].Versions);
        }

        [Fact]
        public void Load_SkipsVersionWithoutField()
        {
            var path = Path.Combine(_dir, "profiles.json");
            File.WriteAllText(path, @"{
  ""formatVersion"": 1,
  ""currentId"": null,
  ""profiles"": [
    {
      ""id"": ""22222222-2222-2222-2222-222222222222"",
      ""name"": ""Аня"",
      ""colorHex"": ""#FFC24A"",
      ""createdUtc"": ""2026-12-15T09:00:00Z"",
      ""lastUsedUtc"": ""2026-12-15T09:00:00Z"",
      ""versions"": [
        { ""heightM"": 1.82, ""shoulderM"": 0.39, ""hipM"": 0.31, ""armM"": 0.58, ""legM"": 0.92, ""torsoM"": 0.50, ""shoulderElevDeg"": 165.0 },
        { ""heightM"": 1.83, ""shoulderM"": 0.40, ""hipM"": 0.32, ""armM"": 0.59, ""torsoM"": 0.51, ""shoulderElevDeg"": 166.0 }
      ]
    }
  ]
}");

            var loaded = ProfileStore.Load(path);

            Assert.Single(loaded.Profiles);
            Assert.Single(loaded.Profiles[0].Versions);
            Assert.Equal(1.82, loaded.Profiles[0].Versions[0].HeightM);
            Assert.Equal(0.92, loaded.Profiles[0].Versions[0].LegM);
            Assert.Equal(165.0, loaded.Profiles[0].Versions[0].ShoulderElevDeg);
        }

        [Fact]
        public void Load_CurrentIdWithoutProfile_GivesNullCurrent()
        {
            var path = Path.Combine(_dir, "profiles.json");
            File.WriteAllText(path, @"{
  ""formatVersion"": 1,
  ""currentId"": ""99999999-9999-9999-9999-999999999999"",
  ""profiles"": [
    {
      ""id"": ""33333333-3333-3333-3333-333333333333"",
      ""name"": ""Миша"",
      ""colorHex"": ""#7FD3FF"",
      ""createdUtc"": ""2026-12-15T09:00:00Z"",
      ""lastUsedUtc"": ""2026-12-15T09:00:00Z""
    }
  ]
}");

            var loaded = ProfileStore.Load(path);

            Assert.Single(loaded.Profiles);
            Assert.Null(loaded.CurrentId);
            Assert.Null(loaded.Current);
        }

        /// <summary>JSON одного профиля: tutorialDoneField — готовый фрагмент поля с запятой и переводом строки ("" — поле отсутствует).</summary>
        private static string ProfileJson(string tutorialDoneField)
        {
            var head = @"{
  ""formatVersion"": 1,
  ""currentId"": null,
  ""profiles"": [
    {
      ""id"": ""55555555-5555-5555-5555-555555555555"",
      ""name"": ""Миша"",
      ""colorHex"": ""#7FD3FF"",
      ""createdUtc"": ""2026-12-15T09:00:00Z"",
      ""lastUsedUtc"": ""2026-12-15T10:00:00Z"",
";
            var tail = @"      ""versions"": []
    }
  ]
}";
            return head + tutorialDoneField + tail;
        }
    }
}
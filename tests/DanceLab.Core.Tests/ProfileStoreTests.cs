using System;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Хранилище профилей (specs/player/trial-pre-game.md, S68, T67): круг Save → Load, повреждённые файлы, пропуск версий и полей, временный файл, ProfileStoreState.</summary>
    public class ProfileStoreTests : IDisposable
    {
        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public ProfileStoreTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-profile-tests-" + Guid.NewGuid().ToString("N"));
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
        public void SaveThenLoad_RoundTripsProfilesAndCurrent()
        {
            var first = UserProfile.Create("Миша", "#7FD3FF", Utc(2026, 12, 15, 9, 0, 0))
                .WithVersion(M(1.82, 0.39, 0.31, 0.58, 0.92, 0.50, 165.0))
                .WithVersion(M(1.83, 0.40, 0.32, 0.59, 0.93, 0.51, 166.0))
                .WithLastUsed(Utc(2026, 12, 15, 10, 30, 0))
                .WithTutorialDone(Utc(2026, 12, 15, 11, 0, 0));
            var second = UserProfile.Create("Аня", "#FFC24A", Utc(2026, 12, 14, 8, 0, 0));
            var state = new ProfileStoreState(new[] { first, second }, first.Id);
            var path = Path.Combine(_dir, "profiles.json");

            ProfileStore.Save(path, state);

            // Дата с точностью до секунды (UtcSecondsConverter работает и для DateTime?).
            Assert.Contains("\"tutorialDoneUtc\": \"2026-12-15T11:00:00Z\"", File.ReadAllText(path), StringComparison.Ordinal);

            var loaded = ProfileStore.Load(path);

            Assert.Equal(2, loaded.Profiles.Count);
            Assert.Equal(first.Id, loaded.Profiles[0].Id);
            Assert.Equal("Миша", loaded.Profiles[0].Name);
            Assert.Equal("#7FD3FF", loaded.Profiles[0].ColorHex);
            Assert.Equal(second.Id, loaded.Profiles[1].Id);
            Assert.Equal("Аня", loaded.Profiles[1].Name);
            Assert.Equal("#FFC24A", loaded.Profiles[1].ColorHex);
            AssertDate(first.CreatedUtc, loaded.Profiles[0].CreatedUtc);
            AssertDate(first.LastUsedUtc, loaded.Profiles[0].LastUsedUtc);
            AssertDate(first.TutorialDoneUtc!.Value, loaded.Profiles[0].TutorialDoneUtc!.Value);
            AssertDate(second.CreatedUtc, loaded.Profiles[1].CreatedUtc);
            Assert.Null(loaded.Profiles[1].TutorialDoneUtc);
            Assert.Equal(2, loaded.Profiles[0].Versions.Count);
            Assert.Equal(1.82, loaded.Profiles[0].Versions[0].HeightM);
            Assert.Equal(0.39, loaded.Profiles[0].Versions[0].ShoulderM);
            Assert.Equal(0.31, loaded.Profiles[0].Versions[0].HipM);
            Assert.Equal(0.58, loaded.Profiles[0].Versions[0].ArmM);
            Assert.Equal(0.92, loaded.Profiles[0].Versions[0].LegM);
            Assert.Equal(0.50, loaded.Profiles[0].Versions[0].TorsoM);
            Assert.Equal(165.0, loaded.Profiles[0].Versions[0].ShoulderElevDeg);
            Assert.Equal(1.83, loaded.Profiles[0].Versions[1].HeightM);
            Assert.Equal(0.40, loaded.Profiles[0].Versions[1].ShoulderM);
            Assert.Equal(0.32, loaded.Profiles[0].Versions[1].HipM);
            Assert.Equal(0.59, loaded.Profiles[0].Versions[1].ArmM);
            Assert.Equal(0.93, loaded.Profiles[0].Versions[1].LegM);
            Assert.Equal(0.51, loaded.Profiles[0].Versions[1].TorsoM);
            Assert.Equal(166.0, loaded.Profiles[0].Versions[1].ShoulderElevDeg);
            Assert.Equal(first.Id, loaded.CurrentId);
            Assert.NotNull(loaded.Current);
            Assert.Equal(first.Id, loaded.Current!.Id);
        }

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

        [Fact]
        public void Save_TwiceOverwritesAndLeavesNoTmp()
        {
            var path = Path.Combine(_dir, "profiles.json");
            var first = UserProfile.Create("Миша", "#7FD3FF", Utc(2026, 12, 15, 9, 0, 0));
            var second = UserProfile.Create("Аня", "#FFC24A", Utc(2026, 12, 15, 10, 0, 0));

            ProfileStore.Save(path, new ProfileStoreState(new[] { first, second }, first.Id));
            ProfileStore.Save(path, new ProfileStoreState(new[] { second }, null));

            var loaded = ProfileStore.Load(path);
            Assert.Single(loaded.Profiles);
            Assert.Equal(second.Id, loaded.Profiles[0].Id);
            Assert.Equal("Аня", loaded.Profiles[0].Name);
            Assert.Null(loaded.CurrentId);
            Assert.False(File.Exists(path + ".tmp"));
        }

        [Fact]
        public void WithCurrent_UnknownId_GivesNullCurrent()
        {
            var profile = UserProfile.Create("Миша", "#7FD3FF", Utc(2026, 12, 15, 9, 0, 0));
            var state = new ProfileStoreState(new[] { profile }, profile.Id);

            var changed = state.WithCurrent("нет-такого-id");

            Assert.Null(changed.CurrentId);
            Assert.Null(changed.Current);
            Assert.Single(changed.Profiles);
        }

        [Fact]
        public void WithProfiles_MissingCurrentProfile_GivesNullCurrentId()
        {
            var profile = UserProfile.Create("Миша", "#7FD3FF", Utc(2026, 12, 15, 9, 0, 0));
            var state = new ProfileStoreState(new[] { profile }, profile.Id);

            var changed = state.WithProfiles(new UserProfile[0]);

            Assert.Empty(changed.Profiles);
            Assert.Null(changed.CurrentId);
            Assert.Null(changed.Current);
        }

        [Fact]
        public void Constructor_NullProfiles_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new ProfileStoreState(null!, null));
        }

        [Fact]
        public void DefaultPath_IsAbsoluteUnderDataProfiles()
        {
            var separator = Path.DirectorySeparatorChar;
            var suffix = "data" + separator + "profiles" + separator + "profiles.json";

            Assert.True(Path.IsPathRooted(ProfileStore.DefaultPath));
            Assert.EndsWith(suffix, ProfileStore.DefaultPath, StringComparison.Ordinal);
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

        /// <summary>Мерки напрямую: рост, плечи, таз, руки, ноги, торс, угол.</summary>
        private static BodyMeasures M(double height, double shoulder, double hip, double arm, double leg, double torso, double elevation)
        {
            return new BodyMeasures(height, shoulder, hip, arm, leg, torso, elevation);
        }

        private static DateTime Utc(int year, int month, int day, int hour, int minute, int second)
        {
            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
        }

        /// <summary>Дата с точностью до секунды, как она хранится в profiles.json, плюс проверка UTC.</summary>
        private static void AssertDate(DateTime expected, DateTime actual)
        {
            Assert.Equal(Seconds(expected), Seconds(actual));
            Assert.Equal(DateTimeKind.Utc, actual.Kind);
        }

        private static DateTime Seconds(DateTime utc)
        {
            return new DateTime(utc.Ticks - (utc.Ticks % TimeSpan.TicksPerSecond), DateTimeKind.Utc);
        }
    }
}

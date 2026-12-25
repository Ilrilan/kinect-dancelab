using System;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;
using static DanceLab.Core.Tests.ProfileStoreHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>Хранилище профилей (specs/player/trial-pre-game.md, S68, T67): круг Save → Load, повреждённые файлы, пропуск версий и полей, временный файл, ProfileStoreState.</summary>
    public partial class ProfileStoreTests
    {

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

        /// <summary>Мерки напрямую: рост, плечи, таз, руки, ноги, торс, угол.</summary>
        private static BodyMeasures M(double height, double shoulder, double hip, double arm, double leg, double torso, double elevation)
        {
            return new BodyMeasures(height, shoulder, hip, arm, leg, torso, elevation);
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
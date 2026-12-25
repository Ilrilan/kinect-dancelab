using System;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Поверхность PlayerKnownBuilds (T111f8sl5): известные сложения пикеру —
    /// играют вдвоём (оба места закрепили профили) — мерки каждого профиля с валидным
    /// Reference; иначе соло — мерки текущего профиля, если валидны; действительных нет —
    /// пустой список (правило входа). Вынесено из MainWindow.Capture.cs (KnownBuilds).</summary>
    public class PlayerKnownBuildsTests
    {
        /// <summary>Мерки первого сложения: рост 1,70 м.</summary>
        private static readonly BodyMeasures M = new BodyMeasures(1.70, 0.40, 0.30, 0.55, 0.85, 0.55, 10.0);

        /// <summary>Мерки второго сложения: рост на 15 см больше, плечи шире на 10 %.</summary>
        private static readonly BodyMeasures N = new BodyMeasures(1.85, 0.44, 0.30, 0.55, 0.85, 0.55, 10.0);

        private static readonly DateTime Utc = new DateTime(2026, 12, 21, 0, 0, 0, DateTimeKind.Utc);

        [Fact]
        public void Solo_ValidCurrentProfile_GivesOneBuild()
        {
            var profile = UserProfile.Restore("p1", "Аня", "#112233", Utc, Utc, new[] { M });

            var build = Assert.Single(PlayerKnownBuilds.Collect(new UserProfile?[] { null, null }, profile));

            Assert.True(build.IsValid);
            Assert.Equal(M.HeightM, build.HeightM, 9);
        }

        [Fact]
        public void Solo_InvalidOrMissingCurrent_GivesEmptyList()
        {
            var fresh = UserProfile.Create("Гость", "#445566", Utc); // Reference невалиден

            Assert.Empty(PlayerKnownBuilds.Collect(new UserProfile?[] { null, null }, fresh));
            Assert.Empty(PlayerKnownBuilds.Collect(new UserProfile?[] { null, null }, null));
        }

        [Fact]
        public void Duo_BothValid_GivesTwoBuildsInSlotOrder()
        {
            var left = UserProfile.Restore("l", "Аня", "#112233", Utc, Utc, new[] { M });
            var right = UserProfile.Restore("r", "Гость", "#445566", Utc, Utc, new[] { N });

            var builds = PlayerKnownBuilds.Collect(new UserProfile?[] { left, right }, left);

            Assert.Equal(2, builds.Count);
            Assert.Equal(M.HeightM, builds[0].HeightM, 9);
            Assert.Equal(N.HeightM, builds[1].HeightM, 9);
        }

        [Fact]
        public void Duo_InvalidSlotSkipped_GivesOnlyValidBuilds()
        {
            var valid = UserProfile.Restore("v", "Аня", "#112233", Utc, Utc, new[] { M });
            var fresh = UserProfile.Create("Гость", "#445566", Utc); // Reference невалиден

            var build = Assert.Single(PlayerKnownBuilds.Collect(new UserProfile?[] { valid, fresh }, null));

            Assert.Equal(M.HeightM, build.HeightM, 9);
        }

        [Fact]
        public void SecondSlotMissingProfile_FallsBackToSolo()
        {
            var profile = UserProfile.Restore("p1", "Аня", "#112233", Utc, Utc, new[] { N });

            var build = Assert.Single(PlayerKnownBuilds.Collect(new UserProfile?[] { profile, null }, profile));

            Assert.Equal(N.HeightM, build.HeightM, 9);
        }
    }
}

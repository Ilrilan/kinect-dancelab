using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using Xunit;
using static DanceLab.Core.Tests.ProfileTestsHelpers;

namespace DanceLab.Core.Tests
{
    public partial class ProfileTests
    {
        /// <summary>Создание профиля, правки-копии и история из 25 версий до 20 последних.</summary>
        [Fact]
        public void ProfileCreateAndVersionHistory()
        {
            var utc = new DateTime(2026, 12, 15, 12, 0, 0, DateTimeKind.Utc);
            var profile = UserProfile.Create("Танцор", "#7FD3FF", utc);
            Assert.True(Guid.TryParse(profile.Id, out _));
            Assert.Empty(profile.Versions);
            Assert.False(profile.Reference.IsValid);
            Assert.Equal(utc, profile.CreatedUtc);
            Assert.Equal(utc, profile.LastUsedUtc);

            // Правки возвращают копию с заменённым полем.
            var renamed = profile.WithName("Втора");
            Assert.Equal("Втора", renamed.Name);
            Assert.Equal(profile.Id, renamed.Id);
            var recolored = renamed.WithColor("#FFC24A");
            Assert.Equal("#FFC24A", recolored.ColorHex);
            var later = new DateTime(2026, 12, 15, 13, 0, 0, DateTimeKind.Utc);
            var used = recolored.WithLastUsed(later);
            Assert.Equal(later, used.LastUsedUtc);
            Assert.Equal(utc, used.CreatedUtc);

            // Невалидные мерки возвращают тот же экземпляр без изменений.
            var updated = used.WithVersion(Sample(0.00));
            Assert.Same(updated, updated.WithVersion(InvalidMeasures()));

            for (var k = 0; k < 25; k++)
            {
                updated = updated.WithVersion(M(1.60 + (0.01 * k), 0.40, 0.20, 0.56, 0.80, 0.50, 90));
            }

            Assert.Equal(UserProfile.MaxVersions, updated.Versions.Count);
            Assert.Equal(1.60 + (0.01 * 5), updated.Versions[0].HeightM, 10);

            // Reference — среднее ростов версий k = 5..24.
            var sum = 0.0;
            for (var k = 5; k < 25; k++)
            {
                sum += 1.60 + (0.01 * k);
            }

            Assert.Equal(sum / 20, updated.Reference.HeightM, 10);
        }

        /// <summary>TutorialDoneUtc: Create даёт null, Restore читает дату, все With-методы переносят значение, WithTutorialDone ставит дату, не трогая LastUsedUtc, имя и цвет (specs/player/trial-gesture-menu.md, S80, T75).</summary>
        [Fact]
        public void TutorialDonePropagatesAndWithTutorialDoneSets()
        {
            var utc = new DateTime(2026, 12, 15, 12, 0, 0, DateTimeKind.Utc);
            var done = new DateTime(2026, 12, 15, 12, 0, 0, DateTimeKind.Utc);

            Assert.Null(UserProfile.Create("А", "#7FD3FF", utc).TutorialDoneUtc);

            var restored = UserProfile.Restore("44444444-4444-4444-4444-444444444444", "Миша", "#7FD3FF", utc, utc, new BodyMeasures[0], done);
            Assert.Equal(done, restored.TutorialDoneUtc);

            // Все With-методы переносят TutorialDoneUtc.
            var renamed = restored.WithName("Втора");
            Assert.Equal(done, renamed.TutorialDoneUtc);
            var recolored = renamed.WithColor("#FFC24A");
            Assert.Equal(done, recolored.TutorialDoneUtc);
            var used = recolored.WithLastUsed(new DateTime(2026, 12, 15, 13, 0, 0, DateTimeKind.Utc));
            Assert.Equal(done, used.TutorialDoneUtc);
            var versioned = used.WithVersion(M(1.82, 0.39, 0.31, 0.58, 0.92, 0.50, 165.0));
            Assert.Equal(done, versioned.TutorialDoneUtc);

            // WithTutorialDone ставит дату; LastUsedUtc, имя и цвет прежние.
            var finished = versioned.WithTutorialDone(new DateTime(2026, 12, 15, 13, 30, 0, DateTimeKind.Utc));
            Assert.Equal(new DateTime(2026, 12, 15, 13, 30, 0, DateTimeKind.Utc), finished.TutorialDoneUtc);
            Assert.Equal(versioned.LastUsedUtc, finished.LastUsedUtc);
            Assert.Equal("Втора", finished.Name);
            Assert.Equal("#FFC24A", finished.ColorHex);

            // Kind Unspecified приводится к UTC.
            var unspecified = UserProfile.Create("А", "#7FD3FF", utc).WithTutorialDone(new DateTime(2026, 12, 15, 14, 0, 0));
            Assert.Equal(new DateTime(2026, 12, 15, 14, 0, 0, DateTimeKind.Utc), unspecified.TutorialDoneUtc);
        }
        /// <summary>Restore: прежний id, даты и версии сохраняются, Reference равен среднему версий, null-аргументы запрещены.</summary>
        [Fact]
        public void RestorePreservesIdDatesVersionsAndReference()
        {
            var versions = new[]
            {
                M(1.82, 0.39, 0.31, 0.58, 0.92, 0.50, 165.0),
                M(1.83, 0.40, 0.32, 0.59, 0.93, 0.51, 166.0),
            };
            var created = new DateTime(2026, 12, 14, 9, 0, 0, DateTimeKind.Utc);
            var lastUsed = new DateTime(2026, 12, 15, 10, 30, 0, DateTimeKind.Utc);

            var restored = UserProfile.Restore("44444444-4444-4444-4444-444444444444", "Миша", "#7FD3FF", created, lastUsed, versions);

            Assert.Equal("44444444-4444-4444-4444-444444444444", restored.Id);
            Assert.Equal("Миша", restored.Name);
            Assert.Equal("#7FD3FF", restored.ColorHex);
            Assert.Equal(created, restored.CreatedUtc);
            Assert.Equal(lastUsed, restored.LastUsedUtc);
            Assert.Equal(2, restored.Versions.Count);
            Assert.Equal(1.82, restored.Versions[0].HeightM, 10);
            Assert.Equal(166.0, restored.Versions[1].ShoulderElevDeg, 10);

            // Reference равен среднему версий по каждой величине.
            Assert.Equal((1.82 + 1.83) / 2, restored.Reference.HeightM, 10);
            Assert.Equal((165.0 + 166.0) / 2, restored.Reference.ShoulderElevDeg, 10);

            Assert.Throws<ArgumentNullException>(() => UserProfile.Restore(null!, "Миша", "#7FD3FF", created, lastUsed, versions));
            Assert.Throws<ArgumentNullException>(() => UserProfile.Restore("id", null!, "#7FD3FF", created, lastUsed, versions));
            Assert.Throws<ArgumentNullException>(() => UserProfile.Restore("id", "Миша", null!, created, lastUsed, versions));
            Assert.Throws<ArgumentNullException>(() => UserProfile.Restore("id", "Миша", "#7FD3FF", created, lastUsed, null!));
        }
    }
}

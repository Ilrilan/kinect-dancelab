using System;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;
using static DanceLab.Core.Tests.ProfileStoreHelpers;

namespace DanceLab.Core.Tests
{
    [Collection("DanceLab.Core.Tests.ProfileStoreTests")]
    public partial class ProfileStoreTests
    {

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
    }
}
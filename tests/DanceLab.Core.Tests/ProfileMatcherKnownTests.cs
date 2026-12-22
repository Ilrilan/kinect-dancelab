// T111f8ai: одно правило «профиль узнан» (ProfileMatcher.IsKnown) вместо повторов условия
// «профиль есть и сходство не ниже порога» в коде входа (specs/player/trial-architecture.md,
// задача T111f8, задача T111f8ai).

using System;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// IsKnown (T111f8ai): профиль узнан — совпадение есть, профиль найден и сходство не ниже
    /// KnownAt (S60–S62).
    /// </summary>
    public class ProfileMatcherKnownTests
    {
        private static UserProfile Profile()
        {
            return UserProfile.Create("Танцор", "#7FD3FF", new DateTime(2026, 12, 15, 12, 0, 0, DateTimeKind.Utc));
        }

        /// <summary>Совпадения нет — профиль не узнан.</summary>
        [Fact]
        public void NullMatch_IsNotKnown()
        {
            Assert.False(ProfileMatcher.IsKnown(null));
        }

        /// <summary>Профиль не найден, сходство любое — не узнан.</summary>
        [Fact]
        public void NullProfile_IsNotKnown()
        {
            Assert.False(ProfileMatcher.IsKnown(new ProfileMatch(null, 0.9)));
        }

        /// <summary>Профиль найден, сходство ровно KnownAt — узнан (порог включён).</summary>
        [Fact]
        public void SimilarityAtKnownAt_IsKnown()
        {
            Assert.True(ProfileMatcher.IsKnown(new ProfileMatch(Profile(), ProfileMatcher.KnownAt)));
        }

        /// <summary>Профиль найден, сходство ниже KnownAt — не узнан.</summary>
        [Fact]
        public void SimilarityBelowKnownAt_IsNotKnown()
        {
            Assert.False(ProfileMatcher.IsKnown(new ProfileMatch(Profile(), ProfileMatcher.KnownAt - 0.01)));
        }
    }
}

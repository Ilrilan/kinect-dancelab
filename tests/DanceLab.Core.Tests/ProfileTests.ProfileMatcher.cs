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
        /// <summary>Мерки с теми же пропорциями, что в стойке из проверки чисел.</summary>
        private static BodyMeasures Proportional(double height)
        {
            return M(height, height * 0.40 / 1.70, height * 0.20 / 1.70, height * 0.56 / 1.70, height * 0.80 / 1.70, height * 0.50 / 1.70, 90.0);
        }
        /// <summary>Сходство: одинаковые — 1, рост +0.04 при тех же пропорциях — exp(−0.5), +15 процентов — ниже SuggestAt, невалидные — 0.</summary>
        [Fact]
        public void Similarity()
        {
            var baseM = Sample(0.00);
            Assert.Equal(1.0, ProfileMatcher.Similarity(baseM, baseM), 12);

            // Все мерки масштабированы на 1 + 0.04 / рост: различие только в росте, ровно 0.04.
            var scale = 1.0 + (0.04 / baseM.HeightM);
            var scaled = M(
                baseM.HeightM * scale,
                baseM.ShoulderM * scale,
                baseM.HipM * scale,
                baseM.ArmM * scale,
                baseM.LegM * scale,
                baseM.TorsoM * scale,
                baseM.ShoulderElevDeg);
            Assert.Equal(Math.Exp(-0.5), ProfileMatcher.Similarity(baseM, scaled), 12);

            // Все мерки больше на 15 процентов — сходство ниже порога предложения.
            var bigger = M(
                baseM.HeightM * 1.15,
                baseM.ShoulderM * 1.15,
                baseM.HipM * 1.15,
                baseM.ArmM * 1.15,
                baseM.LegM * 1.15,
                baseM.TorsoM * 1.15,
                baseM.ShoulderElevDeg);
            Assert.True(ProfileMatcher.Similarity(baseM, bigger) < ProfileMatcher.SuggestAt);

            Assert.Equal(0.0, ProfileMatcher.Similarity(InvalidMeasures(), baseM), 12);
            Assert.Equal(0.0, ProfileMatcher.Similarity(baseM, InvalidMeasures()), 12);
        }

        /// <summary>Match: пустой список — null и 0, из двух профилей выбран ближний по росту, невалидные мерки — null и 0.</summary>
        [Fact]
        public void MatchPicksBestProfile()
        {
            var utc = new DateTime(2026, 12, 15, 12, 0, 0, DateTimeKind.Utc);
            var profile170 = UserProfile.Create("Низкий", "#7FD3FF", utc).WithVersion(Proportional(1.70));
            var profile190 = UserProfile.Create("Высокий", "#FFC24A", utc).WithVersion(Proportional(1.90));
            var profiles = new List<UserProfile> { profile170, profile190 };
            var measures = Proportional(1.72);

            var match = ProfileMatcher.Match(measures, profiles);
            Assert.Same(profile170, match.Profile);
            Assert.Equal(ProfileMatcher.Similarity(measures, profile170.Reference), match.Similarity, 12);

            var empty = ProfileMatcher.Match(measures, new List<UserProfile>());
            Assert.Null(empty.Profile);
            Assert.Equal(0.0, empty.Similarity, 12);

            var invalid = ProfileMatcher.Match(InvalidMeasures(), profiles);
            Assert.Null(invalid.Profile);
            Assert.Equal(0.0, invalid.Similarity, 12);
        }
    }
}

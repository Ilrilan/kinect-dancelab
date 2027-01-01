// ProfilesFeatureTests.Owners.cs — факты операций владельца профилей (T112s-c5):
// ReplaceProfile, SetCurrent, ClearCurrent пишут состояние как владелец. Фикстура и
// заглушки — в ProfilesFeatureTests.Helpers.cs, окно не создаётся.

using System;
using System.Linq;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Операции владельца профилей (T112s-c5): замена профиля, смена и снятие
    /// текущего — частичная часть ProfilesFeatureTests.</summary>
    public partial class ProfilesFeatureTests
    {
        private static BodyMeasures Measures() => new BodyMeasures(1.70, 0.40, 0.30, 0.55, 0.85, 0.55, 10.0);

        /// <summary>Факт: ReplaceProfile заменяет профиль с тем же идентификатором, текущий не меняется.</summary>
        [Fact]
        public void ReplaceProfile_SwapsSameId_KeepsCurrent()
        {
            var stale = NewProfile("Аня");
            var other = NewProfile("Боря");
            feature.profiles = new ProfileStoreState(new[] { stale, other }, stale.Id);
            var fresh = stale.WithVersion(Measures());

            ((IProfilesActions)feature).ReplaceProfile(fresh);

            Assert.Same(fresh, feature.profiles.Profiles.Single(p => p.Id == fresh.Id));
            Assert.Same(other, feature.profiles.Profiles.Single(p => p.Id == other.Id));
            Assert.Equal(2, feature.profiles.Profiles.Count);
            Assert.Equal(stale.Id, feature.profiles.CurrentId); // текущий не меняется
        }

        /// <summary>Факт: SetCurrent ставит текущим профиль по идентификатору, список не меняется.</summary>
        [Fact]
        public void SetCurrent_SetsCurrentId_KeepsList()
        {
            var first = NewProfile("Аня");
            var second = NewProfile("Боря");
            feature.profiles = new ProfileStoreState(new[] { first, second }, null);

            ((IProfilesActions)feature).SetCurrent(second.Id);

            Assert.Equal(second.Id, feature.profiles.CurrentId);
            Assert.Equal(2, feature.profiles.Profiles.Count);
        }

        /// <summary>Факт: ClearCurrent снимает текущего, список остаётся.</summary>
        [Fact]
        public void ClearCurrent_RemovesCurrent_KeepsList()
        {
            var first = NewProfile("Аня");
            feature.profiles = new ProfileStoreState(new[] { first }, first.Id);

            ((IProfilesActions)feature).ClearCurrent();

            Assert.Null(feature.profiles.CurrentId);
            Assert.Single(feature.profiles.Profiles);
        }

        /// <summary>Факт: LoadAtStart заменяет состояние и appliedProfileId ставит текущим
        /// загруженного (T112s-c5, правка по ревью; как делали две строки старта).</summary>
        [Fact]
        public void LoadAtStart_SetsStateAndAppliedCurrent()
        {
            var first = NewProfile("Аня");
            feature.profiles = new ProfileStoreState(new[] { first }, null);
            feature.appliedProfileId = null;

            feature.LoadAtStart(new ProfileStoreState(new[] { first }, first.Id));

            Assert.Equal(first.Id, feature.profiles.CurrentId);
            Assert.Equal(first.Id, feature.appliedProfileId); // применённый — из загруженного состояния
        }
    }
}

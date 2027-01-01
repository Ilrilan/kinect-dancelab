// T112s-c5: прямые проверки операций владельцев — ReplaceProfile, SetCurrent, ClearCurrent
// (владелец профилей ProfilesFeature) и AppendPreviewAttempt (владелец истории HistoryFeature).
// Фикстуры и заглушки — те же, что у ProfilesFeatureTests и HistoryFeatureTests; окно не создаётся.

using System;
using System.Linq;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Операции владельца профилей (T112s-c5): замена профиля, смена и снятие текущего.</summary>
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
    }

    /// <summary>Операция владельца истории (T112s-c5): дозапись попытки показа в память.</summary>
    public partial class HistoryFeatureTests
    {
        /// <summary>Факт: AppendPreviewAttempt дополняет список в памяти владельца, вид не показывается.</summary>
        [Fact]
        public void AppendPreviewAttempt_AppendsInMemory_DoesNotTouchView()
        {
            SetCurrentProfile("Игрок один");
            feature.EnsureHistory();
            var before = feature.history.Count;
            var shown = view.SetHistoryArgs.Count;
            var attempt = new AttemptRecord(
                feature.Clock.UtcNow, "gLO_sBM_cAll_d14_mLO5_ch02", "style", "level", "type", "title",
                0.0, 0, 0.0, 30.0, 1.0, false, preview: true);

            ((IHistoryActions)feature).AppendPreviewAttempt(attempt);

            Assert.Equal(before + 1, feature.history.Count);
            Assert.Equal(shown, view.SetHistoryArgs.Count); // вид не показывается (T112s-c5)
        }
    }
}

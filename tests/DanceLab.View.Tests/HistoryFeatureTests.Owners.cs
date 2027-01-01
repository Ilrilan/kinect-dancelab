// HistoryFeatureTests.Owners.cs — факты операций владельца истории (T112s-c5):
// AppendPreviewAttempt и стартовая загрузка LoadAtStart. Фикстура и заглушки — в
// HistoryFeatureTests.Helpers.cs, окно не создаётся.

using System;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Операции владельца истории (T112s-c5): дозапись попытки показа и стартовая
    /// загрузка — частичная часть HistoryFeatureTests.</summary>
    public partial class HistoryFeatureTests
    {
        /// <summary>Факт: AppendPreviewAttempt дополняет список в памяти владельца, вид и
        /// советчик не обновляются (T112s-c5).</summary>
        [Fact]
        public void AppendPreviewAttempt_AppendsInMemory_DoesNotTouchView()
        {
            SetCurrentProfile("Игрок один");
            feature.EnsureHistory();
            var before = feature.history.Count;
            var shown = view.SetHistoryArgs.Count;
            var recommendations = view.SetRecommendationsArgs.Count;
            var advice = view.SetAdviceArgs.Count;
            var attempt = new AttemptRecord(
                feature.Clock.UtcNow, "gLO_sBM_cAll_d14_mLO5_ch02", "style", "level", "type", "title",
                0.0, 0, 0.0, 30.0, 1.0, false, preview: true);

            ((IHistoryActions)feature).AppendPreviewAttempt(attempt);

            Assert.Equal(before + 1, feature.history.Count);
            Assert.Equal(shown, view.SetHistoryArgs.Count); // вид не показывается
            Assert.Equal(recommendations, view.SetRecommendationsArgs.Count); // советчик не обновлялся (T112s-c5)
            Assert.Equal(advice, view.SetAdviceArgs.Count); // совет не перевыставляется
        }

        /// <summary>Факт: LoadAtStart ставит признак демо-истории операцией владельца
        /// (T112s-c5, правка по ревью; как делала запись поля на старте).</summary>
        [Fact]
        public void LoadAtStart_SetsDemoHistoryWanted()
        {
            Assert.False(feature.demoHistory); // фикстура начинается без демо-истории

            feature.LoadAtStart(demoWanted: true);

            Assert.True(feature.demoHistory);
        }
    }
}

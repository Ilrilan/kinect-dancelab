// Группа «Open» файла RecordCardFeatureTests.cs (разборка T111f8u21):
// сценарий исходного файла — см. шапку RecordCardFeatureTests.Helpers.cs.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using DanceLab.Core.Flow;
using DanceLab.View;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class RecordCardFeatureTests
    {
        [Fact]
        public void OpenRecord_ShowsCard_AndRemembersTakeSelection()
        {
            var (viewLog, gameLog, lastRecordSeq, takesCount, historyLog, viewsLog) = InSta((feature, view, game, host, attempt, media, history, views, login) =>
            {
                host.CatalogValue.Add(Entry("gLO_sBM_cAll_d04_mLO5_ch02", "LO", false, "5"));
                feature.OpenRecord("gLO_sBM_cAll_d04_mLO5_ch02");
                return (view.Log.ToArray(), game.Log.ToArray(), view.LastRecord?.Seq, view.LastTakes?.Count ?? 0, history.Log.ToArray(), views.Log.ToArray());
            });
            Assert.Equal(new[] { "SetRecord gLO_sBM_cAll_d04_mLO5_ch02", "SetTakes 1", "Show Record", "SetSpeed 1.0" }, viewLog);
            Assert.Equal("gLO_sBM_cAll_d04_mLO5_ch02", lastRecordSeq);
            Assert.Equal(1, takesCount); // полный ряд исполнений связки того же стиля, класса и номера (T95, раздел 5)
            Assert.Contains("EnsureHistory", historyLog); // история читается при первом показе карточки (поверхность истории, T111f5b3-2)
            Assert.Contains("UpdateCardViewCamera", viewsLog); // подпись «Ракурс» — поверхность ракурсов (T111f5b3-2)
            Assert.Empty(gameLog); // игровой вид карточкой не трогается
        }

        [Fact]
        public void OpenRecord_UnknownSeq_DoesNothing()
        {
            var (viewLog, viewsLog) = InSta((feature, view, game, host, attempt, media, history, views, login) =>
            {
                feature.OpenRecord("gXX_sBM_cAll_d01_mXX1_ch01");
                return (view.Log.ToArray(), views.Log.ToArray());
            });
            Assert.Empty(viewLog);
            Assert.DoesNotContain("UpdateCardViewCamera", viewsLog);
        }
    }
}

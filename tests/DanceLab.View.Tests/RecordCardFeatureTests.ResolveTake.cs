// Группа «ResolveTake» файла RecordCardFeatureTests.cs (разборка T111f8u21):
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
        public void ResolveTake_ReturnsRememberedTake_OfSameGroup()
        {
            var resolved = InSta((feature, view, game, host, attempt) =>
            {
                var first = Entry("gLO_sBM_cAll_d04_mLO5_ch02", "LO", false, "5", "d04");
                var second = Entry("gLO_sBM_cAll_d14_mLO5_ch02", "LO", false, "5", "d14");
                host.CatalogValue.AddRange(new[] { first, second });
                feature.OpenRecord(second.Seq); // выбрано исполнение d14
                return feature.ResolveTake(first.Seq); // из библиотеки берётся запомненное (T95, раздел 5)
            });
            Assert.Equal("gLO_sBM_cAll_d14_mLO5_ch02", resolved);
        }

        [Fact]
        public void ResolveTake_WithoutSelection_ReturnsRequestedSeq()
        {
            var resolved = InSta((feature, view, game, host, attempt) =>
            {
                host.CatalogValue.Add(Entry("gLO_sBM_cAll_d04_mLO5_ch02", "LO", false, "5"));
                return feature.ResolveTake("gLO_sBM_cAll_d04_mLO5_ch02");
            });
            Assert.Equal("gLO_sBM_cAll_d04_mLO5_ch02", resolved);
        }
    }
}

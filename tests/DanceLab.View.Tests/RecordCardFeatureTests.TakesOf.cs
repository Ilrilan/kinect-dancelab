// Группа «TakesOf» файла RecordCardFeatureTests.cs (разборка T111f8u21):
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
        public void TakesOf_FullRecord_IsSingleItself()
        {
            var (count, allFull, firstSeq) = InSta((feature, view, game, host, attempt) =>
            {
                var full = new RecordEntry("gLO_fd052", "LO", false, "fd052", "smpl", full: true);
                host.CatalogValue.Add(full);
                host.CatalogValue.Add(Entry("gLO_sBM_cAll_d04_mLO5_ch02", "LO", false, "5", "d04"));
                var takes = feature.TakesOf(full);
                return (takes.Count, takes.All(t => t.Full), takes[0].Seq);
            });
            Assert.Equal(1, count); // полный танец — единственное исполнение сам (trial-catalog, раздел 12)
            Assert.True(allFull);
            Assert.Equal("gLO_fd052", firstSeq);
        }

        [Fact]
        public void TakesOf_SameGenreClassNumber_SortedByDancer()
        {
            // порядок CompareTakes не должен зависеть от файлов данных машины: имена с _cXX_
            // не вида g.._s.._cAll_… (RecordCatalog.VideoCameras) — список камер пуст без единого
            // обращения к диску, HasVideo ложь у обеих записей; номер танцора — цифры, как даёт
            // RecordCatalog («04»), TryParse сравнивает 4 < 14 (T95, раздел 5: «затем по номеру танцора»)
            var (count, firstDancer, secondDancer) = InSta((feature, view, game, host, attempt) =>
            {
                host.CatalogValue.Add(Entry("gXX_sBM_cXX_d14_mXX5_ch02", "XX", false, "5", "14"));
                host.CatalogValue.Add(Entry("gXX_sBM_cXX_d04_mXX5_ch01", "XX", false, "5", "04"));
                var takes = feature.TakesOf(host.CatalogValue[0]);
                return (takes.Count, takes[0].Dancer, takes[1].Dancer);
            });
            Assert.Equal(2, count);
            Assert.Equal("04", firstDancer); // порядок CompareTakes: по номеру танцора (T95, раздел 5)
            Assert.Equal("14", secondDancer);
        }
    }
}

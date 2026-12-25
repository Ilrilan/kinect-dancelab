// Группа «Status» файла RecordCardFeatureTests.cs (разборка T111f8u21):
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
        public void SetStatus_WritesStatusLineText_AndToolTip()
        {
            var (text, toolTip) = InSta((feature, view, game, host, attempt) =>
            {
                feature.SetStatus("проверка");
                return (host.StatusBlock.Text, host.StatusBlock.ToolTip as string);
            });
            Assert.Equal("проверка", text);
            Assert.Equal("проверка", toolTip);
        }

        [Fact]
        public void GameTrackTitle_DebugForm_BuildsFromName()
        {
            // статический разбор имени без окна и без экземпляра фичи (S52)
            var title = RecordCardFeature.GameTrackTitle("gLO_sBM_cAll_d14_mLO5_ch02", gameForm: false, entry: null);
            Assert.Equal("LO · базовый · mLO5", title);
        }
    }
}

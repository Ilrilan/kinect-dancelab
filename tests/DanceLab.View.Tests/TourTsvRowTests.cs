// T111f8sl17: тесты строки числового отчёта тура (DanceLab.Player.TourTsvRow).
// Без окна: WPF-элементы создаются на STA-потоке (StaRunner), носитель и эталон пустые.

using System.Collections.Generic;
using System.Globalization;
using System.Windows.Controls;
using DanceLab.View;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class TourTsvRowTests
    {
        private static string[] Row(ScreenBox box, double t = 1.0, double z = 1.0)
        {
            return TourTsvRow.BuildTourRow("c01", t, z, "src", (z, 0.0, 0.0, box),
                    CultureInfo.InvariantCulture, 7,
                    new FrameFollower(new Dictionary<string, CamTrack>()),
                    new MediaElement(), new Grid(), false, false,
                    new Dictionary<string, CamTrack>(), new GhostCanvas(), new Grid(), "s1")
                .Split('\t');
        }

        [Fact]
        public void Row_HasTourTsvColumnCount()
        {
            StaRunner.Run(() =>
            {
                Assert.Equal(33, Row(default).Length);
            });
        }

        [Fact]
        public void Row_HeaderFields_SequenceSourceCameraMomentZoom()
        {
            StaRunner.Run(() =>
            {
                var cols = Row(default, t: 2.5, z: 2.0);
                Assert.Equal("s1", cols[0]);
                Assert.Equal("src", cols[1]);
                Assert.Equal("c01", cols[2]);
                Assert.Equal("2.5", cols[3]);
                Assert.Equal("2", cols[4]);
                Assert.Equal("2", cols[5]);
            });
        }

        [Fact]
        public void Row_EmptyState_ZeroDefaultsAndPanNotAtLimit()
        {
            StaRunner.Run(() =>
            {
                var cols = Row(default);
                Assert.Equal("0", cols[6]);  // ZAutoTarget пустого следящего кадра
                Assert.Equal("0", cols[7]);  // PanX
                Assert.Equal("0", cols[10]); // признак «панорама на пределе» X
                Assert.Equal("0", cols[11]); // признак «панорама на пределе» Y
                Assert.Equal("7", cols[30]); // sceneOpaquePx
            });
        }

        [Fact]
        public void Row_InvalidBox_LeavesFrameAndGhostFieldsEmpty()
        {
            StaRunner.Run(() =>
            {
                var cols = Row(default);
                foreach (var i in new[] { 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 31, 32 })
                {
                    Assert.Equal(string.Empty, cols[i]);
                }
            });
        }

        [Fact]
        public void Row_ValidBox_FillsBoxFieldsWithInvariantNumbers()
        {
            StaRunner.Run(() =>
            {
                // экранная рамка (10, 20)-(30, 40), линия обуви 35; панель не измерена: winW = 0,
                // boxCenterDx = CenterX - 0 = (10 + 30) / 2 = 20
                var cols = Row(new ScreenBox(10.0, 20.0, 30.0, 40.0, 35.0));
                Assert.Equal("10", cols[15]);
                Assert.Equal("20", cols[16]);
                Assert.Equal("30", cols[17]);
                Assert.Equal("40", cols[18]);
                Assert.Equal("35", cols[19]);
                Assert.Equal("20", cols[20]);
            });
        }
    }
}

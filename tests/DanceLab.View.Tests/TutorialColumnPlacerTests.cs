using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты колонки текста шага обучения и геометрии панели наставника
    /// (T111f8sl14): формула ряда содержания как общий источник панели и колонки.
    /// Окно не создаётся: WPF-элементы в STA-потоке (StaRunner).
    /// </summary>
    public class TutorialColumnPlacerTests
    {
        private const double GapFrac = 0.15; // TutorialColumnGapFrac

        [Fact]
        public void MentorPanelGeometry_MatchesFirstTwoSlots()
        {
            StaRunner.Run(() =>
            {
                var geometry = new TutorialColumnPlacer(new Grid(), new StackPanel(), GapFrac)
                    .MentorPanelGeometry(1000.0, 600.0);
                var row = StripMath.Row(5, 1000.0, 600.0, false);
                Assert.Equal(row[0].X, geometry.Left, 9);
                Assert.Equal(row[1].Right - row[0].X, geometry.Width, 9);
            });
        }

        [Fact]
        public void Place_BeforeMeasure_DoesNotTouchPanel()
        {
            StaRunner.Run(() =>
            {
                var root = new Grid();
                var infoPanel = new StackPanel { HorizontalAlignment = HorizontalAlignment.Right };
                var placer = new TutorialColumnPlacer(root, infoPanel, GapFrac);
                placer.Place(); // ActualWidth и ActualHeight нулевые: размещения нет
                Assert.Equal(HorizontalAlignment.Right, infoPanel.HorizontalAlignment);
                Assert.Equal(new Thickness(0), infoPanel.Margin);
            });
        }

        [Fact]
        public void Place_AfterMeasure_PutsColumnRightOfMentorPanel()
        {
            StaRunner.Run(() =>
            {
                var root = new Grid { Width = 1000.0, Height = 600.0 };
                root.Measure(new Size(1000.0, 600.0));
                root.Arrange(new Rect(0, 0, 1000.0, 600.0));
                var infoPanel = new StackPanel();
                var placer = new TutorialColumnPlacer(root, infoPanel, GapFrac);
                placer.Place();
                var row = StripMath.Row(5, 1000.0, 600.0, false);
                var expectedLeft = row[0].X + (row[1].Right - row[0].X) + (GapFrac * 600.0);
                var expectedRight = 1000.0 - row[4].Right;
                Assert.Equal(HorizontalAlignment.Left, infoPanel.HorizontalAlignment);
                Assert.InRange(infoPanel.Margin.Left, expectedLeft - 0.000001, expectedLeft + 0.000001);
                Assert.InRange(infoPanel.Margin.Right, expectedRight - 0.000001, expectedRight + 0.000001);
            });
        }
    }
}

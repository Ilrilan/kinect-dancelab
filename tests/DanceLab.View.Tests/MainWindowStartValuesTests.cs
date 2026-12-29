// T111f12d: стартовые значения скорости и кадра подаёт окно (WindowChromeSetup.ApplyStartValues)
// после сборки частей и входа команд; отладочная панель стартовых значений не получает
// (specs/player/values-owner-change.md, сценарии S2, S3, S4, S5). Окно создаётся без показа,
// как в MainWindowModeViewTests.

using System.Linq;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class MainWindowStartValuesTests
    {
        [Fact]
        public void Constructor_AppliesZoomAndSpeedFromOptions()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options { Zoom = 2.0, Speed = 1.5 });
                Assert.Equal(1.5, window.speedFactor);
                Assert.Equal(1.5, window.debugPanel.SpeedSlider.Value);
                Assert.Equal("x1.5", window.debugPanel.SpeedValue.Text);
                Assert.Equal(2.0, window.debugPanel.ZoomSlider.Value);
                Assert.Equal("x2.0 × авто", window.debugPanel.ZoomValue.Text);
            });
        }

        [Fact]
        public void Constructor_WithoutOptions_GivesDefaults()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                Assert.Equal(1.0, window.speedFactor);
                Assert.Equal(1.0, window.debugPanel.ZoomSlider.Value);
                Assert.Equal("x1.0 × авто", window.debugPanel.ZoomValue.Text);
            });
        }

        [Fact]
        public void ZoomSliderInput_ReachesFeatureAndLabel()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                window.debugPanel.ZoomSlider.Value = 2.5; // вход ползка отладочной панели
                Assert.Equal(2.5, window.viewsFeature.ZoomValue);
                Assert.Equal("x2.5 × авто", window.debugPanel.ZoomValue.Text);
            });
        }

        [Fact]
        public void GameZoomSliderInput_ReachesFeatureAndDebugLabel()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                // вход игрового ползка кадра: смена ползунка рукой в ZoomControl поднимает
                // ZoomSelected игрового вида, окно подаёт его той же пересылкой, что ползок
                // отладочной панели (WindowViewParts; specs/player/values-owner-change.md, S4)
                var slider = Assert.Single(LayoutFitsScreen.Descendants(window.game.Bottom).OfType<Slider>());
                slider.Value = 2.5;
                Assert.Equal(2.5, window.viewsFeature.ZoomValue);
                Assert.Equal("x2.5 × авто", window.debugPanel.ZoomValue.Text);
            });
        }
    }
}

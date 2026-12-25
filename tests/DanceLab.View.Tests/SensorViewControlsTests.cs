// T111f8sh1, шаг 2: проверка вынесенной панели просмотрщика (MainWindowControls):
// корень DockPanel и начальные значения элементов. WPF-элементы создаются в STA, окно не создаётся.

using System.Windows.Controls;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SensorViewControlsTests
    {
        [Fact]
        public void Constructor_BuildsRootDockPanelAndInitialValues()
        {
            StaRunner.Run(() =>
            {
                var c = new SensorView.MainWindowControls();
                Assert.IsType<DockPanel>(c.Root);
                Assert.Equal(2, c.Root.Children.Count);
                Assert.Equal("3", c.LimitBox.Text);
                Assert.Equal("30", c.RecSecondsBox.Text);
                Assert.Equal("viewer", c.RecNameBox.Text);
                Assert.Equal(true, c.ReconBox.IsChecked);
                Assert.Equal(true, c.GhostBox.IsChecked);
                Assert.Equal("Старт", (string)c.StartButton.Content);
            });
        }
    }
}

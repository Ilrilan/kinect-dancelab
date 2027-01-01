// T112s-c6f, правка по ревью (заметка 3): пересылка размеров игровой площади —
// ISceneSetupDriverHost фичи читает ShellWidth и ShellHeight хоста без перестановки;
// без окна, числа подставляет RecordingHost.

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SceneSetupFeatureTests
    {
        [Fact]
        public void DriverHostShellSize_ReadsHostWidthAndHeight_Unswapped()
        {
            host.ShellWidthValue = 800.0;
            host.ShellHeightValue = 600.0;

            var driver = (ISceneSetupDriverHost)feature;

            Assert.Equal(800.0, driver.ShellWidth);
            Assert.Equal(600.0, driver.ShellHeight);
        }
    }
}

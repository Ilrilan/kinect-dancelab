// T111f8in4: тип-переходник InputWindowHost читает окно и подаётся помощникам ввода вместо
// самого окна. Окно настоящего вида создаётся тем же путём, каким его создаёт CreateWindowInGame
// (MainWindowFlowWiringTests), в STA-потоке через StaRunner: переходник отдаёт те же ступень
// и режим оформления, что окно, и видит новое оформление после переключения его окном.

using System;
using System.Reflection;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class InputWindowHostTests
    {
        /// <summary>Окно в тестовом хосте, в игровом оформлении и на ступени PreGame (S50, S69):
        /// тот же путь, что в CreateWindowInGame (MainWindowFlowWiringTests), оформление и ступень
        /// ставят тем же путём, каким их ставят регрессии.</summary>
        private static MainWindow CreateWindowInGame()
        {
            var window = new MainWindow(new Options());
            typeof(MainWindow).GetMethod("SetUiMode", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(window, new object[] { UiMode.Game });
            typeof(MainWindow).GetMethod("ShowPreGame", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(window, new object[] { true });
            return window;
        }

        [Fact]
        public void HostReadsSameStageAndUiModeAsWindow()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame();
                var host = new InputWindowHost(window);
                Assert.Equal(window.stage, ((IVoiceGateHost)host).Stage);
                Assert.Equal(window.settingsState.UiMode, ((IUiModeSwitchHost)host).UiMode);
            });
        }

        [Fact]
        public void HostSeesNewUiModeAfterWindowSwitch()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame();
                var host = new InputWindowHost(window);
                window.SetUiMode(UiMode.Debug);
                Assert.Equal(UiMode.Debug, ((IUiModeSwitchHost)host).UiMode);
            });
        }
    }
}

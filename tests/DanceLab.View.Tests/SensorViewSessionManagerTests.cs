// T111f8sh1, шаг 2: проверка вынесенного жизненного цикла сеанса (SensorSessionManager)
// без сенсора: начальные флаги и вызовы без сеанса. WPF-элементы создаются в STA, окно не создаётся.

using System;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SensorViewSessionManagerTests
    {
        private static SensorView.SensorSessionManager CreateManager()
        {
            var c = new SensorView.MainWindowControls();
            return new SensorView.SensorSessionManager(
                c.TrackerBox, c.StartButton, c.DepthBox, c.Status,
                c.Front, c.Top, c.DepthImage,
                () => true, () => { });
        }

        [Fact]
        public void FreshManager_InitialStateAndWantRunningAssignment()
        {
            StaRunner.Run(() =>
            {
                var m = CreateManager();
                Assert.Null(m.Session);
                Assert.False(m.IsBusy);
                Assert.False(m.WantRunning);
                m.WantRunning = true;
                Assert.True(m.WantRunning);
            });
        }

        [Fact]
        public void WithoutSession_StopNowAndApplyDepth_DoNotThrow()
        {
            StaRunner.Run(() =>
            {
                var m = CreateManager();
                m.StopNow();
                Assert.Null(m.Session);
                m.ApplyDepth();
                Assert.Null(m.Session);
            });
        }
    }
}

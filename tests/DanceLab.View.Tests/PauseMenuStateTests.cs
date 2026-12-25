// T111f8gc1: безоконные проверки состояния паузы и меню паузы у подвидов: таблетка
// «Пауза» держит признак Paused; PauseMenuBand.SetOpen зовёт onChanged только при
// смене состояния; таблица ступеней SpeedStepTable.All совпадает с GameChrome.SpeedSteps.
// Поток STA (StaRunner), окно не создаётся — как в PausePillViewTests.

using System.Windows;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Состояние паузы и меню паузы у подвидов (T111f8gc1).</summary>
    public class PauseMenuStateTests
    {
        /// <summary>(а) Состояние паузы у таблетки (S54): вид ставит признак через
        /// свойство Paused (SetPaused вида); после снятия признак снят.</summary>
        [Fact]
        public void Pill_PausedFlag_TurnsOnAndOff()
        {
            StaRunner.Run(() =>
            {
                var pill = new PausePillView(
                    () => Visibility.Collapsed,
                    () => Visibility.Collapsed,
                    () => Visibility.Collapsed,
                    () => false,
                    () => false,
                    () => Visibility.Collapsed);
                pill.Paused = true;
                Assert.True(pill.Paused);
                pill.Paused = false;
                Assert.False(pill.Paused);
            });
        }

        /// <summary>(б) Меню паузы (T110y1b): повторный вызов SetOpen с тем же состоянием
        /// не зовёт onChanged, меню остаётся открытым.</summary>
        [Fact]
        public void MenuSetOpen_SameState_DoesNotCallOnChanged()
        {
            StaRunner.Run(() =>
            {
                var band = new PauseMenuBand();
                band.Build();
                var calls = 0;
                band.SetOpen(true, () => calls++);
                band.SetOpen(true, () => calls++);
                Assert.Equal(1, calls);
                Assert.True(band.MenuRequested);
                Assert.Equal(Visibility.Visible, band.Root.Visibility);
            });
        }

        /// <summary>(в) Меню паузы (T110y1b): смена состояния зовёт onChanged один раз,
        /// меню закрывается.</summary>
        [Fact]
        public void MenuSetOpen_StateChanged_CallsOnChangedOnce()
        {
            StaRunner.Run(() =>
            {
                var band = new PauseMenuBand();
                band.Build();
                var calls = 0;
                band.SetOpen(true, () => calls++);
                band.SetOpen(false, () => calls++);
                Assert.Equal(2, calls);
                Assert.False(band.MenuRequested);
                Assert.Equal(Visibility.Collapsed, band.Root.Visibility);
            });
        }

        /// <summary>(г) Таблица ступеней скорости (T111f8gc1): GameChrome.SpeedSteps и
        /// SpeedStepTable.All — один массив.</summary>
        [Fact]
        public void SpeedSteps_FacadeForwardsToSpeedStepTable()
        {
            Assert.Same(SpeedStepTable.All, GameChrome.SpeedSteps);
        }
    }
}

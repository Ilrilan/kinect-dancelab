// Безоконные проверки правила видимости (T112z-e5, ux-game-solo замечание 6): когда меню
// паузы открыто, индикатор позы остановки не показывается (S107) — открытие меню прячет
// его сразу, тик удержания при открытом меню таблетку не возвращает, после закрытия меню
// индикатор показывается снова. GameChrome строится без окна, поток STA (StaRunner).

using System;
using System.Windows;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class StopPosePauseMenuTests
    {
        /// <summary>Игровой экран строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<GameChrome> body)
        {
            StaRunner.Run(() =>
            {
                var chrome = new GameChrome();
                chrome.SetWindowSize(1320, 780);
                body(chrome);
            });
        }

        private static Visibility RootVisibility(GameChrome chrome)
            => ((UIElement)chrome.StopPoseHoldRoot).Visibility;

        /// <summary>Открытие меню паузы прячет видимый индикатор сразу (S107, T112z-e5):
        /// поза сработала — пауза с меню, индикатора над меню нет.</summary>
        [Fact]
        public void SetPauseMenuOpen_HidesVisibleIndicatorImmediately()
        {
            Run((chrome) =>
            {
                chrome.SetStopPoseHold(true, 2);
                Assert.True(chrome.StopPoseHoldVisible);
                Assert.Equal(Visibility.Visible, RootVisibility(chrome));

                chrome.SetPauseMenu(true);

                Assert.False(chrome.StopPoseHoldVisible);
                Assert.Equal(Visibility.Collapsed, RootVisibility(chrome));
            });
        }

        /// <summary>Тик удержания при открытом меню паузы индикатор не возвращает (S107,
        /// T112z-e5): демо-поза продолжает подаваться — таблетка над меню не появляется.</summary>
        [Fact]
        public void HoldTick_WithMenuOpen_StaysHidden()
        {
            Run((chrome) =>
            {
                chrome.SetPauseMenu(true);

                chrome.SetStopPoseHold(true, 2); // тик распознавания при открытом меню

                Assert.False(chrome.StopPoseHoldVisible);
                Assert.Equal(Visibility.Collapsed, RootVisibility(chrome));
            });
        }

        /// <summary>После закрытия меню паузы тик удержания показывает индикатор снова
        /// (S107, T112z-e5): танец продолжается, игрок держит позу — отсчёт до паузы виден.</summary>
        [Fact]
        public void MenuClosed_HoldTick_ShowsIndicatorAgain()
        {
            Run((chrome) =>
            {
                chrome.SetPauseMenu(true);
                chrome.SetPauseMenu(false);

                chrome.SetStopPoseHold(true, 2);

                Assert.True(chrome.StopPoseHoldVisible);
                Assert.Equal(Visibility.Visible, RootVisibility(chrome));
            });
        }
    }
}

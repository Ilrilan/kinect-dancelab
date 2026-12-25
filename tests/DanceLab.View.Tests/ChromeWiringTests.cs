// T111f8sl38b: безоконные проверки сборки ChromeWiring (specs/player/trial-architecture.md,
// раздел «Виды»): Top, Bottom и Overlay построены; десять детей слоя наложений идут в прежнем
// порядке (таблетка паузы, «Показ», голосовая фраза, кольцо отсчёта, «Приготовиться»,
// индикатор позы, карточка итогов, полоса итогов, меню паузы, ожидание позы); корни меню
// паузы и индикатора позы лежат в слое; показ отсчёта зовёт обновление таблетки; меню паузы
// изначально скрыто. Поток STA (StaRunner), окно не создаётся — как в PausePillViewTests.

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Сборка подвидов игрового экрана ChromeWiring (T111f8sl38b).</summary>
    public class ChromeWiringTests
    {
        /// <summary>Сборка строится в одном STA-потоке (владение WPF), окно не создаётся;
        /// состояние вида подставлено замыканиями, счётчик обновлений таблетки — ячейка массива.</summary>
        private static void Run(Action<ChromeWiring, int[]> body)
        {
            var pillUpdates = new int[1];
            StaRunner.Run(() =>
            {
                var wiring = new ChromeWiring(
                    countdownFillColor: "#B30B0C10",
                    hideStopPose: () => { },
                    updatePausePill: () => pillUpdates[0]++,
                    updateBottomVisibility: () => { },
                    pauseMenuRequested: () => false,
                    pausePaused: () => false);
                body(wiring, pillUpdates);
            });
        }

        /// <summary>(а) Top, Bottom и Overlay построены.</summary>
        [Fact]
        public void Build_GivesTopBottomOverlay()
        {
            Run((wiring, _) =>
            {
                Assert.NotNull(wiring.Top);
                Assert.NotNull(wiring.Bottom);
                Assert.NotNull(wiring.Overlay);
            });
        }

        /// <summary>(б) Слой наложений содержит в начале десять детей в прежнем порядке (S54-S55):
        /// таблетка паузы, надпись «Показ», плашка голосовой фразы, кольцо отсчёта, надпись
        /// «Приготовиться», индикатор позы, карточка итогов, полоса итогов, меню паузы,
        /// ожидание начальной позы.</summary>
        [Fact]
        public void Overlay_FirstTenChildren_KeepOrder()
        {
            Run((wiring, _) =>
            {
                var overlay = Assert.IsType<Grid>(wiring.Overlay);
                var children = overlay.Children;
                Assert.True(children.Count >= 10);
                Assert.Same(wiring.PausePill.Root, children[0]);
                Assert.Same(wiring.PreviewPill.Root, children[1]);
                Assert.Same(wiring.VoicePill.Root, children[2]);
                Assert.Same(wiring.Countdown.Root, children[3]);
                Assert.Same(wiring.Countdown.PrepareText, children[4]);
                Assert.Same(wiring.StopPose.Root, children[5]);
                Assert.Same(wiring.FinalOverlay.Card, children[6]);
                Assert.Same(wiring.FinalOverlay.BandRoot, children[7]);
                Assert.Same(wiring.PauseMenuRoot, children[8]);
                Assert.Same(wiring.StartGate.Root, children[9]);
            });
        }

        /// <summary>(в) Корень меню паузы и корень индикатора позы лежат в слое наложений.</summary>
        [Fact]
        public void Overlay_ContainsPauseMenuRootAndStopPoseRoot()
        {
            Run((wiring, _) =>
            {
                var overlay = Assert.IsType<Grid>(wiring.Overlay);
                var children = overlay.Children.OfType<UIElement>().ToList();
                Assert.Contains(wiring.PauseMenuRoot, children);
                Assert.Contains(wiring.StopPoseRoot, children);
            });
        }

        /// <summary>(г) Показ отсчёта зовёт делегат updatePausePill (S54): и показ числа, и скрытие.</summary>
        [Fact]
        public void ShowCountdown_CallsUpdatePausePill()
        {
            Run((wiring, pillUpdates) =>
            {
                wiring.Countdown.ShowCountdown(3);
                Assert.Equal(1, pillUpdates[0]);
                wiring.Countdown.ShowCountdown(null);
                Assert.Equal(2, pillUpdates[0]);
            });
        }

        /// <summary>(д) Меню паузы изначально скрыто (S103).</summary>
        [Fact]
        public void PauseMenuRoot_InitiallyCollapsed()
        {
            Run((wiring, _) =>
            {
                Assert.Equal(Visibility.Collapsed, wiring.PauseMenuRoot.Visibility);
            });
        }
    }
}

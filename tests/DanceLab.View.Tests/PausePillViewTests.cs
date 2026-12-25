// T111f8sl24: безоконные проверки подвида таблетки «Пауза» (specs/player/player.md, S54):
// построение даёт скрытую таблетку с текстом «Пауза» без кликов; правило Update показывает
// таблетку только при паузе без отсчёта, карточки результатов, меню паузы, экранов ракурсов
// и ожидания начальной позы. Поток STA (StaRunner), окно не создаётся — как в StartGateTests.

using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид таблетки «Пауза» (T111f8sl24): построение и правило видимости.</summary>
    public class PausePillViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся;
        /// соседние элементы вид передаёт функциями-замыканиями, состояние паузы — свойство.</summary>
        private static void Run(bool paused, Visibility countdown, Visibility finalCard,
            Visibility pauseMenu, bool cameraOpen, bool viewsOpen, Visibility startGate,
            Action<PausePillView> body)
        {
            StaRunner.Run(() =>
            {
                var pill = new PausePillView(
                    () => countdown,
                    () => finalCard,
                    () => pauseMenu,
                    () => cameraOpen,
                    () => viewsOpen,
                    () => startGate);
                pill.Paused = paused;
                body(pill);
            });
        }

        /// <summary>(а) Построение: таблетка скрыта, текст «Пауза», клики сквозь неё не нужны.</summary>
        [Fact]
        public void Build_GivesCollapsedPillWithoutHitTest()
        {
            Run(false, Visibility.Collapsed, Visibility.Collapsed, Visibility.Collapsed,
                false, false, Visibility.Collapsed, (pill) =>
            {
                var border = (Border)pill.Root;
                Assert.Equal(Visibility.Collapsed, border.Visibility);
                Assert.False(border.IsHitTestVisible);
                Assert.Equal("Пауза", ((TextBlock)border.Child).Text);
            });
        }

        /// <summary>(б) Пауза без соседних оверлеев: таблетка видна (S54).</summary>
        [Fact]
        public void Update_PausedWithNeighborsHidden_ShowsPill()
        {
            Run(true, Visibility.Collapsed, Visibility.Collapsed, Visibility.Collapsed,
                false, false, Visibility.Collapsed, (pill) =>
            {
                pill.Update();
                Assert.Equal(Visibility.Visible, pill.Root.Visibility);
            });
        }

        /// <summary>(в) Без паузы таблетка скрыта, даже когда соседи скрыты.</summary>
        [Fact]
        public void Update_WithoutPause_HidesPill()
        {
            Run(false, Visibility.Collapsed, Visibility.Collapsed, Visibility.Collapsed,
                false, false, Visibility.Collapsed, (pill) =>
            {
                pill.Update();
                Assert.Equal(Visibility.Collapsed, pill.Root.Visibility);
            });
        }

        /// <summary>(г) Пауза прячет таблетку при видимом отсчёте, карточке результатов
        /// или меню паузы — у каждого свой заголовок (S54, S55, S103).</summary>
        [Fact]
        public void Update_PausedWithVisibleNeighbors_HidesPill()
        {
            Run(true, Visibility.Visible, Visibility.Collapsed, Visibility.Collapsed,
                false, false, Visibility.Collapsed, (pill) =>
            {
                pill.Update();
                Assert.Equal(Visibility.Collapsed, pill.Root.Visibility);
            });
            Run(true, Visibility.Collapsed, Visibility.Visible, Visibility.Collapsed,
                false, false, Visibility.Collapsed, (pill) =>
            {
                pill.Update();
                Assert.Equal(Visibility.Collapsed, pill.Root.Visibility);
            });
            Run(true, Visibility.Collapsed, Visibility.Collapsed, Visibility.Visible,
                false, false, Visibility.Collapsed, (pill) =>
            {
                pill.Update();
                Assert.Equal(Visibility.Collapsed, pill.Root.Visibility);
            });
        }

        /// <summary>(д) Пауза прячет таблетку при открытом экране положений, «Ракурсов
        /// эталона» или ожидании начальной позы (S148, S104).</summary>
        [Fact]
        public void Update_PausedWithScreensOrStartGate_HidesPill()
        {
            Run(true, Visibility.Collapsed, Visibility.Collapsed, Visibility.Collapsed,
                true, false, Visibility.Collapsed, (pill) =>
            {
                pill.Update();
                Assert.Equal(Visibility.Collapsed, pill.Root.Visibility);
            });
            Run(true, Visibility.Collapsed, Visibility.Collapsed, Visibility.Collapsed,
                false, true, Visibility.Collapsed, (pill) =>
            {
                pill.Update();
                Assert.Equal(Visibility.Collapsed, pill.Root.Visibility);
            });
            Run(true, Visibility.Collapsed, Visibility.Collapsed, Visibility.Collapsed,
                false, false, Visibility.Visible, (pill) =>
            {
                pill.Update();
                Assert.Equal(Visibility.Collapsed, pill.Root.Visibility);
            });
        }
    }
}

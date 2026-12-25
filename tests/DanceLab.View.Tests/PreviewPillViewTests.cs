// T111f8sl24: безоконные проверки подвида надписи «Показ» (specs/player/trial.md, S106,
// trial-dance-flow.md, T109o2): построение даёт скрытую таблетку с текстом «Показ» без
// кликов; SetVisible показывает и прячет надпись. Поток STA (StaRunner), окно не
// создаётся — как в StartGateTests.

using System;
using System.Windows;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид надписи «Показ» (T111f8sl24): построение и показ.</summary>
    public class PreviewPillViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<PreviewPillView> body)
        {
            StaRunner.Run(() =>
            {
                body(new PreviewPillView());
            });
        }

        /// <summary>(а) Построение: надпись скрыта, текст «Показ», клики сквозь неё не нужны.</summary>
        [Fact]
        public void Build_GivesCollapsedPillWithoutHitTest()
        {
            Run((view) =>
            {
                var border = (Border)view.Root;
                Assert.Equal(Visibility.Collapsed, border.Visibility);
                Assert.False(border.IsHitTestVisible);
                Assert.Equal("Показ", ((TextBlock)border.Child).Text);
            });
        }

        /// <summary>(б) SetVisible(true): надпись видна (S106).</summary>
        [Fact]
        public void SetVisible_True_ShowsPill()
        {
            Run((view) =>
            {
                view.SetVisible(true);
                Assert.Equal(Visibility.Visible, view.Root.Visibility);
            });
        }

        /// <summary>(в) SetVisible(false): надпись скрыта снова (S106).</summary>
        [Fact]
        public void SetVisible_False_HidesPill()
        {
            Run((view) =>
            {
                view.SetVisible(true);
                view.SetVisible(false);
                Assert.Equal(Visibility.Collapsed, view.Root.Visibility);
            });
        }
    }
}

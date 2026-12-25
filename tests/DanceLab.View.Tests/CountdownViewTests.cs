// T111f8sl24: безоконные проверки подвида отсчёта и надписи «Приготовиться»
// (specs/player/player.md, S54, S102): построение даёт скрытые кольцо и надпись;
// ShowCountdown показывает цифру и зовёт правило таблетки «Пауза», значения меньше 1
// и null скрывают кольцо; ShowPrepare ставит текст и показывает надпись.
// Поток STA (StaRunner), окно не создаётся — как в StartGateTests.

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид отсчёта и «Приготовиться» (T111f8sl24): построение и показ.</summary>
    public class CountdownViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся;
        /// правило таблетки «Пауза» передано действием, счёт вызовов ведёт ячейка.</summary>
        private static void Run(Action<CountdownView, int[]> body)
        {
            StaRunner.Run(() =>
            {
                var calls = new[] { 0 };
                var view = new CountdownView("#B30B0C10", () => calls[0]++);
                body(view, calls);
            });
        }

        /// <summary>(а) Построение: кольцо отсчёта и надпись «Приготовиться» скрыты.</summary>
        [Fact]
        public void Build_GivesHiddenRingAndPrepare()
        {
            Run((view, calls) =>
            {
                Assert.Equal(Visibility.Collapsed, view.Root.Visibility);
                Assert.Equal(Visibility.Collapsed, view.PrepareText.Visibility);
                Assert.Equal(0, calls[0]);
            });
        }

        /// <summary>(б) ShowCountdown(3): кольцо видимо, цифра «3», правило таблетки
        /// «Пауза» вызвано (S54).</summary>
        [Fact]
        public void ShowCountdown_ShowsDigit_AndCallsPausePillRule()
        {
            Run((view, calls) =>
            {
                view.ShowCountdown(3);
                Assert.Equal(Visibility.Visible, view.Root.Visibility);
                Assert.Equal("3", ((Grid)view.Root).Children.OfType<System.Windows.Controls.TextBlock>().Single().Text);
                Assert.Equal(1, calls[0]);
            });
        }

        /// <summary>(в) Смена числа 3 → 4: текст «4», кольцо остаётся видимым, правило
        /// таблетки вызвано снова (S54).</summary>
        [Fact]
        public void ShowCountdown_NextValue_UpdatesDigit()
        {
            Run((view, calls) =>
            {
                view.ShowCountdown(3);
                view.ShowCountdown(4);
                Assert.Equal("4", ((Grid)view.Root).Children.OfType<System.Windows.Controls.TextBlock>().Single().Text);
                Assert.Equal(Visibility.Visible, view.Root.Visibility);
                Assert.Equal(2, calls[0]);
            });
        }

        /// <summary>(г) ShowCountdown(null): кольцо скрыто, правило таблетки вызвано (S54).</summary>
        [Fact]
        public void ShowCountdown_Null_HidesRing()
        {
            Run((view, calls) =>
            {
                view.ShowCountdown(3);
                view.ShowCountdown(null);
                Assert.Equal(Visibility.Collapsed, view.Root.Visibility);
                Assert.Equal(2, calls[0]);
            });
        }

        /// <summary>(д) ShowCountdown(0) и меньше нуля: кольцо скрыто (S54).</summary>
        [Fact]
        public void ShowCountdown_BelowOne_HidesRing()
        {
            Run((view, calls) =>
            {
                view.ShowCountdown(0);
                Assert.Equal(Visibility.Collapsed, view.Root.Visibility);
                view.ShowCountdown(-2);
                Assert.Equal(Visibility.Collapsed, view.Root.Visibility);
            });
        }

        /// <summary>(е) ShowPrepare: текст ставится и надпись видима; null и пустая строка
        /// скрывают надпись (S102).</summary>
        [Fact]
        public void ShowPrepare_ShowsTextAndHidesOnEmpty()
        {
            Run((view, calls) =>
            {
                view.ShowPrepare("Откат в начало");
                Assert.Equal("Откат в начало", view.PrepareText.Text);
                Assert.Equal(Visibility.Visible, view.PrepareText.Visibility);
                view.ShowPrepare(null);
                Assert.Equal(Visibility.Collapsed, view.PrepareText.Visibility);
                view.ShowPrepare(string.Empty);
                Assert.Equal(Visibility.Collapsed, view.PrepareText.Visibility);
            });
        }
    }
}

// T111f8pg4: безоконные проверки подвида блока состояния входа (раздел «Виды», T111f8sa):
// пять детей блока в порядке построения, место цифры с крупной цифрой и подписью рядом,
// полоса прогресса с дорожкой 320 на 8. Поток STA (StaRunner), окно не создаётся —
// как в HeaderViewTests.

using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид блока состояния входа (T111f8pg4): построение и порядок детей.</summary>
    public class LoginStateBlockViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся;
        /// параметров конструктора нет.</summary>
        private static void Run(Action<LoginStateBlockView> body)
        {
            StaRunner.Run(() =>
            {
                var view = new LoginStateBlockView();
                body(view);
            });
        }

        /// <summary>(а) Блок содержит заголовок, пояснение, место цифры, полосу прогресса
        /// и ряд кнопок в этом порядке (S63, T72a).</summary>
        [Fact]
        public void Build_StateHoldsFiveChildrenInOrder()
        {
            Run(view =>
            {
                Assert.Equal(5, view.State.Children.Count);
                Assert.Same(view.Heading, view.State.Children[0]);
                Assert.Same(view.Note, view.State.Children[1]);
                var digitPlace = Assert.IsType<StackPanel>(view.State.Children[2]);
                Assert.Equal(Orientation.Horizontal, digitPlace.Orientation);
                Assert.Same(view.Progress, view.State.Children[3]);
                Assert.Same(view.Buttons, view.State.Children[4]);
            });
        }

        /// <summary>(б) Цифра крупная (96), подпись счёта мельче (22) и стоит рядом за цифрой
        /// в горизонтальном месте цифры высотой 140 (S63, T72a).</summary>
        [Fact]
        public void Build_DigitPlaceHoldsDigitThenCaption()
        {
            Run(view =>
            {
                var digitPlace = Assert.IsType<StackPanel>(view.State.Children[2]);
                Assert.Equal(2, digitPlace.Children.Count);
                Assert.Same(view.Digit, digitPlace.Children[0]);
                Assert.Same(view.DigitCaption, digitPlace.Children[1]);
                Assert.Equal(96, view.Digit.FontSize);
                Assert.Equal(22, view.DigitCaption.FontSize);
                Assert.Equal(140, digitPlace.Height);
            });
        }

        /// <summary>(в) Полоса прогресса — дорожка 320 на 8 с заполнением-ребёнком; в момент
        /// построения она видима, видимость ведёт UpdateLoginState (S63, T72a).</summary>
        [Fact]
        public void Build_ProgressIsTrackWithFillChild()
        {
            Run(view =>
            {
                Assert.Equal(320, view.Progress.Width);
                Assert.Equal(8, view.Progress.Height);
                Assert.NotNull(view.Progress.Child);
                Assert.Equal(Visibility.Visible, view.Progress.Visibility);
            });
        }
    }
}

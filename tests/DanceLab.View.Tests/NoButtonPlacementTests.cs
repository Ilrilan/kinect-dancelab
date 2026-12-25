// T111f8sl27: безоконные проверки NoButtonPlacement — первичная укладка кнопки «Нет» в шапке:
// место слева сверху и отступы, содержание «Нет», команда Cancel, признак привязки разметки
// «‹ Назад» ставится один раз и не сбрасывается. Поток STA (StaRunner), окно не создаётся.

using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Первичная укладка кнопки «Нет» (T111f8sl27): по факту на сторону укладки.</summary>
    public class NoButtonPlacementTests
    {
        /// <summary>(а) Кнопка добавлена в шапку, место слева сверху, отступ (8, 4, 0, 0),
        /// содержание — надпись «Нет».</summary>
        [Fact]
        public void PlaceOnce_AddsButtonToHeader_WithPlateLayout()
        {
            StaRunner.Run(() =>
            {
                var header = new Grid();
                var noButton = new Button();
                var backButton = new Button();
                var layoutHooked = false;

                NoButtonPlacement.PlaceOnce(noButton, backButton, header, ref layoutHooked, () => { });

                Assert.Same(header, noButton.Parent);
                Assert.Equal(HorizontalAlignment.Left, noButton.HorizontalAlignment);
                Assert.Equal(VerticalAlignment.Top, noButton.VerticalAlignment);
                Assert.Equal(new Thickness(8, 4, 0, 0), noButton.Margin);
                var label = Assert.IsType<TextBlock>(noButton.Content);
                Assert.Equal("Нет", label.Text);
            });
        }

        /// <summary>(б) Команда кнопки — Cancel: ведёт таблица переходов, своей подписки
        /// Click нет.</summary>
        [Fact]
        public void PlaceOnce_SetsCancelCommandKind()
        {
            StaRunner.Run(() =>
            {
                var header = new Grid();
                var noButton = new Button();
                var backButton = new Button();
                var layoutHooked = false;

                NoButtonPlacement.PlaceOnce(noButton, backButton, header, ref layoutHooked, () => { });

                Assert.Equal(CommandKind.Cancel, FlowDecl.GetKind(noButton));
            });
        }

        /// <summary>(с) Первая укладка ставит признак привязки разметки «‹ Назад».</summary>
        [Fact]
        public void PlaceOnce_FlipsLayoutHookFlag()
        {
            StaRunner.Run(() =>
            {
                var header = new Grid();
                var noButton = new Button();
                var backButton = new Button();
                var layoutHooked = false;
                var offsetCalls = 0;

                NoButtonPlacement.PlaceOnce(
                    noButton, backButton, header, ref layoutHooked, () => offsetCalls++);

                Assert.True(layoutHooked);
                Assert.Equal(0, offsetCalls);
            });
        }

        /// <summary>(г) Признак привязки, уже поставленный, при повторной укладке не
        /// сбрасывается.</summary>
        [Fact]
        public void PlaceOnce_KeepsHookFlagWhenAlreadySet()
        {
            StaRunner.Run(() =>
            {
                var header = new Grid();
                var noButton = new Button();
                var backButton = new Button();
                var layoutHooked = true;

                NoButtonPlacement.PlaceOnce(noButton, backButton, header, ref layoutHooked, () => { });

                Assert.True(layoutHooked);
            });
        }
    }
}

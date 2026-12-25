// T111f8sd9: безоконная проверка поиска контролов в визуальном дереве (выделено из
// Regression/Drivers.cs): кнопка по строке, по TextBlock и по подписи из двух TextBlock
// (через пробел), отсутствие — null; первое текстовое поле; счёт заголовков «Связка N»;
// карточка по заголовку — первый Border над заголовком. Дерево строится в потоке STA
// (StaData через StaRunner) без окна.

using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Поиск контролов в визуальном дереве (ControlSearch), без окна.</summary>
    public class ControlSearchTests
    {
        [Fact]
        public void FindButtonByText_FindsButtonWithStringContent()
        {
            Button? expected = null;
            Button? found = null;
            StaRunner.Run(() =>
            {
                var panel = new StackPanel();
                var host = new StackPanel();
                expected = new Button { Content = "Начало" };
                panel.Children.Add(expected);
                host.Children.Add(panel);
                found = ControlSearch.FindButtonByText(host, "Начало");
            });
            Assert.Same(expected, found);
        }

        [Fact]
        public void FindButtonByText_FindsButtonByTextBlockContent()
        {
            Button? expected = null;
            Button? found = null;
            StaRunner.Run(() =>
            {
                var host = new StackPanel();
                expected = new Button { Content = new TextBlock { Text = "Профиль" } };
                host.Children.Add(expected);
                found = ControlSearch.FindButtonByText(host, "Профиль");
            });
            Assert.Same(expected, found);
        }

        [Fact]
        public void FindButtonByText_JoinsTwoTextBlocksCaptionWithSpace()
        {
            Button? expected = null;
            Button? found = null;
            StaRunner.Run(() =>
            {
                var host = new StackPanel();
                var caption = new StackPanel();
                caption.Children.Add(new TextBlock { Text = "Ракурс" });
                caption.Children.Add(new TextBlock { Text = "спина" });
                expected = new Button { Content = caption };
                host.Children.Add(expected);
                found = ControlSearch.FindButtonByText(host, "Ракурс спина");
            });
            Assert.Same(expected, found);
        }

        [Fact]
        public void FindButtonByText_Missing_ReturnsNull()
        {
            object? found = null;
            StaRunner.Run(() =>
            {
                var host = new StackPanel();
                host.Children.Add(new Button { Content = "Старт" });
                found = ControlSearch.FindButtonByText(host, "Выход");
            });
            Assert.Null(found);
        }

        [Fact]
        public void FindTextBox_ReturnsFirstTextBoxUnderRoot()
        {
            TextBox? expected = null;
            TextBox? found = null;
            StaRunner.Run(() =>
            {
                var host = new StackPanel();
                var inner = new StackPanel();
                expected = new TextBox();
                inner.Children.Add(expected);
                host.Children.Add(inner);
                host.Children.Add(new TextBox());
                found = ControlSearch.FindTextBox(host);
            });
            Assert.Same(expected, found);
        }

        [Fact]
        public void CountCardTitles_CountsOnlySvyazkaBlocks()
        {
            int found = 0;
            StaRunner.Run(() =>
            {
                var host = new StackPanel();
                host.Children.Add(new TextBlock { Text = "Связка 1" });
                host.Children.Add(new TextBlock { Text = "Другое" });
                var inner = new StackPanel();
                inner.Children.Add(new TextBlock { Text = "Связка 2" });
                inner.Children.Add(new TextBlock { Text = "Связка 3" });
                host.Children.Add(inner);
                found = ControlSearch.CountCardTitles(host);
            });
            Assert.Equal(3, found);
        }

        [Fact]
        public void FindCardByTitle_ReturnsFirstBorderAboveTitle()
        {
            Border? expected = null;
            Border? found = null;
            StaRunner.Run(() =>
            {
                var host = new StackPanel();
                var card = new Border();
                var body = new StackPanel();
                body.Children.Add(new TextBlock { Text = "Связка 5" });
                card.Child = body;
                host.Children.Add(card);
                expected = card;
                found = ControlSearch.FindCardByTitle(host, "Связка 5");
            });
            Assert.Same(expected, found);
        }
    }
}

// T111f8vw1: безоконные проверки подвида финального экрана итогов трека (T20):
// карточка скрыта и отцентрирована в сцене призраков, соло-стек собран, дуальная
// сетка по умолчанию скрыта с пустыми колонками, длительность в нижней строке,
// views собран (видео слева, сцена призраков справа). Поток STA (StaRunner),
// окно не создаётся — проверяется только поверхность подвида.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид финального экрана (T111f8vw1): построение и начальные состояния.</summary>
    public class FinalScreenViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<FinalScreenView, Grid, Grid, Grid> body)
        {
            StaRunner.Run(() =>
            {
                var views = new Grid();
                var videoPanel = new Grid();
                var ghostPanel = new Grid();
                var text = new SolidColorBrush(Color.FromRgb(0xe6, 0xe6, 0xea));
                var ringIdle = new SolidColorBrush(Color.FromRgb(0x2a, 0x2c, 0x2e));
                var final = new FinalScreenView(text, ringIdle, views, videoPanel, ghostPanel);
                body(final, views, videoPanel, ghostPanel);
            });
        }

        /// <summary>(а) Карточка скрыта, отцентрирована и лежит в ghostPanel; views собран:
        /// видео в колонке 0, сцена призраков в колонке 1.</summary>
        [Fact]
        public void Build_HidesCenteredCardInGhostPanelAndWiresViews()
        {
            Run((final, views, videoPanel, ghostPanel) =>
            {
                var card = final.FinalCard;
                Assert.Equal(Visibility.Collapsed, card.Visibility);
                Assert.Equal(HorizontalAlignment.Center, card.HorizontalAlignment);
                Assert.Equal(VerticalAlignment.Center, card.VerticalAlignment);
                Assert.True(ghostPanel.Children.Contains(card));
                Assert.True(views.Children.Contains(videoPanel));
                Assert.True(views.Children.Contains(ghostPanel));
                Assert.Equal(0, Grid.GetColumn(videoPanel));
                Assert.Equal(1, Grid.GetColumn(ghostPanel));
            });
        }

        /// <summary>(б) Содержимое карточки: соло-стек с заголовком «Трек пройден», итогом
        /// и статистикой, ниже строка кнопок «Старт» и «К трекам».</summary>
        [Fact]
        public void Build_SoloStackHoldsTitleTotalStatsAndButtons()
        {
            Run((final, views, videoPanel, ghostPanel) =>
            {
                var cardStack = Assert.IsType<StackPanel>(final.FinalCard.Child);
                Assert.Equal(2, cardStack.Children.Count);
                var solo = Assert.IsType<StackPanel>(((Grid)cardStack.Children[0]).Children[0]);
                Assert.Equal(3, solo.Children.Count);
                Assert.Equal("Трек пройден", Assert.IsType<TextBlock>(solo.Children[0]).Text);
                var buttons = Assert.IsType<StackPanel>(cardStack.Children[1]);
                Assert.Equal("Старт", ((Button)buttons.Children[0]).Content);
                Assert.Equal("К трекам", ((Button)buttons.Children[1]).Content);
            });
        }

        /// <summary>(в) Дуальная сетка по умолчанию скрыта, две колонки по четыре
        /// элемента (имя, титул, процент, статистика), тексты пустые.</summary>
        [Fact]
        public void Build_DuoGridCollapsedWithTwoEmptyColumns()
        {
            Run((final, views, videoPanel, ghostPanel) =>
            {
                Assert.Equal(Visibility.Collapsed, final.FinalDuoGrid.Visibility);
                Assert.Equal(2, final.FinalDuoNames.Length);
                Assert.Equal(2, final.FinalDuoTitles.Length);
                Assert.Equal(2, final.FinalDuoBigs.Length);
                Assert.Equal(2, final.FinalDuoStats.Length);
                Assert.All(final.FinalDuoNames, t => Assert.Equal(string.Empty, t.Text));
                Assert.All(final.FinalDuoTitles, t => Assert.Equal(string.Empty, t.Text));
                Assert.All(final.FinalDuoBigs, t => Assert.Equal(string.Empty, t.Text));
                Assert.All(final.FinalDuoStats, t => Assert.Equal(string.Empty, t.Text));
                Assert.Equal(2, final.FinalDuoGrid.Children.Count);
                foreach (var child in final.FinalDuoGrid.Children)
                {
                    var column = Assert.IsType<StackPanel>(child);
                    Assert.Equal(new Thickness(28, 0, 28, 0), column.Margin);
                    Assert.Equal(4, column.Children.Count);
                }
            });
        }

        /// <summary>(г) Длительность вдвоём: нижняя строка дуального корня на всю ширину.</summary>
        [Fact]
        public void Build_DuoDurationSpansBottomRow()
        {
            Run((final, views, videoPanel, ghostPanel) =>
            {
                Assert.Equal(1, Grid.GetRow(final.FinalDuoDuration));
                Assert.Equal(2, Grid.GetColumnSpan(final.FinalDuoDuration));
                Assert.Equal(18, final.FinalDuoDuration.FontSize);
            });
        }
    }
}

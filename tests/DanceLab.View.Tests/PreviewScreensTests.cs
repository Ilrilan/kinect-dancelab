// PreviewScreensTests.cs — экраны показа без окна (T111f8sl26, S106, T109o2): предложение
// показа с вопросом и полосой «Посмотреть»/«Сразу танцевать», «Показ закончен» с карточкой
// и полосой «Танцевать»/«К трекам»; ряды рамки при сборке очищаются. WPF требует STA:
// факты через StaRunner, окно не создаётся.
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class PreviewScreensTests
    {
        private const string QuestionText = "Этот танец вы танцуете впервые. Посмотреть показ?";

        private sealed class Fakes
        {
            public readonly Panel Panel = new Grid();
            public readonly List<FrameworkElement?> Rows = new List<FrameworkElement?> { new Border() };
            public readonly List<Button> RowButtons = new List<Button> { new Button() };
            public readonly List<FrameworkElement> Cards = new List<FrameworkElement> { new Border() };
            public TextBlock? Label = new TextBlock();
            public bool Paged;
            public BandItem[]? Items;

            public void SetBand(bool paged, params BandItem[] items)
            {
                Paged = paged;
                Items = items;
            }

            public void SetLabel(TextBlock? label)
            {
                Label = label;
            }
        }

        [Fact]
        public void BuildOffer_ClearsRowsAndCards()
        {
            StaRunner.Run(() =>
            {
                var fakes = new Fakes();

                PreviewScreens.BuildOffer(fakes.Panel, fakes.Rows, fakes.RowButtons, fakes.Cards, fakes.SetLabel, fakes.SetBand, 700.0);

                Assert.Empty(fakes.Rows);
                Assert.Empty(fakes.RowButtons);
                Assert.Empty(fakes.Cards);
                Assert.Null(fakes.Label);
            });
        }

        [Fact]
        public void BuildOffer_BandShowsWatchAndDance()
        {
            StaRunner.Run(() =>
            {
                var fakes = new Fakes();

                PreviewScreens.BuildOffer(fakes.Panel, fakes.Rows, fakes.RowButtons, fakes.Cards, fakes.SetLabel, fakes.SetBand, 700.0);

                Assert.False(fakes.Paged);
                Assert.Equal(2, fakes.Items!.Length);
                Assert.Equal("Посмотреть", fakes.Items[0].Text);
                Assert.True(fakes.Items[0].Selected);
                Assert.Equal("Сразу танцевать", fakes.Items[1].Text);
                Assert.False(fakes.Items[1].Selected);
            });
        }

        [Fact]
        public void BuildOffer_ShowsCenteredQuestion()
        {
            StaRunner.Run(() =>
            {
                var fakes = new Fakes();

                PreviewScreens.BuildOffer(fakes.Panel, fakes.Rows, fakes.RowButtons, fakes.Cards, fakes.SetLabel, fakes.SetBand, 700.0);

                var question = Assert.IsType<TextBlock>(Assert.Single(fakes.Panel.Children));
                Assert.Equal(QuestionText, question.Text);
                Assert.Equal(TextAlignment.Center, question.TextAlignment);
                Assert.Equal(TextWrapping.Wrap, question.TextWrapping);
                Assert.Equal(VerticalAlignment.Center, question.VerticalAlignment);
            });
        }

        [Fact]
        public void BuildDone_ClearsRowsAndCards()
        {
            StaRunner.Run(() =>
            {
                var fakes = new Fakes();

                PreviewScreens.BuildDone(fakes.Panel, fakes.Rows, fakes.RowButtons, fakes.Cards, fakes.SetLabel, fakes.SetBand, 700.0);

                Assert.Empty(fakes.Rows);
                Assert.Empty(fakes.RowButtons);
                Assert.Empty(fakes.Cards);
                Assert.Null(fakes.Label);
            });
        }

        [Fact]
        public void BuildDone_BandShowsDanceAndLibrary()
        {
            StaRunner.Run(() =>
            {
                var fakes = new Fakes();

                PreviewScreens.BuildDone(fakes.Panel, fakes.Rows, fakes.RowButtons, fakes.Cards, fakes.SetLabel, fakes.SetBand, 700.0);

                Assert.False(fakes.Paged);
                Assert.Equal(2, fakes.Items!.Length);
                Assert.Equal("Танцевать", fakes.Items[0].Text);
                Assert.True(fakes.Items[0].Selected);
                Assert.Equal("К трекам", fakes.Items[1].Text);
                Assert.False(fakes.Items[1].Selected);
            });
        }

        [Fact]
        public void BuildDone_TitleCardIsNotGestureTarget()
        {
            StaRunner.Run(() =>
            {
                var fakes = new Fakes();

                PreviewScreens.BuildDone(fakes.Panel, fakes.Rows, fakes.RowButtons, fakes.Cards, fakes.SetLabel, fakes.SetBand, 700.0);

                var card = Assert.IsType<Border>(Assert.Single(fakes.Panel.Children));
                Assert.False(card.IsHitTestVisible); // карточка текстовая: цели жеста не даёт (S106)
                var title = Assert.IsType<TextBlock>(card.Child);
                Assert.Equal("Показ закончен", title.Text);
                Assert.Equal(TextAlignment.Center, title.TextAlignment);
            });
        }
    }
}

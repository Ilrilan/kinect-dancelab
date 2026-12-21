// T111f8l, второй круг: безоконные проверки рядов содержания ContentRows — сущности
// подвида BandFrame (specs/player/trial-architecture.md, T111f8 «Размеры файлов»):
// ряд карточек PlaceCardsRow в поле содержания, ряд целей SetContentRow над карточкой
// записи, повторный вызов и очистка. Поток STA (StaRunner), окно не создаётся —
// как в LayoutBandTests.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Ряды содержания (T111f8l, второй круг): по факту на операцию — карточки в
    /// поле содержания и отступ ряда от видимости полосы, кнопки и подпись ряда целей,
    /// очистка.</summary>
    public class ContentRowsTests
    {
        /// <summary>Размеры площади тестов («Считалка», как в LayoutBandTests).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Ряды строятся и вызываются в одном STA-потоке (владение WPF): корень со
        /// строками рамки («Считалка», звёздные, как в конструкторе вида), измерен и разложен;
        /// поле содержания, высота раскладки и признак «полоса видна» — связи конструктора.</summary>
        private static (ContentRows Rows, Grid Content) Build(double width, double height, bool bandVisible = true)
        {
            var root = new RootGrid();
            foreach (var weight in new[] { 733, 33, 8, 164, 62 })
            {
                root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(weight, GridUnitType.Star) });
            }

            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            var content = new Grid();
            var rows = new ContentRows(root, content,
                () => root.ActualHeight > 0 ? root.ActualHeight : 780.0,
                () => bandVisible);
            return (rows, content);
        }

        /// <summary>(а) Ряд карточек размещён в поле содержания: карточки в списке рядов,
        /// вертикальный отступ с видимой полосой больше, чем без неё (поле ниже шапки,
        /// 0,154 H — T110y3a).</summary>
        [Fact]
        public void PlaceCardsRow_PlacesCardsInContentPanel()
        {
            StaRunner.Run(() =>
            {
                var (rowsWithBand, contentWithBand) = Build(RootWidth, RootHeight, bandVisible: true);
                var cards = new List<FrameworkElement> { new Border(), new Border(), new Border() };
                rowsWithBand.PlaceCardsRow(cards, paged: false);
                Assert.Equal(3, rowsWithBand.CardsRowElements.Count);
                Assert.True(rowsWithBand.CardsRowElements[0].Width > 0);
                foreach (var card in cards)
                {
                    Assert.Same(contentWithBand, card.Parent);
                }

                var topWithBand = cards[0].Margin.Top;

                var (rowsNoBand, _) = Build(RootWidth, RootHeight, bandVisible: false);
                var cardsNoBand = new List<FrameworkElement> { new Border(), new Border(), new Border() };
                rowsNoBand.PlaceCardsRow(cardsNoBand, paged: false);
                var topNoBand = cardsNoBand[0].Margin.Top;

                // в координатах поля: с полосой поле начинается ниже шапки (0,154 H), отступ
                // карточки внутри поля меньше — 0,295 − 0,154 против 0,295 H (T110y3a)
                Assert.True(topWithBand < topNoBand);
            });
        }

        /// <summary>Ряд целей SetContentRow: кнопки ряда и подпись-не-цель в поле содержания,
        /// повторный вызов без перестройки не копит кнопки (T110y2f), Clear освобождает ряды.</summary>
        [Fact]
        public void SetContentRow_PlacesButtonsAndLabel_ClearEmpties()
        {
            StaRunner.Run(() =>
            {
                var (rows, content) = Build(RootWidth, RootHeight);
                rows.SetContentRow(
                    new BandItem("Один", null),
                    new BandItem("Исполнение 1 из 2", null, new TextBlock()),
                    new BandItem("Вдвоём", null));
                Assert.Equal(2, rows.ContentRowButtons.Count);
                Assert.Equal(3, rows.ContentRowElements.Count);
                Assert.NotNull(rows.ContentRowLabel);
                Assert.Same(rows.ContentRowLabel, content.Children[1]);
                Assert.Equal(3, content.Children.Count);

                rows.SetContentRow(new BandItem("Один", null)); // повторный вызов: старые элементы убраны
                Assert.Single(rows.ContentRowButtons);
                Assert.Single(content.Children);
                Assert.Null(rows.ContentRowLabel);

                rows.Clear();
                Assert.Empty(rows.ContentRowElements);
                Assert.Empty(rows.ContentRowButtons);
                Assert.Null(rows.ContentRowLabel);
            });
        }
    }
}

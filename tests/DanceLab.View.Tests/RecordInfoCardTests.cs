// RecordInfoCardTests.cs — карточка сведений записи без окна (T111f8sl26, S145, T110y2):
// заголовок и строка сведений с числом камер, строка исполнения только при её наличии,
// геометрия при ряде целей и без ряда. WPF требует STA: факты через StaRunner, окно не
// создаётся.
using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordInfoCardTests
    {
        private static RecordEntry Entry()
        {
            return new RecordEntry("gLO_sBM_cAll_d02", "LO", advanced: false, typeNo: "14", source: "smpl", dancer: "02");
        }

        [Fact]
        public void Card_ShowsHeadingAndDetailsLine()
        {
            StaRunner.Run(() =>
            {
                var card = RecordInfoCard.Card(Entry(), "Танец 14", "Сложность 3/5", "Ракурс 1", string.Empty, 700.0);

                var column = Assert.IsType<StackPanel>(card.Child);
                var heading = Assert.IsType<TextBlock>(column.Children[0]);
                Assert.Equal("Танец 14", heading.Text);
                var line = Assert.IsType<TextBlock>(column.Children[1]);
                Assert.Contains("Сложность 3/5", line.Text);
                Assert.Contains("Камер: 0", line.Text); // видео нет: ноль камер
                Assert.Contains("Ракурс 1", line.Text);
            });
        }

        [Fact]
        public void Card_TakeLineOnlyWithTakeText()
        {
            StaRunner.Run(() =>
            {
                var with = Assert.IsType<StackPanel>(
                    RecordInfoCard.Card(Entry(), "Танец 14", "Сложность 3/5", "Ракурс 1", "Танцор 2", 700.0).Child);
                var take = Assert.IsType<TextBlock>(with.Children[2]);
                Assert.Equal("Исполнение: Танцор 2", take.Text);

                var without = Assert.IsType<StackPanel>(
                    RecordInfoCard.Card(Entry(), "Танец 14", "Сложность 3/5", "Ракурс 1", string.Empty, 700.0).Child);
                Assert.Equal(2, without.Children.Count);
            });
        }

        [Fact]
        public void UpdateGeometry_WithRowPinsCardToRow()
        {
            StaRunner.Run(() =>
            {
                var card = new Border();

                RecordInfoCard.UpdateGeometry(card, 700.0, 1, 105.0);

                Assert.Equal(VerticalAlignment.Top, card.VerticalAlignment);
                Assert.Equal(Math.Max(0.0, 0.518 * 700.0 - 105.0), card.Margin.Top, 5);
            });
        }

        [Fact]
        public void UpdateGeometry_WithoutRowSitsAtBottom()
        {
            StaRunner.Run(() =>
            {
                var card = new Border();

                RecordInfoCard.UpdateGeometry(card, 700.0, 0, 105.0);

                Assert.Equal(VerticalAlignment.Bottom, card.VerticalAlignment);
                Assert.Equal(0.03 * 700.0, card.Margin.Bottom, 5);
            });
        }

        [Fact]
        public void UpdateGeometry_NoCardDoesNothing()
        {
            RecordInfoCard.UpdateGeometry(null, 700.0, 1, 105.0); // карточки нет — выход сразу
        }
    }
}

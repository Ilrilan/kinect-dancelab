// MeasureRowsTests.cs — проверки таблицы мерок (T111f8sl21): строка «название — значение»
// и текст по центру. WPF-элементы строятся в StaRunner.

using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public sealed class MeasureRowsTests
    {
        [Fact]
        public void AddMeasureRow_adds_label_and_value_in_two_cells()
        {
            StaRunner.Run(() =>
            {
                var table = new StackPanel();
                MeasureRows.AddMeasureRow(table, "Рост", "178");
                var row = Assert.IsType<Grid>(table.Children[0]);
                Assert.Equal(2, row.ColumnDefinitions.Count);
                var label = Assert.IsType<TextBlock>(row.Children[0]);
                Assert.Equal("Рост", label.Text);
                var value = Assert.IsType<TextBlock>(row.Children[1]);
                Assert.Equal("178 см", value.Text);
                Assert.Equal(1, Grid.GetColumn(value));
            });
        }

        [Fact]
        public void CenteredText_wraps_and_centers()
        {
            StaRunner.Run(() =>
            {
                var label = MeasureRows.CenteredText("Мерки измеряются при входе", GameStyle.DimColor);
                Assert.Equal("Мерки измеряются при входе", label.Text);
                Assert.Equal(TextWrapping.Wrap, label.TextWrapping);
                Assert.Equal(HorizontalAlignment.Center, label.HorizontalAlignment);
                Assert.Equal(VerticalAlignment.Center, label.VerticalAlignment);
            });
        }
    }
}

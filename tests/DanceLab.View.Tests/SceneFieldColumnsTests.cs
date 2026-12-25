// Тесты колонок поля экрана сцены в рамке (T110y3b): три колонки блоков по слотам ряда
// содержания. Вынесено вместе с типом SceneFieldColumns (T111f8sl28); WPF-часть через
// StaRunner, окно не создаётся.

using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneFieldColumnsTests
    {
        [Fact]
        public void ApplySkipsUnmeasuredArea()
        {
            StaRunner.Run(() =>
            {
                var grid = new Grid();
                SceneFieldColumns.Apply(grid, 0.0, 500.0, 2);
                Assert.Empty(grid.RowDefinitions);
                Assert.Empty(grid.ColumnDefinitions);
                SceneFieldColumns.Apply(grid, 1000.0, -1.0, 2);
                Assert.Empty(grid.RowDefinitions);
                Assert.Empty(grid.ColumnDefinitions);
            });
        }

        [Fact]
        public void ApplyBuildsThreeBlockColumnsFromSlots()
        {
            StaRunner.Run(() =>
            {
                var grid = new Grid();
                SceneFieldColumns.Apply(grid, 1000.0, 500.0, 2);
                var slots = StripMath.Row(5, 1000.0, 500.0, false);
                Assert.Single(grid.RowDefinitions);
                Assert.Equal(GridUnitType.Star, grid.RowDefinitions[0].Height.GridUnitType);
                Assert.Equal(3, grid.ColumnDefinitions.Count);
                Assert.Equal(slots[1].Right - slots[0].X, grid.ColumnDefinitions[0].Width.Value, 12);
                Assert.Equal(slots[3].X - slots[1].Right, grid.ColumnDefinitions[1].Width.Value, 12);
                Assert.Equal(slots[4].Right - slots[3].X, grid.ColumnDefinitions[2].Width.Value, 12);
                Assert.Equal(slots[0].X, grid.Margin.Left, 12);
                Assert.Equal(1000.0 - slots[4].Right, grid.Margin.Right, 12);
            });
        }

        [Fact]
        public void ApplyShiftsLeftBlockWithFirstLeft()
        {
            StaRunner.Run(() =>
            {
                var grid = new Grid();
                SceneFieldColumns.Apply(grid, 1000.0, 500.0, 1);
                var slots = StripMath.Row(5, 1000.0, 500.0, false);
                Assert.Equal(3, grid.ColumnDefinitions.Count);
                Assert.Equal(slots[0].Right - slots[0].X, grid.ColumnDefinitions[0].Width.Value, 12);
                Assert.Equal(slots[3].X - slots[0].Right, grid.ColumnDefinitions[1].Width.Value, 12);
            });
        }
    }
}

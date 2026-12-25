// Тесты ширины блока таблицы «Параметров сцены» и подбора шрифта по ширине (S140, T109t5b).
// Вынесено вместе с типом SceneParamsFontFit (T111f8sl22); WPF-часть через StaRunner, окно не создаётся.

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneParamsFontFitTests
    {
        [Fact]
        public void BlockWidthIsNaNForUnmeasuredArea()
        {
            Assert.True(double.IsNaN(SceneParamsFontFit.BlockWidth(0.0, 0.0)));
            Assert.True(double.IsNaN(SceneParamsFontFit.BlockWidth(100.0, -1.0)));
        }

        [Fact]
        public void BlockWidthSpansTwoSlotsOfContentRow()
        {
            var width = SceneParamsFontFit.BlockWidth(1000.0, 500.0);
            Assert.False(double.IsNaN(width));
            Assert.True(width > 0.0 && width < 1000.0);
        }

        [Fact]
        public void FitShrinksFontWhileBlockOverflows()
        {
            StaRunner.Run(() =>
            {
                var table = new Grid();
                var block = new Grid();
                block.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = new GridLength(120.0, GridUnitType.Pixel),
                });
                var cell = new Grid();
                block.Children.Add(cell);
                Grid.SetColumn(cell, 0);
                table.Children.Add(block);
                var fonts = new List<double>();
                SceneParamsFontFit.Fit(table, 10.0, 100.0, 2.0, (grid, px) => fonts.Add(px));
                // базовый шрифт плюс до 8 уменьшений: блок 120 шире доступных 100
                Assert.Equal(9, fonts.Count);
                Assert.Equal(10.0, fonts[0], 12);
                for (var i = 1; i < fonts.Count; i++)
                {
                    Assert.True(fonts[i] < fonts[i - 1]);
                }

                Assert.True(fonts[fonts.Count - 1] >= 2.0);
            });
        }

        [Fact]
        public void FitKeepsBaseFontWhenBlockFits()
        {
            StaRunner.Run(() =>
            {
                var table = new Grid();
                var block = new Grid();
                block.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = new GridLength(40.0, GridUnitType.Pixel),
                });
                var cell = new Grid();
                block.Children.Add(cell);
                Grid.SetColumn(cell, 0);
                table.Children.Add(block);
                var fonts = new List<double>();
                SceneParamsFontFit.Fit(table, 10.0, 100.0, 2.0, (grid, px) => fonts.Add(px));
                Assert.Single(fonts);
                Assert.Equal(10.0, fonts[0], 12);
            });
        }
    }
}

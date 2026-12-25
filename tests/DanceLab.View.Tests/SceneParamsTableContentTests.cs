// Тесты постройки содержания таблицы «Параметров сцены»: текст регрессии, два блока по
// семь строк, ячейки строки высоты сенсора (S117, S133). Вынесено вместе с типом
// SceneParamsTableContent (T111f8sl28); WPF-часть через StaRunner, окно не создаётся.

using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneParamsTableContentTests
    {
        private const string HeightRow = "Высота сенсора от пола";

        private static List<(string Name, string Value, string Mark)> Rows(int count)
        {
            var rows = new List<(string Name, string Value, string Mark)>();
            for (var i = 0; i < count; i++)
            {
                rows.Add(("Имя " + i, i.ToString(), i % 2 == 0 ? "измерено" : "внесено"));
            }

            return rows;
        }

        [Fact]
        public void TableTextJoinsRowsWithSingleSpaces()
        {
            StaRunner.Run(() =>
            {
                var (text, _, _, _, _) = SceneParamsTableContent.Build(Rows(8), 14.0, HeightRow);
                Assert.StartsWith("Имя 0 0 измерено | ", text);
                Assert.EndsWith("Имя 7 7 внесено", text);
                Assert.Equal(8, text.Split(new[] { " | " }, System.StringSplitOptions.None).Length);
            });
        }

        [Fact]
        public void BuildSplitsRowsIntoSevenAndRestBlocks()
        {
            StaRunner.Run(() =>
            {
                var (_, left, right, _, _) = SceneParamsTableContent.Build(Rows(8), 14.0, HeightRow);
                Assert.Equal(7, left.RowDefinitions.Count);
                Assert.Equal(21, left.Children.Count);
                Assert.Single(right.RowDefinitions);
                Assert.Equal(3, right.Children.Count);
                Assert.Equal(0, Grid.GetColumn(left));
                Assert.Equal(2, Grid.GetColumn(right));
            });
        }

        [Fact]
        public void BuildBlockCapturesSensorRowCells()
        {
            StaRunner.Run(() =>
            {
                var rows = new (string Name, string Value, string Mark)[]
                {
                    ("Диагональ", "50″", "внесено"),
                    (HeightRow, "1.05 м", "внесено руками"),
                };
                var (table, sensorValue, sensorMark) = SceneParamsTableContent.BuildBlock(rows, 14.0, HeightRow);
                Assert.Equal(2, table.RowDefinitions.Count);
                Assert.Equal(3, table.ColumnDefinitions.Count);
                Assert.True(sensorValue != null);
                Assert.True(sensorMark != null);
                Assert.True(table.Children.Contains(sensorValue));
                Assert.True(table.Children.Contains(sensorMark));
            });
        }

        [Fact]
        public void BuildBlockWithoutSensorRowCapturesNothing()
        {
            StaRunner.Run(() =>
            {
                var rows = new (string Name, string Value, string Mark)[] { ("Диагональ", "50″", "внесено") };
                var (_, sensorValue, sensorMark) = SceneParamsTableContent.BuildBlock(rows, 14.0, HeightRow);
                Assert.Null(sensorValue);
                Assert.Null(sensorMark);
            });
        }

        [Fact]
        public void SensorCellsComeFromRightBlockWhenRowRepeats()
        {
            StaRunner.Run(() =>
            {
                var rows = Rows(8);
                rows[2] = (HeightRow, "1.05 м", "внесено руками");
                rows[7] = (HeightRow, "2.00 м", "внесено руками");
                var (_, left, right, sensorValue, _) = SceneParamsTableContent.Build(rows, 14.0, HeightRow);
                Assert.True(sensorValue != null);
                Assert.True(right.Children.Contains(sensorValue));
                Assert.False(left.Children.Contains(sensorValue));
            });
        }
    }
}

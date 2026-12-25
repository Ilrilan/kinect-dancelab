// MeasureRows.cs — таблица мерок: строка «название — значение в сантиметрах» и текст по центру.
// Вынесено из PreGameChrome.Profiles.cs (T111f8sl21, правило размеров файлов): код перенесён
// слово в слово, поведение не меняется.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DanceLab.Player
{
    /// <summary>
    /// Строки таблицы мерок экрана «Мерки» (S147, T109ld) и текст по центру строки.
    /// Вынесено из PreGameChrome.Profiles.cs без изменения кода (T111f8sl21).
    /// </summary>
    internal static class MeasureRows
    {
        /// <summary>Строка таблицы мерок (S147, T109ld): название и значение в сантиметрах.</summary>
        internal static void AddMeasureRow(StackPanel table, string label, string cmValue)
        {
            var row = new Grid { Margin = new Thickness(0, 6, 0, 0) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var name = GameStyle.MakeText(label, 17, GameStyle.Solid(GameStyle.TextColor));
            Grid.SetColumn(name, 0);
            row.Children.Add(name);
            var value = GameStyle.MakeText(cmValue + " см", 17, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            Grid.SetColumn(value, 1);
            row.Children.Add(value);
            table.Children.Add(row);
        }
        /// <summary>Текст по центру строки (S147, T109ld).</summary>
        internal static TextBlock CenteredText(string text, Color color)
        {
            var label = GameStyle.MakeText(text, 15, GameStyle.Solid(color));
            label.TextWrapping = TextWrapping.Wrap;
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Center;
            return label;
        }
    }
}

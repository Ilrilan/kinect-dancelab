// SceneFieldColumns.cs — колонки поля экрана сцены в рамке: ряды сетки и три колонки блоков
// по слотам ряда содержания StripMath.Row(5, W, H, false). Вынесено из
// PreGameChrome.SceneParams.cs без изменения поведения (T111f8sl28, правило о размерах файлов).

using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Колонки поля экрана сцены в рамке (T110y3b): левый блок — firstLeft слотов
    /// ряда содержания StripMath.Row(5, W, H, false) с их зазорами, зазор до правого блока,
    /// правый блок — слоты 4-5; поля от левого края первого слота до правого края пятого.
    /// Проверка сцены: слоты 1-3 под макет, 4-5 под тексты; параметры сцены: блоки по два
    /// слота. Вынесено из PreGameChrome.SceneParams.cs без изменения поведения (T111f8sl28).</summary>
    internal static class SceneFieldColumns
    {
        /// <summary>Задаёт ряды и колонки поля сетки; площадь ещё не размечена — сетка не меняется.</summary>
        internal static void Apply(Grid grid, double width, double height, int firstLeft)
        {
            if (width <= 0 || height <= 0)
            {
                return; // площадь ещё не размечена
            }

            var slots = StripMath.Row(5, width, height, false);
            grid.RowDefinitions.Clear(); // прежние ряды сетки не должны дробить поле
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Clear();
            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(slots[firstLeft - 1].Right - slots[0].X), // левые слоты с зазорами
            });
            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(slots[3].X - slots[firstLeft - 1].Right), // зазор между блоками
            });
            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(slots[4].Right - slots[3].X), // правый блок: два слота и зазор
            });
            grid.Margin = new Thickness(slots[0].X, 0, width - slots[4].Right, 0);
        }
    }
}

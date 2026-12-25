// SceneParamsFontFit.cs — ширина блока таблицы «Параметров сцены» и подбор шрифта её блоков
// по ширине. Вынесено из PreGameChrome.SceneParams.cs без изменения поведения
// (T111f8sl22, правило о размерах файлов).

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Ширина блока таблицы параметров и подбор шрифта её блоков по ширине
    /// (S140, T109t5b). Вынесено из PreGameChrome.SceneParams.cs без изменения поведения
    /// (T111f8sl22).</summary>
    internal static class SceneParamsFontFit
    {
        /// <summary>Ширина блока таблицы параметров (T109t5b; рамка T110y3b): два слота ряда
        /// содержания StripMath.Row(5, W, H, false) и зазор между ними; площадь не разметлена —
        /// NaN.</summary>
        internal static double BlockWidth(double rootWidth, double rootHeight)
        {
            if (rootHeight <= 0 || rootWidth <= 0)
            {
                return double.NaN;
            }

            var slots = StripMath.Row(5, rootWidth, rootHeight, false);
            return slots[1].Right - slots[0].X;
        }

        /// <summary>Шрифт блоков таблицы по ширине (S140, T109t5b): если сумма ширин колонок
        /// блока не входит в available, шрифт блока уменьшается от базового, но не ниже minFont,
        /// а тексты не обрезаются. Ширину блока даёт Measure без ограничения по ширине;
        /// applyFonts красит блоки базового окна.</summary>
        internal static void Fit(Grid sceneParamsTable, double baseFontPx, double available,
            double minFont, Action<Grid, double> applyFonts)
        {
            foreach (var child in sceneParamsTable.Children)
            {
                if (child is not Grid block)
                {
                    continue;
                }

                var font = baseFontPx;
                applyFonts(block, font); // базовый 0,023 высоты площади
                block.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                for (var guard = 0; guard < 8 && font > minFont
                        && block.DesiredSize.Width > available + 0.5; guard++)
                {
                    // ширина текста линейна по шрифту; шаг не меньше 0,25, чтобы цикл не застрял
                    var next = Math.Max(minFont, font * available / Math.Max(block.DesiredSize.Width, 1.0));
                    font = Math.Max(next, font - 0.25);
                    applyFonts(block, font);
                    block.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                }
            }
        }

        /// <summary>Шрифт всем текстам поддерева (T109t4): обновление таблицы параметров на
        /// месте при смене размера окна. Перенесено из PreGameChrome.cs (T111f8pg5a).</summary>
        internal static void ApplyTableFonts(DependencyObject node, double size)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                if (child is TextBlock block)
                {
                    block.FontSize = size;
                }

                ApplyTableFonts(child, size);
            }
        }
    }
}

// SceneSetupMetrics.cs — размеры и шрифты полной настройки сцены от игровой площади
// (S112, T109t4, T110s2; T111f8sl7). Вынесено из PreGameChrome.SceneSetup.cs: чистый перенос
// тела UpdateSceneSetupMetrics после пересчёта площади; состояние остаётся в PreGameChrome
// и подаётся параметрами, поведение прежнее.

using System.Windows;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>
    /// Размеры полной настройки сцены от игровой площади (S112, T109t4, T110s2): макет
    /// телевизора 0,20 высоты (16:9), колонка текста не меньше 0,34 ширины, шрифты строк,
    /// верхняя полоса шага показов. T111f8sl7: вынесено из PreGameChrome.SceneSetup.cs
    /// без изменения поведения; зависимости подаются параметрами.
    /// </summary>
    internal static class SceneSetupMetrics
    {
        /// <summary>Размеры полной настройки от игровой площади (S112, T109t4, T110s2):
        /// ширина и высота площади подаёт вызывающий после пересчёта поля площади окна.</summary>
        public static void Apply(double width, double height, Canvas view, Border frame,
            StackPanel texts, TextBlock hint, TextBlock counter, TextBlock passLine,
            TextBlock pointLine, TextBlock result, TextBlock placeTitle, TextBlock placeRemaining,
            TextBlock[] lowInstructionLines, StackPanel topStrip)
        {
            var mockHeight = 0.20 * height;
            view.Width = mockHeight * 16.0 / 9.0;
            view.Height = mockHeight;
            frame.Margin = new Thickness(0, 0, 0.02 * width, 0); // зазор до колонки текста
            texts.MinWidth = 0.34 * width;
            hint.FontSize = 0.03 * height;
            hint.FontWeight = FontWeights.SemiBold;
            counter.FontSize = 0.023 * height;
            passLine.FontSize = 0.023 * height;
            pointLine.FontSize = 0.023 * height;
            result.FontSize = 0.03 * height; // строка результата крупнее инструкции (ux-scene, замечание 1, T112z-e3-b)
            // шаг места (S128, T110af3a): заголовок как подсказка шага 0,03 H полужирным,
            // вторая строка 0,026 H с промежутком 0,012 H
            placeTitle.FontSize = 0.03 * height;
            placeTitle.FontWeight = FontWeights.SemiBold;
            placeRemaining.FontSize = 0.026 * height;
            placeRemaining.Margin = new Thickness(0, 0.012 * height, 0, 0);
            // инструкция «Точность низка» (S130, T110af3a): три строки 0,026 H, первая с
            // промежутком 0,012 H от результата, дальше 0,006 H между строками
            foreach (var line in lowInstructionLines)
            {
                line.FontSize = 0.026 * height;
                line.Margin = new Thickness(0, line == lowInstructionLines[0] ? 0.012 * height : 0.006 * height, 0, 0);
            }
            topStrip.Height = 0.12 * height; // верхние 0,12 высоты площади (S112, T110s2)
            topStrip.VerticalAlignment = VerticalAlignment.Top;
            // верхняя полоса текстов начинается под шапкой 0,154 H: на плашки и заголовок она
            // не наезжает (правка первого контура T110s2, T110y3b)
            topStrip.Margin = new Thickness(0.02 * width, 0.154 * height, 0.02 * width, 0);
            // «Точка N из 5» и «Круг N из 2 · место» — раздельные подписи с промежутком (T110y3b);
            // результат акцентом — следующая строка колонки
            passLine.Margin = new Thickness(0, 0.012 * height, 0, 0);
            pointLine.Margin = new Thickness(0, 0.012 * height, 0, 0);
            result.Margin = new Thickness(0, 0.012 * height, 0, 0);
        }
    }
}

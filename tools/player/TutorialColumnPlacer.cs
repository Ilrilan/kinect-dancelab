// TutorialColumnPlacer.cs — колонка текста шага обучения и геометрия панели наставника.
// Вынесено из PreGameChrome.Tutorial.cs (T111f8sl14): общий источник формулы ряда
// содержания StripMath.Row для панели наставника и колонки текста. Код перенесён без изменений.

using System.Windows;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>
    /// Колонка текста шага обучения и геометрия панели наставника (T111f8sl14, T110y3g,
    /// T110y3e): общий источник — формула ряда содержания StripMath.Row. Геометрия — от
    /// той же формулы, а не от фактической ширины панели; при смене размера окна
    /// пересчитывает UpdateGridMetrics. Код перенесён из PreGameChrome.Tutorial.cs без изменений.
    /// </summary>
    internal sealed class TutorialColumnPlacer
    {
        private readonly FrameworkElement root;
        private readonly FrameworkElement infoPanel;
        private readonly double columnGapFrac;

        internal TutorialColumnPlacer(FrameworkElement root, FrameworkElement infoPanel, double columnGapFrac)
        {
            this.root = root;
            this.infoPanel = infoPanel;
            this.columnGapFrac = columnGapFrac;
        }

        /// <summary>Геометрия панели наставника обучения (T110y3g; T110y3i — панель ровно
        /// два слота ряда содержания): левый край — первый слот ряда без листания
        /// StripMath.Row(5, W, H, false)[0].X, правый — правый край второго слота,
        /// ширина — разность.</summary>
        internal (double Left, double Width) MentorPanelGeometry(double width, double height)
        {
            var row = StripMath.Row(5, width, height, false);
            return (row[0].X, row[1].Right - row[0].X);
        }
        /// <summary>Колонка текста шага обучения (T110y3e): левый край — правый край панели
        /// наставника плюс промежуток шага кивка columnGapFrac · H, правое поле — правое
        /// поле ряда содержания (пояснение переносится по ширине колонки).</summary>
        internal void Place()
        {
            var width = root.ActualWidth;
            var height = root.ActualHeight;
            if (width <= 0 || height <= 0)
            {
                return; // окно ещё не разметлено: геометрию поставит UpdateGridMetrics
            }

            var (panelLeft, panelWidth) = MentorPanelGeometry(width, height);
            var row = StripMath.Row(5, width, height, false);
            infoPanel.HorizontalAlignment = HorizontalAlignment.Left;
            infoPanel.Margin = new Thickness(
                panelLeft + panelWidth + (columnGapFrac * height), 0, width - row[4].Right, 0);
        }
    }
}

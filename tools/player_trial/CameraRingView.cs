// T111f8vw3: кольцо камер — подвид окна: стрелка танцора в центре кольца и подпись
// «танцор» (S13, S24, T108e). Построение перенесено из конструктора MainWindow слово
// в слово; родительская панель (angleRing) и кисть текста приходят параметрами, окно
// держит переходник ringArrow с прежним именем. Кнопки ракурсов строит
// Features/AngleRing.cs и в подвид не входят.
// Спека: specs/player/trial.md (раздел «Игровой экран»), trial-labels.md.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.View;

namespace PlayerTrial
{
    /// <summary>
    /// Кольцо камер — подвид окна (T111f8vw3): стрелка танцора и подпись в центре
    /// кольца ракурсов; позиции берутся из CameraRing, поворот стрелки следует
    /// за CameraRing.DancerGazeDeg.
    /// </summary>
    internal sealed class CameraRingView
    {
        /// <summary>Подсказка на стрелке танцора и её подписи (T108e, specs/player/trial-labels.md,
        /// строка «Центр кольца ракурса»); регрессии сверяют её с подсказкой элемента.</summary>
        internal const string ArrowToolTip = "Стрелка показывает, куда смотрит танцор: камера у острия видит лицо"; // internal: Regression/CatalogBrowseRegression, CameraRingViewTests (T111f8mw10)

        /// <summary>Стрелка танцора в центре кольца (T108e): не кнопка и не цель жеста —
        /// читают проверки регрессии через MainWindow.RingArrowElement.</summary>
        private readonly System.Windows.Shapes.Path _arrow;

        /// <summary>Подпись «танцор» под стрелкой: ширина в холст кольца, по центру.</summary>
        private readonly TextBlock _dancerLabel;

        public CameraRingView(Canvas angleRing, Brush text)
        {
            // стрелка танцора в центре кольца камер (S13, S24: позиции из CameraRing; T108e —
            // вместо кружка стрелка): остриё вверх, к камере 1 (CameraRing.DancerGazeDeg = 270,
            // камера у острия видит лицо); Path полным именем: Path из Shapes конфликтует с
            // System.IO; стрелка и подпись не кнопки и не цели жеста
            _arrow = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M 7,0 L 14,8 L 8.5,8 L 8.5,20 L 5.5,20 L 5.5,8 L 0,8 Z"),
                Fill = text,
                Width = 14,
                Height = 20,
                ToolTip = CameraRingView.ArrowToolTip,
                // направление стрелки берётся из CameraRing.DancerGazeDeg, чтобы стрелка
                // следовала за раскладкой: геометрия нарисована остриём вверх (на угол 270),
                // поворот добавляет разницу (сейчас DancerGazeDeg - 270 = 0)
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = new RotateTransform(CameraRing.DancerGazeDeg - 270.0),
            };
            Canvas.SetLeft(_arrow, CameraRing.CenterX - 7);
            Canvas.SetTop(_arrow, CameraRing.CenterY - 24);
            _dancerLabel = new TextBlock { Text = "танцор", Foreground = text, FontSize = 10, Width = CameraRing.CanvasW, TextAlignment = TextAlignment.Center, ToolTip = CameraRingView.ArrowToolTip };
            Canvas.SetLeft(_dancerLabel, 0);
            Canvas.SetTop(_dancerLabel, CameraRing.CenterY + 2);
            angleRing.Children.Add(_arrow);
            angleRing.Children.Add(_dancerLabel);
        }

        /// <summary>Стрелка танцора в центре кольца: поворот ведёт CameraRing.DancerGazeDeg.</summary>
        public System.Windows.Shapes.Path Arrow => _arrow;

        /// <summary>Подпись «танцор» под стрелкой.</summary>
        public TextBlock DancerLabel => _dancerLabel;
    }
}

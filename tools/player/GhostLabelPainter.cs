using System;
using System.Windows;
using System.Windows.Media;

namespace DanceLab.Player
{
    /// <summary>
    /// Подписи сцены на подложках (S41): «пол» у левого конца линии пола и заголовок панели у правого
    /// верхнего угла. Построение подписей вынесено из GhostCanvas слово в слово (T111f8ea3); состояние
    /// холста (ShowLabels, yaw, цель камеры, пиксели на DIP элемента, проекция) передаётся параметрами.
    /// </summary>
    internal static class GhostLabelPainter
    {
        private static readonly Brush LabelBrush = Freeze(new SolidColorBrush(Color.FromRgb(0x9a, 0xa0, 0xaa)));

        /// <summary>
        /// Подписи сцены на подложках (S41), рисуются после призраков, чтобы те проходили под ними:
        /// «пол» у левого конца линии пола и заголовок панели у правого верхнего угла.
        /// </summary>
        internal static void DrawLabels(DrawingContext dc, double w, double cx, double cy, double scale, bool showLabels,
                double cameraYawRad, double targetXm, double targetZm, double pixelsPerDip, GhostSceneView scene)
        {
            if (!showLabels) { return; }

            // подпись «пол» прижата к левому краю панели на подложке (S40, S41, E53): линия пола
            // длиной 8 м уходит за край, левый конец вне панели; линия на экране горизонтальна
            // (на обоих концах f = 1), поэтому высота подписи — Y проекции точки цели;
            // текст на x = 12, чтобы подложка (левое поле 8) начиналась в 4 px от края и не обрезалась
            var floorY = scene.Project(targetXm, 0, targetZm, cx, cy, scale).Y;
            GhostRenderHelpers.TextOnPill(dc, GhostRenderHelpers.MakeText("пол", 11, GhostFloorPainter.FloorPen.Brush, pixelsPerDip), 12, floorY - 16);

            // подпись панели прижата к правому верхнему углу: слева её перекрывает HUD пробы;
            // позиция текста сохранена, подложка с полями 8 и 4 рисуется вокруг него
            var deg = (cameraYawRad * 180.0 / Math.PI).ToString("0", System.Globalization.CultureInfo.InvariantCulture);
            var title = GhostRenderHelpers.MakeText("сцена 3D (азимут " + deg + "°), сетка пола 1 м", 13, LabelBrush, pixelsPerDip);
            GhostRenderHelpers.TextOnPill(dc, title, w - title.Width - 8, 6);
        }

        private static T Freeze<T>(T freezable)
            where T : Freezable
        {
            freezable.Freeze();
            return freezable;
        }
    }
}

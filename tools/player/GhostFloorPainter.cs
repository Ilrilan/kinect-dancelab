using System;
using System.Windows;
using System.Windows.Media;

namespace DanceLab.Player
{
    /// <summary>
    /// Пол и сетка сцены (S18, S40): линии пола 4x4 м с шагом 1 м, повёрнутые yaw, с перспективой,
    /// и зелёная линия пола поперёк взгляда камеры. Построение пола вынесено из GhostCanvas слово
    /// в слово (T111f8ea3); состояние холста (yaw, цель камеры, проекция) передаётся параметрами.
    /// </summary>
    internal static class GhostFloorPainter
    {
        private static readonly Pen GridPen = Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0x2c, 0x2e, 0x36)), 1));

        /// <summary>Зелёная линия пола: её кисть нужна и подписи «пол» (GhostLabelPainter), поэтому internal.</summary>
        internal static readonly Pen FloorPen = Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0x4c, 0xaf, 0x50)), 2));

        /// <summary>Пол и сетка в 3D-проекции (S18): линии пола 4x4 м с шагом 1 м, повёрнутые yaw, с перспективой.</summary>
        internal static void DrawFloor(DrawingContext dc, double w, double h, double cx, double cy, double scale,
                double cameraYawRad, double targetXm, double targetZm, GhostSceneView scene)
        {
            for (var m = -2; m <= 2; m++)
            {
                if (m != 0)
                {
                    FloorLine(dc, m, -2, m, 2, GridPen, cx, cy, scale, scene); // вдоль z на x = m
                }

                FloorLine(dc, -2, m, 2, m, GridPen, cx, cy, scale, scene);     // вдоль x на z = m
            }

            // зелёная линия пола поперёк взгляда камеры (S40): направление экранной горизонтали в мире
            // H = (cos θ, 0, −sin θ), θ = yaw + фронт сцены; от target − 4·H до target + 4·H линия
            // перпендикулярна взгляду, лежит на одной глубине (f = 1 на обоих концах), на экране
            // горизонтальна и не уходит за камеру; сетка вокруг мирового начала не двигается
            var th = cameraYawRad + GhostPoseSolver.StageFrontOffsetRad;
            var hx = Math.Cos(th);
            var hz = -Math.Sin(th);
            FloorLine(dc, targetXm - (4 * hx), targetZm - (4 * hz), targetXm + (4 * hx), targetZm + (4 * hz), FloorPen, cx, cy, scale, scene);
        }

        /// <summary>Линия на полу от (x1, 0, z1) до (x2, 0, z2) в проекции сцены. internal для безоконных тестов (T111f8ea3).</summary>
        internal static void FloorLine(DrawingContext dc, double x1, double z1, double x2, double z2, Pen pen, double cx, double cy, double scale, GhostSceneView scene)
        {
            dc.DrawLine(pen, scene.Project(x1, 0, z1, cx, cy, scale), scene.Project(x2, 0, z2, cx, cy, scale));
        }

        private static T Freeze<T>(T freezable)
            where T : Freezable
        {
            freezable.Freeze();
            return freezable;
        }
    }
}

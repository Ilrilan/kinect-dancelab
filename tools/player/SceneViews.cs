// T111f8ea5: виды спереди и сверху SceneCanvas, вынесены из SceneCanvas.cs (второй шаг
// дробления длинного файла по правилу размеров). Код перенесён слово в слово; состояние
// холста (люди, оценка пола, трекер, перья) передаётся явными параметрами, скелет рисует
// SkeletonBones, подписи идут через делегат drawText (текстовый стек SceneCanvas).

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using DanceLab.Core.Reconstruction;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>Виды спереди (x, y) и сверху (x, z) сцены сенсора (S16, S29): масштаб и сетка
    /// как в GhostCanvas, пол — линия на оценке пола (вид спереди), сенсор у нижней кромки
    /// (вид сверху), скелеты всех людей SkeletonBones одним проходом.</summary>
    internal static class SceneViews
    {
        private static readonly Pen FloorPen = AxonGeometry.Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0x4c, 0xaf, 0x50)), 2));

        /// <summary>Вид спереди (x, y): масштаб и сетка как в GhostCanvas, пол — линия на оценке пола.</summary>
        public static void DrawFront(
            DrawingContext dc,
            double w,
            double h,
            double floorYm,
            bool floorReady,
            IReadOnlyList<(int id, ReconstructedPose pose)> users,
            string trackerId,
            Pen gridPen,
            Brush labelBrush,
            Action<DrawingContext, string, double, double, double, Brush> drawText)
        {
            var scale = h / 3.2;
            var floorPx = floorReady ? h * 0.86 - (floorYm * scale) : h * 0.86;
            var cx = w / 2;
            var sign = Topology.ScreenXSign(trackerId);

            for (var m = -3; m <= 3; m++)
            {
                var x = cx + (m * scale);
                dc.DrawLine(gridPen, new Point(x, 0), new Point(x, h));
            }

            for (var m = 1; floorPx - (m * scale) > 0; m++)
            {
                var y = floorPx - (m * scale);
                dc.DrawLine(gridPen, new Point(0, y), new Point(w, y));
            }

            if (floorReady)
            {
                dc.DrawLine(FloorPen, new Point(0, floorPx), new Point(w, floorPx));
                drawText(dc, "пол " + floorYm.ToString("0.00", CultureInfo.InvariantCulture) + " м", 6, floorPx - 16, 11, FloorPen.Brush);
            }

            // масштабные метки высоты (S29): 0..3 м от пола вверх, пропускаем метки под подписью панели или у нижней кромки
            for (var m = 0; m <= 3; m++)
            {
                // при готовой оценке пола нулевую линию уже подписывает зелёная метка «пол X.XX м»
                if (m == 0 && floorReady)
                {
                    continue;
                }

                var y = floorPx - (m * scale);
                if (y - 14 < 36 || y > h - 6)
                {
                    continue;
                }

                drawText(dc, m.ToString(CultureInfo.InvariantCulture) + " м", 10, y - 14, 11, labelBrush);
            }

            foreach (var u in users)
            {
                SkeletonBones.Draw(dc, u.id, u.pose, j => new Point(cx + (sign * j.X * scale), floorPx - (j.Y * scale)), null, drawText);
            }
        }

        /// <summary>Вид сверху (x, z): сенсор у нижней кромки, глубина — вверх по экрану, сетка 1 м.</summary>
        public static void DrawTop(
            DrawingContext dc,
            double w,
            double h,
            IReadOnlyList<(int id, ReconstructedPose pose)> users,
            string trackerId,
            Pen gridPen,
            Brush labelBrush,
            Action<DrawingContext, string, double, double, double, Brush> drawText)
        {
            var scale = Math.Min((h - 40) / 5.0, w / 5.0);
            var cx = w / 2;
            var originY = h - 20;
            var sign = Topology.ScreenXSign(trackerId);

            for (var m = 0; m <= 5; m++)
            {
                var y = originY - (m * scale);
                dc.DrawLine(gridPen, new Point(0, y), new Point(w, y));
                drawText(dc, m + " м", 10, y - 14, 11, labelBrush);
            }

            for (var m = -2; m <= 2; m++)
            {
                var x = cx + (m * scale);
                dc.DrawLine(gridPen, new Point(x, 0), new Point(x, h));
            }

            dc.DrawEllipse(null, new Pen(labelBrush, 1), new Point(cx, originY), 5, 5);
            drawText(dc, "сенсор", cx + 8, originY - 8, 11, labelBrush);

            foreach (var u in users)
            {
                SkeletonBones.Draw(dc, u.id, u.pose, j => new Point(cx + (sign * j.X * scale), originY - (j.Z * scale)), null, drawText);
            }
        }
    }
}

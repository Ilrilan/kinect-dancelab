using System;
using System.Collections.Generic;
using System.Linq;

namespace DanceLab.View
{
    /// <summary>
    /// Раскладка кольца камер (S24, T24; ориентация T108e): девять кнопок c01..c09 на эллипсе
    /// внутри холста CanvasW x CanvasH, кнопка — ButtonW x ButtonH. Кольцо — вид сверху, танцор
    /// в центре обращён к камере 1 (проверено ведущим проекта по кадрам видео 18.12.2026):
    /// камера 1 вверху кольца (видит лицо), камера 5 внизу (видит спину), камеры 1..4 на правой
    /// половине (правый бок), 6..9 на левой (левый бок); до T108e кольцо было зеркальным.
    /// Экранная ось Y растёт вниз, поэтому положительный синус угла — ниже на экране:
    /// 90 + (camera - 5) * StepDeg. Чистая математика без WPF-типов: холст и кнопки задаются числами.
    /// </summary>
    public static class CameraRing
    {
        public const double CanvasW = 160.0, CanvasH = 120.0, ButtonW = 30.0, ButtonH = 24.0, StepDeg = 40.0;
        public const double CenterX = CanvasW / 2, CenterY = 60.0, RadiusX = 63.5, RadiusY = 46.0;

        /// <summary>Направление взгляда танцора на холсте (T108e): экранный угол в градусах в той
        /// же системе, что AngleDeg (0 — вправо, 90 — вниз): 270 — вверх, к камере 1, камера у
        /// острия стрелки танцора видит лицо.</summary>
        public const double DancerGazeDeg = 270.0;

        /// <summary>Угол кнопки на кольце, градусы: вид сверху (T108e) — камера 1 вверху (лицо),
        /// камера 5 внизу (спина), камеры 2..4 правее центра, 6..9 левее.</summary>
        public static double AngleDeg(int camera)
        {
            return 90 + (camera - 5) * StepDeg;
        }

        /// <summary>Левый верхний угол кнопки камеры 1..9 на холсте CanvasW x CanvasH; вне 1..9 — исключение.</summary>
        public static (double Left, double Top) Layout(int camera)
        {
            if (camera < 1 || camera > 9)
            {
                throw new ArgumentOutOfRangeException(nameof(camera), camera, "камера вне 1..9");
            }

            var a = AngleDeg(camera) * Math.PI / 180.0;
            var cx = CenterX + RadiusX * Math.Cos(a); // центр кнопки на эллипсе
            var cy = CenterY + RadiusY * Math.Sin(a);
            return (cx - ButtonW / 2, cy - ButtonH / 2);
        }

        /// <summary>
        /// Следующее доступное положение по кругу (раздел 13 trial-catalog.md, T108a): от соседней позиции
        /// в направлении direction (+1 — по возрастанию номера, 9→1; −1 — по убыванию, 1→9), не больше
        /// восьми шагов, возвращается первая камера из available; не нашлась, available пуст или null —
        /// camera. Чистая математика без WPF-типов.
        /// </summary>
        public static int Step(int camera, int direction, IReadOnlyCollection<int>? available)
        {
            if (camera < 1 || camera > 9)
            {
                throw new ArgumentOutOfRangeException(nameof(camera), camera, "камера вне 1..9");
            }

            if (direction != 1 && direction != -1)
            {
                throw new ArgumentOutOfRangeException(nameof(direction), direction, "направление не ±1");
            }

            if (available == null || available.Count == 0)
            {
                return camera;
            }

            var position = camera;
            for (var i = 0; i < 8; i++)
            {
                position = position == 9 && direction == 1 ? 1
                    : position == 1 && direction == -1 ? 9
                    : position + direction;
                if (available.Contains(position))
                {
                    return position;
                }
            }

            return camera;
        }
    }
}

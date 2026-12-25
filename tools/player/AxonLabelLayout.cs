// T111f8ea4: раскладка подписей аксонометрии и проверка «подписи вне рисунка», вынесены из
// SceneCanvas.cs (дробление длинного файла по правилу размеров). Код перенесён слово в слово;
// замер текста (MakeText) и ссылка на сетку холста приходят параметрами.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace DanceLab.Player
{
    /// <summary>Раскладка подписей аксонометрии (T109t4, T109t5b, T109t5c): подпись сдвигается
    /// от линий рисунка и чужих подписей; отдельная проверка читаемости раскладки — подписи
    /// вне линий рисунка и не наезжают друг на друга.</summary>
    internal static class AxonLabelLayout
    {
        /// <summary>Расстановка подписей аксонометрии (T109t4): подпись сдвигается от точки
        /// привязки в сторону от центра рисунка; при нехватке места — в другую сторону;
        /// подпись не наезжает на линии рисунка и на уже поставленные подписи.</summary>
        internal static void Place(
            List<AxonShape> shapes, double w, double h, Func<string, FormattedText> measure, Pen? gridPen)
        {
            var segments = new List<(Point A, Point B)>();
            foreach (var shape in shapes)
            {
                if (shape.Kind == AxonShapeKind.Line && !ReferenceEquals(shape.Pen, gridPen))
                {
                    segments.Add((shape.A, shape.B));
                }
            }

            var placed = new List<Rect>();
            for (var i = 0; i < shapes.Count; i++)
            {
                if (shapes[i].Kind != AxonShapeKind.Label)
                {
                    continue;
                }

                var text = measure(shapes[i].Text);
                var rect = ChooseLabelRect(text, shapes[i].A, segments, placed, w, h);
                var shifted = shapes[i];
                shifted.A = rect.Location;
                shifted.B = new Point(rect.Right, rect.Bottom); // габарит подписи для проверок (T109t5b)
                shapes[i] = shifted;
                placed.Add(rect);
            }
        }

        /// <summary>Прямоугольник подписи (T109t4; расстояния T109t5b): 8 направлений от точки
        /// привязки и несколько расстояний до 0,08 ширины холста, ближние к направлению «от
        /// центра рисунка наружу» первыми; первый свободный (не задевает линии, чужие подписи,
        /// внутри холста) выигрывает, иначе — с наименьшей суммой наездов. Ряд шагов нужен,
        /// чтобы подпись без свободного места рядом встала вне линий рисунка.</summary>
        internal static Rect ChooseLabelRect(
            FormattedText text, Point anchor, List<(Point A, Point B)> segments, List<Rect> placed, double w, double h)
        {
            var awayAngle = Math.Atan2(anchor.Y - (h / 2), anchor.X - (w / 2));
            Rect best = Rect.Empty;
            var bestScore = long.MaxValue;
            for (var direction = 0; direction < 8; direction++)
            {
                var angle = Math.Atan2(Math.Sin(direction * Math.PI / 4.0), Math.Cos(direction * Math.PI / 4.0));
                var diff = Math.Abs(Math.Atan2(Math.Sin(angle - awayAngle), Math.Cos(angle - awayAngle)));
                var dx = Math.Cos(angle);
                var dy = Math.Sin(angle);
                for (var distance = 12.0; distance <= 0.08 * w; distance += 14.0)
                {
                    var x = anchor.X + (dx > 0.3 ? distance : dx < -0.3 ? -distance - text.Width : -text.Width / 2);
                    var y = anchor.Y + (dy > 0.3 ? distance : dy < -0.3 ? -distance - text.Height : -text.Height / 2);
                    var rect = new Rect(x, y, text.Width, text.Height);
                    var score = LabelRectScore(rect, w, h, segments, placed);
                    if (score == 0)
                    {
                        return rect;
                    }

                    if (score < bestScore || (score == bestScore && best.IsEmpty))
                    {
                        bestScore = score;
                        best = rect;
                    }
                }
            }

            return best.IsEmpty ? new Rect(anchor.X, anchor.Y, text.Width, text.Height) : best;
        }

        /// <summary>Сколько помех у прямоугольника подписи (T109t4): вне холста — 1000,
        /// каждая задетая линия рисунка — 10, каждое пересечение с чужой подписью — 100.</summary>
        internal static long LabelRectScore(Rect rect, double w, double h, List<(Point A, Point B)> segments, List<Rect> placed)
        {
            long score = 0;
            if (rect.Left < 2 || rect.Top < 2 || rect.Right > w - 2 || rect.Bottom > h - 2)
            {
                score += 1000;
            }

            foreach (var (a, b) in segments)
            {
                if (AxonGeometry.SegmentIntersectsRect(a, b, rect))
                {
                    score += 10;
                }
            }

            foreach (var other in placed)
            {
                if (rect.IntersectsWith(other))
                {
                    score += 100;
                }
            }

            return score;
        }

        /// <summary>Все ли подписи аксонометрии вне линий рисунка и не наезжают друг на друга
        /// (S118, T109t5b; T109t5c): ни один прямоугольник подписи не пересекает отрезок
        /// рисунка (телевизор, пирамиды сенсоров, игрок, скелеты; сетка пола — фон, не
        /// рисунок) и никакие два прямоугольника подписей не пересекаются между собой.
        /// Подписей или фигур нет — true. Только для чтения: проверка раскладки и регрессии.</summary>
        internal static bool ClearOfDrawing(List<AxonShape> shapes, Pen? gridPen)
        {
            var segments = new List<(Point A, Point B)>();
            var labelRects = new List<Rect>();
            foreach (var shape in shapes)
            {
                if (shape.Kind == AxonShapeKind.Line && !ReferenceEquals(shape.Pen, gridPen))
                {
                    segments.Add((shape.A, shape.B));
                    continue;
                }

                if (shape.Kind == AxonShapeKind.Label)
                {
                    labelRects.Add(new Rect(shape.A, shape.B));
                }
            }

            foreach (var rect in labelRects)
            {
                foreach (var (a, b) in segments)
                {
                    if (AxonGeometry.SegmentIntersectsRect(a, b, rect))
                    {
                        return false;
                    }
                }
            }

            // подпись с подписью (T109t5c): те же прямоугольники, что ставит Place
            for (var i = 0; i < labelRects.Count; i++)
            {
                for (var j = i + 1; j < labelRects.Count; j++)
                {
                    if (labelRects[i].IntersectsWith(labelRects[j]))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}

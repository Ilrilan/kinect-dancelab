// T111f8ea4: фигура аксонометрии и чистая геометрия сцены, вынесены из SceneCanvas.cs
// (дробление длинного файла по правилу размеров). Код перенесён слово в слово; ссылка на
// сетку холста SceneCanvas.GridPen приходит параметром gridPen.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace DanceLab.Player
{
    internal enum AxonShapeKind
    {
        Line,

        Ellipse,

        Label,
    }

    internal struct AxonShape
    {
        public AxonShapeKind Kind;
        public Point A;
        public Point B;
        public double R;
        public string Text;
        public Pen Pen;
    }

    /// <summary>Чистая геометрия фигур аксонометрии (S118, T109t4): габарит сцены, вписывание
    /// рисунка в холст, пересчёт фигур от центра при смене масштаба и пересечения отрезков;
    /// freeze-помощник общих кистей и перьев.</summary>
    internal static class AxonGeometry
    {
        internal static T Freeze<T>(T freezable)
            where T : Freezable
        {
            freezable.Freeze();
            return freezable;
        }

        /// <summary>Габарит фигур сцены по фигурам (T109t4): линии и круги, кроме сетки пола
        /// (фон); подписи не входят. Фигур нет — Rect.Empty.</summary>
        internal static Rect FigureBounds(List<AxonShape> shapes, Pen? gridPen)
        {
            var have = false;
            var minX = 0.0;
            var minY = 0.0;
            var maxX = 0.0;
            var maxY = 0.0;
            foreach (var shape in shapes)
            {
                if (shape.Kind == AxonShapeKind.Label
                    || (shape.Kind == AxonShapeKind.Line && ReferenceEquals(shape.Pen, gridPen)))
                {
                    continue;
                }

                var points = shape.Kind == AxonShapeKind.Line ? new[] { shape.A, shape.B } : new[] { shape.A };
                foreach (var point in points)
                {
                    if (!have)
                    {
                        minX = maxX = point.X;
                        minY = maxY = point.Y;
                        have = true;
                        continue;
                    }

                    minX = Math.Min(minX, point.X);
                    minY = Math.Min(minY, point.Y);
                    maxX = Math.Max(maxX, point.X);
                    maxY = Math.Max(maxY, point.Y);
                }
            }

            return have ? new Rect(minX, minY, maxX - minX, maxY - minY) : Rect.Empty;
        }

        /// <summary>Вписывание рисунка сцены в холст (T109t4): масштаб считается по габаритам
        /// фигур сцены (телевизор, сенсоры, игрок, скелеты; сетка пола — фон) — рисунок
        /// занимает не меньше 0,7 меньшей стороны холста по наибольшему измерению; при
        /// нехватке фигур масштаб считается от диагонали 8,5 м комнаты. Доля 0,9 (ux-scene,
        /// замечание 6, T112z-e3-b): вид крупнее, спека задаёт 0,7 как минимум.</summary>
        internal static void FitToCanvas(List<AxonShape> shapes, double w, double h, Pen? gridPen)
        {
            var bounds = FigureBounds(shapes, gridPen);
            var extent = bounds.IsEmpty ? 0.0 : Math.Max(bounds.Width, bounds.Height);
            var scale = extent > 1e-9 ? 0.9 * Math.Min(w, h) / extent : Math.Min(w, h) / 8.5;
            if (Math.Abs(scale - 1.0) > 1e-9)
            {
                Rescale(shapes, scale, w / 2, h / 2);
            }
        }

        /// <summary>Пересчёт фигур от центра холста под новый масштаб (T109t4): проекция
        /// линейна по масштабу, центр стоит на месте.</summary>
        internal static void Rescale(List<AxonShape> shapes, double scale, double cx, double cy)
        {
            for (var i = 0; i < shapes.Count; i++)
            {
                var shape = shapes[i];
                shape.A = ScalePoint(shape.A, cx, cy, scale);
                if (shape.Kind == AxonShapeKind.Line)
                {
                    shape.B = ScalePoint(shape.B, cx, cy, scale);
                }

                shapes[i] = shape;
            }
        }

        internal static Point ScalePoint(Point p, double cx, double cy, double scale)
        {
            return new Point(cx + ((p.X - cx) * scale), cy + ((p.Y - cy) * scale));
        }

        /// <summary>Пересекает ли отрезок прямоугольник (T109t4): конец внутри или пересечение
        /// с одной из четырёх сторон.</summary>
        internal static bool SegmentIntersectsRect(Point a, Point b, Rect rect)
        {
            if (rect.Contains(a) || rect.Contains(b))
            {
                return true;
            }

            return SegmentsIntersect(a, b, new Point(rect.Left, rect.Top), new Point(rect.Right, rect.Top))
                || SegmentsIntersect(a, b, new Point(rect.Right, rect.Top), new Point(rect.Right, rect.Bottom))
                || SegmentsIntersect(a, b, new Point(rect.Right, rect.Bottom), new Point(rect.Left, rect.Bottom))
                || SegmentsIntersect(a, b, new Point(rect.Left, rect.Bottom), new Point(rect.Left, rect.Top));
        }

        /// <summary>Пересекаются ли два отрезка (T109t4): через векторные произведения.</summary>
        internal static bool SegmentsIntersect(Point p1, Point p2, Point p3, Point p4)
        {
            double Cross(Point a, Point b, Point c)
            {
                return ((b.X - a.X) * (c.Y - a.Y)) - ((b.Y - a.Y) * (c.X - a.X));
            }

            var d1 = Cross(p3, p4, p1);
            var d2 = Cross(p3, p4, p2);
            var d3 = Cross(p1, p2, p3);
            var d4 = Cross(p1, p2, p4);
            return ((d1 > 0) != (d2 > 0)) && ((d3 > 0) != (d4 > 0));
        }
    }
}

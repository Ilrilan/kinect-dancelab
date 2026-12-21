using System;
using System.Collections.Generic;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Размеры и раскладка зон целей жеста (specs/player/trial-gesture-targets.md, «Ядро: размеры целей»).
    /// Зона центрирована на кнопке, стороны не меньше MinZoneFrac · height; для каждой пары зон с
    /// расстоянием меньше GapFrac · height соприкасающиеся стороны отодвигаются внутрь на половину
    /// недостающего; зона обрезается краями окна. Гистерезис выбора (HystFrac) применяется окном,
    /// не ядром.
    /// </summary>
    public static class GestureTargetsMath
    {
        /// <summary>Минимальная сторона зоны цели, доля высоты окна (на глаз; расчёт: 20 см из 81 см).</summary>
        public const double MinZoneFrac = 0.25;

        /// <summary>Минимальный зазор между зонами, доля высоты окна (на глаз; расчёт: 8 см из 81 см).</summary>
        public const double GapFrac = 0.10;

        /// <summary>
        /// Минимальный гарантированный зазор между кнопками одной полосы или ряда на узкой площади,
        /// доля высоты окна (S100, T110y0; в окне по умолчанию зазор 15-24 пикселя; на глаз).
        /// </summary>
        public const double StripGapFrac = 0.011;

        /// <summary>Гистерезис выбора, доля высоты окна (на глаз); применяется окном.</summary>
        public const double HystFrac = 0.015;

        /// <summary>Наибольшее число целей жеста на одном экране (S98): 12 плюс кнопка
        /// «Нет» в шапке (S155).</summary>
        public const int MaxTargets = 13;

        /// <summary>Допуск сравнений: страхует вычитания, равные зазору с точностью double.</summary>
        private const double Eps = 1e-9;

        /// <summary>Страховка от незавершения раздвижения на вырожденных раскладках.</summary>
        private const int MaxPasses = 100;

        /// <summary>
        /// Зоны целей по границам кнопок: расширение до минимальной зоны, затем зазор между парами,
        /// затем обрезка краями окна.
        /// </summary>
        public static IReadOnlyList<Zone> Build(IReadOnlyList<Zone> bounds, double width, double height)
        {
            if (bounds == null)
            {
                throw new ArgumentNullException(nameof(bounds));
            }

            var minSide = MinZoneFrac * height;
            var zones = new Zone[bounds.Count];
            for (var i = 0; i < bounds.Count; i++)
            {
                var bound = bounds[i];
                // Зона центрирована на кнопке; стороны не меньше минимальной, ширина и высота не меньше кнопки.
                var w = Math.Max(minSide, bound.Width);
                var h = Math.Max(minSide, bound.Height);
                zones[i] = new Zone(
                    bound.CenterX - w / 2.0,
                    bound.CenterY - h / 2.0,
                    w,
                    h);
            }

            ApplyGaps(zones, height);
            return Clip(zones, width, height);
        }

        /// <summary>
        /// Зоны кнопок полосы и ряда карточек (specs/player/trial-gesture-targets.md, S100;
        /// specs/player/trial-layout-gesture.md, «Считалка», T110y0): по горизонтали границы
        /// кнопки (кнопка не уже 0,25 H — слоты StripMath), по вертикали не меньше
        /// MinZoneFrac · height и не меньше высоты кнопки, зона центрирована на кнопке,
        /// обрезана краями окна. Кнопки полосы и ряда между собой не расталкиваются: зазор
        /// между кнопками 0,011-0,031 H задан раскладкой, курсор при покое не скачет
        /// (правило подтягивания, trial-gesture-menu.md).
        /// </summary>
        public static IReadOnlyList<Zone> BuildStrip(IReadOnlyList<Zone> bounds, double width, double height)
        {
            if (bounds == null)
            {
                throw new ArgumentNullException(nameof(bounds));
            }

            var minSide = MinZoneFrac * height;
            var zones = new Zone[bounds.Count];
            for (var i = 0; i < bounds.Count; i++)
            {
                var bound = bounds[i];
                // Высота зоны: наибольшее из минимальной стороны и высоты кнопки, центр на кнопке.
                var h = Math.Max(minSide, bound.Height);
                var top = bound.CenterY - h / 2.0;
                var bottom = top + h;
                var left = Math.Max(0.0, bound.X);
                var right = Math.Min(width, bound.Right);
                top = Math.Max(0.0, top);
                bottom = Math.Min(height, bottom);
                zones[i] = new Zone(left, top, Math.Max(0.0, right - left), Math.Max(0.0, bottom - top));
            }

            return zones;
        }

        /// <summary>
        /// Индекс зоны, в которой стоит курсор; −1: ни в одной. Границы зон включаются: точка внутри
        /// нескольких зон даёт зону с ближайшим центром, при равных расстояниях — с меньшим индексом.
        /// </summary>
        public static int Pick(IReadOnlyList<Zone> zones, double x, double y)
        {
            if (zones == null)
            {
                throw new ArgumentNullException(nameof(zones));
            }

            var best = -1;
            var bestDistance = double.PositiveInfinity;
            for (var i = 0; i < zones.Count; i++)
            {
                var zone = zones[i];
                if (x < zone.X - Eps || x > zone.Right + Eps || y < zone.Y - Eps || y > zone.Bottom + Eps)
                {
                    continue;
                }

                var dx = x - zone.CenterX;
                var dy = y - zone.CenterY;
                var distance = dx * dx + dy * dy;
                if (distance < bestDistance)
                {
                    best = i;
                    bestDistance = distance;
                }
            }

            return best;
        }

        /// <summary>
        /// Экран допустим для жеста: зон не больше MaxTargets и каждая не сжата меньше
        /// MinZoneFrac · height по обеим сторонам.
        /// </summary>
        public static bool Fits(IReadOnlyList<Zone> zones, double height)
        {
            if (zones == null)
            {
                throw new ArgumentNullException(nameof(zones));
            }

            if (zones.Count > MaxTargets)
            {
                return false;
            }

            var minSide = MinZoneFrac * height;
            for (var i = 0; i < zones.Count; i++)
            {
                var zone = zones[i];
                if (zone.Width < minSide - Eps || zone.Height < minSide - Eps)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Раздвижение пар зон до зазора GapFrac · height: соприкасающиеся стороны отодвигаются
        /// внутрь на половину недостающего. Стороны двигаются только внутрь, поэтому проходы
        /// сходятся; ось пары — та, вдоль которой центры разнесены сильнее.
        /// </summary>
        private static void ApplyGaps(Zone[] zones, double height)
        {
            var gap = GapFrac * height;
            for (var pass = 0; pass < MaxPasses; pass++)
            {
                var changed = false;
                for (var i = 0; i < zones.Length; i++)
                {
                    for (var j = i + 1; j < zones.Length; j++)
                    {
                        changed |= SeparatePair(zones, i, j, gap);
                    }
                }

                if (!changed)
                {
                    break;
                }
            }
        }

        private static bool SeparatePair(Zone[] zones, int i, int j, double gap)
        {
            var a = zones[i];
            var b = zones[j];
            var dx = b.CenterX - a.CenterX;
            var dy = b.CenterY - a.CenterY;

            var horizontal = Math.Abs(dx) >= Math.Abs(dy);

            // Зазор по обеим осям со знаком: отрицательный — перекрытие по этой оси.
            var gapX = dx >= 0.0 ? b.X - a.Right : a.X - b.Right;
            var gapY = dy >= 0.0 ? b.Y - a.Bottom : a.Y - b.Bottom;

            // Пара уже разведена: по одной из осей расстояние не меньше зазора — прямоугольники
            // достаточно далеко друг от друга, отодвигать не нужно (specs/player/trial-gesture-menu.md).
            if (gapX >= gap - Eps || gapY >= gap - Eps)
            {
                return false;
            }

            var deficit = gap - (horizontal ? gapX : gapY);
            var push = deficit / 2.0;
            if (horizontal)
            {
                if (dx >= 0.0)
                {
                    zones[i] = ShrinkRight(a, push);
                    zones[j] = ShrinkLeft(b, push);
                }
                else
                {
                    zones[j] = ShrinkRight(b, push);
                    zones[i] = ShrinkLeft(a, push);
                }
            }
            else
            {
                if (dy >= 0.0)
                {
                    zones[i] = ShrinkBottom(a, push);
                    zones[j] = ShrinkTop(b, push);
                }
                else
                {
                    zones[j] = ShrinkBottom(b, push);
                    zones[i] = ShrinkTop(a, push);
                }
            }

            return true;
        }

        private static Zone ShrinkLeft(Zone zone, double push)
        {
            var x = Math.Min(zone.X + push, zone.Right);
            return new Zone(x, zone.Y, zone.Right - x, zone.Height);
        }

        private static Zone ShrinkRight(Zone zone, double push)
        {
            var right = Math.Max(zone.Right - push, zone.X);
            return new Zone(zone.X, zone.Y, right - zone.X, zone.Height);
        }

        private static Zone ShrinkTop(Zone zone, double push)
        {
            var y = Math.Min(zone.Y + push, zone.Bottom);
            return new Zone(zone.X, y, zone.Width, zone.Bottom - y);
        }

        private static Zone ShrinkBottom(Zone zone, double push)
        {
            var bottom = Math.Max(zone.Bottom - push, zone.Y);
            return new Zone(zone.X, zone.Y, zone.Width, bottom - zone.Y);
        }

        private static Zone[] Clip(Zone[] zones, double width, double height)
        {
            var result = new Zone[zones.Length];
            for (var i = 0; i < zones.Length; i++)
            {
                var zone = zones[i];
                var left = Math.Max(0.0, zone.X);
                var top = Math.Max(0.0, zone.Y);
                var right = Math.Min(width, zone.Right);
                var bottom = Math.Min(height, zone.Bottom);
                result[i] = new Zone(left, top, Math.Max(0.0, right - left), Math.Max(0.0, bottom - top));
            }

            return result;
        }
    }
}

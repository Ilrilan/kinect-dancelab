using System;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Раздвижение пар зон до зазора (выделено из GestureTargetsMath при дроблении, T111f8cs1):
    /// соприкасающиеся стороны пар отодвигаются внутрь на половину недостающего до зазора
    /// GestureTargetsMath.GapFrac · height. Единственный вход — ApplyGaps, его зовёт
    /// GestureTargetsMath.Build; остальные методы — детали кластера.
    /// </summary>
    internal static class GestureZoneSeparation
    {
        /// <summary>Страховка от незавершения раздвижения на вырожденных раскладках.</summary>
        private const int MaxPasses = 100;

        /// <summary>
        /// Раздвижение пар зон до зазора GapFrac · height: соприкасающиеся стороны отодвигаются
        /// внутрь на половину недостающего. Стороны двигаются только внутрь, поэтому проходы
        /// сходятся; ось пары — та, вдоль которой центры разнесены сильнее.
        /// </summary>
        internal static void ApplyGaps(Zone[] zones, double height)
        {
            var gap = GestureTargetsMath.GapFrac * height;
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
            if (gapX >= gap - GestureTargetsMath.Eps || gapY >= gap - GestureTargetsMath.Eps)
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
    }
}

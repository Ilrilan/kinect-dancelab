using System.Collections.Generic;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>
    /// Зоны ореолов целей окна и выбор цели по курсору (S95): зоны полосы (Tag «band-target»,
    /// «Считалка» редакции 3, T110y1) — по BuildStrip, прочие цели — по Build; выбранный элемент
    /// держится, пока курсор не вышел из его ореола снаружи больше чем на HystFrac, или внутри
    /// ореола не оказался центр другой цели (строка 223). Вынесено из GestureController при
    /// дроблении файла (T111f8, задача T111f8sk3).
    /// </summary>
    internal static class HaloLayout
    {
        /// <summary>Зоны всех целей по границам и высоте окна (S95): кнопки полосы (Tag
        /// «band-target») — по BuildStrip: зона по границам кнопки, соседи не расталкиваются
        /// (зазор полосы 0,011-0,031 H задан раскладкой), прочие цели — по Build с раздвижкой
        /// пар до 0,10 H; группы между собой не мешают.</summary>
        public static Zone[] Build(IReadOnlyList<GestureTarget> targets, double width, double height)
        {
            var zones = new Zone[targets.Count];
            var stripIndexes = new List<int>();
            var otherIndexes = new List<int>();
            for (var i = 0; i < targets.Count; i++)
            {
                var bounds = targets[i].Bounds;
                zones[i] = new Zone(bounds.Left, bounds.Top, bounds.Width, bounds.Height);
                if ((targets[i].Element.Tag as string) == "band-target")
                {
                    stripIndexes.Add(i);
                }
                else
                {
                    otherIndexes.Add(i);
                }
            }

            var stripBounds = new Zone[stripIndexes.Count];
            for (var i = 0; i < stripIndexes.Count; i++)
            {
                stripBounds[i] = zones[stripIndexes[i]];
            }

            var otherBounds = new Zone[otherIndexes.Count];
            for (var i = 0; i < otherIndexes.Count; i++)
            {
                otherBounds[i] = zones[otherIndexes[i]];
            }

            var builtStrip = GestureTargetsMath.BuildStrip(stripBounds, width, height);
            var builtOther = GestureTargetsMath.Build(otherBounds, width, height);
            for (var i = 0; i < stripIndexes.Count; i++)
            {
                zones[stripIndexes[i]] = builtStrip[i];
            }

            for (var i = 0; i < otherIndexes.Count; i++)
            {
                zones[otherIndexes[i]] = builtOther[i];
            }

            return zones;
        }

        /// <summary>Выбранный элемент: ореол, в котором стоит курсор; выбранный держится, пока
        /// курсор не вышел из его ореола снаружи больше чем на HystFrac, или внутри ореола не
        /// оказался центр другой цели (строка 223). Вне ореолов — -1.</summary>
        public static int PickKeep(Zone[] built, double cursorX, double cursorY, double height, int selectedIndex)
        {
            var keep = selectedIndex < built.Length ? selectedIndex : -1;
            if (keep >= 0)
            {
                var zone = built[keep];
                var hyst = GestureTargetsMath.HystFrac * height;
                if (cursorX < zone.X - hyst || cursorX > zone.Right + hyst
                    || cursorY < zone.Y - hyst || cursorY > zone.Bottom + hyst)
                {
                    keep = -1;
                }
                else
                {
                    var picked = GestureTargetsMath.Pick(built, cursorX, cursorY);
                    if (picked >= 0 && picked != keep)
                    {
                        keep = picked;
                    }
                }
            }

            if (keep < 0)
            {
                keep = GestureTargetsMath.Pick(built, cursorX, cursorY);
            }

            return keep;
        }
    }
}

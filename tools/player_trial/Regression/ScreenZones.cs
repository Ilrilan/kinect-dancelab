// T111f8o (T111f8, specs/player/trial-architecture.md): зоны целей экрана для проверок
// (T110y1, пункт E) — перенос из окна (MainWindow.Input.BuildScreenZones) слово в слово;
// вместо shell.ActualWidth и shell.ActualHeight — параметры. Код проверок не живёт в
// рабочем классе окна: функцию зовут только регрессии.

using System.Collections.Generic;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    /// <summary>Зоны целей экрана (T110y1, пункт E): кнопки полосы (Tag «band-target») —
    /// GestureTargetsMath.BuildStrip, прочие — Build; группы между собой не расталкиваются,
    /// как в слое жестов, зоны полосы не сжимаются прежним зазором 0,10 H.</summary>
    internal static class ScreenZones
    {
        public static List<Zone> Build(List<GestureTarget> targets, double width, double height)
        {
            var zones = new Zone[targets.Count];
            var strip = new List<int>();
            var other = new List<int>();
            for (var i = 0; i < targets.Count; i++)
            {
                var itemBounds = targets[i].Bounds;
                zones[i] = new Zone(itemBounds.Left, itemBounds.Top, itemBounds.Width, itemBounds.Height);
                if ((targets[i].Element.Tag as string) == "band-target")
                {
                    strip.Add(i);
                }
                else
                {
                    other.Add(i);
                }
            }

            var stripBounds = new Zone[strip.Count];
            for (var i = 0; i < strip.Count; i++)
            {
                stripBounds[i] = zones[strip[i]];
            }

            var otherBounds = new Zone[other.Count];
            for (var i = 0; i < other.Count; i++)
            {
                otherBounds[i] = zones[other[i]];
            }

            var builtStrip = GestureTargetsMath.BuildStrip(stripBounds, width, height);
            var builtOther = GestureTargetsMath.Build(otherBounds, width, height);
            for (var i = 0; i < strip.Count; i++)
            {
                zones[strip[i]] = builtStrip[i];
            }

            for (var i = 0; i < other.Count; i++)
            {
                zones[other[i]] = builtOther[i];
            }

            return new List<Zone>(zones);
        }
    }
}

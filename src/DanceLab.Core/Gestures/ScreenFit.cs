// T111f8o (T111f8, specs/player/trial-architecture.md): «Экран помещается в сетку»
// (specs/player/trial-layout-gesture.md, S141, «Считалка») — перенос из окна
// (MainWindow.Input.ScreenFits) слово в слово: правило ядра, окну не принадлежит.

using System.Collections.Generic;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// «Экран помещается в сетку» (specs/player/trial-layout-gesture.md, S141, «Считалка»):
    /// целей не больше MaxTargets, и зоны основного поля проходят Fits. Зоны плашек шапки
    /// стоят у верхнего края и по «Считалке» тянутся только до 0,17 H — это обрезка краем
    /// окна, а не сжатие соседями, поэтому в проверку они не входят.
    /// </summary>
    public static class ScreenFit
    {
        public static bool Fits(IReadOnlyList<Zone> zones, double height)
        {
            if (zones.Count > GestureTargetsMath.MaxTargets)
            {
                return false;
            }

            var mainField = new List<Zone>();
            foreach (var zone in zones)
            {
                if (zone.Y > 0.5)
                {
                    mainField.Add(zone); // зона у верхнего края обрезана им: шапка, не основное поле
                }
            }

            return GestureTargetsMath.Fits(mainField, height);
        }
    }
}

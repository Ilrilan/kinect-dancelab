// T111f8o (T111f8, specs/player/architecture.md): зоны целей экрана для проверок
// (T110y1, пункт E) — перенос из окна (MainWindow.Input.BuildScreenZones) слово в слово;
// вместо shell.ActualWidth и shell.ActualHeight — параметры. Код проверок не живёт в
// рабочем классе окна: функцию зовут только регрессии.

using System.Collections.Generic;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Зоны целей экрана (T110y1, пункт E): те же, что у слоя жестов и выбора —
    /// HaloLayout.Build (кнопки полосы по границам кнопки, прочие с раздвижкой пар, S100);
    /// копия алгоритма убрана (ревью T112z-e5-c).</summary>
    internal static class ScreenZones
    {
        public static List<Zone> Build(List<GestureTarget> targets, double width, double height)
        {
            return new List<Zone>(HaloLayout.Build(targets, width, height));
        }
    }
}

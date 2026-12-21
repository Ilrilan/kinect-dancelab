// T111f8o (T111f8, specs/player/trial-architecture.md): выбор тела для жестов при duo
// (specs/player/trial-duel.md, S10, T107f) — перенос из окна
// (MainWindow.Input.GestureBodyIdForDuo) слово в слово: правило ядра, окну не принадлежит.

using System.Collections.Generic;

namespace DanceLab.Core.Play
{
    /// <summary>Выбор тела для жестов при duo (trial-duel, S10, T107f): тело левого места, если
    /// оно занято, иначе тело правого; оба места пусты — null. Отдельная функция — её зовёт
    /// регрессия напрямую (проверка выбора позы, часть 4).</summary>
    public static class DuoGestureBody
    {
        public static int? IdFor(IReadOnlyList<SlotView> views)
        {
            if (views.Count == 0)
            {
                return null;
            }

            var left = views[0];
            if (left.IsOccupied)
            {
                return left.Id;
            }

            return views.Count > 1 && views[1].IsOccupied ? views[1].Id : null;
        }
    }
}

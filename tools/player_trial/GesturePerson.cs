using System.Collections.Generic;
using System.Linq;

namespace PlayerTrial
{
    /// <summary>
    /// Человек для жестов на экранах до игры (specs/player/trial-scene-change.md, S123, T110ab):
    /// жесты до игры читаются у одного человека — в кадре один он, при двух и больше тот,
    /// кто ближе к сенсору. Игра держится выбранное тело (heldId), пока оно в кадре:
    /// случайно попавший в кадр человек жестов не перехватывает; тело пропало — берётся
    /// ближайший из оставшихся. Логика без окна: покрывается безоконным тестом.
    /// </summary>
    internal static class GesturePerson
    {
        /// <summary>В кадре никого — null; удерживаемый есть в кадре — он; иначе ближайший,
        /// если он не меньше нуля, иначе null.</summary>
        public static int? Pick(IReadOnlyList<int> presentIds, int nearestId, int? heldId)
        {
            if (presentIds.Count == 0)
            {
                return null;
            }

            if (heldId != null && presentIds.Contains(heldId.Value))
            {
                return heldId;
            }

            return nearestId >= 0 ? nearestId : (int?)null;
        }
    }
}

using System.Collections.Generic;
using DanceLab.Core.Canonical;

namespace DanceLab.Core.Play
{
    /// <summary>Правило ожидания начальной позы (S104-S105): чистая функция по результату
    /// сравнения кадра игрока с начальной позой.</summary>
    public static class StartGateRule
    {
        /// <summary>Имена конечностей для подсказки (specs/player/trial-labels.md): плечо и
        /// предплечье одной руки, бедро и голень одной ноги — одно имя; индексы — порядок
        /// CanonicalFrame.BoneNames.</summary>
        private static readonly (string Name, int[] Bones)[] StartGateLimbs =
        {
            ("Правая рука", new[] { 1, 3 }), // uArmR, lArmR
            ("Левая рука", new[] { 0, 2 }), // uArmL, lArmL
            ("Правая нога", new[] { 5, 7 }), // thighR, shinR
            ("Левая нога", new[] { 4, 6 }), // thighL, shinL
        };

        /// <summary>Что не совпадает у кадра игрока с начальной позой (S105): конечности, у которых
        /// хоть одна кость отклоняется больше мёртвой зоны, не больше трёх имён, в порядке словаря.</summary>
        public static IReadOnlyList<string> MismatchedLimbs(TrialComparison comparison, double deadZone)
        {
            var names = new List<string>();
            foreach (var (name, bones) in StartGateLimbs)
            {
                foreach (var bone in bones)
                {
                    if (comparison.BoneDeviationRad[bone] > deadZone)
                    {
                        names.Add(name);
                        break;
                    }
                }

                if (names.Count >= 3)
                {
                    break;
                }
            }

            return names;
        }
    }
}

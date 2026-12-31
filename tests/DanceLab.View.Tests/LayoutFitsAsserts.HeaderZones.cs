// T112z-e4-a: проверки шапки — центр плашки в центре её зоны (допуск 2 пикселя) и
// ореолы шапки попарно не пересекаются (S95). Вторая часть partial-класса
// LayoutFitsAsserts: вызываются из AppendPlateRuleProblems на всех экранах с шапкой.

using System;
using System.Collections.Generic;
using System.Linq;
using static DanceLab.View.Tests.LayoutFitsFormat;

namespace DanceLab.View.Tests
{
    /// <summary>Проверки зон плашек шапки (T112z-e4-a): центры в центрах зон, ореолы
    /// попарно не пересекаются (S95); нарушения собираются в problems по всем плашкам.</summary>
    internal static partial class LayoutFitsAsserts
    {
        /// <summary>Центр плашки не в центре её зоны (T112z-e4-a): по обеим осям расстояние
        /// между центром кнопки и центром зоны больше 2 пикселей — нарушение; в отказе
        /// оба центра и смещение. Проверка по всем плашкам строки 0.</summary>
        internal static void AppendPlateZoneCenterProblems(List<LayoutFitsTargetInfo> plates, List<string> problems)
        {
            const double tolerance = 2.0;
            foreach (var plate in plates)
            {
                var dx = Math.Abs(plate.Bound.CenterX - plate.Zone.CenterX);
                var dy = Math.Abs(plate.Bound.CenterY - plate.Zone.CenterY);
                if (dx > tolerance || dy > tolerance)
                {
                    problems.Add("плашка " + plate.Name + ": центр кнопки ("
                        + FormatNumber(plate.Bound.CenterX) + ", " + FormatNumber(plate.Bound.CenterY)
                        + ") вне центра зоны (" + FormatNumber(plate.Zone.CenterX) + ", "
                        + FormatNumber(plate.Zone.CenterY) + "), смещение "
                        + FormatNumber(Math.Max(dx, dy)) + " больше 2");
                }
            }
        }

        /// <summary>Ореолы шапки пересекаются (S95, T112z-e4-a) или зазор между ними меньше
        /// 0,10 H (S141, T112z-e4-c): у каждой пары зон строки 0 разнос отрицателен — ореол
        /// цели накрывает чужой ореол; разнос меньше зазора 0,10 H высоты площади — нарушение
        /// S141; в отказе обе зоны и число разрыва.</summary>
        internal static void AppendHeaderHaloOverlapProblems(List<LayoutFitsTargetInfo> plates, double gap, List<string> problems)
        {
            for (var i = 0; i < plates.Count; i++)
            {
                for (var j = i + 1; j < plates.Count; j++)
                {
                    var separation = Separation(plates[i].Zone, plates[j].Zone);
                    if (separation < 0)
                    {
                        problems.Add("ореолы шапки пересекаются: " + plates[i].Name + " ("
                            + Format(plates[i].Zone) + ") и " + plates[j].Name + " (" + Format(plates[j].Zone) + ")");
                    }
                    else if (separation < gap - Eps)
                    {
                        problems.Add("ореолы шапки ближе 0,10 H: " + plates[i].Name + " ("
                            + Format(plates[i].Zone) + ") и " + plates[j].Name + " (" + Format(plates[j].Zone)
                            + "), разнос " + FormatNumber(separation) + ", нужно не меньше " + FormatNumber(gap) + " (S141)");
                    }
                }
            }
        }
    }
}

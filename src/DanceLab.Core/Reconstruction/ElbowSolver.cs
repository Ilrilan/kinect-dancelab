using System;

namespace DanceLab.Core.Reconstruction
{
    // Геометрия локтя (колена): пересечение двух сфер по длинам костей с ограничением предела сгиба,
    // точка на окружности выбирается по направлению из прошлого кадра. Вынесено из PoseReconstructor.cs
    // (методы Elbow и PerpComponent); обращение p.MaxFlexionDeg заменено параметром maxFlexionDeg (T111f8sa7).
    internal static class ElbowSolver
    {
        /// <summary>
        /// Локоть (колено) по плечу и кисти: пересечение двух сфер по длинам костей. Расстояние ограничено пределом сгиба.
        /// Точка на окружности: направление из прошлого кадра, иначе за кистью по лучу сенсора (S6), иначе вниз.
        /// </summary>
        internal static V Solve(LimbState s, V shoulder, V wrist, double maxFlexionDeg)
        {
            var len = s.Lengths!.Value;
            var l1 = len.Upper;
            var l2 = len.Lower;
            var axis = wrist - shoulder;
            var d = axis.Length;
            var u = d < 1e-9 ? new V(0, -1, 0) : axis * (1.0 / d);
            var minInterior = (180.0 - maxFlexionDeg) * Math.PI / 180.0;
            var dMinFlexion = Math.Sqrt(Math.Max(0, (l1 * l1) + (l2 * l2) - (2 * l1 * l2 * Math.Cos(minInterior))));
            var dMin = Math.Max(Math.Abs(l1 - l2) + 1e-3, dMinFlexion);
            var dMax = l1 + l2 - 1e-6;
            var dEff = Math.Max(dMin, Math.Min(dMax, d));
            var a = ((l1 * l1) - (l2 * l2) + (dEff * dEff)) / (2 * dEff);
            var h = Math.Sqrt(Math.Max(0, (l1 * l1) - (a * a)));
            var center = shoulder + (u * a);

            V? n = null;
            if (s.LastPerp.HasValue)
            {
                n = PerpComponent(s.LastPerp.Value, u);
            }

            if (!n.HasValue)
            {
                n = PerpComponent(shoulder.Normalized(), u);
            }

            if (!n.HasValue)
            {
                n = PerpComponent(new V(0, -1, 0), u);
            }

            if (!n.HasValue)
            {
                n = PerpComponent(new V(1, 0, 0), u) ?? new V(0, 0, 1);
            }

            s.LastPerp = n.Value;
            return center + (n.Value * h);
        }

        /// <summary>Единичная составляющая вектора, перпендикулярная оси; null, если вектор почти параллелен оси.</summary>
        private static V? PerpComponent(V v, V u)
        {
            var c = v - (u * V.Dot(v, u));
            return c.Length > 0.2 ? c.Normalized() : (V?)null;
        }
    }
}

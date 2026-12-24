using System;

namespace DanceLab.View
{
    /// <summary>
    /// T111f8sc1 (дробление FrameFollower.cs): интерполяция рамки и корня момента t
    /// между соседними обнаружениями трека (тур run3, с 2026-12-14). Вынесена из
    /// CamTrack.TryGetMoment, тело перенесено слово в слово; rows — строки трека
    /// [t, rootU, rootV, uMin, vMin, uMax, vMax], nearestIndex — результат
    /// CamTrack.IndexOfNearest(t).
    /// </summary>
    internal static class TrackMoment
    {
        /// <summary>
        /// Рамка момента t (тур run3, с 2026-12-14): линейная интерполяция по времени между
        /// предыдущим и следующим обнаружениями — на прыжках ближайшее обнаружение отстаёт
        /// от кадра видео, призрак вставал выше танцора; до первого и после последнего
        /// обнаружения — крайнее. RootU: интерполяция, если конечны оба корня соседей;
        /// конечный один — он; ни одного — NaN. false, если трек пуст.
        /// </summary>
        public static bool Get(double[][] rows, int nearestIndex, double t, out double uMin, out double vMin, out double uMax, out double vMax, out double rootU)
        {
            uMin = default;
            vMin = default;
            uMax = default;
            vMax = default;
            rootU = default;
            if (rows.Length == 0)
            {
                return false;
            }

            var i = nearestIndex;
            int prev;
            int next;
            if (rows[i][0] <= t)
            {
                prev = i;
                next = i + 1 < rows.Length ? i + 1 : -1;
            }
            else
            {
                prev = i - 1 >= 0 ? i - 1 : -1;
                next = i;
            }

            // обоих соседей нет (одно обнаружение): его bbox и корень
            if (prev < 0 && next < 0)
            {
                uMin = rows[0][3];
                vMin = rows[0][4];
                uMax = rows[0][5];
                vMax = rows[0][6];
                rootU = U(rows, 0);
                return true;
            }

            // один сосед есть — до первого или после последнего обнаружения: крайнее
            if (prev < 0 || next < 0)
            {
                var k = prev >= 0 ? prev : next;
                uMin = rows[k][3];
                vMin = rows[k][4];
                uMax = rows[k][5];
                vMax = rows[k][6];
                rootU = U(rows, k);
                return true;
            }

            // доля между соседями по времени, зажата в 0..1 (нулевой шаг времени — рамка prev)
            var prevRow = rows[prev];
            var nextRow = rows[next];
            var f = nextRow[0] > prevRow[0]
                    ? Math.Min(1.0, Math.Max(0.0, (t - prevRow[0]) / (nextRow[0] - prevRow[0])))
                    : 0.0;
            uMin = prevRow[3] + f * (nextRow[3] - prevRow[3]);
            vMin = prevRow[4] + f * (nextRow[4] - prevRow[4]);
            uMax = prevRow[5] + f * (nextRow[5] - prevRow[5]);
            vMax = prevRow[6] + f * (nextRow[6] - prevRow[6]);

            // корень: оба конечные — интерполяция; конечен один — он; ни одного — NaN
            var prevU = U(rows, prev);
            var nextU = U(rows, next);
            if (!double.IsNaN(prevU) && !double.IsNaN(nextU))
            {
                rootU = prevU + f * (nextU - prevU);
            }
            else if (!double.IsNaN(prevU))
            {
                rootU = prevU;
            }
            else if (!double.IsNaN(nextU))
            {
                rootU = nextU;
            }
            else
            {
                rootU = double.NaN;
            }

            return true;
        }

        /// <summary>U корня кадра по индексу: как CamTrack.RootU — не конечное значение как NaN.</summary>
        private static double U(double[][] rows, int index)
        {
            var u = rows[index][1];
            return double.IsNaN(u) || double.IsInfinity(u) ? double.NaN : u;
        }
    }
}

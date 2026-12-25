using System;
using System.Collections.Generic;

namespace DanceLab.Player
{
    /// <summary>Персентиль списка с линейной интерполяцией (T111f8sd3, дробление
    /// CursorMetrics.cs по правилу размеров файлов): общая статистика шагов, размаха
    /// и отставания метрик курсора.</summary>
    internal static class CursorPercentile
    {
        /// <summary>Персентиль values по доле fraction (0..1) с линейной интерполяцией
        /// на отсортированной копии; пустой список — 0.</summary>
        internal static double Percentile(List<double> values, double fraction)
        {
            if (values.Count == 0)
            {
                return 0.0;
            }

            var sorted = new List<double>(values);
            sorted.Sort();
            var pos = fraction * (sorted.Count - 1);
            var lo = (int)Math.Floor(pos);
            var hi = (int)Math.Ceiling(pos);
            return sorted[lo] + ((sorted[hi] - sorted[lo]) * (pos - lo));
        }
    }
}

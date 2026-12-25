using System.Collections.Generic;

namespace DanceLab.Player
{
    /// <summary>Честные пары соседних кадров непрерывного наведения (T111f8sd3, дробление
    /// CursorMetrics.cs по правилу размеров файлов): соседние кадры без сброса фильтров
    /// между ними — рука не исчезала, не менялась, ни один не первый кадр наведения,
    /// разрыв не больше CursorMetrics.PairMaxGapSec, обе точки курсора внутри экрана.</summary>
    internal static class CursorHonestPairs
    {
        /// <summary>Флаги по кадрам: honest[i] — кадр i образует честную пару с предыдущим.</summary>
        internal static bool[] Mark(IReadOnlyList<CursorFrameSample> frames)
        {
            var count = frames.Count;
            var honest = new bool[count];
            for (var i = 1; i < count; i++)
            {
                var prev = frames[i - 1];
                var cur = frames[i];
                if (!prev.Pointing || !cur.Pointing || prev.Hand != cur.Hand)
                {
                    continue; // рука исчезала или сменилась: сброс фильтров
                }

                var gap = cur.Sec - prev.Sec;
                if (gap <= 0.0 || gap > CursorMetrics.PairMaxGapSec)
                {
                    continue; // разрыв по времени
                }

                if (i < 2 || !frames[i - 2].Pointing || frames[i - 2].Hand != prev.Hand)
                {
                    continue; // prev — первый кадр наведения (сброс фильтров на нём)
                }

                if (!CursorInside(prev) || !CursorInside(cur))
                {
                    continue; // курсор за краем экрана (или попадания в плоскость нет)
                }

                honest[i] = true;
            }

            return honest;
        }

        /// <summary>Обе точки курсора кадра внутри экрана: доли 0..1 по обеим осям
        /// (NaN за сравнениями не проходит — попадания в плоскость нет).</summary>
        private static bool CursorInside(CursorFrameSample frame)
        {
            return frame.U >= 0.0 && frame.U <= 1.0 && frame.V >= 0.0 && frame.V <= 1.0;
        }
    }
}

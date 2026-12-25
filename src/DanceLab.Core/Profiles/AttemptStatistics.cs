using System;
using System.Collections.Generic;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Показатели истории по попыткам: показатели одного танца (DanceHistory) и сводка по
    /// стилям (HistorySummary), specs/player/history.md, раздел 3. Вынесено из
    /// AttemptHistory (T111f8sa6), код перенесён без изменений; публичная поверхность
    /// AttemptHistory прежняя.
    /// </summary>
    internal static class AttemptStatistics
    {
        /// <summary>Порог слова роста, три процентных пункта (раздел 3).</summary>
        private const double GrowthThreshold = 0.03;

        /// <summary>
        /// Показатели танца (раздел 3): из попыток остаются оконченные непоказы (строки с preview
        /// не входят, S106), порядок входа — порядок времени, как возвращает Load.
        /// </summary>
        public static DanceHistory DanceMetrics(IEnumerable<AttemptRecord> attempts)
        {
            var finished = new List<AttemptRecord>();
            if (attempts != null)
            {
                foreach (var attempt in attempts)
                {
                    if (attempt != null && attempt.Done && !attempt.Preview)
                    {
                        finished.Add(attempt);
                    }
                }
            }

            var count = finished.Count;
            double? best01 = null;
            double? last01 = null;
            double? previous01 = null;
            double? firstThreeMean01 = null;
            double? lastThreeMean01 = null;
            double? trend01 = null;
            var trendWord = "";
            if (count > 0)
            {
                var best = finished[0].Total01;
                for (var i = 1; i < count; i++)
                {
                    if (finished[i].Total01 > best)
                    {
                        best = finished[i].Total01;
                    }
                }

                best01 = best;
                last01 = finished[count - 1].Total01;
                if (count >= 2)
                {
                    previous01 = finished[count - 2].Total01;
                    var trend = count >= 4
                        ? MeanOf(finished, count - 3, 3) - MeanOf(finished, 0, 3)
                        : last01.Value - finished[0].Total01;
                    // Двойная арифметика на границе 0,03 шумит в обе стороны (0,73−0,70 и
                    // 0,46−0,43 — оба ровно +0,03 в десятичной, но в double по разные стороны
                    // порога): округление до 10 знаков делает границу «не меньше +0,03» стабильной.
                    trend01 = Math.Round(trend, 10);
                    trendWord = trend01.Value >= GrowthThreshold ? "растёт"
                        : trend01.Value <= -GrowthThreshold ? "падает"
                        : "на месте";
                }

                if (count >= 3)
                {
                    firstThreeMean01 = MeanOf(finished, 0, 3);
                    lastThreeMean01 = MeanOf(finished, count - 3, 3);
                }
            }

            return new DanceHistory(count, best01, last01, previous01, firstThreeMean01, lastThreeMean01, trend01, trendWord);
        }

        /// <summary>
        /// Сводка по стилям для модели (раздел 3): по каждому стилю оконченные попытки, средний
        /// и последний итог; всего попыток; показы (preview) не входят никуда, включая
        /// StylesDancedOn (S106); порядок входа — порядок времени, как возвращает Load.
        /// </summary>
        public static HistorySummary Summary(IEnumerable<AttemptRecord> attempts)
        {
            var all = new List<AttemptRecord>();
            if (attempts != null)
            {
                foreach (var attempt in attempts)
                {
                    if (attempt != null && !attempt.Preview)
                    {
                        all.Add(attempt);
                    }
                }
            }

            var byStyle = new SortedDictionary<string, List<AttemptRecord>>(StringComparer.Ordinal);
            foreach (var attempt in all)
            {
                if (!byStyle.TryGetValue(attempt.Style, out var list))
                {
                    list = new List<AttemptRecord>();
                    byStyle.Add(attempt.Style, list);
                }

                list.Add(attempt);
            }

            var styles = new List<StyleTotals>(byStyle.Count);
            foreach (var pair in byStyle)
            {
                var finished = new List<AttemptRecord>();
                foreach (var attempt in pair.Value)
                {
                    if (attempt.Done)
                    {
                        finished.Add(attempt);
                    }
                }

                double? mean = null;
                double? last = null;
                if (finished.Count > 0)
                {
                    var sum = 0.0;
                    foreach (var attempt in finished)
                    {
                        sum += attempt.Total01;
                    }

                    mean = sum / finished.Count;
                    last = finished[finished.Count - 1].Total01;
                }

                styles.Add(new StyleTotals(pair.Key, finished.Count, mean, last));
            }

            return new HistorySummary(all.Count, styles, all);
        }

        /// <summary>Среднее итогов count попыток, начиная с start.</summary>
        private static double MeanOf(List<AttemptRecord> finished, int start, int count)
        {
            var sum = 0.0;
            for (var i = start; i < start + count; i++)
            {
                sum += finished[i].Total01;
            }

            return sum / count;
        }
    }
}

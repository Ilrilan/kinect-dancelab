// T111f8sb3 (дробление Recommendations.cs): отбор и поиск вариантов рекомендаций вынесены
// из Recommendations.cs, код перенесён слово в слово (видимость private меняется на internal).
using System;
using System.Collections.Generic;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Отбор и поиск вариантов рекомендаций: годность варианта (нет оконченной попытки с
    /// сегодняшней местной датой, не предлагался ранее), следующая ступень танца, базовая
    /// связка стиля, первый подходящий танец каталога. Внутренняя часть Recommendations.
    /// </summary>
    internal static class RecommendationSelection
    {
        /// <summary>
        /// Добавляет вариант, если он годен: есть танец, у него нет оконченной попытки с
        /// сегодняшней местной датой и он ещё не предлагался. Числа варианта — последняя
        /// оконченная оценка (нет попыток — NaN) и число оконченных попыток.
        /// </summary>
        internal static void AddVariant(List<Recommendation> result, HashSet<string> addedSeqs,
            Dictionary<string, List<AttemptRecord>> finishedBySeq, DateTime today, DanceRef? variant,
            RecommendationReason reason)
        {
            if (variant == null || HasFinishedOn(finishedBySeq, variant.Seq, today) || !addedSeqs.Add(variant.Seq))
            {
                return;
            }

            var attempts = finishedBySeq.TryGetValue(variant.Seq, out var list) ? list.Count : 0;
            var last = attempts > 0 ? list[attempts - 1].Total01 : double.NaN;
            result.Add(new Recommendation(variant.Seq, reason, last, attempts));
        }

        /// <summary>Есть ли у танца оконченная попытка с заданной местной датой.</summary>
        internal static bool HasFinishedOn(Dictionary<string, List<AttemptRecord>> finishedBySeq, string seq,
            DateTime localDate)
        {
            if (!finishedBySeq.TryGetValue(seq, out var list))
            {
                return false;
            }

            foreach (var attempt in list)
            {
                if (attempt.T.ToLocalTime().Date == localDate)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Следующая ступень танца (правило 3): базовой связке — продвинутая связка того же
        /// стиля с тем же номером; продвинутой связке и полному танцу — полный танец того же
        /// стиля с наименьшим числом оконченных попыток, при равенстве первый по порядку
        /// каталога (сам танец следующим шагом не становится). Ступени нет — null.
        /// </summary>
        internal static DanceRef? NextStepTarget(List<DanceRef> dances, DanceRef source,
            Dictionary<string, List<AttemptRecord>> finishedBySeq)
        {
            if (!source.Advanced && !source.Full)
            {
                return FindFirst(dances, d =>
                    d.GenreCode == source.GenreCode && d.Advanced && !d.Full && d.TypeNo == source.TypeNo);
            }

            DanceRef? target = null;
            var targetCount = 0;
            foreach (var dance in dances)
            {
                if (!dance.Full || dance.GenreCode != source.GenreCode || dance.Seq == source.Seq)
                {
                    continue;
                }

                var count = finishedBySeq.TryGetValue(dance.Seq, out var list) ? list.Count : 0;
                if (target == null || count < targetCount)
                {
                    target = dance;
                    targetCount = count;
                }
            }

            return target;
        }

        /// <summary>Базовая связка стиля с заданным номером, первая по порядку каталога; нет — null.</summary>
        internal static DanceRef? BasicLink(List<DanceRef> dances, string genreCode, string typeNo)
        {
            return FindFirst(dances, d => d.GenreCode == genreCode && !d.Advanced && !d.Full && d.TypeNo == typeNo);
        }

        /// <summary>Первый танец каталога, подходящий под условие; нет — null.</summary>
        internal static DanceRef? FindFirst(List<DanceRef> dances, Func<DanceRef, bool> match)
        {
            foreach (var dance in dances)
            {
                if (match(dance))
                {
                    return dance;
                }
            }

            return null;
        }
    }
}

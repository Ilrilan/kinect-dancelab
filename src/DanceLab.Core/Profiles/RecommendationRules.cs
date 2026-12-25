// T111f8sb3 (дробление Recommendations.cs): правила рекомендаций (группировка истории,
// правила 1-5, отсечение до трёх вариантов) вынесены из Recommendations.cs, код перенесён
// слово в слово; общий mutable-состояние передаётся параметрами правил.
using System;
using System.Collections.Generic;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Правила рекомендаций раздела «Что потренировать дальше» (specs/player/history.md,
    /// раздел 4, S8): сбор оконченных попыток, правила 1-5 по порядку приоритета, отсечение
    /// до первых трёх вариантов. Сортировка вариантов внутри правил 1 и 2 (по величине
    /// прогресса и по давности) живёт в самих правилах: компаратор привязан к локальному
    /// списку кортежей правила. Внутренняя часть Recommendations.
    /// </summary>
    internal static class RecommendationRules
    {
        /// <summary>Грубых ошибок в последней попытке должно быть больше этого числа (правило 4).</summary>
        private const int ManyErrorsLimit = 5;

        /// <summary>Сколько дней назад могла быть последняя попытка правила 2 (семь дней назад и раньше).</summary>
        private const int StaleDays = 7;

        /// <summary>Сколько вариантов возвращается максимум.</summary>
        private const int MaxPicks = 3;

        /// <summary>
        /// Строит рекомендации: правила 1-5 по порядку приоритета, каждый кандидат — танец
        /// каталога. Учитываются только оконченные попытки (Done); вариант с оконченной
        /// попыткой сегодня (местная дата равна todayLocal) не предлагается; повторно тот же
        /// танец не предлагается; вариант без следующей ступени не предлагается. Итог —
        /// первые три варианта; вариантов нет — пустой список.
        /// </summary>
        internal static IReadOnlyList<Recommendation> Build(IReadOnlyList<AttemptRecord> history,
            IReadOnlyList<DanceRef> catalog, DateTime todayLocal)
        {
            // Оконченные попытки по танцам в порядке времени (Load возвращает по времени),
            // плюс коды стилей, у которых есть оконченные попытки (для правила 5).
            var finishedBySeq = new Dictionary<string, List<AttemptRecord>>(StringComparer.Ordinal);
            var stylesWithFinished = new HashSet<string>(StringComparer.Ordinal);
            if (history != null)
            {
                foreach (var attempt in history)
                {
                    if (attempt == null || !attempt.Done)
                    {
                        continue;
                    }

                    if (!finishedBySeq.TryGetValue(attempt.Seq, out var list))
                    {
                        list = new List<AttemptRecord>();
                        finishedBySeq.Add(attempt.Seq, list);
                    }

                    list.Add(attempt);
                    stylesWithFinished.Add(attempt.Style);
                }
            }

            var dances = new List<DanceRef>();
            if (catalog != null)
            {
                foreach (var dance in catalog)
                {
                    if (dance != null)
                    {
                        dances.Add(dance);
                    }
                }
            }

            var today = todayLocal.Date;
            var result = new List<Recommendation>();
            var addedSeqs = new HashSet<string>(StringComparer.Ordinal);

            CollectProgress(dances, finishedBySeq, today, result, addedSeqs);
            CollectStale(dances, finishedBySeq, today, result, addedSeqs);
            CollectNextStep(dances, finishedBySeq, today, result, addedSeqs);
            CollectManyErrors(dances, finishedBySeq, today, result, addedSeqs);
            CollectNewStyle(dances, stylesWithFinished, finishedBySeq, today, result, addedSeqs);

            if (result.Count > MaxPicks)
            {
                result.RemoveRange(MaxPicks, result.Count - MaxPicks);
            }

            return result;
        }

        /// <summary>Правило 1, Progress: две оконченные попытки и больше, последняя ниже цели и выше предыдущей.</summary>
        private static void CollectProgress(List<DanceRef> dances,
            Dictionary<string, List<AttemptRecord>> finishedBySeq, DateTime today,
            List<Recommendation> result, HashSet<string> addedSeqs)
        {
            // Правило 1, Progress: две оконченные попытки и больше, последняя ниже цели и выше
            // предыдущей; внутри правила — по величине прогресса, по убыванию.
            var progress = new List<(DanceRef Dance, double Value, int Index)>();
            for (var i = 0; i < dances.Count; i++)
            {
                if (!finishedBySeq.TryGetValue(dances[i].Seq, out var list) || list.Count < 2)
                {
                    continue;
                }

                var last = list[list.Count - 1].Total01;
                var previous = list[list.Count - 2].Total01;
                if (last < Recommendations.Mastery01 && last > previous)
                {
                    progress.Add((dances[i], last - previous, i));
                }
            }

            progress.Sort((left, right) =>
            {
                var byValue = right.Value.CompareTo(left.Value);
                return byValue != 0 ? byValue : left.Index.CompareTo(right.Index);
            });
            foreach (var item in progress)
            {
                RecommendationSelection.AddVariant(result, addedSeqs, finishedBySeq, today, item.Dance,
                    RecommendationReason.Progress);
            }
        }

        /// <summary>Правило 2, Stale: лучшая оценка ниже цели, последняя попытка семь дней назад и раньше.</summary>
        private static void CollectStale(List<DanceRef> dances,
            Dictionary<string, List<AttemptRecord>> finishedBySeq, DateTime today,
            List<Recommendation> result, HashSet<string> addedSeqs)
        {
            // Правило 2, Stale: лучшая оценка ниже цели, последняя попытка семь дней назад и
            // раньше (местная дата не позже сегодняшней минус семь); внутри правила — по
            // давности, по убыванию (самый старый первым).
            var staleBorder = today.AddDays(-StaleDays);
            var stale = new List<(DanceRef Dance, DateTime LastLocal, int Index)>();
            for (var i = 0; i < dances.Count; i++)
            {
                if (!finishedBySeq.TryGetValue(dances[i].Seq, out var list) || list.Count == 0)
                {
                    continue;
                }

                var best = list[0].Total01;
                foreach (var attempt in list)
                {
                    if (attempt.Total01 > best)
                    {
                        best = attempt.Total01;
                    }
                }

                var lastLocal = list[list.Count - 1].T.ToLocalTime().Date;
                if (best < Recommendations.Mastery01 && lastLocal <= staleBorder)
                {
                    stale.Add((dances[i], lastLocal, i));
                }
            }

            stale.Sort((left, right) =>
            {
                var byDate = left.LastLocal.CompareTo(right.LastLocal);
                return byDate != 0 ? byDate : left.Index.CompareTo(right.Index);
            });
            foreach (var item in stale)
            {
                RecommendationSelection.AddVariant(result, addedSeqs, finishedBySeq, today, item.Dance,
                    RecommendationReason.Stale);
            }
        }

        /// <summary>Правило 3, NextStep: три последние попытки не ниже цели — следующая ступень.</summary>
        private static void CollectNextStep(List<DanceRef> dances,
            Dictionary<string, List<AttemptRecord>> finishedBySeq, DateTime today,
            List<Recommendation> result, HashSet<string> addedSeqs)
        {
            // Правило 3, NextStep: три последние попытки не ниже цели — следующая ступень
            // (у базовой — продвинутая с тем же номером, у продвинутой и полного — полный танец
            // стиля); без ступени вариант не предлагается.
            foreach (var dance in dances)
            {
                if (!finishedBySeq.TryGetValue(dance.Seq, out var list) || list.Count < 3)
                {
                    continue;
                }

                var mastered = true;
                for (var i = list.Count - 3; i < list.Count; i++)
                {
                    if (list[i].Total01 < Recommendations.Mastery01)
                    {
                        mastered = false;
                        break;
                    }
                }

                if (mastered)
                {
                    RecommendationSelection.AddVariant(result, addedSeqs, finishedBySeq, today,
                        RecommendationSelection.NextStepTarget(dances, dance, finishedBySeq),
                        RecommendationReason.NextStep);
                }
            }
        }

        /// <summary>Правило 4, ManyErrors: больше пяти грубых ошибок в последней попытке продвинутой связки.</summary>
        private static void CollectManyErrors(List<DanceRef> dances,
            Dictionary<string, List<AttemptRecord>> finishedBySeq, DateTime today,
            List<Recommendation> result, HashSet<string> addedSeqs)
        {
            // Правило 4, ManyErrors: в последней попытке продвинутой связки больше пяти грубых
            // ошибок — базовая связка того же стиля с тем же номером.
            foreach (var dance in dances)
            {
                if (!dance.Advanced || dance.Full)
                {
                    continue;
                }

                if (!finishedBySeq.TryGetValue(dance.Seq, out var list) || list.Count == 0)
                {
                    continue;
                }

                if (list[list.Count - 1].Errors <= ManyErrorsLimit)
                {
                    continue;
                }

                RecommendationSelection.AddVariant(result, addedSeqs, finishedBySeq, today,
                    RecommendationSelection.BasicLink(dances, dance.GenreCode, dance.TypeNo),
                    RecommendationReason.ManyErrors);
            }
        }

        /// <summary>Правило 5, NewStyle: стиль без оконченных попыток — первая базовая связка стиля.</summary>
        private static void CollectNewStyle(List<DanceRef> dances, HashSet<string> stylesWithFinished,
            Dictionary<string, List<AttemptRecord>> finishedBySeq, DateTime today,
            List<Recommendation> result, HashSet<string> addedSeqs)
        {
            // Правило 5, NewStyle: стиль без оконченных попыток — первая по порядку каталога
            // базовая связка этого стиля (по одному стилю, порядок каталога).
            var stylesSeen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var dance in dances)
            {
                if (!stylesSeen.Add(dance.GenreCode) || stylesWithFinished.Contains(dance.GenreCode))
                {
                    continue;
                }

                var style = dance.GenreCode;
                RecommendationSelection.AddVariant(result, addedSeqs, finishedBySeq, today,
                    RecommendationSelection.FindFirst(dances, d => d.GenreCode == style && !d.Advanced && !d.Full),
                    RecommendationReason.NewStyle);
            }
        }
    }
}

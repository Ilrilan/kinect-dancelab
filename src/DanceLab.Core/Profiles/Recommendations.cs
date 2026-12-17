using System;
using System.Collections.Generic;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Танец каталога для правил рекомендаций (specs/player/trial-history.md, раздел 4). Окно
    /// строит список из RecordEntry; порядок списка — порядок каталога, по нему перебирают
    /// танцы все правила. Уровень танца — два флага: Full — полный танец, Advanced —
    /// продвинутая связка, оба false — базовая связка.
    /// </summary>
    public sealed class DanceRef
    {
        /// <summary>Идентификатор записи каталога; по нему попытки истории относятся к танцу.</summary>
        public string Seq { get; }

        /// <summary>Код стиля (LO, JB, …).</summary>
        public string GenreCode { get; }

        /// <summary>Русское название стиля.</summary>
        public string GenreName { get; }

        /// <summary>Продвинутая связка.</summary>
        public bool Advanced { get; }

        /// <summary>Полный танец.</summary>
        public bool Full { get; }

        /// <summary>Номер связки; у полного танца пустая строка.</summary>
        public string TypeNo { get; }

        /// <summary>Длительность танца, секунды.</summary>
        public double DurationSec { get; }

        /// <summary>Название, каким его показывает карточка записи.</summary>
        public string Title { get; }

        public DanceRef(string seq, string genreCode, string genreName, bool advanced, bool full,
            string typeNo, double durationSec, string title)
        {
            Seq = seq ?? "";
            GenreCode = genreCode ?? "";
            GenreName = genreName ?? "";
            Advanced = advanced;
            Full = full;
            TypeNo = typeNo ?? "";
            DurationSec = durationSec;
            Title = title ?? "";
        }
    }

    /// <summary>Причина рекомендации (раздел 4); русский текст — Recommendations.RecommendationReasonText.</summary>
    public enum RecommendationReason
    {
        Progress,
        Stale,
        NextStep,
        ManyErrors,
        NewStyle
    }

    /// <summary>Один вариант рекомендации: танец, причина и его числа (раздел 4).</summary>
    public sealed class Recommendation
    {
        /// <summary>Идентификатор предложенного танца каталога.</summary>
        public string Seq { get; }

        /// <summary>Почему танец предложен.</summary>
        public RecommendationReason Reason { get; }

        /// <summary>Последняя оконченная оценка танца, доля от 0 до 1; попыток нет — NaN.</summary>
        public double LastTotal01 { get; }

        /// <summary>Число оконченных попыток танца.</summary>
        public int Attempts { get; }

        public Recommendation(string seq, RecommendationReason reason, double lastTotal01, int attempts)
        {
            Seq = seq ?? "";
            Reason = reason;
            LastTotal01 = lastTotal01;
            Attempts = attempts;
        }
    }

    /// <summary>
    /// Правила раздела «Что потренировать дальше» (specs/player/trial-history.md, раздел 4, S8):
    /// пять правил по порядку приоритета, из их вариантов — первые три.
    /// </summary>
    public static class Recommendations
    {
        /// <summary>Цель освоения: с этой черты связка считается получившейся (S8).</summary>
        public const double Mastery01 = 0.85;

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
        public static IReadOnlyList<Recommendation> Build(IReadOnlyList<TrialAttempt> history,
            IReadOnlyList<DanceRef> catalog, DateTime todayLocal)
        {
            // Оконченные попытки по танцам в порядке времени (Load возвращает по времени),
            // плюс коды стилей, у которых есть оконченные попытки (для правила 5).
            var finishedBySeq = new Dictionary<string, List<TrialAttempt>>(StringComparer.Ordinal);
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
                        list = new List<TrialAttempt>();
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
            var staleBorder = today.AddDays(-StaleDays);
            var result = new List<Recommendation>();
            var addedSeqs = new HashSet<string>(StringComparer.Ordinal);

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
                if (last < Mastery01 && last > previous)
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
                AddVariant(result, addedSeqs, finishedBySeq, today, item.Dance, RecommendationReason.Progress);
            }

            // Правило 2, Stale: лучшая оценка ниже цели, последняя попытка семь дней назад и
            // раньше (местная дата не позже сегодняшней минус семь); внутри правила — по
            // давности, по убыванию (самый старый первым).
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
                if (best < Mastery01 && lastLocal <= staleBorder)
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
                AddVariant(result, addedSeqs, finishedBySeq, today, item.Dance, RecommendationReason.Stale);
            }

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
                    if (list[i].Total01 < Mastery01)
                    {
                        mastered = false;
                        break;
                    }
                }

                if (mastered)
                {
                    AddVariant(result, addedSeqs, finishedBySeq, today, NextStepTarget(dances, dance, finishedBySeq),
                        RecommendationReason.NextStep);
                }
            }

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

                AddVariant(result, addedSeqs, finishedBySeq, today, BasicLink(dances, dance.GenreCode, dance.TypeNo),
                    RecommendationReason.ManyErrors);
            }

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
                AddVariant(result, addedSeqs, finishedBySeq, today,
                    FindFirst(dances, d => d.GenreCode == style && !d.Advanced && !d.Full),
                    RecommendationReason.NewStyle);
            }

            if (result.Count > MaxPicks)
            {
                result.RemoveRange(MaxPicks, result.Count - MaxPicks);
            }

            return result;
        }

        /// <summary>Русский текст причины рекомендации (раздел 4); неизвестная причина — пустая строка.</summary>
        public static string RecommendationReasonText(RecommendationReason reason)
        {
            switch (reason)
            {
                case RecommendationReason.Progress:
                    return "есть прогресс, стоит закрепить";
                case RecommendationReason.Stale:
                    return "давно не танцевали, оценка была низкой";
                case RecommendationReason.NextStep:
                    return "связка получилась, попробуйте следующую ступень";
                case RecommendationReason.ManyErrors:
                    return "много грубых ошибок, начните с базы";
                case RecommendationReason.NewStyle:
                    return "стиль ещё не пробовали";
                default:
                    return "";
            }
        }

        /// <summary>
        /// Добавляет вариант, если он годен: есть танец, у него нет оконченной попытки с
        /// сегодняшней местной датой и он ещё не предлагался. Числа варианта — последняя
        /// оконченная оценка (нет попыток — NaN) и число оконченных попыток.
        /// </summary>
        private static void AddVariant(List<Recommendation> result, HashSet<string> addedSeqs,
            Dictionary<string, List<TrialAttempt>> finishedBySeq, DateTime today, DanceRef? variant,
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
        private static bool HasFinishedOn(Dictionary<string, List<TrialAttempt>> finishedBySeq, string seq,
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
        private static DanceRef? NextStepTarget(List<DanceRef> dances, DanceRef source,
            Dictionary<string, List<TrialAttempt>> finishedBySeq)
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
        private static DanceRef? BasicLink(List<DanceRef> dances, string genreCode, string typeNo)
        {
            return FindFirst(dances, d => d.GenreCode == genreCode && !d.Advanced && !d.Full && d.TypeNo == typeNo);
        }

        /// <summary>Первый танец каталога, подходящий под условие; нет — null.</summary>
        private static DanceRef? FindFirst(List<DanceRef> dances, Func<DanceRef, bool> match)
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

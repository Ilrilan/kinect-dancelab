using System;
using System.Collections.Generic;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Поиск строки истории по идентификатору записи каталога: гейт предложения показа
    /// (specs/player/trial-dance-flow.md, S106) при выборе, что танцевать дальше. Вынесено из
    /// TrialHistory (T111f8sa6), код перенесён без изменений; публичная поверхность
    /// TrialHistory прежняя.
    /// </summary>
    internal static class TrialSeqLookup
    {
        /// <summary>
        /// Есть ли в истории строка с этим seq — попытка или показ (specs/player/trial-dance-flow.md,
        /// S106: предложение показа открывается, пока в истории нет ни одной строки с этим seq).
        /// Порядок строк не важен; seq пустой или attempts null — false.
        /// </summary>
        public static bool HasRowWithSeq(IEnumerable<TrialAttempt> attempts, string seq)
        {
            var wanted = seq ?? "";
            if (attempts != null)
            {
                foreach (var attempt in attempts)
                {
                    if (attempt != null && string.Equals(attempt.Seq, wanted, StringComparison.Ordinal))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}

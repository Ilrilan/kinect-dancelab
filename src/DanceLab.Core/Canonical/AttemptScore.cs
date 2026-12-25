using System;
using System.Collections.Generic;

namespace DanceLab.Core.Canonical
{
    /// <summary>Снимок оценки на момент Update (player/trial S5).</summary>
    public sealed class AttemptScore
    {
        public AttemptScore(double running01, double total01, int errors, double coverage, double shiftSec, double motionShare = 0)
        {
            Running01 = running01;
            Total01 = total01;
            Errors = errors;
            Coverage = coverage;
            ShiftSec = shiftSec;
            MotionShare = motionShare;
        }

        /// <summary>Бегущий процент совпадения за последние RunningWindow секунд, от 0 до 1.</summary>
        public double Running01 { get; }

        /// <summary>Накопленный итог с начала трека, от 0 до 1.</summary>
        public double Total01 { get; }

        /// <summary>Счётчик грубых ошибок-эпизодов (trial S5; T14/P0.3): одна непрерывная серия кадров со средним отклонением выше ErrorThreshold при покрытии не ниже MinCoverageBones считается одной ошибкой.</summary>
        public int Errors { get; }

        /// <summary>Покрытие последнего сравнения: доля костей, участвовавших в сравнении.</summary>
        public double Coverage { get; }

        /// <summary>Применённый временной сдвиг пользователя, секунды: эталон сэмплируется на tSec − ShiftSec.</summary>
        public double ShiftSec { get; }

        /// <summary>Доля покрытых кадров попытки, в которых эталон двигался (player/trial-scoring-motion), от 0 до 1.</summary>
        public double MotionShare { get; }
    }
}

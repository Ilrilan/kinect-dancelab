using System.Collections.Generic;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Накопление показателей оценки по кадрам (player/trial S5, T14/P0.3, T14/P0.4): бегущее окно баллов
    /// за последние RunningWindow секунд, накопленный итог с начала трека, доля покрытых кадров, в которых
    /// эталон двигался, и счётчик грубых ошибок с дебаунсом. Вынесено из AttemptScorer (задача T111f8sg2),
    /// код перенесён слово в слово; тип новый, объявлен internal.
    /// </summary>
    internal sealed class AttemptScoreAccumulator
    {
        private readonly ScoringParams p;
        private readonly List<(double T, double Score)> history = new List<(double, double)>();

        private double totalSum;
        private int totalN;
        private int motionFrames;
        private int errors;
        private bool errorEpisode;

        public AttemptScoreAccumulator(ScoringParams parameters)
        {
            p = parameters;
        }

        /// <summary>Добавляет балл покрытого кадра: в бегущее окно и в итог; кадры с движущимся эталоном считаются отдельно.</summary>
        public void Add(double tSec, double frameScore, bool referenceMoves)
        {
            history.Add((tSec, frameScore));
            totalSum += frameScore;
            totalN++;
            if (referenceMoves)
            {
                motionFrames++;
            }

            while (history.Count > 0 && history[0].T < tSec - p.RunningWindow)
            {
                history.RemoveAt(0);
            }
        }

        /// <summary>Дебаунс грубых ошибок (T14/P0.3): +1 только на переходе в эпизод выше порога; эпизод закрывается кадром ниже порога или провалом покрытия.</summary>
        public void CountError(bool aboveThreshold)
        {
            if (aboveThreshold)
            {
                if (!errorEpisode)
                {
                    errors++;
                    errorEpisode = true;
                }
            }
            else
            {
                errorEpisode = false;
            }
        }

        /// <summary>Бегущий процент за последние RunningWindow секунд, от 0 до 1; без кадров — 0.</summary>
        public double RunningMean()
        {
            var running = 0.0;
            foreach (var entry in history)
            {
                running += entry.Score;
            }

            return history.Count > 0 ? running / history.Count : 0.0;
        }

        /// <summary>Накопленный итог с начала трека, от 0 до 1; без кадров — 0.</summary>
        public double TotalMean() => totalN > 0 ? totalSum / totalN : 0.0;

        /// <summary>Доля покрытых кадров попытки, в которых эталон двигался (player/trial-scoring-motion); без кадров — 0.</summary>
        public double MotionRatio() => totalN > 0 ? motionFrames / (double)totalN : 0.0;

        /// <summary>Счётчик грубых ошибок-эпизодов (trial S5; T14/P0.3).</summary>
        public int Errors => errors;
    }
}

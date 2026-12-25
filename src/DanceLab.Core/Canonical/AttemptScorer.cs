using System;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Помоментная оценка пользователя против эталонной дорожки (player/trial S4-S9). Состояние на одного
    /// человека, Update вызывается по порядку времени по часам видео. Лучший сдвиг ищется на каждом шаге
    /// по сетке в окне ±ShiftWindow; применённый сдвиг следует за лучшим не быстрее ShiftRate. Мёртвая зона
    /// и насыщение переводят среднее отклонение в оценку от 0 до 1; грубые ошибки считаются по среднему
    /// без мёртвой зоны. Кадры, где в сравнении меньше MinCoverageBones костей (в том числе покрытие 0),
    /// считаются непокрытыми: ошибок не дают и в оценку не попадают. Ошибки дебаунсятся (T14/P0.3):
    /// +1 только при переходе в эпизод выше порога, эпизод закрывается падением среднего ниже ErrorThreshold
    /// или провалом покрытия.
    /// Доля движения (player/trial-scoring-motion): балл кадра умножается на 1 − MotionWeight +
    /// MotionWeight · m (по умолчанию MotionWeight 1 — умножается на долю m). Скорость кадра —
    /// средняя по костям угловая скорость в радианах в секунду, у игрока и эталона одинаково: направления
    /// костей сглаживаются скользящим средним пяти кадров (нормировка после усреднения), скорость — угол
    /// между сглаженными направлениями текущего и предыдущего кадров по их реальному времени; при кадрах
    /// реже 15 в секунду или разрыве больше 0,2 секунды — по последним двум кадрам без сглаживания. Кадры
    /// эталона сэмплируются из трека (CanonicalTrack.Sample(t − shift)) в моменты времени последних пяти
    /// кадров игрока, поэтому задержки между скоростями нет (правка 18.12.2026 по разбору первого контура
    /// T109w). Эталон движется (скорость больше MotionMinRadPerSec): m = min(1; v_игрока / v_эталона);
    /// эталон неподвижен: m = 1 при действующем кредите удержания, иначе 0. Кредит ставится в кадре, где
    /// эталон движется, а скорость игрока не меньше эталонной, делённой на MotionHalfDivisor; держится всё
    /// время, пока эталон неподвижен, без ограничения времени (предел в две секунды отбирал баллы у
    /// точного игрока на длинных удержаниях — правка 18.12.2026 T109w); сбрасывается с началом нового
    /// движения эталона (пересчитывается в каждом движущемся кадре) и при сбросе скорера (состояние
    /// на экземпляре).
    /// </summary>
    public sealed class AttemptScorer
    {
        /// <summary>Число шагов сетки поиска сдвига (шаг окна 0.05 с при ShiftWindow 0.35).</summary>
        private const int ShiftSteps = 14;

        private readonly CanonicalTrack reference;
        private readonly ScoringParams p;
        private readonly AttemptScoreAccumulator accumulator;

        /// <summary>Скорость игрока: окно последних кадров и сглаженные направления (player/trial-scoring-motion).</summary>
        private readonly SpeedTrack userSpeeds = new SpeedTrack();

        /// <summary>Скорость эталона: то же окно и то же сглаживание, что у игрока, кадры с применённым сдвигом.</summary>
        private readonly SpeedTrack refSpeeds = new SpeedTrack();

        private double shift;
        private bool holdCredit;
        private double lastT = double.NaN;

        public AttemptScorer(CanonicalTrack reference, ScoringParams? parameters = null)
        {
            this.reference = reference ?? throw new ArgumentNullException(nameof(reference));
            p = parameters ?? new ScoringParams();
            accumulator = new AttemptScoreAccumulator(p);
        }

        public AttemptScore Update(double tSec, CanonicalFrame user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            var dt = double.IsNaN(lastT) || tSec <= lastT || (tSec - lastT) > 0.5 ? 0 : tSec - lastT;
            lastT = tSec;

            // поиск лучшего сдвига в окне (trial S7): минимум среднего отклонения по сетке;
            // при равенстве остаётся текущий сдвиг, чтобы не дрейфовал на статичной позе
            var best = shift;
            var bestMean = AttemptComparer.Compare(reference.Sample(tSec - shift), user).MeanDeviationRad;
            for (var k = 0; k <= ShiftSteps; k++)
            {
                var candidate = -p.ShiftWindow + ((2.0 * p.ShiftWindow * k) / ShiftSteps);
                var mean = AttemptComparer.Compare(reference.Sample(tSec - candidate), user).MeanDeviationRad;
                if (mean < bestMean - 1e-12)
                {
                    bestMean = mean;
                    best = candidate;
                }
            }

            if (dt > 0)
            {
                var maxStep = p.ShiftRate * dt;
                if (best > shift + maxStep)
                {
                    best = shift + maxStep;
                }

                if (best < shift - maxStep)
                {
                    best = shift - maxStep;
                }
            }

            shift = best;

            // скорость игрока и эталона по одному окну и одному сглаживанию (player/trial-scoring-motion,
            // правка 18.12.2026 T109w): кадры эталона сэмплируются в моменты времени последних пяти кадров
            // игрока с применённым сдвигом, поэтому оценки скоростей синхронны по времени
            var userSpeed = userSpeeds.Update(tSec, user.Bones, user.BoneValid);
            var refFrame = reference.Sample(tSec - shift);
            var refSpeed = refSpeeds.Update(tSec, refFrame.Bones, refFrame.BoneValid);
            var comparison = AttemptComparer.Compare(refFrame, user);
            var score = AttemptFrameScore.FromDeviation(p, comparison.MeanDeviationRad);

            // доля движения кадра (player/trial-scoring-motion): за эталонным движением — по отношению
            // скоростей, за неподвижный эталон — только кредит удержания после совпадающего движения
            var referenceMoves = refSpeed > p.MotionMinRadPerSec;
            double motion;
            if (referenceMoves)
            {
                // начало нового движения эталона сбрасывает прежний кредит; в движущемся кадре кредит
                // ставится заново, если игрок двигается вместе с эталоном
                holdCredit = userSpeed >= refSpeed / p.MotionHalfDivisor;
                motion = Math.Min(1.0, userSpeed / refSpeed);
            }
            else
            {
                // кредит держится всё время, пока эталон неподвижен, без ограничения времени
                motion = holdCredit ? 1.0 : 0.0;
            }

            // балл кадра: балл формы, умноженный на 1 − MotionWeight + MotionWeight · m
            // (player/trial-scoring-motion): при MotionWeight 1 это доля движения, при 0 —
            // балл формы без доли (так --scan-still печатает оба числа одним скорером)
            var frameScore = AttemptFrameScore.ApplyMotion(p, score, motion);

            // порог покрытия (T14/P0.4): костей в сравнении меньше минимума — кадр непокрытый,
            // как при Coverage 0: без оценки и без ошибок; Coverage наружу отдаётся фактический
            var comparedBones = (int)Math.Round(comparison.Coverage * CanonicalFrame.BoneCount);
            var covered = comparedBones >= p.MinCoverageBones;
            if (covered)
            {
                accumulator.Add(tSec, frameScore, referenceMoves);
            }

            // дебаунс ошибок (T14/P0.3): +1 только на переходе в эпизод выше порога;
            // эпизод закрывается падением среднего ниже ErrorThreshold или провалом покрытия
            accumulator.CountError(comparison.MeanDeviationRad > p.ErrorThreshold && covered);

            return new AttemptScore(
                accumulator.RunningMean(),
                accumulator.TotalMean(),
                accumulator.Errors,
                comparison.Coverage,
                shift,
                accumulator.MotionRatio());
        }
    }
}

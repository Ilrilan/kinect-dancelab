using System;
using System.Collections.Generic;

namespace DanceLab.Core.Canonical
{
    /// <summary>Пробные пороги оценки (player/trial S5, S7; значения из брифа до натанцовки, меняются реестром оценок).</summary>
    public sealed class TrialParams
    {
        /// <summary>Мёртвая зона среднего отклонения, радиан: меньше — оценка максимальная.</summary>
        public double DeadZone { get; set; } = 0.35;

        /// <summary>Насыщение, радиан: среднее отклонение от него и больше даёт нулевую оценку.</summary>
        public double Saturation { get; set; } = 1.0;

        /// <summary>Порог грубой ошибки по среднему отклонению (без мёртвой зоны), радиан.</summary>
        public double ErrorThreshold { get; set; } = 0.8;

        /// <summary>Полуширина окна поиска временного сдвига, секунды.</summary>
        public double ShiftWindow { get; set; } = 0.35;

        /// <summary>Максимальная скорость изменения применённого сдвига, секунды за секунду.</summary>
        public double ShiftRate { get; set; } = 0.1;

        /// <summary>Окно бегущего процента, секунды.</summary>
        public double RunningWindow { get; set; } = 3.0;

        /// <summary>Минимальное число костей в сравнении для оценки и счётчика ошибок (T14/P0.4): ниже кадр непокрыт, как при Coverage 0.</summary>
        public int MinCoverageBones { get; set; } = 4;

        /// <summary>Эталон движется: средняя по костям угловая скорость больше (player/trial-scoring-motion; на глаз).</summary>
        public double MotionMinRadPerSec { get; set; } = 0.15;

        /// <summary>Игрок двигался вместе с эталоном, если его скорость не меньше эталонной, делённой на это (на глаз).</summary>
        public double MotionHalfDivisor { get; set; } = 2.0;

        /// <summary>Вес доли движения в балле кадра (player/trial-scoring-motion): 1 — доля движения
        /// применяется; 0 — балл кадра равен баллу формы без доли (измерение --scan-still и отладка, T109x2).</summary>
        public double MotionWeight { get; set; } = 1.0;

        /// <summary>Гейт покрытия (T14/P0.4): валидных костей в сравнении не меньше MinCoverageBones.</summary>
        public bool CoverageOk(TrialComparison comparison) =>
            (int)Math.Round(comparison.Coverage * CanonicalFrame.BoneCount) >= MinCoverageBones;

        /// <summary>Кривая мёртвой зоны/насыщения скорера (TrialParams) на одном среднем отклонении:
        /// 1 - clamp((clamp(mean, 0, Saturation) - DeadZone) / (Saturation - DeadZone), 0, 1) (S22).</summary>
        public double PoseScore01(double meanDevRad)
        {
            var dead = DeadZone;
            var sat = Saturation;
            var span = Math.Max(sat - dead, 1e-9);
            var clamped = Math.Max(0.0, Math.Min(meanDevRad, sat));
            var x = Math.Max(0.0, Math.Min((clamped - dead) / span, 1.0));
            return 1.0 - x;
        }
    }

    /// <summary>Снимок оценки на момент Update (player/trial S5).</summary>
    public sealed class TrialScore
    {
        public TrialScore(double running01, double total01, int errors, double coverage, double shiftSec, double motionShare = 0)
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
    public sealed class TrialScorer
    {
        /// <summary>Число шагов сетки поиска сдвига (шаг окна 0.05 с при ShiftWindow 0.35).</summary>
        private const int ShiftSteps = 14;

        /// <summary>Число кадров скользящего среднего направлений костей игрока и эталона (player/trial-scoring-motion).</summary>
        private const int SmoothFrames = 5;

        /// <summary>Кадры реже этой частоты: сглаживание не применяется, скорость по последним двум кадрам.</summary>
        private const double MinSmoothFps = 15.0;

        /// <summary>Разрыв кадров больше этого, секунды: скорость по последним двум кадрам без сглаживания.</summary>
        private const double MaxSmoothGapSec = 0.2;

        private readonly CanonicalTrack reference;
        private readonly TrialParams p;
        private readonly List<(double T, double Score)> history = new List<(double, double)>();

        /// <summary>Скорость игрока: окно последних кадров и сглаженные направления (player/trial-scoring-motion).</summary>
        private readonly SpeedTrack userSpeeds = new SpeedTrack();

        /// <summary>Скорость эталона: то же окно и то же сглаживание, что у игрока, кадры с применённым сдвигом.</summary>
        private readonly SpeedTrack refSpeeds = new SpeedTrack();

        private double shift;
        private double totalSum;
        private int totalN;
        private int motionFrames;
        private bool holdCredit;
        private int errors;
        private bool errorEpisode;
        private double lastT = double.NaN;

        public TrialScorer(CanonicalTrack reference, TrialParams? parameters = null)
        {
            this.reference = reference ?? throw new ArgumentNullException(nameof(reference));
            p = parameters ?? new TrialParams();
        }

        public TrialScore Update(double tSec, CanonicalFrame user)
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
            var bestMean = TrialComparer.Compare(reference.Sample(tSec - shift), user).MeanDeviationRad;
            for (var k = 0; k <= ShiftSteps; k++)
            {
                var candidate = -p.ShiftWindow + ((2.0 * p.ShiftWindow * k) / ShiftSteps);
                var mean = TrialComparer.Compare(reference.Sample(tSec - candidate), user).MeanDeviationRad;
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
            var comparison = TrialComparer.Compare(refFrame, user);
            var effective = Math.Max(0, Math.Min(comparison.MeanDeviationRad, p.Saturation) - p.DeadZone);
            var span = Math.Max(p.Saturation - p.DeadZone, 1e-9);
            var score = 1.0 - (effective / span);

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
            var frameScore = score * (1.0 - p.MotionWeight + (p.MotionWeight * motion));

            // порог покрытия (T14/P0.4): костей в сравнении меньше минимума — кадр непокрытый,
            // как при Coverage 0: без оценки и без ошибок; Coverage наружу отдаётся фактический
            var comparedBones = (int)Math.Round(comparison.Coverage * CanonicalFrame.BoneCount);
            var covered = comparedBones >= p.MinCoverageBones;
            if (covered)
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

            // дебаунс ошибок (T14/P0.3): +1 только на переходе в эпизод выше порога;
            // эпизод закрывается падением среднего ниже ErrorThreshold или провалом покрытия
            if (comparison.MeanDeviationRad > p.ErrorThreshold && covered)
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

            var running = 0.0;
            foreach (var entry in history)
            {
                running += entry.Score;
            }

            return new TrialScore(
                history.Count > 0 ? running / history.Count : 0.0,
                totalN > 0 ? totalSum / totalN : 0.0,
                errors,
                comparison.Coverage,
                shift,
                totalN > 0 ? motionFrames / (double)totalN : 0.0);
        }

        /// <summary>
        /// Окно последних SmoothFrames кадров одного источника — игрока или эталона (player/trial-scoring-motion):
        /// направления костей сглаживаются скользящим средним с нормировкой после усреднения, скорость — угол
        /// между сглаженными направлениями текущего и предыдущего кадров, делённый на реальный интервал между
        /// ними; при кадрах реже MinSmoothFps в секунду или разрыве больше MaxSmoothGapSec скорость считается
        /// по последним двум кадрам без сглаживания. У игрока и эталона окно и сглаживание одинаковые, кадры
        /// эталона сэмплируются в моменты кадров игрока — задержки между скоростями нет.
        /// </summary>
        private sealed class SpeedTrack
        {
            private readonly List<(double T, double[] Bones, bool[] Valid)> frames =
                new List<(double, double[], bool[])>();

            private double[]? smoothBones;
            private bool[]? smoothValid;
            private double smoothT = double.NaN;

            /// <summary>Добавляет кадр источника в окно и возвращает скорость поворота направлений, радиан в секунду.</summary>
            public double Update(double tSec, double[] bones, bool[] valid)
            {
                frames.Add((tSec, (double[])bones.Clone(), (bool[])valid.Clone()));
                if (frames.Count > SmoothFrames)
                {
                    frames.RemoveAt(0);
                }

                var smoothed = new double[CanonicalFrame.BoneCount * 3];
                var smoothedValid = new bool[CanonicalFrame.BoneCount];
                for (var i = 0; i < CanonicalFrame.BoneCount; i++)
                {
                    double sx = 0, sy = 0, sz = 0;
                    var any = false;
                    foreach (var frame in frames)
                    {
                        if (!frame.Valid[i])
                        {
                            continue;
                        }

                        sx += frame.Bones[i * 3];
                        sy += frame.Bones[(i * 3) + 1];
                        sz += frame.Bones[(i * 3) + 2];
                        any = true;
                    }

                    if (!any)
                    {
                        continue;
                    }

                    var n = new Vec3(sx, sy, sz).Normalized();
                    if (n.Length < 1e-9)
                    {
                        continue;
                    }

                    smoothed[i * 3] = n.X;
                    smoothed[(i * 3) + 1] = n.Y;
                    smoothed[(i * 3) + 2] = n.Z;
                    smoothedValid[i] = true;
                }

                var speed = 0.0;
                if (!double.IsNaN(smoothT))
                {
                    var gap = tSec - smoothT;
                    if (gap > 0)
                    {
                        if (gap > MaxSmoothGapSec || WindowFpsBelowMin())
                        {
                            speed = PairSpeed(
                                frames[frames.Count - 2].Bones, frames[frames.Count - 2].Valid,
                                frames[frames.Count - 1].Bones, frames[frames.Count - 1].Valid,
                                gap);
                        }
                        else
                        {
                            speed = PairSpeed(smoothBones!, smoothValid!, smoothed, smoothedValid, gap);
                        }
                    }
                }

                smoothBones = smoothed;
                smoothValid = smoothedValid;
                smoothT = tSec;
                return speed;
            }

            /// <summary>Кадры в окне сглаживания идут реже MinSmoothFps в секунду.</summary>
            private bool WindowFpsBelowMin()
            {
                if (frames.Count < 2)
                {
                    return false;
                }

                var span = frames[frames.Count - 1].T - frames[0].T;
                return span > 0 && (frames.Count - 1) / span < MinSmoothFps;
            }
        }

        /// <summary>Средняя по костям, валидным в обоих кадрах, скорость поворота направлений, радиан в секунду.</summary>
        private static double PairSpeed(double[] a, bool[] aValid, double[] b, bool[] bValid, double gap)
        {
            var sum = 0.0;
            var bones = 0;
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                if (!aValid[i] || !bValid[i])
                {
                    continue;
                }

                sum += Vec3.Angle(BoneVec(a, i), BoneVec(b, i)) / gap;
                bones++;
            }

            return bones > 0 ? sum / bones : 0.0;
        }

        private static Vec3 BoneVec(double[] bones, int i) =>
            new Vec3(bones[i * 3], bones[(i * 3) + 1], bones[(i * 3) + 2]);
    }
}

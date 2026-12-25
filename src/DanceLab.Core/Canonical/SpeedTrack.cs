using System;
using System.Collections.Generic;

namespace DanceLab.Core.Canonical
{
    // Вынесено из AttemptScorer.cs (задача T111f8sg2): код перенесён слово в слово, тип стал internal.
    /// <summary>
    /// Окно последних SmoothFrames кадров одного источника — игрока или эталона (player/trial-scoring-motion):
    /// направления костей сглаживаются скользящим средним с нормировкой после усреднения, скорость — угол
    /// между сглаженными направлениями текущего и предыдущего кадров, делённый на реальный интервал между
    /// ними; при кадрах реже MinSmoothFps в секунду или разрыве больше MaxSmoothGapSec скорость считается
    /// по последним двум кадрам без сглаживания. У игрока и эталона окно и сглаживание одинаковые, кадры
    /// эталона сэмплируются в моменты кадров игрока — задержки между скоростями нет.
    /// </summary>
    internal sealed class SpeedTrack
    {
        /// <summary>Число кадров скользящего среднего направлений костей игрока и эталона (player/trial-scoring-motion).</summary>
        private const int SmoothFrames = 5;

        /// <summary>Кадры реже этой частоты: сглаживание не применяется, скорость по последним двум кадрам.</summary>
        private const double MinSmoothFps = 15.0;

        /// <summary>Разрыв кадров больше этого, секунды: скорость по последним двум кадрам без сглаживания.</summary>
        private const double MaxSmoothGapSec = 0.2;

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

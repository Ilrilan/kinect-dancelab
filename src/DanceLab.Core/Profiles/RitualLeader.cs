using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Призрак-руководитель ритуала «Три счёта» (specs/player/trial-pre-game.md, S59, T72):
    /// синтетические кадры из трёх ключевых поз (стойка 8°, «в стороны» 90°, «вверх» 150°),
    /// между ключами плавный переход через x·x·(3 − 2·x); счёты с подписями даёт StepAt.
    /// Направление взгляда π (headingRad): призрак стоит лицом к зрителю.
    /// </summary>
    public static class RitualLeader
    {
        /// <summary>Длительность руководства до возврата в стойку, секунды.</summary>
        public const double DurationSec = 4.7;

        private const double StanceDeg = 8.0;
        private const double OutDeg = 90.0;
        private const double UpDeg = 150.0;

        private const double RootHeightM = 0.98;

        /// <summary>Кадр руководителя в момент tSec: восемь валидных единичных костей в системе торса.</summary>
        public static CanonicalFrame PoseAt(double tSec)
        {
            var e = AngleRad(tSec);
            var sin = Math.Sin(e);
            var cos = Math.Cos(e);

            var bones = new List<double>(CanonicalFrame.BoneCount * 3);

            // Плечо и предплечье каждой стороны ведут одно направление.
            bones.Add(sin);
            bones.Add(-cos);
            bones.Add(0.0);
            bones.Add(-sin);
            bones.Add(-cos);
            bones.Add(0.0);
            bones.Add(sin);
            bones.Add(-cos);
            bones.Add(0.0);
            bones.Add(-sin);
            bones.Add(-cos);
            bones.Add(0.0);

            // Ноги стоят чуть врозь; направления нормализуются до единичной длины.
            AddNormalized(bones, 0.06, -0.998, 0.0);
            AddNormalized(bones, -0.06, -0.998, 0.0);
            AddNormalized(bones, 0.02, -1.0, 0.0);
            AddNormalized(bones, -0.02, -1.0, 0.0);

            var valid = new bool[CanonicalFrame.BoneCount];
            for (var i = 0; i < valid.Length; i++)
            {
                valid[i] = true;
            }

            // взгляд π: призрак лицом к зрителю
            return new CanonicalFrame(tSec, bones.ToArray(), valid, 0.0, 0.0, 0.0, 0.0, 0.0, RootHeightM, Math.PI);
        }

        /// <summary>Номер счёта и подпись для крупной цифры: 1 «в стороны», 2 «вверх», 3 «вниз», иначе 0 и пусто.</summary>
        public static (int Count, string Caption) StepAt(double tSec)
        {
            if (tSec >= 1.0 && tSec < 2.6)
            {
                return (1, "в стороны");
            }

            if (tSec >= 2.6 && tSec < 4.2)
            {
                return (2, "вверх");
            }

            if (tSec >= 4.2 && tSec < DurationSec)
            {
                return (3, "вниз");
            }

            return (0, string.Empty);
        }

        /// <summary>Угол поднятия рук руководителя в градусах (от вертикали вниз); нужен RitualDemo для задержки.</summary>
        internal static double ElevationDegAt(double tSec)
        {
            return AngleDeg(tSec);
        }

        /// <summary>Расписание ключей: стойка, подъёмы 1.0..1.4 и 2.6..3.0, опускание 4.2..4.7.</summary>
        private static double AngleDeg(double tSec)
        {
            if (tSec < 1.0)
            {
                return StanceDeg;
            }

            if (tSec < 1.4)
            {
                return Smooth(StanceDeg, OutDeg, (tSec - 1.0) / 0.4);
            }

            if (tSec < 2.6)
            {
                return OutDeg;
            }

            if (tSec < 3.0)
            {
                return Smooth(OutDeg, UpDeg, (tSec - 2.6) / 0.4);
            }

            if (tSec < 4.2)
            {
                return UpDeg;
            }

            if (tSec < DurationSec)
            {
                return Smooth(UpDeg, StanceDeg, (tSec - 4.2) / 0.5);
            }

            return StanceDeg;
        }

        private static double AngleRad(double tSec)
        {
            return AngleDeg(tSec) * Math.PI / 180.0;
        }

        /// <summary>Доля x переходит из from в to через x·x·(3 − 2·x).</summary>
        private static double Smooth(double from, double to, double x)
        {
            var s = (x * x) * (3.0 - (2.0 * x));
            return from + ((to - from) * s);
        }

        private static void AddNormalized(List<double> bones, double x, double y, double z)
        {
            var length = Math.Sqrt((x * x) + (y * y) + (z * z));
            bones.Add(x / length);
            bones.Add(y / length);
            bones.Add(z / length);
        }
    }
}

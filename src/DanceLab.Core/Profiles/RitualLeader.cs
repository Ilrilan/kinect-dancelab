using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Settings;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Призрак-руководитель ритуала «Три счёта» (specs/player/trial-pre-game.md, S59, T72):
    /// синтетические кадры из трёх ключевых поз (стойка 8°, «в стороны» 90°, «вверх» 150°),
    /// между ключами плавный переход через x·x·(3 − 2·x); счёты с подписями даёт StepAt.
    /// Темп привязан к правилу удержаний: каждая поза держится LeaderHoldSec (holdSec + 0.5),
    /// игрок удерживает счёт столько же, сколько руководитель. Время строится от переданного
    /// удержания (настройка игры, specs/player/trial-settings.md); константы стойки, углов и
    /// переходов остались константами. Направление взгляда π (headingRad): призрак стоит лицом к зрителю.
    /// </summary>
    public sealed class RitualLeader
    {
        /// <summary>Удержание каждой ключевой позы руководителя, секунды: переданное удержание
        /// (умолчание настроек) плюс 0.5 c на переход (3.0 c при умолчании 2.5).</summary>
        public double LeaderHoldSec { get; }

        /// <summary>Конец стартовой стойки и начало подъёма «в стороны», секунды.</summary>
        public const double StanceEndSec = 1.0;

        /// <summary>Конец подъёма «в стороны» (1.4 c); от него отсчитывается удержание «в стороны».</summary>
        public const double LiftOutEndSec = 1.4;

        /// <summary>Конец удержания «в стороны» и начало перехода к «вверх» (0.4 c).</summary>
        public double OutHoldEndSec { get; }

        /// <summary>Конец перехода к «вверх»; от него отсчитывается удержание «вверх».</summary>
        public double LiftUpEndSec { get; }

        /// <summary>Конец удержания «вверх» и начало опускания (0.5 c).</summary>
        public double UpHoldEndSec { get; }

        /// <summary>Конец опускания; дальше стойка держится до DurationSec.</summary>
        public double LowerEndSec { get; }

        /// <summary>Длительность руководства до возврата в стойку, секунды
        /// (1.4 + LeaderHoldSec + 0.4 + LeaderHoldSec + 0.5 + LeaderHoldSec; 11.3 при умолчании 2.5).</summary>
        public double DurationSec { get; }

        private const double StanceDeg = 8.0;
        private const double OutDeg = 90.0;
        private const double UpDeg = 150.0;

        private const double RootHeightM = 0.98;

        /// <summary>Руководитель в темпе переданного удержания, секунды.</summary>
        public RitualLeader(double holdSec)
        {
            LeaderHoldSec = holdSec + 0.5;
            OutHoldEndSec = LiftOutEndSec + LeaderHoldSec;
            LiftUpEndSec = OutHoldEndSec + 0.4;
            UpHoldEndSec = LiftUpEndSec + LeaderHoldSec;
            LowerEndSec = UpHoldEndSec + 0.5;
            DurationSec = LiftOutEndSec + LeaderHoldSec + 0.4 + LeaderHoldSec + 0.5 + LeaderHoldSec;
        }

        /// <summary>Кадр руководителя в момент tSec: восемь валидных единичных костей в системе торса.</summary>
        public CanonicalFrame PoseAt(double tSec)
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

        /// <summary>Номер счёта и подпись для крупной цифры: 1 «в стороны» от подъёма до перехода
        /// к «вверх», 2 «вверх» до начала опускания, 3 «вниз» до DurationSec, иначе 0 и пусто.</summary>
        public (int Count, string Caption) StepAt(double tSec)
        {
            if (tSec >= StanceEndSec && tSec < OutHoldEndSec)
            {
                return (1, "в стороны");
            }

            if (tSec >= OutHoldEndSec && tSec < UpHoldEndSec)
            {
                return (2, "вверх");
            }

            if (tSec >= UpHoldEndSec && tSec < DurationSec)
            {
                return (3, "вниз");
            }

            return (0, string.Empty);
        }

        /// <summary>Угол поднятия рук руководителя в градусах (от вертикали вниз); нужен RitualDemo для задержки.</summary>
        internal double ElevationDegAt(double tSec)
        {
            return AngleDeg(tSec);
        }

        /// <summary>Расписание ключей по правилу удержаний: стойка до StanceEndSec, подъём до 1.4,
        /// «в стороны» LeaderHoldSec, переход к «вверх» 0.4, «вверх» LeaderHoldSec, опускание 0.5,
        /// затем стойка ещё LeaderHoldSec (до DurationSec).</summary>
        private double AngleDeg(double tSec)
        {
            if (tSec < StanceEndSec)
            {
                return StanceDeg;
            }

            if (tSec < LiftOutEndSec)
            {
                return Smooth(StanceDeg, OutDeg, (tSec - StanceEndSec) / (LiftOutEndSec - StanceEndSec));
            }

            if (tSec < OutHoldEndSec)
            {
                return OutDeg;
            }

            if (tSec < LiftUpEndSec)
            {
                return Smooth(OutDeg, UpDeg, (tSec - OutHoldEndSec) / (LiftUpEndSec - OutHoldEndSec));
            }

            if (tSec < UpHoldEndSec)
            {
                return UpDeg;
            }

            if (tSec < LowerEndSec)
            {
                return Smooth(UpDeg, StanceDeg, (tSec - UpHoldEndSec) / (LowerEndSec - UpHoldEndSec));
            }

            return StanceDeg;
        }

        private double AngleRad(double tSec)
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

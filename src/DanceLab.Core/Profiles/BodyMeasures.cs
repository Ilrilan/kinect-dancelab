using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Мерки тела одного замера (specs/player/trial-pre-game.md, S60-S62, T67).
    /// Неизменяемый результат измерения позы: расстояния в метрах, угол поднятия рук в градусах.
    /// </summary>
    public sealed class BodyMeasures
    {
        /// <summary>Сустав головы лежит ниже макушки, метры (S134: замер владельца 20.12.2026 —
        /// рост 183-184 см считался в 170-171 при поле, завышенном на 6 см).</summary>
        public const double HeadTopM = 0.18;

        /// <summary>Рост: Y головы − пол + HeadTopM.</summary>
        public double HeightM { get; }

        /// <summary>Расстояние между плечами, метры.</summary>
        public double ShoulderM { get; }

        /// <summary>Расстояние между тазобедренными суставами, метры.</summary>
        public double HipM { get; }

        /// <summary>Плечо + предплечье, среднее по сторонам, метры.</summary>
        public double ArmM { get; }

        /// <summary>Бедро + голень, среднее по сторонам, метры.</summary>
        public double LegM { get; }

        /// <summary>Середина плеч до середины таза, метры.</summary>
        public double TorsoM { get; }

        /// <summary>Угол поднятия рук: 0 вдоль тела, 180 вверх, градусы.</summary>
        public double ShoulderElevDeg { get; }

        /// <summary>Все семь чисел конечны (не NaN и не бесконечность).</summary>
        public bool IsValid { get; }

        public BodyMeasures(double heightM, double shoulderM, double hipM, double armM, double legM, double torsoM, double shoulderElevDeg)
        {
            HeightM = heightM;
            ShoulderM = shoulderM;
            HipM = hipM;
            ArmM = armM;
            LegM = legM;
            TorsoM = torsoM;
            ShoulderElevDeg = shoulderElevDeg;
            IsValid = IsFinite(heightM) && IsFinite(shoulderM) && IsFinite(hipM)
                && IsFinite(armM) && IsFinite(legM) && IsFinite(torsoM) && IsFinite(shoulderElevDeg);
        }

        /// <summary>
        /// Мерки из достроенной позы. Нет хотя бы одного нужного сустава или он с происхождением Invalid:
        /// невалидный результат, все числа NaN.
        /// </summary>
        public static BodyMeasures FromPose(ReconstructedPose pose, double floorYm)
        {
            return PoseMeasures.FromPose(pose, floorYm);
        }

        /// <summary>Медиана по каждой из семи величин отдельно; null или пусто — невалидные мерки.</summary>
        public static BodyMeasures Median(IReadOnlyList<BodyMeasures> list)
        {
            if (list == null || list.Count == 0)
            {
                return Invalid();
            }

            var heights = new List<double>(list.Count);
            var shoulders = new List<double>(list.Count);
            var hips = new List<double>(list.Count);
            var arms = new List<double>(list.Count);
            var legs = new List<double>(list.Count);
            var torsos = new List<double>(list.Count);
            var elevations = new List<double>(list.Count);
            for (var i = 0; i < list.Count; i++)
            {
                heights.Add(list[i].HeightM);
                shoulders.Add(list[i].ShoulderM);
                hips.Add(list[i].HipM);
                arms.Add(list[i].ArmM);
                legs.Add(list[i].LegM);
                torsos.Add(list[i].TorsoM);
                elevations.Add(list[i].ShoulderElevDeg);
            }

            return new BodyMeasures(
                MedianOf(heights),
                MedianOf(shoulders),
                MedianOf(hips),
                MedianOf(arms),
                MedianOf(legs),
                MedianOf(torsos),
                MedianOf(elevations));
        }

        /// <summary>
        /// Угол поднятия каждой руки по той же формуле, что в FromPose (specs/player/trial-pre-game.md, S59, S63, T67).
        /// Нет плеча или локтя стороны: для этой стороны NaN.
        /// </summary>
        public static (double LeftDeg, double RightDeg) ArmElevationDeg(ReconstructedPose pose)
        {
            return PoseMeasures.ArmElevationDeg(pose);
        }

        /// <summary>Покомпонентное среднее: this · (1 − weight) + other · weight.</summary>
        public BodyMeasures Mean(BodyMeasures other, double weight)
        {
            if (other == null)
            {
                throw new ArgumentNullException(nameof(other));
            }

            var rest = 1.0 - weight;
            return new BodyMeasures(
                HeightM * rest + other.HeightM * weight,
                ShoulderM * rest + other.ShoulderM * weight,
                HipM * rest + other.HipM * weight,
                ArmM * rest + other.ArmM * weight,
                LegM * rest + other.LegM * weight,
                TorsoM * rest + other.TorsoM * weight,
                ShoulderElevDeg * rest + other.ShoulderElevDeg * weight);
        }

        internal static BodyMeasures Invalid()
        {
            return new BodyMeasures(double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN);
        }

        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        private static double MedianOf(List<double> values)
        {
            values.Sort();
            var count = values.Count;
            return count % 2 == 1
                ? values[count / 2]
                : (values[(count / 2) - 1] + values[count / 2]) / 2.0;
        }
    }
}

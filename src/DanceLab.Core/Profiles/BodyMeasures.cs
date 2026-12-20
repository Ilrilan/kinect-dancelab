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
            if (pose == null)
            {
                throw new ArgumentNullException(nameof(pose));
            }

            var head = pose.Find("Head");
            var shoulderLeft = pose.Find("ShoulderLeft");
            var shoulderRight = pose.Find("ShoulderRight");
            var elbowLeft = pose.Find("ElbowLeft");
            var elbowRight = pose.Find("ElbowRight");
            var wristLeft = pose.Find("WristLeft");
            var wristRight = pose.Find("WristRight");
            var hipLeft = pose.Find("HipLeft");
            var hipRight = pose.Find("HipRight");
            var kneeLeft = pose.Find("KneeLeft");
            var kneeRight = pose.Find("KneeRight");
            var ankleLeft = pose.Find("AnkleLeft");
            var ankleRight = pose.Find("AnkleRight");

            if (head == null || shoulderLeft == null || shoulderRight == null ||
                elbowLeft == null || elbowRight == null ||
                wristLeft == null || wristRight == null ||
                hipLeft == null || hipRight == null ||
                kneeLeft == null || kneeRight == null ||
                ankleLeft == null || ankleRight == null)
            {
                return Invalid();
            }

            if (head.Origin == JointOrigin.Invalid || shoulderLeft.Origin == JointOrigin.Invalid ||
                shoulderRight.Origin == JointOrigin.Invalid || elbowLeft.Origin == JointOrigin.Invalid ||
                elbowRight.Origin == JointOrigin.Invalid || wristLeft.Origin == JointOrigin.Invalid ||
                wristRight.Origin == JointOrigin.Invalid || hipLeft.Origin == JointOrigin.Invalid ||
                hipRight.Origin == JointOrigin.Invalid || kneeLeft.Origin == JointOrigin.Invalid ||
                kneeRight.Origin == JointOrigin.Invalid || ankleLeft.Origin == JointOrigin.Invalid ||
                ankleRight.Origin == JointOrigin.Invalid)
            {
                return Invalid();
            }

            var headPoint = Of(head);
            var shoulderLeftPoint = Of(shoulderLeft);
            var shoulderRightPoint = Of(shoulderRight);
            var hipLeftPoint = Of(hipLeft);
            var hipRightPoint = Of(hipRight);
            // рост: Y головы − пол + HeadTopM
            var heightM = head.Y - floorYm + HeadTopM;
            var shoulderM = Dist(shoulderLeftPoint, shoulderRightPoint);
            var hipM = Dist(hipLeftPoint, hipRightPoint);
            var armM = (Dist(shoulderLeftPoint, Of(elbowLeft)) + Dist(Of(elbowLeft), Of(wristLeft))
                + Dist(shoulderRightPoint, Of(elbowRight)) + Dist(Of(elbowRight), Of(wristRight))) / 2.0;
            var legM = (Dist(hipLeftPoint, Of(kneeLeft)) + Dist(Of(kneeLeft), Of(ankleLeft))
                + Dist(hipRightPoint, Of(kneeRight)) + Dist(Of(kneeRight), Of(ankleRight))) / 2.0;
            var torsoM = Dist(Mid(shoulderLeftPoint, shoulderRightPoint), Mid(hipLeftPoint, hipRightPoint));
            var elevationDeg = (ElevationDeg(shoulderLeftPoint, Of(elbowLeft))
                + ElevationDeg(shoulderRightPoint, Of(elbowRight))) / 2.0;

            return new BodyMeasures(heightM, shoulderM, hipM, armM, legM, torsoM, elevationDeg);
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
            if (pose == null)
            {
                throw new ArgumentNullException(nameof(pose));
            }

            var shoulderLeft = pose.Find("ShoulderLeft");
            var elbowLeft = pose.Find("ElbowLeft");
            var shoulderRight = pose.Find("ShoulderRight");
            var elbowRight = pose.Find("ElbowRight");

            var leftDeg = shoulderLeft != null && elbowLeft != null
                ? ElevationDeg(Of(shoulderLeft), Of(elbowLeft))
                : double.NaN;
            var rightDeg = shoulderRight != null && elbowRight != null
                ? ElevationDeg(Of(shoulderRight), Of(elbowRight))
                : double.NaN;
            return (leftDeg, rightDeg);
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

        private static BodyMeasures Invalid()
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

        private static double Dist(Point3 a, Point3 b)
        {
            var dx = a.X - b.X;
            var dy = a.Y - b.Y;
            var dz = a.Z - b.Z;
            return Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
        }

        /// <summary>Угол между направлением «плечо → локоть» и вертикалью вниз, градусы.</summary>
        private static double ElevationDeg(Point3 shoulder, Point3 elbow)
        {
            var dx = elbow.X - shoulder.X;
            var dy = elbow.Y - shoulder.Y;
            var dz = elbow.Z - shoulder.Z;
            var length = Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
            if (length == 0.0)
            {
                return double.NaN;
            }

            var cos = Math.Max(-1.0, Math.Min(1.0, -dy / length));
            return Math.Acos(cos) * (180.0 / Math.PI);
        }

        private static Point3 Of(ReconstructedJoint joint)
        {
            return new Point3(joint.X, joint.Y, joint.Z);
        }

        private static Point3 Mid(Point3 a, Point3 b)
        {
            return new Point3((a.X + b.X) / 2.0, (a.Y + b.Y) / 2.0, (a.Z + b.Z) / 2.0);
        }

        private readonly struct Point3
        {
            public Point3(double x, double y, double z)
            {
                X = x;
                Y = y;
                Z = z;
            }

            public double X { get; }

            public double Y { get; }

            public double Z { get; }
        }
    }
}

using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Демо-человек без сенсора (specs/player/trial-pre-game.md, S59, T72): синтетическая поза
    /// в именах суставов Kinect SDK повторяет руководство призрака с задержкой LagSec
    /// (до задержки и после DurationSec + LagSec — стойка). Мерки стойки даёт StanceMeasures.
    /// </summary>
    public static class RitualDemo
    {
        /// <summary>Задержка повторения за руководителем, секунды.</summary>
        public const double LagSec = 0.3;

        // Руководитель в темпе умолчания настроек: PoseAt(0) и StanceMeasures() от темпа не
        // зависят (стойка), живой темп демо-человеку подаёт окно (T110ae2).
        private static readonly RitualLeader DefaultLeader = new RitualLeader(TuningSettings.DefaultHoldSec);

        private const double UpperArmM = 0.30;
        private const double ForearmM = 0.26;
        private const double FloorYm = 0.0;

        /// <summary>Поза демо-человека в момент tSec в темпе переданного наставника (T110ae2):
        /// угол рук равен углу наставника в tSec − LagSec.</summary>
        public static ReconstructedPose PoseAt(double tSec, RitualLeader leader)
        {
            return FromArmAngle(leader.ElevationDegAt(Math.Max(0.0, tSec - LagSec)));
        }

        /// <summary>Поза демо-человека в темпе умолчания настроек (стойка и регрессии без настройки).</summary>
        public static ReconstructedPose PoseAt(double tSec)
        {
            return FromArmAngle(DefaultLeader.ElevationDegAt(Math.Max(0.0, tSec - LagSec)));
        }

        /// <summary>Поза из угла рук в градусах (от вертикали вниз).</summary>
        private static ReconstructedPose FromArmAngle(double angleDeg)
        {
            var e = angleDeg * Math.PI / 180.0;
            var joints = new List<ReconstructedJoint>(25);

            joints.Add(J("Head", 0.0, 1.70, 0.0));
            joints.Add(J("Neck", 0.0, 1.52, 0.0));
            joints.Add(J("SpineShoulder", 0.0, 1.42, 0.0));
            joints.Add(J("SpineMid", 0.0, 1.20, 0.0));
            joints.Add(J("SpineBase", 0.0, 0.95, 0.0));
            AddArm(joints, "Left", 1.0, e);
            AddArm(joints, "Right", -1.0, e);
            joints.Add(J("HipLeft", 0.10, 0.92, 0.0));
            joints.Add(J("HipRight", -0.10, 0.92, 0.0));
            joints.Add(J("KneeLeft", 0.11, 0.50, 0.0));
            joints.Add(J("KneeRight", -0.11, 0.50, 0.0));
            joints.Add(J("AnkleLeft", 0.11, 0.09, 0.0));
            joints.Add(J("AnkleRight", -0.11, 0.09, 0.0));
            joints.Add(J("FootLeft", 0.11, 0.02, 0.07));
            joints.Add(J("FootRight", -0.11, 0.02, 0.07));

            return new ReconstructedPose(0, joints);
        }

        /// <summary>Мерки стойки (руки вдоль тела, угол 8°): их имеет профиль «Демо» демонстрационного хранилища.</summary>
        public static BodyMeasures StanceMeasures()
        {
            return BodyMeasures.FromPose(PoseAt(0), FloorYm);
        }

        /// <summary>Одна рука: плечо, локоть, запястье, кисть, кончик кисти и большой палец по направлению d.</summary>
        private static void AddArm(List<ReconstructedJoint> joints, string side, double sign, double e)
        {
            var dX = sign * Math.Sin(e);
            var dY = -Math.Cos(e);
            var shoulderX = sign * 0.20;

            joints.Add(J("Shoulder" + side, shoulderX, 1.42, 0.0));
            var elbowX = shoulderX + (UpperArmM * dX);
            var elbowY = 1.42 + (UpperArmM * dY);
            joints.Add(J("Elbow" + side, elbowX, elbowY, 0.0));
            var wristX = elbowX + (ForearmM * dX);
            var wristY = elbowY + (ForearmM * dY);
            joints.Add(J("Wrist" + side, wristX, wristY, 0.0));
            joints.Add(J("Hand" + side, wristX + (0.08 * dX), wristY + (0.08 * dY), 0.0));
            joints.Add(J("HandTip" + side, wristX + (0.14 * dX), wristY + (0.14 * dY), 0.0));
            joints.Add(J("Thumb" + side, wristX + (0.05 * dX), wristY + (0.05 * dY) + 0.03, 0.03));
        }

        private static ReconstructedJoint J(string name, double x, double y, double z)
        {
            return new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1.0);
        }
    }
}

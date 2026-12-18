using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Демо-кадр позы остановки (specs/player/trial-dance-flow.md): стойка демо-человека RitualDemo
    /// (руки вдоль тела на 8° от вертикали, ноги чуть врозь, торс вертикален, корень не сдвинут),
    /// в которой правое плечо поднято вбок на 45° от вертикали — внутри окна условия 30..65°.
    /// Кадр строится тем же путём, что кадры живого игрока (Canonicalizer.ToCanonical);
    /// прохождение условия позы StopPoseTracker проверяется тестом StopPoseTests.
    /// </summary>
    public static class StopPoseDemo
    {
        /// <summary>Угол правого плеча от вертикали, градусы.</summary>
        public const double ArmDeg = 45.0;

        /// <summary>Угол рук в стойке, градусы (стойка RitualDemo).</summary>
        private const double StanceDeg = 8.0;

        private const double UpperArmM = 0.30; // длины руки демо-человека RitualDemo
        private const double ForearmM = 0.26;

        /// <summary>Кадр позы остановки: восемь валидных единичных костей, torso.basis задан.</summary>
        public static CanonicalFrame Pose()
        {
            var joints = new List<ReconstructedJoint>(25);
            joints.Add(J("Head", 0.0, 1.70, 0.0));
            joints.Add(J("Neck", 0.0, 1.52, 0.0));
            joints.Add(J("SpineShoulder", 0.0, 1.42, 0.0));
            joints.Add(J("SpineMid", 0.0, 1.20, 0.0));
            joints.Add(J("SpineBase", 0.0, 0.95, 0.0));
            AddArm(joints, "Left", 1.0, StanceDeg * Math.PI / 180.0);
            AddArm(joints, "Right", -1.0, ArmDeg * Math.PI / 180.0);
            joints.Add(J("HipLeft", 0.10, 0.92, 0.0));
            joints.Add(J("HipRight", -0.10, 0.92, 0.0));
            joints.Add(J("KneeLeft", 0.11, 0.50, 0.0));
            joints.Add(J("KneeRight", -0.11, 0.50, 0.0));
            joints.Add(J("AnkleLeft", 0.11, 0.09, 0.0));
            joints.Add(J("AnkleRight", -0.11, 0.09, 0.0));
            joints.Add(J("FootLeft", 0.11, 0.02, 0.07));
            joints.Add(J("FootRight", -0.11, 0.02, 0.07));

            // Длина ноги стойки: бедро (0.10, 0.92) → колено (0.11, 0.50) → лодыжка (0.11, 0.09).
            var legM = Math.Sqrt((0.01 * 0.01) + (0.42 * 0.42)) + 0.41;
            return Canonicalizer.ToCanonical(new ReconstructedPose(0, joints), null, legM, 0.0);
        }

        /// <summary>Одна рука: плечо, локоть, запястье и кисти вдоль направления e от вертикали вниз; знак — сторона тела.</summary>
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

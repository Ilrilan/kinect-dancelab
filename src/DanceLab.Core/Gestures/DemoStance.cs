using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Стойка демо-человека (T111f8sb7, вынесено из GestureDemo): суставы и кости скелета в
    /// пропорциях демо-человека ритуала, все суставы на расстоянии DepthM от сенсора, руки
    /// вдоль тела под StanceRad от вертикали вниз. Суставы «Left» на положительном X.
    /// </summary>
    internal static class DemoStance
    {
        /// <summary>Расстояние демо-человека от сенсора (алиас GestureDemo.DepthM), метры.</summary>
        internal const double DepthM = GestureDemo.DepthM;

        internal const double UpperArmM = 0.30;

        internal const double ForearmM = 0.26;

        internal const double ArmM = 0.56;

        internal const double ShoulderXM = 0.20;

        internal const double ShoulderYm = 1.42;

        internal const double HeadYm = 1.70;

        /// <summary>«Руки вдоль тела» стойки, радианы от вертикали вниз.</summary>
        internal const double StanceRad = 8.0 * Math.PI / 180.0;

        internal static ReconstructedPose Stance()
        {
            return new ReconstructedPose(0, StanceJoints(new Vec3(0.0, 0.0, 0.0)));
        }

        /// <summary>Суставы стойки; каждый сдвинут на shift (система сенсора, метры).</summary>
        internal static List<ReconstructedJoint> StanceJoints(Vec3 shift)
        {
            var joints = new List<ReconstructedJoint>(25);
            joints.Add(J("Head", 0.0 + shift.X, HeadYm, DepthM));
            joints.Add(J("Neck", 0.0 + shift.X, 1.52, DepthM));
            joints.Add(J("SpineShoulder", 0.0 + shift.X, ShoulderYm, DepthM));
            joints.Add(J("SpineMid", 0.0 + shift.X, 1.20, DepthM));
            joints.Add(J("SpineBase", 0.0 + shift.X, 0.95, DepthM));
            AddArm(joints, "Left", 1.0, shift.X);
            AddArm(joints, "Right", -1.0, shift.X);
            joints.Add(J("HipLeft", 0.10 + shift.X, 0.92, DepthM));
            joints.Add(J("HipRight", -0.10 + shift.X, 0.92, DepthM));
            joints.Add(J("KneeLeft", 0.11 + shift.X, 0.50, DepthM));
            joints.Add(J("KneeRight", -0.11 + shift.X, 0.50, DepthM));
            joints.Add(J("AnkleLeft", 0.11 + shift.X, 0.09, DepthM));
            joints.Add(J("AnkleRight", -0.11 + shift.X, 0.09, DepthM));
            joints.Add(J("FootLeft", 0.11 + shift.X, 0.02, DepthM));
            joints.Add(J("FootRight", -0.11 + shift.X, 0.02, DepthM));
            return joints;
        }

        /// <summary>Одна рука стойки: плечо, локоть, запястье, кисть, кончик кисти и большой палец; сдвинута по X на shiftX.</summary>
        private static void AddArm(List<ReconstructedJoint> joints, string side, double sign, double shiftX)
        {
            var dX = sign * Math.Sin(StanceRad);
            var dY = -Math.Cos(StanceRad);
            var shoulderX = (sign * ShoulderXM) + shiftX;

            joints.Add(J("Shoulder" + side, shoulderX, ShoulderYm, DepthM));
            var elbowX = shoulderX + (UpperArmM * dX);
            var elbowY = ShoulderYm + (UpperArmM * dY);
            joints.Add(J("Elbow" + side, elbowX, elbowY, DepthM));
            var wristX = elbowX + (ForearmM * dX);
            var wristY = elbowY + (ForearmM * dY);
            joints.Add(J("Wrist" + side, wristX, wristY, DepthM));
            joints.Add(J("Hand" + side, wristX + (0.08 * dX), wristY + (0.08 * dY), DepthM));
            joints.Add(J("HandTip" + side, wristX + (0.14 * dX), wristY + (0.14 * dY), DepthM));
            joints.Add(J("Thumb" + side, wristX + (0.05 * dX), wristY + (0.05 * dY), DepthM));
        }

        internal static void ReplaceHead(List<ReconstructedJoint> joints, double x, double y)
        {
            for (var i = 0; i < joints.Count; i++)
            {
                if (joints[i].Name == "Head")
                {
                    joints[i] = J("Head", x, y, DepthM);
                    return;
                }
            }
        }

        internal static ReconstructedJoint J(string name, double x, double y, double z)
        {
            return new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1.0);
        }
    }
}

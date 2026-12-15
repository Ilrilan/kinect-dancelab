using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Синтетический человек без сенсора (specs/player/trial-gesture-menu.md, T74): скелет в
    /// пропорциях демо-человека ритуала, все суставы на расстоянии DepthM от сенсора. PointAt
    /// строит правую руку так, чтобы GestureTracker на её кадрах дал ровно аргументы углов.
    /// </summary>
    public static class GestureDemo
    {
        /// <summary>Человек стоит на таком расстоянии от сенсора, метры.</summary>
        public const double DepthM = 2.5;

        private const double UpperArmM = 0.30;

        private const double ForearmM = 0.26;

        private const double ArmM = 0.56;

        private const double ShoulderXM = 0.20;

        private const double ShoulderYm = 1.42;

        private const double HeadYm = 1.70;

        /// <summary>«Руки вдоль тела» стойки, радианы от вертикали вниз.</summary>
        private const double StanceRad = 8.0 * Math.PI / 180.0;

        private static readonly string[] RightArmJoints =
        {
            "ShoulderRight", "ElbowRight", "WristRight", "HandRight", "HandTipRight", "ThumbRight",
        };

        /// <summary>Поза стойки: руки вдоль тела под 8 градусов, суставы «Left» на положительном X.</summary>
        public static ReconstructedPose Stance()
        {
            return new ReconstructedPose(0, StanceJoints());
        }

        /// <summary>
        /// Правая рука длиной ArmM направлена так, чтобы GestureTracker дал YawRad и PitchRad,
        /// равные аргументам: кисть смещается к сенсору и в сторону правой руки человека.
        /// Левые суставы как в стойке.
        /// </summary>
        public static ReconstructedPose PointAt(double yawRad, double pitchRad)
        {
            var joints = StanceJoints();
            var sX = -ShoulderXM;
            var sY = ShoulderYm;
            var sZ = DepthM;
            var dX = 0.0 - sX;
            var dY = GestureTracker.ScreenCenterHeightM - sY;
            var dZ = 0.0 - sZ;
            var dhLen = Math.Sqrt((dX * dX) + (dZ * dZ));

            // Горизонтальная единица в сторону правой руки человека: l минус проекция на dh.
            var sideX = -2.0 * ShoulderXM;
            var dotSide = (sideX * dX) + (0.0 * dZ);
            var rX = sideX - (dX * (dotSide / (dhLen * dhLen)));
            var rZ = 0.0 - (dZ * (dotSide / (dhLen * dhLen)));
            var rLen = Math.Sqrt((rX * rX) + (rZ * rZ));
            rX /= rLen;
            rZ /= rLen;

            var cosYaw = Math.Cos(yawRad);
            var sinYaw = Math.Sin(yawRad);
            var vhX = dhLen * (((dX / dhLen) * cosYaw) + (rX * sinYaw));
            var vhZ = dhLen * (((dZ / dhLen) * cosYaw) + (rZ * sinYaw));
            var hLen = Math.Sqrt((vhX * vhX) + (vhZ * vhZ));
            var hX = vhX / hLen;
            var hZ = vhZ / hLen;

            var elev = Math.Atan2(dY, dhLen) + pitchRad;
            var cosElev = Math.Cos(elev);
            var sinElev = Math.Sin(elev);
            var vX = ArmM * hX * cosElev;
            var vY = ArmM * sinElev;
            var vZ = ArmM * hZ * cosElev;
            var uX = hX * cosElev;
            var uY = sinElev;
            var uZ = hZ * cosElev;

            foreach (var name in RightArmJoints)
            {
                joints.RemoveAll(j => j.Name == name);
            }

            joints.Add(J("ShoulderRight", sX, sY, sZ));
            joints.Add(J("ElbowRight", sX + (vX * (UpperArmM / ArmM)), sY + (vY * (UpperArmM / ArmM)), sZ + (vZ * (UpperArmM / ArmM))));
            joints.Add(J("WristRight", sX + vX, sY + vY, sZ + vZ));
            joints.Add(J("HandRight", sX + vX + (0.08 * uX), sY + vY + (0.08 * uY), sZ + vZ + (0.08 * uZ)));
            joints.Add(J("HandTipRight", sX + vX + (0.14 * uX), sY + vY + (0.14 * uY), sZ + vZ + (0.14 * uZ)));
            joints.Add(J("ThumbRight", sX + vX + (0.05 * uX), sY + vY + (0.05 * uY), sZ + vZ + (0.05 * uZ)));
            return new ReconstructedPose(0, joints);
        }

        /// <summary>Стойка с головой, опущенной или поднятой на dyM: кивок.</summary>
        public static ReconstructedPose Nod(double dyM)
        {
            var joints = StanceJoints();
            ReplaceHead(joints, 0.0, HeadYm + dyM);
            return new ReconstructedPose(0, joints);
        }

        /// <summary>Стойка с головой, сдвинутой вбок на dxM: покачивание.</summary>
        public static ReconstructedPose Shake(double dxM)
        {
            var joints = StanceJoints();
            ReplaceHead(joints, dxM, HeadYm);
            return new ReconstructedPose(0, joints);
        }

        private static List<ReconstructedJoint> StanceJoints()
        {
            var joints = new List<ReconstructedJoint>(25);
            joints.Add(J("Head", 0.0, HeadYm, DepthM));
            joints.Add(J("Neck", 0.0, 1.52, DepthM));
            joints.Add(J("SpineShoulder", 0.0, ShoulderYm, DepthM));
            joints.Add(J("SpineMid", 0.0, 1.20, DepthM));
            joints.Add(J("SpineBase", 0.0, 0.95, DepthM));
            AddArm(joints, "Left", 1.0);
            AddArm(joints, "Right", -1.0);
            joints.Add(J("HipLeft", 0.10, 0.92, DepthM));
            joints.Add(J("HipRight", -0.10, 0.92, DepthM));
            joints.Add(J("KneeLeft", 0.11, 0.50, DepthM));
            joints.Add(J("KneeRight", -0.11, 0.50, DepthM));
            joints.Add(J("AnkleLeft", 0.11, 0.09, DepthM));
            joints.Add(J("AnkleRight", -0.11, 0.09, DepthM));
            joints.Add(J("FootLeft", 0.11, 0.02, DepthM));
            joints.Add(J("FootRight", -0.11, 0.02, DepthM));
            return joints;
        }

        /// <summary>Одна рука стойки: плечо, локоть, запястье, кисть, кончик кисти и большой палец.</summary>
        private static void AddArm(List<ReconstructedJoint> joints, string side, double sign)
        {
            var dX = sign * Math.Sin(StanceRad);
            var dY = -Math.Cos(StanceRad);
            var shoulderX = sign * ShoulderXM;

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

        private static void ReplaceHead(List<ReconstructedJoint> joints, double x, double y)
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

        private static ReconstructedJoint J(string name, double x, double y, double z)
        {
            return new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1.0);
        }
    }
}

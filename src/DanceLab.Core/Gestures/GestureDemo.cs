using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Синтетический человек без сенсора (specs/player/trial-gesture-menu.md, T74): скелет в
    /// пропорциях демо-человека ритуала, все суставы на расстоянии DepthM от сенсора. PointAt
    /// строит правую руку так, чтобы GestureTracker на её кадрах дал ровно аргументы углов,
    /// либо лучом из плеча в точку экрана демо-сцены (specs/player/trial-scene.md,
    /// «Ядро: луч руки и курсор по сцене»).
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

        /// <summary>Диагональ экрана демо-сцены, дюймы.</summary>
        private const double SceneDiagonalIn = 65.0;

        /// <summary>«Руки вдоль тела» стойки, радианы от вертикали вниз.</summary>
        private const double StanceRad = 8.0 * Math.PI / 180.0;

        private static readonly string[] RightArmJoints =
        {
            "ShoulderRight", "ElbowRight", "WristRight", "HandRight", "HandTipRight", "ThumbRight",
        };

        /// <summary>
        /// Демо-сцена (specs/player/trial-scene.md, «Ядро: луч руки и курсор по сцене»): экран
        /// 65 дюймов 16:9, центр (0; 1,2; −2,5) — в DepthM метрах перед демо-человеком,
        /// азимут и наклон нулевые.
        /// </summary>
        public static ScreenPlane Scene { get; } = DemoScene();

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

        /// <summary>
        /// Правая рука демо-человека направлена лучом из плеча в точку экрана демо-сцены
        /// (specs/player/trial-scene.md, «Ядро: луч руки и курсор по сцене»), соответствующую
        /// точке (x, y) окна шириной width и высотой height, пиксели.
        /// </summary>
        public static ReconstructedPose PointAt(double x, double y, double width, double height)
        {
            return PointAt(x, y, width, height, new Vec3(0.0, 0.0, 0.0));
        }

        /// <summary>
        /// То же с плечом, смещённым на shoulderShift (система сенсора, метры): игрок стоит не в
        /// демо-точке, а луч всё равно построен из его плеча в ту же точку экрана.
        /// </summary>
        public static ReconstructedPose PointAt(double x, double y, double width, double height, Vec3 shoulderShift)
        {
            var shoulder = new Vec3(-ShoulderXM + shoulderShift.X, ShoulderYm + shoulderShift.Y, DepthM + shoulderShift.Z);
            var ray = GestureMath.FromScreen(x / width, 1.0 - (y / height), Scene, shoulder);
            return PointAlongRay(shoulder, ray.Direction);
        }

        /// <summary>Экран демо-сцены: диагональ SceneDiagonalIn, стороны как у решателя сцены (16:9).</summary>
        private static ScreenPlane DemoScene()
        {
            var diagonalM = SceneDiagonalIn * 0.0254;
            var heightM = diagonalM / Math.Sqrt((ScreenSolver.Aspect * ScreenSolver.Aspect) + 1.0);
            var widthM = ScreenSolver.Aspect * heightM;
            return new ScreenPlane(new Vec3(0.0, 1.20, -2.5), 0.0, 0.0, widthM, heightM);
        }

        /// <summary>Стойка с правой рукой вдоль единичного направления dir из плеча shoulder.</summary>
        private static ReconstructedPose PointAlongRay(Vec3 shoulder, Vec3 dir)
        {
            var joints = StanceJoints();
            foreach (var name in RightArmJoints)
            {
                joints.RemoveAll(j => j.Name == name);
            }

            joints.Add(J("ShoulderRight", shoulder.X, shoulder.Y, shoulder.Z));
            joints.Add(J("ElbowRight", shoulder.X + (dir.X * UpperArmM), shoulder.Y + (dir.Y * UpperArmM), shoulder.Z + (dir.Z * UpperArmM)));
            joints.Add(J("WristRight", shoulder.X + (dir.X * ArmM), shoulder.Y + (dir.Y * ArmM), shoulder.Z + (dir.Z * ArmM)));
            joints.Add(J("HandRight", shoulder.X + (dir.X * (ArmM + 0.08)), shoulder.Y + (dir.Y * (ArmM + 0.08)), shoulder.Z + (dir.Z * (ArmM + 0.08))));
            joints.Add(J("HandTipRight", shoulder.X + (dir.X * (ArmM + 0.14)), shoulder.Y + (dir.Y * (ArmM + 0.14)), shoulder.Z + (dir.Z * (ArmM + 0.14))));
            joints.Add(J("ThumbRight", shoulder.X + (dir.X * (ArmM + 0.05)), shoulder.Y + (dir.Y * (ArmM + 0.05)), shoulder.Z + (dir.Z * (ArmM + 0.05))));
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

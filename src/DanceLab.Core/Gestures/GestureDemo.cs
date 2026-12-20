using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Синтетический человек без сенсора (specs/player/trial-gesture-menu.md, T74): скелет в
    /// пропорциях демо-человека ритуала, все суставы на расстоянии DepthM от сенсора. PointAt
    /// строит правую руку лучом указания (specs/player/trial-scene-change.md, S127) из точки
    /// глаз через кончик кисти в точку экрана демо-сцены.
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

        private static readonly string[] RightLegJoints = { "KneeRight", "AnkleRight", "FootRight" };

        private static readonly string[] LeftLegJoints = { "KneeLeft", "AnkleLeft", "FootLeft" };

        /// <summary>
        /// Демо-сцена (specs/player/trial-scene.md, «Ядро: луч руки и курсор по сцене»): экран
        /// 65 дюймов 16:9, центр (0; 1,2; −2,5) — в DepthM метрах перед демо-человеком,
        /// азимут и наклон нулевые.
        /// </summary>
        public static ScreenPlane Scene { get; } = DemoScene();

        /// <summary>Поза стойки: руки вдоль тела под 8 градусов, суставы «Left» на положительном X.</summary>
        public static ReconstructedPose Stance()
        {
            return new ReconstructedPose(0, StanceJoints(new Vec3(0.0, 0.0, 0.0)));
        }

        /// <summary>
        /// Точка глаз демо-человека в стойке (specs/player/trial-scene-change.md, S127):
        /// PointingRay.Eye по голове, правому плечу и кончику кисти опущенной правой руки.
        /// </summary>
        public static Vec3 Eye()
        {
            var stance = Stance();
            return PointingRay.Eye(
                Point(stance.Find("Head")!),
                Point(stance.Find("ShoulderRight")!),
                Point(stance.Find("HandTipRight")!));
        }

        /// <summary>
        /// Правая рука демо-человека направлена лучом указания (specs/player/trial-scene-change.md,
        /// S127) из точки глаз через кончик кисти в точку экрана демо-сцены, соответствующую
        /// точке (x, y) окна шириной width и высотой height, пиксели. shiftXM сдвигает все
        /// суставы по X на это число метров: игрок стоит не в демо-точке, а луч указания всё
        /// равно проходит в ту же точку экрана.
        /// </summary>
        public static ReconstructedPose PointAt(double x, double y, double width, double height, double shiftXM = 0.0)
        {
            var shift = new Vec3(shiftXM, 0.0, 0.0);
            var head = new Vec3(0.0, HeadYm, DepthM) + shift;
            var shoulder = new Vec3(-ShoulderXM, ShoulderYm, DepthM) + shift;
            var target = Scene.Point(x / width, 1.0 - (y / height));

            // Начало луча указания зависит от кончика (точка глаз считается по направлению
            // «голова → кончик»), а кончик стоит на луче «точка глаз → точка экрана» на
            // фиксированном расстоянии вытянутой руки от плеча: неподвижная точка решается
            // итерациями (сдвиг точки глаз от направления — не больше EyeSideM, сходится
            // за несколько шагов).
            var tip = target;
            for (var i = 0; i < 32; i++)
            {
                var origin = PointingRay.Eye(head, shoulder, tip);
                var dir = (target - origin).Normalized();
                var eyeToShoulder = origin - shoulder;
                var b = Vec3.Dot(eyeToShoulder, dir);
                var c = (eyeToShoulder.Length * eyeToShoulder.Length) - (HandTipReachM * HandTipReachM);
                var disc = (b * b) - c;
                var t = disc <= 0.0 ? HandTipReachM : -b + Math.Sqrt(disc);
                tip = origin + (dir * t);
            }

            var armDir = (tip - shoulder).Normalized();
            return PointAlongRay(shift, shoulder, armDir);
        }

        /// <summary>Плечо → кончик кисти вытянутой руки демо-человека, метры (как в позе PointAt).</summary>
        private const double HandTipReachM = ArmM + 0.14;

        private static Vec3 Point(ReconstructedJoint joint)
        {
            return new Vec3(joint.X, joint.Y, joint.Z);
        }

        /// <summary>Экран демо-сцены: диагональ SceneDiagonalIn, стороны как у решателя сцены (16:9).</summary>
        private static ScreenPlane DemoScene()
        {
            var diagonalM = SceneDiagonalIn * 0.0254;
            var heightM = diagonalM / Math.Sqrt((ScreenSolver.Aspect * ScreenSolver.Aspect) + 1.0);
            var widthM = ScreenSolver.Aspect * heightM;
            return new ScreenPlane(new Vec3(0.0, 1.20, -2.5), 0.0, 0.0, widthM, heightM);
        }

        /// <summary>Стойка (все суставы сдвинуты на shift) с правой рукой вдоль единичного направления dir из плеча shoulder.</summary>
        private static ReconstructedPose PointAlongRay(Vec3 shift, Vec3 shoulder, Vec3 dir)
        {
            var joints = StanceJoints(shift);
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
            var joints = StanceJoints(new Vec3(0.0, 0.0, 0.0));
            ReplaceHead(joints, 0.0, HeadYm + dyM);
            return new ReconstructedPose(0, joints);
        }

        /// <summary>Стойка с головой, сдвинутой вбок на dxM: покачивание.</summary>
        public static ReconstructedPose Shake(double dxM)
        {
            var joints = StanceJoints(new Vec3(0.0, 0.0, 0.0));
            ReplaceHead(joints, dxM, HeadYm);
            return new ReconstructedPose(0, joints);
        }

        /// <summary>
        /// Та же стойка, что Nod(0), с углами головы (0, pitchDeg) в позе: кивок по углам (T110m).
        /// </summary>
        public static ReconstructedPose NodByPitch(double pitchDeg)
        {
            return Nod(0.0).WithHeadAngles(0.0, pitchDeg);
        }

        /// <summary>
        /// Та же стойка, что Shake(0), с углами головы (yawDeg, 0) в позе: покачивание по углам (T110m).
        /// </summary>
        public static ReconstructedPose ShakeByYaw(double yawDeg)
        {
            return Shake(0.0).WithHeadAngles(yawDeg, 0.0);
        }

        /// <summary>
        /// Копия позы с левой рукой, выпрямленной под углом deg от вертикали вниз вбок в
        /// сторону левого плеча (S152, T110ah1; в демо-скелете суставы «Left» на положительном
        /// X: deg 0 — рука вниз, 90 — горизонтально вбок): ShoulderLeft на прежнем месте,
        /// ElbowLeft, WristLeft, HandLeft, HandTipLeft и ThumbLeft на одном луче из плеча,
        /// длины звеньев как в стойке (UpperArmM, ForearmM, кисть). Остальные суставы без
        /// изменений.
        /// </summary>
        public static ReconstructedPose WithSideArm(ReconstructedPose pose, double deg)
        {
            var rad = deg * Math.PI / 180.0;
            var dX = Math.Sin(rad);
            var dY = -Math.Cos(rad);
            var shoulder = Point(pose.Find("ShoulderLeft")!);
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                switch (joint.Name)
                {
                    case "ElbowLeft":
                        joints.Add(J("ElbowLeft", shoulder.X + (dX * UpperArmM), shoulder.Y + (dY * UpperArmM), shoulder.Z));
                        break;
                    case "WristLeft":
                        joints.Add(J("WristLeft", shoulder.X + (dX * ArmM), shoulder.Y + (dY * ArmM), shoulder.Z));
                        break;
                    case "HandLeft":
                        joints.Add(J("HandLeft", shoulder.X + (dX * (ArmM + 0.08)), shoulder.Y + (dY * (ArmM + 0.08)), shoulder.Z));
                        break;
                    case "HandTipLeft":
                        joints.Add(J("HandTipLeft", shoulder.X + (dX * (ArmM + 0.14)), shoulder.Y + (dY * (ArmM + 0.14)), shoulder.Z));
                        break;
                    case "ThumbLeft":
                        joints.Add(J("ThumbLeft", shoulder.X + (dX * (ArmM + 0.05)), shoulder.Y + (dY * (ArmM + 0.05)), shoulder.Z));
                        break;
                    default:
                        joints.Add(joint);
                        break;
                }
            }

            return new ReconstructedPose(pose.DeviceTimeUs, joints);
        }

        /// <summary>
        /// Копия позы с ногой, выдвинутой вперёд по глубине (S153, T153a): колено, голеностоп и
        /// стопа ноги side сдвинуты на metres ближе к сенсору (Z уменьшается — вперёд, к экрану),
        /// выдвижение SpineBase.Z − Ankle.Z растёт ровно на metres; другая нога и остальные
        /// суставы без изменений. Образец — WithSideArm.
        /// </summary>
        public static ReconstructedPose WithFootOut(ReconstructedPose pose, FootSide side, double metres)
        {
            if (side == FootSide.None)
            {
                throw new ArgumentException("Нога не указана: FootSide.None", nameof(side));
            }

            var moved = side == FootSide.Right ? RightLegJoints : LeftLegJoints;
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                if (Array.IndexOf(moved, joint.Name) >= 0)
                {
                    joints.Add(new ReconstructedJoint(joint.Name, joint.X, joint.Y, joint.Z - metres, joint.Origin, joint.Confidence));
                }
                else
                {
                    joints.Add(joint);
                }
            }

            return new ReconstructedPose(pose.DeviceTimeUs, joints);
        }

        /// <summary>Суставы стойки; каждый сдвинут на shift (система сенсора, метры).</summary>
        private static List<ReconstructedJoint> StanceJoints(Vec3 shift)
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

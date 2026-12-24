using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Показ рукой у демо-человека (T111f8sb7, вынесено из GestureDemo): точка глаз в стойке
    /// (specs/player/trial-scene-change.md, S127), правая рука лучом указания из точки глаз
    /// через кончик кисти в точку экрана демо-сцены, левая рука под углом от вертикали вниз
    /// вбок (S152, T110ah1).
    /// </summary>
    internal static class DemoPointing
    {
        private static readonly string[] RightArmJoints =
        {
            "ShoulderRight", "ElbowRight", "WristRight", "HandRight", "HandTipRight", "ThumbRight",
        };

        /// <summary>Плечо → кончик кисти вытянутой руки демо-человека, метры (как в позе PointAt).</summary>
        private const double HandTipReachM = DemoStance.ArmM + 0.14;

        internal static Vec3 Eye()
        {
            var stance = DemoStance.Stance();
            return PointingRay.Eye(
                Point(stance.Find("Head")!),
                Point(stance.Find("ShoulderRight")!),
                Point(stance.Find("HandTipRight")!));
        }

        /// <summary>
        /// Правая рука демо-человека направлена лучом указания в точку экрана демо-сцены,
        /// соответствующую точке (x, y) окна шириной width и высотой height, пиксели. shiftXM
        /// сдвигает все суставы по X на это число метров: игрок стоит не в демо-точке, а луч
        /// указания всё равно проходит в ту же точку экрана.
        /// </summary>
        internal static ReconstructedPose PointAt(double x, double y, double width, double height, double shiftXM = 0.0)
        {
            var shift = new Vec3(shiftXM, 0.0, 0.0);
            var head = new Vec3(0.0, DemoStance.HeadYm, GestureDemo.DepthM) + shift;
            var shoulder = new Vec3(-DemoStance.ShoulderXM, DemoStance.ShoulderYm, GestureDemo.DepthM) + shift;
            var target = GestureDemo.Scene.Point(x / width, 1.0 - (y / height));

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

        private static Vec3 Point(ReconstructedJoint joint)
        {
            return new Vec3(joint.X, joint.Y, joint.Z);
        }

        /// <summary>Стойка (все суставы сдвинуты на shift) с правой рукой вдоль единичного направления dir из плеча shoulder.</summary>
        private static ReconstructedPose PointAlongRay(Vec3 shift, Vec3 shoulder, Vec3 dir)
        {
            var joints = DemoStance.StanceJoints(shift);
            foreach (var name in RightArmJoints)
            {
                joints.RemoveAll(j => j.Name == name);
            }

            joints.Add(DemoStance.J("ShoulderRight", shoulder.X, shoulder.Y, shoulder.Z));
            joints.Add(DemoStance.J("ElbowRight", shoulder.X + (dir.X * DemoStance.UpperArmM), shoulder.Y + (dir.Y * DemoStance.UpperArmM), shoulder.Z + (dir.Z * DemoStance.UpperArmM)));
            joints.Add(DemoStance.J("WristRight", shoulder.X + (dir.X * DemoStance.ArmM), shoulder.Y + (dir.Y * DemoStance.ArmM), shoulder.Z + (dir.Z * DemoStance.ArmM)));
            joints.Add(DemoStance.J("HandRight", shoulder.X + (dir.X * (DemoStance.ArmM + 0.08)), shoulder.Y + (dir.Y * (DemoStance.ArmM + 0.08)), shoulder.Z + (dir.Z * (DemoStance.ArmM + 0.08))));
            joints.Add(DemoStance.J("HandTipRight", shoulder.X + (dir.X * (DemoStance.ArmM + 0.14)), shoulder.Y + (dir.Y * (DemoStance.ArmM + 0.14)), shoulder.Z + (dir.Z * (DemoStance.ArmM + 0.14))));
            joints.Add(DemoStance.J("ThumbRight", shoulder.X + (dir.X * (DemoStance.ArmM + 0.05)), shoulder.Y + (dir.Y * (DemoStance.ArmM + 0.05)), shoulder.Z + (dir.Z * (DemoStance.ArmM + 0.05))));
            return new ReconstructedPose(0, joints);
        }

        /// <summary>
        /// Копия позы с левой рукой, выпрямленной под углом deg от вертикали вниз вбок в
        /// сторону левого плеча (S152, T110ah1; в демо-скелете суставы «Left» на положительном
        /// X: deg 0 — рука вниз, 90 — горизонтально вбок): ShoulderLeft на прежнем месте,
        /// ElbowLeft, WristLeft, HandLeft, HandTipLeft и ThumbLeft на одном луче из плеча,
        /// длины звеньев как в стойке (UpperArmM, ForearmM, кисть). Остальные суставы без
        /// изменений.
        /// </summary>
        internal static ReconstructedPose WithSideArm(ReconstructedPose pose, double deg)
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
                        joints.Add(DemoStance.J("ElbowLeft", shoulder.X + (dX * DemoStance.UpperArmM), shoulder.Y + (dY * DemoStance.UpperArmM), shoulder.Z));
                        break;
                    case "WristLeft":
                        joints.Add(DemoStance.J("WristLeft", shoulder.X + (dX * DemoStance.ArmM), shoulder.Y + (dY * DemoStance.ArmM), shoulder.Z));
                        break;
                    case "HandLeft":
                        joints.Add(DemoStance.J("HandLeft", shoulder.X + (dX * (DemoStance.ArmM + 0.08)), shoulder.Y + (dY * (DemoStance.ArmM + 0.08)), shoulder.Z));
                        break;
                    case "HandTipLeft":
                        joints.Add(DemoStance.J("HandTipLeft", shoulder.X + (dX * (DemoStance.ArmM + 0.14)), shoulder.Y + (dY * (DemoStance.ArmM + 0.14)), shoulder.Z));
                        break;
                    case "ThumbLeft":
                        joints.Add(DemoStance.J("ThumbLeft", shoulder.X + (dX * (DemoStance.ArmM + 0.05)), shoulder.Y + (dY * (DemoStance.ArmM + 0.05)), shoulder.Z));
                        break;
                    default:
                        joints.Add(joint);
                        break;
                }
            }

            return new ReconstructedPose(pose.DeviceTimeUs, joints);
        }
    }
}

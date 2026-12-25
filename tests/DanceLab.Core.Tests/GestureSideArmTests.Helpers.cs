using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{

    /// <summary>Общие помощники GestureSideArmTests (выделены при дроблении, T111f8u9): константы кадров и построители суставов.</summary>
    internal static class GestureSideArmHelpers
    {

        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        internal const double Step = 1.0 / 30.0;

        internal const double WindowW = 1320.0;

        internal const double WindowH = 780.0;

        /// <summary>Центр окна: указывающая правая рука.</summary>
        internal const double AimX = 660.0;

        internal const double AimY = 390.0;

        /// <summary>Первый кадр с курсором (HoldOnSec = 0,25: 8/30 ≥ 0,25, рука направлена с первого кадра).</summary>
        internal const int PointingFrame = 8;

        /// <summary>Столько кадров после первого кадра с SideArmOut нужно окну 0,3 с (9/30).</summary>
        internal const int SettleFrames = 9;

        /// <summary>Правая рука в центр окна, левая выпрямлена под углом deg от вертикали вниз.</summary>
        internal static ReconstructedPose SideArmPose(double deg)
        {
            return GestureDemo.WithSideArm(GestureDemo.PointAt(AimX, AimY, WindowW, WindowH), deg);
        }

        /// <summary>Замена суставов левой руки (плечо на месте), кисть вдоль локоть → запястье, как в стойке.</summary>
        internal static ReconstructedPose WithLeftArmJoints(ReconstructedPose pose, Vec3 elbow, Vec3 wrist)
        {
            var dir = (wrist - elbow).Normalized();
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                switch (joint.Name)
                {
                    case "ElbowLeft":
                        joints.Add(J("ElbowLeft", elbow));
                        break;
                    case "WristLeft":
                        joints.Add(J("WristLeft", wrist));
                        break;
                    case "HandLeft":
                        joints.Add(J("HandLeft", wrist + (dir * 0.08)));
                        break;
                    case "HandTipLeft":
                        joints.Add(J("HandTipLeft", wrist + (dir * 0.14)));
                        break;
                    case "ThumbLeft":
                        joints.Add(J("ThumbLeft", wrist + (dir * 0.05)));
                        break;
                    default:
                        joints.Add(joint);
                        break;
                }
            }

            return new ReconstructedPose(pose.DeviceTimeUs, joints);
        }

        internal static Vec3 Point(ReconstructedJoint joint)
        {
            return new Vec3(joint.X, joint.Y, joint.Z);
        }

        internal static ReconstructedJoint J(string name, Vec3 p)
        {
            return new ReconstructedJoint(name, p.X, p.Y, p.Z, JointOrigin.Measured, 1.0);
        }
    }
}
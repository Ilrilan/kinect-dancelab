using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Общие помощники тестов спокойного курсора (выделены из GestureCalmTests.cs при дроблении,
    /// T111f8u2): константы кадра и руки, построитель позы указания, прогон с показом курсора
    /// и измерения шага и ошибки.
    /// </summary>
    internal static class GestureCalmHelpers
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        internal const double Step = 1.0 / 30.0;

        internal const double ArmM = 0.56;

        internal const double Az0 = 8.0;

        internal const double El0 = 10.0;

        /// <summary>Единичный вектор направления по азимуту и углу над горизонтом, градусы.</summary>
        internal static Vec3 Dir(double azimuthDeg, double elevationDeg)
        {
            var az = azimuthDeg * Math.PI / 180.0;
            var el = elevationDeg * Math.PI / 180.0;
            var cosEl = Math.Cos(el);
            return new Vec3(cosEl * Math.Sin(az), Math.Sin(el), -cosEl * Math.Cos(az));
        }

        /// <summary>Расстояние плечо → кончик кисти вытянутой руки, метры (как в GestureDemo.PointAt).</summary>
        internal const double ArmTipM = ArmM + 0.14;

        /// <summary>
        /// Поза: сырой луч указания кадра (точка глаз → кончик кисти, S127) под углами
        /// (azTrue + nAz, elTrue + nEl), плечо правой руки с шумом (jx, jy, jz). Кончик стоит
        /// на луче «точка глаз → направление» на расстоянии вытянутой руки от плеча: начало
        /// луча зависит от кончика, неподвижная точка решается итерациями, поэтому углы
        /// сырого луча равны заданным точно.
        /// </summary>
        internal static ReconstructedPose Pointing(double azTrue, double elTrue, double nAz, double nEl, double jx, double jy, double jz)
        {
            var shoulder = new Vec3(-0.20 + jx, 1.42 + jy, 2.5 + jz);
            var head = new Vec3(0.0, GestureDemo.Stance().Find("Head")!.Y, 2.5);
            var dir = Dir(azTrue + nAz, elTrue + nEl);
            var tip = shoulder + (dir * ArmTipM);
            for (var i = 0; i < 32; i++)
            {
                var origin = PointingRay.Eye(head, shoulder, tip);
                var eyeToShoulder = origin - shoulder;
                var b = Vec3.Dot(eyeToShoulder, dir);
                var c = (eyeToShoulder.Length * eyeToShoulder.Length) - (ArmTipM * ArmTipM);
                var disc = (b * b) - c;
                var t = disc <= 0.0 ? ArmTipM : -b + Math.Sqrt(disc);
                tip = origin + (dir * t);
            }

            var armDir = (tip - shoulder).Normalized();
            var joints = new List<ReconstructedJoint>(GestureDemo.Stance().Joints);
            Replace(joints, "ShoulderRight", shoulder);
            Replace(joints, "ElbowRight", shoulder + (armDir * 0.30));
            Replace(joints, "WristRight", shoulder + (armDir * ArmM));
            Replace(joints, "HandRight", shoulder + (armDir * (ArmM + 0.08)));
            Replace(joints, "HandTipRight", tip);
            Replace(joints, "ThumbRight", shoulder + (armDir * (ArmM + 0.05)));
            return new ReconstructedPose(0, joints);
        }

        internal static void Replace(List<ReconstructedJoint> joints, string name, Vec3 p)
        {
            joints.RemoveAll(j => j.Name == name);
            joints.Add(new ReconstructedJoint(name, p.X, p.Y, p.Z, JointOrigin.Measured, 1.0));
        }

        /// <summary>Азимут и угол над горизонтом луча, градусы.</summary>
        internal static (double Az, double El) RayAngles(Vec3 origin, Vec3 tip)
        {
            var dx = tip.X - origin.X;
            var dy = tip.Y - origin.Y;
            var dz = tip.Z - origin.Z;
            return (
                Math.Atan2(dx, -dz) * 180.0 / Math.PI,
                Math.Atan2(dy, Math.Sqrt((dx * dx) + (dz * dz))) * 180.0 / Math.PI);
        }

        /// <summary>Сырой луч указания позы кадра (PointingRay, S127): точка глаз → кончик кисти, углы луча.</summary>
        internal static (Vec3 Origin, Vec3 Tip) RawRay(ReconstructedPose pose, PointingHand hand)
        {
            var tip = PointingRay.Tip(pose, hand)!.Value;
            var head = pose.Find("Head")!;
            var side = hand == PointingHand.Left ? "Left" : "Right";
            var shoulder = pose.Find("Shoulder" + side)!;
            var origin = PointingRay.Eye(
                new Vec3(head.X, head.Y, head.Z), new Vec3(shoulder.X, shoulder.Y, shoulder.Z), tip);
            return (origin, tip);
        }

        /// <summary>Прогон durationSec секунд; собирает кадры с показанным курсором.</summary>
        internal static List<ShownFrame> RunShowing(Func<double, ReconstructedPose> poseAt, double durationSec)
        {
            var tracker = new GestureTracker();
            var shown = new List<ShownFrame>();
            var frames = (int)Math.Round(durationSec / Step);
            for (var i = 0; i <= frames; i++)
            {
                var t = i * Step;
                var frame = tracker.Update(t, poseAt(t));
                if (frame.Pointing.Hand == PointingHand.Right)
                {
                    var (az, el) = RayAngles(frame.Pointing.Origin, frame.Pointing.Tip);
                    double anchorAz = 0.0;
                    double anchorEl = 0.0;
                    if (frame.Pointing.Still && frame.Pointing.StillTip.Length > 1e-9)
                    {
                        (anchorAz, anchorEl) = RayAngles(frame.Pointing.StillOrigin, frame.Pointing.StillTip);
                    }

                    shown.Add(new ShownFrame { T = t, Az = az, El = el, Still = frame.Pointing.Still, AnchorAz = anchorAz, AnchorEl = anchorEl });
                }
            }

            return shown;
        }

        internal static double MaxStep(List<ShownFrame> shown, double fromSec, out double stepAz, out double stepEl)
        {
            stepAz = 0.0;
            stepEl = 0.0;
            for (var i = 1; i < shown.Count; i++)
            {
                if (shown[i - 1].T < fromSec || shown[i].T < fromSec)
                {
                    continue;
                }

                stepAz = Math.Max(stepAz, Math.Abs(shown[i].Az - shown[i - 1].Az));
                stepEl = Math.Max(stepEl, Math.Abs(shown[i].El - shown[i - 1].El));
            }

            return Math.Max(stepAz, stepEl);
        }

        /// <summary>Максимальное отклонение выданного направления от истинного (по осям), градусы.</summary>
        internal static double MaxError(List<ShownFrame> shown, double fromSec, Func<double, double> trueAz, Func<double, double> trueEl, out double errorAz, out double errorEl)
        {
            errorAz = 0.0;
            errorEl = 0.0;
            foreach (var frame in shown)
            {
                if (frame.T >= fromSec)
                {
                    errorAz = Math.Max(errorAz, Math.Abs(frame.Az - trueAz(frame.T)));
                    errorEl = Math.Max(errorEl, Math.Abs(frame.El - trueEl(frame.T)));
                }
            }

            return Math.Max(errorAz, errorEl);
        }
    }

    /// <summary>Кадр прогона с показанным курсором.</summary>
    internal sealed class ShownFrame
    {
        public double T;
        public double Az;
        public double El;
        public bool Still;
        public double AnchorAz;
        public double AnchorEl;
    }
}

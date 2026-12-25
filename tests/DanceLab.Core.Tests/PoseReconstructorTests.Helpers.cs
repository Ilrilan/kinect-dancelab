using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Capture;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Синтетическая левая рука и нога с известной геометрией: истинное положение каждого сустава известно в каждом кадре.</summary>
    internal static class Synth
    {
        public const double Upper = 0.28;
        public const double Lower = 0.26;
        public static readonly double[] Shoulder = { 0.2, 0.4, 2.5 };

        public static double[] Norm(double x, double y, double z)
        {
            var l = Math.Sqrt((x * x) + (y * y) + (z * z));
            return new[] { x / l, y / l, z / l };
        }

        /// <summary>Истинные плечо, локоть и кисть в кадре i (30 кадров в секунду): рука плавно двигается, угол сгиба далёк от пределов.</summary>
        public static (double[] S, double[] E, double[] W) Arm(int i)
        {
            var t = i / 30.0;
            var d1 = Norm(0.3, -1.0, 0.2 * Math.Sin(t));
            var d2 = Norm(0.8, 0.5 + (0.3 * Math.Sin(0.7 * t)), -0.4);
            var e = new[] { Shoulder[0] + (Upper * d1[0]), Shoulder[1] + (Upper * d1[1]), Shoulder[2] + (Upper * d1[2]) };
            var w = new[] { e[0] + (Lower * d2[0]), e[1] + (Lower * d2[1]), e[2] + (Lower * d2[2]) };
            return (Shoulder, e, w);
        }

        public static RawJoint J(string name, double[] p, string? state = "tracked", double? conf = null) => new RawJoint(name, p[0], p[1], p[2], conf, state);

        public static SkeletonFrame Frame(int i, params RawJoint[] joints) => new SkeletonFrame(i * 33333L, i * 333330L, new List<TrackedUser> { new TrackedUser(1, joints) });

        public static SkeletonFrame KinectArm(int i, string elbowState = "tracked", double[]? elbowOverride = null, bool wristMissing = false)
        {
            var (s, e, w) = Arm(i);
            return Frame(
                i,
                J("ShoulderLeft", s),
                J("ElbowLeft", elbowOverride ?? e, elbowState),
                J("WristLeft", wristMissing ? new[] { 0.0, 0.0, 0.0 } : w, wristMissing ? "not-tracked" : "tracked"));
        }

        public static double Dist(double[] a, ReconstructedJoint b) => Math.Sqrt(Math.Pow(a[0] - b.X, 2) + Math.Pow(a[1] - b.Y, 2) + Math.Pow(a[2] - b.Z, 2));

        public static double Dist(ReconstructedJoint a, ReconstructedJoint b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2) + Math.Pow(a.Z - b.Z, 2));
    }
}

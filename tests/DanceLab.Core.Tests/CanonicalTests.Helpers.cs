using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Синтетические канонические позы и позы реконструкции для проверки канонизации и предварительной оценки (specs/player/player.md, T2).</summary>
    internal static class CanonSynth
    {
        public const double Leg = 0.8;      // бедро 0.4 + голень 0.4
        public const double UpperArm = 0.28;
        public const double LowerArm = 0.26;

        public static ReconstructedJoint J(string name, double x, double y, double z, JointOrigin origin = JointOrigin.Measured) =>
            new ReconstructedJoint(name, x, y, z, origin, origin == JointOrigin.Invalid ? 0 : 1);

        /// <summary>Стоящая фигура лицом к +Z: левая рука вперёд, правая вниз (зеркальная асимметрия для инварианта).</summary>
        public static ReconstructedPose Figure(long timeUs = 0, JointOrigin leftWristOrigin = JointOrigin.Measured) => new ReconstructedPose(timeUs, new List<ReconstructedJoint>
        {
            J("SpineBase", 0, 0.95, 0),
            J("SpineMid", 0, 1.25, 0),
            J("Neck", 0, 1.45, 0),
            J("Head", 0, 1.60, 0),
            J("ShoulderLeft", 0.25, 1.40, 0),
            J("ShoulderRight", -0.25, 1.40, 0),
            J("ElbowLeft", 0.25, 1.40, UpperArm),
            J("ElbowRight", -0.25, 1.40 - UpperArm, 0),
            J("WristLeft", 0.25, 1.40, UpperArm + LowerArm, leftWristOrigin),
            J("WristRight", -0.25, 1.40 - UpperArm - LowerArm, 0),
            J("HipLeft", 0.10, 0.90, 0),
            J("HipRight", -0.10, 0.90, 0),
            J("KneeLeft", 0.10, 0.50, 0),
            J("KneeRight", -0.10, 0.50, 0),
            J("AnkleLeft", 0.10, 0.10, 0),
            J("AnkleRight", -0.10, 0.10, 0),
        });

        /// <summary>Та же фигура, торс наклонён вперёд на 45°, голова наклонена вбок-вверх от шеи.</summary>
        public static ReconstructedPose FigureLean(long timeUs = 0) => new ReconstructedPose(timeUs, new List<ReconstructedJoint>
        {
            J("SpineBase", 0, 0.95, 0),
            J("SpineMid", 0, 1.25, 0.35),
            J("Neck", 0, 1.45, 0.5),
            J("Head", 0.1, 1.60, 0.5),
            J("ShoulderLeft", 0.25, 1.40, 0.45),
            J("ShoulderRight", -0.25, 1.40, 0.45),
            J("ElbowLeft", 0.25, 1.40, 0.45 + UpperArm),
            J("ElbowRight", -0.25, 1.40 - UpperArm, 0.45),
            J("WristLeft", 0.25, 1.40, 0.45 + UpperArm + LowerArm),
            J("WristRight", -0.25, 1.40 - UpperArm - LowerArm, 0.45),
            J("HipLeft", 0.10, 0.90, 0),
            J("HipRight", -0.10, 0.90, 0),
            J("KneeLeft", 0.10, 0.50, 0),
            J("KneeRight", -0.10, 0.50, 0),
            J("AnkleLeft", 0.10, 0.10, 0),
            J("AnkleRight", -0.10, 0.10, 0),
        });

        public static Dictionary<string, LimbLengths> Bones() => new Dictionary<string, LimbLengths>
        {
            ["ArmLeft"] = new LimbLengths(UpperArm, LowerArm),
            ["ArmRight"] = new LimbLengths(UpperArm, LowerArm),
            ["LegLeft"] = new LimbLengths(0.4, 0.4),
            ["LegRight"] = new LimbLengths(0.4, 0.4),
        };

        public static double[] RotX(double[] v, double a)
        {
            var c = Math.Cos(a);
            var s = Math.Sin(a);
            return new[] { v[0], (v[1] * c) - (v[2] * s), (v[1] * s) + (v[2] * c) };
        }

        /// <summary>Кадр эталона с плавным движением всех восьми костей и торса (амплитуда 0.5 рад, 0.5 Гц).</summary>
        public static CanonicalFrame Motion(double t)
        {
            var amplitude = 0.5;
            var freq = 0.5;
            var bases = new double[8][]
            {
                new[] { 0.0, 0.0, 1.0 }, new[] { 0.0, 0.0, 1.0 }, new[] { 0.0, 0.0, 1.0 }, new[] { 0.0, 0.0, 1.0 },
                new[] { 0.0, -1.0, 0.0 }, new[] { 0.0, -1.0, 0.0 }, new[] { 0.0, -1.0, 0.0 }, new[] { 0.0, -1.0, 0.0 },
            };
            var bones = new double[24];
            var valid = new bool[8];
            for (var i = 0; i < 8; i++)
            {
                var angle = amplitude * Math.Sin((2 * Math.PI * freq * t) + (0.7 * i));
                var v = RotX(bases[i], angle);
                bones[i * 3] = v[0];
                bones[(i * 3) + 1] = v[1];
                bones[(i * 3) + 2] = v[2];
                valid[i] = true;
            }

            var w = 2 * Math.PI * freq;
            return new CanonicalFrame(
                t,
                bones,
                valid,
                0.2 * Math.Sin(w * t),
                0.1 * Math.Sin((w * t) + 2.0),
                0.05 * Math.Sin(w * t),
                0.3 * Math.Sin((w * t) / 2.0),
                0.15 * Math.Sin(((w * t) / 2.0) + 1.0),
                0.9,
                0.5 * Math.Sin((w * t) / 3.0));
        }

        /// <summary>Кадр, у всех валидных костей направление (0,-1,0), повёрнутое на angle вокруг X.</summary>
        public static CanonicalFrame Tilted(double angle, int validBones = 8)
        {
            var bones = new double[24];
            var valid = new bool[8];
            var v = RotX(new[] { 0.0, -1.0, 0.0 }, angle);
            for (var i = 0; i < 8; i++)
            {
                bones[i * 3] = v[0];
                bones[(i * 3) + 1] = v[1];
                bones[(i * 3) + 2] = v[2];
                valid[i] = i < validBones;
            }

            return new CanonicalFrame(0, bones, valid, 0, 0, 0, 0, 0, 0.9, 0);
        }

        public static CanonicalTrack Track(int frames, double fps)
        {
            var list = new List<CanonicalFrame>();
            for (var k = 0; k < frames; k++)
            {
                list.Add(Motion(k / fps));
            }

            return new CanonicalTrack(fps, 0.7111, list, "synth", "synth.mp4");
        }

        /// <summary>Кадр с костями, переставленными местами (зеркальная подмена сторон).</summary>
        public static CanonicalFrame Mirror(CanonicalFrame f)
        {
            var bones = new double[24];
            var valid = new bool[8];
            int[] pairs = { 1, 0, 3, 2, 5, 4, 7, 6 };
            for (var i = 0; i < 8; i++)
            {
                var j = pairs[i];
                bones[i * 3] = f.Bones[j * 3];
                bones[(i * 3) + 1] = f.Bones[(j * 3) + 1];
                bones[(i * 3) + 2] = f.Bones[(j * 3) + 2];
                valid[i] = f.BoneValid[j];
            }

            return new CanonicalFrame(f.TSec, bones, valid, f.TorsoLeanRad, f.TorsoTurnRad, f.HeadTiltRad, f.RootForward, f.RootSide, f.RootHeight, f.HeadingRad);
        }

        public static void AssertBone(CanonicalFrame f, string name, double x, double y, double z, int precision = 9)
        {
            var b = f.Bone(name);
            Assert.True(b.HasValue, "нет кости " + name);
            Assert.Equal(x, b!.Value.X, precision);
            Assert.Equal(y, b!.Value.Y, precision);
            Assert.Equal(z, b!.Value.Z, precision);
        }
    }
}

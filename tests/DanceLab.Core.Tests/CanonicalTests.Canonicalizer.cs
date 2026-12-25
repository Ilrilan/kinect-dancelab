using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class CanonicalTests
    {
        [Fact]
        public void ToCanonicalBuildsTorsoFrameBoneDirections()
        {
            var f = Canonicalizer.ToCanonical(CanonSynth.Figure(333333), CanonSynth.Bones(), CanonSynth.Leg);
            Assert.Equal(0.333333, f.TSec, 6);
            CanonSynth.AssertBone(f, "uArmL", 0, 0, 1);
            CanonSynth.AssertBone(f, "lArmL", 0, 0, 1);
            CanonSynth.AssertBone(f, "uArmR", 0, -1, 0);
            CanonSynth.AssertBone(f, "lArmR", 0, -1, 0);
            CanonSynth.AssertBone(f, "thighL", 0, -1, 0);
            CanonSynth.AssertBone(f, "thighR", 0, -1, 0);
            CanonSynth.AssertBone(f, "shinL", 0, -1, 0);
            CanonSynth.AssertBone(f, "shinR", 0, -1, 0);
            Assert.All(f.BoneValid, v => Assert.True(v));
            Assert.Equal(0.0, f.TorsoLeanRad, 9);
            Assert.Equal(0.0, f.TorsoTurnRad, 9);
            Assert.Equal(0.0, f.HeadingRad, 9);
            Assert.Equal(0.95 / CanonSynth.Leg, f.RootHeight, 9);
            Assert.Equal(0.0, f.RootForward, 9);
            Assert.Equal(0.0, f.RootSide, 9);
        }

        /// <summary>S15: высота корня считается от пола сцены floorYm, по умолчанию 0 — прежнее поведение.</summary>
        [Fact]
        public void ToCanonicalRootHeightIsAboveSceneFloor()
        {
            var aboveZero = Canonicalizer.ToCanonical(CanonSynth.Figure(), CanonSynth.Bones(), CanonSynth.Leg);
            Assert.Equal(0.95 / CanonSynth.Leg, aboveZero.RootHeight, 9);

            var aboveFloor = Canonicalizer.ToCanonical(CanonSynth.Figure(), CanonSynth.Bones(), CanonSynth.Leg, 0.10);
            Assert.Equal(0.85 / CanonSynth.Leg, aboveFloor.RootHeight, 9);
        }

        [Fact]
        public void ToCanonicalComputesLeanAndHeadTilt()
        {
            var f = Canonicalizer.ToCanonical(CanonSynth.FigureLean(), CanonSynth.Bones(), CanonSynth.Leg);
            Assert.Equal(Math.PI / 4.0, f.TorsoLeanRad, 6);
            Assert.InRange(f.HeadTiltRad, 0.92, 0.96);
            Assert.Equal(0.0, f.HeadingRad, 9);
            Assert.True(f.TorsoTurnRad == 0.0 || Math.Abs(f.TorsoTurnRad) < 1e-6, "наклон вперёд не должен давать скрутку");
        }

        /// <summary>T13/P0.1: «шея» для оси вверх — середина плеч (конвенция эталона canonical_export.py);
        /// сустав Neck трекера, стоящий выше середины плеч, фрейм не сдвигает.</summary>
        [Fact]
        public void NeckJointAboveShouldersDoesNotAffectTorsoFrame()
        {
            // наклонённая фигура, Neck поднят на 10 см выше середины плеч: (0, 1.50, 0.45)
            var withNeck = new List<ReconstructedJoint>();
            foreach (var j in CanonSynth.FigureLean().Joints)
            {
                withNeck.Add(j.Name == "Neck"
                    ? new ReconstructedJoint("Neck", 0.0, 1.50, 0.45, j.Origin, j.Confidence)
                    : j);
            }

            // та же фигура вовсе без сустава Neck
            var withoutNeck = new List<ReconstructedJoint>();
            foreach (var j in withNeck)
            {
                if (j.Name != "Neck")
                {
                    withoutNeck.Add(j);
                }
            }

            var a = Canonicalizer.ToCanonical(new ReconstructedPose(0, withNeck), CanonSynth.Bones(), CanonSynth.Leg);
            var b = Canonicalizer.ToCanonical(new ReconstructedPose(0, withoutNeck), CanonSynth.Bones(), CanonSynth.Leg);
            for (var i = 0; i < CanonicalFrame.BoneCount * 3; i++)
            {
                Assert.Equal(a.Bones[i], b.Bones[i], 9);
            }

            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                Assert.Equal(a.BoneValid[i], b.BoneValid[i]);
            }

            Assert.Equal(a.TorsoLeanRad, b.TorsoLeanRad, 9);
            Assert.Equal(a.TorsoTurnRad, b.TorsoTurnRad, 9);
            Assert.Equal(a.HeadingRad, b.HeadingRad, 9);

            // ось вверх — от корня к середине плеч (наклон торса 45°); от Neck было бы atan2(0.45, 0.55) ≈ 0.686
            Assert.Equal(Math.PI / 4.0, a.TorsoLeanRad, 9);
        }

        /// <summary>T13/P0.1: без валидных плеч ось вверх падает на сустав Neck (прежнее поведение), не на грудь.</summary>
        [Fact]
        public void WithoutShouldersUpAxisFallsBackToNeckJoint()
        {
            // фигура без плеч: Neck (0,1.45,0.5) даёт lean 45°, грудь (0,1.25,0.35) дала бы atan2(0.35,0.30) ≈ 0.862
            var noShoulders = new List<ReconstructedJoint>();
            foreach (var j in CanonSynth.FigureLean().Joints)
            {
                if (j.Name != "ShoulderLeft" && j.Name != "ShoulderRight")
                {
                    noShoulders.Add(j);
                }
            }

            var f = Canonicalizer.ToCanonical(new ReconstructedPose(0, noShoulders), CanonSynth.Bones(), CanonSynth.Leg);
            Assert.Equal(Math.PI / 4.0, f.TorsoLeanRad, 9);

            // плечи есть, но помечены Invalid — тоже fallback на Neck
            var invalidShoulders = new List<ReconstructedJoint>();
            foreach (var j in CanonSynth.FigureLean().Joints)
            {
                invalidShoulders.Add(j.Name == "ShoulderLeft" || j.Name == "ShoulderRight"
                    ? new ReconstructedJoint(j.Name, j.X, j.Y, j.Z, JointOrigin.Invalid, 0)
                    : j);
            }

            var f2 = Canonicalizer.ToCanonical(new ReconstructedPose(0, invalidShoulders), CanonSynth.Bones(), CanonSynth.Leg);
            Assert.Equal(Math.PI / 4.0, f2.TorsoLeanRad, 9);
        }

        /// <summary>Инвариант player S6: поворот в комнате и перемещение не меняют направления костей; поворот меняет heading.</summary>
        [Fact]
        public void ToCanonicalIsInvariantUnderWorldRotationAndTranslation()
        {
            var baseFrame = Canonicalizer.ToCanonical(CanonSynth.Figure(), CanonSynth.Bones(), CanonSynth.Leg);

            // поворот вокруг вертикали на 90°: (x, y, z) -> (z, y, -x)
            var rotated = new List<ReconstructedJoint>();
            foreach (var j in CanonSynth.Figure().Joints)
            {
                rotated.Add(new ReconstructedJoint(j.Name, j.Z, j.Y, -j.X, j.Origin, j.Confidence));
            }

            var rotatedFrame = Canonicalizer.ToCanonical(new ReconstructedPose(0, rotated), CanonSynth.Bones(), CanonSynth.Leg);
            Assert.Equal(Math.PI / 2.0, rotatedFrame.HeadingRad, 9);
            for (var i = 0; i < 24; i++)
            {
                Assert.Equal(baseFrame.Bones[i], rotatedFrame.Bones[i], 9);
            }

            // сдвиг в комнате: ориентация и heading не меняются
            var moved = new List<ReconstructedJoint>();
            foreach (var j in CanonSynth.Figure().Joints)
            {
                moved.Add(new ReconstructedJoint(j.Name, j.X + 0.5, j.Y + 2.0, j.Z - 1.0, j.Origin, j.Confidence));
            }

            var movedFrame = Canonicalizer.ToCanonical(new ReconstructedPose(0, moved), CanonSynth.Bones(), CanonSynth.Leg);
            Assert.Equal(0.0, movedFrame.HeadingRad, 9);
            for (var i = 0; i < 24; i++)
            {
                Assert.Equal(baseFrame.Bones[i], movedFrame.Bones[i], 9);
            }

            Assert.Equal((0.95 + 2.0) / CanonSynth.Leg, movedFrame.RootHeight, 9);
        }

        [Fact]
        public void ToCanonicalAcceptsNuitrackAndCanonicalJointNames()
        {
            var kinect = Canonicalizer.ToCanonical(CanonSynth.Figure(), CanonSynth.Bones(), CanonSynth.Leg);
            var rename = new Dictionary<string, string>
            {
                ["SpineBase"] = "Waist", ["SpineMid"] = "Torso", ["Neck"] = "Neck", ["Head"] = "Head",
                ["ShoulderLeft"] = "LeftShoulder", ["ShoulderRight"] = "RightShoulder",
                ["ElbowLeft"] = "LeftElbow", ["ElbowRight"] = "RightElbow",
                ["WristLeft"] = "LeftWrist", ["WristRight"] = "RightWrist",
                ["HipLeft"] = "LeftHip", ["HipRight"] = "RightHip",
                ["KneeLeft"] = "LeftKnee", ["KneeRight"] = "RightKnee",
                ["AnkleLeft"] = "LeftAnkle", ["AnkleRight"] = "RightAnkle",
            };
            var joints = new List<ReconstructedJoint>();
            foreach (var j in CanonSynth.Figure().Joints)
            {
                joints.Add(new ReconstructedJoint(rename[j.Name], j.X, j.Y, j.Z, j.Origin, j.Confidence));
            }

            var nuitrack = Canonicalizer.ToCanonical(new ReconstructedPose(0, joints), CanonSynth.Bones(), CanonSynth.Leg);
            for (var i = 0; i < 24; i++)
            {
                Assert.Equal(kinect.Bones[i], nuitrack.Bones[i], 9);
            }
        }
    }
}

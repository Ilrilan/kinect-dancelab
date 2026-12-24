using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Тесты интерполяции кадров эталона (T111f8sb4, дробление CanonicalTrack.cs): сущность
    /// CanonicalFrameSampler — зажим вне диапазона, линейное смешивание костей и углов,
    /// оси торса S39, валидность костей после смешивания.
    /// </summary>
    public class CanonicalFrameSamplerTests
    {
        /// <summary>Кадр: uArmL направлена (x, 0, z), торс и корень из аргументов, остальные кости (0,-1,0).</summary>
        private static CanonicalFrame Frame(double t, double lean, double forward, double bone0X, double bone0Z, double roll = 0, double[]? basis = null, bool bone0Valid = true)
        {
            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                bones[(i * 3) + 1] = -1;
                valid[i] = true;
            }

            valid[0] = bone0Valid;
            bones[0] = bone0X;
            bones[1] = 0;
            bones[2] = bone0Z;
            return new CanonicalFrame(t, bones, valid, lean, 0, 0, forward, 0, 0.9, 0, roll, basis);
        }

        private static readonly double[] Identity = { 1, 0, 0, 0, 1, 0, 0, 0, 1 };

        private static List<CanonicalFrame> Two(double[]? basisA = null, double[]? basisB = null, bool secondBone0Valid = true)
        {
            return new List<CanonicalFrame>
            {
                Frame(0.0, 0.0, 0.0, 0, 1, 0.0, basisA),
                Frame(1.0, 0.5, 1.0, 1, 0, 0.4, basisB, secondBone0Valid),
            };
        }

        [Fact]
        public void SingleFrameIsReturnedAtAnyTime()
        {
            var frames = new List<CanonicalFrame> { Frame(0.4, 0.1, 0.2, 0, 1) };
            var s1 = CanonicalFrameSampler.Sample(frames, 0.4);
            var s2 = CanonicalFrameSampler.Sample(frames, 10.0);
            Assert.Equal(0.4, s1.TSec, 9);
            Assert.Equal(10.0, s2.TSec, 9);
            Assert.Equal(0.1, s2.TorsoLeanRad, 9);
            Assert.Equal(0.2, s2.RootForward, 9);
        }

        /// <summary>Вне диапазона трека — зажим на крайний кадр, время запрошенное.</summary>
        [Fact]
        public void ClampsOutsideFrameRange()
        {
            var frames = Two();
            var before = CanonicalFrameSampler.Sample(frames, -1.0);
            var after = CanonicalFrameSampler.Sample(frames, 2.0);
            Assert.Equal(-1.0, before.TSec, 9);
            Assert.Equal(0.0, before.TorsoLeanRad, 9);
            Assert.Equal(0.0, before.RootForward, 9);
            Assert.Equal(2.0, after.TSec, 9);
            Assert.Equal(0.5, after.TorsoLeanRad, 9);
            Assert.Equal(1.0, after.RootForward, 9);
        }

        [Fact]
        public void InterpolatesBonesAndScalarsLinearly()
        {
            var mid = CanonicalFrameSampler.Sample(Two(), 0.5);
            Assert.Equal(0.25, mid.TorsoLeanRad, 9);
            Assert.Equal(0.5, mid.RootForward, 9);
            Assert.True(mid.BoneValid[0]);
            var b = mid.Bones;
            Assert.Equal(1.0 / Math.Sqrt(2), b[0], 9);
            Assert.Equal(0.0, b[1], 9);
            Assert.Equal(1.0 / Math.Sqrt(2), b[2], 9);
            // кость вне интерполяции: (0,-1,0) у обоих кадров
            Assert.Equal(0.0, b[3], 9);
            Assert.Equal(-1.0, b[4], 9);

            var quarter = CanonicalFrameSampler.Sample(Two(), 0.25);
            Assert.Equal(0.125, quarter.TorsoLeanRad, 9);
            Assert.Equal(0.25, quarter.RootForward, 9);
        }

        /// <summary>Оси торса (S39): у обоих кадров — покомпонентно, только у одного — имеющийся, ни у одного — null.</summary>
        [Fact]
        public void InterpolatesTorsoBasisPerComponent()
        {
            var basisA = Identity;
            var basisB = new double[] { 0, 1, 0, 1, 0, 0, 0, 0, 1 };
            var mid = CanonicalFrameSampler.Sample(Two(basisA, basisB), 0.5);
            Assert.NotNull(mid.TorsoBasis);
            for (var i = 0; i < 9; i++)
            {
                Assert.Equal((basisA[i] + basisB[i]) / 2.0, mid.TorsoBasis![i], 9);
            }

            var onlyA = CanonicalFrameSampler.Sample(Two(basisA, null), 0.5);
            Assert.Equal(basisA, onlyA.TorsoBasis);

            var none = CanonicalFrameSampler.Sample(Two(null, null), 0.5);
            Assert.Null(none.TorsoBasis);
        }

        /// <summary>Кость невалидна в любом из кадров или даёт нулевой вектор — в результате невалидна.</summary>
        [Fact]
        public void InvalidatesBoneMissingInEitherFrame()
        {
            var opposite = Two(null, null, secondBone0Valid: true);
            // второй кадр: uArmL (0,0,-1) — с первым (0,0,1) середина даёт нулевой вектор
            opposite[1] = Frame(1.0, 0.5, 1.0, 0, -1);
            var zero = CanonicalFrameSampler.Sample(opposite, 0.5);
            Assert.False(zero.BoneValid[0]);
            Assert.True(zero.BoneValid[1]);

            var mixed = Two(null, null, secondBone0Valid: false);
            var invalid = CanonicalFrameSampler.Sample(mixed, 0.5);
            Assert.False(invalid.BoneValid[0]);
            Assert.True(invalid.BoneValid[1]);
        }
    }
}

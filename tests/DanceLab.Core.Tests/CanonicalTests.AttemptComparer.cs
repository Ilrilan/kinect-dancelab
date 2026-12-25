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
        /// <summary>Инвариант player S8: сравнение позы с самой собой даёт нулевое отклонение.</summary>
        [Fact]
        public void SelfComparisonGivesZeroDeviation()
        {
            var f = Canonicalizer.ToCanonical(CanonSynth.Figure(), CanonSynth.Bones(), CanonSynth.Leg);
            var c = AttemptComparer.Compare(f, f);
            Assert.Equal(0.0, c.MeanDeviationRad, 12);
            Assert.Equal(1.0, c.Coverage, 12);
            Assert.All(c.BoneDeviationRad, d => Assert.Equal(0.0, d, 12));
        }

        /// <summary>Невалидный сустав (origin Invalid) даёт Coverage меньше 1 и исключает свою кость из сравнения (player S9).</summary>
        [Fact]
        public void InvalidWristReducesCoverage()
        {
            var reference = Canonicalizer.ToCanonical(CanonSynth.Figure(), CanonSynth.Bones(), CanonSynth.Leg);
            var user = Canonicalizer.ToCanonical(CanonSynth.Figure(leftWristOrigin: JointOrigin.Invalid), CanonSynth.Bones(), CanonSynth.Leg);
            Assert.False(user.BoneValid[2]);
            var c = AttemptComparer.Compare(reference, user);
            Assert.Equal(7.0 / 8.0, c.Coverage, 12);
            Assert.Equal(0.0, c.BoneDeviationRad[2], 12);
            Assert.Equal(0.0, c.MeanDeviationRad, 12);
        }

        [Fact]
        public void EmptyPoseGivesZeroCoverage()
        {
            var reference = Canonicalizer.ToCanonical(CanonSynth.Figure(), CanonSynth.Bones(), CanonSynth.Leg);
            var empty = Canonicalizer.ToCanonical(new ReconstructedPose(0, new List<ReconstructedJoint>()), CanonSynth.Bones(), CanonSynth.Leg);
            var c = AttemptComparer.Compare(reference, empty);
            Assert.Equal(0.0, c.Coverage, 12);
            Assert.Equal(0.0, c.MeanDeviationRad, 12);
        }

        /// <summary>Инвариант «зеркальная перестановка сторон ухудшает»: у асимметричной позы подмена L/R даёт большое отклонение.</summary>
        [Fact]
        public void MirrorSwapWorsensDeviation()
        {
            var reference = Canonicalizer.ToCanonical(CanonSynth.Figure(), CanonSynth.Bones(), CanonSynth.Leg);
            var mirrored = CanonSynth.Mirror(reference);
            var self = AttemptComparer.Compare(reference, reference);
            var swap = AttemptComparer.Compare(reference, mirrored);
            Assert.True(self.MeanDeviationRad < 1e-12);
            Assert.InRange(swap.MeanDeviationRad, 0.7, 0.9);
            Assert.True(swap.MeanDeviationRad > self.MeanDeviationRad * 100.0);
        }
    }
}

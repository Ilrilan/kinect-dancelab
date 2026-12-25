using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Capture;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class PoseReconstructorTests
    {
        [Fact]
        public void NuitrackZeroConfidenceElbowIsReconstructed()
        {
            var r = new PoseReconstructor("nuitrack");
            for (var i = 0; i < 60; i++)
            {
                var (s, e, w) = Synth.Arm(i);
                r.Process(Synth.Frame(i, Synth.J("LeftShoulder", s, null, 0.8), Synth.J("LeftElbow", e, null, 0.8), Synth.J("LeftWrist", w, null, 0.8)));
            }

            var (s2, e2, w2) = Synth.Arm(60);
            var pose = r.Process(Synth.Frame(60, Synth.J("LeftShoulder", s2, null, 0.8), Synth.J("LeftElbow", new[] { 0.0, 0.0, 0.0 }, null, 0.0), Synth.J("LeftWrist", w2, null, 0.8)));
            var elbow = pose.Find("LeftElbow")!;
            Assert.Equal(JointOrigin.Reconstructed, elbow.Origin);
            Assert.InRange(Synth.Dist(e2, elbow), 0, 0.05);
        }

        [Fact]
        public void NuitrackBoneLengthDeviationMakesElbowUnreliable()
        {
            var parameters = ReconstructionParameters.ForNuitrack();
            parameters.BoneDeviationM = 0.03;
            var r = new PoseReconstructor("nuitrack", parameters);
            for (var i = 0; i < 60; i++)
            {
                var (s, e, w) = Synth.Arm(i);
                r.Process(Synth.Frame(i, Synth.J("LeftShoulder", s, null, 0.8), Synth.J("LeftElbow", e, null, 0.8), Synth.J("LeftWrist", w, null, 0.8)));
            }

            var (s2, e2, w2) = Synth.Arm(60);
            var off = new[] { e2[0] + 0.08, e2[1], e2[2] };
            var pose = r.Process(Synth.Frame(60, Synth.J("LeftShoulder", s2, null, 0.8), Synth.J("LeftElbow", off, null, 0.8), Synth.J("LeftWrist", w2, null, 0.8)));
            Assert.Equal(JointOrigin.Reconstructed, pose.Find("LeftElbow")!.Origin);
        }
    }
}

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
        public void LegIsReconstructedLikeAnArm()
        {
            var r = new PoseReconstructor("kinect-sdk-2");
            var hip = new[] { 0.1, -0.1, 2.5 };
            for (var i = 0; i < 60; i++)
            {
                var t = i / 30.0;
                var knee = new[] { 0.1, -0.1 - 0.42, 2.5 + (0.1 * Math.Sin(t)) };
                var ankle = new[] { 0.1, -0.1 - 0.42 - 0.4, knee[2] - 0.05 };
                r.Process(Synth.Frame(i, Synth.J("HipLeft", hip), Synth.J("KneeLeft", knee), Synth.J("AnkleLeft", ankle)));
            }

            var kneeTrue = new[] { 0.1, -0.52, 2.5 + (0.1 * Math.Sin(2.0)) };
            var ankleTrue = new[] { 0.1, -0.92, kneeTrue[2] - 0.05 };
            var pose = r.Process(Synth.Frame(60, Synth.J("HipLeft", hip), Synth.J("KneeLeft", new[] { 5.0, 5.0, 5.0 }, "inferred"), Synth.J("AnkleLeft", ankleTrue)));
            Assert.Equal(JointOrigin.Reconstructed, pose.Find("KneeLeft")!.Origin);
            Assert.InRange(Synth.Dist(kneeTrue, pose.Find("KneeLeft")!), 0, 0.08);
        }
    }
}

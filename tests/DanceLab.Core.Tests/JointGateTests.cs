using System;
using DanceLab.Capture;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Тесты надёжности сырого сустава: потеря, уверенность, скорость, дрожание, история (T111f8sa7).</summary>
    public class JointGateTests
    {
        private static RawJoint J(double x, double y, double z, string? state = "tracked", double? conf = null)
        {
            return new RawJoint("J", x, y, z, conf, state);
        }

        private static JointGate KinectGate(double maxSpeed = 6.0, double jitter = double.PositiveInfinity)
        {
            return new JointGate("kinect-sdk-2", new ReconstructionParameters { MaxSpeedMps = maxSpeed, JitterSecondDifferenceM = jitter });
        }

        [Fact]
        public void IsMissing_DetectsLostZeroConfidenceAndDegenerateJoints()
        {
            Assert.True(JointGate.IsMissing(J(1, 2, 3, "not-tracked")));
            Assert.True(JointGate.IsMissing(J(1, 2, 3, "tracked", 0)));
            Assert.True(JointGate.IsMissing(J(0.005, 0.005, 0.005)));
            Assert.False(JointGate.IsMissing(J(0.5, 0.5, 0.5)));
        }

        [Fact]
        public void MeasuredConfidence_ClampsToUnitAndDefaultsToOne()
        {
            Assert.Equal(1, JointGate.MeasuredConfidence(J(1, 2, 3)), 9);
            Assert.Equal(0, JointGate.MeasuredConfidence(J(1, 2, 3, "tracked", -0.5)), 9);
            Assert.Equal(1, JointGate.MeasuredConfidence(J(1, 2, 3, "tracked", 1.7)), 9);
            Assert.Equal(0.4, JointGate.MeasuredConfidence(J(1, 2, 3, "tracked", 0.4)), 9);
        }

        [Fact]
        public void BaseReliable_FollowsTrackerMarksAndNuitrackConfidence()
        {
            var kinect = KinectGate();
            Assert.True(kinect.BaseReliable(J(1, 2, 3)));
            Assert.False(kinect.BaseReliable(J(1, 2, 3, "inferred")));
            Assert.False(kinect.BaseReliable(J(1, 2, 3, "not-tracked")));
            var nuitrack = new JointGate("nuitrack", ReconstructionParameters.ForNuitrack());
            Assert.False(nuitrack.BaseReliable(J(1, 2, 3, "tracked", 0.1)));
            Assert.True(nuitrack.BaseReliable(J(1, 2, 3, "tracked", 0.5)));
            Assert.True(nuitrack.BaseReliable(J(1, 2, 3)));
        }

        [Fact]
        public void SpeedOk_AllowsFirstSampleAndRejectsTooFastJump()
        {
            var gate = KinectGate(maxSpeed: 1.0);
            Assert.True(gate.SpeedOk(J(0, 0, 0), 0));
            gate.MarkMeasured(J(0, 0, 0), 0);
            Assert.False(gate.SpeedOk(J(2, 0, 0), 500000));
            Assert.True(gate.SpeedOk(J(0.1, 0, 0), 500000));
            Assert.True(gate.SpeedOk(J(2, 0, 0), 2000000));
        }

        [Fact]
        public void JitterOk_WaitsForTwoSamplesThenChecksSecondDifference()
        {
            var gate = KinectGate(jitter: 0.01);
            gate.Observe(J(0, 0, 0));
            Assert.True(gate.JitterOk(J(0.1, 0, 0)));
            gate.Observe(J(0.1, 0, 0));
            Assert.True(gate.JitterOk(J(0.2, 0, 0)));
            Assert.False(gate.JitterOk(J(0.3, 0, 0)));
        }

        [Fact]
        public void Clear_ForgetsMeasuredJoints()
        {
            var gate = KinectGate(maxSpeed: 1.0);
            gate.MarkMeasured(J(0, 0, 0), 0);
            Assert.False(gate.SpeedOk(J(2, 0, 0), 500000));
            gate.Clear();
            Assert.True(gate.SpeedOk(J(2, 0, 0), 500000));
        }
    }
}

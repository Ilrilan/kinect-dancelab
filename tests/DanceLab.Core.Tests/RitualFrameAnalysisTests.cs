using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Классификация кадра RitualFrameAnalysis (T111f8sb2): признак человека, видимость, мерки, углы сторон.</summary>
    public class RitualFrameAnalysisTests
    {
        private const double FloorYm = 0.0;

        private const double HeadY = 1.70;

        private const double UpperArmM = 0.28;

        private const double ForearmM = 0.26;

        private static ReconstructedJoint J(string name, double x, double y, double z)
        {
            return new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1);
        }

        /// <summary>Поза с заданными углами обеих рук; withHead false убирает голову (видимости целиком нет).</summary>
        private static ReconstructedPose Pose(double leftDeg, double rightDeg, JointOrigin ankleOrigin = JointOrigin.Measured, bool withHead = true)
        {
            var leftRad = leftDeg * Math.PI / 180.0;
            var rightRad = rightDeg * Math.PI / 180.0;
            var leftElbowX = -0.20 - (UpperArmM * Math.Sin(leftRad));
            var leftElbowY = 1.40 - (UpperArmM * Math.Cos(leftRad));
            var rightElbowX = 0.20 + (UpperArmM * Math.Sin(rightRad));
            var rightElbowY = 1.40 - (UpperArmM * Math.Cos(rightRad));
            var ankleConfidence = ankleOrigin == JointOrigin.Invalid ? 0.0 : 1.0;

            var joints = new List<ReconstructedJoint>();
            if (withHead)
            {
                joints.Add(J("Head", 0, HeadY, 0));
            }

            joints.Add(J("ShoulderLeft", -0.20, 1.40, 0));
            joints.Add(J("ShoulderRight", 0.20, 1.40, 0));
            joints.Add(J("ElbowLeft", leftElbowX, leftElbowY, 0));
            joints.Add(J("ElbowRight", rightElbowX, rightElbowY, 0));
            joints.Add(J("WristLeft", leftElbowX - (ForearmM * Math.Sin(leftRad)), leftElbowY - (ForearmM * Math.Cos(leftRad)), 0));
            joints.Add(J("WristRight", rightElbowX + (ForearmM * Math.Sin(rightRad)), rightElbowY - (ForearmM * Math.Cos(rightRad)), 0));
            joints.Add(J("HipLeft", -0.10, 0.90, 0));
            joints.Add(J("HipRight", 0.10, 0.90, 0));
            joints.Add(J("KneeLeft", -0.10, 0.50, 0));
            joints.Add(J("KneeRight", 0.10, 0.50, 0));
            joints.Add(new ReconstructedJoint("AnkleLeft", -0.10, 0.10, 0, ankleOrigin, ankleConfidence));
            joints.Add(new ReconstructedJoint("AnkleRight", 0.10, 0.10, 0, ankleOrigin, ankleConfidence));

            return new ReconstructedPose(0, joints);
        }

        [Fact]
        public void NullPose_NoHuman_NotVisible_NullMeasures()
        {
            var analysis = RitualFrameAnalysis.Analyze(null, FloorYm, RitualTracker.SideDiffMaxDeg);

            Assert.False(analysis.Human);
            Assert.False(analysis.Visible);
            Assert.Null(analysis.Measures);
            Assert.True(double.IsNaN(analysis.LeftDeg));
            Assert.True(double.IsNaN(analysis.RightDeg));
        }

        [Fact]
        public void SettlePose_IsHuman_IsVisible_MeasuresValid()
        {
            var analysis = RitualFrameAnalysis.Analyze(Pose(0, 0), FloorYm, RitualTracker.SideDiffMaxDeg);

            Assert.True(analysis.Human);
            Assert.True(analysis.Visible);
            Assert.NotNull(analysis.Measures);
            Assert.True(analysis.Measures!.IsValid);
            Assert.Equal(1.88, analysis.Measures!.HeightM, 9);
        }

        [Fact]
        public void ArmsOutPose_AnglesMatchRequested()
        {
            var analysis = RitualFrameAnalysis.Analyze(Pose(90, 90), FloorYm, RitualTracker.SideDiffMaxDeg);

            Assert.True(analysis.Human);
            Assert.Equal(90.0, analysis.LeftDeg, 6);
            Assert.Equal(90.0, analysis.RightDeg, 6);
        }

        [Fact]
        public void MissingHead_NotVisible_NoHuman_InvalidMeasures()
        {
            var analysis = RitualFrameAnalysis.Analyze(Pose(0, 0, withHead: false), FloorYm, RitualTracker.SideDiffMaxDeg);

            Assert.False(analysis.Visible);
            Assert.False(analysis.Human);
            Assert.NotNull(analysis.Measures);
            Assert.False(analysis.Measures!.IsValid);
        }

        [Fact]
        public void InvalidAnkles_NotVisible_NoHuman()
        {
            var analysis = RitualFrameAnalysis.Analyze(Pose(0, 0, JointOrigin.Invalid), FloorYm, RitualTracker.SideDiffMaxDeg);

            Assert.False(analysis.Visible);
            Assert.False(analysis.Human);
        }

        [Fact]
        public void SideDifferenceTooBig_NotHuman_ButVisible()
        {
            var analysis = RitualFrameAnalysis.Analyze(Pose(90, 20), FloorYm, RitualTracker.SideDiffMaxDeg);

            Assert.True(analysis.Visible);
            Assert.False(analysis.Human);
        }

        [Fact]
        public void CustomSideDiffLimit_IsUsedForHumanDecision()
        {
            // Разница сторон 70 больше стандартных 25, но укладывается в переданный лимит 80.
            var analysis = RitualFrameAnalysis.Analyze(Pose(90, 20), FloorYm, 80.0);

            Assert.True(analysis.Human);
        }
    }
}

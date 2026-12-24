using System;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>T111f8sb8: вспомогательные расчёты мерок, вынесенные из BodyMeasures.</summary>
    public sealed class MeasureGeometryTests
    {
        [Fact]
        public void Dist_ComputesSpatialDistance()
        {
            var a = new Point3(0.0, 0.0, 0.0);
            var b = new Point3(3.0, 4.0, 0.0);

            Assert.Equal(5.0, MeasureGeometry.Dist(a, b), 10);
        }

        [Fact]
        public void Dist_SamePoint_IsZero()
        {
            var a = new Point3(1.25, -0.5, 2.0);

            Assert.Equal(0.0, MeasureGeometry.Dist(a, a), 10);
        }

        [Fact]
        public void Mid_ReturnsSegmentMidpoint()
        {
            var a = new Point3(1.0, 2.0, 3.0);
            var b = new Point3(3.0, 4.0, 7.0);
            var mid = MeasureGeometry.Mid(a, b);

            Assert.Equal(2.0, mid.X, 10);
            Assert.Equal(3.0, mid.Y, 10);
            Assert.Equal(5.0, mid.Z, 10);
        }

        [Fact]
        public void ElevationDeg_ArmAlongBody_IsZero()
        {
            var shoulder = new Point3(0.0, 1.5, 0.0);
            var elbow = new Point3(0.0, 1.25, 0.0);

            Assert.Equal(0.0, MeasureGeometry.ElevationDeg(shoulder, elbow), 10);
        }

        [Fact]
        public void ElevationDeg_HorizontalArm_IsNinety()
        {
            var shoulder = new Point3(0.0, 1.5, 0.0);
            var elbow = new Point3(0.5, 1.5, 0.0);

            Assert.Equal(90.0, MeasureGeometry.ElevationDeg(shoulder, elbow), 10);
        }

        [Fact]
        public void ElevationDeg_ArmUp_IsOneEighty()
        {
            var shoulder = new Point3(0.0, 1.5, 0.0);
            var elbow = new Point3(0.0, 2.0, 0.0);

            Assert.Equal(180.0, MeasureGeometry.ElevationDeg(shoulder, elbow), 10);
        }

        [Fact]
        public void ElevationDeg_ZeroLength_IsNaN()
        {
            var shoulder = new Point3(1.0, 1.0, 1.0);

            Assert.True(double.IsNaN(MeasureGeometry.ElevationDeg(shoulder, shoulder)));
        }

        [Fact]
        public void Of_TakesJointCoordinates()
        {
            var joint = new ReconstructedJoint("Head", 1.5, 2.5, 3.5, JointOrigin.Measured, 1.0);

            var p = MeasureGeometry.Of(joint);

            Assert.Equal(1.5, p.X, 10);
            Assert.Equal(2.5, p.Y, 10);
            Assert.Equal(3.5, p.Z, 10);
        }
    }
}

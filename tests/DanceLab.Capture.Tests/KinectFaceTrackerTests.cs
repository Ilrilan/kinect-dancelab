using System;
using System.Collections.Generic;
using DanceLab.Capture.Kinect;
using Xunit;

namespace DanceLab.Capture.Tests
{
    /// <summary>
    /// Части KinectFaceTracker, которым живой сенсор не нужен (T111f8sc3): выбор тела для лица,
    /// математика кватерниона головы, поведение до открытия источника лица.
    /// </summary>
    public class KinectFaceTrackerTests
    {
        [Fact]
        public void FaceBindsToBody_WithBodyId_MatchesOnlyThatBody()
        {
            Assert.True(KinectFaceTracker.FaceBindsToBody(7, 7, firstTracked: false));
            Assert.False(KinectFaceTracker.FaceBindsToBody(7, 8, firstTracked: true));
        }

        [Fact]
        public void FaceBindsToBody_WithoutBodyId_UsesFirstTracked()
        {
            Assert.True(KinectFaceTracker.FaceBindsToBody(null, 7, firstTracked: true));
            Assert.False(KinectFaceTracker.FaceBindsToBody(null, 8, firstTracked: false));
        }

        [Fact]
        public void QuaternionToPitchYaw_Identity_IsZero()
        {
            KinectFaceTracker.QuaternionToPitchYaw(0, 0, 0, 1, out var pitch, out var yaw);
            Assert.Equal(0, pitch, 6);
            Assert.Equal(0, yaw, 6);
        }

        [Fact]
        public void QuaternionToPitchYaw_QuarterTurnAroundY_GivesYaw90()
        {
            var s = Math.Sqrt(0.5);
            KinectFaceTracker.QuaternionToPitchYaw(0, s, 0, s, out var pitch, out var yaw);
            Assert.Equal(0, pitch, 6);
            Assert.Equal(90, yaw, 3);
        }

        [Fact]
        public void QuaternionToPitchYaw_QuarterTurnAroundX_GivesPitch90()
        {
            var s = Math.Sqrt(0.5);
            KinectFaceTracker.QuaternionToPitchYaw(s, 0, 0, s, out var pitch, out var yaw);
            Assert.Equal(90, pitch, 3);
            Assert.Equal(0, yaw, 6);
        }

        [Fact]
        public void HasSource_FalseUntilOpen_AndCloseWithoutOpenIsSafe()
        {
            var tracker = new KinectFaceTracker();
            Assert.False(tracker.HasSource);
            tracker.Close();
            Assert.False(tracker.HasSource);
        }

        [Fact]
        public void ApplyTo_BeforeAnyFaceFrame_NoTrackedFaceAndNoAngles()
        {
            var tracker = new KinectFaceTracker();
            var other = new Dictionary<string, object>();
            tracker.ApplyTo(other, 2);
            Assert.False((bool)other["faceTracked"]);
            Assert.Equal(string.Empty, other["faceLookingAway"]);
            Assert.Equal(string.Empty, other["faceEngaged"]);
            Assert.DoesNotContain("faceYawDeg", (IEnumerable<string>)other.Keys);
            Assert.DoesNotContain("faceBodyId", (IEnumerable<string>)other.Keys);
        }
    }
}

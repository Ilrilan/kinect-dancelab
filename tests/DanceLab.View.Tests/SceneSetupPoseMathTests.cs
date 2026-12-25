// T111f8sl2: безоконная проверка SceneSetupPoseMath — геометрия положения игрока
// для настройки сцены (вынесено из SceneSetupFeature: SceneSetupPlayerPosition,
// SceneSetupPlayerOffset). Окно не создаётся.

using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>SceneSetupPoseMath: позиция по плечам кадра и смещение от центра настройки.</summary>
    public class SceneSetupPoseMathTests
    {
        private static ReconstructedPose Pose(params ReconstructedJoint[] joints)
        {
            return new ReconstructedPose(0, new List<ReconstructedJoint>(joints));
        }

        private static ReconstructedJoint J(string name, double x, double y, double z)
        {
            return new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1.0);
        }

        private static ReconstructedPose Shoulders(double leftX, double rightX)
        {
            return Pose(J("ShoulderLeft", leftX, 0, 3), J("ShoulderRight", rightX, 0, 3));
        }

        [Fact]
        public void Position_NullPose_ReturnsNull()
        {
            Assert.Null(SceneSetupPoseMath.PlayerPosition(null));
        }

        [Fact]
        public void Position_WithoutShoulders_ReturnsNull()
        {
            Assert.Null(SceneSetupPoseMath.PlayerPosition(Pose(J("Head", 0, 1.7, 3))));
        }

        [Fact]
        public void Position_InvalidShoulderOrigin_ReturnsNull()
        {
            var pose = Pose(J("ShoulderLeft", -0.5, 0, 3),
                new ReconstructedJoint("ShoulderRight", 0.5, 0, 3, JointOrigin.Invalid, 0.0));
            Assert.Null(SceneSetupPoseMath.PlayerPosition(pose));
        }

        [Fact]
        public void Position_ReturnsMidpointAndLeftDirection()
        {
            var p = SceneSetupPoseMath.PlayerPosition(Shoulders(-0.5, 0.5));

            Assert.NotNull(p);
            Assert.Equal(0.0, p.Value.X, 10);
            Assert.Equal(3.0, p.Value.Z, 10);
            Assert.Equal(-1.0, p.Value.LeftX, 10);
            Assert.Equal(0.0, p.Value.LeftZ, 10);
        }

        [Fact]
        public void Position_MergedShoulders_ReturnsNull()
        {
            Assert.Null(SceneSetupPoseMath.PlayerPosition(Shoulders(0.2, 0.2)));
        }

        [Fact]
        public void Offset_NanCenter_ReturnsNull()
        {
            Assert.Null(SceneSetupPoseMath.PlayerOffset(Shoulders(-0.5, 0.5), double.NaN, 3.0));
        }

        [Fact]
        public void Offset_NoPerson_ReturnsNull()
        {
            Assert.Null(SceneSetupPoseMath.PlayerOffset(null, 0.0, 3.0));
        }

        [Fact]
        public void Offset_Sign_PlusTowardPlayerLeftHand()
        {
            // игрок сместился в сторону левой руки (минус X сенсора) — смещение положительное
            var toLeft = SceneSetupPoseMath.PlayerOffset(Shoulders(-0.7, -0.3), 0.0, 3.0);
            Assert.NotNull(toLeft);
            Assert.Equal(0.5, toLeft.GetValueOrDefault(), 10);
            // в сторону правой руки — отрицательное
            var toRight = SceneSetupPoseMath.PlayerOffset(Shoulders(0.3, 0.7), 0.0, 3.0);
            Assert.NotNull(toRight);
            Assert.Equal(-0.5, toRight.GetValueOrDefault(), 10);
        }
    }
}

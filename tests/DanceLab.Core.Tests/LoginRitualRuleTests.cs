// T111f8k: чистые правила счёта «три счёта» (S63, S111, T109s): корень позы — SpineBase/Waist
// напрямую, иначе суставы «root», иначе середина бёдер (в том числе по альтернативным именам
// LeftHip/RightHip); невалидные суставы корня пропускаются, без корня — null. «Ноги не видно» —
// голова валидна, а лодыжки нет или невалидны; головы нет — ног не «нет».

using System.Collections.Generic;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Правила LoginRitualRule (specs/player/trial-scene.md, S111, S63, T111f8k): корень по
    /// SpineBase, пропуск невалидного происхождения, середина бёдер и альтернативные имена,
    /// null без корня; признак «ног не видно» по голове и лодыжкам.
    /// </summary>
    public class LoginRitualRuleTests
    {
        /// <summary>Поза из списка суставов.</summary>
        private static ReconstructedPose Pose(params ReconstructedJoint[] joints)
        {
            return new ReconstructedPose(0, new List<ReconstructedJoint>(joints));
        }

        /// <summary>Сустав с происхождением по умолчанию Measured.</summary>
        private static ReconstructedJoint J(string name, double x, double y, double z,
            JointOrigin origin = JointOrigin.Measured)
        {
            return new ReconstructedJoint(name, x, y, z, origin, 1.0);
        }

        /// <summary>Корень по SpineBase напрямую.</summary>
        [Fact]
        public void Root_SpineBase_Direct()
        {
            var pose = Pose(J("SpineBase", 0.3, 0.9, 2.1));
            Assert.Equal(new Vec3(0.3, 0.9, 2.1), LoginRitualRule.RitualRootPosition(pose));
        }

        /// <summary>Невалидный SpineBase пропускается: корень по Waist.</summary>
        [Fact]
        public void Root_SkipsInvalidSpineBase_UsesWaist()
        {
            var pose = Pose(J("SpineBase", 9, 9, 9, JointOrigin.Invalid), J("Waist", 0.1, 1.0, 2.5));
            Assert.Equal(new Vec3(0.1, 1.0, 2.5), LoginRitualRule.RitualRootPosition(pose));
        }

        /// <summary>SpineBase и Waist невалидны: корень по суставу «root».</summary>
        [Fact]
        public void Root_ThirdName()
        {
            var pose = Pose(
                J("SpineBase", 9, 9, 9, JointOrigin.Invalid),
                J("Waist", 9, 9, 9, JointOrigin.Invalid),
                J("root", 0.0, 0.0, 5.0));
            Assert.Equal(new Vec3(0.0, 0.0, 5.0), LoginRitualRule.RitualRootPosition(pose));
        }

        /// <summary>Корня нет: середина бёдер по HipLeft/HipRight.</summary>
        [Fact]
        public void Root_HipsMidpoint()
        {
            var pose = Pose(J("HipLeft", 0.0, 1.0, 0.0), J("HipRight", 2.0, 1.0, 0.0));
            Assert.Equal(new Vec3(1.0, 1.0, 0.0), LoginRitualRule.RitualRootPosition(pose));
        }

        /// <summary>Корня нет, Kinect-имён бёдер нет: альтернативные имена LeftHip/RightHip.</summary>
        [Fact]
        public void Root_AlternativeHipNames()
        {
            var pose = Pose(J("LeftHip", 0.2, 1.0, 0.4), J("RightHip", 0.6, 1.0, 0.4));
            Assert.Equal(new Vec3(0.4, 1.0, 0.4), LoginRitualRule.RitualRootPosition(pose));
        }

        /// <summary>Одно бедро невалидно: середину не из чего считать — null.</summary>
        [Fact]
        public void Root_OneHipInvalid_Null()
        {
            var pose = Pose(J("HipLeft", 0.0, 1.0, 0.0), J("HipRight", 2.0, 1.0, 0.0, JointOrigin.Invalid));
            Assert.Null(LoginRitualRule.RitualRootPosition(pose));
        }

        /// <summary>Суставов корня нет совсем — null.</summary>
        [Fact]
        public void Root_NoRootJoints_Null()
        {
            var pose = Pose(J("Head", 0.0, 1.7, 2.0));
            Assert.Null(LoginRitualRule.RitualRootPosition(pose));
        }

        /// <summary>Голова и обе лодыжки на месте: ноги не «не видно».</summary>
        [Fact]
        public void LegsMissing_FullBody_False()
        {
            var pose = Pose(J("Head", 0, 1.7, 2), J("AnkleLeft", -0.1, 0, 2), J("AnkleRight", 0.1, 0, 2));
            Assert.False(LoginRitualRule.LegsMissing(pose));
        }

        /// <summary>Лодыжек нет при валидной голове: человек слишком близко (S63).</summary>
        [Fact]
        public void LegsMissing_AnklesAbsent_True()
        {
            var pose = Pose(J("Head", 0, 1.7, 2));
            Assert.True(LoginRitualRule.LegsMissing(pose));
        }

        /// <summary>Одна лодыжка невалидна — ноги не «видно» целиком.</summary>
        [Fact]
        public void LegsMissing_AnkleInvalid_True()
        {
            var pose = Pose(
                J("Head", 0, 1.7, 2),
                J("AnkleLeft", -0.1, 0, 2, JointOrigin.Invalid),
                J("AnkleRight", 0.1, 0, 2));
            Assert.True(LoginRitualRule.LegsMissing(pose));
        }

        /// <summary>Головы нет: признак не поднимается, даже если лодыжек нет.</summary>
        [Fact]
        public void LegsMissing_HeadAbsent_False()
        {
            var pose = Pose(J("AnkleLeft", -0.1, 0, 2), J("AnkleRight", 0.1, 0, 2));
            Assert.False(LoginRitualRule.LegsMissing(pose));
        }

        /// <summary>Голова невалидна — признак не поднимается.</summary>
        [Fact]
        public void LegsMissing_HeadInvalid_False()
        {
            var pose = Pose(J("Head", 0, 1.7, 2, JointOrigin.Invalid));
            Assert.False(LoginRitualRule.LegsMissing(pose));
        }
    }
}

using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using Xunit;
using static DanceLab.Core.Tests.ProfileTestsHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>Мерки тела, узнавание и профиль (specs/player/trial-pre-game.md, S60-S62, T67): формулы мерок, медиана, среднее, история версий, сходство и выбор профиля.</summary>
    public partial class ProfileTests
    {
        private static ReconstructedJoint J(string name, double x, double y, double z)
        {
            return new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1);
        }

        /// <summary>Полная поза с заданным положением локтей; остальные суставы — стойка из проверки чисел мерок.</summary>
        private static ReconstructedPose PoseWith(double leftElbowX, double leftElbowY, double rightElbowX, double rightElbowY)
        {
            return new ReconstructedPose(0, new List<ReconstructedJoint>
            {
                J("Head", 0, 1.70, 0),
                J("ShoulderLeft", -0.20, 1.40, 0),
                J("ShoulderRight", 0.20, 1.40, 0),
                J("ElbowLeft", leftElbowX, leftElbowY, 0),
                J("ElbowRight", rightElbowX, rightElbowY, 0),
                J("WristLeft", -0.76, 1.40, 0),
                J("WristRight", 0.76, 1.40, 0),
                J("HipLeft", -0.10, 0.90, 0),
                J("HipRight", 0.10, 0.90, 0),
                J("KneeLeft", -0.10, 0.50, 0),
                J("KneeRight", 0.10, 0.50, 0),
                J("AnkleLeft", -0.10, 0.10, 0),
                J("AnkleRight", 0.10, 0.10, 0),
            });
        }
        private static void AssertInvalid(BodyMeasures m)
        {
            Assert.False(m.IsValid);
            Assert.True(double.IsNaN(m.HeightM));
            Assert.True(double.IsNaN(m.ShoulderM));
            Assert.True(double.IsNaN(m.HipM));
            Assert.True(double.IsNaN(m.ArmM));
            Assert.True(double.IsNaN(m.LegM));
            Assert.True(double.IsNaN(m.TorsoM));
            Assert.True(double.IsNaN(m.ShoulderElevDeg));
        }

        private static void AssertMeasuresEqual(BodyMeasures expected, BodyMeasures actual)
        {
            Assert.Equal(expected.HeightM, actual.HeightM, 10);
            Assert.Equal(expected.ShoulderM, actual.ShoulderM, 10);
            Assert.Equal(expected.HipM, actual.HipM, 10);
            Assert.Equal(expected.ArmM, actual.ArmM, 10);
            Assert.Equal(expected.LegM, actual.LegM, 10);
            Assert.Equal(expected.TorsoM, actual.TorsoM, 10);
            Assert.Equal(expected.ShoulderElevDeg, actual.ShoulderElevDeg, 10);
        }
        /// <summary>Числа мерок стойки: рост, плечи, таз, руки, ноги, торс, угол 90.</summary>
        [Fact]
        public void MeasuresOfStandardPose()
        {
            var measures = BodyMeasures.FromPose(PoseWith(-0.50, 1.40, 0.50, 1.40), 0);
            Assert.True(measures.IsValid);
            Assert.Equal(1.70 + BodyMeasures.HeadTopM, measures.HeightM, 10);

            // Пол на 0.10 выше — рост на 0.10 меньше.
            var raisedFloor = BodyMeasures.FromPose(PoseWith(-0.50, 1.40, 0.50, 1.40), 0.10);
            Assert.True(raisedFloor.IsValid);
            Assert.Equal(1.60 + BodyMeasures.HeadTopM, raisedFloor.HeightM, 10);
            Assert.Equal(0.40, measures.ShoulderM, 10);
            Assert.Equal(0.20, measures.HipM, 10);
            Assert.Equal(0.56, measures.ArmM, 10);
            Assert.Equal(0.80, measures.LegM, 10);
            Assert.Equal(0.50, measures.TorsoM, 10);
            Assert.Equal(90.0, measures.ShoulderElevDeg, 1e-9);
        }

        /// <summary>Угол: руки вдоль тела — 0, руки вверх — 180.</summary>
        [Fact]
        public void ElevationAngleDownAndUp()
        {
            var down = BodyMeasures.FromPose(PoseWith(-0.20, 1.20, 0.20, 1.20), 0);
            Assert.True(down.IsValid);
            Assert.Equal(0.0, down.ShoulderElevDeg, 1e-9);

            var up = BodyMeasures.FromPose(PoseWith(-0.20, 1.60, 0.20, 1.60), 0);
            Assert.True(up.IsValid);
            Assert.Equal(180.0, up.ShoulderElevDeg, 1e-9);
        }

        /// <summary>Разные стороны: левая рука вдоль тела (0), правая горизонтально (90), среднее 45.</summary>
        [Fact]
        public void ElevationAngleAveragesSides()
        {
            var measures = BodyMeasures.FromPose(PoseWith(-0.20, 1.20, 0.50, 1.40), 0);
            Assert.True(measures.IsValid);
            Assert.Equal(45.0, measures.ShoulderElevDeg, 1e-9);
        }

        /// <summary>Нет сустава или он Invalid — мерки невалидны, все числа NaN.</summary>
        [Fact]
        public void MissingOrInvalidJointGivesInvalidMeasures()
        {
            var withoutWrist = new List<ReconstructedJoint>(PoseWith(-0.50, 1.40, 0.50, 1.40).Joints);
            withoutWrist.RemoveAll(j => j.Name == "WristRight");
            AssertInvalid(BodyMeasures.FromPose(new ReconstructedPose(0, withoutWrist), 0));

            var invalidAnkle = new List<ReconstructedJoint>(PoseWith(-0.50, 1.40, 0.50, 1.40).Joints);
            invalidAnkle.RemoveAll(j => j.Name == "AnkleLeft");
            invalidAnkle.Add(new ReconstructedJoint("AnkleLeft", -0.10, 0.10, 0, JointOrigin.Invalid, 0));
            AssertInvalid(BodyMeasures.FromPose(new ReconstructedPose(0, invalidAnkle), 0));
        }

        /// <summary>Медиана: три образца — средний, четыре — среднее двух средних, пустой список — невалидные мерки.</summary>
        [Fact]
        public void MedianTakesMiddleOrMeanOfTwoMiddle()
        {
            var median3 = BodyMeasures.Median(new List<BodyMeasures> { Sample(0.00), Sample(0.02), Sample(0.04) });
            Assert.True(median3.IsValid);
            AssertMeasuresEqual(Sample(0.02), median3);

            var median4 = BodyMeasures.Median(new List<BodyMeasures> { Sample(0.00), Sample(0.02), Sample(0.04), Sample(0.06) });
            Assert.True(median4.IsValid);
            AssertMeasuresEqual(Sample(0.03), median4);

            AssertInvalid(BodyMeasures.Median(new List<BodyMeasures>()));
        }

        /// <summary>Mean: покомпонентно this · (1 − weight) + other · weight; null запрещён.</summary>
        [Fact]
        public void MeanWeightsComponentwise()
        {
            var mean = Sample(0.00).Mean(Sample(0.04), 0.25);
            Assert.True(mean.IsValid);
            AssertMeasuresEqual(Sample(0.01), mean);
            Assert.Throws<ArgumentNullException>(() => Sample(0.00).Mean(null!, 0.5));
        }
    }
}

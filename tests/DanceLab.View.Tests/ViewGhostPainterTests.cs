// T111f8sh4: чистые помощники художника призрака (Dist, LimbRadius). Методы с DrawingContext не тестируются.

using DanceLab.Capture;
using SensorView;
using Xunit;

namespace DanceLab.View.Tests
{
    public class ViewGhostPainterTests
    {
        /// <summary>Dist считает расстояние по трём осям в метрах, ноль для совпадающих точек.</summary>
        [Fact]
        public void Dist_MeasuresStraightLineInMeters()
        {
            var a = new RawJoint("HipLeft", 0, 0, 0);
            var b = new RawJoint("HipRight", 3, 4, 0);
            Assert.Equal(5, ViewGhostPainter.Dist(a, b), 10);
            Assert.Equal(0, ViewGhostPainter.Dist(a, a), 10);
        }

        /// <summary>Локоть и колено: радиус пропорционален длине кости (0.17).</summary>
        [Fact]
        public void LimbRadius_ElbowAndKnee_ProportionalToBoneLength()
        {
            Assert.Equal(0.17 * 0.3, ViewGhostPainter.LimbRadius("LeftElbow", 0.3), 10);
            Assert.Equal(0.17 * 0.4, ViewGhostPainter.LimbRadius("KneeRight", 0.4), 10);
        }

        /// <summary>Запястье и лодыжка: радиус пропорционален длине кости (0.14 и 0.12).</summary>
        [Fact]
        public void LimbRadius_WristAndAnkle_ProportionalToBoneLength()
        {
            Assert.Equal(0.14 * 0.25, ViewGhostPainter.LimbRadius("LeftWrist", 0.25), 10);
            Assert.Equal(0.12 * 0.4, ViewGhostPainter.LimbRadius("AnkleLeft", 0.4), 10);
        }

        /// <summary>Кисть: точное имя Hand и суффикс Hand (Nuitrack LeftHand/RightHand) дают 0.045;
        /// имена Kinect HandLeft/HandRight суффиксу не соответствуют и дают ноль (капсула не рисуется).</summary>
        [Fact]
        public void LimbRadius_Hand_SuffixRuleAndKinectNames_Zero()
        {
            Assert.Equal(0.045, ViewGhostPainter.LimbRadius("Hand", 0.3), 10);
            Assert.Equal(0.045, ViewGhostPainter.LimbRadius("LeftHand", 0.3), 10);
            Assert.Equal(0, ViewGhostPainter.LimbRadius("HandLeft", 0.3), 10);
            Assert.Equal(0, ViewGhostPainter.LimbRadius("HandRight", 0.3), 10);
        }

        /// <summary>Стопа: фиксированный радиус 0.04.</summary>
        [Fact]
        public void LimbRadius_Foot_Fixed()
        {
            Assert.Equal(0.04, ViewGhostPainter.LimbRadius("LeftFoot", 0.3), 10);
        }

        /// <summary>Шея: фиксированный 0.045; суставы без правила (плечо, бедро) дают ноль (капсула не рисуется).</summary>
        [Fact]
        public void LimbRadius_Neck_FixedAndUnknownJoints_Zero()
        {
            Assert.Equal(0.045, ViewGhostPainter.LimbRadius("Neck", 0.2), 10);
            Assert.Equal(0, ViewGhostPainter.LimbRadius("ShoulderLeft", 0.3), 10);
            Assert.Equal(0, ViewGhostPainter.LimbRadius("HipLeft", 0.3), 10);
        }
    }
}

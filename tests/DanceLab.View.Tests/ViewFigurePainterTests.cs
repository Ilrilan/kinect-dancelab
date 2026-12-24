// T111f8sh4: предикаты качества сустава и цвет стороны из художника фигуры.
// Методы с DrawingContext не тестируются.

using System.Windows.Media;
using DanceLab.Capture;
using DanceLab.View;
using SensorView;
using Xunit;

namespace DanceLab.View.Tests
{
    public class ViewFigurePainterTests
    {
        /// <summary>IsMissing: состояние not-tracked и нулевая уверенность означают потерянный сустав.</summary>
        [Fact]
        public void IsMissing_NotTrackedOrZeroConf_True()
        {
            Assert.True(ViewFigurePainter.IsMissing(new RawJoint("HipLeft", 1, 2, 3, 0.9, "not-tracked")));
            Assert.True(ViewFigurePainter.IsMissing(new RawJoint("HipLeft", 1, 2, 3, 0, "tracked")));
        }

        /// <summary>IsMissing: нули по всем осям (Nuitrack) означают потерянный сустав, нормальный сустав нет.</summary>
        [Fact]
        public void IsMissing_ZeroCoordinates_TrueAndTrackedJoint_False()
        {
            Assert.True(ViewFigurePainter.IsMissing(new RawJoint("HipLeft", 0, 0, 0)));
            Assert.False(ViewFigurePainter.IsMissing(new RawJoint("HipLeft", 0.5, 1.2, 3.1, 0.9, "tracked")));
        }

        /// <summary>IsRebuilt: только reconstructed и extrapolated считаются достроенными.</summary>
        [Fact]
        public void IsRebuilt_ReconstructedAndExtrapolated_TrueOthers_False()
        {
            Assert.True(ViewFigurePainter.IsRebuilt(new RawJoint("KneeLeft", 1, 2, 3, 0.5, "reconstructed")));
            Assert.True(ViewFigurePainter.IsRebuilt(new RawJoint("KneeLeft", 1, 2, 3, 0.5, "extrapolated")));
            Assert.False(ViewFigurePainter.IsRebuilt(new RawJoint("KneeLeft", 1, 2, 3, 0.5, "tracked")));
        }

        /// <summary>IsWeak: inferred и уверенность ниже 0.3 означают слабый сустав.</summary>
        [Fact]
        public void IsWeak_InferredOrLowConf_True()
        {
            Assert.True(ViewFigurePainter.IsWeak(new RawJoint("KneeLeft", 1, 2, 3, 0.8, "inferred")));
            Assert.True(ViewFigurePainter.IsWeak(new RawJoint("KneeLeft", 1, 2, 3, 0.2, "tracked")));
        }

        /// <summary>IsWeak: достроенный сустав слабый, нормальный уверенный нет.</summary>
        [Fact]
        public void IsWeak_Rebuilt_TrueAndSolidJoint_False()
        {
            Assert.True(ViewFigurePainter.IsWeak(new RawJoint("KneeLeft", 1, 2, 3, 0.9, "reconstructed")));
            Assert.False(ViewFigurePainter.IsWeak(new RawJoint("KneeLeft", 1, 2, 3, 0.8, "tracked")));
        }

        /// <summary>SideColor: левая синяя, правая оранжевая, центр серая.</summary>
        [Fact]
        public void SideColor_LeftRightCenter_MatchPalette()
        {
            Assert.Equal(Color.FromRgb(0x42, 0xa5, 0xf5), ViewFigurePainter.SideColor(Side.Left));
            Assert.Equal(Color.FromRgb(0xff, 0x9a, 0x3c), ViewFigurePainter.SideColor(Side.Right));
            Assert.Equal(Color.FromRgb(0xe0, 0xe0, 0xe0), ViewFigurePainter.SideColor(Side.Center));
        }
    }
}

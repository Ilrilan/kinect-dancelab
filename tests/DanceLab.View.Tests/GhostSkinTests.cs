using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты разметки призрака (T111f8ea1): непрозрачности слоёв эталона и пользователя,
    /// цвета сторон, краска отклонений по порогам ScoringParams (мёртвая зона, насыщение, середина),
    /// кисть Fade с ограничением альфы.
    /// </summary>
    public class GhostSkinTests
    {
        [Fact]
        public void ReferenceSkinIsOpaque()
        {
            Assert.Equal(1.0, GhostSkin.ReferenceSkin.FrontOpacity, 10);
            Assert.Equal(1.0, GhostSkin.ReferenceSkin.BackOpacity, 10);
            Assert.Equal(1.0, GhostSkin.ReferenceSkin.PanelFrontOpacity, 10);
            Assert.Equal(1.0, GhostSkin.ReferenceSkin.PanelBackOpacity, 10);
        }

        [Fact]
        public void UserSkinLayersAreTranslucent()
        {
            Assert.Equal(0.75, GhostSkin.UserSkin.FrontOpacity, 10);
            Assert.Equal(0.75, GhostSkin.UserSkin.BackOpacity, 10);
            Assert.Equal(0.75, GhostSkin.UserSkin.PanelFrontOpacity, 10);
            Assert.Equal(0.7, GhostSkin.UserSkin.PanelBackOpacity, 10);
        }

        [Fact]
        public void SidesHaveDistinctFrontColorsAndRim()
        {
            Assert.Equal(Color.FromRgb(0x64, 0xB5, 0xF6), GhostSkin.ReferenceSkin.Left.Front);
            Assert.Equal(Color.FromRgb(0xFF, 0xC8, 0x5C), GhostSkin.ReferenceSkin.Right.Front);
            Assert.Equal(Color.FromRgb(0x2B, 0x4C, 0x78), GhostSkin.ReferenceSkin.Left.Rim);
            Assert.Equal(Color.FromRgb(0xE0, 0xE0, 0xE0), GhostSkin.UserSkin.Right.Rim);
        }

        [Fact]
        public void DeviationColorKeepsBaseInDeadZone()
        {
            var paint = new ScoringParams();
            Assert.Equal(GhostSkin.UserBaseColor, GhostSkin.DeviationColor(0, GhostSkin.UserBaseColor));
            Assert.Equal(GhostSkin.UserBaseColor, GhostSkin.DeviationColor(paint.DeadZone, GhostSkin.UserBaseColor));
        }

        [Fact]
        public void DeviationColorReachesErrorColorAtSaturation()
        {
            var paint = new ScoringParams();
            Assert.Equal(Color.FromRgb(0xe5, 0x39, 0x35), GhostSkin.DeviationColor(paint.Saturation, GhostSkin.UserBaseColor));
        }

        [Fact]
        public void FadeClampsAlphaAndTintsColor()
        {
            var c = Color.FromRgb(1, 2, 3);
            Assert.Equal(c, GhostSkin.Fade(c, 2.0).Color);
            Assert.Equal(Color.FromArgb(128, 1, 2, 3), GhostSkin.Fade(c, 0.5).Color);
        }
    }
}

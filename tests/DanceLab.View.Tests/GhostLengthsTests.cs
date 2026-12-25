using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты длин костей призрака (T111f8ea1): пропорции FromLeg от длины ноги,
    /// длина ноги и рост фигуры.
    /// </summary>
    public class GhostLengthsTests
    {
        [Fact]
        public void FromLegAppliesPrototypeFractions()
        {
            var l = GhostLengths.FromLeg(2.0);
            Assert.Equal(1.0, l.Thigh, 10);
            Assert.Equal(1.0, l.Shin, 10);
            Assert.Equal(0.7, l.UpperArm, 10);
            Assert.Equal(0.56, l.LowerArm, 10);
            Assert.Equal(0.36, l.HalfShoulder, 10);
            Assert.Equal(0.2, l.HalfHip, 10);
            Assert.Equal(1.0, l.TorsoLen, 10);
            Assert.Equal(0.46, l.NeckToHead, 10);
            Assert.Equal(0.22, l.HeadR, 10);
        }

        [Fact]
        public void LegLengthIsThighPlusShin()
        {
            Assert.Equal(2.0, GhostLengths.FromLeg(2.0).LegLength, 10);
            Assert.Equal(0.8, GhostLengths.FromLeg(0.8).LegLength, 10);
        }

        [Fact]
        public void HeightMIsFullFigureWithHead()
        {
            // 1.0 (бедро) + 1.0 (голень) + 1.0 (туловище) + 0.46 (шея-голова) + 2 * 0.22 (голова) от длины ноги 2.0
            Assert.Equal(3.9, GhostLengths.FromLeg(2.0).HeightM, 10);
        }
    }
}

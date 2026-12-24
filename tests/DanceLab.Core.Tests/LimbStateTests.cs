using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Тесты состояния конечности: обучение длин костей и память движения (T111f8sa7).</summary>
    public class LimbStateTests
    {
        private static void LearnStraight(LimbState s, int times, int minSamples)
        {
            var root = new V(0, 0, 0);
            var mid = new V(0.28, 0, 0);
            var end = new V(0.54, 0, 0);
            for (var i = 0; i < times; i++)
            {
                s.Learn(root, mid, end, minSamples);
            }
        }

        [Fact]
        public void Learn_FillsLengthsAfterMinSamples()
        {
            var s = new LimbState();
            LearnStraight(s, 5, 5);
            Assert.True(s.Lengths.HasValue);
            Assert.Equal(0.28, s.Lengths.Value.Upper, 9);
            Assert.Equal(0.26, s.Lengths.Value.Lower, 9);
        }

        [Fact]
        public void Learn_BeforeMinSamplesKeepsNoLengths()
        {
            var s = new LimbState();
            LearnStraight(s, 2, 5);
            Assert.False(s.Lengths.HasValue);
        }

        [Fact]
        public void Preset_LearnDoesNotOverrideGivenLengths()
        {
            var s = new LimbState { Preset = true, Lengths = new LimbLengths(0.3, 0.25) };
            LearnStraight(s, 5, 1);
            Assert.True(s.Lengths.HasValue);
            Assert.Equal(0.3, s.Lengths.Value.Upper, 9);
            Assert.Equal(0.25, s.Lengths.Value.Lower, 9);
        }

        [Fact]
        public void Learn_RemembersMotionAndPerpDirection()
        {
            var s = new LimbState();
            var mid = new V(0.2, 0.1, 0);
            s.Learn(new V(0, 0, 0), mid, new V(0.4, 0, 0), 5);
            Assert.True(s.LastPerp.HasValue);
            Assert.Equal(0, s.LastPerp!.Value.X, 9);
            Assert.Equal(1, s.LastPerp.Value.Y, 9);
            Assert.Equal(0, s.LastPerp.Value.Z, 9);
            Assert.Equal(0, s.LastRoot!.Value.X, 9);
            Assert.Equal(1, s.LastForearmDir!.Value.Length, 6);
        }

        [Fact]
        public void ResetMotion_ClearsMotionKeepsLengths()
        {
            var s = new LimbState();
            LearnStraight(s, 5, 5);
            s.ResetMotion();
            Assert.False(s.LastPerp.HasValue);
            Assert.False(s.LastRoot.HasValue);
            Assert.Equal(0, s.LostBoth, 9);
            Assert.Equal(0, s.LostEnd, 9);
            Assert.True(s.Lengths.HasValue);
            Assert.Equal(0.28, s.Lengths.Value.Upper, 9);
        }
    }
}

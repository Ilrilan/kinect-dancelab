using System.Linq;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Тесты статических таблиц целей экранов до трека (T111f8pg5a): значения таблиц
    /// как данные контракта. Окно не создаётся: таблицы — чистые данные.
    /// </summary>
    public class PreGameTargetTablesTests
    {
        [Fact]
        public void DiagonalSteps_MatchesFourSteps()
        {
            Assert.Equal(new[] { 43.0, 50.0, 55.0, 65.0 }, PreGameTargetTables.DiagonalSteps);
        }

        [Fact]
        public void SceneSetupTargetFractions_CenterFirstThenCorners()
        {
            var fractions = PreGameTargetTables.SceneSetupTargetFractions;
            Assert.Equal(5, fractions.Length);
            Assert.Equal((0.5, 0.5), fractions[0]);
            Assert.Equal(new[] { 0.15, 0.85, 0.85, 0.15 }, fractions.Skip(1).Select(f => f.U).ToArray());
            Assert.Equal(new[] { 0.85, 0.85, 0.15, 0.15 }, fractions.Skip(1).Select(f => f.V).ToArray());
        }

        [Fact]
        public void RecordSpeedSteps_MatchesSpeedLadder()
        {
            var steps = PreGameTargetTables.RecordSpeedSteps;
            Assert.Equal(new[] { "0,5×", "1×", "1,5×", "2×" }, steps.Select(s => s.Text).ToArray());
            Assert.Equal(new[] { 0.5, 1.0, 1.5, 2.0 }, steps.Select(s => s.Speed).ToArray());
        }

        [Fact]
        public void ProfilePalette_HasSixDistinctColors()
        {
            var palette = PreGameTargetTables.ProfilePalette;
            Assert.Equal(6, palette.Length);
            Assert.Equal(palette.Length, palette.Distinct().Count());
            Assert.All(palette, color => Assert.StartsWith("#", color));
        }

        [Fact]
        public void TutorialColumnGapFrac_IsHeightFraction()
        {
            Assert.Equal(0.15, PreGameTargetTables.TutorialColumnGapFrac, 9);
        }
    }
}

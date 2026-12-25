// T111f8sl30: проверка полосы ступеней диагонали полной настройки сцены
// (SceneSetupDiagonalBand, вынесен из PreGameChrome.SceneSetup.cs): кнопка на каждую
// ступень с целью SceneSetup.DiagonalStep:<ступень>, затем «Дальше ›»; ступени
// запоминаются в порядке кнопок, подсветка сравнивает значения. Без окна, чистые функции.

using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Полоса ступеней диагонали настройки (S112, T109t2, T111f8sl30).</summary>
    public class SceneSetupDiagonalBandTests
    {
        /// <summary>Ступени полосы для проверки, как в окне: 43, 50, 55, 65.</summary>
        private static readonly double[] Steps = { 43, 50, 55, 65 };

        /// <summary>Кнопка на каждую ступень и «Дальше ›»; ступени запомнены в порядке кнопок.</summary>
        [Fact]
        public void Items_BuildsStepButtonsAndNext_RemembersSteps()
        {
            var remembered = new List<double>();
            var items = SceneSetupDiagonalBand.Items(Steps, remembered, CultureInfo.InvariantCulture);
            Assert.Equal(5, items.Length);
            Assert.Equal("43", items[0].Text);
            Assert.Equal("SceneSetup.DiagonalStep:43", items[0].Target);
            Assert.Equal(CommandKind.Press, items[0].Kind);
            Assert.Equal("65", items[3].Text);
            Assert.Equal("SceneSetup.DiagonalStep:65", items[3].Target);
            Assert.Equal("Дальше ›", items[4].Text);
            Assert.Equal(Targets.SceneSetupNext, items[4].Target);
            Assert.Equal(new List<double> { 43, 50, 55, 65 }, remembered);
        }

        /// <summary>Запомненные ступени чистятся при каждом построении полосы.</summary>
        [Fact]
        public void Items_ClearsRememberedSteps()
        {
            var remembered = new List<double> { 99 };
            SceneSetupDiagonalBand.Items(Steps, remembered, CultureInfo.InvariantCulture);
            Assert.Equal(new List<double> { 43, 50, 55, 65 }, remembered);
        }

        /// <summary>Без ступеней в полосе остаётся только «Дальше ›».</summary>
        [Fact]
        public void Items_NoSteps_OnlyNext()
        {
            var remembered = new List<double>();
            var items = SceneSetupDiagonalBand.Items(new double[0], remembered, CultureInfo.InvariantCulture);
            var item = Assert.Single(items);
            Assert.Equal("Дальше ›", item.Text);
            Assert.Empty(remembered);
        }

        /// <summary>Кнопка ступени выбрана по совпадению запомненного значения.</summary>
        [Fact]
        public void IsSelected_MatchingStep_True()
        {
            var remembered = new List<double> { 43, 50, 55, 65 };
            Assert.True(SceneSetupDiagonalBand.IsSelected(remembered, 2, 55));
        }

        /// <summary>«Дальше ›» после ступеней своей ступени не имеет.</summary>
        [Fact]
        public void IsSelected_IndexBeyondSteps_False()
        {
            var remembered = new List<double> { 43, 50, 55, 65 };
            Assert.False(SceneSetupDiagonalBand.IsSelected(remembered, 4, 55));
        }

        /// <summary>Чужая ступень кнопку не подсвечивает.</summary>
        [Fact]
        public void IsSelected_DifferentStep_False()
        {
            var remembered = new List<double> { 43, 50, 55, 65 };
            Assert.False(SceneSetupDiagonalBand.IsSelected(remembered, 1, 55));
        }
    }
}

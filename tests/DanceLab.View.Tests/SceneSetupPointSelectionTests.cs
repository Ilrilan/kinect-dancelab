// T111f8sl30: проверка границ значений шага показов полной настройки сцены
// (SceneSetupPointSelection, вынесен из PreGameChrome.SceneSetup.cs): номер точки зажат
// в 0..count-1 с долями по порядку, доля удержания зажата в 0..1. Без окна, чистые функции.

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Границы значений шага показов (S112, T110s2, T111f8sl30).</summary>
    public class SceneSetupPointSelectionTests
    {
        /// <summary>Доли точек для проверки: две точки.</summary>
        private static readonly (double U, double V)[] Fractions = { (0.1, 0.2), (0.3, 0.4) };

        /// <summary>Номер ниже нуля зажимается в первую точку.</summary>
        [Fact]
        public void Select_IndexBelowRange_ClampsToFirst()
        {
            var point = SceneSetupPointSelection.Select(Fractions, -7);
            Assert.Equal(0, point.Index);
            Assert.Equal(0.1, point.U, 6);
            Assert.Equal(0.2, point.V, 6);
        }

        /// <summary>Номер выше последней зажимается в последнюю точку.</summary>
        [Fact]
        public void Select_IndexAboveRange_ClampsToLast()
        {
            var point = SceneSetupPointSelection.Select(Fractions, 99);
            Assert.Equal(1, point.Index);
            Assert.Equal(0.3, point.U, 6);
            Assert.Equal(0.4, point.V, 6);
        }

        /// <summary>Номер в границах: точка и доли по порядку долей.</summary>
        [Fact]
        public void Select_IndexInRange_KeepsPoint()
        {
            var point = SceneSetupPointSelection.Select(Fractions, 1);
            Assert.Equal(1, point.Index);
            Assert.Equal(0.3, point.U, 6);
            Assert.Equal(0.4, point.V, 6);
        }

        /// <summary>Отрицательная доля удержания зажимается в 0.</summary>
        [Fact]
        public void ClampProgress_BelowRange_ClampsToZero()
        {
            Assert.Equal(0.0, SceneSetupPointSelection.ClampProgress(-0.5), 6);
        }

        /// <summary>Доля удержания выше 1 зажимается в 1.</summary>
        [Fact]
        public void ClampProgress_AboveRange_ClampsToOne()
        {
            Assert.Equal(1.0, SceneSetupPointSelection.ClampProgress(1.7), 6);
        }

        /// <summary>Доля удержания в границах проходит без изменений.</summary>
        [Fact]
        public void ClampProgress_InRange_KeepsValue()
        {
            Assert.Equal(0.42, SceneSetupPointSelection.ClampProgress(0.42), 6);
        }
    }
}

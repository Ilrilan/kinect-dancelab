// Тесты чистого расчёта ступеней полосы «Параметров сцены» (S117, S133): следующая ступень
// высоты сенсора в границах и совпадение диагонали со ступенью. Вынесено из окна вместе с
// типом SceneParamStepMath (T111f8sl22).

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneParamStepMathTests
    {
        private static readonly double[] DiagonalSteps = { 43, 50, 55, 65 };

        [Fact]
        public void NextSensorHeightStepsFromChosenValue()
        {
            Assert.Equal(1.22, SceneParamStepMath.NextSensorHeight(1.23, null, null, -1), 12);
            Assert.Equal(1.24, SceneParamStepMath.NextSensorHeight(1.23, null, null, 1), 12);
        }

        [Fact]
        public void NextSensorHeightClampsToBounds()
        {
            Assert.Equal(0.80, SceneParamStepMath.NextSensorHeight(0.80, null, null, -1), 12);
            Assert.Equal(2.00, SceneParamStepMath.NextSensorHeight(2.00, null, null, 1), 12);
        }

        [Fact]
        public void NextSensorHeightFallsBackFromManualToFloorToDefault()
        {
            Assert.Equal(1.23, SceneParamStepMath.NextSensorHeight(null, 1.234, null, 0), 12);
            Assert.Equal(1.24, SceneParamStepMath.NextSensorHeight(null, null, 1.236, 0), 12);
            Assert.Equal(1.00, SceneParamStepMath.NextSensorHeight(null, null, null, 0), 12);
        }

        [Fact]
        public void DiagonalStepOfMatchesWithinToleranceAndMisses()
        {
            Assert.Equal(50.0, SceneParamStepMath.DiagonalStepOf(50.03, DiagonalSteps).GetValueOrDefault(), 12);
            Assert.Equal(65.0, SceneParamStepMath.DiagonalStepOf(64.97, DiagonalSteps).GetValueOrDefault(), 12);
            Assert.Null(SceneParamStepMath.DiagonalStepOf(52.0, DiagonalSteps));
            Assert.Null(SceneParamStepMath.DiagonalStepOf(30.0, DiagonalSteps));
        }
    }
}

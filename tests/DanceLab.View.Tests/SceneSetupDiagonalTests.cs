// T111f8sl2: безоконная проверка SceneSetupDiagonal — ступень по внесённой диагонали
// сцены (вынесено из SceneSetupFeature: StepOfCurrentSceneDiagonal). Окно не создаётся.

using System;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>SceneSetupDiagonal: совпадение внесённой диагонали со ступенью, вне допуска — 65.</summary>
    public class SceneSetupDiagonalTests
    {
        [Theory]
        [InlineData(43.0)]
        [InlineData(50.0)]
        [InlineData(55.0)]
        [InlineData(65.0)]
        public void StepOf_ExactStep_ReturnsStep(double step)
        {
            Assert.Equal(step, SceneSetupDiagonal.StepOf(step));
        }

        [Fact]
        public void StepOf_WithinTolerance_ReturnsStep()
        {
            Assert.Equal(50.0, SceneSetupDiagonal.StepOf(50.04));
            Assert.Equal(43.0, SceneSetupDiagonal.StepOf(42.97));
        }

        [Fact]
        public void StepOf_OutsideTolerance_ReturnsDefault()
        {
            Assert.Equal(SceneSettings.DefaultDiagonalIn, SceneSetupDiagonal.StepOf(43.06));
        }

        [Fact]
        public void StepOf_UnknownDiagonal_ReturnsDefault65()
        {
            Assert.Equal(65.0, SceneSetupDiagonal.StepOf(70.0));
        }

        [Fact]
        public void StepOf_Nan_ReturnsDefault()
        {
            Assert.Equal(SceneSettings.DefaultDiagonalIn, SceneSetupDiagonal.StepOf(double.NaN));
        }
    }
}

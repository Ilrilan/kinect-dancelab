// Тесты текстов строки высоты сенсора и признака подсветки «по сенсору» (S133). Вынесено
// вместе с типом SensorHeightRowTexts (T111f8sl28); окно не создаётся.

using System;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SensorHeightRowTextsTests
    {
        [Fact]
        public void SelectedHeightUsesManualValueAndMeasuredNote()
        {
            var (value, mark) = SensorHeightRowTexts.RowTexts(1.05, false, 1.067, null);
            Assert.Equal("1.05 м (сенсор 1.07 м)", value);
            Assert.Equal("внесено руками", mark);
        }

        [Fact]
        public void SelectedHeightWithoutMeasuredHasNoNote()
        {
            var (value, mark) = SensorHeightRowTexts.RowTexts(1.05, false, double.NaN, 0.9);
            Assert.Equal("1.05 м", value);
            Assert.Equal("внесено руками", mark);
        }

        [Fact]
        public void BySensorUsesMeasuredHeight()
        {
            var (value, mark) = SensorHeightRowTexts.RowTexts(null, true, 1.067, 0.9);
            Assert.Equal("1.07 м", value);
            Assert.Equal("измерено", mark);
        }

        [Fact]
        public void BySensorFallsBackToFloorHeight()
        {
            var (value, mark) = SensorHeightRowTexts.RowTexts(null, true, double.NaN, 0.9);
            Assert.Equal("0.90 м", value);
            Assert.Equal("измерено", mark);
        }

        [Fact]
        public void BySensorWithoutAnyHeightShowsDash()
        {
            var (value, mark) = SensorHeightRowTexts.RowTexts(null, true, double.NaN, null);
            Assert.Equal("—", value);
            Assert.Equal("измерено", mark);
        }

        [Fact]
        public void NoChoiceLeavesRowUnchanged()
        {
            var (value, mark) = SensorHeightRowTexts.RowTexts(null, false, 1.067, 0.9);
            Assert.Null(value);
            Assert.Null(mark);
        }

        [Fact]
        public void BySensorHighlightedFollowsChoiceOrMissingManual()
        {
            Assert.True(SensorHeightRowTexts.BySensorHighlighted(true, 1.0, 1.0));
            Assert.True(SensorHeightRowTexts.BySensorHighlighted(false, null, null));
            Assert.False(SensorHeightRowTexts.BySensorHighlighted(false, 1.0, null));
            Assert.False(SensorHeightRowTexts.BySensorHighlighted(false, null, 1.0));
        }
    }
}

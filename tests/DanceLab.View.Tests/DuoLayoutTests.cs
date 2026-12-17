using System;
using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Тесты раскладки игровой области на три части (specs/player/trial-duel.md, Contract 2,
    /// S4): три равные по ширине колонки в пределах 1 пикселя, сумма ширин равна ширине,
    /// части без зазоров и наложений, высота равна высоте области, нулевая и отрицательная
    /// ширина дают нули, разделители по 2 пикселя входят в боковые части. Ожидания буквальные.
    /// </summary>
    public class DuoLayoutTests
    {
        public static TheoryData<double> Widths => new TheoryData<double>
        {
            1920.0,
            1280.0,
            1265.0,
            1000.0,
        };

        [Theory]
        [MemberData(nameof(Widths))]
        public void ThreeParts_WidthsEqualWithin1Px(double width)
        {
            var rects = DuoLayout.Layout(width, 900);

            Assert.True(Math.Abs(rects.Left.Width - rects.Center.Width) < 1.0);
            Assert.True(Math.Abs(rects.Center.Width - rects.Right.Width) < 1.0);
        }

        [Theory]
        [MemberData(nameof(Widths))]
        public void ThreeParts_WidthsSumToAreaWidth(double width)
        {
            var rects = DuoLayout.Layout(width, 900);

            var sum = rects.Left.Width + rects.Center.Width + rects.Right.Width;
            Assert.Equal(width, sum, 9);
        }

        [Theory]
        [MemberData(nameof(Widths))]
        public void ThreeParts_Adjacent_NoGapsNoOverlaps(double width)
        {
            var rects = DuoLayout.Layout(width, 900);

            Assert.Equal(rects.Left.X + rects.Left.Width, rects.Center.X, 9);
            Assert.Equal(rects.Center.X + rects.Center.Width, rects.Right.X, 9);
            Assert.Equal(0, rects.Left.X, 9);
        }

        [Fact]
        public void ThreeParts_HeightEqualsAreaHeight_YAtTop()
        {
            var rects = DuoLayout.Layout(1500, 800);

            Assert.Equal(800, rects.Left.Height, 12);
            Assert.Equal(800, rects.Center.Height, 12);
            Assert.Equal(800, rects.Right.Height, 12);
            Assert.Equal(0, rects.Left.Y, 12);
            Assert.Equal(0, rects.Center.Y, 12);
            Assert.Equal(0, rects.Right.Y, 12);
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(-5.0)]
        public void ZeroOrNegativeWidth_AllRectsZero(double width)
        {
            var rects = DuoLayout.Layout(width, 700);

            Assert.Equal(0, rects.Left.X, 12);
            Assert.Equal(0, rects.Left.Y, 12);
            Assert.Equal(0, rects.Left.Width, 12);
            Assert.Equal(0, rects.Left.Height, 12);
            Assert.Equal(0, rects.Center.X, 12);
            Assert.Equal(0, rects.Center.Width, 12);
            Assert.Equal(0, rects.Right.X, 12);
            Assert.Equal(0, rects.Right.Width, 12);
            Assert.Equal(0, rects.LeftDividerX, 12);
            Assert.Equal(0, rects.RightDividerX, 12);
        }

        [Fact]
        public void Dividers_AtInnerEdges_TwoPixelsInsideSideParts()
        {
            var rects = DuoLayout.Layout(1500, 800);

            // Части по 500: разделитель слева — крайние 2 пикселя левой части (498..500),
            // справа — крайние 2 пикселя правой части (1000..1002)
            Assert.Equal(rects.Left.X + rects.Left.Width - 2.0, rects.LeftDividerX, 12);
            Assert.Equal(498, rects.LeftDividerX, 12);
            Assert.Equal(rects.Right.X, rects.RightDividerX, 12);
            Assert.Equal(1000, rects.RightDividerX, 12);
        }
    }
}

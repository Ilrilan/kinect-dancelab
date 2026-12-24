using System;
using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Тесты интерполяции момента t (T111f8sc1): TrackMoment.Get по строкам трека
    /// [t, rootU, rootV, uMin, vMin, uMax, vMax] и индексу ближайшего кадра.
    /// </summary>
    public class TrackMomentTests
    {
        private static readonly double[][] Rows =
        {
            new[] { 0.0, 1.0, 2.0, 10.0, 20.0, 30.0, 40.0 },
            new[] { 1.0, 3.0, 4.0, 20.0, 30.0, 40.0, 50.0 },
        };

        [Fact]
        public void EmptyTrack_False()
        {
            Assert.False(TrackMoment.Get(new double[0][], -1, 0.5, out _, out _, out _, out _, out _));
        }

        [Fact]
        public void SingleDetection_ItsBoxAndRoot()
        {
            // одно обнаружение: bbox и корень без интерполяции
            var rows = new[] { new[] { 0.5, 7.0, 8.0, 1.0, 2.0, 3.0, 4.0 } };

            Assert.True(TrackMoment.Get(rows, 0, 0.5, out var uMin, out var vMin, out var uMax, out var vMax, out var rootU));

            Assert.Equal(1.0, uMin, 9);
            Assert.Equal(2.0, vMin, 9);
            Assert.Equal(3.0, uMax, 9);
            Assert.Equal(4.0, vMax, 9);
            Assert.Equal(7.0, rootU, 9);
        }

        [Fact]
        public void Midpoint_InterpolatesBoxAndRoot()
        {
            // t=0.5 между кадрами 0 и 1: рамка и корень на середине, оба корня конечные
            Assert.True(TrackMoment.Get(Rows, 0, 0.5, out var uMin, out var vMin, out var uMax, out var vMax, out var rootU));

            Assert.Equal(15.0, uMin, 9);
            Assert.Equal(25.0, vMin, 9);
            Assert.Equal(35.0, uMax, 9);
            Assert.Equal(45.0, vMax, 9);
            Assert.Equal(2.0, rootU, 9);
        }

        [Fact]
        public void BeforeFirst_AfterLast_Extremes()
        {
            // до первого обнаружения — первый кадр, после последнего — последний
            Assert.True(TrackMoment.Get(Rows, 0, -1.0, out var uMin1, out var vMin1, out var uMax1, out var vMax1, out var rootU1));
            Assert.Equal(10.0, uMin1, 9);
            Assert.Equal(20.0, vMin1, 9);
            Assert.Equal(30.0, uMax1, 9);
            Assert.Equal(40.0, vMax1, 9);
            Assert.Equal(1.0, rootU1, 9);

            Assert.True(TrackMoment.Get(Rows, 1, 2.0, out var uMin2, out var vMin2, out var uMax2, out var vMax2, out var rootU2));
            Assert.Equal(20.0, uMin2, 9);
            Assert.Equal(30.0, vMin2, 9);
            Assert.Equal(40.0, uMax2, 9);
            Assert.Equal(50.0, vMax2, 9);
            Assert.Equal(3.0, rootU2, 9);
        }

        [Fact]
        public void Root_NaNNeighbour_TakesFiniteSide()
        {
            // корень предыдущего не конечный: берётся конечный корень следующего
            var rows = new[]
            {
                new[] { 0.0, double.NaN, 2.0, 10.0, 20.0, 30.0, 40.0 },
                new[] { 1.0, 3.0, 4.0, 20.0, 30.0, 40.0, 50.0 },
            };

            Assert.True(TrackMoment.Get(rows, 0, 0.5, out _, out _, out _, out _, out var rootU));

            Assert.Equal(3.0, rootU, 9);
        }

        [Fact]
        public void Root_BothNaN_IsNaN()
        {
            var rows = new[]
            {
                new[] { 0.0, double.NaN, 2.0, 10.0, 20.0, 30.0, 40.0 },
                new[] { 1.0, double.NaN, 4.0, 20.0, 30.0, 40.0, 50.0 },
            };

            Assert.True(TrackMoment.Get(rows, 0, 0.5, out _, out _, out _, out _, out var rootU));

            Assert.True(double.IsNaN(rootU));
        }
    }
}

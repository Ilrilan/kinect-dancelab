using System.Collections.Generic;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Персентиль CursorPercentile (T111f8sd3): пустой список, единственное значение,
    /// линейная интерполяция между соседними значениями. Окно не запускается.
    /// </summary>
    public class CursorPercentileTests
    {
        [Fact]
        public void EmptyList_Zero()
        {
            Assert.Equal(0.0, CursorPercentile.Percentile(new List<double>(), 0.9), 10);
        }

        [Fact]
        public void SingleValue_AnyFraction()
        {
            var values = new List<double> { 7.5 };
            Assert.Equal(7.5, CursorPercentile.Percentile(values, 0.0), 10);
            Assert.Equal(7.5, CursorPercentile.Percentile(values, 0.5), 10);
            Assert.Equal(7.5, CursorPercentile.Percentile(values, 0.99), 10);
        }

        [Fact]
        public void MedianOfTwo_Interpolates()
        {
            var values = new List<double> { 10.0, 20.0 };
            Assert.Equal(15.0, CursorPercentile.Percentile(values, 0.5), 10);
        }

        [Fact]
        public void Percentile90_DiscreteValues()
        {
            // Десять значений 0..9: позиция 0,9*9 = 8,1 — интерполяция между 8 и 9
            var values = new List<double> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            Assert.Equal(8.1, CursorPercentile.Percentile(values, 0.9), 10);
        }

        [Fact]
        public void FractionZero_GivesMinimum()
        {
            var values = new List<double> { 3.0, 1.0, 2.0 };
            Assert.Equal(1.0, CursorPercentile.Percentile(values, 0.0), 10);
        }
    }
}

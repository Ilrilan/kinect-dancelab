// Поверхность DoubleList.Parse (T111f8sg6, вынесен из Options.cs как ParseDoubleList):
// InvariantCulture, отбрасывание непарсящихся и бесконечных значений, порядок и повторы.
// Чистая логика, без окна.
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class DoubleListTests
    {
        [Fact]
        public void Parse_List_InvariantCulture()
        {
            Assert.Equal(new[] { 1.5, 2.0 }, DoubleList.Parse("1.5,2"));
        }

        [Fact]
        public void Parse_DropsInvalidAndNonFinite()
        {
            Assert.Equal(new[] { 3.0 }, DoubleList.Parse("abc,NaN,Infinity,-Infinity,3"));
        }

        [Fact]
        public void Parse_KeepsOrderAndRepeats()
        {
            Assert.Equal(new[] { 2.0, 1.0, 2.0 }, DoubleList.Parse("2,1,2"));
        }

        [Fact]
        public void Parse_NullAndBlank_Empty()
        {
            Assert.Equal(new double[0], DoubleList.Parse(null));
            Assert.Equal(new double[0], DoubleList.Parse(" , "));
        }
    }
}

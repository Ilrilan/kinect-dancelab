// ViewModesTests.cs — тесты единого источника числа ракурсов (T112s-b5): Clamp даёт
// два только для 2, Label даёт обе надписи, All содержит ровно 1 и 2.

using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Единственный источник числа ракурсов (T112s-b5): зажим, надписи, список.</summary>
    public class ViewModesTests
    {
        [Fact]
        public void Clamp_TwoGivesTwo()
        {
            Assert.Equal(ViewModes.Max, ViewModes.Clamp(2));
        }

        [Fact]
        public void Clamp_OtherValuesGiveOne()
        {
            Assert.Equal(ViewModes.Min, ViewModes.Clamp(1));
            Assert.Equal(ViewModes.Min, ViewModes.Clamp(0));
            Assert.Equal(ViewModes.Min, ViewModes.Clamp(-1));
            Assert.Equal(ViewModes.Min, ViewModes.Clamp(3));
            Assert.Equal(ViewModes.Min, ViewModes.Clamp(9));
        }

        [Fact]
        public void Label_GivesBothCaptions()
        {
            Assert.Equal("Два ракурса", ViewModes.Label(2));
            Assert.Equal("Один ракурс", ViewModes.Label(1));
        }

        [Fact]
        public void All_ContainsExactlyOneAndTwo()
        {
            Assert.Equal(new[] { 1, 2 }, ViewModes.All);
        }
    }
}

using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Тесты состояния слота (T111f8sa2, PickerSlot): новый слот пуст; Clear сбрасывает
    /// держателя, потерю и якорь отсутствия, а последнее место остаётся — по нему
    /// сравнивается рост новичка.
    /// </summary>
    public class PickerSlotTests
    {
        /// <summary>Человек кадра.</summary>
        private static PersonAt P(int id)
        {
            return new PersonAt(id, 2.0, 0.1, 1.0, null);
        }

        [Fact]
        public void NewSlot_IsEmpty()
        {
            var slot = new PickerSlot();
            Assert.Null(slot.Id);
            Assert.False(slot.Lost);
            Assert.False(slot.HasPlace);
            Assert.Null(slot.MissingSince);
        }

        [Fact]
        public void Clear_ResetsHolder_KeepsPlace()
        {
            var slot = new PickerSlot();
            slot.Id = 5;
            slot.Lost = true;
            slot.MissingSince = 1.0;
            slot.Place = P(5);
            slot.HasPlace = true;

            slot.Clear();
            Assert.Null(slot.Id);
            Assert.False(slot.Lost);
            Assert.Null(slot.MissingSince);

            Assert.True(slot.HasPlace); // место осталось
            Assert.Equal(5, slot.Place.Id);
        }

        [Fact]
        public void Clear_OnEmptySlot_StaysEmpty()
        {
            var slot = new PickerSlot();
            slot.Clear();
            Assert.Null(slot.Id);
            Assert.False(slot.Lost);
            Assert.Null(slot.MissingSince);
            Assert.False(slot.HasPlace);
        }
    }
}

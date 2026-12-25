using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;
using static DanceLab.Core.Tests.PlayerSlotsTestsHelpers;

namespace DanceLab.Core.Tests
{
    public partial class PlayerSlotsTests
    {
        [Fact]
        public void BothSlotsEmpty_ThreeBodies_TwoClosestByZTaken()
        {
            var slots = new PlayerSlots();

            // Ближайшие к сенсору — тела 2 (Z 2.5) и 1 (Z 3.0); тело 3 (Z 4.0) не берётся,
            // левым становится тело с меньшим X
            var result = slots.Update(Frame(B(1, -0.9, 3.0), B(2, 0.9, 2.5), B(3, -1.0, 4.0)), 0);

            Assert.Equal(1, result[0].Id);
            Assert.Equal(-0.9, result[0].X, 12);
            Assert.Equal(2, result[1].Id);
            Assert.Equal(0.9, result[1].X, 12);
        }
        [Fact]
        public void DuplicateId_FirstOccurrenceTaken()
        {
            var slots = new PlayerSlots();

            // Тело 5 повторяется: берётся первое вхождение (X -0.4, Z 2.0)
            var result = slots.Update(Frame(B(5, -0.4, 2.0), B(5, 10.0, 9.0), B(6, 0.4)), 0);

            Assert.Equal(5, result[0].Id);
            Assert.Equal(-0.4, result[0].X, 12);
            Assert.Equal(2.0, result[0].Z, 12);
            Assert.Equal(6, result[1].Id);
        }

        [Fact]
        public void RightSlotEmpty_TwoFreeBodiesRightOfBound_TakesLargestX()
        {
            var slots = new PlayerSlots();
            slots.Update(Frame(B(1, -0.5)), 0);

            // Левое место занято телом 1, правое пусто; свободные тела на 0.2 и 0.6:
            // правое место берёт тело с наибольшим X (тело 4), тело 3 остаётся свободным
            slots.Update(Frame(B(1, -0.5), B(3, 0.2), B(4, 0.6)), 1);

            Assert.Equal(1, slots.Slots[0].Id);
            Assert.Equal(-0.5, slots.Slots[0].X, 12);
            Assert.Equal(4, slots.Slots[1].Id);
            Assert.Equal(0.6, slots.Slots[1].X, 12);
            Assert.NotEqual(3, slots.Slots[1].Id);
            Assert.Null(slots.Slots[1].EmptySinceSec);
        }

        [Fact]
        public void LeftSlotEmpty_TwoFreeBodiesLeftOfBound_TakesSmallestX()
        {
            var slots = new PlayerSlots();
            slots.Update(Frame(B(2, 0.5)), 0);

            // Зеркально: правое место занято телом 2, левое пусто; свободные тела на -0.2
            // и -0.6: левое место берёт тело с наименьшим X (тело на -0.6)
            slots.Update(Frame(B(2, 0.5), B(3, -0.2), B(5, -0.6)), 1);

            Assert.Equal(2, slots.Slots[1].Id);
            Assert.Equal(0.5, slots.Slots[1].X, 12);
            Assert.Equal(5, slots.Slots[0].Id);
            Assert.Equal(-0.6, slots.Slots[0].X, 12);
            Assert.NotEqual(3, slots.Slots[0].Id);
        }

        [Fact]
        public void RightSlotEmpty_EqualXFreeBodiesRightOfBound_TakesSmallerId()
        {
            var slots = new PlayerSlots();
            slots.Update(Frame(B(1, -0.5)), 0);

            // Равный X у двух свободных тел правее границы: берётся тело 3 (меньший Id)
            slots.Update(Frame(B(1, -0.5), B(4, 0.3), B(3, 0.3)), 1);

            Assert.Equal(1, slots.Slots[0].Id);
            Assert.Equal(3, slots.Slots[1].Id);
            Assert.Equal(0.3, slots.Slots[1].X, 12);
            Assert.NotEqual(4, slots.Slots[1].Id);
        }

        [Fact]
        public void LeftSlotEmpty_EqualXFreeBodiesLeftOfBound_TakesSmallerId()
        {
            var slots = new PlayerSlots();
            slots.Update(Frame(B(2, 0.5)), 0);

            // Равный X у двух свободных тел левее границы: берётся тело 3 (меньший Id)
            slots.Update(Frame(B(2, 0.5), B(4, -0.3), B(3, -0.3)), 1);

            Assert.Equal(2, slots.Slots[1].Id);
            Assert.Equal(3, slots.Slots[0].Id);
            Assert.Equal(-0.3, slots.Slots[0].X, 12);
            Assert.NotEqual(4, slots.Slots[0].Id);
        }

        [Fact]
        public void RightSlotEmpty_OnlyFreeBodyLeftOfLeftPlayer_RightStaysEmpty()
        {
            var slots = new PlayerSlots();
            slots.Update(Frame(B(1, -0.5)), 0);

            // Единственное свободное тело (-0.9) левее левого игрока (-0.5):
            // правое место не берёт его и остаётся пустым
            slots.Update(Frame(B(1, -0.5), B(3, -0.9)), 1);

            Assert.Equal(1, slots.Slots[0].Id);
            Assert.Equal(-0.5, slots.Slots[0].X, 12);
            Assert.Null(slots.Slots[1].Id);
            Assert.True(double.IsNaN(slots.Slots[1].X));
            Assert.Equal(0.0, slots.Slots[1].EmptySinceSec);
        }
    }
}

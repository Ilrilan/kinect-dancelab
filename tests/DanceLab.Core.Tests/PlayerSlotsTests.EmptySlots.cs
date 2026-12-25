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
        public void EmptyFrame_BothSlotsEmpty()
        {
            var slots = new PlayerSlots();

            // До первого кадра оба места пустые
            Assert.Null(slots.Slots[0].Id);
            Assert.Null(slots.Slots[1].Id);

            slots.Update(Frame(B(1, -0.5), B(2, 0.5)), 0);
            slots.Update(Frame(), 20);

            Assert.Null(slots.Slots[0].Id);
            Assert.Null(slots.Slots[1].Id);
            Assert.True(double.IsNaN(slots.Slots[0].X));
            Assert.True(double.IsNaN(slots.Slots[1].Z));
            Assert.Equal(20.0, slots.Slots[0].EmptySinceSec);
            Assert.Equal(20.0, slots.Slots[1].EmptySinceSec);
        }

        [Fact]
        public void SingleBodyRightOfZero_OccupiesRightSlot()
        {
            var slots = new PlayerSlots();

            slots.Update(Frame(B(7, 0.6)), 5);

            Assert.Null(slots.Slots[0].Id);
            Assert.Equal(5.0, slots.Slots[0].EmptySinceSec);
            Assert.Equal(7, slots.Slots[1].Id);
            Assert.Equal(0.6, slots.Slots[1].X, 12);
        }

        [Fact]
        public void SingleBodyLeftOfZero_OccupiesLeftSlot()
        {
            var slots = new PlayerSlots();

            slots.Update(Frame(B(7, -0.6)), 5);

            Assert.Equal(7, slots.Slots[0].Id);
            Assert.Equal(-0.6, slots.Slots[0].X, 12);
            Assert.Null(slots.Slots[1].Id);
            Assert.Equal(5.0, slots.Slots[1].EmptySinceSec);
        }
        [Fact]
        public void BothSlotsEmpty_SingleBodyExactlyAtZero_BothStayEmpty()
        {
            var slots = new PlayerSlots();

            // Тело ровно на нуле: не левее нуля и не правее нуля — оба места пустые
            var result = slots.Update(Frame(B(9, 0.0)), 7);

            Assert.Null(result[0].Id);
            Assert.Null(result[1].Id);
            Assert.True(double.IsNaN(result[0].X));
            Assert.True(double.IsNaN(result[1].X));
            Assert.Equal(7.0, result[0].EmptySinceSec);
            Assert.Equal(7.0, result[1].EmptySinceSec);
        }
    }
}

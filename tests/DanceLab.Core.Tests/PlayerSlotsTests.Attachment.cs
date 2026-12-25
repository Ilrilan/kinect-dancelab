using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;
using static DanceLab.Core.Tests.PlayerSlotsTestsHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Тесты раскладки тел по двум местам (specs/player/trial-duel.md, Contract 1, S4, S8):
    /// крепление занятых мест за идентификаторами тел, разбор свободных тел по сторонам,
    /// выбор двух ближайших по Z при двух пустых местах, время потери места, дубли идентификаторов.
    /// Ожидания буквальные.
    /// </summary>
    public partial class PlayerSlotsTests
    {
        [Fact]
        public void TwoBodies_EmptySlots_LeftGetsSmallerX()
        {
            var slots = new PlayerSlots();

            var result = slots.Update(Frame(B(1, -0.5), B(2, 0.5)), 0);

            Assert.Equal(2, result.Count);
            Assert.Equal(1, result[0].Id);
            Assert.Equal(-0.5, result[0].X, 12);
            Assert.Equal(2, result[1].Id);
            Assert.Equal(0.5, result[1].X, 12);
            Assert.Null(result[0].EmptySinceSec);
            Assert.Null(result[1].EmptySinceSec);
            // Состояние запомнено: Slots совпадает с последним кадром
            Assert.Equal(result[0].Id, slots.Slots[0].Id);
            Assert.Equal(result[1].Id, slots.Slots[1].Id);
        }

        [Fact]
        public void BodiesSwapSides_SlotsKeepAttachmentById()
        {
            var slots = new PlayerSlots();
            slots.Update(Frame(B(1, -0.5), B(2, 0.5)), 0);

            // Тела поменялись сторонами, идентификаторы те же: места держат свои тела
            slots.Update(Frame(B(1, 0.5), B(2, -0.5)), 1);

            Assert.Equal(1, slots.Slots[0].Id);
            Assert.Equal(0.5, slots.Slots[0].X, 12);
            Assert.Equal(2, slots.Slots[1].Id);
            Assert.Equal(-0.5, slots.Slots[1].X, 12);
            Assert.Null(slots.Slots[0].EmptySinceSec);
        }

        [Fact]
        public void BodyLeavesAndReturnsSameId_SameSlot_EmptySinceFilledWhileAbsent()
        {
            var slots = new PlayerSlots();
            slots.Update(Frame(B(1, -0.5), B(2, 0.5)), 0);

            // Тело 1 вышло: левое место пустеет с этого кадра
            slots.Update(Frame(B(2, 0.5)), 10);
            Assert.Null(slots.Slots[0].Id);
            Assert.Equal(10.0, slots.Slots[0].EmptySinceSec);
            Assert.True(double.IsNaN(slots.Slots[0].X));
            Assert.Equal(2, slots.Slots[1].Id);

            // Ещё кадр без тела 1: время потери не сдвигается
            slots.Update(Frame(B(2, 0.5)), 12);
            Assert.Null(slots.Slots[0].Id);
            Assert.Equal(10.0, slots.Slots[0].EmptySinceSec);

            // Тело 1 вернулось с тем же идентификатором: то же место, время потери снято
            slots.Update(Frame(B(1, -0.7), B(2, 0.5)), 15);
            Assert.Equal(1, slots.Slots[0].Id);
            Assert.Equal(-0.7, slots.Slots[0].X, 12);
            Assert.Null(slots.Slots[0].EmptySinceSec);
            Assert.Equal(2, slots.Slots[1].Id);
        }

        [Fact]
        public void BodyReturnsWithNewIdOnOwnSide_SlotTakesNewBody()
        {
            var slots = new PlayerSlots();
            slots.Update(Frame(B(1, -0.5), B(2, 0.5)), 0);

            // Тело 1 вышло
            slots.Update(Frame(B(2, 0.5)), 10);
            Assert.Null(slots.Slots[0].Id);

            // Новое тело 3 встало на левой стороне: левое место его занимает
            slots.Update(Frame(B(2, 0.5), B(3, -0.8)), 11);

            Assert.Equal(3, slots.Slots[0].Id);
            Assert.Equal(-0.8, slots.Slots[0].X, 12);
            Assert.Null(slots.Slots[0].EmptySinceSec);
            Assert.Equal(2, slots.Slots[1].Id);
        }

        [Fact]
        public void ThirdBody_DoesNotTakeOccupiedSlot()
        {
            var slots = new PlayerSlots();
            slots.Update(Frame(B(1, -0.5), B(2, 0.5)), 0);

            // Третье тело появилось: занятые места держат свои идентификаторы
            slots.Update(Frame(B(1, -0.7), B(2, 0.5), B(3, -0.9)), 1);

            Assert.Equal(1, slots.Slots[0].Id);
            Assert.Equal(-0.7, slots.Slots[0].X, 12);
            Assert.Equal(2, slots.Slots[1].Id);
            Assert.NotEqual(3, slots.Slots[0].Id);
            Assert.NotEqual(3, slots.Slots[1].Id);
            Assert.Null(slots.Slots[0].EmptySinceSec);
        }
    }
}

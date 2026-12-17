using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Тесты раскладки тел по двум местам (specs/player/trial-duel.md, Contract 1, S4, S8):
    /// крепление занятых мест за идентификаторами тел, разбор свободных тел по сторонам,
    /// выбор двух ближайших по Z при двух пустых местах, время потери места, дубли идентификаторов.
    /// Ожидания буквальные.
    /// </summary>
    public class PlayerSlotsTests
    {
        private static BodySpot B(int id, double x, double z = 2.0)
        {
            return new BodySpot(id, x, z);
        }

        private static IReadOnlyList<BodySpot> Frame(params BodySpot[] bodies)
        {
            return bodies;
        }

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

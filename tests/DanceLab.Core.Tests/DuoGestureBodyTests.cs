// T111f8o: тесты ядра — выбор тела для жестов при duo (specs/player/trial-duel.md, S10,
// T107f): DuoGestureBody.IdFor — перенос GestureBodyIdForDuo из окна (T111f8).

using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Play (T111f8o): выбор тела для жестов при duo.</summary>
    public class DuoGestureBodyTests
    {
        /// <summary>(1) Оба места заняты — тело левого места.</summary>
        [Fact]
        public void BothOccupied_ReturnsLeftId()
        {
            var views = new List<SlotView>
            {
                new SlotView(PlayerSide.Left, 11, -0.6, 2.5, null),
                new SlotView(PlayerSide.Right, 12, 0.6, 2.5, null),
            };
            Assert.Equal(11, DuoGestureBody.IdFor(views));
        }

        /// <summary>(2) Левое место пусто — тело правого места.</summary>
        [Fact]
        public void LeftEmpty_ReturnsRightId()
        {
            var views = new List<SlotView>
            {
                SlotView.Empty(PlayerSide.Left),
                new SlotView(PlayerSide.Right, 12, 0.6, 2.5, null),
            };
            Assert.Equal(12, DuoGestureBody.IdFor(views));
        }

        /// <summary>(3) Оба места пусты и пустой список — null.</summary>
        [Fact]
        public void BothEmpty_AndEmptyList_ReturnsNull()
        {
            var views = new List<SlotView>
            {
                SlotView.Empty(PlayerSide.Left),
                SlotView.Empty(PlayerSide.Right),
            };
            Assert.Null(DuoGestureBody.IdFor(views));
            Assert.Null(DuoGestureBody.IdFor(new List<SlotView>()));
        }
    }
}

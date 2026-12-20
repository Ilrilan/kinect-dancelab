using System.Collections.Generic;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка выбора человека для жестов (specs/player/trial-scene-change.md,
    /// S123, T110ab): жесты до игры читаются у одного человека. Факты:
    /// - в кадре никого — null;
    /// - в кадре один — он;
    /// - в кадре двое, удержания не было — ближайший;
    /// - удерживаемый в кадре остаётся, хотя другой ближе;
    /// - удерживаемый пропал — ближайший из оставшихся;
    /// - ближайшего нет (меньше нуля), удержания нет — null.
    /// </summary>
    public class GesturePersonTests
    {
        [Fact]
        public void Pick_EmptyFrame_ReturnsNull()
        {
            Assert.Null(GesturePerson.Pick(new List<int>(), 7, null));
        }

        [Fact]
        public void Pick_SingleBody_ReturnsIt()
        {
            Assert.Equal(11, GesturePerson.Pick(new List<int> { 11 }, 11, null));
        }

        [Fact]
        public void Pick_TwoBodiesNoHold_ReturnsNearest()
        {
            Assert.Equal(4, GesturePerson.Pick(new List<int> { 9, 4 }, 4, null));
        }

        [Fact]
        public void Pick_HeldBodyStays_EvenWhenOtherIsCloser()
        {
            Assert.Equal(9, GesturePerson.Pick(new List<int> { 9, 4 }, 4, 9));
        }

        [Fact]
        public void Pick_HeldBodyGone_ReturnsNearestOfRest()
        {
            Assert.Equal(6, GesturePerson.Pick(new List<int> { 6, 12 }, 6, 9));
        }

        [Fact]
        public void Pick_NearestBelowZeroNoHold_ReturnsNull()
        {
            Assert.Null(GesturePerson.Pick(new List<int> { 3 }, -1, null));
        }
    }
}

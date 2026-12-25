using System;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class PlayerPickerTests
    {
        [Fact]
        public void TwoBuilds_EachSlotOwn_DuoLostWhenSecondMissing()
        {
            var picker = new PlayerPicker();
            picker.SetKnownBuilds(new[] { M0(), M1() });
            var duo = new[] { P(1, 2.0, -0.3, 1.0, M0()), P(2, 2.3, 0.3, 1.0, M1()) };
            Run(picker, 0.0, 3.0, duo);
            Assert.Equal(1, picker.PlayerId); // свой по первому сложению
            Assert.Equal(2, picker.DuoId); // свой по второму
            Assert.False(picker.PlayerLost);
            Assert.False(picker.DuoLost);

            // Второй пропал на 3 с: DuoLost, игрок держится
            Run(picker, 3.033, 6.0, P(1, 2.0, -0.3, 1.0, M0()));
            Assert.Equal(1, picker.PlayerId);
            Assert.False(picker.PlayerLost);
            Assert.Null(picker.DuoId);
            Assert.True(picker.DuoLost);
        }

        [Fact]
        public void EntranceDuoCandidate_WithinEightTenths_BecomesCandidateAfterSecond()
        {
            var picker = new PlayerPicker(); // вход
            var both = new[] { P(1, 2.0, 0.0, 1.0), P(2, 2.6, 0.3, 1.0) };

            Run(picker, 0.0, 1.9, both);
            Assert.Null(picker.PlayerId);
            Assert.Null(picker.DuoId);

            Run(picker, 1.933, 2.2, both);
            Assert.Equal(1, picker.PlayerId); // игрок выбран

            Run(picker, 2.233, 2.9, both);
            Assert.Null(picker.DuoId); // второй при игроке меньше 1 с

            // Стоящий не дальше 0,8 м по глубине — кандидат на второго через 1 с
            Run(picker, 2.933, 3.2, both);
            Assert.Equal(2, picker.DuoId);
        }

        [Fact]
        public void EntranceDuoCandidate_TwelveTenthsFarther_NoCandidate()
        {
            var picker = new PlayerPicker();

            // На 1,2 м дальше игрока — кандидата на второго нет
            Run(picker, 0.0, 12.0, P(1, 2.0, 0.0, 1.0), P(2, 3.2, 0.3, 1.0));
            Assert.Equal(1, picker.PlayerId);
            Assert.Null(picker.DuoId);
        }
    }
}

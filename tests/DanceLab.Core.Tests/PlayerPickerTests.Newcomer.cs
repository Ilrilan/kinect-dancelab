using System;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class PlayerPickerTests
    {
        [Fact]
        public void Newcomer_NonMatchingInCenter_AfterFiveSeconds()
        {
            var picker = new PlayerPicker();
            picker.SetKnownBuilds(new[] { M0() });
            Run(picker, 0.0, 3.0, P(1, 2.0, 0.0, 1.0, M0()));
            Assert.Equal(1, picker.PlayerId);

            // Игрок пропал; в центре стоит не совпавший (мерки другого сложения) — новичок
            Run(picker, 3.033, 6.0, P(9, 2.4, 0.2, 1.0, M1()));
            Assert.Null(picker.NewcomerId); // стоит меньше 5 с при отсутствующем игроке

            Run(picker, 6.033, 12.0, P(9, 2.4, 0.2, 1.0, M1()));
            Assert.Equal(9, picker.NewcomerId);
            Assert.True(picker.PlayerLost);
        }

        [Fact]
        public void Newcomer_Cleared_WhenKnownPlayerReturns()
        {
            var picker = new PlayerPicker();
            picker.SetKnownBuilds(new[] { M0() });
            Run(picker, 0.0, 3.0, P(1, 2.0, 0.0, 1.0, M0()));
            Run(picker, 3.033, 12.0, P(9, 2.4, 0.2, 1.0, M1()));
            Assert.Equal(9, picker.NewcomerId);
            Assert.True(picker.PlayerLost);

            // Известный игрок вернулся: новичок обнулён
            var both = new[] { P(1, 2.0, 0.0, 1.0, M0()), P(9, 2.4, 0.2, 1.0, M1()) };
            Run(picker, 12.033, 13.5, both);
            Assert.Equal(1, picker.PlayerId);
            Assert.Null(picker.NewcomerId);
            Assert.False(picker.PlayerLost);
        }

        [Fact]
        public void Newcomer_OffCenter_AtOneMeter_IsNotNewcomer()
        {
            var picker = new PlayerPicker();
            picker.SetKnownBuilds(new[] { M0() });
            Run(picker, 0.0, 3.0, P(1, 2.0, 0.0, 1.0, M0()));
            Assert.Equal(1, picker.PlayerId);

            // Не совпавший в стороне (за 1 м от центра) — не новичок
            Run(picker, 3.033, 13.0, P(9, 2.4, 1.0, 1.0, M1()));
            Assert.Null(picker.NewcomerId);
            Assert.True(picker.PlayerLost);
        }

        [Fact]
        public void Newcomer_SittingInCenter_IsNotNewcomer()
        {
            var picker = new PlayerPicker();
            picker.SetKnownBuilds(new[] { M0() });
            Run(picker, 0.0, 3.0, P(1, 2.0, 0.0, 1.0, M0()));
            Assert.Equal(1, picker.PlayerId);

            // Сидящий в центре (корень на 0,5 м ниже места игрока) — не новичок
            Run(picker, 3.033, 13.0, P(9, 2.4, 0.0, 0.5, M1()));
            Assert.Null(picker.NewcomerId);
            Assert.True(picker.PlayerLost);
        }
    }
}

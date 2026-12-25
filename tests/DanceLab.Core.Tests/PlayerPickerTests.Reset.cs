using System;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class PlayerPickerTests
    {
        [Fact]
        public void Reset_ClearsObservations_KeepsKnownBuilds()
        {
            var picker = new PlayerPicker();
            picker.SetKnownBuilds(new[] { M0() });
            Run(picker, 0.0, 3.0, P(1, 2.0, 0.0, 1.0, M0()));
            Assert.Equal(1, picker.PlayerId);

            picker.Reset();
            Assert.Null(picker.PlayerId);
            Assert.Null(picker.DuoId);
            Assert.False(picker.PlayerLost);
            Assert.False(picker.DuoLost);
            Assert.Null(picker.NewcomerId);

            // Сложения остались: совпавший опознаётся снова, без нового SetKnownBuilds
            Run(picker, 3.033, 3.9, P(1, 2.0, 0.0, 1.0, M0()));
            Assert.Null(picker.PlayerId); // окно совпадения после сброса ещё не набрало 1 с

            Run(picker, 3.933, 5.6, P(1, 2.0, 0.0, 1.0, M0()));
            Assert.Equal(1, picker.PlayerId);

            // Посторонний, стоящий ближе (мерки другого сложения), игроком не становится
            Run(picker, 5.633, 8.0, P(1, 2.0, 0.0, 1.0, M0()), P(2, 1.2, 0.0, 1.0, M1()));
            Assert.Equal(1, picker.PlayerId);

            // Посторонний в зоне один, дольше 2 с: игроком не становится, пока сложения заданы
            Run(picker, 8.033, 10.5, P(2, 2.0, 0.0, 1.0, M1()));
            Assert.Null(picker.PlayerId);
            Assert.True(picker.PlayerLost); // игра ждёт своего
            Assert.Null(picker.NewcomerId);
        }

        [Fact]
        public void TimeGoingBackwards_ActsLikeReset()
        {
            var picker = new PlayerPicker();
            picker.SetKnownBuilds(new[] { M0() });
            Run(picker, 0.0, 3.0, P(1, 2.0, 0.0, 1.0, M0()));
            Assert.Equal(1, picker.PlayerId);

            // Перемотка: tSec меньше прошлого вызова — наблюдения как после Reset,
            // сложения остаются заданными
            picker.Update(1.0, new[] { P(1, 2.0, 0.0, 1.0, M0()) });
            Assert.Null(picker.PlayerId);
            Assert.False(picker.PlayerLost);
            Assert.Null(picker.NewcomerId);

            // Совпавший опознаётся снова по меркам, без нового SetKnownBuilds
            Run(picker, 1.033, 2.3, P(1, 2.0, 0.0, 1.0, M0()));
            Assert.Equal(1, picker.PlayerId);
        }
    }
}

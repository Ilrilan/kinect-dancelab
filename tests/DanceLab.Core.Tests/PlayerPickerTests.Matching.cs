using System;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class PlayerPickerTests
    {
        /// <summary>Шум мерок: рост плюс-минус 1 см, остальные величины плюс-минус 1 %.</summary>
        private static BodyMeasures Noisy(BodyMeasures m, bool up)
        {
            var k = up ? 1.01 : 0.99;
            return new BodyMeasures(
                m.HeightM + (up ? 0.01 : -0.01),
                m.ShoulderM * k,
                m.HipM * k,
                m.ArmM * k,
                m.LegM * k,
                m.TorsoM * k,
                m.ShoulderElevDeg * k);
        }

        /// <summary>Подаёт одного человека с шумом мерок (кадр за кадром плюс-минус).</summary>
        private static void RunNoisy(PlayerPicker picker, double fromSec, double toSec, int id, double depthM, BodyMeasures baseMeasures)
        {
            var up = false;
            for (var t = fromSec; t <= toSec + 1e-9; t += Dt)
            {
                picker.Update(t, new[] { P(id, depthM, 0.0, 1.0, Noisy(baseMeasures, up)) });
                up = !up;
            }
        }

        [Fact]
        public void WithOneKnownBuild_MatchedIsPlayer_CloserOtherBuildDoesNotSteal()
        {
            var picker = new PlayerPicker();
            RunNoisy(picker, 0.0, 2.2, 1, 2.0, M0()); // вход: тот же человек в зоне стал игроком
            picker.SetKnownBuilds(new[] { M0() });

            // Совпавший (шум: плюс-минус 1 см роста, 1 % остальных) — игрок; стоящий ближе
            // человек с мерками другого сложения (рост +15 см, плечи +10 %) не перебивает
            var both = new[] { P(1, 2.0, 0.0, 1.0, M0()), P(2, 1.2, 0.0, 1.0, M1()) };
            Run(picker, 2.233, 3.0, both);
            Assert.Equal(1, picker.PlayerId);

            Run(picker, 3.033, 12.0, both);
            Assert.Equal(1, picker.PlayerId);
            Assert.Null(picker.DuoId); // второе сложение не задано — второго нет
        }

        [Fact]
        public void NullAndInvalidMeasures_DoNotMatch()
        {
            var picker = new PlayerPicker();
            picker.SetKnownBuilds(new[] { M0() });

            // Человек без мерок и с невалидными мерками не совпадают: игроком не становятся
            var invalid = new BodyMeasures(double.NaN, 0.40, 0.30, 0.55, 0.85, 0.55, 10.0);
            Run(picker, 0.0, 10.0, P(6, 2.0, 0.0, 1.0), P(7, 2.5, 0.3, 1.0, invalid));
            Assert.Null(picker.PlayerId);
            Assert.True(picker.PlayerLost); // игра ждёт своего игрока
            Assert.Equal(6, picker.NewcomerId); // не совпавший в центре — новичок
        }

        [Fact]
        public void PlayerLost_GameWaits_StrangerDoesNotTakeSlot()
        {
            var picker = new PlayerPicker();
            picker.SetKnownBuilds(new[] { M0() });
            Run(picker, 0.0, 3.0, P(1, 2.0, 0.0, 1.0, M0()));
            Assert.Equal(1, picker.PlayerId); // совпавший стал игроком

            // Игрок пропал на 3 с: после 1,5 с потеря, игра ждёт
            Run(picker, 3.033, 6.0, P(2, 2.0, 0.0, 1.0, M1()));
            Assert.True(picker.PlayerLost);
            Assert.Null(picker.PlayerId);
        }

        [Fact]
        public void MatchingPersonReturns_PlayerAgain()
        {
            var picker = new PlayerPicker();
            picker.SetKnownBuilds(new[] { M0() });
            Run(picker, 0.0, 3.0, P(1, 2.0, 0.0, 1.0, M0()));
            Assert.Equal(1, picker.PlayerId);

            Run(picker, 3.033, 5.0);
            Assert.True(picker.PlayerLost);

            // Вернулся совпавший (другой номер трекера, те же мерки): игрок снова
            Run(picker, 5.033, 5.9, P(7, 2.05, 0.05, 1.0, M0()));
            Assert.Null(picker.PlayerId); // окно совпадения ещё не набрало 1 с

            Run(picker, 5.933, 6.5, P(7, 2.05, 0.05, 1.0, M0()));
            Assert.Equal(7, picker.PlayerId);
            Assert.False(picker.PlayerLost);
        }
    }
}

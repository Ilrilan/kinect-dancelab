using System;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Тесты выбора игрока (specs/player/trial-scene-players.md, «Ядро»): на входе (сложения
    /// не заданы) ближайший в зоне становится игроком через 2 с и держится, вне зоны не
    /// становится; кандидат на второго — стоящий не дальше 0,8 м по глубине. Когда игра
    /// задала сложения (SetKnownBuilds), игрок — совпавший по меркам (медиана за 1 с,
    /// Similarity не меньше 0,5), не совпавшие игрой не замечаются; потеря — PlayerLost/
    /// DuoLost, игра ждёт вернувшегося совпавшего; пока игрока нет, не совпавший в центре
    /// (корень стоя) дольше 5 с — новичок NewcomerId, в стороне или сидя — нет. Reset и
    /// перемотка времени обнуляют наблюдения и оставляют известные сложения: совпавший
    /// опознаётся снова без нового SetKnownBuilds, посторонний игроком не становится.
    /// Время подаётся кадрами по 1/30 с. Ожидания буквальные.
    /// </summary>
    public class PlayerPickerTests
    {
        private const double Dt = 1.0 / 30.0;

        /// <summary>Мерки первого сложения: рост 1,70 м.</summary>
        private static BodyMeasures M0()
        {
            return new BodyMeasures(1.70, 0.40, 0.30, 0.55, 0.85, 0.55, 10.0);
        }

        /// <summary>Мерки второго сложения: рост на 15 см больше, плечи шире на 10 %.</summary>
        private static BodyMeasures M1()
        {
            return new BodyMeasures(1.85, 0.44, 0.30, 0.55, 0.85, 0.55, 10.0);
        }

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

        /// <summary>Человек кадра: корень на высоте 1 м, без мерок, если не сказано другое.</summary>
        private static PersonAt P(int id, double depthM, double x = 0.0, double y = 1.0, BodyMeasures? measures = null)
        {
            return new PersonAt(id, depthM, x, y, measures);
        }

        /// <summary>Подаёт один и тот же состав кадра по 1/30 с от fromSec до toSec.</summary>
        private static void Run(PlayerPicker picker, double fromSec, double toSec, params PersonAt[] people)
        {
            for (var t = fromSec; t <= toSec + 1e-9; t += Dt)
            {
                picker.Update(t, people);
            }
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
        public void Entrance_NearestInZone_BecomesPlayerAfterTwoSeconds_AndHolds()
        {
            var picker = new PlayerPicker(); // сложения не заданы — вход
            var frame = new[] { P(1, 2.0, 0.0), P(2, 3.5, 0.1) };

            Run(picker, 0.0, 1.9, frame);
            Assert.Null(picker.PlayerId); // до 2 с игрока ещё нет

            Run(picker, 1.933, 2.2, frame);
            Assert.Equal(1, picker.PlayerId); // ближайший в зоне стал игроком через 2 с
            Assert.False(picker.PlayerLost);
            Assert.False(picker.DuoLost);

            Run(picker, 2.233, 6.0, frame);
            Assert.Equal(1, picker.PlayerId); // и держится дальше
            Assert.Null(picker.DuoId); // второй на 1,5 м глубже — не кандидат
        }

        [Fact]
        public void Entrance_OutsideZone_NeverBecomesPlayer()
        {
            var picker = new PlayerPicker();

            // Человек вне зоны (|X| больше 0,8) один в кадре: игроком не становится
            Run(picker, 0.0, 3.0, P(3, 1.5, 1.2));
            Assert.Null(picker.PlayerId);

            // В зоне появился другой, хоть и дальше: игрок — ближайший в зоне
            Run(picker, 3.033, 5.5, P(3, 1.5, 1.2), P(4, 3.0, 0.0));
            Assert.Equal(4, picker.PlayerId);
            Assert.NotEqual(3, picker.PlayerId);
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

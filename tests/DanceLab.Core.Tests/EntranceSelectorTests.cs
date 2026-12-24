using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Тесты выбора на входе (T111f8sa2, EntranceSelector): игрок — ближайший в зоне
    /// (|X| не больше 0,8 м), непрерывно 2 с; вне зоны игроком не становится; держится,
    /// пока в кадре; кандидат на второго — не дальше игрока чем на 0,8 м по глубине,
    /// непрерывно 1 с; без игрока в кадре второго нет.
    /// </summary>
    public class EntranceSelectorTests
    {
        private const double Dt = 1.0 / 30.0;

        /// <summary>Человек кадра: глубина, боковое смещение.</summary>
        private static PersonAt P(int id, double depthM, double x = 0.0)
        {
            return new PersonAt(id, depthM, x, 1.0, null);
        }

        /// <summary>Подаёт кадр по 1/30 с от fromSec до toSec.</summary>
        private static void Run(EntranceSelector selector, PickerSlot player, PickerSlot duo, double fromSec, double toSec, params PersonAt[] people)
        {
            for (var t = fromSec; t <= toSec + 1e-9; t += Dt)
            {
                selector.Update(t, new List<PersonAt>(people), player, duo);
            }
        }

        [Fact]
        public void NearestInZone_BecomesPlayerAfterTwoSeconds()
        {
            var selector = new EntranceSelector();
            var player = new PickerSlot();
            var duo = new PickerSlot();
            var both = new[] { P(1, 2.0, 0.0), P(2, 3.5, 0.1) };

            Run(selector, player, duo, 0.0, 1.9, both);
            Assert.Null(player.Id); // до 2 с игрока ещё нет

            Run(selector, player, duo, 1.933, 2.2, both);
            Assert.Equal(1, player.Id); // ближайший в зоне стал игроком через 2 с
            Assert.False(player.Lost);
        }

        [Fact]
        public void OutsideZone_NeverBecomesPlayer()
        {
            var selector = new EntranceSelector();
            var player = new PickerSlot();
            var duo = new PickerSlot();

            // Человек вне зоны (|X| больше 0,8) один в кадре: игроком не становится
            Run(selector, player, duo, 0.0, 3.0, P(3, 1.5, 1.2));
            Assert.Null(player.Id);
        }

        [Fact]
        public void PlayerHolds_WhileInFrame_DuoNeedsGap()
        {
            var selector = new EntranceSelector();
            var player = new PickerSlot();
            var duo = new PickerSlot();
            var both = new[] { P(1, 2.0, 0.0), P(2, 3.5, 0.1) };

            Run(selector, player, duo, 0.0, 6.0, both);
            Assert.Equal(1, player.Id); // держится дальше
            Assert.True(player.HasPlace);
            Assert.Null(duo.Id); // второй на 1,5 м глубже — не кандидат
        }

        [Fact]
        public void DuoCandidate_WithinGap_AfterOneSecond()
        {
            var selector = new EntranceSelector();
            var player = new PickerSlot();
            var duo = new PickerSlot();
            var both = new[] { P(1, 2.0, 0.0), P(2, 2.6, 0.3) };

            Run(selector, player, duo, 0.0, 1.9, both);
            Assert.Null(player.Id);
            Assert.Null(duo.Id);

            Run(selector, player, duo, 1.933, 2.2, both);
            Assert.Equal(1, player.Id); // игрок выбран

            Run(selector, player, duo, 2.233, 2.9, both);
            Assert.Null(duo.Id); // второй при игроке меньше 1 с

            // Не дальше 0,8 м по глубине — кандидат на второго через 1 с
            Run(selector, player, duo, 2.933, 3.2, both);
            Assert.Equal(2, duo.Id);
        }

        [Fact]
        public void DuoCandidate_TooFarGap_NoCandidate()
        {
            var selector = new EntranceSelector();
            var player = new PickerSlot();
            var duo = new PickerSlot();

            // На 1,2 м дальше игрока — кандидата на второго нет
            Run(selector, player, duo, 0.0, 12.0, P(1, 2.0, 0.0), P(2, 3.2, 0.3));
            Assert.Equal(1, player.Id);
            Assert.Null(duo.Id);
        }
    }
}

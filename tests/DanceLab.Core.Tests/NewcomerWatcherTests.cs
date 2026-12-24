using System.Collections.Generic;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Тесты новичка (T111f8sa2, NewcomerWatcher): пока своего (игрока) нет, человек, не
    /// совпадающий со сложениями, в центре зоны (|X| не больше 0,6 м) дольше 5 с — новичок;
    /// в стороне, сидя (корень ниже последнего места игрока больше чем на 0,25 м) и
    /// совпавший по сложению — нет; при вернувшемся игроке новичок обнулён.
    /// </summary>
    public class NewcomerWatcherTests
    {
        private const double Dt = 1.0 / 30.0;

        /// <summary>Мерки известного сложения: рост 1,70 м.</summary>
        private static BodyMeasures M0()
        {
            return new BodyMeasures(1.70, 0.40, 0.30, 0.55, 0.85, 0.55, 10.0);
        }

        /// <summary>Мерки другого сложения: рост 1,85 м.</summary>
        private static BodyMeasures M1()
        {
            return new BodyMeasures(1.85, 0.44, 0.30, 0.55, 0.85, 0.55, 10.0);
        }

        /// <summary>Человек кадра: глубина, боковое смещение, высота корня, мерки.</summary>
        private static PersonAt P(int id, double depthM, double x, double y, BodyMeasures? measures)
        {
            return new PersonAt(id, depthM, x, y, measures);
        }

        /// <summary>Матчер со сложением M0 и человек id 9 (M1, не совпадает) в центре.</summary>
        private static (BuildMatcher Matcher, NewcomerWatcher Watcher, PickerSlot Player, PickerSlot Duo) Setup()
        {
            var matcher = new BuildMatcher();
            matcher.SetKnownBuilds(new[] { M0() });
            var watcher = new NewcomerWatcher(matcher);
            return (matcher, watcher, new PickerSlot(), new PickerSlot());
        }

        /// <summary>Подаёт кадр по 1/30 с от fromSec до toSec.</summary>
        private static void Run(BuildMatcher matcher, NewcomerWatcher watcher, PickerSlot player, PickerSlot duo, double fromSec, double toSec, params PersonAt[] people)
        {
            for (var t = fromSec; t <= toSec + 1e-9; t += Dt)
            {
                matcher.Update(t, new List<PersonAt>(people));
                watcher.Update(t, new List<PersonAt>(people), player, duo);
            }
        }

        [Fact]
        public void NonMatchingInCenter_AfterFiveSeconds_IsNewcomer()
        {
            var (matcher, watcher, player, duo) = Setup();
            var person = P(9, 2.4, 0.2, 1.0, M1());

            Run(matcher, watcher, player, duo, 0.0, 4.9, person);
            Assert.Null(watcher.NewcomerId); // стоит меньше 5 с

            Run(matcher, watcher, player, duo, 4.933, 6.0, person);
            Assert.Equal(9, watcher.NewcomerId);
        }

        [Fact]
        public void OffCenter_AtOneMeter_IsNotNewcomer()
        {
            var (matcher, watcher, player, duo) = Setup();

            // Не совпавший в стороне (за 1 м от центра) — не новичок
            Run(matcher, watcher, player, duo, 0.0, 13.0, P(9, 2.4, 1.0, 1.0, M1()));
            Assert.Null(watcher.NewcomerId);
        }

        [Fact]
        public void SittingInCenter_IsNotNewcomer()
        {
            var (matcher, watcher, player, duo) = Setup();

            // Место игрока видели (корень на 1 м); сидящий в центре (0,5 м) — не новичок
            player.Place = P(1, 2.0, 0.0, 1.0, null);
            player.HasPlace = true;
            Run(matcher, watcher, player, duo, 0.0, 13.0, P(9, 2.4, 0.0, 0.5, M1()));
            Assert.Null(watcher.NewcomerId);
        }

        [Fact]
        public void MatchingBuild_InCenter_IsNotNewcomer()
        {
            var (matcher, watcher, player, duo) = Setup();

            // Совпавший со сложением в центре игрой не замечается — не новичок
            Run(matcher, watcher, player, duo, 0.0, 13.0, P(9, 2.4, 0.0, 1.0, M0()));
            Assert.Null(watcher.NewcomerId);
        }

        [Fact]
        public void Cleared_WhenKnownPlayerReturns()
        {
            var (matcher, watcher, player, duo) = Setup();
            var person = P(9, 2.4, 0.2, 1.0, M1());
            Run(matcher, watcher, player, duo, 0.0, 6.0, person);
            Assert.Equal(9, watcher.NewcomerId);

            // Известный игрок вернулся: новичок обнулён
            player.Id = 1;
            Run(matcher, watcher, player, duo, 6.033, 6.4, person);
            Assert.Null(watcher.NewcomerId);
        }
    }
}

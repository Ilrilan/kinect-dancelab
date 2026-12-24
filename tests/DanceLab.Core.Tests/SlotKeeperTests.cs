using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Тесты удержания и потери слота (T111f8sa2, SlotKeeper): совпавший по меркам занимает
    /// слот, когда окно совпадения созрело; краткий пропуск ничего не меняет; отсутствие
    /// дольше PlayerLostSec — потеря; вернувшийся совпавший занимает слот снова, из двух
    /// совпавших берётся ближайший к сенсору; занятый другим слотом человек не берётся.
    /// </summary>
    public class SlotKeeperTests
    {
        private const double Dt = 1.0 / 30.0;

        /// <summary>Мерки первого сложения: рост 1,70 м.</summary>
        private static BodyMeasures M0()
        {
            return new BodyMeasures(1.70, 0.40, 0.30, 0.55, 0.85, 0.55, 10.0);
        }

        /// <summary>Мерки второго сложения.</summary>
        private static BodyMeasures M1()
        {
            return new BodyMeasures(1.85, 0.44, 0.30, 0.55, 0.85, 0.55, 10.0);
        }

        /// <summary>Человек кадра.</summary>
        private static PersonAt P(int id, double depthM, BodyMeasures? measures = null)
        {
            return new PersonAt(id, depthM, 0.0, 1.0, measures);
        }

        /// <summary>Подаёт кадр по 1/30 с от fromSec до toSec.</summary>
        private static void Run(SlotKeeper keeper, BuildMatcher matcher, PickerSlot slot, double fromSec, double toSec, params PersonAt[] people)
        {
            for (var t = fromSec; t <= toSec + 1e-9; t += Dt)
            {
                keeper.Update(t, new List<PersonAt>(people), slot, 0, null);
                matcher.Update(t, new List<PersonAt>(people));
            }
        }

        /// <summary>Матчер со сложением M0 и человек id 1 (M0) в кадре.</summary>
        private static (BuildMatcher Matcher, SlotKeeper Keeper, PickerSlot Slot) Setup()
        {
            var matcher = new BuildMatcher();
            matcher.SetKnownBuilds(new[] { M0() });
            var keeper = new SlotKeeper(matcher);
            return (matcher, keeper, new PickerSlot());
        }

        [Fact]
        public void MatchedPerson_TakesSlot_AfterWindowMatures()
        {
            var (matcher, keeper, slot) = Setup();

            Run(keeper, matcher, slot, 0.0, 0.9, P(1, 2.0, M0()));
            Assert.Null(slot.Id); // окно совпадения ещё не набрало 1 с

            Run(keeper, matcher, slot, 0.933, 2.0, P(1, 2.0, M0()));
            Assert.Equal(1, slot.Id);
            Assert.False(slot.Lost);
            Assert.True(slot.HasPlace);
        }

        [Fact]
        public void ShortGap_KeepsHolder()
        {
            var (matcher, keeper, slot) = Setup();
            Run(keeper, matcher, slot, 0.0, 3.0, P(1, 2.0, M0()));
            Assert.Equal(1, slot.Id);

            // Пропал на 1,1 с: меньше PlayerLostSec — слот держит своего
            Run(keeper, matcher, slot, 3.033, 4.133);
            Assert.Equal(1, slot.Id);
            Assert.False(slot.Lost);
        }

        [Fact]
        public void LongGap_LosesSlot()
        {
            var (matcher, keeper, slot) = Setup();
            Run(keeper, matcher, slot, 0.0, 3.0, P(1, 2.0, M0()));
            Assert.Equal(1, slot.Id);

            // Пропал на 2 с: дольше PlayerLostSec — потеря, игра ждёт
            Run(keeper, matcher, slot, 3.033, 5.0);
            Assert.Null(slot.Id);
            Assert.True(slot.Lost);
        }

        [Fact]
        public void LostSlot_TakesNearestMatchingPerson()
        {
            var (matcher, keeper, slot) = Setup();
            Run(keeper, matcher, slot, 0.0, 3.0, P(8, 2.5, M0()));
            Run(keeper, matcher, slot, 3.033, 5.0);
            Assert.True(slot.Lost);

            // Вернулись два совпавших: слот берёт ближайшего к сенсору (id 8, 2,5 м)
            var both = new[] { P(7, 3.0, M0()), P(8, 2.5, M0()) };
            Run(keeper, matcher, slot, 5.033, 7.0, both);
            Assert.Equal(8, slot.Id);
            Assert.False(slot.Lost);
        }

        [Fact]
        public void TakenByOtherSlot_IsNotTaken()
        {
            var (matcher, keeper, slot) = Setup();

            // id 8 занят другим слотом: из двух совпавших слот берёт id 7
            for (var t = 0.0; t <= 2.0 + 1e-9; t += Dt)
            {
                var both = new List<PersonAt> { P(7, 3.0, M0()), P(8, 2.5, M0()) };
                keeper.Update(t, both, slot, 0, 8);
                matcher.Update(t, both);
            }

            Assert.Equal(7, slot.Id);
            Assert.False(slot.Lost);
        }
    }
}

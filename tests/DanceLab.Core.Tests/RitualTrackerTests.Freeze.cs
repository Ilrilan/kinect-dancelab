using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using Xunit;
using static DanceLab.Core.Tests.RitualTrackerHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Заморозка и подъём рук: угол между диапазонами замораживает прогресс и сдвигает начало удержания, ArmsOut ждёт подъёма без сброса, плавный подъём через низкие и средние углы не сбрасывает попытку. Выделено из RitualTrackerTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class RitualTrackerFreezeTests
    {
        /// <summary>Угол между диапазонами замораживает прогресс: счёт сдвинут на длину заморозки, а не идёт по старому началу удержания.</summary>
        [Fact]
        public void Freeze_OutOfRangeAngle_ShiftsHoldInsteadOfReset()
        {
            var tracker = new RitualTracker(HoldSec);
            Run(tracker, Step, 31, 0, 0);        // стойка → ArmsOut на 31/30
            Run(tracker, 32 * Step, 9, 90, 90);  // 9 кадров угла 90: начало удержания = 32/30

            // Угол 120 (между диапазонами) 0.3 c: фаза и счёт не меняются, прогресс заморожен.
            var frozen = Run(tracker, 41 * Step, 9, 120, 120);
            Assert.Equal(RitualPhase.ArmsOut, frozen.Phase);
            Assert.True(frozen.Count == 0);

            // Возврат к углу 90: начало удержания сдвинуто на 41/30, поэтому на кадре 32/30 + HoldSec = 107/30
            // счёта ещё нет — без заморозки счёт был бы именно там.
            var notYet = Run(tracker, 50 * Step, (32 + HoldSteps()) - 50 + 1, 90, 90); // кадры 50/30..152/30
            Assert.Equal(RitualPhase.ArmsOut, notYet.Phase);
            Assert.True(notYet.Count == 0);

            // Счёт при 41/30 + HoldSec = 116/30, то есть через HoldSec − 9/30 после возврата, а не через HoldSec.
            var counted = Run(tracker, 154 * Step, (41 + HoldSteps()) - 154 + 1, 90, 90); // кадры 154/30..161/30
            Assert.Equal(RitualPhase.ArmsUp, counted.Phase);
            Assert.Equal(1, counted.Count);
        }

        /// <summary>После стойки руки ещё опущены: фаза ArmsOut ждёт подъёма без сброса, счёт потом засчитывается.</summary>
        [Fact]
        public void ArmsOutWaitingWithRestArms_KeepsPhaseAndCountsAfterRaise()
        {
            var tracker = new RitualTracker(HoldSec);
            Run(tracker, Step, 31, 0, 0);        // стойка 1.0 c → ArmsOut на 31/30

            // Ещё 0.5 c стойки (угол 0): на каждом кадре фаза ArmsOut, счёт и прогресс нулевые.
            for (var i = 0; i < 15; i++)
            {
                var waiting = tracker.Update((32 + i) * Step, Pose(0, 0), FloorYm);
                Assert.Equal(RitualPhase.ArmsOut, waiting.Phase);
                Assert.True(waiting.Count == 0);
                Assert.Equal(0.0, waiting.Progress01, 1e-9);
            }

            // Угол 90, удержанный HoldSec от начала удержания (47/30): счёт при 47/30 + HoldSec.
            var counted = Run(tracker, 47 * Step, HoldSteps() + 1, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted.Phase);
            Assert.Equal(1, counted.Count);
        }

        /// <summary>Плавный подъём через низкие и средние углы до удержания: сброса нет, счёт 1 засчитывается.</summary>
        [Fact]
        public void SmoothRaiseThroughLowAngles_DoesNotResetAndCounts()
        {
            var tracker = new RitualTracker(HoldSec);
            Run(tracker, Step, 31, 0, 0);        // стойка 1.0 c → ArmsOut на 31/30

            Run(tracker, 32 * Step, 3, 20, 20);  // 0.1 c угла 20 (ниже RestMaxDeg): фаза ждёт подъёма
            Run(tracker, 35 * Step, 3, 50, 50);  // 0.1 c угла 50 (между диапазонами): заморозка, без сброса

            // Угол 90, удержанный HoldSec от начала удержания (38/30): счёт при 38/30 + HoldSec.
            var counted = Run(tracker, 38 * Step, HoldSteps() + 1, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted.Phase);
            Assert.Equal(1, counted.Count);
        }
    }
}

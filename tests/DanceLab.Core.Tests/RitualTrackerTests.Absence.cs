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
    /// Отсутствие человека: разница сторон больше SideDiffMaxDeg считается отсутствием со сбросом после GraceSec, лодыжка с происхождением Invalid делает человека невидимым, короткий пропуск одного кадра сохраняет прогресс удержания и не откладывает счёт. Выделено из RitualTrackerTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class RitualTrackerAbsenceTests
    {
        /// <summary>Разница сторон больше SideDiffMaxDeg — кадр без человека; после RitualTracker.GraceSec состояние сброшено, ритуал проходит заново.</summary>
        [Fact]
        public void SideDifferenceTooBig_IsNoPerson_AndResetsAfterGrace()
        {
            var tracker = new RitualTracker(HoldSec);
            var t = Step;
            Run(tracker, t, 31, 0, 0);       // стойка → ArmsOut
            t += 31 * Step;
            Run(tracker, t, 9, 90, 90);      // часть удержания
            t += 9 * Step;

            // Левая 90, правая 20: разница 70 больше SideDiffMaxDeg.
            var absent = tracker.Update(t, Pose(90, 20), FloorYm);
            Assert.Equal(RitualPhase.Waiting, absent.Phase);
            t += Step;

            // Больше RitualTracker.GraceSec — полный сброс.
            t += RitualTracker.GraceSec + Step;
            var reset = tracker.Update(t, Pose(90, 20), FloorYm);
            Assert.Equal(RitualPhase.Waiting, reset.Phase);
            Assert.True(reset.Count == 0);
            t += Step;

            // Дальнейший правильный ритуал проходит с нуля до Done.
            Run(tracker, t, 31, 0, 0);
            t += 31 * Step;
            Run(tracker, t, HoldSteps() + 1, 90, 90);
            t += (HoldSteps() + 1) * Step;
            Run(tracker, t, HoldSteps() + 1, 150, 150);
            t += (HoldSteps() + 1) * Step;
            var done = Run(tracker, t, HoldSteps() + 1, 0, 0);

            Assert.Equal(RitualPhase.Done, done.Phase);
            Assert.Equal(3, done.Count);
        }

        /// <summary>Лодыжка с происхождением Invalid — человек виден не целиком, фаза Waiting.</summary>
        [Fact]
        public void AnkleWithInvalidOrigin_IsNoPerson()
        {
            var tracker = new RitualTracker(HoldSec);

            var state = tracker.Update(Step, Pose(0, 0, JointOrigin.Invalid), FloorYm);

            Assert.Equal(RitualPhase.Waiting, state.Phase);
            Assert.False(state.FullyVisible);
        }

        /// <summary>Короткий пропуск (один кадр) сохраняет прогресс удержания и не откладывает счёт.</summary>
        [Fact]
        public void ShortGap_KeepsHoldProgressAndCountsOnTime()
        {
            var tracker = new RitualTracker(HoldSec);
            Run(tracker, Step, 31, 0, 0);        // стойка → ArmsOut
            Run(tracker, 32 * Step, 9, 90, 90);  // 9 кадров = 8/30 c удержания: начало = 32/30

            // Пропуск одного кадра: фаза Waiting.
            var gap = tracker.Update(41 * Step, null, FloorYm);
            Assert.Equal(RitualPhase.Waiting, gap.Phase);

            // Возврат: фаза ArmsOut, прогресс не меньше, чем перед пропуском.
            var resumed = tracker.Update(42 * Step, Pose(90, 90), FloorYm);
            Assert.Equal(RitualPhase.ArmsOut, resumed.Phase);
            Assert.True(resumed.Progress01 >= (8 * Step) / HoldSec);

            // Счёт 1 при 32/30 + HoldSec = 107/30 — как и без пропуска, то есть не позже плюс RitualTracker.GraceSec.
            var counted = Run(tracker, 43 * Step, HoldSteps() - 10, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted.Phase);
            Assert.Equal(1, counted.Count);
        }
    }
}

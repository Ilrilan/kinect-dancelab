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
    /// Таймаут ритуала: без стойки мерок нет, после двух секунд стойки мерки валидны, одиночный пропуск таймаут не сбрасывает. Выделено из RitualTrackerTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class RitualTrackerTimeoutTests
    {
        /// <summary>Таймаут без стойки: мерок нет, счёт 0, момент в пределах кадра от TimeoutSec.</summary>
        [Fact]
        public void Timeout_WithoutSettleSamples_GivesNullMeasures()
        {
            var tracker = new RitualTracker(HoldSec);
            RitualState state = null!;
            var timedOutAt = -1;
            var timeoutSteps = TimeoutSteps();
            for (var i = 0; i <= timeoutSteps + 5; i++)
            {
                state = tracker.Update(Step + (i * Step), Pose(60, 60), FloorYm);
                if (state.Phase == RitualPhase.TimedOut)
                {
                    timedOutAt = i;
                    break;
                }
            }

            Assert.Equal(RitualPhase.TimedOut, state.Phase);
            Assert.Null(state.Measures);
            Assert.True(state.Count == 0);

            // Не раньше TimeoutSec от первого кадра и не позже чем на кадр позже.
            Assert.InRange(timedOutAt, timeoutSteps, timeoutSteps + 1);
        }

        /// <summary>Таймаут после двух секунд стойки: мерки по образцам стойки валидны.</summary>
        [Fact]
        public void Timeout_AfterSettle_GivesValidMeasures()
        {
            var tracker = new RitualTracker(HoldSec);
            RitualState state = null!;
            for (var i = 0; i <= TimeoutSteps() + 5; i++)
            {
                // Стойка 2 c (кадры 0..59), затем угол 60.
                var angle = i < 60 ? 0.0 : 60.0;
                state = tracker.Update(Step + (i * Step), Pose(angle, angle), FloorYm);
                if (state.Phase == RitualPhase.TimedOut)
                {
                    break;
                }
            }

            Assert.Equal(RitualPhase.TimedOut, state.Phase);
            Assert.NotNull(state.Measures);
            Assert.True(state.Measures!.IsValid);
        }

        /// <summary>Таймаут не сбрасывается одиночным пропуском: наступает через TimeoutSec от первого кадра.</summary>
        [Fact]
        public void Timeout_NotResetBySingleGap()
        {
            var tracker = new RitualTracker(HoldSec);
            RitualState state = null!;
            var timedOutAt = -1;
            var timeoutSteps = TimeoutSteps();
            for (var i = 0; i <= timeoutSteps + 10; i++)
            {
                // Один кадр без человека на четвёртой секунде (кадр 119 ≈ 4.0 c).
                ReconstructedPose? pose = i == 119 ? null : Pose(60, 60);
                state = tracker.Update(Step + (i * Step), pose, FloorYm);
                if (state.Phase == RitualPhase.TimedOut)
                {
                    timedOutAt = i;
                    break;
                }
            }

            Assert.Equal(RitualPhase.TimedOut, state.Phase);

            // Плюс-минус кадр от TimeoutSec от первого кадра.
            Assert.InRange(timedOutAt, timeoutSteps - 1, timeoutSteps + 2);
        }
    }
}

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
    /// Полный ритуал (specs/player/trial-pre-game.md, S59, S63, T67): Waiting, затем Settle с ростом прогресса, три счёта с интервалом HoldSec и Done с мерками; граница HoldSec и возврат в Settle при опускании рук. Выделено из RitualTrackerTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class RitualTrackerFullFlowTests
    {
        /// <summary>Полный ритуал: Waiting → Settle с растущим прогрессом → три счёта → Done с мерками и углом 150.</summary>
        [Fact]
        public void FullRitual_CountsThreeTimesAndProducesMeasures()
        {
            var tracker = new RitualTracker(HoldSec);

            // До первого кадра человека — ожидание.
            var before = tracker.Update(0.0, null, FloorYm);
            Assert.Equal(RitualPhase.Waiting, before.Phase);
            Assert.True(before.Count == 0);
            Assert.Equal(0.0, before.Progress01, 1e-9);

            // Стойка: фаза Settle с растущим прогрессом, человек виден целиком.
            var first = tracker.Update(Step, Pose(0, 0), FloorYm);
            Assert.Equal(RitualPhase.Settle, first.Phase);
            Assert.True(first.FullyVisible);
            var tenth = tracker.Update(10 * Step, Pose(0, 0), FloorYm);
            Assert.Equal(RitualPhase.Settle, tenth.Phase);
            Assert.True(tenth.Progress01 > first.Progress01);

            // Стойка длительностью SettleSec завершается переходом в ArmsOut.
            var settled = Run(tracker, 11 * Step, 21, 0, 0);
            Assert.Equal(RitualPhase.ArmsOut, settled.Phase);

            // Угол 90, удержанный HoldSec от начала удержания (32/30): счёт 1 засчитан.
            var counted1 = Run(tracker, 32 * Step, HoldSteps() + 1, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted1.Phase);
            Assert.Equal(1, counted1.Count);

            // Угол 150, удержанный HoldSec: счёт 2 засчитан.
            var counted2 = Run(tracker, 153 * Step, HoldSteps() + 1, 150, 150);
            Assert.Equal(RitualPhase.ArmsDown, counted2.Phase);
            Assert.Equal(2, counted2.Count);

            // Угол 0, удержанный HoldSec: ритуал завершён.
            var done = Run(tracker, 274 * Step, HoldSteps() + 1, 0, 0);
            Assert.Equal(RitualPhase.Done, done.Phase);
            Assert.Equal(3, done.Count);
            Assert.Equal(1.0, done.Progress01, 1e-9);
            Assert.True(done.FullyVisible);

            // Мерки: рост по полу и макушке, угол — медиана образцов «вверх».
            Assert.NotNull(done.Measures);
            Assert.True(done.Measures!.IsValid);
            // рост буквально: голова на 1.70 над полом 0 плюс 0.18 до макушки (S134); ожидание числом, не формулой реализации
            Assert.Equal(1.88, done.Measures!.HeightM, 9);
            Assert.NotNull(done.ShoulderElevDeg);
            Assert.Equal(150.0, done.ShoulderElevDeg!.Value, 1e-9);
        }

        /// <summary>Удержание на 0,1 c короче HoldSec счёт не засчитывает, ровно HoldSec — засчитывает; прогресс равен доле удержания.</summary>
        [Fact]
        public void HoldJustUnderHoldSec_NotCounted_AtHoldSec_Counted()
        {
            var shortSteps = (int)Math.Round((HoldSec - 0.1) / Step); // HoldSec − 0,1 c в шагах 1/30 с
            var holdSteps = HoldSteps();                                            // HoldSec в шагах 1/30 с
            var tracker = new RitualTracker(HoldSec);
            Run(tracker, Step, 31, 0, 0);                                           // стойка → ArmsOut на 31/30

            // Удержание 3,9 c (HoldSec − 0,1 c): счёта ещё нет, прогресс равен доле удержания.
            var almost = Run(tracker, 32 * Step, shortSteps + 1, 90, 90);           // кадры 32/30..149/30
            Assert.Equal(RitualPhase.ArmsOut, almost.Phase);
            Assert.True(almost.Count == 0);
            Assert.Equal((shortSteps * Step) / HoldSec, almost.Progress01, 9);

            // Ещё 0,1 c — суммарно ровно HoldSec от начала удержания (32/30): счёт 1 засчитан.
            var counted = Run(tracker, (33 + shortSteps) * Step, holdSteps - shortSteps, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted.Phase);
            Assert.Equal(1, counted.Count);
        }

        /// <summary>Руки опущены раньше удержания: возврат в Settle, счёт 0.</summary>
        [Fact]
        public void ArmsLoweredBeforeHold_ReturnsToSettleWithZeroCount()
        {
            var tracker = new RitualTracker(HoldSec);
            Run(tracker, Step, 31, 0, 0);        // стойка → ArmsOut
            Run(tracker, 32 * Step, 9, 90, 90);  // 9 кадров = 8/30 c удержания — меньше HoldSec

            var lowered = tracker.Update(41 * Step, Pose(0, 0), FloorYm);

            Assert.Equal(RitualPhase.Settle, lowered.Phase);
            Assert.True(lowered.Count == 0);
        }
    }
}

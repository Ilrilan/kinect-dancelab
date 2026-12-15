using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Отслеживатель ритуала (specs/player/trial-pre-game.md, S59, S63, T67): фазы, счёты, пропуски с запасом, таймаут, терминальные состояния и заморозка.</summary>
    public class RitualTrackerTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        private const double HeadY = 1.70;

        private const double FloorYm = 0.0;

        private const double UpperArmM = 0.28;

        private const double ForearmM = 0.26;

        private static ReconstructedJoint J(string name, double x, double y, double z)
        {
            return new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1);
        }

        /// <summary>Поза с заданными углами обеих рук (от вертикали вниз) и всеми нужными суставами; лодыжкам можно задать происхождение.</summary>
        private static ReconstructedPose Pose(double leftDeg, double rightDeg, JointOrigin ankleOrigin = JointOrigin.Measured)
        {
            var leftRad = leftDeg * Math.PI / 180.0;
            var rightRad = rightDeg * Math.PI / 180.0;
            var leftElbowX = -0.20 - (UpperArmM * Math.Sin(leftRad));
            var leftElbowY = 1.40 - (UpperArmM * Math.Cos(leftRad));
            var rightElbowX = 0.20 + (UpperArmM * Math.Sin(rightRad));
            var rightElbowY = 1.40 - (UpperArmM * Math.Cos(rightRad));
            var ankleConfidence = ankleOrigin == JointOrigin.Invalid ? 0.0 : 1.0;

            return new ReconstructedPose(0, new List<ReconstructedJoint>
            {
                J("Head", 0, HeadY, 0),
                J("ShoulderLeft", -0.20, 1.40, 0),
                J("ShoulderRight", 0.20, 1.40, 0),
                J("ElbowLeft", leftElbowX, leftElbowY, 0),
                J("ElbowRight", rightElbowX, rightElbowY, 0),
                J("WristLeft", leftElbowX - (ForearmM * Math.Sin(leftRad)), leftElbowY - (ForearmM * Math.Cos(leftRad)), 0),
                J("WristRight", rightElbowX + (ForearmM * Math.Sin(rightRad)), rightElbowY - (ForearmM * Math.Cos(rightRad)), 0),
                J("HipLeft", -0.10, 0.90, 0),
                J("HipRight", 0.10, 0.90, 0),
                J("KneeLeft", -0.10, 0.50, 0),
                J("KneeRight", 0.10, 0.50, 0),
                new ReconstructedJoint("AnkleLeft", -0.10, 0.10, 0, ankleOrigin, ankleConfidence),
                new ReconstructedJoint("AnkleRight", 0.10, 0.10, 0, ankleOrigin, ankleConfidence),
            });
        }

        /// <summary>Подаёт frames кадров подряд с шагом 1/30 с начиная с fromSec, возвращает состояние последнего.</summary>
        private static RitualState Run(RitualTracker tracker, double fromSec, int frames, double leftDeg, double rightDeg)
        {
            var state = tracker.Update(fromSec, Pose(leftDeg, rightDeg), FloorYm);
            for (var i = 1; i < frames; i++)
            {
                state = tracker.Update(fromSec + (i * Step), Pose(leftDeg, rightDeg), FloorYm);
            }

            return state;
        }

        /// <summary>Полный ритуал: Waiting → Settle с растущим прогрессом → три счёта → Done с мерками и углом 150.</summary>
        [Fact]
        public void FullRitual_CountsThreeTimesAndProducesMeasures()
        {
            var tracker = new RitualTracker();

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

            // Угол 90 в течение 0.6 c засчитывает счёт 1.
            var counted1 = Run(tracker, 32 * Step, 18, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted1.Phase);
            Assert.Equal(1, counted1.Count);

            // Угол 150 в течение 0.6 c засчитывает счёт 2.
            var counted2 = Run(tracker, 50 * Step, 18, 150, 150);
            Assert.Equal(RitualPhase.ArmsDown, counted2.Phase);
            Assert.Equal(2, counted2.Count);

            // Угол 0 в течение 0.6 c завершает ритуал.
            var done = Run(tracker, 68 * Step, 18, 0, 0);
            Assert.Equal(RitualPhase.Done, done.Phase);
            Assert.Equal(3, done.Count);
            Assert.Equal(1.0, done.Progress01, 1e-9);
            Assert.True(done.FullyVisible);

            // Мерки: рост по полу и макушке, угол — медиана образцов «вверх».
            Assert.NotNull(done.Measures);
            Assert.True(done.Measures!.IsValid);
            // рост буквально: голова на 1.70 над полом 0 плюс 0.11 до макушки; ожидание числом, не формулой реализации
            Assert.Equal(1.81, done.Measures!.HeightM, 9);
            Assert.NotNull(done.ShoulderElevDeg);
            Assert.Equal(150.0, done.ShoulderElevDeg!.Value, 1e-9);
        }

        /// <summary>Руки опущены раньше удержания: возврат в Settle, счёт 0.</summary>
        [Fact]
        public void ArmsLoweredBeforeHold_ReturnsToSettleWithZeroCount()
        {
            var tracker = new RitualTracker();
            Run(tracker, Step, 31, 0, 0);        // стойка → ArmsOut
            Run(tracker, 32 * Step, 9, 90, 90);  // 0.27 c удержания — меньше RitualTracker.HoldSec

            var lowered = tracker.Update(41 * Step, Pose(0, 0), FloorYm);

            Assert.Equal(RitualPhase.Settle, lowered.Phase);
            Assert.True(lowered.Count == 0);
        }

        /// <summary>Разница сторон больше SideDiffMaxDeg — кадр без человека; после RitualTracker.GraceSec состояние сброшено, ритуал проходит заново.</summary>
        [Fact]
        public void SideDifferenceTooBig_IsNoPerson_AndResetsAfterGrace()
        {
            var tracker = new RitualTracker();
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
            Run(tracker, t, 18, 90, 90);
            t += 18 * Step;
            Run(tracker, t, 18, 150, 150);
            t += 18 * Step;
            var done = Run(tracker, t, 18, 0, 0);

            Assert.Equal(RitualPhase.Done, done.Phase);
            Assert.Equal(3, done.Count);
        }

        /// <summary>Лодыжка с происхождением Invalid — человек виден не целиком, фаза Waiting.</summary>
        [Fact]
        public void AnkleWithInvalidOrigin_IsNoPerson()
        {
            var tracker = new RitualTracker();

            var state = tracker.Update(Step, Pose(0, 0, JointOrigin.Invalid), FloorYm);

            Assert.Equal(RitualPhase.Waiting, state.Phase);
            Assert.False(state.FullyVisible);
        }

        /// <summary>Короткий пропуск (один кадр) сохраняет прогресс удержания и не откладывает счёт.</summary>
        [Fact]
        public void ShortGap_KeepsHoldProgressAndCountsOnTime()
        {
            var tracker = new RitualTracker();
            Run(tracker, Step, 31, 0, 0);        // стойка → ArmsOut
            Run(tracker, 32 * Step, 9, 90, 90);  // 0.27 c удержания: начало = 32/30

            // Пропуск одного кадра: фаза Waiting.
            var gap = tracker.Update(41 * Step, null, FloorYm);
            Assert.Equal(RitualPhase.Waiting, gap.Phase);

            // Возврат: фаза ArmsOut, прогресс не меньше, чем перед пропуском.
            var resumed = tracker.Update(42 * Step, Pose(90, 90), FloorYm);
            Assert.Equal(RitualPhase.ArmsOut, resumed.Phase);
            Assert.True(resumed.Progress01 >= (8 * Step) / RitualTracker.HoldSec);

            // Счёт 1 засчитывается на 47/30 — как и без пропуска, то есть не позже плюс RitualTracker.GraceSec.
            var counted = Run(tracker, 43 * Step, 6, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted.Phase);
            Assert.Equal(1, counted.Count);
        }

        /// <summary>Таймаут без стойки: мерок нет, счёт 0, момент в пределах кадра от TimeoutSec.</summary>
        [Fact]
        public void Timeout_WithoutSettleSamples_GivesNullMeasures()
        {
            var tracker = new RitualTracker();
            RitualState state = null!;
            var timedOutAt = -1;
            for (var i = 0; i <= 245; i++)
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
            Assert.InRange(timedOutAt, 240, 241);
        }

        /// <summary>Таймаут после двух секунд стойки: мерки по образцам стойки валидны.</summary>
        [Fact]
        public void Timeout_AfterSettle_GivesValidMeasures()
        {
            var tracker = new RitualTracker();
            RitualState state = null!;
            for (var i = 0; i <= 245; i++)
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

        /// <summary>Done держится на любых кадрах, Reset возвращает Waiting, ритуал проходится заново.</summary>
        [Fact]
        public void DoneState_HoldsUntilReset_AndResetRestarts()
        {
            var tracker = new RitualTracker();
            Run(tracker, Step, 31, 0, 0);
            Run(tracker, 32 * Step, 18, 90, 90);
            Run(tracker, 50 * Step, 18, 150, 150);
            var done = Run(tracker, 68 * Step, 18, 0, 0);
            Assert.Equal(RitualPhase.Done, done.Phase);
            Assert.NotNull(done.Measures);

            // Любые кадры после Done возвращают то же состояние с теми же мерками.
            var moreHuman = Run(tracker, 86 * Step, 5, 120, 120);
            var moreNull = tracker.Update(91 * Step + (2 * RitualTracker.GraceSec), null, FloorYm);
            Assert.Equal(RitualPhase.Done, moreHuman.Phase);
            Assert.Same(done.Measures, moreHuman.Measures);
            Assert.Equal(RitualPhase.Done, moreNull.Phase);
            Assert.Same(done.Measures, moreNull.Measures);
            Assert.Equal(done.ShoulderElevDeg, moreNull.ShoulderElevDeg);

            // Reset возвращает Waiting, ритуал проходится заново.
            tracker.Reset();
            var waiting = tracker.Update(95 * Step, null, FloorYm);
            Assert.Equal(RitualPhase.Waiting, waiting.Phase);
            var again = Run(tracker, 96 * Step, 31, 0, 0);
            Assert.Equal(RitualPhase.ArmsOut, again.Phase);
        }

        /// <summary>TimedOut держится на любых кадрах до Reset.</summary>
        [Fact]
        public void TimedOutState_HoldsUntilReset()
        {
            var tracker = new RitualTracker();
            RitualState timedOut = null!;
            for (var i = 0; i <= 245; i++)
            {
                timedOut = tracker.Update(Step + (i * Step), Pose(60, 60), FloorYm);
                if (timedOut.Phase == RitualPhase.TimedOut)
                {
                    break;
                }
            }

            Assert.Equal(RitualPhase.TimedOut, timedOut.Phase);

            var moreHuman = tracker.Update(Step + (246 * Step), Pose(0, 0), FloorYm);
            var moreNull = tracker.Update(Step + (247 * Step) + RitualTracker.GraceSec, null, FloorYm);
            Assert.Equal(RitualPhase.TimedOut, moreHuman.Phase);
            Assert.Equal(RitualPhase.TimedOut, moreNull.Phase);
        }

        /// <summary>Таймаут не сбрасывается одиночным пропуском: наступает на 8-й секунде от первого кадра.</summary>
        [Fact]
        public void Timeout_NotResetBySingleGap()
        {
            var tracker = new RitualTracker();
            RitualState state = null!;
            var timedOutAt = -1;
            for (var i = 0; i <= 250; i++)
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

            // Плюс-минус кадр от 8 секунд от первого кадра (кадр 240).
            Assert.InRange(timedOutAt, 239, 242);
        }

        /// <summary>Угол между диапазонами замораживает прогресс: счёт 1 через 0.2 c после возврата, а не через 0.5 c.</summary>
        [Fact]
        public void Freeze_OutOfRangeAngle_ShiftsHoldInsteadOfReset()
        {
            var tracker = new RitualTracker();
            Run(tracker, Step, 31, 0, 0);        // стойка → ArmsOut на 31/30
            Run(tracker, 32 * Step, 9, 90, 90);  // 0.27 c угла 90: начало удержания = 32/30

            // Угол 120 (между диапазонами) 0.3 c: фаза и счёт не меняются, прогресс заморожен.
            var frozen = Run(tracker, 41 * Step, 9, 120, 120);
            Assert.Equal(RitualPhase.ArmsOut, frozen.Phase);
            Assert.True(frozen.Count == 0);

            // Снова угол 90: начало удержания сдвинуто на 41/30, счёт при 41/30 + 15/30 = 56/30,
            // то есть через 0.2 c после возврата (6 кадров), а не через 0.5 c.
            var counted = Run(tracker, 50 * Step, 7, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted.Phase);
            Assert.Equal(1, counted.Count);
        }

        /// <summary>После стойки руки ещё опущены: фаза ArmsOut ждёт подъёма без сброса, счёт потом засчитывается.</summary>
        [Fact]
        public void ArmsOutWaitingWithRestArms_KeepsPhaseAndCountsAfterRaise()
        {
            var tracker = new RitualTracker();
            Run(tracker, Step, 31, 0, 0);        // стойка 1.0 c → ArmsOut на 31/30

            // Ещё 0.5 c стойки (угол 0): на каждом кадре фаза ArmsOut, счёт и прогресс нулевые.
            for (var i = 0; i < 15; i++)
            {
                var waiting = tracker.Update((32 + i) * Step, Pose(0, 0), FloorYm);
                Assert.Equal(RitualPhase.ArmsOut, waiting.Phase);
                Assert.True(waiting.Count == 0);
                Assert.Equal(0.0, waiting.Progress01, 1e-9);
            }

            // Угол 90 в течение 0.6 c: начало удержания 47/30, счёт при 62/30.
            var counted = Run(tracker, 47 * Step, 18, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted.Phase);
            Assert.Equal(1, counted.Count);
        }

        /// <summary>Плавный подъём через низкие и средние углы до удержания: сброса нет, счёт 1 засчитывается.</summary>
        [Fact]
        public void SmoothRaiseThroughLowAngles_DoesNotResetAndCounts()
        {
            var tracker = new RitualTracker();
            Run(tracker, Step, 31, 0, 0);        // стойка 1.0 c → ArmsOut на 31/30

            Run(tracker, 32 * Step, 3, 20, 20);  // 0.1 c угла 20 (ниже RestMaxDeg): фаза ждёт подъёма
            Run(tracker, 35 * Step, 3, 50, 50);  // 0.1 c угла 50 (между диапазонами): заморозка, без сброса

            // Угол 90 в течение 0.6 c: начало удержания 38/30, счёт при 53/30.
            var counted = Run(tracker, 38 * Step, 18, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted.Phase);
            Assert.Equal(1, counted.Count);
        }
    }
}
